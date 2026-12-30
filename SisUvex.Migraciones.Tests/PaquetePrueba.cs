using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SisUvex.Migraciones.Tests
{
    /// <summary>Paquete pequeño con el formato de Publish-DbPackage.ps1, para no depender del esquema real en cada caso.</summary>
    internal sealed class PaquetePrueba : IDisposable
    {
        public const string Baseline = "20260101.0000";
        public const string Bootstrap = "CREATE TABLE dbo.Cliente (id INT NOT NULL CONSTRAINT PK_Cliente PRIMARY KEY);\nGO\nCREATE VIEW dbo.vw_Cliente AS SELECT id FROM dbo.Cliente;\nGO\n";

        // Huella del esquema que crea Bootstrap; la calcula PruebasBaseDatos sobre una base real.
        public string Huella { get; set; } = "sha256:" + new string('0', 64);
        public string DesktopMin { get; set; } = "1.0.0";
        public string DesktopMax { get; set; } = "1.0.0";
        public string Ruta { get; } = Path.Combine(Path.GetTempPath(), "sisuvex-paquete-" + Guid.NewGuid().ToString("N"));

        private readonly List<(string Archivo, string Tipo, string? Version, string Descripcion)> _archivos = new();
        private string _target = Baseline;

        public PaquetePrueba()
        {
            foreach (string carpeta in new[] { "migrations", "bootstrap", "verification" })
                Directory.CreateDirectory(Path.Combine(Ruta, carpeta));
            File.Copy(Path.Combine(AppContext.BaseDirectory, "DatabaseMigrations", "verification", "Export-Schema.sql"),
                Path.Combine(Ruta, "verification", "Export-Schema.sql"));
            File.WriteAllText(Path.Combine(Ruta, "bootstrap", "Base.sql"), Bootstrap);
            Versionada(Baseline, "base", "SELECT 1;");
        }

        public PaquetePrueba Versionada(string version, string descripcion, string sql)
        {
            Agregar($"V{version.Replace('.', '_')}__{descripcion}.sql", "versioned", version, descripcion, sql);
            _target = version;
            return this;
        }

        public PaquetePrueba Repetible(string nombre, string sql)
        {
            Agregar($"R__{nombre}.sql", "repeatable", null, nombre, sql);
            return this;
        }

        private void Agregar(string archivo, string tipo, string? version, string descripcion, string sql)
        {
            File.WriteAllText(Path.Combine(Ruta, "migrations", archivo), sql, new UTF8Encoding(false));
            _archivos.RemoveAll(a => a.Archivo == archivo);
            _archivos.Add((archivo, tipo, version, descripcion));
        }

        public PaquetePrueba Escribir()
        {
            var manifest = new
            {
                packageFormatVersion = 1,
                packageId = "sisuvex-db-migrations",
                releaseId = "db-prueba",
                baselineVersion = Baseline,
                baselineDescription = "Baseline_prueba",
                targetVersion = _target,
                flyway = new { table = "flyway_schema_history", defaultSchema = "dbo" },
                baseline = new
                {
                    schemaFingerprintAlgorithm = SchemaFingerprint.Algorithm,
                    schemaFingerprint = Huella,
                    bootstrapScript = "bootstrap/Base.sql",
                    bootstrapSha256 = Sha256("bootstrap/Base.sql"),
                },
                compatibility = new { desktop = new { min = DesktopMin, max = DesktopMax } },
                verification = new[] { new { path = "verification/Export-Schema.sql", sha256 = Sha256("verification/Export-Schema.sql") } },
                files = _archivos.Select(a => new
                {
                    path = "migrations/" + a.Archivo,
                    file = a.Archivo,
                    type = a.Tipo,
                    version = a.Version,
                    description = a.Descripcion,
                    sha256 = Sha256("migrations/" + a.Archivo),
                }),
            };
            File.WriteAllText(Path.Combine(Ruta, "manifest.json"), JsonSerializer.Serialize(manifest));
            return this;
        }

        private string Sha256(string relativa)
        {
            return Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(Ruta, relativa)))).ToLowerInvariant();
        }

        public void Dispose() => Directory.Delete(Ruta, true);
    }
}