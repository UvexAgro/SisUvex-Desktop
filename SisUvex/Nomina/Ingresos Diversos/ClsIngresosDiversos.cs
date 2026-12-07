using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Presentation;
using SisUvex.Catalogos;
using SisUvex.Catalogos.Metods.ComboBoxes;
using SisUvex.Catalogos.Metods.Controls;
using SisUvex.Catalogos.Metods.DataGridViews;
using SisUvex.Catalogos.Metods.Querys;
using SisUvex.Nomina.Asistencia_de_empaque;
using SisUvex.Nomina.Conceptos_Ingresos_Diversos;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static SisUvex.Catalogos.Metods.ClsObject;


namespace SisUvex.Nomina.Ingresos_Diversos
{
	public class ClsIngresosDiversos 
	{
		ClsIngresosDiversos cls;
		public FrmMenu frmMenu;
		public FrmListaAsitencia frmDia;
		public FrmAddIngresos frmAdd;
		public FrmDeducciones frmDeu;
		bool cargando = false;
		public List<string> IdsAttendence { get; set; }
		string query = @"SELECT  
                lst.id_attendence,      
                CONVERT(DATE, lst.d_attendence) AS Fecha,
                lst.id_employee AS Empleado,
                emp.v_lastNamePat AS 'Apellido paterno',
                emp.v_lastNameMat AS 'Apellido materno',
                emp.v_name AS Nombre,
                lst.c_codigo_tab AS Actividad,
                tab.v_descripcion_tab AS 'Descripción actividad',
                lst.id_workGroup AS id_workGroup,
                con.id_concept AS id_concept,
                con.v_concept AS Concepto,
                con.n_unit AS Horas,
                mi.n_amount AS Monto,
                mi.id_Deductions,
                ded.v_descripcion_ded AS 'Descripción Deducción',
                mi.n_importefijo_ded AS 'Descuento'
                FROM Nom_AttendenceList lst
                JOIN Nom_Employees emp 
                    ON emp.id_employee = lst.id_employee
                JOIN Nom_Tabulador tab 
                    ON tab.c_codigo_tab = lst.c_codigo_tab
                LEFT JOIN Nom_MiscellaneousIncome mi 
                    ON mi.id_attendence = lst.id_attendence
                LEFT JOIN Nom_concept con 
                    ON con.id_concept = mi.id_concept
               LEFT JOIN [SisUvex].[dbo].[Nom_Deduccion] ded
					ON ded.id_deduccion = mi.id_Deductions ";

		string queryOrder = "ORDER BY emp.v_lastNamePat, emp.v_lastNameMat, emp.v_name ";
		public void ObtenerAsistenciaEmpaqueDia()
		{
			string fecha = frmDia.dtpDia.Value.ToString("yyyy-MM-dd");

			// OBTENER ACTIVIDAD
			string actividad = "";

			if (frmDia.cboActividad.SelectedValue != null &&
				frmDia.cboActividad.SelectedValue != DBNull.Value)
			{
				actividad = frmDia.cboActividad.SelectedValue.ToString();
			}

			// FILTRO ACTIVIDAD
			string filtroActividad = "";

			if (!string.IsNullOrEmpty(actividad))
			{
				filtroActividad =
					$" AND lst.c_codigo_tab = '{actividad}'";
			}

			// OBTENER CUADRILLA
			string idCuadrilla = "";

			if (frmDia.cboCuadrillaEmpaque.SelectedValue != null &&
				frmDia.cboCuadrillaEmpaque.SelectedValue != DBNull.Value)
			{
				idCuadrilla =
					frmDia.cboCuadrillaEmpaque.SelectedValue.ToString();
			}

			// FILTRO CUADRILLA
			string filtroCuadrilla = "";

			if (!string.IsNullOrEmpty(idCuadrilla))
			{
				filtroCuadrilla =
					$" AND lst.id_workGroup = '{idCuadrilla}'";
			}

			// QUERY FINAL
			string queryFinal = $@"
			{query}
			WHERE CONVERT(DATE, lst.d_attendence) = '{fecha}'
			{filtroActividad}
			{filtroCuadrilla}
			{queryOrder}";

			frmDia.dgvLista.DataSource =
				ClsQuerysDB.GetDataTable(queryFinal);

			// OCULTAR COLUMNAS
			if (frmDia.dgvLista.Columns.Contains("id_attendence"))
				frmDia.dgvLista.Columns["id_attendence"].Visible = false;

			if (frmDia.dgvLista.Columns.Contains("id_concept"))
				frmDia.dgvLista.Columns["id_concept"].Visible = false;

			if (frmDia.dgvLista.Columns.Contains("id_Deductions"))
				frmDia.dgvLista.Columns["id_Deductions"].Visible = false;

			if (frmDia.dgvLista.Columns.Contains("id_workGroup"))
				frmDia.dgvLista.Columns["id_workGroup"].Visible = false;

			// CHECKBOX
			if (!frmDia.dgvLista.Columns.Contains("Seleccionar"))
			{
				DataGridViewCheckBoxColumn chk =
					new DataGridViewCheckBoxColumn();

				chk.Name = "Seleccionar";
				chk.HeaderText = "✔";
				chk.Width = 40;

				frmDia.dgvLista.Columns.Insert(0, chk);
			}
		}
		public void ObtenerEmpleadosCampoDia()
		{
			string fecha = frmDia.dtpDia.Value.ToString("yyyy-MM-dd");

			string sufijo = "";

			switch (frmDia.dtpDia.Value.DayOfWeek)
			{
				case DayOfWeek.Friday:
					sufijo = "vie";
					break;

				case DayOfWeek.Saturday:
					sufijo = "sab";
					break;

				case DayOfWeek.Sunday:
					sufijo = "dom";
					break;

				case DayOfWeek.Monday:
					sufijo = "lun";
					break;

				case DayOfWeek.Tuesday:
					sufijo = "mar";
					break;

				case DayOfWeek.Wednesday:
					sufijo = "mie";
					break;

				case DayOfWeek.Thursday:
					sufijo = "jue";
					break;
			}

			string idCuadrilla = "";

			if (frmDia.cboCuadrillaCampo.SelectedIndex > 0 &&
				frmDia.cboCuadrillaCampo.SelectedValue != null &&
				frmDia.cboCuadrillaCampo.SelectedValue != DBNull.Value)
			{
				idCuadrilla =
					frmDia.cboCuadrillaCampo.SelectedValue.ToString();
			}

			string filtroCuadrilla = "";

			if (!string.IsNullOrEmpty(idCuadrilla))
			{
				filtroCuadrilla =
					$" AND wg.id_workGroup_{sufijo} = '{idCuadrilla}'";
			}

			string queryFinal = $@"
		SELECT
			wg.id_attendance,
			wg.id_employee AS Empleado,
			CONVERT(DATE, '{fecha}') AS Fecha,

			emp.v_lastNamePat AS 'Apellido paterno',
			emp.v_lastNameMat AS 'Apellido materno',
			emp.v_name AS Nombre,

			wg.id_activity_{sufijo} AS Actividad,
			tab.v_descripcion_tab AS 'Descripción actividad',

			wg.id_workGroup_{sufijo} AS id_workGroup,

			con.id_concept AS id_concept,
			con.v_concept AS Concepto,
			con.n_unit AS Horas,
			mi.n_amount AS Monto,

			mi.id_Deductions,
			ded.v_descripcion_ded AS 'Descripción Deducción',
			mi.n_importefijo_ded AS 'Descuento'

		FROM dbo.Nom_EmployeeAttendanceWeekly wg

		JOIN dbo.Nom_Employees emp
			ON emp.id_employee = wg.id_employee

		LEFT JOIN dbo.Nom_Tabulador tab
			ON tab.c_codigo_tab = wg.id_activity_{sufijo}

		LEFT JOIN Nom_MiscellaneousIncome mi
			ON mi.id_workGroupEmployeeDaily = wg.id_attendance
			AND mi.d_date = CONVERT(DATE, '{fecha}')

		LEFT JOIN Nom_concept con
			ON con.id_concept = mi.id_concept

		LEFT JOIN dbo.Nom_Deduccion ded
			 ON ded.id_deduccion = mi.id_Deductions

		WHERE
			'{fecha}' BETWEEN wg.d_startDate_per AND wg.d_endDate_per

			AND wg.c_{sufijo} = '1'

			{filtroCuadrilla}

		ORDER BY
			emp.v_lastNamePat,
			emp.v_lastNameMat,
			emp.v_name;
		";

			frmDia.dgvLista.DataSource =
				ClsQuerysDB.GetDataTable(queryFinal);

			if (frmDia.dgvLista.Columns.Contains("id_attendance"))
				frmDia.dgvLista.Columns["id_attendance"].Visible = false;
		}
		public void CboConceptos()
		{
			DataTable dtcbo = ClsQuerysDB.GetDataTable($"SELECT id_concept AS [" + Column.id + "], " +
														"v_concept AS [" + Column.name + "], " +
														"ISNULL(n_amount, 0) AS Monto, " +
														"ISNULL(n_unit, 0) AS HorasExtras " +
														"FROM Nom_concept");
			ClsComboBoxes.LoadComboBoxDataSource(frmAdd.cboConceptos, dtcbo);
		}
		public void InsertarIngreso(DateTime fecha)
		{
			object val = frmAdd.cboConceptos.SelectedValue;

			if (val == null || val is DataRowView)
			{
				MessageBox.Show("Seleccione un concepto válido");
				return;
			}

			string idConcepto = val.ToString();

			decimal monto;

			if (!string.IsNullOrWhiteSpace(frmAdd.txbMmodificar.Text))
			{
				if (!decimal.TryParse(frmAdd.txbMmodificar.Text, out monto))
				{
					MessageBox.Show("Monto modificado inválido");
					return;
				}
			}
			else
			{
				if (!decimal.TryParse(frmAdd.txbMonto.Text, out monto))
				{
					MessageBox.Show("El concepto no tiene monto válido");
					return;
				}
			}

			var lista = frmAdd.IdsAttendence ??
				new List<string>
				{
			frmAdd.EsCampo
				? frmAdd.IdWorkGroupEmployeeDaily
				: frmAdd.IdAttendence
				};

			int insertados = 0;
			int omitidos = 0;

			foreach (var idRegistro in lista)
			{
				if (string.IsNullOrWhiteSpace(idRegistro))
					continue;

				if (ExisteConceptoEnAsistencia(
					idRegistro,
					frmAdd.EsCampo,
					fecha))
				{
					omitidos++;
					continue;
				}

				string query;

				// CAMPO
				if (frmAdd.EsCampo)
				{
					query = $@"
					EXEC sp_Nom_MiscellaneousIncome_Insert
						NULL,
						'{idRegistro}',
						'{idConcepto}',
						{monto},
						'SYSTEM',
						'{fecha:yyyy-MM-dd}'";
				}
				// EMPAQUE
				else
				{
					query = $@"
					EXEC sp_Nom_MiscellaneousIncome_Insert
						'{idRegistro}',
						NULL,
						'{idConcepto}',
						{monto},
						'SYSTEM',
						NULL";
				}

				ClsQuerysDB.ExecuteQuery(query);
				insertados++;
			}
		}
		public void ActualizarIngreso(DateTime fecha)
		{
			string idConceptoNuevo = frmAdd.cboConceptos.SelectedValue?.ToString();

			if (string.IsNullOrWhiteSpace(idConceptoNuevo))
			{
				MessageBox.Show("Debe seleccionar un concepto válido");
				return;
			}

			DataTable dt = ClsQuerysDB.GetDataTable(
				$"SELECT 1 FROM Nom_Concept WHERE id_concept = '{idConceptoNuevo}'");

			if (dt.Rows.Count == 0)
			{
				MessageBox.Show("Seleccione un concepto válido");
				return;
			}

			decimal monto;

			if (!string.IsNullOrWhiteSpace(frmAdd.txbMmodificar.Text))
			{
				if (!decimal.TryParse(frmAdd.txbMmodificar.Text, out monto))
				{
					MessageBox.Show("Monto modificado inválido");
					return;
				}
			}
			else
			{
				if (!decimal.TryParse(frmAdd.txbMonto.Text, out monto))
				{
					MessageBox.Show("El concepto no tiene monto válido");
					return;
				}
			}

			string query;

			if (frmAdd.EsCampo)
			{
				// CAMPO
				query = $@"
				EXEC sp_Nom_MiscellaneousIncome_Update
				NULL,
				'{frmAdd.IdWorkGroupEmployeeDaily}',
				'{frmAdd.IdConcepto}',
				'{idConceptoNuevo}',
				{monto},
				'SYSTEM',
				'{fecha:yyyy-MM-dd}'";
			}
			else
			{
				// EMPAQUE
				query = $@"
				EXEC sp_Nom_MiscellaneousIncome_Update
				'{frmAdd.IdAttendence}',
				NULL,
				'{frmAdd.IdConcepto}',
				'{idConceptoNuevo}',
				{monto},
				'SYSTEM',
				NULL";
			}

			ClsQuerysDB.ExecuteQuery(query);
		}
		public void EliminarIngresoDesdeGrid(DataGridView dgv)
		{
			if (dgv.CurrentRow == null)
			{
				MessageBox.Show("Seleccione un registro");
				return;
			}

			if (dgv.CurrentRow.Cells["id_concept"].Value == DBNull.Value ||
				dgv.CurrentRow.Cells["id_concept"].Value == null)
			{
				MessageBox.Show("Este registro no tiene ingreso para eliminar");
				return;
			}

			string idConcepto =
				dgv.CurrentRow.Cells["id_concept"].Value.ToString();

			string query;

			// CAMPO
			if (dgv.Columns.Contains("id_attendance"))
			{
				string idWorkGroupEmployeeDaily =
					dgv.CurrentRow.Cells["id_attendance"]
					.Value?
					.ToString()
					.Trim();

				if (string.IsNullOrWhiteSpace(idWorkGroupEmployeeDaily))
				{
					MessageBox.Show(
						"No se encontró el registro del empleado.");
					return;
				}

				if (MessageBox.Show(
					"¿Desea eliminar el ingreso seleccionado?",
					"Confirmar",
					MessageBoxButtons.YesNo,
					MessageBoxIcon.Question) == DialogResult.No)
					return;

				// Obtener la fecha del grid
				string fecha =
					frmDia.dtpDia.Value.ToString("yyyy-MM-dd");

				query = $@"
        EXEC sp_Nom_MiscellaneousIncome_Delete
            NULL,
            '{idWorkGroupEmployeeDaily}',
            '{idConcepto}',
            '{fecha}'";
			}

			// EMPAQUE
			else if (dgv.Columns.Contains("id_attendence"))
			{
				string idAttendence =
					dgv.CurrentRow.Cells["id_attendence"].Value.ToString();

				if (MessageBox.Show(
					"¿Desea eliminar el ingreso seleccionado?",
					"Confirmar",
					MessageBoxButtons.YesNo,
					MessageBoxIcon.Question) == DialogResult.No)
					return;

				query = $@"
				EXEC sp_Nom_MiscellaneousIncome_Delete
					'{idAttendence}',
					NULL,
					'{idConcepto}'";
			}
			else
			{
				MessageBox.Show("No se encontró el identificador del registro.");
				return;
			}

			ClsQuerysDB.ExecuteQuery(query);

			// Recargar según el tipo de nómina
			if (dgv.Columns.Contains("id_attendance"))
			{
				ObtenerEmpleadosCampoDia();
			}
			else
			{
				ObtenerAsistenciaEmpaqueDia();
			}
		}
		private bool ExisteConceptoEnAsistencia(string idRegistro,bool esCampo,DateTime fecha)
		{
			string query;

			if (esCampo)
			{
				// CAMPO
				query = $@"
				SELECT COUNT(*)
				FROM Nom_MiscellaneousIncome
				WHERE id_workGroupEmployeeDaily = '{idRegistro}'
				  AND id_concept IS NOT NULL
				  AND d_date = '{fecha:yyyy-MM-dd}'";
			}
			else
			{
				// EMPAQUE
				query = $@"
				SELECT COUNT(*)
				FROM Nom_MiscellaneousIncome
				WHERE id_attendence = '{idRegistro}'
				  AND id_concept IS NOT NULL";
			}

			object result = ClsQuerysDB.GetData(query);

			return Convert.ToInt32(result) > 0;
		}
		public void CargarComboActividades()
		{
			DataTable dtActividades = ObtenerActividades();

			dtActividades.Columns.Add("ActividadCompleta");

			foreach (DataRow row in dtActividades.Rows)
			{
				row["ActividadCompleta"] = row["c_codigo_tab"] + " - " + row["v_descripcion_tab"];
			}

			frmDia.cboActividad.DataSource = dtActividades;
			frmDia.cboActividad.DisplayMember = "ActividadCompleta";
			frmDia.cboActividad.ValueMember = "c_codigo_tab";

			frmDia.cboActividad.DropDownStyle = ComboBoxStyle.DropDown;
			frmDia.cboActividad.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			frmDia.cboActividad.AutoCompleteSource = AutoCompleteSource.ListItems;

			frmDia.cboActividad.SelectedIndex = -1;
			frmDia.cboActividad.Text = "";
		}
		public DataTable ObtenerActividades()
		{
			SQLControl sql = new SQLControl();
			DataTable dt = new DataTable();
			try
			{
				sql.OpenConectionWrite();

				string query = @"
				SELECT c_codigo_tab, v_descripcion_tab 
				FROM dbo.Nom_Tabulador
				ORDER BY c_codigo_tab";

				SqlCommand cmd = new SqlCommand(query, sql.cnn);

				SqlDataAdapter da = new SqlDataAdapter(cmd);
				da.Fill(dt);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			finally
			{
				sql.CloseConectionWrite();
			}

			return dt;
		}
		public void CargarCuadrillaCampo(ComboBox combo)
		{
			cargando = true;

			DataTable dt = CboCuadrillaCampo();

			DataRow dr = dt.NewRow();
			dr["ID"] = DBNull.Value;
			dr["Código"] = "";
			dr["Nombre"] = "------ TODAS ------";

			dt.Rows.InsertAt(dr, 0);

			combo.DataSource = dt.Copy();
			combo.DisplayMember = "Nombre";
			combo.ValueMember = "ID"; // Aquí está la corrección
			combo.SelectedIndex = 0;

			cargando = false;
		}
		public DataTable CboCuadrillaCampo()
		{
			SQLControl sql = new SQLControl();
			DataTable dt = new DataTable();

			sql.OpenConectionWrite();

			string query = @"
        SELECT 
            g.id_workGroup AS ID,
            g.c_order AS Código,
            g.c_order + ' - ' + g.v_nameWorkGroup AS Nombre
        FROM Nom_WorkGroup g
        WHERE g.c_active = 1
        ORDER BY
            TRY_CONVERT(INT, g.c_order) ASC,
            g.c_order ASC";

			SqlCommand cmd = new SqlCommand(query, sql.cnn);

			SqlDataAdapter da = new SqlDataAdapter(cmd);
			da.Fill(dt);

			sql.CloseConectionWrite();

			return dt;
		}

		public void CargarCuadrillaEmpaque(ComboBox combo)
		{
			cargando = true;

			DataTable dt = CboCuadrillaEmpaque();

			DataRow dr = dt.NewRow();
			dr["Código"] = "";
			dr["Nombre"] = " ------ TODAS ------ ";
			dt.Rows.InsertAt(dr, 0);

			combo.DataSource = dt.Copy();
			combo.DisplayMember = "Nombre";
			combo.ValueMember = "Código";
			combo.SelectedIndex = 0;

			cargando = false;
		}
		public DataTable CboCuadrillaEmpaque()
		{

			SQLControl sql = new SQLControl();
			DataTable dt = new DataTable();

			sql.OpenConectionWrite();

			string query = @"
        SELECT 
            g.id_workGroup AS Código,
            g.id_workGroup + ' - ' + g.v_nameWorkGroup AS Nombre
        FROM Pack_WorkGroup g
        WHERE g.c_active = 1
          AND g.id_contractor IN ('09', '15')
        ORDER BY g.id_workGroup";
			SqlCommand cmd = new SqlCommand(query, sql.cnn);

			SqlDataAdapter da = new SqlDataAdapter(cmd);
			da.Fill(dt);

			sql.CloseConectionWrite();

			return dt;
		}
	}
}