using SisUvex.Catalogos.Metods.ComboBoxes;
using SisUvex.Catalogos.Metods.Extentions;
using SisUvex.Catalogos.Metods.Querys;
using SisUvex;
using System.Data;
using System.Globalization;
using System.Media;
using System.Text;
using DrawingColor = System.Drawing.Color;
using static SisUvex.Catalogos.Metods.ClsObject;

namespace SisUvex.Nomina.CONTRATO.Attendance
{
    internal class ClsPayrollAttendance
    {
        private const string Title = "Asistencia contrato";
        private const string UserColumnName = "Anotador";

        private static readonly Font GroupFont = new("Segoe UI Semibold", 10F, FontStyle.Regular);
        private static readonly Font MarkFont = new("Segoe UI", 9F, FontStyle.Bold);
        private static readonly DrawingColor GroupBack = DrawingColor.FromArgb(217, 225, 242);
        private static readonly DrawingColor GroupFore = DrawingColor.FromArgb(30, 41, 59);
        private static readonly DrawingColor AttendanceBack = DrawingColor.FromArgb(226, 242, 214);
        private static readonly DrawingColor AttendanceSelected = DrawingColor.FromArgb(143, 191, 122);
        private static readonly DrawingColor TotalBack = DrawingColor.FromArgb(255, 242, 204);

        public FrmPayrollAttendance? frm;

        private AttendanceReport? _report;

        public void BeginForm()
        {
            if (frm == null) return;

            if (frm.WindowState != FormWindowState.Maximized)
                frm.WindowState = FormWindowState.Maximized;

            frm.dtpDate1.Value = DateTime.Today;
            frm.dtpDate2.Value = DateTime.Today;
            frm.txbSelectedCount.Text = "0";

            SetControls();
            SetupExcelSheetCheckboxes();
            SelectSeasonForToday();
        }

        private void SetControls()
        {
            if (frm == null) return;

            ClsComboBoxes.CboLoadActives(frm.cboSeason, Season.Cbo);
            if (frm.cboSeason.DataSource is DataTable dtSeason && !dtSeason.Columns.Contains(Season.ColumnStartDate))
            {
                ClsComboBoxes.InvalidateCache(Season.Cbo);
                ClsComboBoxes.CboLoadActives(frm.cboSeason, Season.Cbo);
            }

            ClsComboBoxes.CboLoadActives(frm.cboContractor, Contractor.Cbo);
            ClsComboBoxes.CboLoadActives(frm.cboWorkGroup, WorkGroup.Cbo);
            UserFilter.SetCboAnotadores(frm.cboUser);

            var workGroupFilters = new List<(ComboBox, string)>
            {
                (frm.cboContractor, Contractor.ColumnId),
                (frm.cboSeason, Season.ColumnId),
            };

            var userFilters = new List<(ComboBox, string)>
            {
                (frm.cboContractor, Contractor.ColumnId),
                (frm.cboWorkGroup, WorkGroup.ColumnId),
            };

            ClsComboBoxes.Events.CboApplyEventFilterAllForOne(frm.cboWorkGroup, null, workGroupFilters);
            ClsComboBoxes.Events.CboApplyEventFilterAllForOne(frm.cboUser, null, userFilters);

            frm.cboSeason.SelectedIndexChanged -= CboSeason_SelectedIndexChanged;
            frm.cboSeason.SelectedIndexChanged += CboSeason_SelectedIndexChanged;
        }

        private void SetupExcelSheetCheckboxes()
        {
            if (frm == null) return;

            AntdUI.Checkbox[] boxes =
            {
                frm.chbSheetAnotador,
                frm.chbSheetCuadrilla,
                frm.chbSheetConcentrado,
                frm.chbSheetResumen,
            };

            foreach (AntdUI.Checkbox box in boxes)
            {
                box.Checked = true;
                box.CheckedChanged -= ExcelSheetCheckbox_CheckedChanged;
                box.CheckedChanged += ExcelSheetCheckbox_CheckedChanged;
            }
        }

        private void ExcelSheetCheckbox_CheckedChanged(object? sender, AntdUI.BoolEventArgs e)
        {
            if (GetExcelSheetSelection().HasAny) return;
            if (sender is AntdUI.Checkbox box)
            {
                box.Checked = true;
                SystemSounds.Exclamation.Play();
            }
        }

        private void CboSeason_SelectedIndexChanged(object? sender, EventArgs e)
            => ApplySeasonDatesToDatePickers();

        /// <summary>
        /// Fecha inicial = inicio de la temporada.
        /// Fecha final = hoy si hoy no pasa del fin de temporada; si ya pasó, el fin de temporada.
        /// </summary>
        private void ApplySeasonDatesToDatePickers()
        {
            if (frm == null || frm.cboSeason.SelectedIndex < 1) return;
            if (frm.cboSeason.SelectedItem is not DataRowView drv) return;
            if (!TryReadSeasonDates(drv, out DateTime seasonStart, out DateTime seasonEnd)) return;

            DateTime today = DateTime.Today;
            DateTime end = today <= seasonEnd ? today : seasonEnd;
            if (end < seasonStart)
                end = seasonStart;

            frm.dtpDate1.Value = seasonStart;
            frm.dtpDate2.Value = end;
        }

        private void SelectSeasonForToday()
        {
            if (frm == null) return;

            DateTime today = DateTime.Today;
            int currentIndex = -1;
            DateTime currentStart = DateTime.MinValue;
            int pastIndex = -1;
            DateTime pastEnd = DateTime.MinValue;
            int futureIndex = -1;
            DateTime futureStart = DateTime.MaxValue;

            for (int i = 0; i < frm.cboSeason.Items.Count; i++)
            {
                if (frm.cboSeason.Items[i] is not DataRowView drv) continue;
                if (!TryReadSeasonDates(drv, out DateTime start, out DateTime end)) continue;

                if (today >= start && today <= end)
                {
                    if (currentIndex < 0 || start > currentStart)
                    {
                        currentIndex = i;
                        currentStart = start;
                    }
                }
                else if (end < today && end >= pastEnd)
                {
                    pastIndex = i;
                    pastEnd = end;
                }
                else if (start > today && start < futureStart)
                {
                    futureIndex = i;
                    futureStart = start;
                }
            }

            int index = currentIndex >= 0 ? currentIndex : pastIndex >= 0 ? pastIndex : futureIndex;
            if (index >= 0)
                frm.cboSeason.SelectedIndex = index;
        }

        private static bool TryReadSeasonDates(DataRowView drv, out DateTime start, out DateTime end)
        {
            start = default;
            end = default;

            DataTable table = drv.Row.Table;
            if (!table.Columns.Contains(Season.ColumnStartDate) || !table.Columns.Contains(Season.ColumnEndDate))
                return false;
            if (drv.Row[Season.ColumnStartDate] is DBNull || drv.Row[Season.ColumnEndDate] is DBNull)
                return false;

            start = Convert.ToDateTime(drv.Row[Season.ColumnStartDate]).Date;
            end = Convert.ToDateTime(drv.Row[Season.ColumnEndDate]).Date;
            return true;
        }

        public void BtnLoadReport()
        {
            if (frm == null) return;
            if (!TryReadFilters(out AttendanceFilters filters)) return;

            Cursor previous = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            frm.UseWaitCursor = true;
            try
            {
                DataTable table = QueryAttendance(filters);
                if (table.Columns.Count == 0)
                {
                    ClearReport();
                    return;
                }

                AttendanceReport report = BuildReport(table, filters);
                if (report.ByAnotador.Count == 0)
                {
                    ClearReport();
                    MessageBox.Show(
                        "No hay asistencias para los filtros seleccionados.",
                        Title,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                _report = report;
                BindGrid(report);
            }
            catch (Exception ex)
            {
                ClearReport();
                MessageBox.Show(ex.ToString(), Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                frm.UseWaitCursor = false;
                Cursor.Current = previous;
            }
        }

        public void BtnGenerateExcelReport()
        {
            if (frm == null) return;

            if (_report == null || _report.ByAnotador.Count == 0)
            {
                MessageBox.Show(
                    "No hay datos para generar el reporte. Carga las asistencias antes de exportar.",
                    Title,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            AttendanceExcelSelection selection = GetExcelSheetSelection();
            if (!selection.HasAny)
            {
                MessageBox.Show(
                    "Selecciona al menos una hoja de reporte para generar el Excel.",
                    Title,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            new ClsExcelPayrollAttendance().Generate(_report, selection);
        }

        private AttendanceExcelSelection GetExcelSheetSelection()
        {
            if (frm == null) return new AttendanceExcelSelection();
            return new AttendanceExcelSelection
            {
                PorAnotador = frm.chbSheetAnotador.Checked,
                PorCuadrilla = frm.chbSheetCuadrilla.Checked,
                Concentrado = frm.chbSheetConcentrado.Checked,
                Resumen = frm.chbSheetResumen.Checked,
            };
        }

        private bool TryReadFilters(out AttendanceFilters filters)
        {
            filters = new AttendanceFilters();
            if (frm == null) return false;

            string? idSeason = frm.cboSeason.ComboValueOrNull();
            if (string.IsNullOrWhiteSpace(idSeason))
            {
                MessageBox.Show("Seleccione una temporada.", Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                frm.cboSeason.Focus();
                return false;
            }

            DateTime dateFrom = frm.dtpDate1.Value.Date;
            DateTime dateTo = frm.dtpDate2.Value.Date;
            if (dateFrom > dateTo)
            {
                MessageBox.Show(
                    "La fecha inicial no puede ser mayor que la fecha final.",
                    Title,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                frm.dtpDate1.Focus();
                return false;
            }

            filters = new AttendanceFilters
            {
                IdSeason = idSeason,
                IdContractor = frm.cboContractor.ComboValueOrNull(),
                IdWorkGroup = frm.cboWorkGroup.ComboValueOrNull(),
                IdUser = frm.cboUser.ComboValueOrNull(),
                DateFrom = dateFrom,
                DateTo = dateTo,
                Season = GetComboLabelText(frm.cboSeason, Season.ColumnName),
                Contractor = GetComboLabelText(frm.cboContractor, Contractor.ColumnName),
                WorkGroup = GetComboLabelText(frm.cboWorkGroup, WorkGroup.ColumnName),
                User = GetComboLabelText(frm.cboUser, UserColumnName),
            };
            return true;
        }

        private static string GetComboLabelText(ComboBox combo, string columnName)
        {
            if (combo.SelectedIndex < 1)
                return string.Empty;

            try
            {
                object value = combo.GetColumnValue(columnName);
                string text = value == null || value == DBNull.Value ? string.Empty : value.ToString()?.Trim() ?? string.Empty;
                return string.IsNullOrWhiteSpace(text) ? combo.Text?.Trim() ?? string.Empty : text;
            }
            catch
            {
                return combo.Text?.Trim() ?? string.Empty;
            }
        }

        private void ClearReport()
        {
            _report = null;
            if (frm == null) return;

            frm.dgvReport.DataSource = null;
            frm.txbSelectedCount.Text = "0";
        }

        private DataTable QueryAttendance(AttendanceFilters filters)
        {
            string escapedDbUsers = GetEscapedUsersDatabaseName();
            var parameters = new Dictionary<string, object>
            {
                ["@dateFrom"] = filters.DateFrom,
                ["@dateToExclusive"] = filters.DateTo.AddDays(1),
            };

            var sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine("    LTRIM(RTRIM(CAST(pair.n_pairNumber AS varchar(10)))) AS NUMERO,");
            sql.AppendLine("    pair.n_pair_sort_order AS ORDEN_NUM,");
            sql.AppendLine("    LTRIM(RTRIM(CAST(pair.id_employee AS varchar(20)))) AS CODIGO,");
            sql.AppendLine("    CONCAT_WS('/',");
            sql.AppendLine("        NULLIF(LTRIM(RTRIM(emp.v_lastNamePat)), ''),");
            sql.AppendLine("        NULLIF(LTRIM(RTRIM(emp.v_lastNameMat)), ''),");
            sql.AppendLine("        NULLIF(LTRIM(RTRIM(emp.v_name)), '')) AS NOMBRE,");
            sql.AppendLine("    LTRIM(RTRIM(CAST(emp.id_paymentPlace AS varchar(20)))) AS LP,");
            sql.AppendLine("    LTRIM(RTRIM(CAST(pair.id_workGroup AS varchar(20)))) AS idWorkGroup,");
            sql.AppendLine("    LTRIM(RTRIM(wgp.v_nameWorkGroup)) AS CUADRILLA,");
            sql.AppendLine("    LTRIM(RTRIM(CAST(wgp.id_contractor AS varchar(20)))) AS idContractor,");
            sql.AppendLine("    LTRIM(RTRIM(con.v_nameContractor)) AS CONTRATISTA,");
            sql.AppendLine("    LTRIM(RTRIM(CAST(pair.c_codigo_usu AS varchar(20)))) AS idUser,");
            sql.AppendLine("    LTRIM(RTRIM(usu.v_nombre_usu)) AS ANOTADOR,");
            sql.AppendLine("    pair.d_workDay AS FECHA");
            sql.AppendLine("FROM dbo.Nom_EmployeeWorkGroupPairDaily pair");
            sql.AppendLine($"LEFT JOIN [{escapedDbUsers}].dbo.usuario usu ON usu.c_codigo_usu = pair.c_codigo_usu");
            sql.AppendLine("LEFT JOIN dbo.Nom_Employees emp ON emp.id_employee = pair.id_employee");
            sql.AppendLine("LEFT JOIN dbo.Pack_WorkGroup wgp ON wgp.id_workGroup = pair.id_workGroup");
            sql.AppendLine("LEFT JOIN dbo.Pack_Contractor con ON con.id_contractor = wgp.id_contractor");
            sql.AppendLine("WHERE pair.c_status = 'A'");
            sql.AppendLine("  AND pair.d_workDay >= @dateFrom");
            sql.AppendLine("  AND pair.d_workDay < @dateToExclusive");

            AddExpressionFilter(sql, parameters, "@idSeason", "wgp.id_season", filters.IdSeason);
            AddExpressionFilter(sql, parameters, "@idWorkGroup", "pair.id_workGroup", filters.IdWorkGroup);
            AddExpressionFilter(sql, parameters, "@idContractor", "wgp.id_contractor", filters.IdContractor);
            AddUserIdFilter(sql, parameters, "pair.c_codigo_usu", filters.IdUser);

            return ClsQuerysDB.ExecuteParameterizedQuery(sql.ToString(), parameters);
        }

        private static void AddExpressionFilter(
            StringBuilder sql,
            Dictionary<string, object> parameters,
            string parameterName,
            string sqlExpression,
            string? selectedValue)
        {
            if (string.IsNullOrWhiteSpace(selectedValue))
                return;

            sql.AppendLine($"  AND {sqlExpression} = {parameterName}");
            parameters[parameterName] = selectedValue.Trim();
        }

        private static void AddUserIdFilter(
            StringBuilder sql,
            Dictionary<string, object> parameters,
            string sqlColumn,
            string? idUser)
        {
            if (string.IsNullOrWhiteSpace(idUser))
                return;

            if (int.TryParse(idUser, out int idUserInt))
            {
                sql.AppendLine($"  AND {sqlColumn} = @idUser");
                parameters["@idUser"] = idUserInt;
            }
            else
            {
                sql.AppendLine($"  AND CAST({sqlColumn} AS varchar(20)) = @idUser");
                parameters["@idUser"] = idUser.Trim();
            }
        }

        private static string GetEscapedUsersDatabaseName()
        {
            SQLControl sql = new();
            string dbUsers = sql.dbConn?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(dbUsers))
                throw new InvalidOperationException("No está configurada la base de datos de usuarios (dbConn) en SQLControl.");

            return dbUsers.Replace("]", "]]");
        }

        private static AttendanceReport BuildReport(DataTable table, AttendanceFilters filters)
        {
            List<AttendanceHit> hits = ReadHits(table);
            List<DateTime> days = EachDay(filters.DateFrom, filters.DateTo).ToList();

            return new AttendanceReport
            {
                DateFrom = filters.DateFrom,
                DateTo = filters.DateTo,
                FiltersText = filters.ToFiltersText(),
                Days = days,
                ByAnotador = BuildEmployees(hits, includeUser: true),
                ByWorkGroup = BuildEmployees(hits, includeUser: false),
            };
        }

        private static List<AttendanceHit> ReadHits(DataTable table)
        {
            var hits = new List<AttendanceHit>(table.Rows.Count);
            foreach (DataRow row in table.Rows)
            {
                DateTime fecha = ReadDate(row["FECHA"]);
                string codigo = ReadText(row["CODIGO"]);
                if (fecha == DateTime.MinValue || string.IsNullOrWhiteSpace(codigo))
                    continue;

                string numeroRaw = ReadText(row["NUMERO"]);
                int numeroSort = int.TryParse(numeroRaw, out int numero) ? numero : int.MaxValue;
                string nombre = ReadText(row["NOMBRE"]);

                hits.Add(new AttendanceHit
                {
                    Fecha = fecha,
                    Numero = FormatNumero(numeroRaw),
                    NumeroSort = numeroSort,
                    SortOrder = ReadSortOrder(row["ORDEN_NUM"]),
                    Codigo = codigo,
                    Nombre = string.IsNullOrWhiteSpace(nombre) ? codigo : nombre,
                    Lp = ReadText(row["LP"]),
                    IdWorkGroup = ReadText(row["idWorkGroup"]),
                    Cuadrilla = Display(ReadText(row["CUADRILLA"]), "Sin cuadrilla"),
                    IdContractor = ReadText(row["idContractor"]),
                    Contratista = Display(ReadText(row["CONTRATISTA"]), "Sin contratista"),
                    IdUser = ReadText(row["idUser"]),
                    Anotador = Display(ReadText(row["ANOTADOR"]), Display(ReadText(row["idUser"]), "Sin anotador")),
                });
            }

            return hits;
        }

        private static List<AttendanceEmployee> BuildEmployees(List<AttendanceHit> hits, bool includeUser)
        {
            var map = new Dictionary<string, AttendanceEmployee>(StringComparer.OrdinalIgnoreCase);
            foreach (AttendanceHit hit in hits)
            {
                string key = includeUser
                    ? $"{hit.IdContractor}|{hit.IdWorkGroup}|{hit.IdUser}|{hit.Codigo}"
                    : $"{hit.IdContractor}|{hit.IdWorkGroup}|{hit.Codigo}";

                if (!map.TryGetValue(key, out AttendanceEmployee? employee))
                {
                    employee = AttendanceEmployee.FromHit(hit, includeUser);
                    map[key] = employee;
                }
                else
                {
                    employee.ConsiderPair(hit);
                }

                employee.Days.Add(hit.Fecha);
            }

            return map.Values
                .OrderBy(e => e.Contratista, StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(e => e.Cuadrilla, StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(e => e.Anotador, StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(e => e.NumeroSort)
                .ThenBy(e => e.Nombre, StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(e => e.Codigo, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private void BindGrid(AttendanceReport report)
        {
            if (frm == null) return;

            DataTable view = BuildPreviewTable(report);
            DataGridView grid = frm.dgvReport;
            grid.SuspendLayout();
            try
            {
                grid.DataSource = null;
                grid.AutoGenerateColumns = true;
                grid.DataSource = view;
                StyleGrid(grid, report.Days);
                grid.ClearSelection();
            }
            finally
            {
                grid.ResumeLayout();
            }

            frm.txbSelectedCount.Text = "0";
        }

        private static DataTable BuildPreviewTable(AttendanceReport report)
        {
            DataTable view = new();
            view.Columns.Add(AttendanceColumns.Numero, typeof(string));
            view.Columns.Add(AttendanceColumns.Codigo, typeof(string));
            view.Columns.Add(AttendanceColumns.Nombre, typeof(string));
            view.Columns.Add(AttendanceColumns.Lp, typeof(string));
            foreach (DateTime day in report.Days)
                view.Columns.Add(AttendanceColumns.Day(day), typeof(string));
            view.Columns.Add(AttendanceColumns.Total, typeof(int));
            view.Columns.Add(AttendanceColumns.Kind, typeof(string));

            foreach (IGrouping<AttendanceGroupKey, AttendanceEmployee> group in AttendanceGrouping.ByAnotador(report.ByAnotador))
            {
                DataRow header = view.NewRow();
                header[AttendanceColumns.Nombre] =
                    $"CONTRATISTA: {group.Key.Contratista} | CUADRILLA: {group.Key.Cuadrilla} | ANOTADOR: {group.Key.Anotador}";
                header[AttendanceColumns.Kind] = AttendanceColumns.KindGroup;
                view.Rows.Add(header);

                foreach (AttendanceEmployee employee in group)
                {
                    DataRow row = view.NewRow();
                    row[AttendanceColumns.Numero] = employee.Numero;
                    row[AttendanceColumns.Codigo] = employee.Codigo;
                    row[AttendanceColumns.Nombre] = employee.Nombre;
                    row[AttendanceColumns.Lp] = employee.Lp;

                    int total = 0;
                    foreach (DateTime day in report.Days)
                    {
                        if (!employee.Days.Contains(day)) continue;
                        row[AttendanceColumns.Day(day)] = AttendanceColumns.Mark;
                        total++;
                    }

                    row[AttendanceColumns.Total] = total;
                    row[AttendanceColumns.Kind] = AttendanceColumns.KindEmployee;
                    view.Rows.Add(row);
                }

                DataRow spacer = view.NewRow();
                spacer[AttendanceColumns.Kind] = AttendanceColumns.KindSpacer;
                view.Rows.Add(spacer);
            }

            return view;
        }

        private static void StyleGrid(DataGridView grid, List<DateTime> days)
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            StyleFixedColumn(grid, AttendanceColumns.Numero, 72, DataGridViewContentAlignment.MiddleCenter);
            StyleFixedColumn(grid, AttendanceColumns.Codigo, 72, DataGridViewContentAlignment.MiddleCenter);
            StyleFixedColumn(grid, AttendanceColumns.Nombre, 299, DataGridViewContentAlignment.MiddleLeft);
            StyleFixedColumn(grid, AttendanceColumns.Lp, 53, DataGridViewContentAlignment.MiddleCenter);

            foreach (DateTime day in days)
            {
                if (!grid.Columns.Contains(AttendanceColumns.Day(day))) continue;
                DataGridViewColumn column = grid.Columns[AttendanceColumns.Day(day)];
                column.HeaderText = AttendanceColumns.DayHeader(day);
                column.Width = 58;
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            StyleFixedColumn(grid, AttendanceColumns.Total, 72, DataGridViewContentAlignment.MiddleCenter);
            if (grid.Columns.Contains(AttendanceColumns.Kind))
                grid.Columns[AttendanceColumns.Kind].Visible = false;

            if (grid.Columns.Contains(AttendanceColumns.Lp))
                grid.Columns[AttendanceColumns.Lp].Frozen = true;

            foreach (DataGridViewRow row in grid.Rows)
            {
                string kind = row.Cells[AttendanceColumns.Kind].Value?.ToString() ?? string.Empty;
                if (kind == AttendanceColumns.KindSpacer)
                    row.Height = 8;
                else if (kind == AttendanceColumns.KindGroup)
                    row.Height = 30;
            }
        }

        private static void StyleFixedColumn(
            DataGridView grid,
            string name,
            int width,
            DataGridViewContentAlignment alignment)
        {
            if (!grid.Columns.Contains(name)) return;
            DataGridViewColumn column = grid.Columns[name];
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            column.Width = width;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.DefaultCellStyle.Alignment = alignment;
        }

        public void FormatCell(DataGridViewCellFormattingEventArgs e)
        {
            if (frm == null || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            DataGridView grid = frm.dgvReport;
            if (!grid.Columns.Contains(AttendanceColumns.Kind)) return;

            string kind = grid.Rows[e.RowIndex].Cells[AttendanceColumns.Kind].Value?.ToString() ?? string.Empty;
            string column = grid.Columns[e.ColumnIndex].Name;

            if (kind == AttendanceColumns.KindGroup)
            {
                e.CellStyle.BackColor = GroupBack;
                e.CellStyle.ForeColor = GroupFore;
                e.CellStyle.SelectionBackColor = GroupBack;
                e.CellStyle.SelectionForeColor = GroupFore;
                e.CellStyle.Font = GroupFont;
                return;
            }

            if (kind != AttendanceColumns.KindEmployee) return;

            if (AttendanceColumns.IsDay(column)
                && string.Equals(Convert.ToString(e.Value), AttendanceColumns.Mark, StringComparison.Ordinal))
            {
                e.CellStyle.BackColor = AttendanceBack;
                e.CellStyle.SelectionBackColor = AttendanceSelected;
                e.CellStyle.SelectionForeColor = DrawingColor.FromArgb(20, 50, 20);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                e.CellStyle.Font = MarkFont;
                return;
            }

            if (column == AttendanceColumns.Total && e.Value != null && e.Value != DBNull.Value)
            {
                e.CellStyle.BackColor = TotalBack;
                e.CellStyle.SelectionBackColor = DrawingColor.FromArgb(245, 210, 120);
                e.CellStyle.Font = MarkFont;
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        public void PaintGroupCell(DataGridViewCellPaintingEventArgs e)
        {
            if (frm == null || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            DataGridView grid = frm.dgvReport;
            if (!grid.Columns.Contains(AttendanceColumns.Kind)) return;

            string kind = grid.Rows[e.RowIndex].Cells[AttendanceColumns.Kind].Value?.ToString() ?? string.Empty;
            if (kind != AttendanceColumns.KindGroup) return;

            e.Handled = true;
            using (var brush = new SolidBrush(GroupBack))
                e.Graphics.FillRectangle(brush, e.CellBounds);
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);

            Rectangle rowRect = grid.GetRowDisplayRectangle(e.RowIndex, false);
            if (rowRect.Width <= 0 || rowRect.Height <= 0) return;

            string title = grid.Rows[e.RowIndex].Cells[AttendanceColumns.Nombre].Value?.ToString() ?? string.Empty;
            var textRect = new Rectangle(rowRect.X + 8, rowRect.Y, Math.Max(0, rowRect.Width - 12), rowRect.Height);
            TextRenderer.DrawText(
                e.Graphics,
                title,
                GroupFont,
                textRect,
                GroupFore,
                TextFormatFlags.Left
                | TextFormatFlags.VerticalCenter
                | TextFormatFlags.EndEllipsis
                | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine);
        }

        public void UpdateSelectedCount()
        {
            if (frm == null || frm.txbSelectedCount.IsDisposed) return;

            DataGridView grid = frm.dgvReport;
            int count = 0;
            if (!grid.IsDisposed && grid.Columns.Contains(AttendanceColumns.Kind))
            {
                foreach (DataGridViewCell cell in grid.SelectedCells)
                {
                    if (cell.RowIndex < 0 || cell.OwningColumn == null) continue;
                    if (!AttendanceColumns.IsDay(cell.OwningColumn.Name)) continue;
                    if (string.Equals(Convert.ToString(cell.Value), AttendanceColumns.Mark, StringComparison.Ordinal))
                        count++;
                }
            }

            frm.txbSelectedCount.Text = count.ToString();
        }

        private static IEnumerable<DateTime> EachDay(DateTime from, DateTime to)
        {
            for (DateTime day = from.Date; day <= to.Date; day = day.AddDays(1))
                yield return day;
        }

        private static string ReadText(object? value)
            => value == null || value == DBNull.Value ? string.Empty : value.ToString()?.Trim() ?? string.Empty;

        private static DateTime ReadDate(object? value)
        {
            if (value == null || value == DBNull.Value) return DateTime.MinValue;
            if (value is DateTime date) return date.Date;
            return DateTime.TryParse(value.ToString(), out DateTime parsed) ? parsed.Date : DateTime.MinValue;
        }

        private static int ReadSortOrder(object? value)
        {
            if (value == null || value == DBNull.Value) return int.MaxValue;
            return int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out int sort) ? sort : int.MaxValue;
        }

        private static string FormatNumero(string raw)
        {
            string value = raw.Trim();
            return int.TryParse(value, out int number) ? number.ToString("000") : value;
        }

        private static string Display(string value, string fallback)
            => string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
    }

    internal static class AttendanceColumns
    {
        public const string Numero = "NUMERO";
        public const string Codigo = "CODIGO";
        public const string Nombre = "NOMBRE";
        public const string Lp = "LP";
        public const string Total = "TOTAL";
        public const string Kind = "RowKind";
        public const string Mark = "A";
        public const string KindGroup = "G";
        public const string KindEmployee = "E";
        public const string KindSpacer = "S";

        public static readonly CultureInfo CultureEs = CultureInfo.GetCultureInfo("es-MX");

        public static string Day(DateTime day) => "D_" + day.ToString("yyyyMMdd", CultureInfo.InvariantCulture);

        public static string DayHeader(DateTime day)
            => day.ToString("dd-MMM", CultureEs) + "\n" + day.ToString("ddd", CultureEs);

        public static bool IsDay(string? name)
            => name != null && name.Length == 10 && name.StartsWith("D_", StringComparison.Ordinal);
    }

    internal sealed class AttendanceFilters
    {
        public string IdSeason { get; init; } = string.Empty;
        public string? IdContractor { get; init; }
        public string? IdWorkGroup { get; init; }
        public string? IdUser { get; init; }
        public DateTime DateFrom { get; init; }
        public DateTime DateTo { get; init; }
        public string Season { get; init; } = string.Empty;
        public string Contractor { get; init; } = string.Empty;
        public string WorkGroup { get; init; } = string.Empty;
        public string User { get; init; } = string.Empty;

        public string ToFiltersText()
        {
            var parts = new List<string>
            {
                $"Fechas: {DateFrom:dd/MM/yyyy} al {DateTo:dd/MM/yyyy}",
            };

            Add("Temporada", Season);
            Add("Contratista", Contractor);
            Add("Cuadrilla", WorkGroup);
            Add("Anotador", User);
            return string.Join("  |  ", parts);

            void Add(string label, string value)
            {
                if (!string.IsNullOrWhiteSpace(value))
                    parts.Add($"{label}: {value}");
            }
        }
    }

    internal sealed class AttendanceReport
    {
        public DateTime DateFrom { get; init; }
        public DateTime DateTo { get; init; }
        public string FiltersText { get; init; } = string.Empty;
        public List<DateTime> Days { get; init; } = new();
        public List<AttendanceEmployee> ByAnotador { get; init; } = new();
        public List<AttendanceEmployee> ByWorkGroup { get; init; } = new();
    }

    internal readonly record struct AttendanceGroupKey(
        string IdContractor,
        string Contratista,
        string IdWorkGroup,
        string Cuadrilla,
        string IdUser,
        string Anotador);

    internal static class AttendanceGrouping
    {
        public static IEnumerable<IGrouping<AttendanceGroupKey, AttendanceEmployee>> ByAnotador(List<AttendanceEmployee> employees)
            => employees.GroupBy(e => new AttendanceGroupKey(
                e.IdContractor, e.Contratista, e.IdWorkGroup, e.Cuadrilla, e.IdUser, e.Anotador));

        public static IEnumerable<IGrouping<AttendanceGroupKey, AttendanceEmployee>> ByWorkGroup(List<AttendanceEmployee> employees)
            => employees.GroupBy(e => new AttendanceGroupKey(
                e.IdContractor, e.Contratista, e.IdWorkGroup, e.Cuadrilla, string.Empty, string.Empty));
    }

    internal sealed class AttendanceHit
    {
        public DateTime Fecha { get; init; }
        public string Numero { get; init; } = string.Empty;
        public int NumeroSort { get; init; }
        public int SortOrder { get; init; }
        public string Codigo { get; init; } = string.Empty;
        public string Nombre { get; init; } = string.Empty;
        public string Lp { get; init; } = string.Empty;
        public string IdWorkGroup { get; init; } = string.Empty;
        public string Cuadrilla { get; init; } = string.Empty;
        public string IdContractor { get; init; } = string.Empty;
        public string Contratista { get; init; } = string.Empty;
        public string IdUser { get; init; } = string.Empty;
        public string Anotador { get; init; } = string.Empty;
    }

    internal sealed class AttendanceEmployee
    {
        public string Numero { get; private set; } = string.Empty;
        public int NumeroSort { get; private set; } = int.MaxValue;
        public int SortOrder { get; private set; } = int.MaxValue;
        public DateTime PairDate { get; private set; }
        public string Codigo { get; private set; } = string.Empty;
        public string Nombre { get; private set; } = string.Empty;
        public string Lp { get; private set; } = string.Empty;
        public string IdContractor { get; private set; } = string.Empty;
        public string Contratista { get; private set; } = string.Empty;
        public string IdWorkGroup { get; private set; } = string.Empty;
        public string Cuadrilla { get; private set; } = string.Empty;
        public string IdUser { get; private set; } = string.Empty;
        public string Anotador { get; private set; } = string.Empty;
        public HashSet<DateTime> Days { get; } = new();

        private bool _hasPair;

        public static AttendanceEmployee FromHit(AttendanceHit hit, bool includeUser)
        {
            var employee = new AttendanceEmployee
            {
                Codigo = hit.Codigo,
                IdContractor = hit.IdContractor,
                Contratista = hit.Contratista,
                IdWorkGroup = hit.IdWorkGroup,
                Cuadrilla = hit.Cuadrilla,
                IdUser = includeUser ? hit.IdUser : string.Empty,
                Anotador = includeUser ? hit.Anotador : string.Empty,
            };
            employee.ConsiderPair(hit);
            return employee;
        }

        public void ConsiderPair(AttendanceHit hit)
        {
            bool better = !_hasPair
                || hit.SortOrder < SortOrder
                || (hit.SortOrder == SortOrder && hit.Fecha > PairDate)
                || (hit.SortOrder == SortOrder && hit.Fecha == PairDate && hit.NumeroSort < NumeroSort);

            if (!better)
                return;

            _hasPair = true;
            Numero = hit.Numero;
            NumeroSort = hit.NumeroSort;
            SortOrder = hit.SortOrder;
            PairDate = hit.Fecha;
            if (!string.IsNullOrWhiteSpace(hit.Nombre))
                Nombre = hit.Nombre;
            if (!string.IsNullOrWhiteSpace(hit.Lp))
                Lp = hit.Lp;
        }

        public int CountOn(IReadOnlyList<DateTime> days)
        {
            int total = 0;
            foreach (DateTime day in days)
            {
                if (Days.Contains(day))
                    total++;
            }

            return total;
        }
    }

    internal sealed class AttendanceExcelSelection
    {
        public bool PorAnotador { get; init; }
        public bool PorCuadrilla { get; init; }
        public bool Concentrado { get; init; }
        public bool Resumen { get; init; }
        public bool HasAny => PorAnotador || PorCuadrilla || Concentrado || Resumen;
    }
}
