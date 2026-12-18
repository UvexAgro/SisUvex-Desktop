using System.Globalization;
using System.Media;
using SisUvex.Catalogos.Metods;
using SisUvex.Catalogos.Metods.ComboBoxes;
using SisUvex.Catalogos.Metods.Controls;
using SisUvex.Catalogos.Metods.DataGridViews;
using SisUvex.Catalogos.Metods.Extentions;
using SisUvex.Catalogos.Metods.Images;
using SisUvex.Catalogos.Metods.Querys;
using SisUvex.Nomina.Asistencia_AS;
using System.Data;
using System.Drawing;

namespace SisUvex.Nomina.Employees.EmployeesCatalog
{
    internal class ClsEmployees
    {
        ClsControls controlList = null!;
        public FrmEmployeesAdd _frmAdd = null!;
        public FrmEmployeesCat _frmCat = null!;
        public EEmployees entity = null!;

        // Consulta directa a Nom_Employees (no hay vista ni procedimiento de padrón).
        // La fotografía se lee de la carpeta del parámetro 01/023, no de una columna.
        // Sin columna para código de barras.
        // Sin control: n_pairNumber, d_changeFoodServed, d_printingDate, c_copiedValue, n_pair_sort_order.
        private const string queryCatalog = """
            SELECT
                RTRIM(emp.id_employee) AS [Código],
                emp.v_lastNamePat AS [A. Paterno],
                emp.v_lastNameMat AS [A. Materno],
                emp.v_name AS [Nombre],
                RTRIM(emp.id_paymentPlace) AS [LP],
                pay.v_namePlace AS [Lugar de pago],
                sea.v_nameSeason AS [Temporada],
                grp.v_nameWorkGroup AS [Grupo],
                din.v_nameDinerProvider AS [Proveedor],
                lin.v_pLName AS [Línea],
                RTRIM(emp.c_numimss) AS [IMSS],
                emp.v_curp AS [CURP],
                emp.v_rfcEmp AS [RFC],
                CONVERT(varchar(10), emp.d_dateBirth, 103) AS [Nacimiento],
                CONVERT(varchar(10), emp.d_startDate, 103) AS [Inicio],
                CONVERT(varchar(10), emp.d_reentrydDate, 103) AS [Reingreso],
                CONVERT(varchar(10), emp.d_exitDate, 103) AS [Baja],
                RTRIM(emp.c_reasonTerm) AS [Motivo de baja],
                COALESCE(est.v_nombre_est, emp.v_stateName) AS [Estado],
                CASE RTRIM(emp.c_gender) WHEN 'M' THEN 'Masculino' WHEN 'F' THEN 'Femenino' ELSE RTRIM(emp.c_gender) END AS [Género],
                CASE RTRIM(emp.c_maritalStatus)
                    WHEN 'C' THEN 'CASADO/A' WHEN 'D' THEN 'DIVORCIADO/A' WHEN 'S' THEN 'SOLTERO/A'
                    WHEN 'H' THEN 'SOLTERO/A CON HIJOS' WHEN 'U' THEN 'UNION LIBRE' WHEN 'V' THEN 'VIUDO/A'
                    ELSE RTRIM(emp.c_maritalStatus) END AS [Estado civil],
                CASE RTRIM(emp.c_status) WHEN 'E' THEN 'Eventual' WHEN 'P' THEN 'Planta' ELSE RTRIM(emp.c_status) END AS [Tipo],
                emp.v_observations AS [Observaciones],
                emp.v_comments AS [Comentarios],
                emp.v_accident AS [Accidente],
                emp.n_zipCode AS [C.P.],
                emp.v_email AS [Correo],
                emp.v_phoneNumber AS [Teléfono],
                RTRIM(emp.c_active) AS [Activo],
                RTRIM(emp.id_paymentPlace) AS [idPlacePayment],
                RTRIM(emp.id_season) AS [idSeason],
                RTRIM(emp.id_workGroup) AS [idWorkGroup],
                RTRIM(emp.id_productionLine) AS [idProductionLine],
                RTRIM(emp.id_dinerProvider) AS [idDinerProvider],
                RTRIM(emp.c_status) AS [cStatus],
                CAST(emp.d_startDate AS date) AS [StartDate]
            FROM Nom_Employees emp
            LEFT JOIN Nom_PlacePayment pay ON pay.id_placePayment = emp.id_paymentPlace
            LEFT JOIN Pack_Season sea ON sea.id_season = emp.id_season
            LEFT JOIN Nom_WorkGroup grp ON grp.id_workGroup = emp.id_workGroup
            LEFT JOIN Nom_DinerProvider din ON din.id_dinerProvider = emp.id_dinerProvider
            LEFT JOIN Nom_ProductionLine lin ON lin.id_productionLine = emp.id_productionLine
            LEFT JOIN Info_EstadosMx est ON est.c_stateCode = emp.c_stateCode
            """;

        ClsDGVCatalog? dgv;
        DataTable dtCatalog = null!;

        public bool IsAddOrModify = true;
        public bool IsAddUpdate;
        public bool IsModifyUpdate;
        public string? idAddModify;

        private void BindDgvCatalog(DataGridView dgvCatalog)
        {
            dgvCatalog.AllowUserToResizeRows = false;
            dgvCatalog.RowTemplate.Resizable = DataGridViewTriState.False;

            dgv = new ClsDGVCatalog(dgvCatalog, dtCatalog);
            dgv.AddHideColumn("idPlacePayment");
            dgv.AddHideColumn("idSeason");
            dgv.AddHideColumn("idWorkGroup");
            dgv.AddHideColumn("idProductionLine");
            dgv.AddHideColumn("idDinerProvider");
            dgv.AddHideColumn("cStatus");
            dgv.AddHideColumn("StartDate");
            dgv.HideColumnsList();
            dgv.SetColumnWidth("LP", 52);

            dgv.CopyActiveValuesToHiddenColumn();
            dgv.SetFilterActivesOnly();
            dgv.EnableUserLayout("catalogo.employees");
        }

        public void BeginFormCat()
        {
            _frmCat ??= new();
            _frmCat.cls ??= this;

            LoadCatalogFilters();

            dtCatalog = ClsQuerysDB.GetDataTable(queryCatalog);
            if (!dtCatalog.Columns.Contains(ClsObject.Column.active))
                return;

            BindDgvCatalog(_frmCat.dgvCatalog);
            ApplyCatalogFilter();
        }

        public void BeginFormAdd()
        {
            AddControlsToList();
            LoadControls();

            if (IsAddOrModify)
            {
                _frmAdd.txbIdEmployee.ReadOnly = false;
                _frmAdd.txbIdEmployee.Tag = "sixDigit";
                _frmAdd.chbActive.Checked = true;
            }
            else
            {
                _frmAdd.txbIdEmployee.ReadOnly = true;
                _frmAdd.txbIdEmployee.Tag = null;
                LoadControlsModify();
            }
        }

        private void AddControlsToList()
        {
            controlList = new ClsControls();
            controlList.ChangeHeadMessage("Para guardar el empleado debe:\n");
            controlList.Add(_frmAdd.txbIdEmployee, "Ingresar el código del empleado (6 caracteres).");
            controlList.Add(_frmAdd.txbName, "Ingresar el nombre.");
            controlList.Add(_frmAdd.txbLastNamePat, "Ingresar el apellido paterno.");
            controlList.Add(_frmAdd.cboPaymentPlace, "Seleccionar el lugar de pago.");
        }

        private void LoadControls()
        {
            // Grupo de trabajo: Nom_WorkGroup. Si el FK fuera la cuadrilla de campo, usar ClsObject.WorkGroup.Cbo.
            ClsComboBoxes.CboLoadAll(_frmAdd.cboPaymentPlace, ClsObject.PlacePayment.Cbo);
            ClsComboBoxes.CboLoadAll(_frmAdd.cboSeason, ClsObject.Season.Cbo);
            ClsComboBoxes.CboLoadAll(_frmAdd.cboWorkGroup, ClsObject.Nom_WorkGroup.Cbo);
            ClsComboBoxes.CboLoadAll(_frmAdd.cboDinerProvider, ClsObject.DinerProvider.Cbo);
            ClsComboBoxes.CboLoadAll(_frmAdd.cboProductionLine, ClsObject.ProductionLine.Cbo);
            ClsComboBoxes.CboLoadAll(_frmAdd.cboStateName, ClsObject.StateMx.Cbo);

            EEmployees.LoadMaritalStatusCombo(_frmAdd.cboMaritalStatus);
            EEmployees.LoadEmployeeTypeCombo(_frmAdd.cboEmployeeType);
            EEmployees.LoadMedicalUnitCombo(_frmAdd.cboMedicalUnit);
            ClsComboBoxes.CboLoadActives(_frmAdd.cboTransferPlace, ClsObject.TransferLocation.Cbo);

            _frmAdd.txbIdEmployee.MaxLength = 6;
            _frmAdd.txbLastNamePat.MaxLength = 30;
            _frmAdd.txbLastNameMat.MaxLength = 30;
            _frmAdd.txbName.MaxLength = 50;
            _frmAdd.txbImss.MaxLength = 11;
            _frmAdd.txbCurp.MaxLength = 18;
            _frmAdd.txbRfc.MaxLength = 13;
            _frmAdd.txbTerminationReason.MaxLength = 50;
            _frmAdd.txbObservations.MaxLength = 250;
            _frmAdd.txbComments.MaxLength = 250;
            _frmAdd.txbAccident.MaxLength = 50;
            _frmAdd.txbEmail.MaxLength = 100;
            _frmAdd.txbPhone.MaxLength = 15;
            _frmAdd.txbZipCode.MaxLength = 5;
        }

        private void LoadCatalogFilters()
        {
            ClsComboBoxes.CboLoadAll(_frmCat.cboPaymentPlace, ClsObject.PlacePayment.Cbo);
            ClsComboBoxes.CboLoadAll(_frmCat.cboSeason, ClsObject.Season.Cbo);
            ClsComboBoxes.CboLoadAll(_frmCat.cboWorkGroup, ClsObject.Nom_WorkGroup.Cbo);
            ClsComboBoxes.CboLoadAll(_frmCat.cboDinerProvider, ClsObject.DinerProvider.Cbo);
            ClsComboBoxes.CboLoadAll(_frmCat.cboProductionLine, ClsObject.ProductionLine.Cbo);
            EEmployees.LoadEmployeeTypeCombo(_frmCat.cboEmployeeType);
            EEmployees.LoadActiveFilterCombo(_frmCat.cboActive);
        }

        private void LoadControlsModify()
        {
            entity = new();
            entity.GetEmployee(idAddModify);

            _frmAdd.txbIdEmployee.Text = entity.IdEmployee ?? "";
            _frmAdd.txbName.Text = entity.Name ?? "";
            _frmAdd.txbLastNamePat.Text = entity.LastNamePat ?? "";
            _frmAdd.txbLastNameMat.Text = entity.LastNameMat ?? "";
            _frmAdd.txbCurp.Text = entity.Curp ?? "";
            _frmAdd.txbRfc.Text = entity.Rfc ?? "";
            _frmAdd.txbImss.Text = entity.NumImss ?? "";
            _frmAdd.txbTerminationReason.Text = entity.ReasonTerm ?? "";
            _frmAdd.txbObservations.Text = entity.Observations ?? "";
            _frmAdd.txbComments.Text = entity.Comments ?? "";
            _frmAdd.txbAccident.Text = entity.Accident ?? "";
            _frmAdd.txbEmail.Text = entity.Email ?? "";
            _frmAdd.txbPhone.Text = entity.PhoneNumber ?? "";
            _frmAdd.txbZipCode.Text = entity.ZipCode?.ToString() ?? "";
            _frmAdd.chbActive.Checked = entity.Active != "0";
            _frmAdd.rdbFemale.Checked = entity.Gender == "F";
            _frmAdd.rdbMale.Checked = entity.Gender != "F";

            SetPicker(_frmAdd.dtpDateBirth, entity.DateBirth);
            SetPicker(_frmAdd.dtpStartDate, entity.StartDate);
            SetPicker(_frmAdd.dtpReentryDate, entity.ReentryDate);
            SetPicker(_frmAdd.dtpExitDate, entity.ExitDate);
            _frmAdd.RefreshAge();

            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboPaymentPlace, entity.IdPaymentPlace);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboSeason, entity.IdSeason);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboWorkGroup, entity.IdWorkGroup);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboDinerProvider, entity.IdDinerProvider);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboProductionLine, entity.IdProductionLine);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboTransferPlace, entity.IdTransferLocation);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboStateName, entity.StateCode);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboMaritalStatus, entity.MaritalStatus);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboEmployeeType, entity.Status);
            EEmployees.SelectMedicalUnit(_frmAdd.cboMedicalUnit, entity.MedicalUnit);
            LoadEmployeePhoto();
        }

        private Image? employeePhoto;
        private Image? placeholderPhoto;

        public void LoadEmployeePhoto()
        {
            placeholderPhoto ??= _frmAdd.picPhoto.Image;

            string? path = EEmployees.GetPhotoPath(_frmAdd.txbIdEmployee.Text);
            Image? next = string.IsNullOrEmpty(path) ? null : ClsImages.GetImageFromPath(path);

            Image? previous = employeePhoto;
            employeePhoto = next;
            _frmAdd.picPhoto.Image = next ?? placeholderPhoto;
            previous?.Dispose();
        }

        private EEmployees SetEntity()
        {
            entity = new();
            entity.IdEmployee = Cut(_frmAdd.txbIdEmployee.Text, 6);
            entity.Name = Cut(_frmAdd.txbName.Text, 50);
            entity.LastNamePat = Cut(_frmAdd.txbLastNamePat.Text, 30);
            entity.LastNameMat = Cut(_frmAdd.txbLastNameMat.Text, 30);
            entity.Curp = Cut(_frmAdd.txbCurp.Text, 18);
            entity.Rfc = Cut(_frmAdd.txbRfc.Text, 13);
            entity.NumImss = Cut(_frmAdd.txbImss.Text, 11);
            entity.ReasonTerm = Cut(_frmAdd.txbTerminationReason.Text, 50);
            entity.Observations = Cut(_frmAdd.txbObservations.Text, 250);
            entity.Comments = Cut(_frmAdd.txbComments.Text, 250);
            entity.Accident = Cut(_frmAdd.txbAccident.Text, 50);
            entity.Email = Cut(_frmAdd.txbEmail.Text, 100);
            entity.PhoneNumber = Cut(_frmAdd.txbPhone.Text, 15);
            entity.ZipCode = int.TryParse(_frmAdd.txbZipCode.Text.Trim(), out int zip) ? zip : null;

            entity.DateBirth = ReadPicker(_frmAdd.dtpDateBirth);
            entity.StartDate = ReadPicker(_frmAdd.dtpStartDate);
            entity.ReentryDate = ReadPicker(_frmAdd.dtpReentryDate);
            entity.ExitDate = ReadPicker(_frmAdd.dtpExitDate);

            entity.Gender = _frmAdd.rdbFemale.Checked ? "F" : "M";
            entity.Active = _frmAdd.chbActive.Checked ? "1" : "0";

            entity.IdPaymentPlace = _frmAdd.cboPaymentPlace.ComboValueOrNull();
            entity.IdSeason = _frmAdd.cboSeason.ComboValueOrNull();
            entity.IdWorkGroup = _frmAdd.cboWorkGroup.ComboValueOrNull();
            entity.IdDinerProvider = _frmAdd.cboDinerProvider.ComboValueOrNull();
            entity.IdProductionLine = _frmAdd.cboProductionLine.ComboValueOrNull();
            entity.IdTransferLocation = _frmAdd.cboTransferPlace.ComboValueOrNull();
            entity.StateCode = _frmAdd.cboStateName.ComboValueOrNull();
            entity.StateName = entity.StateCode == null ? null : Cut(_frmAdd.cboStateName.Text, 50);
            entity.MaritalStatus = _frmAdd.cboMaritalStatus.ComboValueOrNull();
            entity.Status = _frmAdd.cboEmployeeType.ComboValueOrNull();
            entity.MedicalUnit = EEmployees.NormalizeMedicalUnit(_frmAdd.cboMedicalUnit.Text);
            return entity;
        }

        public void OpenFrmAdd()
        {
            IsAddOrModify = true;
            IsAddUpdate = false;
            idAddModify = null;
            _frmAdd = new();
            _frmAdd.cls = this;
            _frmAdd.Text = "Añadir empleado";
            _frmAdd.lblTitle.Text = "Empleados | Registro";
            _frmAdd.ShowDialog();
        }

        public void OpenFrmModify(string? idModify)
        {
            IsAddOrModify = false;
            IsModifyUpdate = false;
            if (string.IsNullOrEmpty(idModify))
            {
                SystemSounds.Exclamation.Play();
                MessageBox.Show("No se ha seleccionado un empleado para modificar.", "Modificar empleado");
                return;
            }

            idAddModify = idModify;
            _frmAdd = new();
            _frmAdd.cls = this;
            _frmAdd.Text = "Modificar empleado";
            _frmAdd.lblTitle.Text = "Empleados | Edición";
            _frmAdd.ShowDialog();
        }

        public void BtnAccept()
        {
            if (!controlList.ValidateControls())
                return;

            if (IsAddOrModify)
            {
                EEmployees addEntity = SetEntity();
                var result = addEntity.AddProcedure();
                IsAddUpdate = result.success;
                idAddModify = result.id;

                if (IsAddUpdate)
                {
                    MessageBox.Show($"Se ha agregado el empleado {EmployeeName(addEntity)} con código: {idAddModify}.", "Añadir empleado");
                    _frmAdd.Close();
                }
                else
                {
                    SystemSounds.Exclamation.Play();
                    MessageBox.Show("No se pudo agregar el empleado.", "Añadir empleado");
                }
            }
            else
            {
                EEmployees modifyEntity = SetEntity();
                var result = modifyEntity.ModifyProcedure();
                IsModifyUpdate = result.success;
                idAddModify = result.id;

                if (IsModifyUpdate)
                {
                    MessageBox.Show($"Se ha modificado el empleado {EmployeeName(modifyEntity)} con código: {idAddModify}.", "Modificar empleado");
                    _frmAdd.Close();
                }
                else
                {
                    SystemSounds.Exclamation.Play();
                    MessageBox.Show("No se pudo modificar el empleado.", "Modificar empleado");
                }
            }
        }

        public void BtnActiveProcedure(string id, string activeValue)
        {
            if (EEmployees.ActiveProcedure(id, activeValue))
                dgv!.ChangeActiveCell(_frmCat.dgvCatalog, activeValue);
        }

        public void AddNewRowByIdInDGVCatalog()
        {
            DataTable newIdRow = QueryById(idAddModify);
            dgv!.AddNewRowToDGV(newIdRow);
            UpdateCount();
        }

        public void ModifyRowByIdInDGVCatalog()
        {
            DataTable newIdRow = QueryById(idAddModify);
            dgv!.ModifyIdRowInDGV(newIdRow);
            UpdateCount();
        }

        public void ApplyCatalogFilter()
        {
            if (dgv == null)
                return;

            List<string> parts = new();
            string? active = _frmCat.cboActive.ComboValueOrNull();
            if (!_frmCat.chbRemoved.Checked && active != "0")
                parts.Add("[Activo2] = '1'");
            if (active != null)
                parts.Add($"[Activo] = '{active.Replace("'", "''")}'");

            AddLike(parts);
            AddIn(parts, "idPlacePayment", _frmCat.cboPaymentPlace.SelectedValues);
            AddIn(parts, "idWorkGroup", _frmCat.cboWorkGroup.SelectedValues);
            AddEquals(parts, "idSeason", _frmCat.cboSeason.ComboValueOrNull());
            AddEquals(parts, "idProductionLine", _frmCat.cboProductionLine.ComboValueOrNull());
            AddEquals(parts, "idDinerProvider", _frmCat.cboDinerProvider.ComboValueOrNull());
            AddEquals(parts, "cStatus", _frmCat.cboEmployeeType.ComboValueOrNull());

            if (_frmCat.chbFilterByDate.Checked)
            {
                string from = _frmCat.dtpDateFrom.Value.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
                string to = _frmCat.dtpDateTo.Value.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
                parts.Add($"[StartDate] >= #{from}# AND [StartDate] <= #{to}#");
            }

            try
            {
                dtCatalog.DefaultView.RowFilter = string.Join(" AND ", parts);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Filtrar empleados");
            }

            UpdateCount();
        }

        public void ClearFilters()
        {
            _frmCat.txbSearch.Clear();
            _frmCat.cboPaymentPlace.ClearSelection();
            _frmCat.cboWorkGroup.ClearSelection();
            SelectFirst(_frmCat.cboSeason);
            SelectFirst(_frmCat.cboProductionLine);
            SelectFirst(_frmCat.cboDinerProvider);
            SelectFirst(_frmCat.cboEmployeeType);
            SelectFirst(_frmCat.cboActive);
            _frmCat.chbFilterByDate.Checked = false;
            _frmCat.chbRemoved.Checked = false;
            ApplyCatalogFilter();
        }

        /// <summary>Pendiente: exportar el padrón filtrado a Excel.</summary>
        public void BtnExcel()
        {
            MessageBox.Show("La exportación a Excel se agregará después.", "Excel");
        }

        private DataTable QueryById(string? id)
        {
            string esc = id?.Replace("'", "''") ?? "";
            return ClsQuerysDB.GetDataTable(queryCatalog + $" WHERE RTRIM(emp.id_employee) = '{esc}'");
        }

        private void UpdateCount()
        {
            _frmCat.lblTotalCount.Text = (dtCatalog?.DefaultView.Count ?? 0).ToString();
        }

        private void AddLike(List<string> parts)
        {
            string text = _frmCat.txbSearch.Text.Trim();
            if (text.Length == 0)
                return;

            string s = text.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
            parts.Add("(" + string.Join(" OR ", new[]
            {
                "Código", "A. Paterno", "A. Materno", "Nombre", "CURP", "RFC", "IMSS"
            }.Select(col => $"[{col}] LIKE '%{s}%'")) + ")");
        }

        private static void AddIn(List<string> parts, string column, IReadOnlyList<string> values)
        {
            if (values.Count == 0)
                return;

            string list = string.Join(",", values.Select(v => $"'{v.Replace("'", "''")}'"));
            parts.Add($"[{column}] IN ({list})");
        }

        private static void AddEquals(List<string> parts, string column, string? value)
        {
            if (string.IsNullOrEmpty(value))
                return;
            parts.Add($"[{column}] = '{value.Replace("'", "''")}'");
        }

        private static void SelectFirst(ComboBox cbo)
        {
            if (cbo.Items.Count > 0)
                cbo.SelectedIndex = 0;
        }

        private static void SetPicker(AntdDatePicker dtp, DateTime? value)
        {
            if (value.HasValue)
                dtp.Value = value.Value;
            else
                dtp.Text = string.Empty;
        }

        private static DateTime? ReadPicker(AntdDatePicker dtp)
        {
            if (string.IsNullOrWhiteSpace(dtp.Text))
                return null;
            return dtp.Value.Date;
        }

        private static string? Cut(string? value, int max)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;
            value = value.Trim();
            return value.Length <= max ? value : value[..max];
        }

        private static string EmployeeName(EEmployees employee)
        {
            string name = $"{employee.LastNamePat} {employee.LastNameMat} {employee.Name}".Trim();
            return string.IsNullOrWhiteSpace(name) ? employee.IdEmployee ?? "" : name;
        }
    }
}
