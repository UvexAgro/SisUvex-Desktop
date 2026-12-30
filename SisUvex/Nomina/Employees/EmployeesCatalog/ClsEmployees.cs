using System.Diagnostics;
using System.Drawing.Imaging;
using System.Globalization;
using System.Media;
using SisUvex.Catalogos.Metods;
using SisUvex.Catalogos.Metods.ComboBoxes;
using SisUvex.Catalogos.Metods.Controls;
using SisUvex.Catalogos.Metods.DataGridViews;
using SisUvex.Catalogos.Metods.Extentions;
using SisUvex.Catalogos.Metods.Images;
using SisUvex.Catalogos.Metods.Forms.MessageBoxAntUI;
using SisUvex.Catalogos.Metods.Querys;
using SisUvex.Catalogos.Metods.Values;
using SisUvex.Nomina.Asistencia_AS;
using SisUvex.Nomina.Employees.IdEmployeesGenerator;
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

        // Consulta directa a Nom_Employees. El alta, la modificación y el estatus usan sp_NomEmployeesExecute.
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
                grp.v_nameWorkGroup AS [Cuadrilla],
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
                emp.v_comments AS [Comentarios],
                emp.v_emergencyContact AS [Contacto de emergencia],
                emp.v_emergencyPhone AS [Tel. emergencia],
                CASE WHEN emp.n_zipCode IS NULL OR emp.n_zipCode = 0 THEN NULL ELSE RIGHT('00000' + CAST(CAST(emp.n_zipCode AS int) AS varchar(5)), 5) END AS [C.P.],
                emp.v_email AS [Correo],
                emp.v_phoneNumber AS [Teléfono],
                RTRIM(emp.c_active) AS [Activo],
                RTRIM(emp.id_paymentPlace) AS [idPlacePayment],
                RTRIM(emp.id_season) AS [idSeason],
                RTRIM(emp.id_workGroup) AS [idWorkGroup],
                RTRIM(emp.id_productionLine) AS [idProductionLine],
                RTRIM(emp.id_dinerProvider) AS [idDinerProvider],
                RTRIM(emp.c_status) AS [cStatus],
                CAST(emp.d_startDate AS date) AS [StartDate],
                ' ' + CONCAT_WS(' ',
                    NULLIF(LTRIM(RTRIM(emp.v_lastNamePat)), ''),
                    NULLIF(LTRIM(RTRIM(emp.v_lastNameMat)), ''),
                    NULLIF(LTRIM(RTRIM(emp.v_name)), '')
                ) AS [fullName]
            FROM Nom_Employees emp
            LEFT JOIN Nom_PlacePayment pay ON pay.id_placePayment = emp.id_paymentPlace
            LEFT JOIN Pack_Season sea ON sea.id_season = emp.id_season
            LEFT JOIN Pack_WorkGroup grp ON grp.id_workGroup = emp.id_workGroup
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
            dgv.AddHideColumn("fullName");
            dgv.HideColumnsList();
            dgv.SetColumnWidth("LP", 52);

            dgv.CopyActiveValuesToHiddenColumn();
            dgv.SetFilterActivesOnly();
            dgv.EnableUserLayout("catalogo.employees");
        }

        public bool CatalogReady => dgv != null;

        public void BeginFormCat()
        {
            _frmCat ??= new();
            _frmCat.cls ??= this;

            LoadCatalogFilters();
        }

        public DataTable QueryCatalogTable()
        {
            return ClsQuerysDB.GetDataTable(queryCatalog);
        }

        public void BindCatalogTable(DataTable table)
        {
            dtCatalog = table;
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
                _frmAdd.txbIdEmployee.Clear();
                _frmAdd.txbIdEmployee.ReadOnly = false;
                _frmAdd.txbIdEmployee.Tag = "sixDigit";
                _frmAdd.chbActive.Checked = true;
                _frmAdd.txbBeneficiaryName.Clear();
                SetPicker(_frmAdd.dtpStartDate, DateTime.Today);
                SetPicker(_frmAdd.dtpReentryDate, null);
                SetPicker(_frmAdd.dtpExitDate, null);
                _frmAdd.SetDateLocked(_frmAdd.dtpStartDate, false);
                ApplyEmployeeDocuments(new ClsEmployeeDocuments());
                LoadEmployeePhoto();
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
            controlList.Add(_frmAdd.txbIdEmployee, "Ingresar un código del empleado válido.");
            controlList.Add(_frmAdd.txbName, "Ingresar el nombre.");
            controlList.Add(_frmAdd.txbLastNamePat, "Ingresar el apellido paterno.");
            controlList.Add(_frmAdd.cboPaymentPlace, "Seleccionar el lugar de pago.");
        }

        private void LoadControls()
        {
            ClsComboBoxes.CboLoadAll(_frmAdd.cboPaymentPlace, ClsObject.PlacePayment.Cbo);
            ClsComboBoxes.CboLoadAll(_frmAdd.cboSeason, ClsObject.Season.Cbo);
            ClsComboBoxes.CboLoadAll(_frmAdd.cboWorkGroup, ClsObject.WorkGroup.Cbo);
            ClsComboBoxes.CboLoadAll(_frmAdd.cboDinerProvider, ClsObject.DinerProvider.Cbo);
            ClsComboBoxes.CboLoadAll(_frmAdd.cboProductionLine, ClsObject.ProductionLine.Cbo);
            ClsComboBoxes.CboLoadAll(_frmAdd.cboStateName, ClsObject.StateMx.Cbo);
            BindWorkGroupSeasonFilter(_frmAdd.cboSeason, _frmAdd.cboWorkGroup);

            EEmployees.LoadMaritalStatusCombo(_frmAdd.cboMaritalStatus);
            EEmployees.LoadEmployeeTypeCombo(_frmAdd.cboEmployeeType);
            EEmployees.LoadMedicalUnitCombo(_frmAdd.cboMedicalUnit);
            ClsComboBoxes.CboLoadActives(_frmAdd.cboTransferPlace, ClsObject.TransferLocation.Cbo);
            ClsComboBoxes.CboLoadActives(_frmAdd.cboDepartment, ClsObject.Department.Cbo);

            _frmAdd.txbIdEmployee.MaxLength = 6;
            _frmAdd.txbLastNamePat.MaxLength = 30;
            _frmAdd.txbLastNameMat.MaxLength = 30;
            _frmAdd.txbName.MaxLength = 50;
            _frmAdd.txbImss.MaxLength = 11;
            _frmAdd.txbCurp.MaxLength = 18;
            _frmAdd.txbRfc.MaxLength = 13;
            _frmAdd.txbTerminationReason.MaxLength = 50;
            _frmAdd.txbDocOther.MaxLength = ClsEmployeeDocuments.MaxOtherLength;
            _frmAdd.txbComments.MaxLength = 250;
            _frmAdd.txbEmergencyContact.MaxLength = 50;
            _frmAdd.txbEmergencyPhone.MaxLength = 15;
            _frmAdd.txbBeneficiaryName.MaxLength = 200;
            _frmAdd.txbEmail.MaxLength = 100;
            _frmAdd.txbPhone.MaxLength = 15;
            _frmAdd.txbZipCode.MaxLength = 5;
        }

        private void LoadCatalogFilters()
        {
            ClsComboBoxes.CboLoadAll(_frmCat.cboPaymentPlace, ClsObject.PlacePayment.Cbo);
            ClsComboBoxes.CboLoadAll(_frmCat.cboSeason, ClsObject.Season.Cbo);
            ClsComboBoxes.CboLoadAll(_frmCat.cboWorkGroup, ClsObject.WorkGroup.Cbo);
            ClsComboBoxes.CboLoadAll(_frmCat.cboDinerProvider, ClsObject.DinerProvider.Cbo);
            ClsComboBoxes.CboLoadAll(_frmCat.cboProductionLine, ClsObject.ProductionLine.Cbo);
            EEmployees.LoadEmployeeTypeCombo(_frmCat.cboEmployeeType);
            EEmployees.LoadActiveFilterCombo(_frmCat.cboActive);
            BindWorkGroupSeasonFilter(_frmCat.cboSeason, _frmCat.cboWorkGroup);
        }

        private static void BindWorkGroupSeasonFilter(ComboBox cboSeason, ComboBox cboWorkGroup)
        {
            cboSeason.SelectedValueChanged += (_, _) => FilterWorkGroupBySeason(cboSeason, cboWorkGroup);
            FilterWorkGroupBySeason(cboSeason, cboWorkGroup);
        }

        /// <summary>
        /// Deja en la cuadrilla solo las de la temporada elegida.
        /// Sin temporada se muestran todas, igual que al cargar el catálogo completo.
        /// </summary>
        private static void FilterWorkGroupBySeason(ComboBox cboSeason, ComboBox cboWorkGroup)
        {
            if (cboWorkGroup.DataSource is not DataTable dt || !dt.Columns.Contains(ClsObject.Season.ColumnId))
                return;

            string? idSeason = cboSeason.ComboValueOrNull();
            string? previous = cboWorkGroup is AntdMultiSelectComboBox ? null : cboWorkGroup.ComboValueOrNull();
            List<string>? previousMulti = cboWorkGroup is AntdMultiSelectComboBox multiBefore
                ? multiBefore.SelectedValues.ToList()
                : null;

            if (string.IsNullOrEmpty(idSeason))
                dt.DefaultView.RowFilter = null;
            else
            {
                string esc = idSeason.Replace("'", "''");
                dt.DefaultView.RowFilter =
                    $"TRIM([{ClsObject.Season.ColumnId}]) = '{esc}' OR [{ClsObject.Column.name}] = '{ClsComboBoxes.textSelect}'";
            }

            cboWorkGroup.DataSource = dt;

            if (cboWorkGroup is AntdMultiSelectComboBox multi)
            {
                HashSet<string> visible = new(StringComparer.OrdinalIgnoreCase);
                foreach (DataRowView row in dt.DefaultView)
                {
                    string? id = row[ClsObject.Column.id]?.ToString()?.Trim();
                    if (!string.IsNullOrEmpty(id))
                        visible.Add(id);
                }

                multi.SetSelectedValues((previousMulti ?? []).Where(visible.Contains));
                return;
            }

            if (!string.IsNullOrEmpty(previous))
                ClsComboBoxes.CboSelectIndexWithTextInValueMember(cboWorkGroup, previous);

            if (cboWorkGroup.ComboValueOrNull() != previous)
                cboWorkGroup.SelectedIndex = cboWorkGroup.Items.Count > 0 ? 0 : -1;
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
            _frmAdd.txbTerminationReason.Text = (entity.ReasonTerm ?? "").Trim();
            ApplyEmployeeDocuments(ClsEmployeeDocuments.Deserialize(entity.Observations));
            _frmAdd.txbComments.Text = entity.Comments ?? "";
            _frmAdd.txbEmergencyContact.Text = entity.EmergencyContact ?? "";
            _frmAdd.txbEmergencyPhone.Text = entity.EmergencyPhone ?? "";
            _frmAdd.txbEmail.Text = entity.Email ?? "";
            _frmAdd.txbPhone.Text = entity.PhoneNumber ?? "";
            _frmAdd.txbZipCode.Text = entity.ZipCode is > 0
                ? ClsValues.FormatZeros(entity.ZipCode.Value.ToString(CultureInfo.InvariantCulture), "00000")
                : "";
            _frmAdd.chbActive.Checked = entity.Active != "0";
            _frmAdd.rdbFemale.Checked = entity.Gender == "F";
            _frmAdd.rdbMale.Checked = entity.Gender != "F";

            SetPicker(_frmAdd.dtpDateBirth, entity.DateBirth);
            SetPicker(_frmAdd.dtpStartDate, entity.StartDate);
            SetPicker(_frmAdd.dtpReentryDate, entity.ReentryDate);
            SetPicker(_frmAdd.dtpExitDate, entity.ExitDate);
            _frmAdd.SetDateLocked(_frmAdd.dtpStartDate, true);
            _frmAdd.txbBeneficiaryName.Text = entity.BeneficiaryName ?? "";
            _frmAdd.RefreshAge();

            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboPaymentPlace, entity.IdPaymentPlace);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboSeason, entity.IdSeason);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboWorkGroup, entity.IdWorkGroup);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboDinerProvider, entity.IdDinerProvider);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboProductionLine, entity.IdProductionLine);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboTransferPlace, entity.IdTransferLocation);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboDepartment, entity.IdDepartment);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboStateName, entity.StateCode);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboMaritalStatus, entity.MaritalStatus);
            ClsComboBoxes.CboSelectIndexWithTextInValueMember(_frmAdd.cboEmployeeType, entity.Status);
            EEmployees.SelectMedicalUnit(_frmAdd.cboMedicalUnit, entity.MedicalUnit);
            LoadEmployeePhoto();
        }

        private Image? employeePhoto;
        private Image? fittedPhoto;
        private Rectangle? employeeFace;
        private bool employeeFaceSearched;
        private bool photoPending;
        private Size fittedSize;

        public bool HasPendingPhoto => photoPending;

        public void LoadEmployeePhoto()
        {
            photoPending = false;
            string? path = EEmployees.GetPhotoPath(_frmAdd.txbIdEmployee.Text);
            Image? next = string.IsNullOrEmpty(path) ? null : ClsImages.GetImageFromPath(path);
            ShowEmployeePhoto(next);
        }

        public void RefreshEmployeePhoto()
        {
            if (!TryGetPhotoEmployeeId(out _))
                return;

            LoadEmployeePhoto();
        }

        private void ShowEmployeePhoto(Image? next)
        {
            Image? previous = employeePhoto;
            employeePhoto = next;
            employeeFace = null;
            employeeFaceSearched = false;
            fittedSize = Size.Empty;
            RefitEmployeePhoto();
            previous?.Dispose();
        }

        public void RefitEmployeePhoto()
        {
            if (employeePhoto == null)
            {
                ReplaceFitted(null);
                _frmAdd.picPhoto.Image = null;
                _frmAdd.ShowPhotoPlaceholder(true);
                return;
            }

            _frmAdd.ShowPhotoPlaceholder(false);

            Size frame = _frmAdd.picPhoto.ClientSize;
            if (frame.Width < 8 || frame.Height < 8)
                frame = _frmAdd.picPhoto.Size;
            if (frame == fittedSize && fittedPhoto != null)
                return;

            Image fitted = ClsEmployeePhoto.FitToFrame(
                employeePhoto,
                frame,
                _frmAdd.PhotoCornerRadius,
                _frmAdd.PhotoFrameColor,
                ref employeeFace,
                ref employeeFaceSearched);
            fittedSize = frame;
            ReplaceFitted(fitted);
            _frmAdd.picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            _frmAdd.picPhoto.Image = fitted;
        }

        private void ReplaceFitted(Image? next)
        {
            Image? previous = fittedPhoto;
            fittedPhoto = next;
            previous?.Dispose();
        }

        public void DownloadEmployeePhoto()
        {
            if (!TryGetPhotoEmployeeId(out string id))
                return;

            string? source = photoPending ? null : EEmployees.GetExistingPhotoPath(id);
            if (!photoPending && source == null)
            {
                ShowPhotoMessage("Este empleado no tiene fotografía.", MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog dialog = new()
            {
                Title = "Descargar fotografía",
                FileName = id + (source == null ? ".jpg" : Path.GetExtension(source)),
                Filter = ClsImages.Filter,
                AddExtension = true,
                OverwritePrompt = true
            };

            if (dialog.ShowDialog(_frmAdd) != DialogResult.OK)
                return;

            try
            {
                if (photoPending && employeePhoto != null)
                    SaveImageAsJpeg(employeePhoto, dialog.FileName);
                else if (source != null)
                    File.Copy(source, dialog.FileName, overwrite: true);
            }
            catch (Exception ex)
            {
                ShowPhotoMessage("No se pudo descargar la fotografía.\n" + ex.Message, MessageBoxIcon.Error);
            }
        }

        public void LoadEmployeePhotoFromFile()
        {
            if (!TryGetPhotoEmployeeId(out string id))
                return;

            using OpenFileDialog dialog = new()
            {
                Title = "Subir fotografía",
                Filter = ClsImages.Filter,
                CheckFileExists = true,
                Multiselect = false
            };

            if (dialog.ShowDialog(_frmAdd) != DialogResult.OK)
                return;

            if (employeePhoto != null || EEmployees.GetExistingPhotoPath(id) != null)
            {
                DialogResult replace = MessageBoxAntUI.Show(
                    _frmAdd,
                    "Este empleado ya tiene fotografía. La nueva se guardará cuando guardes el empleado. ¿Deseas reemplazarla?",
                    "Subir fotografía",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (replace != DialogResult.Yes)
                    return;
            }

            try
            {
                using FileStream input = new(dialog.FileName, FileMode.Open, FileAccess.Read, FileShare.Read);
                using Image image = Image.FromStream(input);
                photoPending = true;
                ShowEmployeePhoto(new Bitmap(image));
            }
            catch (Exception ex)
            {
                ShowPhotoMessage("No se pudo subir la fotografía.\n" + ex.Message, MessageBoxIcon.Error);
            }
        }

        private bool CommitPendingPhoto(string? idEmployee)
        {
            if (!photoPending || employeePhoto == null)
                return true;

            string id = (idEmployee ?? _frmAdd.txbIdEmployee.Text).Trim().ToUpperInvariant();
            string folder = EEmployees.GetPhotoFolder();
            if (folder.Length == 0 || !Directory.Exists(folder))
            {
                ShowPhotoMessage("El empleado se guardó, pero no se pudo guardar la fotografía porque no se encontró la carpeta.", MessageBoxIcon.Warning);
                return false;
            }

            string destination = folder + id + ".jpg";
            try
            {
                SaveImageAsJpeg(employeePhoto, destination);
                foreach (string extension in EEmployees.PhotoFileExtensions)
                {
                    string other = folder + id + extension;
                    if (!string.Equals(other, destination, StringComparison.OrdinalIgnoreCase) && File.Exists(other))
                        File.Delete(other);
                }

                photoPending = false;
                return true;
            }
            catch (Exception ex)
            {
                ShowPhotoMessage("El empleado se guardó, pero no se pudo guardar la fotografía.\n" + ex.Message, MessageBoxIcon.Error);
                return false;
            }
        }

        public void OpenEmployeePhotoFolder()
        {
            if (!TryGetPhotoEmployeeId(out string id))
                return;

            string folder = EEmployees.GetPhotoFolder();
            if (folder.Length == 0)
            {
                ShowPhotoMessage("No está configurada la carpeta de fotografías.", MessageBoxIcon.Warning);
                return;
            }

            if (!Directory.Exists(folder))
            {
                ShowPhotoMessage("No se encontró la carpeta de fotografías.", MessageBoxIcon.Warning);
                return;
            }

            string? photo = EEmployees.GetExistingPhotoPath(id);
            try
            {
                if (photo != null)
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "explorer.exe",
                        Arguments = "/select,\"" + photo + "\"",
                        UseShellExecute = true
                    });
                    return;
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = folder,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                ShowPhotoMessage("No se pudo abrir la carpeta de fotografías.\n" + ex.Message, MessageBoxIcon.Error);
            }
        }

        private bool TryGetPhotoEmployeeId(out string id)
        {
            id = _frmAdd.txbIdEmployee.Text.Trim().ToUpperInvariant();
            if (ClsIdEmployeeGenerator.IsValidEmployeeId(id, out _))
                return true;

            SystemSounds.Hand.Play();
            _frmAdd.txbIdEmployee.Focus();
            return false;
        }

        private void ShowPhotoMessage(string message, MessageBoxIcon icon)
        {
            MessageBoxAntUI.Show(_frmAdd, message, "Fotografía", MessageBoxButtons.OK, icon);
        }

        private static void SaveImageAsJpeg(Image image, string destination)
        {
            using Bitmap copy = new(image);
            ImageCodecInfo? jpeg = ImageCodecInfo.GetImageEncoders()
                .FirstOrDefault(codec => codec.FormatID == ImageFormat.Jpeg.Guid);
            if (jpeg == null)
            {
                copy.Save(destination, ImageFormat.Jpeg);
                return;
            }

            using EncoderParameters parameters = new(1);
            parameters.Param[0] = new EncoderParameter(Encoder.Quality, 90L);
            copy.Save(destination, jpeg, parameters);
        }

        private bool ValidateNewEmployeeId(bool showMessage)
        {
            string id = _frmAdd.txbIdEmployee.Text.Trim().ToUpperInvariant();
            _frmAdd.txbIdEmployee.Text = id;

            if (!ClsIdEmployeeGenerator.IsValidEmployeeId(id, out string message))
            {
                if (showMessage)
                {
                    SystemSounds.Exclamation.Play();
                    MessageBoxAntUI.Show(message, "Añadir empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _frmAdd.txbIdEmployee.Focus();
                }
                return false;
            }

            if (EEmployees.EmployeeExists(id))
            {
                if (showMessage)
                {
                    SystemSounds.Hand.Play();
                    MessageBoxAntUI.Show($"Ya existe un empleado con el código {id}.", "Añadir empleado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _frmAdd.txbIdEmployee.Focus();
                }
                return false;
            }

            return true;
        }

        private bool ValidateOptionalFormats()
        {
            List<string> errors = new();
            Control? firstInvalid = null;

            void Check(TextBox textBox, bool valid, string message)
            {
                if (valid)
                    return;

                errors.Add(message);
                firstInvalid ??= textBox;
            }

            Check(_frmAdd.txbCurp, ClsEmployeeFieldFormat.IsBlankOrValidCurp(_frmAdd.txbCurp.Text), "La CURP no tiene un formato válido.");
            Check(_frmAdd.txbRfc, ClsEmployeeFieldFormat.IsBlankOrValidRfc(_frmAdd.txbRfc.Text), "El RFC no tiene un formato válido.");
            Check(_frmAdd.txbImss, ClsEmployeeFieldFormat.IsBlankOrValidImss(_frmAdd.txbImss.Text), "El número de IMSS no tiene un formato válido.");

            _frmAdd.UpdateFormatBorders();
            if (errors.Count == 0)
                return true;

            SystemSounds.Exclamation.Play();
            MessageBoxAntUI.Show(
                "Revisa el formato de estos campos:\n\n    " + string.Join("\n    ", errors),
                IsAddOrModify ? "Añadir empleado" : "Modificar empleado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            firstInvalid?.Focus();
            return false;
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
            entity.Observations = ClsEmployeeDocuments.Serialize(ReadEmployeeDocuments());
            entity.Comments = Cut(_frmAdd.txbComments.Text, 250);
            entity.EmergencyContact = Cut(_frmAdd.txbEmergencyContact.Text, 50);
            entity.EmergencyPhone = Cut(_frmAdd.txbEmergencyPhone.Text, 15);
            entity.BeneficiaryName = Cut(_frmAdd.txbBeneficiaryName.Text, 200);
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
            entity.IdDepartment = _frmAdd.cboDepartment.ComboValueOrNull();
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
            _frmAdd.PrepareForm();
            _frmAdd.ShowDialog();
        }

        public void OpenFrmModify(string? idModify)
        {
            IsAddOrModify = false;
            IsModifyUpdate = false;
            if (string.IsNullOrEmpty(idModify))
            {
                SystemSounds.Exclamation.Play();
                MessageBoxAntUI.Show("No se ha seleccionado un empleado para modificar.", "Modificar empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            idAddModify = idModify;
            _frmAdd = new();
            _frmAdd.cls = this;
            _frmAdd.Text = "Modificar empleado";
            _frmAdd.lblTitle.Text = "Empleados | Edición";
            _frmAdd.PrepareForm();
            _frmAdd.ShowDialog();
        }

        public void BtnAccept(bool closeForm = true)
        {
            if (!controlList.ValidateControls(true))
                return;

            if (IsAddOrModify && !ValidateNewEmployeeId(showMessage: true))
                return;

            if (!ValidateOptionalFormats())
                return;

            if (IsAddOrModify)
            {
                EEmployees addEntity = SetEntity();
                var result = addEntity.AddProcedure();
                IsAddUpdate = result.success;
                idAddModify = result.id;

                if (IsAddUpdate)
                {
                    CommitPendingPhoto(idAddModify);
                    MessageBoxAntUI.ShowSuccess($"Se ha agregado el empleado {EmployeeName(addEntity)} con código: {idAddModify}.", "Añadir empleado");
                    FinishSave(closeForm, added: true);
                }
                else
                {
                    SystemSounds.Exclamation.Play();
                    MessageBoxAntUI.Show("No se pudo agregar el empleado.", "Añadir empleado", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    CommitPendingPhoto(idAddModify);
                    MessageBoxAntUI.Show($"Se ha modificado el empleado {EmployeeName(modifyEntity)} con código: {idAddModify}.", "Modificar empleado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FinishSave(closeForm, added: false);
                }
                else
                {
                    SystemSounds.Exclamation.Play();
                    MessageBoxAntUI.Show("No se pudo modificar el empleado.", "Modificar empleado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FinishSave(bool closeForm, bool added)
        {
            if (closeForm)
            {
                _frmAdd.Close();
                return;
            }

            if (added)
                ContinueEditingSavedEmployee();
        }

        private void ContinueEditingSavedEmployee()
        {
            IsAddOrModify = false;
            _frmAdd.txbIdEmployee.ReadOnly = true;
            _frmAdd.txbIdEmployee.Tag = null;
            _frmAdd.Text = "Modificar empleado";
            _frmAdd.lblTitle.Text = "Empleados | Edición";
            _frmAdd.SetDateLocked(_frmAdd.dtpStartDate, true);
            _frmAdd.UpdateIdEmployeeBorder();
        }

        public void BtnActiveProcedure(string id, string activeValue)
        {
            if (EEmployees.ActiveProcedure(id, activeValue))
                dgv!.ChangeActiveCell(_frmCat.dgvCatalog, activeValue);
        }

        public void AddNewRowByIdInDGVCatalog()
        {
            if (dgv == null)
                return;

            DataTable newIdRow = QueryById(idAddModify);
            dgv.AddNewRowToDGV(newIdRow);
            UpdateCount();
        }

        public void ModifyRowByIdInDGVCatalog()
        {
            if (dgv == null)
                return;

            DataTable newIdRow = QueryById(idAddModify);
            dgv.ModifyIdRowInDGV(newIdRow);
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
                MessageBoxAntUI.Show(ex.Message, "Filtrar empleados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateCount();
        }

        public void ClearFilters()
        {
            _frmCat.txbSearch.Clear();
            _frmCat.cboPaymentPlace.ClearSelection();
            SelectFirst(_frmCat.cboSeason);
            FilterWorkGroupBySeason(_frmCat.cboSeason, _frmCat.cboWorkGroup);
            _frmCat.cboWorkGroup.ClearSelection();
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
            MessageBoxAntUI.Show("La exportación a Excel se agregará después.", "Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

            string s = EscapeLike(text);
            List<string> conditions = new[]
            {
                "Código", "A. Paterno", "A. Materno", "Nombre", "CURP", "RFC", "IMSS"
            }.Select(col => $"[{col}] LIKE '%{s}%'").ToList();

            string[] words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length > 1 && dtCatalog.Columns.Contains("fullName"))
            {
                string normalized = EscapeLike(string.Join(" ", words));
                conditions.Add($"[fullName] LIKE '%{normalized}%'");
                conditions.Add("(" + string.Join(" AND ", words.Select(w => $"[fullName] LIKE '% {EscapeLike(w)}%'")) + ")");
            }

            parts.Add("(" + string.Join(" OR ", conditions) + ")");
        }

        private static string EscapeLike(string value)
        {
            return value.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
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
                dtp.ClearValue();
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

        private void ApplyEmployeeDocuments(ClsEmployeeDocuments docs)
        {
            _frmAdd.chbDocIne.Checked = docs.Ine;
            _frmAdd.chbDocCurp.Checked = docs.Curp;
            _frmAdd.chbDocBirthCert.Checked = docs.BirthCert;
            _frmAdd.chbDocNss.Checked = docs.Nss;
            _frmAdd.chbDocTaxStatus.Checked = docs.TaxStatus;
            _frmAdd.chbDocPhotoId.Checked = docs.PhotoId;
            _frmAdd.chbDocAddressProof.Checked = docs.AddressProof;
            _frmAdd.chbDocOther.Checked = docs.OtherChecked;
            _frmAdd.txbDocOther.Text = docs.OtherText;
            _frmAdd.UpdateDocOtherState(focusIfChecked: false);
        }

        private ClsEmployeeDocuments ReadEmployeeDocuments()
        {
            return new ClsEmployeeDocuments
            {
                Ine = _frmAdd.chbDocIne.Checked,
                Curp = _frmAdd.chbDocCurp.Checked,
                BirthCert = _frmAdd.chbDocBirthCert.Checked,
                Nss = _frmAdd.chbDocNss.Checked,
                TaxStatus = _frmAdd.chbDocTaxStatus.Checked,
                PhotoId = _frmAdd.chbDocPhotoId.Checked,
                AddressProof = _frmAdd.chbDocAddressProof.Checked,
                OtherChecked = _frmAdd.chbDocOther.Checked,
                OtherText = _frmAdd.txbDocOther.Text
            };
        }

        private static string EmployeeName(EEmployees employee)
        {
            string name = $"{employee.LastNamePat} {employee.LastNameMat} {employee.Name}".Trim();
            return string.IsNullOrWhiteSpace(name) ? employee.IdEmployee ?? "" : name;
        }
    }
}
