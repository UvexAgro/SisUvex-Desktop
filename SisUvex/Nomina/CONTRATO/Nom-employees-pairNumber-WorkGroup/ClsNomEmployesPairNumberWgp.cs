using SisUvex.Catalogos.Metods.ComboBoxes;
using SisUvex.Catalogos.Metods.Extentions;
using SisUvex.Catalogos.Metods.Querys;
using SisUvex.Usuarios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static SisUvex.Catalogos.Metods.ClsObject;

namespace SisUvex.Nomina.CONTRATO.Nom_employees_pairNumber_WorkGroup
{
    internal class ClsNomEmployesPairNumberWgp
    {
        private const string UserColumnName = "Anotador";
        private const string ColIdSeason = "idSeason";
        private const string ColIdWorkGroup = "idWorkGroup";
        private const string ColIdContractor = "idContractor";
        private const string ColIdUser = "idUser";
        private const string ColUserName = "ANOTADOR";
        private const string ColOrdenNum = "ORDEN_NUM";
        private const string PlantTrackingBoxes = "0";
        private const string PlantTrackingPlants = "1";

        private readonly List<string> _columnsToHide = new()
        {
            ColIdWorkGroup,
            ColIdContractor,
            ColIdUser,
            ColIdSeason,
            ColOrdenNum,
        };

        public FrmNomEmployesPairNumberWgp? frm;
        public ClsExcelNomEmployesPairNumberWgp? excel;

        private DataTable? _dtReport;

        public void BeginForm()
        {
            if (frm == null) return;

            if (frm.WindowState != FormWindowState.Maximized)
                frm.WindowState = FormWindowState.Maximized;

            SetControls();
            ClearLabels();
            excel = new ClsExcelNomEmployesPairNumberWgp();
        }

        private void SetControls()
        {
            if (frm == null) return;

            ClsComboBoxes.CboLoadActives(frm.cboSeason, Season.Cbo);
            if (frm.cboSeason.DataSource is DataTable dtSeason && !dtSeason.Columns.Contains(SeasonType.ColumnPlantTracking))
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
        }

        private void ClearLabels()
        {
            if (frm == null) return;

            frm.lblSeason.Text = string.Empty;
            frm.lblContractor.Text = string.Empty;
            frm.lblWorkGroup.Text = string.Empty;
            frm.lblUser.Text = string.Empty;
        }

        private void ClearReportData()
        {
            if (frm == null) return;

            _dtReport = null;
            frm.dgvReport.DataSource = null;
            ClearLabels();
        }

        public void BtnLoadReport()
        {
            if (frm == null) return;

            string? idSeason = frm.cboSeason.ComboValueOrNull();
            if (string.IsNullOrWhiteSpace(idSeason))
            {
                MessageBox.Show(
                    "Seleccione una temporada.",
                    "Empleados por número / pareja",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                frm.cboSeason.Focus();
                return;
            }

            string plantTracking = SafeGetComboColumnText(frm.cboSeason, SeasonType.ColumnPlantTracking);

            if (plantTracking != PlantTrackingBoxes && plantTracking != PlantTrackingPlants)
            {
                ClearReportData();
                MessageBox.Show(
                    "La temporada seleccionada no tiene configurado el tipo de seguimiento (c_plantTracking).",
                    "Empleados por número / pareja",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            SetLblReportDetails();
            SetDgvReport(plantTracking);
        }

        private void SetLblReportDetails()
        {
            if (frm == null) return;

            ClearLabels();

            frm.lblSeason.Text = GetComboLabelText(frm.cboSeason, Season.ColumnName);
            frm.lblContractor.Text = GetComboLabelText(frm.cboContractor, Contractor.ColumnName);
            frm.lblWorkGroup.Text = GetComboLabelText(frm.cboWorkGroup, WorkGroup.ColumnName);
            frm.lblUser.Text = GetComboLabelText(frm.cboUser, UserColumnName);

            if (string.IsNullOrWhiteSpace(frm.lblContractor.Text) && frm.cboWorkGroup.SelectedIndex > 0)
                frm.lblContractor.Text = SafeGetComboColumnText(frm.cboWorkGroup, Contractor.ColumnName);
        }

        private static string GetComboLabelText(ComboBox cbo, string columnName)
        {
            if (cbo.SelectedIndex < 1)
                return string.Empty;

            string columnValue = SafeGetComboColumnText(cbo, columnName);
            return string.IsNullOrWhiteSpace(columnValue) ? cbo.Text?.Trim() ?? string.Empty : columnValue;
        }

        private static string SafeGetComboColumnText(ComboBox cbo, string columnName)
        {
            try
            {
                object value = cbo.GetColumnValue(columnName);
                return value == null || value == DBNull.Value ? string.Empty : value.ToString()?.Trim() ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private void SetDgvReport(string plantTracking)
        {
            if (frm == null) return;

            excel ??= new ClsExcelNomEmployesPairNumberWgp();

            try
            {
                _dtReport = FetchEmployeesWorkGroupFromDb(plantTracking);
                frm.dgvReport.AutoGenerateColumns = true;
                frm.dgvReport.DataSource = _dtReport;
                HideColumnsInDgv();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Empleados por número / pareja", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HideColumnsInDgv()
        {
            if (frm == null) return;

            foreach (string columnName in _columnsToHide)
            {
                if (frm.dgvReport.Columns.Contains(columnName))
                    frm.dgvReport.Columns[columnName].Visible = false;
            }
        }

        private DataTable FetchEmployeesWorkGroupFromDb(string plantTracking)
        {
            if (frm == null) return new DataTable();

            if (frm.chbEmployees.Checked)
                return FetchEmployeesWithoutRecordsFromDb(plantTracking);

            return plantTracking switch
            {
                PlantTrackingBoxes => FetchEmployeesPackBoxesFromDb(),
                PlantTrackingPlants => FetchEmployeesPiecePlantsFromDb(),
                _ => new DataTable(),
            };
        }

        private DataTable FetchEmployeesPackBoxesFromDb()
        {
            if (frm == null) return new DataTable();

            var parameters = new Dictionary<string, object>();
            var sb = new StringBuilder();

            sb.AppendLine("SELECT *");
            sb.AppendLine("FROM dbo.vw_Nom_EmployeeWorkGroupPair");
            sb.AppendLine("WHERE 1 = 1");

            AddFilter(sb, parameters, "@idSeason", ColIdSeason, frm.cboSeason.ComboValueOrNull());
            AddFilter(sb, parameters, "@idWorkGroup", ColIdWorkGroup, frm.cboWorkGroup.ComboValueOrNull());
            AddFilter(sb, parameters, "@idContractor", ColIdContractor, frm.cboContractor.ComboValueOrNull());
            AddFilter(sb, parameters, "@idUser", ColIdUser, frm.cboUser.ComboValueOrNull());

            sb.AppendLine("ORDER BY CUADRILLA, NUMERO, ORDEN_NUM, CODIGO;");

            DataTable dtReport = ClsQuerysDB.ExecuteParameterizedQuery(sb.ToString(), parameters);
            AddUserNameColumn(dtReport);
            return dtReport;
        }

        private DataTable FetchEmployeesPiecePlantsFromDb()
        {
            if (frm == null) return new DataTable();

            string escapedDbUsers = GetEscapedUsersDatabaseName();
            var parameters = new Dictionary<string, object>();
            var sb = new StringBuilder();

            sb.AppendLine("SELECT");
            sb.AppendLine("    pie.id_number                                AS [NUMERO],");
            sb.AppendLine("    pair.[n_pair_sort_order]                     AS [ORDEN_NUM],");
            sb.AppendLine("    pair.[n_pair_sort_order]                     AS [PAREJA],");
            sb.AppendLine("    pie.[id_employee]                            AS [CODIGO],");
            sb.AppendLine("    emp.[v_lastNamePat]                          AS [APELLIDO PAT],");
            sb.AppendLine("    emp.[v_lastNameMat]                          AS [APELLIDO MAT],");
            sb.AppendLine("    emp.[v_name]                                 AS [NOMBRE],");
            sb.AppendLine("    emp.[id_paymentPlace]                        AS [LP],");
            sb.AppendLine("    wpl.id_workGroup                             AS [idWorkGroup],");
            sb.AppendLine("    wgp.[v_nameWorkGroup]                        AS [CUADRILLA],");
            sb.AppendLine("    wgp.id_contractor                            AS [idContractor],");
            sb.AppendLine("    con.v_nameContractor                         AS [CONTRATISTA],");
            sb.AppendLine("    usu.c_codigo_usu                             AS [idUser],");
            sb.AppendLine("    COALESCE(usu.v_nombre_usu, pie.userCreate)   AS [ANOTADOR],");
            sb.AppendLine("    dpro.v_nameDinerProvider                     AS [COMEDOR],");
            sb.AppendLine("    emp.[d_changeFoodServed]                     AS [FECHA AJUSTE COMEDOR],");
            sb.AppendLine("    emp.[c_numimss]                              AS [NSS],");
            sb.AppendLine("    emp.[v_curp]                                 AS [CURP],");
            sb.AppendLine("    emp.[v_rfcEmp]                               AS [RFC],");
            sb.AppendLine("    emp.[d_reentrydDate]                         AS [REINGRESO],");
            sb.AppendLine("    est.c_clavealterna2_est                      AS [ESTADO],");
            sb.AppendLine("    emp.[c_gender]                               AS [GENERO],");
            sb.AppendLine("    wgp.id_season                                AS [idSeason]");
            sb.AppendLine("FROM dbo.PayrollPiece_BoxPerNumber pie");
            sb.AppendLine("    LEFT JOIN dbo.Payroll_WorkPlan               wpl  ON wpl.id_PayrollWorkPlan = pie.id_PayrollWorkPlan");
            sb.AppendLine($"    LEFT JOIN [{escapedDbUsers}].dbo.usuario    usu  ON usu.v_nombre_usu = pie.userCreate OR usu.c_codigo_usu = TRY_CAST(pie.userCreate AS int)");
            sb.AppendLine("    LEFT JOIN (");
            sb.AppendLine("        SELECT");
            sb.AppendLine("            id_employee,");
            sb.AppendLine("            id_workGroup,");
            sb.AppendLine("            c_codigo_usu,");
            sb.AppendLine("            n_pair_sort_order,");
            sb.AppendLine("            ROW_NUMBER() OVER (");
            sb.AppendLine("                PARTITION BY id_employee, id_workGroup, c_codigo_usu");
            sb.AppendLine("                ORDER BY d_workDay DESC, d_update DESC");
            sb.AppendLine("            ) AS rn");
            sb.AppendLine("        FROM dbo.Nom_EmployeeWorkGroupPairDaily");
            sb.AppendLine("        WHERE c_status = 'A'");
            sb.AppendLine("    )                                            pair ON pair.id_employee = pie.id_employee AND pair.id_workGroup = wpl.id_workGroup AND pair.c_codigo_usu = usu.c_codigo_usu AND pair.rn = 1");
            sb.AppendLine("    LEFT JOIN dbo.Nom_Employees                  emp  ON emp.id_employee = pie.id_employee");
            sb.AppendLine("    LEFT JOIN dbo.Pack_WorkGroup                 wgp  ON wgp.id_workGroup = wpl.id_workGroup");
            sb.AppendLine("    LEFT JOIN dbo.Pack_Contractor                con  ON con.id_contractor = wgp.id_contractor");
            sb.AppendLine("    LEFT JOIN dbo.Nom_DinerProvider              dpro ON dpro.id_dinerProvider = emp.id_dinerProvider");
            sb.AppendLine("    LEFT JOIN dbo.Info_EstadosMx                 est  ON est.c_stateCode = emp.c_stateCode");
            sb.AppendLine("WHERE pie.c_status = 'A'");

            AddExpressionFilter(sb, parameters, "@idSeason", "wgp.id_season", frm.cboSeason.ComboValueOrNull());
            AddExpressionFilter(sb, parameters, "@idWorkGroup", "wpl.id_workGroup", frm.cboWorkGroup.ComboValueOrNull());
            AddExpressionFilter(sb, parameters, "@idContractor", "wgp.id_contractor", frm.cboContractor.ComboValueOrNull());
            AddUserIdFilter(sb, parameters, "usu.c_codigo_usu", frm.cboUser.ComboValueOrNull());

            sb.AppendLine("GROUP BY");
            sb.AppendLine("    pie.id_number, pair.[n_pair_sort_order], pie.[id_employee], emp.[v_lastNamePat], emp.[v_lastNameMat],");
            sb.AppendLine("    emp.[v_name], emp.[id_paymentPlace], wpl.id_workGroup, wgp.[v_nameWorkGroup], wgp.id_contractor,");
            sb.AppendLine("    con.v_nameContractor, usu.c_codigo_usu, COALESCE(usu.v_nombre_usu, pie.userCreate),");
            sb.AppendLine("    dpro.v_nameDinerProvider, emp.[d_changeFoodServed], emp.[c_numimss], emp.[v_curp], emp.[v_rfcEmp],");
            sb.AppendLine("    emp.[d_reentrydDate], est.c_clavealterna2_est, emp.[c_gender], wgp.id_season");
            sb.AppendLine("ORDER BY CONTRATISTA, CUADRILLA, ANOTADOR, NUMERO, PAREJA, [APELLIDO PAT], [APELLIDO MAT], NOMBRE;");

            return ClsQuerysDB.ExecuteParameterizedQuery(sb.ToString(), parameters);
        }

        private DataTable FetchEmployeesWithoutRecordsFromDb(string plantTracking)
        {
            if (frm == null) return new DataTable();

            string escapedDbUsers = GetEscapedUsersDatabaseName();
            var parameters = new Dictionary<string, object>();
            var sb = new StringBuilder();

            sb.AppendLine("WITH LatestPair AS (");
            sb.AppendLine("    SELECT");
            sb.AppendLine("        id_employee,");
            sb.AppendLine("        id_workGroup,");
            sb.AppendLine("        c_codigo_usu,");
            sb.AppendLine("        n_pairNumber,");
            sb.AppendLine("        n_pair_sort_order,");
            sb.AppendLine("        ROW_NUMBER() OVER (");
            sb.AppendLine("            PARTITION BY id_employee, id_workGroup, c_codigo_usu");
            sb.AppendLine("            ORDER BY d_workDay DESC, d_update DESC");
            sb.AppendLine("        ) AS rn");
            sb.AppendLine("    FROM dbo.Nom_EmployeeWorkGroupPairDaily");
            sb.AppendLine("    WHERE c_status = 'A'");
            sb.AppendLine(")");
            sb.AppendLine("SELECT");
            sb.AppendLine("    pair.n_pairNumber            AS [NUMERO],");
            sb.AppendLine("    pair.n_pair_sort_order       AS [ORDEN_NUM],");
            sb.AppendLine("    pair.n_pair_sort_order       AS [PAREJA],");
            sb.AppendLine("    pair.id_employee             AS [CODIGO],");
            sb.AppendLine("    emp.[v_lastNamePat]          AS [APELLIDO PAT],");
            sb.AppendLine("    emp.[v_lastNameMat]          AS [APELLIDO MAT],");
            sb.AppendLine("    emp.[v_name]                 AS [NOMBRE],");
            sb.AppendLine("    emp.[id_paymentPlace]        AS [LP],");
            sb.AppendLine("    pair.id_workGroup            AS [idWorkGroup],");
            sb.AppendLine("    wgp.[v_nameWorkGroup]        AS [CUADRILLA],");
            sb.AppendLine("    wgp.id_contractor            AS [idContractor],");
            sb.AppendLine("    con.v_nameContractor         AS [CONTRATISTA],");
            sb.AppendLine("    pair.c_codigo_usu            AS [idUser],");
            sb.AppendLine("    usu.v_nombre_usu             AS [ANOTADOR],");
            sb.AppendLine("    dpro.v_nameDinerProvider     AS [COMEDOR],");
            sb.AppendLine("    emp.[d_changeFoodServed]     AS [FECHA AJUSTE COMEDOR],");
            sb.AppendLine("    emp.[c_numimss]              AS [NSS],");
            sb.AppendLine("    emp.[v_curp]                 AS [CURP],");
            sb.AppendLine("    emp.[v_rfcEmp]               AS [RFC],");
            sb.AppendLine("    emp.[d_reentrydDate]         AS [REINGRESO],");
            sb.AppendLine("    est.c_clavealterna2_est      AS [ESTADO],");
            sb.AppendLine("    emp.[c_gender]               AS [GENERO],");
            sb.AppendLine("    wgp.id_season                AS [idSeason]");
            sb.AppendLine("FROM LatestPair pair");
            sb.AppendLine($"    LEFT JOIN [{escapedDbUsers}].dbo.usuario usu  ON usu.c_codigo_usu = pair.c_codigo_usu");
            sb.AppendLine("    LEFT JOIN dbo.Nom_Employees              emp  ON emp.id_employee = pair.id_employee");
            sb.AppendLine("    LEFT JOIN dbo.Pack_WorkGroup             wgp  ON wgp.id_workGroup = pair.id_workGroup");
            sb.AppendLine("    LEFT JOIN dbo.Pack_Contractor            con  ON con.id_contractor = wgp.id_contractor");
            sb.AppendLine("    LEFT JOIN dbo.Nom_DinerProvider          dpro ON dpro.id_dinerProvider = emp.id_dinerProvider");
            sb.AppendLine("    LEFT JOIN dbo.Info_EstadosMx             est  ON est.c_stateCode = emp.c_stateCode");
            sb.AppendLine("WHERE pair.rn = 1");

            AddExpressionFilter(sb, parameters, "@idSeason", "wgp.id_season", frm.cboSeason.ComboValueOrNull());
            AddExpressionFilter(sb, parameters, "@idWorkGroup", "pair.id_workGroup", frm.cboWorkGroup.ComboValueOrNull());
            AddExpressionFilter(sb, parameters, "@idContractor", "wgp.id_contractor", frm.cboContractor.ComboValueOrNull());
            AddUserIdFilter(sb, parameters, "pair.c_codigo_usu", frm.cboUser.ComboValueOrNull());

            if (plantTracking == PlantTrackingBoxes)
            {
                sb.AppendLine("AND NOT EXISTS (");
                sb.AppendLine("    SELECT 1");
                sb.AppendLine("    FROM dbo.PayrollPack_BoxPerNumber box");
                sb.AppendLine("    INNER JOIN dbo.Pack_WorkGroup wgpBox ON wgpBox.id_workGroup = box.id_workGroup");
                sb.AppendLine("    WHERE box.id_employee = pair.id_employee");
                sb.AppendLine("      AND wgpBox.id_season = wgp.id_season");
                sb.AppendLine(")");
            }
            else if (plantTracking == PlantTrackingPlants)
            {
                sb.AppendLine("AND NOT EXISTS (");
                sb.AppendLine("    SELECT 1");
                sb.AppendLine("    FROM dbo.PayrollPiece_BoxPerNumber pie");
                sb.AppendLine("    INNER JOIN dbo.Payroll_WorkPlan wplPie ON wplPie.id_PayrollWorkPlan = pie.id_PayrollWorkPlan");
                sb.AppendLine("    INNER JOIN dbo.Pack_WorkGroup wgpPie ON wgpPie.id_workGroup = wplPie.id_workGroup");
                sb.AppendLine("    WHERE pie.c_status = 'A'");
                sb.AppendLine("      AND pie.id_employee = pair.id_employee");
                sb.AppendLine("      AND wgpPie.id_season = wgp.id_season");
                sb.AppendLine(")");
            }

            sb.AppendLine("ORDER BY CONTRATISTA, CUADRILLA, ANOTADOR, NUMERO, PAREJA, [APELLIDO PAT], [APELLIDO MAT], NOMBRE;");

            return ClsQuerysDB.ExecuteParameterizedQuery(sb.ToString(), parameters);
        }

        private static string GetEscapedUsersDatabaseName()
        {
            SQLControl sql = new SQLControl();
            string dbUsers = sql.dbConn?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(dbUsers))
                throw new InvalidOperationException("No está configurada la base de datos de usuarios (dbConn) en SQLControl.");

            return dbUsers.Replace("]", "]]");
        }

        private static void AddUserIdFilter(
            StringBuilder sb,
            Dictionary<string, object> parameters,
            string sqlColumn,
            string? idUser)
        {
            if (string.IsNullOrWhiteSpace(idUser))
                return;

            if (int.TryParse(idUser, out int idUserInt))
            {
                sb.AppendLine($"AND {sqlColumn} = @idUser");
                parameters["@idUser"] = idUserInt;
            }
            else
            {
                sb.AppendLine($"AND CAST({sqlColumn} AS varchar(20)) = @idUser");
                parameters["@idUser"] = idUser.Trim();
            }
        }

        private static void AddExpressionFilter(
            StringBuilder sb,
            Dictionary<string, object> parameters,
            string parameterName,
            string sqlExpression,
            string? selectedValue)
        {
            if (string.IsNullOrWhiteSpace(selectedValue))
                return;

            sb.AppendLine($"AND {sqlExpression} = {parameterName}");
            parameters[parameterName] = selectedValue.Trim();
        }

        private static void AddUserNameColumn(DataTable reportTable)
        {
            if (reportTable == null || !reportTable.Columns.Contains(ColIdUser))
                return;

            if (!reportTable.Columns.Contains(ColUserName))
            {
                DataColumn dcUserName = reportTable.Columns.Add(ColUserName, typeof(string));

                int idUserOrdinal = reportTable.Columns[ColIdUser].Ordinal;
                int desiredOrdinal = Math.Min(idUserOrdinal + 1, reportTable.Columns.Count - 1);
                dcUserName.SetOrdinal(desiredOrdinal);
            }

            List<string> userIds = reportTable.AsEnumerable()
                .Select(row => row[ColIdUser] == DBNull.Value ? string.Empty : row[ColIdUser].ToString()?.Trim() ?? string.Empty)
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (userIds.Count == 0)
                return;

            var parameters = new Dictionary<string, object>();
            var sb = new StringBuilder();

            sb.AppendLine("SELECT");
            sb.AppendLine("    CAST(usu.c_codigo_usu AS varchar(20)) AS [idUser],");
            sb.AppendLine("    usu.v_nombre_usu AS [ANOTADOR]");
            sb.AppendLine("FROM dbo.usuario usu");
            sb.Append("WHERE usu.c_codigo_usu IN (");

            for (int i = 0; i < userIds.Count; i++)
            {
                string parameterName = $"@idUser{i}";
                if (i > 0)
                    sb.Append(", ");

                sb.Append(parameterName);
                parameters[parameterName] = userIds[i];
            }

            sb.AppendLine(");");

            DataTable dtUsers = ClsQuerysUsuarios.ExecuteParameterizedQuery(sb.ToString(), parameters);
            Dictionary<string, string> namesByUserId = dtUsers.AsEnumerable()
                .ToDictionary(
                    row => row["idUser"]?.ToString()?.Trim() ?? string.Empty,
                    row => row[ColUserName] == DBNull.Value ? string.Empty : row[ColUserName].ToString()?.Trim() ?? string.Empty,
                    StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in reportTable.Rows)
            {
                string idUser = row[ColIdUser] == DBNull.Value ? string.Empty : row[ColIdUser].ToString()?.Trim() ?? string.Empty;
                row[ColUserName] = namesByUserId.TryGetValue(idUser, out string? userName) ? userName : string.Empty;
            }
        }

        private static void AddFilter(
            StringBuilder sb,
            Dictionary<string, object> parameters,
            string parameterName,
            string columnName,
            string? selectedValue)
        {
            if (string.IsNullOrWhiteSpace(selectedValue))
                return;

            sb.AppendLine($"AND [{columnName}] = {parameterName}");
            parameters[parameterName] = selectedValue.Trim();
        }

        public void BtnGenerateExcelReport()
        {
            if (frm == null) return;

            excel ??= new ClsExcelNomEmployesPairNumberWgp();

            if (_dtReport == null || _dtReport.Rows.Count == 0)
            {
                MessageBox.Show(
                    "No hay datos para generar el reporte (usa Buscar antes).",
                    "Empleados por número / pareja",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            excel.GenerateExcelReport(
                _dtReport,
                frm.lblSeason.Text,
                frm.lblContractor.Text,
                frm.lblWorkGroup.Text,
                frm.lblUser.Text,
                _columnsToHide);
        }
    }
}
