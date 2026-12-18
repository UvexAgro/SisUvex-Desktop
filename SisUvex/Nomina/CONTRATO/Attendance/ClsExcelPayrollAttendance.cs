using ClosedXML.Excel;
using System.Data;
using System.Diagnostics;

namespace SisUvex.Nomina.CONTRATO.Attendance
{
    internal sealed class ClsExcelPayrollAttendance
    {
        public const string SheetAnotador = "Asistencia por Anotador";
        public const string SheetCuadrilla = "Asistencia por Cuadrilla";
        public const string SheetConcentrado = "Concentrado";
        public const string SheetResumen = "Resumen";
        public const string SheetData = "DATA";

        private const int StartCol = 2;

        private static readonly XLColor ColorHeader = XLColor.FromHtml("#538DD5");
        private static readonly XLColor ColorTableHeader = XLColor.FromHtml("#8DB4E2");
        private static readonly XLColor ColorValueCell = XLColor.FromHtml("#C5DFB4");
        private static readonly XLColor ColorGroupHeader = XLColor.FromHtml("#D9E1F2");
        private static readonly XLColor ColorTotal = XLColor.FromHtml("#FFF2CC");
        private static readonly XLColor ColorEvenRow = XLColor.FromHtml("#E8F0F7");
        private static readonly XLColor ColorTabData = XLColor.FromHtml("#BCE292");

        public void Generate(AttendanceReport report, AttendanceExcelSelection selection)
        {
            string fileName = GetFileReportName(report);
            string? filePath = GetFolderPath(fileName);
            if (filePath == null)
                return;

            if (IsFileLocked(filePath))
            {
                MessageBox.Show(
                    $"El archivo '{filePath}' está abierto.\n\nCiérralo antes de generar el reporte.",
                    "Asistencia contrato",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var writeErrors = new List<string>();
            using var workbook = new XLWorkbook();
            IXLWorksheet? firstSheet = null;

            TryWrite(selection.PorAnotador, SheetAnotador, () => WriteByAnotador(workbook, report), ref firstSheet, writeErrors);
            TryWrite(selection.PorCuadrilla, SheetCuadrilla, () => WriteByWorkGroup(workbook, report), ref firstSheet, writeErrors);
            TryWrite(selection.Concentrado, SheetConcentrado, () => WriteConcentrado(workbook, report), ref firstSheet, writeErrors);
            TryWrite(selection.Resumen, SheetResumen, () => WriteResumen(workbook, report), ref firstSheet, writeErrors);

            if (firstSheet == null)
            {
                MessageBox.Show(
                    "No se pudo generar ninguna hoja de reporte seleccionada.\n\n" + string.Join("\n", writeErrors),
                    "Asistencia contrato",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                AddDataSheet(workbook, report);
            }
            catch (Exception ex)
            {
                writeErrors.Add($"{SheetData}: {ex.Message}");
            }

            SetActiveSheet(workbook, firstSheet);
            workbook.SaveAs(filePath);

            if (writeErrors.Count > 0)
            {
                MessageBox.Show(
                    "El archivo se generó, pero algunas hojas no pudieron crearse:\n\n" + string.Join("\n", writeErrors),
                    "Asistencia contrato",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            if (MessageBox.Show(
                    "Reporte en Excel generado correctamente.\n\n¿Deseas abrir el archivo?",
                    "Asistencia contrato",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information) == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true,
                });
            }
        }

        private static void TryWrite(
            bool selected,
            string sheetName,
            Func<IXLWorksheet> write,
            ref IXLWorksheet? firstSheet,
            List<string> writeErrors)
        {
            if (!selected) return;

            try
            {
                IXLWorksheet sheet = write();
                firstSheet ??= sheet;
            }
            catch (Exception ex)
            {
                writeErrors.Add($"{sheetName}: {ex.Message}");
            }
        }

        private static IXLWorksheet WriteByAnotador(XLWorkbook workbook, AttendanceReport report)
        {
            IXLWorksheet ws = AddSheet(workbook, SheetAnotador, "#0070C0");
            int totalCols = 4 + report.Days.Count + 1;
            int row = WriteFiltersHeader(ws, report.FiltersText, totalCols);

            foreach (IGrouping<AttendanceGroupKey, AttendanceEmployee> group in AttendanceGrouping.ByAnotador(report.ByAnotador))
            {
                row = WriteGroupTitle(
                    ws,
                    row,
                    $"{group.Key.Contratista} - {group.Key.Cuadrilla} ({group.Key.Anotador})",
                    totalCols);
                row = WriteEmployeeBlock(ws, row, group, report.Days, includeGroupColumns: false);
                row += 2;
            }

            SetAttendanceWidths(ws, report.Days.Count, new[] { 8, 14, 42, 12 });
            return ws;
        }

        private static IXLWorksheet WriteByWorkGroup(XLWorkbook workbook, AttendanceReport report)
        {
            IXLWorksheet ws = AddSheet(workbook, SheetCuadrilla, "#E46C0A");
            int totalCols = 4 + report.Days.Count + 1;
            int row = WriteFiltersHeader(ws, report.FiltersText, totalCols);

            foreach (IGrouping<AttendanceGroupKey, AttendanceEmployee> group in AttendanceGrouping.ByWorkGroup(report.ByWorkGroup))
            {
                row = WriteGroupTitle(ws, row, $"{group.Key.Contratista} - {group.Key.Cuadrilla}", totalCols);
                row = WriteEmployeeBlock(ws, row, group, report.Days, includeGroupColumns: false);
                row += 2;
            }

            SetAttendanceWidths(ws, report.Days.Count, new[] { 8, 14, 42, 12 });
            return ws;
        }

        private static IXLWorksheet WriteConcentrado(XLWorkbook workbook, AttendanceReport report)
        {
            IXLWorksheet ws = AddSheet(workbook, SheetConcentrado, "#548235");
            int totalCols = 6 + report.Days.Count + 1;
            int row = WriteFiltersHeader(ws, report.FiltersText, totalCols);
            row = WriteEmployeeBlock(ws, row, report.ByWorkGroup, report.Days, includeGroupColumns: true);
            SetAttendanceWidths(ws, report.Days.Count, new[] { 24, 22, 8, 14, 42, 12 });
            return ws;
        }

        private static IXLWorksheet WriteResumen(XLWorkbook workbook, AttendanceReport report)
        {
            IXLWorksheet ws = AddSheet(workbook, SheetResumen, "#7030A0");
            string[] headers = { "CONTRATISTA", "CUADRILLA", "ANOTADOR", "NUMERO", "CODIGO", "NOMBRE", "LP", "TOTAL" };
            int totalCols = headers.Length;
            int row = WriteFiltersHeader(ws, report.FiltersText, totalCols);

            int headerRow = row;
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(headerRow, StartCol + i).Value = headers[i];

            StyleHeader(ws.Range(headerRow, StartCol, headerRow, StartCol + totalCols - 1));
            row++;

            int grandTotal = 0;
            int index = 0;
            foreach (AttendanceEmployee employee in report.ByAnotador)
            {
                int total = employee.CountOn(report.Days);
                grandTotal += total;
                XLColor rowBack = index % 2 == 0 ? XLColor.White : ColorEvenRow;

                ws.Cell(row, StartCol).Value = employee.Contratista;
                ws.Cell(row, StartCol + 1).Value = employee.Cuadrilla;
                ws.Cell(row, StartCol + 2).Value = employee.Anotador;
                ws.Cell(row, StartCol + 3).Value = employee.Numero;
                ws.Cell(row, StartCol + 4).Value = employee.Codigo;
                ws.Cell(row, StartCol + 5).Value = employee.Nombre;
                ws.Cell(row, StartCol + 6).Value = employee.Lp;

                var totalCell = ws.Cell(row, StartCol + 7);
                totalCell.Value = total;
                totalCell.Style.Font.SetBold();
                totalCell.Style.Fill.SetBackgroundColor(ColorTotal);
                totalCell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                ws.Range(row, StartCol, row, StartCol + 6).Style.Fill.SetBackgroundColor(rowBack);
                ws.Range(row, StartCol + 3, row, StartCol + 4).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(row, StartCol + 6).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Range(row, StartCol, row, StartCol + totalCols - 1).Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                    .Border.SetInsideBorder(XLBorderStyleValues.Thin);

                row++;
                index++;
            }

            ws.Cell(row, StartCol).Value = "TOTAL";
            ws.Range(row, StartCol, row, StartCol + 6).Merge();
            var grandCell = ws.Cell(row, StartCol + 7);
            grandCell.Value = grandTotal;
            ws.Range(row, StartCol, row, StartCol + totalCols - 1).Style
                .Font.SetBold()
                .Fill.SetBackgroundColor(ColorTotal)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);

            ws.Column(StartCol).Width = 24;
            ws.Column(StartCol + 1).Width = 22;
            ws.Column(StartCol + 2).Width = 22;
            ws.Column(StartCol + 3).Width = 12;
            ws.Column(StartCol + 4).Width = 14;
            ws.Column(StartCol + 5).Width = 42;
            ws.Column(StartCol + 6).Width = 12;
            ws.Column(StartCol + 7).Width = 12;
            return ws;
        }

        private static int WriteEmployeeBlock(
            IXLWorksheet ws,
            int row,
            IEnumerable<AttendanceEmployee> employees,
            List<DateTime> days,
            bool includeGroupColumns)
        {
            string[] fixedHeaders = includeGroupColumns
                ? new[] { "CONTRATISTA", "CUADRILLA", "No.", "Código", "Nombre", "LP" }
                : new[] { "No.", "Código", "Nombre", "LP" };

            int headerDateRow = row;
            int dataRow = WriteTwoRowHeaders(ws, row, fixedHeaders, days);
            int lastCol = StartCol + fixedHeaders.Length + days.Count;

            foreach (AttendanceEmployee employee in employees)
            {
                int col = StartCol;
                if (includeGroupColumns)
                {
                    ws.Cell(dataRow, col++).Value = employee.Contratista;
                    ws.Cell(dataRow, col++).Value = employee.Cuadrilla;
                }

                ws.Cell(dataRow, col).Value = employee.Numero;
                ws.Cell(dataRow, col).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(dataRow, col + 1).Value = employee.Codigo;
                ws.Cell(dataRow, col + 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(dataRow, col + 2).Value = employee.Nombre;
                ws.Cell(dataRow, col + 3).Value = employee.Lp;
                ws.Cell(dataRow, col + 3).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                WriteAttendanceCells(ws, dataRow, col + 4, employee, days);
                dataRow++;
            }

            int lastDataRow = Math.Max(headerDateRow + 1, dataRow - 1);
            ws.Range(headerDateRow, StartCol, lastDataRow, lastCol).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);

            ApplyDayHeaderFormats(ws, headerDateRow, StartCol + fixedHeaders.Length, days);
            return dataRow;
        }

        /// <summary>
        /// Encabezados de día con valor de fecha real. Arriba dd-MMM y abajo ddd,
        /// para que Excel los muestre según el idioma del equipo.
        /// </summary>
        private static void ApplyDayHeaderFormats(IXLWorksheet ws, int headerDateRow, int firstDayCol, List<DateTime> days)
        {
            int col = firstDayCol;
            foreach (DateTime day in days)
            {
                DateTime date = day.Date;

                IXLCell dateCell = ws.Cell(headerDateRow, col);
                dateCell.Value = date;
                dateCell.Style.DateFormat.Format = "dd-MMM";

                IXLCell dayNameCell = ws.Cell(headerDateRow + 1, col);
                dayNameCell.Value = date;
                dayNameCell.Style.DateFormat.Format = "ddd";

                col++;
            }
        }

        private static int WriteTwoRowHeaders(IXLWorksheet ws, int row, string[] fixedHeaders, List<DateTime> days)
        {
            int headerDate = row;
            int headerDay = row + 1;

            for (int i = 0; i < fixedHeaders.Length; i++)
            {
                ws.Cell(headerDate, StartCol + i).Value = fixedHeaders[i];
                ws.Range(headerDate, StartCol + i, headerDay, StartCol + i).Merge();
            }

            int col = StartCol + fixedHeaders.Length + days.Count;

            ws.Cell(headerDate, col).Value = "Total";
            ws.Range(headerDate, col, headerDay, col).Merge();

            StyleHeader(ws.Range(headerDate, StartCol, headerDay, col));
            ws.Row(headerDate).Height = 18;
            ws.Row(headerDay).Height = 18;
            return headerDay + 1;
        }

        private static void WriteAttendanceCells(
            IXLWorksheet ws,
            int row,
            int col,
            AttendanceEmployee employee,
            List<DateTime> days)
        {
            foreach (DateTime day in days)
            {
                if (employee.Days.Contains(day))
                {
                    IXLCell cell = ws.Cell(row, col);
                    cell.Value = AttendanceColumns.Mark;
                    cell.Style.Font.SetBold();
                    cell.Style.Fill.SetBackgroundColor(ColorValueCell);
                    cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                }

                col++;
            }

            IXLCell total = ws.Cell(row, col);
            total.Value = employee.CountOn(days);
            total.Style.Font.SetBold();
            total.Style.Fill.SetBackgroundColor(ColorTotal);
            total.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        }

        private static int WriteFiltersHeader(IXLWorksheet ws, string filtersText, int totalCols)
        {
            ws.Cell(2, StartCol).Value = filtersText;
            IXLRange range = ws.Range(2, StartCol, 2, StartCol + totalCols - 1);
            range.Merge();
            range.Style.Font.SetBold();
            range.Style.Font.SetFontColor(XLColor.White);
            range.Style.Fill.SetBackgroundColor(ColorHeader);
            range.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
            return 4;
        }

        private static int WriteGroupTitle(IXLWorksheet ws, int row, string title, int totalCols)
        {
            ws.Cell(row, StartCol).Value = title;
            IXLRange range = ws.Range(row, StartCol, row, StartCol + totalCols - 1);
            range.Merge();
            range.Style.Font.SetBold();
            range.Style.Fill.SetBackgroundColor(ColorGroupHeader);
            range.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
            return row + 1;
        }

        private static void StyleHeader(IXLRange range)
        {
            range.Style.Font.SetBold();
            range.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            range.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            range.Style.Alignment.SetWrapText(true);
            range.Style.Fill.SetBackgroundColor(ColorTableHeader);
            range.Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            range.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);
        }

        private static void SetAttendanceWidths(IXLWorksheet ws, int dayCount, int[] fixedWidths)
        {
            for (int i = 0; i < fixedWidths.Length; i++)
                ws.Column(StartCol + i).Width = fixedWidths[i];

            int dayStart = StartCol + fixedWidths.Length;
            for (int i = 0; i < dayCount; i++)
                ws.Column(dayStart + i).Width = 8;

            ws.Column(dayStart + dayCount).Width = 10;
        }

        private static void AddDataSheet(XLWorkbook workbook, AttendanceReport report)
        {
            DataTable data = new();
            data.Columns.Add("FECHA", typeof(DateTime));
            data.Columns.Add("NUMERO", typeof(string));
            data.Columns.Add("CODIGO", typeof(string));
            data.Columns.Add("NOMBRE", typeof(string));
            data.Columns.Add("LP", typeof(string));
            data.Columns.Add("CONTRATISTA", typeof(string));
            data.Columns.Add("CUADRILLA", typeof(string));
            data.Columns.Add("ANOTADOR", typeof(string));
            data.Columns.Add("ASISTENCIA", typeof(string));

            foreach (AttendanceEmployee employee in report.ByAnotador)
            {
                foreach (DateTime day in report.Days)
                {
                    if (!employee.Days.Contains(day)) continue;

                    DataRow row = data.NewRow();
                    row["FECHA"] = day;
                    row["NUMERO"] = employee.Numero;
                    row["CODIGO"] = employee.Codigo;
                    row["NOMBRE"] = employee.Nombre;
                    row["LP"] = employee.Lp;
                    row["CONTRATISTA"] = employee.Contratista;
                    row["CUADRILLA"] = employee.Cuadrilla;
                    row["ANOTADOR"] = employee.Anotador;
                    row["ASISTENCIA"] = AttendanceColumns.Mark;
                    data.Rows.Add(row);
                }
            }

            IXLWorksheet ws = workbook.Worksheets.Add(data, SheetData);
            ws.TabColor = ColorTabData;
            if (ws.Tables.Any())
                ws.Tables.First().ShowAutoFilter = true;
            ws.Column(1).Style.DateFormat.Format = "dd/MM/yyyy";
            ws.Columns().AdjustToContents();
        }

        private static IXLWorksheet AddSheet(XLWorkbook workbook, string name, string tabHtml)
        {
            IXLWorksheet ws = workbook.Worksheets.Add(SanitizeSheetName(name));
            ws.TabColor = XLColor.FromHtml(tabHtml);
            return ws;
        }

        private static void SetActiveSheet(XLWorkbook workbook, IXLWorksheet activeSheet)
        {
            foreach (IXLWorksheet worksheet in workbook.Worksheets)
            {
                bool isActive = worksheet.Equals(activeSheet);
                worksheet.SetTabActive(isActive);
                worksheet.SetTabSelected(isActive);
            }
        }

        private static string GetFileReportName(AttendanceReport report)
        {
            string range = $"{report.DateFrom:dd-MM-yyyy} al {report.DateTo:dd-MM-yyyy}";
            return "Asistencia contrato " + range + ".xlsx";
        }

        private static string? GetFolderPath(string fileReportName)
        {
            using SaveFileDialog dialog = new()
            {
                Title = "Guardar reporte de Excel",
                FileName = fileReportName,
                Filter = "Archivo de Excel (*.xlsx)|*.xlsx|Todos los archivos (*.*)|*.*",
                FilterIndex = 1,
                AddExtension = true,
                DefaultExt = "xlsx",
                OverwritePrompt = true,
            };

            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }

        private static bool IsFileLocked(string filePath)
        {
            if (!File.Exists(filePath))
                return false;

            try
            {
                using FileStream stream = new(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                return true;
            }

            return false;
        }

        private static string SanitizeSheetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "REPORTE";

            string sanitized = System.Text.RegularExpressions.Regex.Replace(name, @"[\\\/\?\*\[\]]", "-");
            if (sanitized.Length > 31)
                sanitized = sanitized[..31];

            return sanitized.Trim();
        }
    }
}
