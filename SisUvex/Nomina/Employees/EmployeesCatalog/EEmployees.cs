using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SisUvex.Catalogos.Metods;
using SisUvex.Catalogos.Metods.ComboBoxes;
using SisUvex.Catalogos.Metods.Forms.MessageBoxAntUI;
using SisUvex.Catalogos.Metods.Querys;
using SisUvex.Catalogos.Metods.Values;
using SisUvex.Configuracion.Parameters;

namespace SisUvex.Nomina.Employees.EmployeesCatalog
{
    internal class EEmployees
    {
        public string? IdEmployee { get; set; }
        public string? LastNamePat { get; set; }
        public string? LastNameMat { get; set; }
        public string? Name { get; set; }
        public string? IdPaymentPlace { get; set; }
        public string? IdSeason { get; set; }
        public string? IdWorkGroup { get; set; }
        public string? IdDinerProvider { get; set; }
        public string? IdProductionLine { get; set; }
        public string? IdTransferLocation { get; set; }
        public string? IdDepartment { get; set; }
        public string? NumImss { get; set; }
        public string? Curp { get; set; }
        public string? Rfc { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? ReentryDate { get; set; }
        public DateTime? ExitDate { get; set; }
        public string? ReasonTerm { get; set; }
        public DateTime? DateBirth { get; set; }
        public string? StateCode { get; set; }
        public string? StateName { get; set; }
        public string? Gender { get; set; }
        public string Active { get; set; } = "1";
        public string? Status { get; set; }
        public string? Observations { get; set; }
        public string? Comments { get; set; }
        public string? EmergencyContact { get; set; }
        public string? EmergencyPhone { get; set; }
        public string? BeneficiaryName { get; set; }
        public int? ZipCode { get; set; }
        public string? MaritalStatus { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string MedicalUnit { get; set; } = MedicalUnitDefault;

        // Sin control o sin catálogo todavía (no se leen ni se pisan al guardar):
        // n_pairNumber, d_changeFoodServed, d_printingDate, c_copiedValue, n_pair_sort_order.
        // La fotografía no es columna: vive en la carpeta del parámetro tipo 01, id 023.

        private const string PhotoParameterId = "023";
        private const string PhotoParameterType = "01";
        private static readonly string[] PhotoExtensions = { ".jpg", ".jpeg", ".png", ".bmp" };

        /// <summary>
        /// Carpeta del parámetro (tipo 01, id 023) + id del empleado + extensión.
        /// Busca primero el .jpg; si no está, las demás extensiones de imagen.
        /// Si ninguna existe, devuelve la ruta .jpg esperada.
        /// </summary>
        public static string GetPhotoFolder()
            => NormalizePhotoFolder(EParameters.GetValue(PhotoParameterId, PhotoParameterType));

        public static string? GetPhotoPath(string? idEmployee)
        {
            if (string.IsNullOrWhiteSpace(idEmployee))
                return null;

            string folder = GetPhotoFolder();
            if (folder.Length == 0)
                return null;

            string id = idEmployee.Trim();
            foreach (string extension in PhotoExtensions)
            {
                string path = folder + id + extension;
                if (File.Exists(path))
                    return path;
            }

            return folder + id + ".jpg";
        }

        public static string? GetExistingPhotoPath(string? idEmployee)
        {
            string? path = GetPhotoPath(idEmployee);
            return !string.IsNullOrEmpty(path) && File.Exists(path) ? path : null;
        }

        public static IReadOnlyList<string> PhotoFileExtensions => PhotoExtensions;

        /// <summary>Deja la carpeta con un solo "\" al final, venga o no en el parámetro.</summary>
        public static string NormalizePhotoFolder(string? folder)
        {
            if (string.IsNullOrWhiteSpace(folder))
                return string.Empty;

            folder = folder.Trim().Trim('"').Replace('/', '\\');
            return folder.TrimEnd('\\') + "\\";
        }

        /// <summary>
        /// Estado civil fijo (se guarda en char(1)). Índice 0 es ---Seleccionar---.
        /// </summary>
        public static void LoadMaritalStatusCombo(ComboBox cbo)
        {
            DataTable dt = FixedCombo();
            dt.Rows.Add("C", "CASADO/A");
            dt.Rows.Add("D", "DIVORCIADO/A");
            dt.Rows.Add("S", "SOLTERO/A");
            dt.Rows.Add("H", "SOLTERO/A CON HIJOS");
            dt.Rows.Add("U", "UNION LIBRE");
            dt.Rows.Add("V", "VIUDO/A");
            BindFixedCombo(cbo, dt);
        }

        /// <summary>Eventual / planta (c_status). Índice 0 es ---Seleccionar---.</summary>
        public static void LoadEmployeeTypeCombo(ComboBox cbo)
        {
            DataTable dt = FixedCombo();
            dt.Rows.Add("E", "Eventual");
            dt.Rows.Add("P", "Planta");
            BindFixedCombo(cbo, dt);
        }

        public const string MedicalUnitDefault = "0032";

        /// <summary>
        /// Unidad médica. Lo que se muestra y lo que se guarda es el mismo número.
        /// En un alta queda 0032.
        /// </summary>
        public static void LoadMedicalUnitCombo(ComboBox cbo)
        {
            cbo.DataSource = null;
            cbo.Items.Clear();
            cbo.Items.Add("0032");
            cbo.Items.Add("0008");
            cbo.SelectedItem = MedicalUnitDefault;
        }

        public static void SelectMedicalUnit(ComboBox cbo, string? value)
        {
            string unit = NormalizeMedicalUnit(value);
            cbo.SelectedItem = cbo.Items.Contains(unit) ? unit : MedicalUnitDefault;
        }

        public static string NormalizeMedicalUnit(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return MedicalUnitDefault;

            value = value.Trim();
            if (value.Length < 4 && value.All(char.IsDigit))
                value = value.PadLeft(4, '0');

            return value is "0032" or "0008" ? value : MedicalUnitDefault;
        }

        /// <summary>Filtro del catálogo: Todos / Activos / Inactivos. Índice 0 no filtra.</summary>
        public static void LoadActiveFilterCombo(ComboBox cbo)
        {
            DataTable dt = FixedCombo("Todos");
            dt.Rows.Add("1", "Activos");
            dt.Rows.Add("0", "Inactivos");
            BindFixedCombo(cbo, dt);
        }

        public void GetEmployee(string? idEmployee)
        {
            if (string.IsNullOrWhiteSpace(idEmployee))
                return;

            SQLControl sql = new();
            try
            {
                sql.OpenConectionWrite();
                SqlCommand cmd = new("SELECT * FROM Nom_Employees WHERE id_employee = @id", sql.cnn);
                cmd.Parameters.Add("@id", SqlDbType.VarChar, 6).Value = idEmployee.Trim();

                using SqlDataReader dr = cmd.ExecuteReader();
                if (!dr.Read())
                    return;

                IdEmployee = ReadField(dr, "id_employee");
                LastNamePat = ReadField(dr, "v_lastNamePat");
                LastNameMat = ReadField(dr, "v_lastNameMat");
                Name = ReadField(dr, "v_name");
                IdPaymentPlace = ReadField(dr, "id_paymentPlace");
                IdSeason = ReadField(dr, "id_season");
                IdWorkGroup = ReadField(dr, "id_workGroup");
                IdDinerProvider = ReadField(dr, "id_dinerProvider");
                IdProductionLine = ReadField(dr, "id_productionLine");
                IdTransferLocation = ReadField(dr, "id_transferLocation");
                IdDepartment = ReadField(dr, "id_department");
                NumImss = ReadField(dr, "c_numimss");
                Curp = ReadField(dr, "v_curp");
                Rfc = ReadField(dr, "v_rfcEmp");
                StartDate = ReadDate(dr, "d_startDate");
                ReentryDate = ReadDate(dr, "d_reentrydDate");
                ExitDate = ReadDate(dr, "d_exitDate");
                ReasonTerm = ReadField(dr, "c_reasonTerm");
                DateBirth = ReadDate(dr, "d_dateBirth");
                StateCode = ReadField(dr, "c_stateCode");
                StateName = ReadField(dr, "v_stateName");
                Gender = ReadField(dr, "c_gender");
                Active = ReadField(dr, "c_active") == "0" ? "0" : "1";
                Status = ReadField(dr, "c_status");
                Observations = ReadField(dr, "v_observations");
                Comments = ReadField(dr, "v_comments");
                EmergencyContact = ReadField(dr, "v_emergencyContact");
                EmergencyPhone = ReadField(dr, "v_emergencyPhone");
                BeneficiaryName = ReadField(dr, "v_beneficiaryName");
                ZipCode = ReadZip(dr, "n_zipCode");
                MaritalStatus = ReadField(dr, "c_maritalStatus");
                MedicalUnit = NormalizeMedicalUnit(ReadField(dr, "c_medicalUnit"));
                Email = ReadField(dr, "v_email");
                PhoneNumber = ReadField(dr, "v_phoneNumber");
            }
            catch (Exception ex)
            {
                MessageBoxAntUI.Show(ex.ToString(), "Obtener empleado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                sql.CloseConectionWrite();
            }
        }

        public static bool EmployeeExists(string? idEmployee)
        {
            if (string.IsNullOrWhiteSpace(idEmployee))
                return false;

            string found = ClsQuerysDB.GetStringExecuteParameterizedQuery(
                "SELECT TOP (1) RTRIM(id_employee) FROM Nom_Employees WHERE RTRIM(id_employee) = @id",
                new Dictionary<string, object> { ["@id"] = idEmployee.Trim() });

            return !string.IsNullOrWhiteSpace(found);
        }

        public (bool success, string? id) AddProcedure()
        {
            return ExecuteStored("ADD", "Añadir empleado");
        }

        public (bool success, string? id) ModifyProcedure()
        {
            // No se actualizan: n_pairNumber, d_changeFoodServed, d_printingDate, c_copiedValue,
            // n_pair_sort_order, c_emailVerified, c_phoneVerified, v_passwordHash, d_passwordUpdate.
            return ExecuteStored("MODIFY", "Modificar empleado");
        }

        public static bool ActiveProcedure(string id, string activeValue)
        {
            SQLControl sql = new();
            try
            {
                sql.OpenConectionWrite();
                SqlCommand cmd = new("sp_NomEmployeesExecute", sql.cnn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add("@action", SqlDbType.VarChar, 10).Value = "STATUS";
                cmd.Parameters.Add("@id", SqlDbType.VarChar, 6).Value = id.Trim();
                cmd.Parameters.Add("@active", SqlDbType.Char, 1).Value = activeValue == "1" ? "1" : "0";
                cmd.Parameters.Add("@user", SqlDbType.VarChar, 12).Value = User.GetUserName();

                using SqlDataReader dr = cmd.ExecuteReader();
                return dr.Read();
            }
            catch (Exception ex)
            {
                MessageBoxAntUI.Show(ex.ToString(), "Activar empleado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                sql.CloseConectionWrite();
            }
        }

        private (bool success, string? id) ExecuteStored(string action, string title)
        {
            SQLControl sql = new();
            try
            {
                sql.OpenConectionWrite();
                SqlCommand cmd = new("sp_NomEmployeesExecute", sql.cnn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add("@action", SqlDbType.VarChar, 10).Value = action;
                AddParameters(cmd);

                using SqlDataReader dr = cmd.ExecuteReader();
                if (!dr.Read())
                    return (false, IdEmployee);

                string? id = ReadField(dr, "id_employee");
                return (true, string.IsNullOrEmpty(id) ? IdEmployee : id);
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                MessageBoxAntUI.Show($"Ya existe un empleado con el código {IdEmployee}.", title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return (false, IdEmployee);
            }
            catch (Exception ex)
            {
                MessageBoxAntUI.Show(ex.ToString(), title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return (false, IdEmployee);
            }
            finally
            {
                sql.CloseConectionWrite();
            }
        }

        private void AddParameters(SqlCommand cmd)
        {
            cmd.Parameters.Add("@id", SqlDbType.VarChar, 6).Value = IdEmployee ?? "";
            cmd.Parameters.Add("@active", SqlDbType.Char, 1).Value = Active == "0" ? "0" : "1";
            cmd.Parameters.Add("@lastNamePat", SqlDbType.VarChar, 30).Value = Db(LastNamePat);
            cmd.Parameters.Add("@lastNameMat", SqlDbType.VarChar, 30).Value = Db(LastNameMat);
            cmd.Parameters.Add("@name", SqlDbType.VarChar, 50).Value = Db(Name);
            cmd.Parameters.Add("@idPaymentPlace", SqlDbType.Char, 4).Value = Db(IdPaymentPlace);
            cmd.Parameters.Add("@idSeason", SqlDbType.Char, 2).Value = Db(IdSeason);
            cmd.Parameters.Add("@idWorkGroup", SqlDbType.Char, 4).Value = Db(IdWorkGroup);
            cmd.Parameters.Add("@idDinerProvider", SqlDbType.Char, 3).Value = Db(IdDinerProvider);
            cmd.Parameters.Add("@idProductionLine", SqlDbType.Char, 3).Value = Db(IdProductionLine);
            cmd.Parameters.Add("@idTransferLocation", SqlDbType.Char, 2).Value = Db(IdTransferLocation);
            cmd.Parameters.Add("@idDepartment", SqlDbType.Char, 3).Value = Db(IdDepartment);
            cmd.Parameters.Add("@numImss", SqlDbType.Char, 11).Value = Db(NumImss);
            cmd.Parameters.Add("@curp", SqlDbType.VarChar, 18).Value = Db(Curp);
            cmd.Parameters.Add("@rfc", SqlDbType.VarChar, 13).Value = Db(Rfc);
            cmd.Parameters.Add("@startDate", SqlDbType.DateTime).Value = Db(StartDate);
            cmd.Parameters.Add("@reentryDate", SqlDbType.DateTime).Value = Db(ReentryDate);
            cmd.Parameters.Add("@exitDate", SqlDbType.DateTime).Value = Db(ExitDate);
            cmd.Parameters.Add("@reasonTerm", SqlDbType.Char, 50).Value = Db(ReasonTerm);
            cmd.Parameters.Add("@dateBirth", SqlDbType.DateTime).Value = Db(DateBirth);
            cmd.Parameters.Add("@stateCode", SqlDbType.Char, 2).Value = Db(StateCode);
            cmd.Parameters.Add("@stateName", SqlDbType.VarChar, 50).Value = Db(StateName);
            cmd.Parameters.Add("@gender", SqlDbType.Char, 1).Value = Db(Gender);
            cmd.Parameters.Add("@status", SqlDbType.Char, 1).Value = Db(Status);
            cmd.Parameters.Add("@medicalUnit", SqlDbType.Char, 4).Value = NormalizeMedicalUnit(MedicalUnit);
            cmd.Parameters.Add("@observations", SqlDbType.VarChar, 250).Value = Db(Observations);
            cmd.Parameters.Add("@comments", SqlDbType.VarChar, 250).Value = Db(Comments);
            cmd.Parameters.Add("@emergencyContact", SqlDbType.VarChar, 50).Value = Db(EmergencyContact);
            cmd.Parameters.Add("@emergencyPhone", SqlDbType.VarChar, 15).Value = Db(EmergencyPhone);
            cmd.Parameters.Add("@beneficiaryName", SqlDbType.VarChar, 200).Value = Db(BeneficiaryName);
            SqlParameter zip = cmd.Parameters.Add("@zipCode", SqlDbType.Decimal);
            zip.Precision = 5;
            zip.Scale = 0;
            zip.Value = ZipCode.HasValue ? ZipCode.Value : DBNull.Value;
            cmd.Parameters.Add("@maritalStatus", SqlDbType.Char, 1).Value = Db(MaritalStatus);
            cmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = Db(Email);
            cmd.Parameters.Add("@phoneNumber", SqlDbType.VarChar, 15).Value = Db(PhoneNumber);
            cmd.Parameters.Add("@user", SqlDbType.VarChar, 12).Value = User.GetUserName();
        }

        private static DataTable FixedCombo(string firstName = "")
        {
            DataTable dt = new();
            dt.Columns.Add(ClsObject.Column.id, typeof(string));
            dt.Columns.Add(ClsObject.Column.name, typeof(string));
            dt.Rows.Add(string.Empty, string.IsNullOrEmpty(firstName) ? ClsComboBoxes.textSelect : firstName);
            return dt;
        }

        private static void BindFixedCombo(ComboBox cbo, DataTable dt)
        {
            cbo.DataSource = dt;
            cbo.DisplayMember = ClsObject.Column.name;
            cbo.ValueMember = ClsObject.Column.id;
            cbo.SelectedIndex = 0;
        }

        private static object Db(string? value) => ClsValues.IfEmptyToDBNull(value);
        private static object Db(DateTime? value) => value.HasValue ? value.Value.Date : DBNull.Value;

        private static string? ReadField(SqlDataReader dr, string column)
        {
            int o = dr.GetOrdinal(column);
            if (dr.IsDBNull(o))
                return null;
            string? text = dr.GetValue(o).ToString()?.Trim();
            return string.IsNullOrEmpty(text) ? null : text;
        }

        private static DateTime? ReadDate(SqlDataReader dr, string column)
        {
            int o = dr.GetOrdinal(column);
            if (dr.IsDBNull(o))
                return null;
            return Convert.ToDateTime(dr.GetValue(o)).Date;
        }

        private static int? ReadZip(SqlDataReader dr, string column)
        {
            int o = dr.GetOrdinal(column);
            if (dr.IsDBNull(o))
                return null;
            return Convert.ToInt32(dr.GetValue(o));
        }
    }
}
