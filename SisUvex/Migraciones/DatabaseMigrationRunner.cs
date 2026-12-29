using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SisUvex.Migraciones
{
    public sealed record ResultadoMigracion(int Aplicadas, string VersionBase, string VersionPaquete, bool BaseMasNueva);

    /// <summary>
    /// Aplica el paquete Flyway incluido en la publicación (carpeta DatabaseMigrations) a la base SisUvex.
    ///
    /// Es la adaptación de DatabaseMigrationRunner de SisUvex-Api. Las dos aplicaciones actualizan la misma base,
    /// así que comparten tabla de historial, bloqueo, checksum, huella y orden. Cualquier cambio de esas reglas debe
    /// hacerse en ambas. Las diferencias de esta versión solo evitan daños y no cambian el resultado; están en README.md.
    /// </summary>
    public sealed class DatabaseMigrationRunner
    {
        private const string HistorySchema = "dbo";
        private const string HistoryTable = "flyway_schema_history";
        private const string LockResource = "SisUvex_Migrations";
        private const int LockTimeoutMs = 120000;

        // Límite de espera por tablas en uso: sin él, un ALTER TABLE esperaría indefinidamente y detendría a los demás usuarios.
        private const int ObjectLockTimeoutMs = 60000;

        private static readonly string[] BasesNoPermitidas = { "master", "model", "msdb", "tempdb", "UsuariosSisUvex" };

        // Errores de SQL Server por falta de permisos (algunos dicen "no existe o no tiene permisos").
        private static readonly int[] ErroresPermisos = { 229, 230, 262, 297, 300, 1088, 2760, 3701, 4902, 15151, 15247 };

        private const int ErrorTablaEnUso = 1222;

        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        private readonly string _connectionString;
        private readonly string _packageRoot;
        private readonly string _desktopVersion;
        private readonly Action<string> _log;
        private readonly Action? _alAplicar;

        /// <param name="alAplicar">Se llama antes del primer cambio a la base, para avisar al usuario.</param>
        public DatabaseMigrationRunner(string connectionString, string packageRoot, string desktopVersion, Action<string> log, Action? alAplicar = null)
        {
            // Sin pool, cerrar la conexión siempre libera el bloqueo de sesión.
            _connectionString = new SqlConnectionStringBuilder(connectionString)
            {
                Pooling = false,
                ApplicationName = "SisUvex-Desktop (migraciones)",
            }.ConnectionString;
            _packageRoot = Path.GetFullPath(packageRoot);
            _desktopVersion = desktopVersion;
            _log = log;
            _alAplicar = alAplicar;
        }

        public ResultadoMigracion Aplicar()
        {
            try
            {
                DbMigrationManifest manifest = LeerPaquete();

                using var connection = new SqlConnection(_connectionString);
                connection.Open();
                ValidarBase(connection);

                AcquireAppLock(connection);
                try
                {
                    ExecuteNonQuery(connection, null, $"SET LOCK_TIMEOUT {ObjectLockTimeoutMs};");
                    return Migrate(connection, manifest);
                }
                finally
                {
                    ReleaseAppLock(connection);
                }
            }
            catch (Exception ex)
            {
                _log($"ERROR: {ex.Message}");
                if (ex is MigracionException)
                    throw;
                throw new MigracionException(Explicar(ex), ex);
            }
        }

        private static string Explicar(Exception ex)
        {
            if (ex is SqlException sql)
            {
                if (sql.Errors.Cast<SqlError>().Any(e => ErroresPermisos.Contains(e.Number)))
                {
                    return "El usuario de escritura configurado no tiene los permisos necesarios para revisar o actualizar la base de datos. " +
                           "Configure un usuario con permisos o pida al administrador que la actualice desde la API.\n\n" + sql.Message;
                }
                if (sql.Number == ErrorTablaEnUso)
                    return "La base de datos está en uso y no se pudo actualizar. Espere unos minutos y reintente.\n\n" + sql.Message;
            }
            return ex.Message;
        }

        // ------------------------------------------------------------------ paquete

        private DbMigrationManifest LeerPaquete()
        {
            string manifestPath = Path.Combine(_packageRoot, "manifest.json");
            if (!File.Exists(manifestPath))
                throw new MigracionException($"No se encontró el paquete de migraciones: {manifestPath}");

            DbMigrationManifest manifest;
            try
            {
                manifest = JsonSerializer.Deserialize<DbMigrationManifest>(File.ReadAllText(manifestPath), JsonOptions)
                    ?? throw new MigracionException("El manifiesto de migraciones está vacío.");
            }
            catch (JsonException ex)
            {
                throw new MigracionException("El manifiesto de migraciones no es válido.", ex);
            }

            ValidateManifest(manifest);
            VerifyPackageFiles(manifest);
            EnsureCompatibility(manifest.Compatibility.Desktop);

            _log($"Paquete {manifest.ReleaseId}: baseline={manifest.BaselineVersion}, target={manifest.TargetVersion}, Desktop={_desktopVersion}");
            return manifest;
        }

        private static void ValidateManifest(DbMigrationManifest manifest)
        {
            if (manifest.PackageFormatVersion != 1)
                throw new MigracionException($"Formato de paquete no soportado: {manifest.PackageFormatVersion}.");
            if (manifest.PackageId != "sisuvex-db-migrations")
                throw new MigracionException($"Paquete inesperado: '{manifest.PackageId}'.");
            if (string.IsNullOrWhiteSpace(manifest.ReleaseId))
                throw new MigracionException("El manifiesto no indica releaseId.");
            if (!string.Equals(manifest.Flyway.Table, HistoryTable, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(manifest.Flyway.DefaultSchema, HistorySchema, StringComparison.OrdinalIgnoreCase))
                throw new MigracionException("El paquete usa una tabla de historial no soportada.");
            if (string.IsNullOrWhiteSpace(manifest.BaselineVersion) || string.IsNullOrWhiteSpace(manifest.TargetVersion))
                throw new MigracionException("El manifiesto no indica baselineVersion o targetVersion.");
            if (manifest.Baseline.SchemaFingerprintAlgorithm != SchemaFingerprint.Algorithm)
                throw new MigracionException($"Algoritmo de huella no soportado: '{manifest.Baseline.SchemaFingerprintAlgorithm}'.");
            if (!manifest.Baseline.SchemaFingerprint.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
                throw new MigracionException("La huella del baseline no es válida.");

            string? maxVersion = manifest.Files
                .Where(IsVersioned)
                .Select(f => NormalizeVersion(f.Version ?? ""))
                .OrderBy(v => v, FlywayVersionComparer.Instance)
                .LastOrDefault();
            if (maxVersion is null || CompareVersions(maxVersion, manifest.TargetVersion) != 0)
                throw new MigracionException($"El manifiesto declara targetVersion={manifest.TargetVersion}, pero la mayor migración es {maxVersion ?? "ninguna"}.");
        }

        private void VerifyPackageFiles(DbMigrationManifest manifest)
        {
            foreach (MigrationManifestFile file in manifest.Files)
                VerifyHash(file.Path, file.Sha256);
            foreach (VerificationManifestFile file in manifest.Verification)
                VerifyHash(file.Path, file.Sha256);
            VerifyHash(manifest.Baseline.BootstrapScript, manifest.Baseline.BootstrapSha256);
        }

        private void VerifyHash(string relativePath, string expectedHex)
        {
            string path = ResolvePackagePath(relativePath);
            if (!File.Exists(path))
                throw new MigracionException($"Falta un archivo del paquete de migraciones: {relativePath}. Reinstale SisUvex.");

            using FileStream stream = File.OpenRead(path);
            string actual = Convert.ToHexString(SHA256.HashData(stream));
            if (!string.Equals(actual, expectedHex, StringComparison.OrdinalIgnoreCase))
                throw new MigracionException($"El archivo {relativePath} del paquete de migraciones está alterado (SHA-256 distinto). Reinstale SisUvex.");
        }

        private string ResolvePackagePath(string relativePath)
        {
            string fullPath = Path.GetFullPath(Path.Combine(_packageRoot, relativePath));
            if (!fullPath.StartsWith(_packageRoot.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new MigracionException($"Ruta fuera del paquete de migraciones: {relativePath}");
            return fullPath;
        }

        private void EnsureCompatibility(AppCompatibilityRange? range)
        {
            if (range is null)
                return;

            Version current = ParseAppVersion(_desktopVersion);
            if (!string.IsNullOrWhiteSpace(range.Min) && current < ParseAppVersion(range.Min))
                throw new MigracionException($"Esta versión de SisUvex ({_desktopVersion}) no es compatible con el paquete de migraciones: requiere como mínimo {range.Min}.");
            if (!string.IsNullOrWhiteSpace(range.Max) && current > ParseAppVersion(range.Max))
                throw new MigracionException($"Esta versión de SisUvex ({_desktopVersion}) no es compatible con el paquete de migraciones: el máximo admitido es {range.Max}.");
        }

        private static Version ParseAppVersion(string raw)
        {
            string core = raw.Trim().TrimStart('v', 'V').Split('+', '-')[0];
            return Version.TryParse(core, out Version? version)
                ? version
                : throw new MigracionException($"Versión de aplicación no válida: '{raw}'.");
        }

        // ------------------------------------------------------------------ migración

        private void ValidarBase(SqlConnection connection)
        {
            _log($"Servidor {connection.DataSource}, base {connection.Database}");
            if (BasesNoPermitidas.Contains(connection.Database, StringComparer.OrdinalIgnoreCase))
                throw new MigracionException($"La base de escritura configurada es '{connection.Database}'. Debe ser la base SisUvex del servidor.");
        }

        private ResultadoMigracion Migrate(SqlConnection connection, DbMigrationManifest manifest)
        {
            string baselineVersion = NormalizeVersion(manifest.BaselineVersion);
            string targetVersion = NormalizeVersion(manifest.TargetVersion);

            if (!HistoryExists(connection))
                RegistrarBaseline(connection, manifest);

            List<HistoryRow> history = LoadHistory(connection);
            if (history.Count == 0)
                throw new MigracionException("La tabla dbo.flyway_schema_history existe pero está vacía. Se requiere revisión del administrador.");

            List<HistoryRow> failedRows = history.Where(h => !h.Success).ToList();
            if (failedRows.Count > 0)
            {
                throw new MigracionException(
                    "La base tiene migraciones fallidas: " + string.Join(", ", failedRows.Select(r => $"{r.Script} (rank {r.InstalledRank})")) +
                    ". El administrador debe corregirlas con Flyway repair antes de continuar.");
            }

            string currentVersion = history
                .Where(h => !string.IsNullOrWhiteSpace(h.Version))
                .Select(h => NormalizeVersion(h.Version!))
                .OrderBy(v => v, FlywayVersionComparer.Instance)
                .LastOrDefault()
                ?? throw new MigracionException("La tabla dbo.flyway_schema_history no tiene ninguna versión aplicada.");

            if (CompareVersions(currentVersion, baselineVersion) < 0)
                throw new MigracionException($"La versión de la base ({currentVersion}) es menor que el baseline del paquete ({baselineVersion}).");

            if (CompareVersions(currentVersion, targetVersion) > 0)
            {
                _log($"AVISO: la base está en {currentVersion}, más nueva que el paquete ({targetVersion}). No se aplica nada.");
                return new ResultadoMigracion(0, currentVersion, targetVersion, true);
            }
            _log($"Versión actual de la base: {currentVersion}");

            List<MigrationManifestFile> pending = ObtenerPendientes(manifest, history, baselineVersion);
            foreach (MigrationManifestFile file in pending)
            {
                string? version = IsVersioned(file) ? NormalizeVersion(file.Version!) : null;
                _log(version is null ? $"Aplicando repetible: {file.File}" : $"Aplicando versión {version}: {file.File}");
                _alAplicar?.Invoke();
                ApplyScript(connection, file, version);
            }

            string finalVersion = pending.Any(IsVersioned) ? targetVersion : currentVersion;
            _log($"Migraciones aplicadas: {pending.Count}. Versión final: {finalVersion} (target {targetVersion})");
            return new ResultadoMigracion(pending.Count, finalVersion, targetVersion, false);
        }

        /// <summary>Versionadas sin aplicar, en orden, seguidas de las repetibles nuevas o cuyo checksum cambió.</summary>
        private List<MigrationManifestFile> ObtenerPendientes(DbMigrationManifest manifest, List<HistoryRow> history, string baselineVersion)
        {
            Dictionary<string, MigrationManifestFile> filesByVersion = manifest.Files
                .Where(IsVersioned)
                .ToDictionary(f => NormalizeVersion(f.Version!), StringComparer.OrdinalIgnoreCase);

            var applied = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var latestRepeatable = new Dictionary<string, HistoryRow>(StringComparer.OrdinalIgnoreCase);
            foreach (HistoryRow row in history)
            {
                if (string.IsNullOrWhiteSpace(row.Version))
                {
                    latestRepeatable[row.Script] = row;
                    continue;
                }

                string version = NormalizeVersion(row.Version);
                if (CompareVersions(version, baselineVersion) <= 0)
                    continue;
                if (!filesByVersion.TryGetValue(version, out MigrationManifestFile? file))
                    throw new MigracionException($"La base tiene aplicada la versión {version}, que no existe en el paquete {manifest.ReleaseId}.");

                int expected = FlywayChecksum.Compute(ResolvePackagePath(file.Path));
                if (row.Checksum != expected)
                    throw new MigracionException($"El checksum de {file.File} no coincide: base={row.Checksum}, paquete={expected}. La migración se modificó después de aplicarse.");

                applied.Add(version);
            }

            IEnumerable<MigrationManifestFile> versioned = filesByVersion
                .Where(f => CompareVersions(f.Key, baselineVersion) > 0 && !applied.Contains(f.Key))
                .OrderBy(f => f.Key, FlywayVersionComparer.Instance)
                .Select(f => f.Value);

            IEnumerable<MigrationManifestFile> repeatables = manifest.Files
                .Where(f => string.Equals(f.Type, "repeatable", StringComparison.OrdinalIgnoreCase))
                .OrderBy(f => f.File, StringComparer.OrdinalIgnoreCase)
                .Where(f => !latestRepeatable.TryGetValue(f.File, out HistoryRow? row)
                            || row.Checksum != FlywayChecksum.Compute(ResolvePackagePath(f.Path)));

            return versioned.Concat(repeatables).ToList();
        }

        /// <summary>Base sin historial: la crea si está vacía o, si ya tiene tablas, solo la acepta cuando su esquema es el del baseline.</summary>
        private void RegistrarBaseline(SqlConnection connection, DbMigrationManifest manifest)
        {
            // Sin este permiso SQL Server oculta los objetos y una base con datos parecería vacía o sin historial.
            if (ScalarInt(connection, "SELECT HAS_PERMS_BY_NAME(DB_NAME(), 'DATABASE', 'VIEW DEFINITION');") != 1)
            {
                throw new MigracionException(
                    "El usuario de escritura configurado no puede consultar el historial de migraciones (dbo.flyway_schema_history). " +
                    "Configure un usuario con permisos o pida al administrador que actualice la base desde la API.");
            }

            bool empty = ScalarInt(connection, "SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0;") == 0;
            if (empty)
            {
                _log($"Base vacía: ejecutando {manifest.Baseline.BootstrapScript}");
            }
            else
            {
                _log("Base existente sin historial: verificando la huella del esquema...");
                string exportPath = manifest.Verification
                    .FirstOrDefault(v => v.Path.EndsWith("Export-Schema.sql", StringComparison.OrdinalIgnoreCase))?.Path
                    ?? throw new MigracionException("El paquete no incluye verification/Export-Schema.sql.");
                string actual = SchemaFingerprint.ComputeFromDatabase(connection, File.ReadAllText(ResolvePackagePath(exportPath)));
                if (!string.Equals(actual, manifest.Baseline.SchemaFingerprint, StringComparison.OrdinalIgnoreCase))
                {
                    throw new MigracionException(
                        "El esquema de la base no coincide con el baseline del paquete, así que no se modificó. " +
                        $"El administrador debe revisarla.\n\nEsperado: {manifest.Baseline.SchemaFingerprint}\nActual: {actual}");
                }
            }

            _alAplicar?.Invoke();
            InTransaction(connection, transaction =>
            {
                if (empty)
                    ExecuteBatches(connection, transaction, File.ReadAllText(ResolvePackagePath(manifest.Baseline.BootstrapScript)));
                CreateHistoryTable(connection, transaction);
                InsertHistory(connection, transaction, NormalizeVersion(manifest.BaselineVersion), manifest.BaselineDescription,
                    "BASELINE", "<< Flyway Baseline >>", null, 0);
            });
            _log($"Baseline {manifest.BaselineVersion} registrado.");
        }

        private void ApplyScript(SqlConnection connection, MigrationManifestFile file, string? version)
        {
            string path = ResolvePackagePath(file.Path);
            int checksum = FlywayChecksum.Compute(path);
            try
            {
                InTransaction(connection, transaction =>
                {
                    Stopwatch stopwatch = Stopwatch.StartNew();
                    ExecuteBatches(connection, transaction, File.ReadAllText(path));
                    InsertHistory(connection, transaction, version, file.Description, "SQL", Path.GetFileName(path), checksum,
                        (int)Math.Min(int.MaxValue, stopwatch.ElapsedMilliseconds));
                });
            }
            catch (SqlException ex)
            {
                throw new MigracionException($"Falló la migración {file.File}; sus cambios se revirtieron.\n\n{Explicar(ex)}", ex);
            }
        }

        // ------------------------------------------------------------------ SQL Server

        private static void InTransaction(SqlConnection connection, Action<SqlTransaction> action)
        {
            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                action(transaction);
                transaction.Commit();
            }
            catch
            {
                try
                {
                    transaction.Rollback();
                }
                catch (Exception)
                {
                    // SQL Server ya la revirtió o se perdió la conexión: importa el error original.
                }
                throw;
            }
        }

        private static void InsertHistory(SqlConnection connection, SqlTransaction transaction, string? version, string description,
            string type, string script, int? checksum, int executionTime)
        {
            using SqlCommand insert = connection.CreateCommand();
            insert.Transaction = transaction;
            insert.CommandText = @"
INSERT INTO [dbo].[flyway_schema_history]
    ([installed_rank], [version], [description], [type], [script], [checksum],
     [installed_by], [installed_on], [execution_time], [success])
SELECT
    ISNULL(MAX([installed_rank]), 0) + 1,
    @version, @description, @type, @script, @checksum,
    SUSER_SNAME(), GETDATE(), @executionTime, 1
FROM [dbo].[flyway_schema_history];";
            insert.Parameters.Add("@version", SqlDbType.NVarChar, 50).Value = (object?)version ?? DBNull.Value;
            insert.Parameters.Add("@description", SqlDbType.NVarChar, 200).Value = description;
            insert.Parameters.Add("@type", SqlDbType.NVarChar, 20).Value = type;
            insert.Parameters.Add("@script", SqlDbType.NVarChar, 1000).Value = script;
            insert.Parameters.Add("@checksum", SqlDbType.Int).Value = (object?)checksum ?? DBNull.Value;
            insert.Parameters.Add("@executionTime", SqlDbType.Int).Value = executionTime;
            insert.ExecuteNonQuery();
        }

        private static void CreateHistoryTable(SqlConnection connection, SqlTransaction transaction)
        {
            ExecuteNonQuery(connection, transaction, @"
CREATE TABLE [dbo].[flyway_schema_history] (
    [installed_rank] INT NOT NULL,
    [version] NVARCHAR(50),
    [description] NVARCHAR(200),
    [type] NVARCHAR(20) NOT NULL,
    [script] NVARCHAR(1000) NOT NULL,
    [checksum] INT,
    [installed_by] NVARCHAR(100) NOT NULL,
    [installed_on] DATETIME NOT NULL DEFAULT GETDATE(),
    [execution_time] INT NOT NULL,
    [success] BIT NOT NULL,
    CONSTRAINT [flyway_schema_history_pk] PRIMARY KEY ([installed_rank])
);
CREATE INDEX [flyway_schema_history_s_idx] ON [dbo].[flyway_schema_history] ([success]);");
        }

        private static bool HistoryExists(SqlConnection connection)
        {
            return ScalarInt(connection, $"SELECT CASE WHEN OBJECT_ID(N'[{HistorySchema}].[{HistoryTable}]', N'U') IS NULL THEN 0 ELSE 1 END;") == 1;
        }

        private static List<HistoryRow> LoadHistory(SqlConnection connection)
        {
            var rows = new List<HistoryRow>();
            using SqlCommand cmd = connection.CreateCommand();
            cmd.CommandText = @"
SELECT [installed_rank], [version], [script], [checksum], [success]
FROM [dbo].[flyway_schema_history]
ORDER BY [installed_rank];";
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new HistoryRow(
                    reader.GetInt32(0),
                    reader.IsDBNull(1) ? null : reader.GetString(1),
                    reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetInt32(3),
                    reader.GetBoolean(4)));
            }
            return rows;
        }

        private static int ScalarInt(SqlConnection connection, string sql)
        {
            using var cmd = new SqlCommand(sql, connection);
            object? value = cmd.ExecuteScalar();
            return value is null or DBNull ? 0 : Convert.ToInt32(value);
        }

        private static void ExecuteNonQuery(SqlConnection connection, SqlTransaction? transaction, string sql)
        {
            using var cmd = new SqlCommand(sql, connection, transaction) { CommandTimeout = 0 };
            cmd.ExecuteNonQuery();
        }

        private static void ExecuteBatches(SqlConnection connection, SqlTransaction transaction, string script)
        {
            foreach (string batch in SplitOnGo(script))
            {
                if (!string.IsNullOrWhiteSpace(batch))
                    ExecuteNonQuery(connection, transaction, batch.Trim());
            }
        }

        private static IEnumerable<string> SplitOnGo(string sql)
        {
            using var reader = new StringReader(sql);
            var current = new StringBuilder();
            string? line;
            while ((line = reader.ReadLine()) is not null)
            {
                if (line.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
                {
                    yield return current.ToString();
                    current.Clear();
                    continue;
                }
                current.AppendLine(line);
            }
            yield return current.ToString();
        }

        private static void AcquireAppLock(SqlConnection connection)
        {
            using var cmd = new SqlCommand("sp_getapplock", connection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = LockTimeoutMs / 1000 + 30,
            };
            cmd.Parameters.AddWithValue("@Resource", LockResource);
            cmd.Parameters.AddWithValue("@LockMode", "Exclusive");
            cmd.Parameters.AddWithValue("@LockOwner", "Session");
            cmd.Parameters.AddWithValue("@LockTimeout", LockTimeoutMs);
            SqlParameter result = cmd.Parameters.Add("@result", SqlDbType.Int);
            result.Direction = ParameterDirection.ReturnValue;
            cmd.ExecuteNonQuery();

            if (Convert.ToInt32(result.Value) < 0)
                throw new MigracionException("Otra aplicación (la API u otro SisUvex) está actualizando la base de datos. Espere unos minutos y reintente.");
        }

        private static void ReleaseAppLock(SqlConnection connection)
        {
            try
            {
                using var cmd = new SqlCommand("sp_releaseapplock", connection) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Resource", LockResource);
                cmd.Parameters.AddWithValue("@LockOwner", "Session");
                cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                // Al cerrar la conexión se libera automáticamente.
            }
        }

        // ------------------------------------------------------------------ versiones

        private static bool IsVersioned(MigrationManifestFile file)
        {
            return string.Equals(file.Type, "versioned", StringComparison.OrdinalIgnoreCase);
        }

        private static string NormalizeVersion(string version) => version.Trim().Replace('_', '.');

        private static int CompareVersions(string left, string right)
        {
            return FlywayVersionComparer.Instance.Compare(NormalizeVersion(left), NormalizeVersion(right));
        }

        private sealed record HistoryRow(int InstalledRank, string? Version, string Script, int? Checksum, bool Success);

        private sealed class FlywayVersionComparer : IComparer<string>
        {
            public static readonly FlywayVersionComparer Instance = new();

            public int Compare(string? x, string? y)
            {
                string[] left = (x ?? "").Split('.', StringSplitOptions.RemoveEmptyEntries);
                string[] right = (y ?? "").Split('.', StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < Math.Max(left.Length, right.Length); i++)
                {
                    string l = i < left.Length ? left[i] : "0";
                    string r = i < right.Length ? right[i] : "0";
                    int cmp = long.TryParse(l, out long ln) && long.TryParse(r, out long rn)
                        ? ln.CompareTo(rn)
                        : string.Compare(l, r, StringComparison.OrdinalIgnoreCase);
                    if (cmp != 0)
                        return cmp;
                }
                return 0;
            }
        }
    }
}
