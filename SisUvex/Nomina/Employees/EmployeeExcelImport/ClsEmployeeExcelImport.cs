using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using SisUvex.Catalogos.Metods;
using SisUvex.Catalogos.Metods.Forms.MessageBoxAntUI;

namespace SisUvex.Nomina.Employees.EmployeeExcelImport
{
    internal partial class ClsEmployeeExcelImport
    {
        public FrmEmployeeExcelImport? frm;

        private const string MsgTitle = "Registro de empleados por excel";
        internal const string TemplateSheetName = "Empleados";

        private static readonly Color ColorInfoError = Color.FromArgb(220, 38, 38);
        private static readonly Color ColorInfoWarning = Color.FromArgb(180, 83, 9);
        private static readonly Color ColorPanelErrorBack = Color.FromArgb(254, 242, 242);
        private static readonly Color ColorPanelErrorBorder = Color.FromArgb(248, 180, 180);
        private static readonly Color ColorPanelErrorFore = Color.FromArgb(153, 27, 27);
        private static readonly Color ColorPanelSuccessBack = Color.FromArgb(240, 253, 244);
        private static readonly Color ColorPanelSuccessBorder = Color.FromArgb(134, 239, 172);
        private static readonly Color ColorPanelSuccessFore = Color.FromArgb(22, 101, 52);
        private static readonly Color ColorCellErrorBack = Color.FromArgb(254, 226, 226);
        private static readonly Color ColorCellErrorSelectionBack = Color.FromArgb(252, 165, 165);

        private static CultureInfo CultureEs => CultureInfo.GetCultureInfo("es-MX");

        private List<EmployeeExcelColumn>? _columns;
        private string? _excelFilePath;
        private bool _isLoadingSheets;
        private bool _isPopulatingGrid;
        private EmployeeSheetData _data = new();
        private List<EmployeeImportError> _errors = [];
        private readonly Dictionary<(int Row, int Column), string> _cellErrors = [];

        internal IReadOnlyList<EmployeeExcelColumn> Columns => _columns ??= GetColumns();
        internal IReadOnlyList<EmployeeExcelRow> LoadedRows => _data.Rows;
        public bool HasValidationErrors => _errors.Count > 0;

        public void BeginForm()
        {
            if (frm == null) return;

            frm.txbExcelPath.Text = string.Empty;
            frm.dgvEmployees.AllowUserToResizeColumns = true;
            frm.dgvEmployees.CellFormatting += DgvEmployees_CellFormatting;
            frm.dgvEmployees.CellToolTipTextNeeded += DgvEmployees_CellToolTipTextNeeded;
            ClearSheetInfo();
            HideStatusPanel();
            ClearGridAndTotals();
        }

        // ── Carga del Excel ─────────────────────────────────────────────────

        public void BtnSearchExcel()
        {
            if (frm == null) return;

            using OpenFileDialog dialog = new()
            {
                Title = "Seleccionar archivo de Excel",
                Filter = "Archivos de Excel (*.xlsx;*.xls)|*.xlsx;*.xls",
                CheckFileExists = true,
                Multiselect = false,
            };

            if (dialog.ShowDialog(frm) == DialogResult.OK)
                LoadExcelFile(dialog.FileName);
        }

        internal void LoadExcelFile(string path)
        {
            if (frm == null) return;

            string ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext is not (".xlsx" or ".xls"))
            {
                ShowMessage(frm, "Seleccione un archivo de Excel válido (.xlsx o .xls).", MessageBoxIcon.Warning);
                return;
            }

            List<string> sheets;
            try
            {
                sheets = WithWaitCursor(frm, () => ReadSheetNames(path));
            }
            catch (Exception ex)
            {
                ShowMessage(frm, $"No se pudo leer el archivo de Excel.\n\n{ex.Message}", MessageBoxIcon.Error);
                return;
            }

            if (sheets.Count == 0)
            {
                ShowMessage(frm, "El archivo de Excel no contiene hojas.", MessageBoxIcon.Warning);
                return;
            }

            _excelFilePath = path;
            frm.txbExcelPath.Text = path;
            frm.txbExcelPath.SelectionStart = frm.txbExcelPath.TextLength;

            _isLoadingSheets = true;
            try
            {
                frm.cboSheetsExcel.Items.Clear();
                foreach (string sheet in sheets)
                    frm.cboSheetsExcel.Items.Add(sheet);
                frm.cboSheetsExcel.SelectedIndex = 0;
            }
            finally
            {
                _isLoadingSheets = false;
            }

            LoadSelectedSheet();
        }

        public void CboSheetsExcelChanged()
        {
            if (!_isLoadingSheets)
                LoadSelectedSheet();
        }

        private void LoadSelectedSheet()
        {
            if (frm == null) return;

            ClearSheetInfo();
            ClearGridAndTotals();

            string? sheetName = frm.cboSheetsExcel.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(_excelFilePath) || string.IsNullOrWhiteSpace(sheetName))
            {
                HideStatusPanel();
                return;
            }

            if (!File.Exists(_excelFilePath))
            {
                HideStatusPanel();
                ShowMessage(frm, "El archivo de Excel ya no se encuentra en la ruta especificada.", MessageBoxIcon.Warning);
                return;
            }

            EmployeeSheetData data;
            List<EmployeeImportError> errors;
            try
            {
                string path = _excelFilePath;
                (data, errors) = WithWaitCursor(frm, () =>
                {
                    EmployeeSheetData read = ReadSheet(path, sheetName, Columns);
                    return (read, read.Rows.Count > 0 ? ValidateRows(read) : []);
                });
            }
            catch (Exception ex)
            {
                HideStatusPanel();
                ShowMessage(frm, $"Error al cargar los datos de la hoja '{sheetName}'.\n\n{ex.Message}", MessageBoxIcon.Error);
                return;
            }

            if (data.IsSupportSheet || data.MissingColumns.Count > 0)
            {
                HideStatusPanel();
                ShowSheetInfo(data.IsSupportSheet
                    ? "ℹ Esta es una hoja de apoyo con códigos. Seleccione la hoja con los empleados."
                    : $"ℹ La hoja debe contener las columnas obligatorias: {string.Join(", ", data.MissingColumns)}.",
                    ColorInfoError);
                return;
            }

            _data = data;
            _errors = errors;
            PopulateGrid();

            if (data.IgnoredColumns.Count > 0)
                ShowSheetInfo($"ℹ Columnas no reconocidas (se omitieron): {string.Join(", ", data.IgnoredColumns)}.", ColorInfoWarning);
            else if (data.Rows.Count == 0)
                ShowSheetInfo("ℹ La hoja no contiene registros de empleados.", ColorInfoWarning);

            ShowStatusPanel(_errors, []);
        }

        public void BtnSaveEmployees()
        {
            if (frm == null) return;

            // Pendiente: aquí irá el guardado de LoadedRows. Cada fila trae en Values los datos ya convertidos
            // por columna de BD (null si la celda venía vacía). El resultado se puede mostrar con ShowStatusPanel.
            ShowMessage(frm, "El guardado de empleados desde Excel todavía no está disponible.", MessageBoxIcon.Information);
        }

        // ── Grid y totales ──────────────────────────────────────────────────

        private void PopulateGrid()
        {
            if (frm == null) return;
            DataGridView dgv = frm.dgvEmployees;

            DataTable table = new();
            Dictionary<string, int> indexByColumn = new(StringComparer.OrdinalIgnoreCase);
            foreach (EmployeeExcelColumn column in _data.Columns)
            {
                indexByColumn[column.DbColumn] = table.Columns.Count;
                table.Columns.Add(column.DbColumn, typeof(string)).Caption = column.Header;
            }

            table.BeginLoadData();
            foreach (EmployeeExcelRow row in _data.Rows)
            {
                object[] values = new object[_data.Columns.Count];
                for (int c = 0; c < values.Length; c++)
                    values[c] = (object?)row.Display.GetValueOrDefault(_data.Columns[c].DbColumn) ?? DBNull.Value;
                table.Rows.Add(values);
            }
            table.EndLoadData();

            foreach (EmployeeImportError error in _errors)
            {
                if (error.DbColumn == null || !indexByColumn.TryGetValue(error.DbColumn, out int c))
                    continue;
                var key = (error.RowIndex, c);
                _cellErrors[key] = _cellErrors.TryGetValue(key, out string? previous) ? previous + "\n" + error.Detail : error.Detail;
            }

            _isPopulatingGrid = true;
            dgv.SuspendLayout();
            try
            {
                dgv.DataSource = table;
                foreach (DataGridViewColumn gridColumn in dgv.Columns)
                {
                    gridColumn.HeaderText = table.Columns[gridColumn.DataPropertyName]!.Caption;
                    gridColumn.SortMode = DataGridViewColumnSortMode.NotSortable; // Conserva la correspondencia con _data.Rows.
                }

                dgv.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells);
                int min = dgv.LogicalToDeviceUnits(70), max = dgv.LogicalToDeviceUnits(240), pad = dgv.LogicalToDeviceUnits(16);
                foreach (DataGridViewColumn gridColumn in dgv.Columns)
                    gridColumn.Width = Math.Clamp(gridColumn.Width + pad, min, max);

                dgv.CurrentCell = null;
                dgv.ClearSelection();
            }
            finally
            {
                dgv.ResumeLayout();
                _isPopulatingGrid = false;
            }

            frm.txbTotal.Text = _data.Rows.Count.ToString("N0", CultureEs);
            UpdateSelectionSummary();
        }

        private void DgvEmployees_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.CellStyle == null || !_cellErrors.ContainsKey((e.RowIndex, e.ColumnIndex)))
                return;

            e.CellStyle.BackColor = ColorCellErrorBack;
            e.CellStyle.ForeColor = ColorPanelErrorFore;
            e.CellStyle.SelectionBackColor = ColorCellErrorSelectionBack;
            e.CellStyle.SelectionForeColor = ColorPanelErrorFore;
        }

        private void DgvEmployees_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (_cellErrors.TryGetValue((e.RowIndex, e.ColumnIndex), out string? detail))
                e.ToolTipText = detail;
        }

        private void ClearGridAndTotals()
        {
            if (frm == null) return;

            _data = new();
            _errors = [];
            _cellErrors.Clear();

            _isPopulatingGrid = true;
            try { frm.dgvEmployees.DataSource = null; }
            finally { _isPopulatingGrid = false; }

            frm.txbTotal.Text = "0";
            frm.txbSumSelect.Text = "0";
        }

        public void DgvEmployeesSelectionChanged()
        {
            if (!_isPopulatingGrid)
                UpdateSelectionSummary();
        }

        /// <summary>Cuenta filas distintas, aunque haya varias celdas seleccionadas en la misma fila.</summary>
        private void UpdateSelectionSummary()
        {
            if (frm == null) return;

            DataGridView dgv = frm.dgvEmployees;
            int cells = dgv.GetCellCount(DataGridViewElementStates.Selected);
            int rows = 0;

            if (cells > 0 && cells == dgv.RowCount * dgv.ColumnCount)
            {
                rows = dgv.RowCount;
            }
            else if (cells > 0)
            {
                HashSet<int> selectedRows = [];
                foreach (DataGridViewCell cell in dgv.SelectedCells)
                    selectedRows.Add(cell.RowIndex);
                rows = selectedRows.Count;
            }

            frm.txbSumSelect.Text = rows.ToString("N0", CultureEs);
        }

        private void ShowSheetInfo(string text, Color color)
        {
            if (frm == null) return;
            frm.lblSheetExcelInfo.ForeColor = color;
            frm.lblSheetExcelInfo.Text = text;
            frm.lblSheetExcelInfo.Visible = true;
        }

        private void ClearSheetInfo()
        {
            if (frm == null) return;
            frm.lblSheetExcelInfo.Text = string.Empty;
            frm.lblSheetExcelInfo.Visible = false;
        }

        // ── Panel de errores y cambios guardados ────────────────────────────

        /// <summary>
        /// Muestra los cambios guardados y los errores agrupados:
        /// tipo de error (total) → tipo de validación (empleados) → código de empleado (total de esa validación).
        /// </summary>
        internal void ShowStatusPanel(IReadOnlyList<EmployeeImportError> errors, IReadOnlyList<string> savedEmployees)
        {
            if (frm == null) return;

            if (errors.Count == 0 && savedEmployees.Count == 0)
            {
                HideStatusPanel();
                return;
            }

            bool hasErrors = errors.Count > 0;
            Color back = hasErrors ? ColorPanelErrorBack : ColorPanelSuccessBack;
            frm.pnlErrors.Back = back;
            frm.pnlErrors.BorderColor = hasErrors ? ColorPanelErrorBorder : ColorPanelSuccessBorder;
            frm.rtbErrors.BackColor = back;
            frm.rtbErrors.ForeColor = hasErrors ? ColorPanelErrorFore : ColorPanelSuccessFore;

            // Se arma un solo RTF: agregar línea por línea con AppendText es lento con muchos empleados.
            StringBuilder rtf = new(@"{\rtf1\ansi{\fonttbl{\f0 Segoe UI;}}{\colortbl ;");
            foreach (Color color in new[] { ColorPanelErrorFore, ColorPanelSuccessFore })
                rtf.Append($@"\red{color.R}\green{color.G}\blue{color.B};");
            rtf.Append(@"}\f0\fs18 ");

            bool firstLine = true;
            void Line(int color, int indent, string title, string text)
            {
                if (!firstLine) rtf.Append(@"\par ");
                firstLine = false;
                rtf.Append($@"\li{indent * 240}\cf{color} {{\b {EscapeRtf(title)}}}{EscapeRtf(text)}");
            }

            if (savedEmployees.Count > 0)
                Line(2, 0, $"Guardados correctamente ({Count(savedEmployees.Count, "empleado", "empleados")}): ", string.Join(", ", savedEmployees));

            var byType = errors
                .OrderBy(e => e.Validation)
                .GroupBy(e => DescribeValidation(e.Validation).ErrorType);

            foreach (var type in byType)
            {
                Line(1, 0, $"{type.Key} ({Count(type.Count(), "error", "errores")})", string.Empty);

                foreach (var validation in type.GroupBy(e => e.Validation))
                {
                    var byEmployee = validation
                        .OrderBy(e => e.RowIndex)
                        .GroupBy(e => e.EmployeeLabel, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    Line(1, 1, $"{DescribeValidation(validation.Key).Title} ({Count(byEmployee.Count, "empleado", "empleados")})", string.Empty);

                    IEnumerable<string> employees = byEmployee.Select(employee =>
                    {
                        string detail = string.Join(", ", employee
                            .Select(e => e.ColumnHeader ?? e.Detail)
                            .Where(d => !string.IsNullOrEmpty(d))
                            .Distinct());
                        string label = $"{employee.Key} ({employee.Count()})";
                        return detail.Length > 0 ? $"{label}: {detail}" : label;
                    });

                    Line(1, 2, string.Empty, string.Join("   |   ", employees));
                }
            }

            rtf.Append('}');
            frm.rtbErrors.Rtf = rtf.ToString();
            frm.rtbErrors.Select(0, 0);

            frm.SetErrorsPanelVisible(true);
            frm.pnlErrors.Invalidate();
        }

        private void HideStatusPanel()
        {
            if (frm == null) return;
            frm.rtbErrors.Clear();
            frm.SetErrorsPanelVisible(false);
        }

        private static string Count(int count, string singular, string plural)
            => $"{count.ToString("N0", CultureEs)} {(count == 1 ? singular : plural)}";

        private static string EscapeRtf(string text)
        {
            StringBuilder sb = new(text.Length);
            foreach (char c in text)
            {
                if (c is '\\' or '{' or '}') sb.Append('\\').Append(c);
                else if (c is '\r' or '\n' or '\t') sb.Append(' ');
                else if (c > 127) sb.Append(@"\u").Append((short)c).Append('?');
                else sb.Append(c);
            }
            return sb.ToString();
        }

        // ── Plantilla ───────────────────────────────────────────────────────

        public void BtnDownloadTemplate()
        {
            if (frm == null) return;

            using FrmEmployeeTemplateDownload dialog = new(this);
            dialog.ShowDialog(frm);
        }

        /// <summary>Pide la ruta y genera la plantilla. Devuelve true si se generó.</summary>
        internal bool DownloadTemplate(Form owner, IReadOnlyList<EmployeeExcelColumn> columns, bool includeIdSheets)
        {
            using SaveFileDialog dialog = new()
            {
                Title = "Guardar plantilla de Excel",
                FileName = "Plantilla empleados.xlsx",
                Filter = "Archivo de Excel (*.xlsx)|*.xlsx",
                AddExtension = true,
                DefaultExt = "xlsx",
                OverwritePrompt = true,
            };

            if (dialog.ShowDialog(owner) != DialogResult.OK)
                return false;

            string path = dialog.FileName;
            if (IsFileLocked(path))
            {
                ShowMessage(owner, $"El archivo '{path}' está abierto.\n\nCiérralo antes de guardar la plantilla.", MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                WithWaitCursor(owner, () => { CreateTemplate(path, columns, includeIdSheets); return true; });
            }
            catch (Exception ex)
            {
                ShowMessage(owner, $"Error al crear la plantilla de Excel.\n\n{ex.Message}", MessageBoxIcon.Error);
                return false;
            }

            DialogResult open = MessageBoxAntUI.Show(owner, "Plantilla de Excel generada correctamente.\n\n¿Deseas abrir el archivo?",
                MsgTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (open == DialogResult.Yes)
            {
                try { Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true }); }
                catch (Exception ex) { ShowMessage(owner, $"No se pudo abrir el archivo.\n\n{ex.Message}", MessageBoxIcon.Warning); }
            }

            return true;
        }

        internal void CreateTemplate(string path, IReadOnlyList<EmployeeExcelColumn> columns, bool includeIdSheets)
        {
            using XLWorkbook workbook = new();
            IXLWorksheet ws = workbook.Worksheets.Add(TemplateSheetName);

            for (int i = 0; i < columns.Count; i++)
            {
                EmployeeExcelColumn column = columns[i];
                IXLColumn xlColumn = ws.Column(i + 1);

                // Formato de texto para conservar ceros iniciales en códigos, NSS y teléfonos.
                xlColumn.Style.NumberFormat.Format = column.Has(EmployeeValidation.Date) ? "dd/mm/yyyy" : "@";
                xlColumn.Width = Math.Clamp(Math.Max(column.Header.Length + 4, Math.Min(column.MaxLength + 4, 28)), 14, 32);

                IXLCell header = ws.Cell(1, i + 1);
                header.Value = column.Header;
                header.CreateComment().AddText(BuildTemplateHint(column, includeIdSheets));
            }

            StyleHeader(ws, columns.Count);

            if (includeIdSheets)
            {
                foreach (EmployeeExcelColumn column in columns.Where(c => c.HasSupportSheet))
                {
                    IXLWorksheet sheet = workbook.Worksheets.Add(GetSupportSheetName(column));
                    sheet.Cell(1, 1).Value = ClsObject.Column.id;
                    sheet.Cell(1, 2).Value = ClsObject.Column.name;
                    sheet.Column(1).Style.NumberFormat.Format = "@";

                    int row = 2;
                    foreach ((string id, string name) in GetCatalogValues(column, onlyActives: true))
                    {
                        sheet.Cell(row, 1).Value = id;
                        sheet.Cell(row, 2).Value = name;
                        row++;
                    }

                    StyleHeader(sheet, 2);
                    sheet.Column(1).Width = 14;
                    sheet.Column(2).AdjustToContents(1, Math.Min(row, 500), 20, 70);
                }
            }

            ws.SetTabActive();
            workbook.SaveAs(path);
        }

        private static string GetSupportSheetName(EmployeeExcelColumn column)
        {
            string name = new(column.Header.Where(c => !"[]:*?/\\".Contains(c)).ToArray());
            return name.Length > 31 ? name[..31] : name;
        }

        private static string BuildTemplateHint(EmployeeExcelColumn column, bool includeIdSheets)
        {
            List<string> hints = [];
            if (column.Has(EmployeeValidation.NotNull))
                hints.Add(DescribeValidation(EmployeeValidation.NotNull).Hint);

            if (column.FixedValues != null)
                hints.Add(string.Join("\n", column.FixedValues.Select(v => $"{v.Id} = {v.Name}")));
            else
            {
                foreach (EmployeeValidation validation in column.Validations)
                {
                    if (validation == EmployeeValidation.MaxLength)
                        hints.Add($"Máximo {column.MaxLength} {(column.Has(EmployeeValidation.Integer) ? "dígitos" : "caracteres")}.");
                    else if (validation is not (EmployeeValidation.NotNull or EmployeeValidation.Text))
                        hints.Add(DescribeValidation(validation).Hint);
                }

                if (column.Catalog != null && includeIdSheets)
                    hints.Add($"Consulta la hoja '{GetSupportSheetName(column)}'.");
            }

            return string.Join("\n", hints);
        }

        private static void StyleHeader(IXLWorksheet ws, int columnCount)
        {
            IXLStyle style = ws.Range(1, 1, 1, columnCount).Style;
            style.Font.SetBold();
            style.Font.SetFontColor(XLColor.White);
            style.Fill.SetBackgroundColor(XLColor.FromHtml("#7A2CA6"));
            style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            style.Border.InsideBorder = XLBorderStyleValues.Thin;
            ws.Row(1).Height = 22;
            ws.SheetView.FreezeRows(1);
        }

        private static bool IsFileLocked(string path)
        {
            if (!File.Exists(path))
                return false;
            try
            {
                using FileStream stream = new(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
                return false;
            }
            catch (IOException)
            {
                return true;
            }
        }

        private static T WithWaitCursor<T>(Form owner, Func<T> action)
        {
            owner.Cursor = Cursors.WaitCursor;
            try { return action(); }
            finally { owner.Cursor = Cursors.Default; }
        }

        private static void ShowMessage(Form owner, string text, MessageBoxIcon icon)
            => MessageBoxAntUI.Show(owner, text, MsgTitle, MessageBoxButtons.OK, icon);
    }
}
