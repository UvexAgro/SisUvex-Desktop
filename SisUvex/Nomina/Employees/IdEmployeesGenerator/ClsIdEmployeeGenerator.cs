using SisUvex.Catalogos.Metods.Querys;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SisUvex.Nomina.Employees.IdEmployeesGenerator
{
    internal class ClsIdEmployeeGenerator
    {
        private const int EmployeeIdLength = 6;
        private const int PrefixLength = 5;
        private const int MaxPrefix = 99999;

        public string LastIdEmployee()
        {
            const string defaultId = "000001";

            string lastId = ClsQuerysDB.GetData("SELECT TOP (1) id_employee FROM nom_employees order by d_create desc, id_employee desc");

            return string.IsNullOrWhiteSpace(lastId) ? defaultId : lastId.Trim();
        }

        /// <summary>
        /// Calcula el siguiente código interno de 6 dígitos (prefijo de 5 dígitos + 1 + dígito verificador Luhn)
        /// a partir de un código de empleado anterior (ej. "310391" -> "310409").
        /// </summary>
        public string GetNextEmployeeId(string lastIdEmployee)
        {
            if (string.IsNullOrWhiteSpace(lastIdEmployee))
                return string.Empty;

            string trimmed = lastIdEmployee.Trim().ToUpperInvariant();

            if (!IsInternalEmployeeId(trimmed))
                return trimmed;

            int prefix = ParseInitialPrefix(trimmed);
            int nextPrefix = prefix < MaxPrefix ? prefix + 1 : MaxPrefix;
            string nextPrefixStr = nextPrefix.ToString($"D{PrefixLength}");
            int luhnDigit = CalculateLuhnCheckDigit(nextPrefixStr);

            return $"{nextPrefixStr}{luhnDigit}";
        }

        public static bool IsInternalEmployeeId(string? employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
                return false;

            string trimmed = employeeId.Trim();
            return trimmed.Length <= EmployeeIdLength && trimmed.All(char.IsAsciiDigit);
        }

        /// <summary>
        /// Valida un código de alta con las mismas reglas del generador:
        /// 6 caracteres; si es numérico, el último dígito debe cumplir Luhn;
        /// si es externo, letras al inicio y después solo dígitos.
        /// </summary>
        public static bool IsValidEmployeeId(string? employeeId, out string message)
        {
            message = string.Empty;

            if (string.IsNullOrWhiteSpace(employeeId))
            {
                message = "Ingresar el código del empleado (6 caracteres).";
                return false;
            }

            string trimmed = employeeId.Trim().ToUpperInvariant();
            if (trimmed.Length != EmployeeIdLength)
            {
                message = "El código del empleado debe tener 6 caracteres.";
                return false;
            }

            if (trimmed.All(char.IsAsciiDigit))
            {
                if (!IsValidLuhnEmployeeId(trimmed))
                {
                    message = "El código del empleado no es válido para el dígito verificador.";
                    return false;
                }

                return true;
            }

            if (!char.IsAsciiLetter(trimmed[0]))
            {
                message = "El código del empleado debe ser numérico o iniciar con letras seguidas de dígitos (ej. MC0001).";
                return false;
            }

            int prefixLen = 0;
            while (prefixLen < trimmed.Length && char.IsAsciiLetter(trimmed[prefixLen]))
                prefixLen++;

            if (prefixLen >= EmployeeIdLength || !trimmed[prefixLen..].All(char.IsAsciiDigit))
            {
                message = "Para empleados externos, después de las letras del prefijo solo pueden ir dígitos (ej. MC0001 o MCPR01).";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Un código interno de 6 dígitos es válido cuando el último dígito coincide con Luhn de los primeros 5.
        /// </summary>
        public static bool IsValidLuhnEmployeeId(string? employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
                return false;

            string trimmed = employeeId.Trim();
            if (trimmed.Length != EmployeeIdLength || !trimmed.All(char.IsAsciiDigit))
                return false;

            int expected = CalculateLuhnCheckDigit(trimmed[..PrefixLength]);
            return trimmed[PrefixLength] - '0' == expected;
        }

        /// <summary>
        /// Genera un listado de códigos de empleado disponibles de 6 caracteres a partir del código indicado:
        /// - Empleados internos (solo dígitos): comienza desde el prefijo de 5 dígitos indicado (inclusive) + dígito verificador Luhn,
        ///   omitiendo cualquier prefijo de 5 dígitos ya registrado en Nom_Employees.
        /// - Empleados externos (inician con prefijo alfabético, ej. "MC0001" o "MCPR01"): busca el máximo numérico existente para ese prefijo
        ///   y genera consecutivos a partir de máximo + 1 sin superar los 6 caracteres.
        /// </summary>
        /// <param name="idEmployeeBegin">Código de empleado inicial (numérico de hasta 6 dígitos o prefijo alfabético + secuencia, ej. "310409", "MC0001", "MCPR01").</param>
        /// <param name="cantIdGenerate">Cantidad de códigos disponibles a generar.</param>
        /// <returns>Lista de códigos de empleado disponibles de 6 caracteres ordenados de menor a mayor.</returns>
        public List<string> ListGenerateIdAvailable(string idEmployeeBegin, int cantIdGenerate)
        {
            if (cantIdGenerate <= 0)
                return new List<string>();

            if (string.IsNullOrWhiteSpace(idEmployeeBegin))
                throw new ArgumentException("El código de empleado inicial no puede estar vacío.", nameof(idEmployeeBegin));

            string trimmed = idEmployeeBegin.Trim().ToUpperInvariant();

            if (trimmed.Length > EmployeeIdLength)
                throw new ArgumentException("El código de empleado inicial debe tener máximo 6 caracteres.", nameof(idEmployeeBegin));

            if (trimmed.All(char.IsAsciiDigit))
                return ListGenerateInternalIds(trimmed, cantIdGenerate);

            if (char.IsAsciiLetter(trimmed[0]))
            {
                string alphaPrefix = ExtractExternalAlphaPrefix(trimmed);
                return ListGenerateExternalIds(alphaPrefix, cantIdGenerate);
            }

            throw new ArgumentException(
                "El código de empleado inicial debe ser numérico (ej. 310409) o iniciar con letras seguidas opcionalmente de dígitos (ej. MC0001).",
                nameof(idEmployeeBegin));
        }

        private static List<string> ListGenerateInternalIds(string numericIdBegin, int cantIdGenerate)
        {
            List<string> availableIds = new List<string>();

            int startPrefix = ParseInitialPrefix(numericIdBegin);

            if (startPrefix > MaxPrefix)
                return availableIds;

            string startPrefixStr = startPrefix.ToString($"D{PrefixLength}");

            const string query = @" ;WITH Digits(n) AS (
                                        SELECT 0 UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4
                                        UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9
                                    ),
                                    Numbers AS (
                                        SELECT
                                            (d4.n * 10000 + d3.n * 1000 + d2.n * 100 + d1.n * 10 + d0.n) AS num,
                                            RIGHT('00000' + CAST(d4.n * 10000 + d3.n * 1000 + d2.n * 100 + d1.n * 10 + d0.n AS VARCHAR(5)), 5) AS prefix
                                        FROM Digits d4
                                        CROSS JOIN Digits d3
                                        CROSS JOIN Digits d2
                                        CROSS JOIN Digits d1
                                        CROSS JOIN Digits d0
                                        WHERE d4.n >= @startPrefix / 10000
                                    ),
                                    ExistingPrefixes AS (
                                        SELECT DISTINCT LEFT(id_employee, 5) AS prefix
                                        FROM Nom_Employees
                                        WHERE id_employee >= CAST(@startPrefixStr AS VARCHAR(5))
                                          AND id_employee LIKE '[0-9][0-9][0-9][0-9][0-9]%'
                                    )
                                    SELECT TOP (@cant) n.prefix
                                    FROM Numbers n
                                    LEFT JOIN ExistingPrefixes e ON e.prefix = n.prefix
                                    WHERE n.num >= @startPrefix
                                      AND e.prefix IS NULL
                                    ORDER BY n.num ASC;";

            var parameters = new Dictionary<string, object>
            {
                { "@startPrefix", startPrefix },
                { "@startPrefixStr", startPrefixStr },
                { "@cant", cantIdGenerate }
            };

            DataTable dtAvailablePrefixes = ClsQuerysDB.ExecuteParameterizedQuery(query, parameters);

            availableIds.Capacity = dtAvailablePrefixes.Rows.Count;

            foreach (DataRow row in dtAvailablePrefixes.Rows)
            {
                string? prefix = row["prefix"]?.ToString()?.Trim();
                if (string.IsNullOrEmpty(prefix) || prefix.Length != PrefixLength)
                    continue;

                int luhnDigit = CalculateLuhnCheckDigit(prefix);
                availableIds.Add($"{prefix}{luhnDigit}");
            }

            return availableIds;
        }

        private static List<string> ListGenerateExternalIds(string alphaPrefix, int cantIdGenerate)
        {
            List<string> availableIds = new List<string>();

            int prefixLen = alphaPrefix.Length;
            int numericLength = EmployeeIdLength - prefixLen;
            int maxSequence = (int)Math.Pow(10, numericLength) - 1;

            const string query = @" SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(RTRIM(id_employee), @prefixLen + 1, 6) AS INT)), 0) AS MaxSeq
                                    FROM Nom_Employees
                                    WHERE LEFT(id_employee, @prefixLen) = CAST(@prefix AS VARCHAR(6))
                                      AND LEN(RTRIM(id_employee)) > @prefixLen
                                      AND SUBSTRING(RTRIM(id_employee), @prefixLen + 1, 6) NOT LIKE '%[^0-9]%';";

            var parameters = new Dictionary<string, object>
            {
                { "@prefix", alphaPrefix },
                { "@prefixLen", prefixLen }
            };

            DataTable dtMax = ClsQuerysDB.ExecuteParameterizedQuery(query, parameters);

            if (dtMax.Rows.Count == 0)
                return availableIds;

            int currentMax = Convert.ToInt32(dtMax.Rows[0]["MaxSeq"]);
            int startSeq = currentMax + 1;

            if (startSeq > maxSequence)
                return availableIds;

            int countToGenerate = Math.Min(cantIdGenerate, maxSequence - startSeq + 1);
            string numberFormat = $"D{numericLength}";
            availableIds.Capacity = countToGenerate;

            for (int i = 0; i < countToGenerate; i++)
            {
                int nextSeq = startSeq + i;
                availableIds.Add($"{alphaPrefix}{nextSeq.ToString(numberFormat)}");
            }

            return availableIds;
        }

        private static string ExtractExternalAlphaPrefix(string normalizedExternalId)
        {
            int prefixLen = 0;
            while (prefixLen < normalizedExternalId.Length && char.IsAsciiLetter(normalizedExternalId[prefixLen]))
            {
                prefixLen++;
            }

            if (prefixLen == 0 || prefixLen >= EmployeeIdLength)
                throw new ArgumentException(
                    "El prefijo alfabético debe tener entre 1 y 5 letras para dejar espacio a la secuencia numérica (máximo 6 caracteres en total).",
                    nameof(normalizedExternalId));

            string numericSuffix = normalizedExternalId.Substring(prefixLen);
            if (!numericSuffix.All(char.IsAsciiDigit))
                throw new ArgumentException(
                    "Para empleados externos, después de las letras del prefijo solo pueden ir dígitos numéricos (ej. MC0001 o MCPR01).",
                    nameof(normalizedExternalId));

            return normalizedExternalId.Substring(0, prefixLen);
        }

        private static int ParseInitialPrefix(string idEmployeeBegin)
        {
            string normalized = idEmployeeBegin.PadLeft(EmployeeIdLength, '0');
            return int.Parse(normalized.Substring(0, PrefixLength));
        }

        /// <summary>
        /// Calcula el dígito verificador mediante el algoritmo de Luhn (módulo 10) para una secuencia numérica.
        /// </summary>
        public static int CalculateLuhnCheckDigit(string digits)
        {
            if (string.IsNullOrEmpty(digits) || !digits.All(char.IsAsciiDigit))
                throw new ArgumentException("La secuencia debe contener únicamente dígitos.", nameof(digits));

            int sum = 0;
            bool doubleDigit = true;

            for (int i = digits.Length - 1; i >= 0; i--)
            {
                int digit = digits[i] - '0';

                if (doubleDigit)
                {
                    digit *= 2;
                    if (digit > 9)
                        digit -= 9;
                }

                sum += digit;
                doubleDigit = !doubleDigit;
            }

            return (10 - (sum % 10)) % 10;
        }
    }
}
