using ClosedXML.Excel;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using SisUvex.Catalogos.Metods;
using SisUvex.Catalogos.Metods.ComboBoxes;
using SisUvex.Catalogos.Metods.Extentions;
using SisUvex.Nomina.Conceptos_Ingresos_Diversos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SisUvex.Catalogos.Lot.GrowPlantsRowLot.PlantsRowLotExcelImport
{
    internal class ClsPlantsRowLotExcelImport
    {
        public FrmPlantsRowLotExcelImport? frm;

        private const string MsgTitle = "Registro de plantas de lote por excel";
        private const string MissingColumnsMessage =
            "ℹ La hoja debe contener al menos las columnas obligatorias: SURCO y OBJETIVO (opcionales: REALES, FALLAS y FORMACION)";

        private static readonly Color ColorInfoError = Color.FromArgb(220, 38, 38);
        private static readonly Color ColorPanelErrorBack = Color.FromArgb(254, 242, 242);
        private static readonly Color ColorPanelErrorBorder = Color.FromArgb(248, 180, 180);
        private static readonly Color ColorPanelErrorFore = Color.FromArgb(153, 27, 27);
        private static readonly Color ColorPanelSuccessBack = Color.FromArgb(240, 253, 244);
        private static readonly Color ColorPanelSuccessBorder = Color.FromArgb(134, 239, 172);
        private static readonly Color ColorPanelSuccessFore = Color.FromArgb(22, 101, 52);
        private static readonly Color ColorCellErrorBack = Color.FromArgb(254, 226, 226);
        private static readonly Color ColorCellErrorFore = Color.FromArgb(153, 27, 27);
        private static readonly Color ColorCellErrorSelectionBack = Color.FromArgb(252, 165, 165);
        private static readonly Color ColorCellErrorSelectionFore = Color.FromArgb(127, 29, 29);
        private static readonly Color ColorCellMismatchBack = Color.FromArgb(254, 243, 199);
        private static readonly Color ColorCellMismatchFore = Color.FromArgb(146, 64, 14);
        private static readonly Color ColorCellMismatchSelectionBack = Color.FromArgb(252, 211, 77);
        private static readonly Color ColorCellMismatchSelectionFore = Color.FromArgb(120, 53, 15);

        private static CultureInfo CultureEs => CultureInfo.GetCultureInfo("es-MX");

        internal static class ExcelColumns
        {
            public const string Surco = "SURCO";
            public const string Objetivo = "OBJETIVO";
            public const string Reales = "REALES";
            public const string Fallas = "FALLAS";
            public const string Formacion = "FORMACION";

            public static readonly string[] Required =
            {
                Surco,
                Objetivo,
                Reales,
                Fallas,
                Formacion,
            };
        }

        internal static class GridColumns
        {
            public const string Surco = "n_lotLine";
            public const string Objetivo = "n_plannedPlants";
            public const string Reales = "n_actualPlants";
            public const string Fallas = "n_failedPlants";
            public const string Formacion = "n_formationStagePlants";
        }

        private string? _excelFilePath;
        private bool _isLoadingSheets;
        private bool _isPopulatingGrid;
        private List<ParsedPlantRow> _loadedRows = new();

        public bool HasValidationErrors { get; private set; }

        public void BeginForm()
        {
            if (frm == null) return;

            frm.txbExcelPath.ReadOnly = true;
            frm.txbExcelPath.Text = string.Empty;
            ClearSheetInfo();
            HideErrorsPanel();
            ClearGridAndTotals();
            LoadControls();
        }

        private void LoadControls()
        {
            if (frm == null) return;

            ClsComboBoxes.CboLoadActives(frm.cboFarm, ClsObject.Farm.Cbo);
            ClsComboBoxes.CboLoadActives(frm.cboVariety, ClsObject.Variety.Cbo);
            ClsComboBoxes.CboLoadActives(frm.cboLot, ClsObject.Lot.Cbo);

            var lotFilterDependents = new List<(ComboBox Cbo, string IdColumnFilter)>
            {
                (frm.cboVariety, ClsObject.Variety.ColumnId),
                (frm.cboFarm, ClsObject.Farm.ColumnId)
            };

            ClsComboBoxes.Events.CboApplyEventFilterAllForOne(frm.cboLot, null, lotFilterDependents);
        }

        public void BtnSearchExcel()
        {
            if (frm == null) return;

            using var openFileDialog = new OpenFileDialog
            {
                Title = "Seleccionar archivo de Excel",
                Filter = "Archivos de Excel (*.xlsx;*.xls)|*.xlsx;*.xls|Todos los archivos (*.*)|*.*",
                FilterIndex = 1,
                CheckFileExists = true,
                Multiselect = false,
            };

            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            string selectedPath = openFileDialog.FileName;
            if (!File.Exists(selectedPath))
            {
                MessageBox.Show("El archivo seleccionado no existe.", MsgTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ext = Path.GetExtension(selectedPath).ToLowerInvariant();
            if (ext != ".xlsx" && ext != ".xls")
            {
                MessageBox.Show("Seleccione un archivo de Excel válido (.xlsx o .xls).", MsgTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<string> sheetNames;
            try
            {
                sheetNames = ReadSheetNames(selectedPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"No se pudo leer el archivo de Excel.\n\n{ex.Message}",
                    MsgTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (sheetNames.Count == 0)
            {
                MessageBox.Show("El archivo de Excel no contiene hojas.", MsgTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _excelFilePath = selectedPath;
            frm.txbExcelPath.Text = selectedPath;
            frm.txbExcelPath.SelectionStart = frm.txbExcelPath.TextLength;

            _isLoadingSheets = true;
            try
            {
                frm.cboSheetsExcel.Items.Clear();
                foreach (string name in sheetNames)
                    frm.cboSheetsExcel.Items.Add(name);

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
            if (_isLoadingSheets) return;
            LoadSelectedSheet();
        }

        public void DgvPlantsSelectionChanged()
        {
            if (_isPopulatingGrid) return;
            UpdateSelectionSummary();
        }

        public void BtnDownloadTemplate()
        {
            using var saveFileDialog = new SaveFileDialog
            {
                Title = "Guardar plantilla de Excel",
                FileName = "Plantilla plantas de lote.xlsx",
                Filter = "Archivo de Excel (*.xlsx)|*.xlsx|Todos los archivos (*.*)|*.*",
                FilterIndex = 1,
                AddExtension = true,
                DefaultExt = "xlsx",
                OverwritePrompt = true,
            };

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            string filePath = saveFileDialog.FileName;

            if (IsFileLocked(filePath))
            {
                MessageBox.Show(
                    $"El archivo '{filePath}' está abierto.\n\nCiérralo antes de guardar la plantilla.",
                    MsgTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var workbook = new XLWorkbook();
                var ws = workbook.Worksheets.Add("Plantilla");

                for (int i = 0; i < ExcelColumns.Required.Length; i++)
                {
                    ws.Cell(1, i + 1).Value = ExcelColumns.Required[i];
                }

                var headerRange = ws.Range(1, 1, 1, ExcelColumns.Required.Length);
                headerRange.Style.Font.SetBold();
                headerRange.Style.Font.SetFontColor(XLColor.White);
                headerRange.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#7A2CA6"));
                headerRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                headerRange.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                ws.Row(1).Height = 22;
                ws.Columns(1, ExcelColumns.Required.Length).Width = 16;

                workbook.SaveAs(filePath);

                DialogResult result = MessageBox.Show(
                    "Plantilla de Excel generada correctamente.\n\n¿Deseas abrir el archivo?",
                    MsgTitle,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true,
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al crear la plantilla de Excel.\n\n{ex.Message}",
                    MsgTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadSelectedSheet()
        {
            if (frm == null) return;

            ClearSheetInfo();
            ClearGridAndTotals();

            if (string.IsNullOrWhiteSpace(_excelFilePath) || frm.cboSheetsExcel.SelectedItem == null)
            {
                HideErrorsPanel();
                return;
            }

            if (!File.Exists(_excelFilePath))
            {
                HideErrorsPanel();
                MessageBox.Show("El archivo de Excel ya no se encuentra en la ruta especificada.", MsgTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sheetName = frm.cboSheetsExcel.SelectedItem.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(sheetName))
            {
                HideErrorsPanel();
                return;
            }

            SheetReadResult readResult;
            try
            {
                readResult = ReadSheetData(_excelFilePath, sheetName);
            }
            catch (Exception ex)
            {
                HideErrorsPanel();
                MessageBox.Show(
                    $"Error al cargar los datos de la hoja '{sheetName}'.\n\n{ex.Message}",
                    MsgTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (!readResult.HasAllRequiredColumns)
            {
                HideErrorsPanel();
                ShowMissingColumnsInfo();
                return;
            }

            ValidationReport report = ValidateRows(readResult.Rows);
            HasValidationErrors = report.HasErrors;
            _loadedRows = readResult.Rows;

            PopulateGrid(readResult.Rows, report);
            UpdateColumnSummaries(readResult.Rows);

            if (report.HasErrors)
                ShowErrorsPanel(report.Sections);
            else
                HideErrorsPanel();
        }

        public void BtnSavePlants()
        {
            if (frm == null) return;

            if (_loadedRows.Count == 0 || frm.dgvPlants.Rows.Count == 0)
            {
                MessageBox.Show(
                    "No hay registros cargados del archivo de Excel para guardar.",
                    MsgTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (HasValidationErrors)
            {
                MessageBox.Show(
                    "No se pueden guardar los registros porque existen errores de validación en las columnas.\n\nCorrija el archivo de Excel y vuelva a cargarlo.",
                    MsgTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (frm.cboLot.SelectedIndex <= 0)
            {
                MessageBox.Show(
                    "Debe seleccionar un lote antes de guardar.",
                    MsgTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                frm.cboLot.Focus();
                return;
            }

            string? idLot = frm.cboLot.GetColumnValue(ClsObject.Lot.ColumnId)?.ToString()?.Trim();
            string? idVariety = frm.cboLot.GetColumnValue(ClsObject.Variety.ColumnId)?.ToString()?.Trim();

            if (string.IsNullOrWhiteSpace(idLot) || string.IsNullOrWhiteSpace(idVariety))
            {
                MessageBox.Show(
                    "No se pudo obtener el lote y la variedad seleccionados.",
                    MsgTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Dictionary<int, ExistingPlantRecord> existingByLine;
            try
            {
                frm.Cursor = Cursors.WaitCursor;
                existingByLine = GetExistingLotLines(idLot, idVariety);
            }
            catch (Exception ex)
            {
                frm.Cursor = Cursors.Default;
                MessageBox.Show(
                    $"Error al verificar los surcos existentes en la base de datos.\n\n{ex.Message}",
                    MsgTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            finally
            {
                frm.Cursor = Cursors.Default;
            }

            var newRows = new List<ParsedPlantRow>();
            var existingInFile = new List<ParsedPlantRow>();

            foreach (ParsedPlantRow row in _loadedRows)
            {
                if (existingByLine.ContainsKey(row.Surco.IntValue))
                    existingInFile.Add(row);
                else
                    newRows.Add(row);
            }

            string lotDisplay = frm.cboLot.Text;

            PlantTotalsSummary newTotals = SumParsedRows(newRows);
            PlantTotalsSummary modifyOldTotals = SumExistingRows(existingInFile, existingByLine);
            PlantTotalsSummary modifyNewTotals = SumParsedRows(existingInFile);

            bool updateExisting;
            using (var confirmForm = new FrmPlantsRowLotSaveConfirm())
            {
                confirmForm.Configure(
                    lotDisplay,
                    newRows.Count,
                    BuildSurcoRanges(newRows.Select(r => r.Surco.IntValue)),
                    newTotals,
                    existingInFile.Count,
                    BuildSurcoRanges(existingInFile.Select(r => r.Surco.IntValue)),
                    modifyOldTotals,
                    modifyNewTotals);

                if (confirmForm.ShowDialog(frm) != DialogResult.OK
                    || confirmForm.SelectedAction == SaveConfirmAction.Cancel)
                {
                    return;
                }

                updateExisting = confirmForm.SelectedAction == SaveConfirmAction.SaveAll;
            }

            string user = User.GetUserName() ?? string.Empty;
            var addedLines = new List<int>();
            var updatedLines = new List<int>();
            int skippedCount = 0;

            SQLControl sql = new();
            frm.Cursor = Cursors.WaitCursor;
            try
            {
                sql.WriteSvr();
                sql.BeginTransaction();

                Dictionary<int, ExistingPlantRecord> txExisting = GetExistingLotLines(idLot, idVariety, sql.cnn, sql.transaction);

                const string sqlUpdate = @"
                    UPDATE Grow_PlantsRowLot
                    SET    n_plannedPlants        = @plannedPlants,
                           n_actualPlants         = @actualPlants,
                           n_failedPlants         = @failedPlants,
                           n_formationStagePlants = @formationStagePlants,
                           userUpdate             = @user,
                           d_update               = GETDATE()
                    WHERE  id_lot     = @idLot
                      AND  id_variety = @idVariety
                      AND  n_lotLine  = @lotLine";

                const string sqlInsert = @"
                    INSERT INTO Grow_PlantsRowLot
                    (
                        [id_lot],
                        [id_variety],
                        [n_lotLine],
                        [n_plannedPlants],
                        [n_actualPlants],
                        [n_failedPlants],
                        [n_formationStagePlants],
                        [id_rootstock],
                        [c_grafted],
                        [userCreate],
                        [d_create],
                        [id_formation],
                        [c_active]
                    )
                    VALUES
                    (
                        @idLot,
                        @idVariety,
                        @lotLine,
                        @plannedPlants,
                        @actualPlants,
                        @failedPlants,
                        @formationStagePlants,
                        '00',
                        'N',
                        @user,
                        GETDATE(),
                        NULL,
                        '1'
                    )";

                using var cmdUpdate = new SqlCommand(sqlUpdate, sql.cnn, sql.transaction);
                cmdUpdate.Parameters.Add("@idLot", SqlDbType.VarChar, 20).Value = idLot;
                cmdUpdate.Parameters.Add("@idVariety", SqlDbType.VarChar, 20).Value = idVariety;
                cmdUpdate.Parameters.Add("@user", SqlDbType.VarChar, 50).Value = user;
                SqlParameter updLotLine = cmdUpdate.Parameters.Add("@lotLine", SqlDbType.Int);
                SqlParameter updPlanned = cmdUpdate.Parameters.Add("@plannedPlants", SqlDbType.Int);
                SqlParameter updActual = cmdUpdate.Parameters.Add("@actualPlants", SqlDbType.Int);
                SqlParameter updFailed = cmdUpdate.Parameters.Add("@failedPlants", SqlDbType.Int);
                SqlParameter updFormation = cmdUpdate.Parameters.Add("@formationStagePlants", SqlDbType.Int);

                using var cmdInsert = new SqlCommand(sqlInsert, sql.cnn, sql.transaction);
                cmdInsert.Parameters.Add("@idLot", SqlDbType.VarChar, 20).Value = idLot;
                cmdInsert.Parameters.Add("@idVariety", SqlDbType.VarChar, 20).Value = idVariety;
                cmdInsert.Parameters.Add("@user", SqlDbType.VarChar, 50).Value = user;
                SqlParameter insLotLine = cmdInsert.Parameters.Add("@lotLine", SqlDbType.Int);
                SqlParameter insPlanned = cmdInsert.Parameters.Add("@plannedPlants", SqlDbType.Int);
                SqlParameter insActual = cmdInsert.Parameters.Add("@actualPlants", SqlDbType.Int);
                SqlParameter insFailed = cmdInsert.Parameters.Add("@failedPlants", SqlDbType.Int);
                SqlParameter insFormation = cmdInsert.Parameters.Add("@formationStagePlants", SqlDbType.Int);

                foreach (ParsedPlantRow row in _loadedRows)
                {
                    int lotLine = row.Surco.IntValue;

                    if (txExisting.ContainsKey(lotLine))
                    {
                        if (!updateExisting)
                        {
                            skippedCount++;
                            continue;
                        }

                        updLotLine.Value = lotLine;
                        updPlanned.Value = row.Objetivo.IntValue;
                        updActual.Value = row.Reales.IntValue;
                        updFailed.Value = row.Fallas.IntValue;
                        updFormation.Value = row.Formacion.IntValue;
                        cmdUpdate.ExecuteNonQuery();
                        updatedLines.Add(lotLine);
                    }
                    else
                    {
                        insLotLine.Value = lotLine;
                        insPlanned.Value = row.Objetivo.IntValue;
                        insActual.Value = row.Reales.IntValue;
                        insFailed.Value = row.Fallas.IntValue;
                        insFormation.Value = row.Formacion.IntValue;
                        cmdInsert.ExecuteNonQuery();
                        txExisting[lotLine] = new ExistingPlantRecord(
                            row.Objetivo.IntValue,
                            row.Reales.IntValue,
                            row.Fallas.IntValue,
                            row.Formacion.IntValue);
                        addedLines.Add(lotLine);
                    }
                }

                sql.CommitTransaction();
            }
            catch (Exception ex)
            {
                try { sql.RollbackTransaction(); } catch { }

                MessageBox.Show(
                    $"Error al cargar los datos en la base de datos. No se guardó ningún registro.\n\n{ex.Message}",
                    MsgTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            finally
            {
                sql.CloseConectionWrite();
                frm.Cursor = Cursors.Default;
            }

            ShowSuccessPanel(addedLines, updatedLines, skippedCount, lotDisplay);
        }

        private static Dictionary<int, ExistingPlantRecord> GetExistingLotLines(string idLot, string idVariety)
        {
            SQLControl sql = new();
            try
            {
                sql.WriteSvr();
                sql.OpenConectionWrite();
                return GetExistingLotLines(idLot, idVariety, sql.cnn, null);
            }
            finally
            {
                sql.CloseConectionWrite();
            }
        }

        private static Dictionary<int, ExistingPlantRecord> GetExistingLotLines(
            string idLot,
            string idVariety,
            SqlConnection connection,
            SqlTransaction? transaction)
        {
            const string query = @"
                SELECT n_lotLine,
                       ISNULL(n_plannedPlants, 0)        AS n_plannedPlants,
                       ISNULL(n_actualPlants, 0)         AS n_actualPlants,
                       ISNULL(n_failedPlants, 0)         AS n_failedPlants,
                       ISNULL(n_formationStagePlants, 0) AS n_formationStagePlants
                FROM   Grow_PlantsRowLot
                WHERE  id_lot     = @idLot
                  AND  id_variety = @idVariety";

            var lines = new Dictionary<int, ExistingPlantRecord>();
            using var cmd = transaction != null
                ? new SqlCommand(query, connection, transaction)
                : new SqlCommand(query, connection);

            cmd.Parameters.Add("@idLot", SqlDbType.VarChar, 20).Value = idLot;
            cmd.Parameters.Add("@idVariety", SqlDbType.VarChar, 20).Value = idVariety;

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.IsDBNull(0)) continue;

                int lotLine = Convert.ToInt32(dr.GetValue(0), CultureInfo.InvariantCulture);
                int planned = Convert.ToInt32(dr.GetValue(1), CultureInfo.InvariantCulture);
                int actual = Convert.ToInt32(dr.GetValue(2), CultureInfo.InvariantCulture);
                int failed = Convert.ToInt32(dr.GetValue(3), CultureInfo.InvariantCulture);
                int formation = Convert.ToInt32(dr.GetValue(4), CultureInfo.InvariantCulture);

                lines[lotLine] = new ExistingPlantRecord(planned, actual, failed, formation);
            }

            return lines;
        }

        private static PlantTotalsSummary SumParsedRows(List<ParsedPlantRow> rows)
        {
            long sumObj = 0, sumReales = 0, sumFallas = 0, sumForm = 0;
            foreach (ParsedPlantRow row in rows)
            {
                sumObj += row.Objetivo.IntValue;
                sumReales += row.Reales.IntValue;
                sumFallas += row.Fallas.IntValue;
                sumForm += row.Formacion.IntValue;
            }

            return new PlantTotalsSummary(sumObj, sumReales, sumFallas, sumForm);
        }

        private static PlantTotalsSummary SumExistingRows(
            List<ParsedPlantRow> existingRows,
            Dictionary<int, ExistingPlantRecord> existingByLine)
        {
            long sumObj = 0, sumReales = 0, sumFallas = 0, sumForm = 0;
            foreach (ParsedPlantRow row in existingRows)
            {
                ExistingPlantRecord current = existingByLine[row.Surco.IntValue];
                sumObj += current.Planned;
                sumReales += current.Actual;
                sumFallas += current.Failed;
                sumForm += current.Formation;
            }

            return new PlantTotalsSummary(sumObj, sumReales, sumFallas, sumForm);
        }

        private static string BuildSurcoRanges(IEnumerable<int> surcos)
        {
            var sorted = surcos.Distinct().OrderBy(n => n).ToList();
            if (sorted.Count == 0)
                return "()";

            var ranges = new List<string>();
            int start = sorted[0];
            int prev = sorted[0];

            for (int i = 1; i < sorted.Count; i++)
            {
                int current = sorted[i];
                if (current == prev + 1)
                {
                    prev = current;
                }
                else
                {
                    ranges.Add(start == prev ? start.ToString(CultureInfo.InvariantCulture) : $"{start} al {prev}");
                    start = current;
                    prev = current;
                }
            }

            ranges.Add(start == prev ? start.ToString(CultureInfo.InvariantCulture) : $"{start} al {prev}");

            const int maxRangesShown = 20;
            if (ranges.Count > maxRangesShown)
                return $"({string.Join(", ", ranges.Take(maxRangesShown))} y {ranges.Count - maxRangesShown} rangos más)";

            return $"({string.Join(", ", ranges)})";
        }

        private void PopulateGrid(List<ParsedPlantRow> rows, ValidationReport report)
        {
            if (frm == null) return;

            _isPopulatingGrid = true;
            frm.dgvPlants.SuspendLayout();
            try
            {
                frm.dgvPlants.Rows.Clear();

                if (rows.Count == 0)
                    return;

                var dgvRows = new DataGridViewRow[rows.Count];

                for (int i = 0; i < rows.Count; i++)
                {
                    ParsedPlantRow item = rows[i];
                    var row = new DataGridViewRow();
                    row.CreateCells(
                        frm.dgvPlants,
                        item.Surco.DisplayText,
                        item.Objetivo.DisplayText,
                        item.Reales.DisplayText,
                        item.Fallas.DisplayText,
                        item.Formacion.DisplayText);

                    if (report.RowStates.TryGetValue(i, out RowValidationState? state))
                    {
                        if (state.SurcoError)
                            MarkCellError(row.Cells[0], ColorCellErrorBack, ColorCellErrorFore, ColorCellErrorSelectionBack, ColorCellErrorSelectionFore);
                        if (state.ObjetivoError)
                            MarkCellError(row.Cells[1], ColorCellErrorBack, ColorCellErrorFore, ColorCellErrorSelectionBack, ColorCellErrorSelectionFore);
                        else if (state.ObjetivoMismatch)
                            MarkCellError(row.Cells[1], ColorCellMismatchBack, ColorCellMismatchFore, ColorCellMismatchSelectionBack, ColorCellMismatchSelectionFore);
                        if (state.RealesError)
                            MarkCellError(row.Cells[2], ColorCellErrorBack, ColorCellErrorFore, ColorCellErrorSelectionBack, ColorCellErrorSelectionFore);
                        if (state.FallasError)
                            MarkCellError(row.Cells[3], ColorCellErrorBack, ColorCellErrorFore, ColorCellErrorSelectionBack, ColorCellErrorSelectionFore);
                        if (state.FormacionError)
                            MarkCellError(row.Cells[4], ColorCellErrorBack, ColorCellErrorFore, ColorCellErrorSelectionBack, ColorCellErrorSelectionFore);
                    }

                    dgvRows[i] = row;
                }

                frm.dgvPlants.Rows.AddRange(dgvRows);
                frm.dgvPlants.ClearSelection();
            }
            finally
            {
                frm.dgvPlants.ResumeLayout();
                _isPopulatingGrid = false;
                UpdateSelectionSummary();
            }
        }

        private static void MarkCellError(
            DataGridViewCell cell,
            Color backColor,
            Color foreColor,
            Color selectionBackColor,
            Color selectionForeColor)
        {
            cell.Style.BackColor = backColor;
            cell.Style.ForeColor = foreColor;
            cell.Style.SelectionBackColor = selectionBackColor;
            cell.Style.SelectionForeColor = selectionForeColor;
        }

        private void UpdateColumnSummaries(List<ParsedPlantRow> rows)
        {
            if (frm == null) return;

            int surcosCount = 0;
            long sumObjetivo = 0;
            long sumReales = 0;
            long sumFallas = 0;
            long sumFormacion = 0;

            foreach (ParsedPlantRow row in rows)
            {
                if (!row.Surco.IsEmpty)
                    surcosCount++;

                if (row.Objetivo.IsValidNonNegativeInt)
                    sumObjetivo += row.Objetivo.IntValue;

                if (row.Reales.IsValidNonNegativeInt)
                    sumReales += row.Reales.IntValue;

                if (row.Fallas.IsValidNonNegativeInt)
                    sumFallas += row.Fallas.IntValue;

                if (row.Formacion.IsValidNonNegativeInt)
                    sumFormacion += row.Formacion.IntValue;
            }

            frm.txbSurcos.Text = surcosCount.ToString("N0", CultureEs);
            frm.txbObjetivos.Text = sumObjetivo.ToString("N0", CultureEs);
            frm.txbReales.Text = sumReales.ToString("N0", CultureEs);
            frm.txbFallas.Text = sumFallas.ToString("N0", CultureEs);
            frm.txbFormacion.Text = sumFormacion.ToString("N0", CultureEs);
        }

        private void ClearGridAndTotals()
        {
            if (frm == null) return;

            HasValidationErrors = false;
            _loadedRows = new List<ParsedPlantRow>();
            _isPopulatingGrid = true;
            try
            {
                frm.dgvPlants.Rows.Clear();
            }
            finally
            {
                _isPopulatingGrid = false;
            }

            frm.txbSurcos.Text = string.Empty;
            frm.txbObjetivos.Text = string.Empty;
            frm.txbReales.Text = string.Empty;
            frm.txbFallas.Text = string.Empty;
            frm.txbFormacion.Text = string.Empty;
            frm.txbCountSelected.Text = string.Empty;
            frm.txbSumSelect.Text = string.Empty;
        }

        private void UpdateSelectionSummary()
        {
            if (frm == null) return;

            DataGridViewSelectedCellCollection selected = frm.dgvPlants.SelectedCells;
            int count = selected.Count;

            if (count == 0)
            {
                frm.txbCountSelected.Text = string.Empty;
                frm.txbSumSelect.Text = string.Empty;
                return;
            }

            decimal sum = 0m;
            foreach (DataGridViewCell cell in selected)
            {
                string? raw = cell.Value?.ToString()?.Trim();
                if (string.IsNullOrEmpty(raw))
                    continue;

                if (decimal.TryParse(
                    raw,
                    NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out decimal numericValue))
                {
                    sum += numericValue;
                }
            }

            frm.txbCountSelected.Text = count.ToString("N0", CultureEs);
            frm.txbSumSelect.Text = sum.ToString("#,##0.########", CultureEs);
        }

        private void ShowMissingColumnsInfo()
        {
            if (frm == null) return;

            frm.lblSheetExcelInfo.ForeColor = ColorInfoError;
            frm.lblSheetExcelInfo.Text = MissingColumnsMessage;
            frm.lblSheetExcelInfo.Visible = true;
        }

        private void ClearSheetInfo()
        {
            if (frm == null) return;

            frm.lblSheetExcelInfo.Text = string.Empty;
            frm.lblSheetExcelInfo.Visible = false;
        }

        private void ApplyStatusPanelTheme(Color backColor, Color borderColor, Color foreColor)
        {
            if (frm == null) return;

            frm.pnlErrors.Back = backColor;
            frm.pnlErrors.BorderColor = borderColor;
            frm.rtbErrors.BackColor = backColor;
            frm.rtbErrors.ForeColor = foreColor;
            frm.pnlErrors.Invalidate();
        }

        private void ShowErrorsPanel(List<(string Category, string Message)> sections)
        {
            if (frm == null) return;

            ApplyStatusPanelTheme(ColorPanelErrorBack, ColorPanelErrorBorder, ColorPanelErrorFore);

            RichTextBox rtb = frm.rtbErrors;
            rtb.Clear();

            using var boldFont = new Font(rtb.Font, FontStyle.Bold);

            for (int i = 0; i < sections.Count; i++)
            {
                if (i > 0)
                    rtb.AppendText(Environment.NewLine);

                rtb.SelectionFont = boldFont;
                rtb.SelectionColor = ColorPanelErrorFore;
                rtb.AppendText(sections[i].Category + ": ");

                rtb.SelectionFont = rtb.Font;
                rtb.SelectionColor = ColorPanelErrorFore;
                rtb.AppendText(sections[i].Message);
            }

            rtb.SelectionStart = 0;
            rtb.SelectionLength = 0;

            frm.SetErrorsPanelVisible(true);
        }

        private void ShowSuccessPanel(List<int> addedLines, List<int> updatedLines, int skippedCount, string lotDisplay)
        {
            if (frm == null) return;

            ApplyStatusPanelTheme(ColorPanelSuccessBack, ColorPanelSuccessBorder, ColorPanelSuccessFore);

            RichTextBox rtb = frm.rtbErrors;
            rtb.Clear();

            using var boldFont = new Font(rtb.Font, FontStyle.Bold);

            rtb.SelectionFont = boldFont;
            rtb.SelectionColor = ColorPanelSuccessFore;
            rtb.AppendText("Guardado correctamente: ");

            var summary = new StringBuilder();
            summary.Append($"Surcos añadidos: {addedLines.Count.ToString("N0", CultureEs)}");
            if (addedLines.Count > 0)
                summary.Append($" {BuildSurcoRanges(addedLines)}");

            summary.Append($"  |  Surcos modificados: {updatedLines.Count.ToString("N0", CultureEs)}");
            if (updatedLines.Count > 0)
                summary.Append($" {BuildSurcoRanges(updatedLines)}");

            if (skippedCount > 0)
                summary.Append($"  |  Omitidos: {skippedCount.ToString("N0", CultureEs)}");
            if (!string.IsNullOrWhiteSpace(lotDisplay))
                summary.Append($"  —  Lote: {lotDisplay}");

            rtb.SelectionFont = rtb.Font;
            rtb.SelectionColor = ColorPanelSuccessFore;
            rtb.AppendText(summary.ToString());

            rtb.SelectionStart = 0;
            rtb.SelectionLength = 0;

            frm.SetErrorsPanelVisible(true);
            frm.pnlErrors.Invalidate();
        }

        private void HideErrorsPanel()
        {
            if (frm == null) return;

            frm.rtbErrors.Clear();
            frm.SetErrorsPanelVisible(false);
        }

        // ── Validaciones ────────────────────────────────────────────────────

        private static ValidationReport ValidateRows(List<ParsedPlantRow> rows)
        {
            var report = new ValidationReport();

            var surcoOccurrences = new Dictionary<int, List<int>>();
            var duplicateSurcoLabels = new List<string>();
            var duplicateSurcoSet = new HashSet<int>();
            var emptySurcoExcelRows = new List<int>();
            var invalidSurcoExcelRows = new List<int>();

            var invalidColumnSurcos = new List<string>();
            var invalidColumnSurcoSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var emptyColumnSurcos = new List<string>();
            var emptyColumnSurcoSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int emptyColumnCellsCount = 0;

            var objectiveMismatchSurcos = new List<string>();
            var objectiveMismatchSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < rows.Count; i++)
            {
                ParsedPlantRow row = rows[i];
                var state = new RowValidationState();

                string rowLabel;

                // 1) Validación SURCO: no vacío, entero > 0, no repetido
                if (row.Surco.IsEmpty)
                {
                    state.SurcoError = true;
                    emptySurcoExcelRows.Add(row.ExcelRowNumber);
                    rowLabel = $"Fila {row.ExcelRowNumber}";
                }
                else if (!row.Surco.IsExactInteger || row.Surco.IntValue <= 0)
                {
                    state.SurcoError = true;
                    invalidSurcoExcelRows.Add(row.ExcelRowNumber);
                    rowLabel = $"Fila {row.ExcelRowNumber}";
                }
                else
                {
                    int surcoNum = row.Surco.IntValue;
                    rowLabel = FormatSurcoLabel(surcoNum);

                    if (!surcoOccurrences.TryGetValue(surcoNum, out List<int>? indexes))
                    {
                        indexes = new List<int>();
                        surcoOccurrences[surcoNum] = indexes;
                    }
                    indexes.Add(i);

                    if (indexes.Count > 1 && duplicateSurcoSet.Add(surcoNum))
                    {
                        duplicateSurcoLabels.Add(rowLabel);
                    }
                }

                // 2) Validación COLUMNAS: enteros positivos (>= 0); OBJETIVO no vacío (REALES, FALLAS y FORMACION vacíos se convierten a 0)
                bool rowHasInvalidPlantValue = false;
                bool rowHasEmptyPlantValue = false;

                CheckPlantCell(row.Objetivo, ref state.ObjetivoError, ref rowHasInvalidPlantValue, ref rowHasEmptyPlantValue, ref emptyColumnCellsCount);
                CheckPlantCell(row.Reales, ref state.RealesError, ref rowHasInvalidPlantValue, ref rowHasEmptyPlantValue, ref emptyColumnCellsCount);
                CheckPlantCell(row.Fallas, ref state.FallasError, ref rowHasInvalidPlantValue, ref rowHasEmptyPlantValue, ref emptyColumnCellsCount);
                CheckPlantCell(row.Formacion, ref state.FormacionError, ref rowHasInvalidPlantValue, ref rowHasEmptyPlantValue, ref emptyColumnCellsCount);

                if (rowHasInvalidPlantValue && invalidColumnSurcoSet.Add(rowLabel))
                    invalidColumnSurcos.Add(rowLabel);

                if (rowHasEmptyPlantValue && emptyColumnSurcoSet.Add(rowLabel))
                    emptyColumnSurcos.Add(rowLabel);

                // 3) Validación OBJETIVO == REALES + FALLAS + FORMACION
                if (row.Objetivo.IsValidNonNegativeInt
                    && row.Reales.IsValidNonNegativeInt
                    && row.Fallas.IsValidNonNegativeInt
                    && row.Formacion.IsValidNonNegativeInt)
                {
                    long expectedSum = (long)row.Reales.IntValue + row.Fallas.IntValue + row.Formacion.IntValue;
                    if (row.Objetivo.IntValue != expectedSum)
                    {
                        state.ObjetivoMismatch = true;
                        if (objectiveMismatchSet.Add(rowLabel))
                            objectiveMismatchSurcos.Add(rowLabel);
                    }
                }

                report.RowStates[i] = state;
            }

            // Marcar TODAS las apariciones de cada surco repetido
            foreach (int dupSurco in duplicateSurcoSet)
            {
                foreach (int rowIndex in surcoOccurrences[dupSurco])
                {
                    report.RowStates[rowIndex].SurcoError = true;
                }
            }

            // Agrupar mensajes por clasificación
            var surcosParts = new List<string>();
            if (duplicateSurcoLabels.Count > 0)
                surcosParts.Add($"Surcos repetidos: {string.Join(", ", duplicateSurcoLabels)}");
            if (invalidSurcoExcelRows.Count > 0)
                surcosParts.Add($"Surcos no válidos (deben ser mayores a 0) en fila(s): {string.Join(", ", invalidSurcoExcelRows)}");
            if (emptySurcoExcelRows.Count > 0)
                surcosParts.Add($"Surcos vacíos en fila(s): {string.Join(", ", emptySurcoExcelRows)}");

            if (surcosParts.Count > 0)
                report.Sections.Add(("Surcos", string.Join(". ", surcosParts) + "."));

            if (invalidColumnSurcos.Count > 0 || emptyColumnCellsCount > 0)
            {
                string emptySuffix = $"({emptyColumnCellsCount} {(emptyColumnCellsCount == 1 ? "vacío" : "vacíos")})";
                string colMsg;

                if (invalidColumnSurcos.Count > 0 && emptyColumnCellsCount > 0)
                    colMsg = $"Valores no válidos en surco(s): {string.Join(", ", invalidColumnSurcos)}. {emptySuffix}";
                else if (invalidColumnSurcos.Count > 0)
                    colMsg = $"Valores no válidos en surco(s): {string.Join(", ", invalidColumnSurcos)}.";
                else
                    colMsg = $"Valores vacíos en surco(s): {string.Join(", ", emptyColumnSurcos)}. {emptySuffix}";

                report.Sections.Add(("Columnas", colMsg));
            }

            if (objectiveMismatchSurcos.Count > 0)
            {
                report.Sections.Add((
                    "Objetivo",
                    $"Las plantas objetivo no coinciden con las reales, fallas y formación en surco(s): {string.Join(", ", objectiveMismatchSurcos)}."));
            }

            return report;
        }

        private static void CheckPlantCell(
            ExcelCellValue cell,
            ref bool cellErrorFlag,
            ref bool rowHasInvalid,
            ref bool rowHasEmpty,
            ref int emptyCount)
        {
            if (cell.IsEmpty)
            {
                cellErrorFlag = true;
                rowHasEmpty = true;
                emptyCount++;
            }
            else if (!cell.IsValidNonNegativeInt)
            {
                cellErrorFlag = true;
                rowHasInvalid = true;
            }
        }

        private static string FormatSurcoLabel(int surco)
            => surco.ToString("000", CultureInfo.InvariantCulture);

        // ── Lectura de Excel (.xlsx con ClosedXML, .xls con NPOI) ───────────

        private static List<string> ReadSheetNames(string filePath)
        {
            var names = new List<string>();
            string ext = Path.GetExtension(filePath).ToLowerInvariant();

            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

            if (ext == ".xls")
            {
                IWorkbook workbook = new HSSFWorkbook(stream);
                for (int i = 0; i < workbook.NumberOfSheets; i++)
                    names.Add(workbook.GetSheetName(i));
            }
            else
            {
                using var workbook = new XLWorkbook(stream);
                foreach (IXLWorksheet ws in workbook.Worksheets)
                    names.Add(ws.Name);
            }

            return names;
        }

        private static SheetReadResult ReadSheetData(string filePath, string sheetName)
        {
            string ext = Path.GetExtension(filePath).ToLowerInvariant();
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

            return ext == ".xls"
                ? ReadSheetDataXls(stream, sheetName)
                : ReadSheetDataXlsx(stream, sheetName);
        }

        private static SheetReadResult ReadSheetDataXlsx(Stream stream, string sheetName)
        {
            using var workbook = new XLWorkbook(stream);
            if (!workbook.Worksheets.TryGetWorksheet(sheetName, out IXLWorksheet? ws) || ws == null)
                return SheetReadResult.MissingColumns();

            IXLRow? headerRow = ws.FirstRowUsed();
            if (headerRow == null)
                return SheetReadResult.MissingColumns();

            int headerRowNumber = headerRow.RowNumber();
            int firstCol = headerRow.FirstCellUsed()?.Address.ColumnNumber ?? 1;
            int lastCol = headerRow.LastCellUsed()?.Address.ColumnNumber ?? 0;

            var headerMap = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int c = firstCol; c <= lastCol; c++)
            {
                string rawHeader = GetXlsxCellDisplayString(ws.Cell(headerRowNumber, c));
                string normalized = NormalizeHeader(rawHeader);
                if (!string.IsNullOrEmpty(normalized) && !headerMap.ContainsKey(normalized))
                    headerMap[normalized] = c;
            }

            if (!TryResolveColumns(headerMap, out int colSurco, out int colObjetivo, out int colReales, out int colFallas, out int colFormacion))
                return SheetReadResult.MissingColumns();

            var rows = new List<ParsedPlantRow>();
            int lastRowNumber = ws.LastRowUsed()?.RowNumber() ?? headerRowNumber;

            for (int r = headerRowNumber + 1; r <= lastRowNumber; r++)
            {
                ExcelCellValue surco = ReadXlsxCell(ws.Cell(r, colSurco));
                ExcelCellValue objetivo = ReadXlsxCell(ws.Cell(r, colObjetivo));
                ExcelCellValue reales = colReales >= 0 ? ReadXlsxCell(ws.Cell(r, colReales)) : ExcelCellValue.Empty;
                ExcelCellValue fallas = colFallas >= 0 ? ReadXlsxCell(ws.Cell(r, colFallas)) : ExcelCellValue.Empty;
                ExcelCellValue formacion = colFormacion >= 0 ? ReadXlsxCell(ws.Cell(r, colFormacion)) : ExcelCellValue.Empty;

                if (surco.IsEmpty && objetivo.IsEmpty && reales.IsEmpty && fallas.IsEmpty && formacion.IsEmpty)
                    continue;

                reales = EmptyToZero(reales);
                fallas = EmptyToZero(fallas);
                formacion = EmptyToZero(formacion);

                rows.Add(new ParsedPlantRow(r, surco, objetivo, reales, fallas, formacion));
            }

            return new SheetReadResult(true, rows);
        }

        private static SheetReadResult ReadSheetDataXls(Stream stream, string sheetName)
        {
            IWorkbook workbook = new HSSFWorkbook(stream);
            ISheet? sheet = workbook.GetSheet(sheetName);
            if (sheet == null)
                return SheetReadResult.MissingColumns();

            IFormulaEvaluator evaluator = workbook.GetCreationHelper().CreateFormulaEvaluator();

            int headerRowIndex = -1;
            for (int r = sheet.FirstRowNum; r <= sheet.LastRowNum; r++)
            {
                IRow? candidate = sheet.GetRow(r);
                if (candidate != null && candidate.Cells.Any(c => !ReadXlsCell(c, evaluator).IsEmpty))
                {
                    headerRowIndex = r;
                    break;
                }
            }

            if (headerRowIndex < 0)
                return SheetReadResult.MissingColumns();

            IRow headerRow = sheet.GetRow(headerRowIndex);
            var headerMap = new Dictionary<string, int>(StringComparer.Ordinal);

            for (int c = 0; c < headerRow.LastCellNum; c++)
            {
                string rawHeader = ReadXlsCell(headerRow.GetCell(c), evaluator).DisplayText;
                string normalized = NormalizeHeader(rawHeader);
                if (!string.IsNullOrEmpty(normalized) && !headerMap.ContainsKey(normalized))
                    headerMap[normalized] = c;
            }

            if (!TryResolveColumns(headerMap, out int colSurco, out int colObjetivo, out int colReales, out int colFallas, out int colFormacion))
                return SheetReadResult.MissingColumns();

            var rows = new List<ParsedPlantRow>();

            for (int r = headerRowIndex + 1; r <= sheet.LastRowNum; r++)
            {
                IRow? row = sheet.GetRow(r);
                if (row == null) continue;

                ExcelCellValue surco = ReadXlsCell(row.GetCell(colSurco), evaluator);
                ExcelCellValue objetivo = ReadXlsCell(row.GetCell(colObjetivo), evaluator);
                ExcelCellValue reales = colReales >= 0 ? ReadXlsCell(row.GetCell(colReales), evaluator) : ExcelCellValue.Empty;
                ExcelCellValue fallas = colFallas >= 0 ? ReadXlsCell(row.GetCell(colFallas), evaluator) : ExcelCellValue.Empty;
                ExcelCellValue formacion = colFormacion >= 0 ? ReadXlsCell(row.GetCell(colFormacion), evaluator) : ExcelCellValue.Empty;

                if (surco.IsEmpty && objetivo.IsEmpty && reales.IsEmpty && fallas.IsEmpty && formacion.IsEmpty)
                    continue;

                reales = EmptyToZero(reales);
                fallas = EmptyToZero(fallas);
                formacion = EmptyToZero(formacion);

                rows.Add(new ParsedPlantRow(r + 1, surco, objetivo, reales, fallas, formacion));
            }

            return new SheetReadResult(true, rows);
        }

        private static ExcelCellValue EmptyToZero(ExcelCellValue cell)
            => cell.IsEmpty ? ExcelCellValue.Integer(0, "0") : cell;

        private static bool TryResolveColumns(
            Dictionary<string, int> headerMap,
            out int colSurco,
            out int colObjetivo,
            out int colReales,
            out int colFallas,
            out int colFormacion)
        {
            colSurco = colObjetivo = colReales = colFallas = colFormacion = -1;

            if (!headerMap.TryGetValue(ExcelColumns.Surco, out colSurco)
                || !headerMap.TryGetValue(ExcelColumns.Objetivo, out colObjetivo))
            {
                return false;
            }

            if (!headerMap.TryGetValue(ExcelColumns.Reales, out colReales))
                colReales = -1;
            if (!headerMap.TryGetValue(ExcelColumns.Fallas, out colFallas))
                colFallas = -1;
            if (!headerMap.TryGetValue(ExcelColumns.Formacion, out colFormacion))
                colFormacion = -1;

            return true;
        }

        private static string GetXlsxCellDisplayString(IXLCell cell)
        {
            if (cell.IsEmpty())
                return string.Empty;

            XLCellValue value = GetSafeXlsxValue(cell);
            return value.IsBlank ? string.Empty : value.ToString().Trim();
        }

        private static XLCellValue GetSafeXlsxValue(IXLCell cell)
        {
            try
            {
                return cell.Value;
            }
            catch
            {
                return cell.CachedValue;
            }
        }

        private static ExcelCellValue ReadXlsxCell(IXLCell cell)
        {
            if (cell.IsEmpty())
                return ExcelCellValue.Empty;

            XLCellValue val = GetSafeXlsxValue(cell);
            if (val.IsBlank)
                return ExcelCellValue.Empty;

            if (val.IsNumber)
            {
                double num = val.GetNumber();
                return FromNumericDouble(num);
            }

            if (val.IsText)
            {
                string text = val.GetText().Trim();
                return FromStringValue(text);
            }

            return ExcelCellValue.Invalid(val.ToString().Trim());
        }

        private static ExcelCellValue ReadXlsCell(ICell? cell, IFormulaEvaluator evaluator)
        {
            if (cell == null || cell.CellType == CellType.Blank)
                return ExcelCellValue.Empty;

            CellType effectiveType = cell.CellType;
            if (effectiveType == CellType.Formula)
            {
                try
                {
                    CellValue? evaluated = evaluator.Evaluate(cell);
                    if (evaluated == null || evaluated.CellType == CellType.Blank)
                        return ExcelCellValue.Empty;

                    return evaluated.CellType switch
                    {
                        CellType.Numeric => FromNumericDouble(evaluated.NumberValue),
                        CellType.String => FromStringValue(evaluated.StringValue?.Trim() ?? string.Empty),
                        CellType.Boolean => ExcelCellValue.Invalid(evaluated.BooleanValue.ToString()),
                        CellType.Error => ExcelCellValue.Invalid("#ERROR"),
                        _ => ExcelCellValue.Invalid(evaluated.FormatAsString()),
                    };
                }
                catch
                {
                    effectiveType = cell.CachedFormulaResultType;
                }
            }

            switch (effectiveType)
            {
                case CellType.Blank:
                    return ExcelCellValue.Empty;
                case CellType.Numeric:
                    if (DateUtil.IsCellDateFormatted(cell))
                        return ExcelCellValue.Invalid(cell.DateCellValue?.ToString("dd/MM/yyyy", CultureEs) ?? cell.ToString() ?? string.Empty);
                    return FromNumericDouble(cell.NumericCellValue);
                case CellType.String:
                    return FromStringValue(cell.StringCellValue?.Trim() ?? string.Empty);
                case CellType.Boolean:
                    return ExcelCellValue.Invalid(cell.BooleanCellValue.ToString());
                case CellType.Error:
                    return ExcelCellValue.Invalid("#ERROR");
                default:
                    return FromStringValue(cell.ToString()?.Trim() ?? string.Empty);
            }
        }

        private static ExcelCellValue FromNumericDouble(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return ExcelCellValue.Invalid(value.ToString(CultureInfo.InvariantCulture));

            double rounded = Math.Round(value);
            if (Math.Abs(value - rounded) < 1e-9 && rounded >= int.MinValue && rounded <= int.MaxValue)
            {
                int intVal = (int)rounded;
                return ExcelCellValue.Integer(intVal, intVal.ToString(CultureInfo.InvariantCulture));
            }

            return ExcelCellValue.Invalid(value.ToString("0.########", CultureInfo.InvariantCulture));
        }

        private static ExcelCellValue FromStringValue(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return ExcelCellValue.Empty;

            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int intVal))
                return ExcelCellValue.Integer(intVal, text);

            return ExcelCellValue.Invalid(text);
        }

        /// <summary>Normaliza un encabezado quitando acentos, espacios y convirtiéndolo a mayúsculas.</summary>
        private static string NormalizeHeader(string? rawHeader)
        {
            if (string.IsNullOrWhiteSpace(rawHeader))
                return string.Empty;

            string decomposed = rawHeader.Trim().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(decomposed.Length);

            foreach (char c in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            return sb.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
        }

        private static bool IsFileLocked(string filePath)
        {
            if (!File.Exists(filePath))
                return false;

            try
            {
                using var stream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                return true;
            }

            return false;
        }

        // ── Modelos internos ────────────────────────────────────────────────

        private readonly record struct ExistingPlantRecord(int Planned, int Actual, int Failed, int Formation);

        private readonly record struct ExcelCellValue(bool IsEmpty, bool IsExactInteger, int IntValue, string DisplayText)
        {
            public static readonly ExcelCellValue Empty = new(true, false, 0, string.Empty);

            public bool IsValidNonNegativeInt => !IsEmpty && IsExactInteger && IntValue >= 0;

            public static ExcelCellValue Integer(int value, string displayText)
                => new(false, true, value, displayText);

            public static ExcelCellValue Invalid(string displayText)
                => new(false, false, 0, displayText);
        }

        private sealed class ParsedPlantRow
        {
            public ParsedPlantRow(
                int excelRowNumber,
                ExcelCellValue surco,
                ExcelCellValue objetivo,
                ExcelCellValue reales,
                ExcelCellValue fallas,
                ExcelCellValue formacion)
            {
                ExcelRowNumber = excelRowNumber;
                Surco = surco;
                Objetivo = objetivo;
                Reales = reales;
                Fallas = fallas;
                Formacion = formacion;
            }

            public int ExcelRowNumber { get; }
            public ExcelCellValue Surco { get; }
            public ExcelCellValue Objetivo { get; }
            public ExcelCellValue Reales { get; }
            public ExcelCellValue Fallas { get; }
            public ExcelCellValue Formacion { get; }
        }

        private sealed class SheetReadResult
        {
            public bool HasAllRequiredColumns { get; }
            public List<ParsedPlantRow> Rows { get; }

            public SheetReadResult(bool hasAllRequiredColumns, List<ParsedPlantRow> rows)
            {
                HasAllRequiredColumns = hasAllRequiredColumns;
                Rows = rows;
            }

            public static SheetReadResult MissingColumns() => new(false, new List<ParsedPlantRow>());
        }

        private sealed class RowValidationState
        {
            public bool SurcoError;
            public bool ObjetivoError;
            public bool ObjetivoMismatch;
            public bool RealesError;
            public bool FallasError;
            public bool FormacionError;
        }

        private sealed class ValidationReport
        {
            public Dictionary<int, RowValidationState> RowStates { get; } = new();
            public List<(string Category, string Message)> Sections { get; } = new();
            public bool HasErrors => Sections.Count > 0;
        }
    }
}
