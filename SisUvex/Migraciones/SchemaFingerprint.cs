using System.Data.SqlClient;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace SisUvex.Migraciones
{
    /// <summary>
    /// Huella del esquema "sisuvex-schema-fingerprint-v2": SHA-256 del resultado de verification/Export-Schema.sql.
    /// Copia de SchemaFingerprint de SisUvex-Api (y de schema_fingerprint.py): no cambiar la normalización
    /// en un solo lado, porque una base válida dejaría de reconocerse.
    /// </summary>
    public static class SchemaFingerprint
    {
        public const string Algorithm = "sisuvex-schema-fingerprint-v2";

        private static readonly string[] Fields =
        {
            "categoria", "esquema", "objeto", "objeto_padre", "orden_col", "columna",
            "tipo_dato", "longitud_precision", "nullable", "identidad", "es_pk",
            "es_fk", "fk_tabla_referenciada", "fk_columna_referenciada",
            "nombre_constraint", "definicion_objeto",
        };

        private static readonly string[] SortedFields = Fields.OrderBy(f => f, StringComparer.Ordinal).ToArray();

        private static readonly Regex Whitespace = new(@"\s+", RegexOptions.Compiled);

        public static string ComputeFromDatabase(SqlConnection connection, string exportSchemaSql)
        {
            using var command = new SqlCommand(exportSchemaSql, connection) { CommandTimeout = 0 };
            using var reader = command.ExecuteReader();
            do
            {
                if (reader.FieldCount < Fields.Length)
                    continue;

                var rows = new List<Dictionary<string, string?>>();
                while (reader.Read())
                {
                    var row = new Dictionary<string, string?>(StringComparer.Ordinal);
                    foreach (string field in Fields)
                        row[field] = ConvertFieldValue(reader[field]);
                    rows.Add(row);
                }
                return ComputeFromRows(rows);
            }
            while (reader.NextResult());

            throw new MigracionException("Export-Schema.sql no devolvió las 16 columnas esperadas.");
        }

        public static string ComputeFromRows(IEnumerable<IReadOnlyDictionary<string, string?>> rows)
        {
            var canonicalRows = new List<string>();
            foreach (var input in rows)
            {
                var row = Fields.ToDictionary(f => f, f => NormalizeValue(f, input.GetValueOrDefault(f)), StringComparer.Ordinal);

                if (row["categoria"] == "TABLA" && row["esquema"] == "dbo" && row["objeto"] == "flyway_schema_history")
                    continue;

                canonicalRows.Add(string.Join(";", SortedFields.Select(f =>
                    $"{f}={(row[f] is string value ? Convert.ToBase64String(Encoding.UTF8.GetBytes(value)) : "~")}")));
            }
            canonicalRows.Sort(StringComparer.Ordinal);

            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            hash.AppendData(Encoding.UTF8.GetBytes(Algorithm + "\n"));
            foreach (string line in canonicalRows)
                hash.AppendData(Encoding.UTF8.GetBytes(line + "\n"));

            return "sha256:" + Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
        }

        private static string? ConvertFieldValue(object value)
        {
            if (value is DBNull)
                return null;
            if (value is DateTime date)
                return date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        private static string? NormalizeValue(string field, string? raw)
        {
            // El script de Python lee el texto "NULL" del export como nulo.
            if (raw is null || raw == "NULL")
                return null;

            return field == "definicion_objeto" ? Whitespace.Replace(raw, " ").Trim() : raw.Trim();
        }
    }
}