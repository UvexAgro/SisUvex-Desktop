using System.Globalization;
using System.Text.RegularExpressions;

namespace SisUvex.Nomina.Employees.EmployeesCatalog
{
    /// <summary>
    /// Formato de CURP, RFC de persona física y número de IMSS.
    /// Un valor vacío se considera válido: esos campos son opcionales.
    /// </summary>
    internal static class ClsEmployeeFieldFormat
    {
        private static readonly Regex CurpRegex = new(
            @"^[A-ZÑ][AEIOUX][A-ZÑ]{2}\d{2}(0[1-9]|1[0-2])(0[1-9]|[12]\d|3[01])[HM](AS|BC|BS|CC|CL|CM|CS|CH|DF|DG|GT|GR|HG|JC|MC|MN|MS|NT|NL|OC|PL|QT|QR|SP|SL|SR|TC|TS|TL|VZ|YN|ZS|NE)[B-DF-HJ-NP-TV-Z]{3}[A-Z0-9]\d$",
            RegexOptions.CultureInvariant | RegexOptions.Compiled);

        private static readonly Regex RfcRegex = new(
            @"^[A-ZÑ&]{4}\d{6}[A-Z0-9]{3}$",
            RegexOptions.CultureInvariant | RegexOptions.Compiled);

        public static bool IsBlankOrValidCurp(string? value)
            => string.IsNullOrWhiteSpace(value) || IsValidCurp(value);

        public static bool IsBlankOrValidRfc(string? value)
            => string.IsNullOrWhiteSpace(value) || IsValidRfc(value);

        public static bool IsBlankOrValidImss(string? value)
            => string.IsNullOrWhiteSpace(value) || IsValidImss(value);

        public static bool IsValidCurp(string? value)
        {
            string curp = Normalize(value);
            return curp.Length == 18
                && CurpRegex.IsMatch(curp)
                && IsValidYyMmDd(curp.Substring(4, 6));
        }

        public static bool IsValidRfc(string? value)
        {
            string rfc = Normalize(value);
            return rfc.Length == 13
                && RfcRegex.IsMatch(rfc)
                && IsValidYyMmDd(rfc.Substring(4, 6));
        }

        /// <summary>El NSS del IMSS son 11 dígitos y el último es el verificador de Luhn.</summary>
        public static bool IsValidImss(string? value)
        {
            string imss = Normalize(value);
            if (imss.Length != 11 || !imss.All(char.IsAsciiDigit))
                return false;

            int sum = 0;
            bool doubleDigit = false;
            for (int i = imss.Length - 1; i >= 0; i--)
            {
                int digit = imss[i] - '0';
                if (doubleDigit)
                {
                    digit *= 2;
                    if (digit > 9)
                        digit -= 9;
                }

                sum += digit;
                doubleDigit = !doubleDigit;
            }

            return sum % 10 == 0;
        }

        private static string Normalize(string? value)
            => (value ?? string.Empty).Trim().ToUpperInvariant();

        private static bool IsValidYyMmDd(string yymmdd)
        {
            if (yymmdd.Length != 6
                || !int.TryParse(yymmdd[..2], NumberStyles.None, CultureInfo.InvariantCulture, out int year)
                || !int.TryParse(yymmdd[2..4], NumberStyles.None, CultureInfo.InvariantCulture, out int month)
                || !int.TryParse(yymmdd[4..6], NumberStyles.None, CultureInfo.InvariantCulture, out int day))
                return false;

            if (month is < 1 or > 12)
                return false;

            int fullYear = year <= DateTime.Today.Year % 100 ? 2000 + year : 1900 + year;
            return day >= 1 && day <= DateTime.DaysInMonth(fullYear, month);
        }
    }
}
