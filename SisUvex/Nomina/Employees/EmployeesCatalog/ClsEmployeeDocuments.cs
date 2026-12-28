using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace SisUvex.Nomina.Employees.EmployeesCatalog
{
    /// <summary>
    /// Serializa y lee los documentos entregados en formato JSON compacto para Nom_Employees.v_observations (VARCHAR(250)).
    /// Ejemplo: {"d":["ine","curp","acta","nss","rfc","id","dom"],"o":"Pasaporte"}
    /// Si el campo contiene texto plano guardado antes de esta actualización, se carga en el apartado "Otro".
    /// </summary>
    internal sealed class ClsEmployeeDocuments
    {
        public const int MaxColumnLength = 250;

        // Peor caso con los 7 checkboxes marcados + clave "o": 57 caracteres fijos.
        // 180 deja margen suficiente incluso si el usuario escribe comillas o diagonales escapadas.
        public const int MaxOtherLength = 180;

        public const string KeyIne = "ine";
        public const string KeyCurp = "curp";
        public const string KeyBirthCert = "acta";
        public const string KeyNss = "nss";
        public const string KeyTaxStatus = "rfc";
        public const string KeyPhotoId = "id";
        public const string KeyAddressProof = "dom";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = false,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Latin1Supplement)
        };

        public bool Ine { get; set; }
        public bool Curp { get; set; }
        public bool BirthCert { get; set; }
        public bool Nss { get; set; }
        public bool TaxStatus { get; set; }
        public bool PhotoId { get; set; }
        public bool AddressProof { get; set; }
        public bool OtherChecked { get; set; }
        public string OtherText { get; set; } = string.Empty;

        public static ClsEmployeeDocuments Deserialize(string? raw)
        {
            ClsEmployeeDocuments result = new();
            if (string.IsNullOrWhiteSpace(raw))
                return result;

            string trimmed = raw.Trim();
            if (trimmed.StartsWith('{') && trimmed.EndsWith('}'))
            {
                try
                {
                    using JsonDocument doc = JsonDocument.Parse(trimmed);
                    JsonElement root = doc.RootElement;
                    if (root.ValueKind == JsonValueKind.Object)
                    {
                        bool hasD = root.TryGetProperty("d", out JsonElement dProp) && dProp.ValueKind == JsonValueKind.Array;
                        bool hasO = root.TryGetProperty("o", out JsonElement oProp) && oProp.ValueKind == JsonValueKind.String;

                        if (hasD || hasO)
                        {
                            if (hasD)
                            {
                                HashSet<string> keys = new(StringComparer.OrdinalIgnoreCase);
                                foreach (JsonElement item in dProp.EnumerateArray())
                                {
                                    if (item.ValueKind == JsonValueKind.String)
                                    {
                                        string? key = item.GetString()?.Trim();
                                        if (!string.IsNullOrEmpty(key))
                                            keys.Add(key);
                                    }
                                }

                                result.Ine = keys.Contains(KeyIne);
                                result.Curp = keys.Contains(KeyCurp);
                                result.BirthCert = keys.Contains(KeyBirthCert);
                                result.Nss = keys.Contains(KeyNss);
                                result.TaxStatus = keys.Contains(KeyTaxStatus);
                                result.PhotoId = keys.Contains(KeyPhotoId);
                                result.AddressProof = keys.Contains(KeyAddressProof);
                            }

                            if (hasO)
                            {
                                string other = oProp.GetString()?.Trim() ?? string.Empty;
                                result.OtherChecked = other.Length > 0;
                                result.OtherText = other;
                            }

                            return result;
                        }
                    }
                }
                catch (JsonException)
                {
                    // Texto antiguo que comienza/termina con llaves pero no es JSON válido.
                }
            }

            result.OtherChecked = true;
            result.OtherText = trimmed;
            return result;
        }

        public static string? Serialize(ClsEmployeeDocuments docs)
        {
            List<string> selected = new(7);
            if (docs.Ine) selected.Add(KeyIne);
            if (docs.Curp) selected.Add(KeyCurp);
            if (docs.BirthCert) selected.Add(KeyBirthCert);
            if (docs.Nss) selected.Add(KeyNss);
            if (docs.TaxStatus) selected.Add(KeyTaxStatus);
            if (docs.PhotoId) selected.Add(KeyPhotoId);
            if (docs.AddressProof) selected.Add(KeyAddressProof);

            string? other = docs.OtherChecked ? docs.OtherText?.Trim() : null;
            if (string.IsNullOrEmpty(other))
                other = null;

            if (selected.Count == 0 && other == null)
                return null;

            List<string>? d = selected.Count > 0 ? selected : null;
            string json = JsonSerializer.Serialize(new DocumentsPayload { D = d, O = other }, JsonOptions);

            if (json.Length <= MaxColumnLength || other == null)
                return json;

            // Si un texto heredado + los checkboxes excede 250 caracteres, recorta solo "o" para no romper el JSON.
            int low = 0;
            int high = other.Length;
            string best = JsonSerializer.Serialize(new DocumentsPayload { D = d, O = null }, JsonOptions);

            while (low <= high)
            {
                int mid = (low + high) / 2;
                string? candidateOther = mid > 0 ? other[..mid].TrimEnd() : null;
                if (string.IsNullOrEmpty(candidateOther))
                    candidateOther = null;

                string candidateJson = JsonSerializer.Serialize(new DocumentsPayload { D = d, O = candidateOther }, JsonOptions);
                if (candidateJson.Length <= MaxColumnLength)
                {
                    best = candidateJson;
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            return best;
        }

        private sealed class DocumentsPayload
        {
            [JsonPropertyName("d")]
            public List<string>? D { get; set; }

            [JsonPropertyName("o")]
            public string? O { get; set; }
        }
    }
}
