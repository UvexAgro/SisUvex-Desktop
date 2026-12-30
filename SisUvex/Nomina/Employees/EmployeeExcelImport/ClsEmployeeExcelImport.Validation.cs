using System.Data;
using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using SisUvex.Catalogos.Metods;
using SisUvex.Catalogos.Metods.ComboBoxes;
using SisUvex.Nomina.Employees.EmployeesCatalog;
using SisUvex.Nomina.Employees.IdEmployeesGenerator;

namespace SisUvex.Nomina.Employees.EmployeeExcelImport
{
    /// <summary>Contenido original de una celda del Excel.</summary>
    internal sealed record ExcelRawCell(string Text, DateTime? Date = null, double? Number = null);

    /// <summary>Fila de empleado leída del Excel, indexada por el nombre de la columna en BD.</summary>
    internal sealed class EmployeeExcelRow
    {
        public EmployeeExcelRow(int excelRowNumber) => ExcelRowNumber = excelRowNumber;

        public int ExcelRowNumber { get; }

        public Dictionary<string, ExcelRawCell?> Raw { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Valores ya convertidos (string, DateTime o int). Una celda vacía queda en null.</summary>
        public Dictionary<string, object?> Values { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Texto que se muestra en el grid.</summary>
        public Dictionary<string, string?> Display { get; } = new(StringComparer.OrdinalIgnoreCase);

        public string EmployeeLabel =>
            Display.TryGetValue(ClsEmployeeExcelImport.IdEmployeeColumn, out string? id) && !string.IsNullOrEmpty(id)
                ? id.ToUpperInvariant()
                : $"Fila {ExcelRowNumber}";
    }

    internal sealed record EmployeeImportError(
        EmployeeValidation Validation,
        string EmployeeLabel,
        int RowIndex,
        string? DbColumn,
        string? ColumnHeader,
        string Detail);

    internal sealed class EmployeeSheetData
    {
        public List<EmployeeExcelColumn> Columns { get; } = [];
        public List<EmployeeExcelRow> Rows { get; } = [];
        public List<string> MissingColumns { get; } = [];
        public List<string> IgnoredColumns { get; } = [];
        public bool IsSupportSheet { get; set; }
    }

    internal partial class ClsEmployeeExcelImport
    {
        private const string DateFormat = "dd/MM/yyyy";

        private static readonly string[] AcceptedDateFormats =
            ["dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy", "yyyy-MM-dd", "yyyy/MM/dd"];

        /// <summary>Origen de los catálogos de ids (mismos datos que usan los combos).</summary>
        internal Func<string, DataTable> CatalogProvider { get; set; } = key => ClsComboBoxes.GetCboCatalogDataTable(key);

        // ── Catálogos ───────────────────────────────────────────────────────

        /// <summary>Devuelve solo Column.id y Column.name del catálogo de la columna.</summary>
        internal List<(string Id, string Name)> GetCatalogValues(EmployeeExcelColumn column, bool onlyActives)
        {
            if (column.FixedValues != null)
                return column.FixedValues.ToList();

            List<(string, string)> values = [];
            if (column.Catalog == null)
                return values;

            DataTable? dt = CatalogProvider(column.Catalog);
            if (dt != null && dt.Rows.Count == 0)
                return values; // Un catálogo vacío en caché puede llegar sin columnas.

            if (dt == null || !dt.Columns.Contains(ClsObject.Column.id) || !dt.Columns.Contains(ClsObject.Column.name))
                throw new InvalidOperationException($"No se pudo cargar el catálogo de '{column.Header}'.");

            bool filterActives = onlyActives && dt.Columns.Contains(ClsObject.Column.active);
            foreach (DataRow row in dt.Rows)
            {
                if (filterActives && row[ClsObject.Column.active]?.ToString()?.Trim() != "1")
                    continue;

                string id = row[ClsObject.Column.id]?.ToString()?.Trim() ?? string.Empty;
                if (id.Length == 0)
                    continue;

                values.Add((id, row[ClsObject.Column.name]?.ToString()?.Trim() ?? string.Empty));
            }

            return values;
        }

        private static List<(string Id, string Name)> ReadFixedCombo(Action<ComboBox> load)
        {
            using ComboBox combo = new() { BindingContext = new BindingContext() };
            load(combo);

            List<(string, string)> values = [];
            if (combo.DataSource is DataTable dt)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string id = row[ClsObject.Column.id]?.ToString()?.Trim() ?? string.Empty;
                    if (id.Length > 0)
                        values.Add((id, row[ClsObject.Column.name]?.ToString()?.Trim() ?? string.Empty));
                }
            }

            return values;
        }

        // ── Validaciones ────────────────────────────────────────────────────

        internal List<EmployeeImportError> ValidateRows(EmployeeSheetData data)
        {
            List<EmployeeImportError> errors = [];

            Dictionary<string, Dictionary<string, string>> allowed = new(StringComparer.OrdinalIgnoreCase);
            foreach (EmployeeExcelColumn column in data.Columns.Where(c => c.HasSupportSheet))
            {
                Dictionary<string, string> ids = new(StringComparer.OrdinalIgnoreCase);
                foreach ((string id, _) in GetCatalogValues(column, onlyActives: false))
                    ids.TryAdd(id, id);
                allowed[column.DbColumn] = ids;
            }

            // El código se valida primero porque identifica al empleado en los demás errores.
            List<EmployeeExcelColumn> ordered = data.Columns.OrderBy(c => c.DbColumn == IdEmployeeColumn ? 0 : 1).ToList();

            for (int i = 0; i < data.Rows.Count; i++)
            {
                EmployeeExcelRow row = data.Rows[i];
                foreach (EmployeeExcelColumn column in ordered)
                {
                    row.Raw.TryGetValue(column.DbColumn, out ExcelRawCell? cell);
                    allowed.TryGetValue(column.DbColumn, out Dictionary<string, string>? ids);

                    (EmployeeValidation Validation, string Detail)? error =
                        ValidateCell(column, cell, ids, out object? value, out string? display);

                    row.Values[column.DbColumn] = error == null ? value : null;
                    row.Display[column.DbColumn] = display;

                    if (error != null)
                        errors.Add(new(error.Value.Validation, row.EmployeeLabel, i, column.DbColumn, column.Header, error.Value.Detail));
                }
            }

            EmployeeExcelColumn? idColumn = data.Columns.FirstOrDefault(c => c.DbColumn == IdEmployeeColumn);
            if (idColumn != null)
            {
                var duplicates = data.Rows
                    .Select((row, index) => (row, index))
                    .Where(x => x.row.Raw.TryGetValue(IdEmployeeColumn, out ExcelRawCell? c) && c != null)
                    .GroupBy(x => x.row.EmployeeLabel, StringComparer.OrdinalIgnoreCase)
                    .Where(g => g.Count() > 1);

                foreach (var group in duplicates)
                {
                    string detail = $"Código repetido en las filas {string.Join(", ", group.Select(x => x.row.ExcelRowNumber))}.";
                    foreach (var (row, index) in group)
                        errors.Add(new(EmployeeValidation.DuplicateId, row.EmployeeLabel, index, idColumn.DbColumn, idColumn.Header, detail));
                }
            }

            return errors;
        }

        private static (EmployeeValidation, string)? ValidateCell(
            EmployeeExcelColumn column,
            ExcelRawCell? cell,
            Dictionary<string, string>? allowedIds,
            out object? value,
            out string? display)
        {
            value = null;
            display = null;

            if (cell == null || string.IsNullOrWhiteSpace(cell.Text))
            {
                return column.Has(EmployeeValidation.NotNull)
                    ? (EmployeeValidation.NotNull, DescribeValidation(EmployeeValidation.NotNull).Hint)
                    : null;
            }

            string text = cell.Text.Trim();
            display = text;
            value = text;

            foreach (EmployeeValidation validation in column.Validations)
            {
                string hint = DescribeValidation(validation).Hint;
                switch (validation)
                {
                    case EmployeeValidation.MaxLength:
                        if (text.Length > column.MaxLength)
                            return (validation, $"Máximo {column.MaxLength} caracteres (tiene {text.Length}).");
                        break;

                    case EmployeeValidation.EmployeeId:
                        text = RestoreLeadingZeros(cell, text, column.MaxLength);
                        text = text.ToUpperInvariant();
                        display = text;
                        if (!ClsIdEmployeeGenerator.IsValidEmployeeId(text, out string message))
                            return (validation, message);
                        value = text;
                        break;

                    case EmployeeValidation.Date:
                        if (!TryReadDate(cell, text, out DateTime date))
                            return (validation, hint);
                        value = date;
                        display = date.ToString(DateFormat, CultureInfo.InvariantCulture);
                        break;

                    case EmployeeValidation.Integer:
                        if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int number))
                            return (validation, hint);
                        value = number;
                        if (column.MaxLength > 0)
                            display = number.ToString("D" + column.MaxLength, CultureInfo.InvariantCulture);
                        break;

                    case EmployeeValidation.Curp:
                    case EmployeeValidation.Rfc:
                    case EmployeeValidation.Nss:
                        if (validation == EmployeeValidation.Nss)
                            text = RestoreLeadingZeros(cell, text, column.MaxLength);
                        text = text.ToUpperInvariant();
                        display = text;
                        bool valid = validation switch
                        {
                            EmployeeValidation.Curp => ClsEmployeeFieldFormat.IsValidCurp(text),
                            EmployeeValidation.Rfc => ClsEmployeeFieldFormat.IsValidRfc(text),
                            _ => ClsEmployeeFieldFormat.IsValidImss(text)
                        };
                        if (!valid)
                            return (validation, hint);
                        value = text;
                        break;

                    case EmployeeValidation.Gender:
                    case EmployeeValidation.FixedList:
                    case EmployeeValidation.CatalogId:
                        if (allowedIds == null)
                            return (validation, hint);
                        if (!allowedIds.TryGetValue(text, out string? id)
                            && !allowedIds.TryGetValue(RestoreLeadingZeros(cell, text, column.MaxLength), out id))
                        {
                            return (validation, column.FixedValues != null
                                ? "Valores permitidos: " + string.Join(", ", column.FixedValues.Select(v => v.Id)) + "."
                                : $"El código '{text}' no existe en el catálogo de {column.Header}.");
                        }
                        value = id;
                        display = id;
                        break;
                }
            }

            return null;
        }

        /// <summary>Excel quita los ceros iniciales cuando la celda es numérica (0128 → 128).</summary>
        private static string RestoreLeadingZeros(ExcelRawCell cell, string text, int length)
            => cell.Number.HasValue && length > 0 && text.Length < length && text.All(char.IsAsciiDigit)
                ? text.PadLeft(length, '0')
                : text;

        private static bool TryReadDate(ExcelRawCell cell, string text, out DateTime date)
        {
            date = default;
            if (cell.Date.HasValue)
                date = cell.Date.Value.Date;
            else if (!DateTime.TryParseExact(text, AcceptedDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                return false;

            // Rango admitido por el tipo DATETIME de SQL Server.
            return date.Year >= 1753;
        }

        // ── Lectura de Excel (.xlsx con ClosedXML, .xls con NPOI) ───────────

        internal static List<string> ReadSheetNames(string filePath)
        {
            using FileStream stream = OpenShared(filePath);
            if (IsXls(filePath))
            {
                IWorkbook workbook = new HSSFWorkbook(stream);
                return Enumerable.Range(0, workbook.NumberOfSheets).Select(workbook.GetSheetName).ToList();
            }

            using XLWorkbook xlsx = new(stream);
            return xlsx.Worksheets.Select(ws => ws.Name).ToList();
        }

        internal static EmployeeSheetData ReadSheet(string filePath, string sheetName, IReadOnlyList<EmployeeExcelColumn> columns)
        {
            using FileStream stream = OpenShared(filePath);
            List<(int RowNumber, Dictionary<int, ExcelRawCell> Cells)> rows = IsXls(filePath) ? ReadXlsRows(stream, sheetName) : ReadXlsxRows(stream, sheetName);

            // Las hojas de apoyo también usan "Código" y "Nombre"; no deben leerse como empleados.
            if (rows.Count > 0
                && columns.Any(c => c.HasSupportSheet && NormalizeHeader(GetSupportSheetName(c)) == NormalizeHeader(sheetName))
                && rows[0].Cells.Values.Select(c => c.Text).SequenceEqual([ClsObject.Column.id, ClsObject.Column.name]))
            {
                return new EmployeeSheetData { IsSupportSheet = true };
            }

            return BuildSheetData(rows, columns);
        }

        private static bool IsXls(string filePath)
            => string.Equals(Path.GetExtension(filePath), ".xls", StringComparison.OrdinalIgnoreCase);

        private static FileStream OpenShared(string filePath)
            => new(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

        private static EmployeeSheetData BuildSheetData(
            List<(int RowNumber, Dictionary<int, ExcelRawCell> Cells)> rows,
            IReadOnlyList<EmployeeExcelColumn> columns)
        {
            EmployeeSheetData data = new();
            Dictionary<string, EmployeeExcelColumn> byHeader = new();
            foreach (EmployeeExcelColumn column in columns)
            {
                byHeader.TryAdd(NormalizeHeader(column.Header), column);
                byHeader.TryAdd(NormalizeHeader(column.DbColumn), column);
                foreach (string alias in column.Aliases)
                    byHeader.TryAdd(NormalizeHeader(alias), column);
            }

            List<(int Index, EmployeeExcelColumn Column)> map = [];
            if (rows.Count > 0)
            {
                foreach ((int index, ExcelRawCell cell) in rows[0].Cells.OrderBy(c => c.Key))
                {
                    if (byHeader.TryGetValue(NormalizeHeader(cell.Text), out EmployeeExcelColumn? column) && !data.Columns.Contains(column))
                    {
                        map.Add((index, column));
                        data.Columns.Add(column);
                    }
                    else
                    {
                        data.IgnoredColumns.Add(cell.Text);
                    }
                }
            }

            data.MissingColumns.AddRange(columns.Where(c => c.Required && !data.Columns.Contains(c)).Select(c => c.Header));
            if (data.MissingColumns.Count > 0)
                return data;

            foreach ((int rowNumber, Dictionary<int, ExcelRawCell> cells) in rows.Skip(1))
            {
                EmployeeExcelRow row = new(rowNumber);
                bool hasData = false;
                foreach ((int index, EmployeeExcelColumn column) in map)
                {
                    cells.TryGetValue(index, out ExcelRawCell? cell);
                    row.Raw[column.DbColumn] = cell;
                    hasData |= cell != null;
                }

                if (hasData)
                    data.Rows.Add(row);
            }

            return data;
        }

        private static List<(int, Dictionary<int, ExcelRawCell>)> ReadXlsxRows(Stream stream, string sheetName)
        {
            List<(int, Dictionary<int, ExcelRawCell>)> rows = [];
            using XLWorkbook workbook = new(stream);
            if (!workbook.Worksheets.TryGetWorksheet(sheetName, out IXLWorksheet? ws) || ws == null)
                return rows;

            foreach (IXLRow row in ws.RowsUsed(XLCellsUsedOptions.Contents))
            {
                Dictionary<int, ExcelRawCell> cells = [];
                foreach (IXLCell cell in row.CellsUsed(XLCellsUsedOptions.Contents))
                {
                    ExcelRawCell? raw = ReadXlsxCell(cell);
                    if (raw != null)
                        cells[cell.Address.ColumnNumber] = raw;
                }

                if (cells.Count > 0)
                    rows.Add((row.RowNumber(), cells));
            }

            return rows;
        }

        private static ExcelRawCell? ReadXlsxCell(IXLCell cell)
        {
            XLCellValue value;
            try { value = cell.Value; }
            catch { value = cell.CachedValue; }

            if (value.IsBlank) return null;
            if (value.IsDateTime) return FromDate(value.GetDateTime());
            if (value.IsNumber) return FromNumber(value.GetNumber());
            if (value.IsText) return FromText(value.GetText());
            return FromText(value.ToString());
        }

        private static List<(int, Dictionary<int, ExcelRawCell>)> ReadXlsRows(Stream stream, string sheetName)
        {
            List<(int, Dictionary<int, ExcelRawCell>)> rows = [];
            IWorkbook workbook = new HSSFWorkbook(stream);
            ISheet? sheet = workbook.GetSheet(sheetName);
            if (sheet == null)
                return rows;

            IFormulaEvaluator evaluator = workbook.GetCreationHelper().CreateFormulaEvaluator();
            for (int r = sheet.FirstRowNum; r <= sheet.LastRowNum; r++)
            {
                IRow? row = sheet.GetRow(r);
                if (row == null)
                    continue;

                Dictionary<int, ExcelRawCell> cells = [];
                foreach (ICell cell in row.Cells)
                {
                    ExcelRawCell? raw = ReadXlsCell(cell, evaluator);
                    if (raw != null)
                        cells[cell.ColumnIndex] = raw;
                }

                if (cells.Count > 0)
                    rows.Add((r + 1, cells));
            }

            return rows;
        }

        private static ExcelRawCell? ReadXlsCell(ICell cell, IFormulaEvaluator evaluator)
        {
            CellType type = cell.CellType;
            if (type == CellType.Formula)
            {
                try { evaluator.EvaluateFormulaCell(cell); }
                catch { /* Se usa el último valor calculado por Excel. */ }
                type = cell.CachedFormulaResultType;
            }

            switch (type)
            {
                case CellType.Numeric:
                    if (DateUtil.IsCellDateFormatted(cell) && cell.DateCellValue is DateTime date)
                        return FromDate(date);
                    return FromNumber(cell.NumericCellValue);
                case CellType.String:
                    return FromText(cell.StringCellValue);
                case CellType.Boolean:
                    return FromText(cell.BooleanCellValue.ToString());
                case CellType.Error:
                    return FromText("#ERROR");
                default:
                    return null;
            }
        }

        private static ExcelRawCell? FromText(string? text)
            => string.IsNullOrWhiteSpace(text) ? null : new ExcelRawCell(text.Trim());

        private static ExcelRawCell FromDate(DateTime date)
            => new(date.ToString(DateFormat, CultureInfo.InvariantCulture), Date: date);

        private static ExcelRawCell FromNumber(double number)
            => new(number.ToString("0.##########", CultureInfo.InvariantCulture), Number: number);

        /// <summary>Compara encabezados sin importar mayúsculas, acentos ni espacios repetidos.</summary>
        internal static string NormalizeHeader(string? header)
        {
            if (string.IsNullOrWhiteSpace(header))
                return string.Empty;

            StringBuilder sb = new();
            foreach (char c in header.Trim().Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            string clean = sb.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
            return string.Join(' ', clean.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
