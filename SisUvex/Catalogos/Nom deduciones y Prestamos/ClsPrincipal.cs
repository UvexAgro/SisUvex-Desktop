using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SisUvex.Catalogos.Nom_deduciones_y_Prestamos
{
	internal class ClsPrincipal
	{
		public FrmPrincipal frm;
		public FrmUnicas frmU;
		public FrmContinuas frmC;
		public FrmDeduccionPrestamo frmDP;
		private bool cargando = false;

		public void CargarSemanas()
		{
			SQLControl sql = new SQLControl();
			DataTable dt = new DataTable();

			try
			{
				if (frm.cboPeriodo.SelectedValue == null ||
					frm.cboPeriodo.SelectedValue is DataRowView)
					return;

				string periodo = frm.cboPeriodo.SelectedValue.ToString();

				sql.OpenConectionWrite();

				string query = @"
			SELECT
				id_period,
				c_sequence_per,
				d_startDate_per,
				d_endDate_per,
				v_name_per
			FROM dbo.Payroll_AttendancePeriod
			WHERE c_active = '1'
			  AND id_period = @Periodo
			  AND CAST(d_startDate_per AS DATE) <= CAST(GETDATE() AS DATE)
			ORDER BY d_startDate_per DESC;";

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				{
					cmd.Parameters.AddWithValue("@Periodo", periodo);

					using (SqlDataAdapter da = new SqlDataAdapter(cmd))
					{
						da.Fill(dt);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al cargar las semanas:\n" + ex.Message,
					"Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
			finally
			{
				sql.CloseConectionWrite();
			}

			if (!dt.Columns.Contains("SemanaMostrar"))
				dt.Columns.Add("SemanaMostrar", typeof(string));

			foreach (DataRow row in dt.Rows)
			{
				DateTime inicio = Convert.ToDateTime(row["d_startDate_per"]);
				DateTime fin = Convert.ToDateTime(row["d_endDate_per"]);

				row["SemanaMostrar"] =
					"Semana " + row["c_sequence_per"].ToString().Trim() +
					" | " +
					inicio.ToString("dd/MM/yyyy") +
					" - " +
					fin.ToString("dd/MM/yyyy");
			}

			frm.cboSemana.DataSource = null;
			frm.cboSemana.DisplayMember = "SemanaMostrar";
			frm.cboSemana.ValueMember = "c_sequence_per";
			frm.cboSemana.DataSource = dt;

			if (dt.Rows.Count > 0)
				SeleccionarSemanaActual(dt);
			else
				frm.cboSemana.SelectedIndex = -1;
		}
		public void CargarPeriodos()
		{
			SQLControl sql = new SQLControl();
			DataTable dt = new DataTable();

			try
			{
				sql.OpenConectionWrite();

				string query = @"
            SELECT
                c_codigo_tem,
                v_nombre_tem,
                CONCAT(c_codigo_tem, ' - ', v_nombre_tem) AS Periodo
            FROM dbo.Nom_AgriculturalCycle
            ORDER BY c_codigo_tem DESC;";

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				using (SqlDataAdapter da = new SqlDataAdapter(cmd))
				{
					da.Fill(dt);
				}

				frm.cboPeriodo.SelectedIndexChanged -= frm.cboPeriodo_SelectedIndexChanged;
				frm.cboPeriodo.SelectedIndexChanged += frm.cboPeriodo_SelectedIndexChanged;

				frm.cboPeriodo.DataSource = null;
				frm.cboPeriodo.DisplayMember = "Periodo"; // CAMBIO
				frm.cboPeriodo.ValueMember = "c_codigo_tem";
				frm.cboPeriodo.DataSource = dt;

				if (dt.Rows.Count > 0)
					frm.cboPeriodo.SelectedIndex = 0;
				else
					frm.cboPeriodo.SelectedIndex = -1;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar periodos: " + ex.Message);
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
		private void SeleccionarSemanaActual(DataTable dt)
		{
			DateTime fechaActual = DateTime.Today;

			foreach (DataRow row in dt.Rows)
			{
				DateTime fechaInicio =
					Convert.ToDateTime(
						row["d_startDate_per"]).Date;

				DateTime fechaFin =
					Convert.ToDateTime(
						row["d_endDate_per"]).Date;

				if (fechaActual >= fechaInicio &&
					fechaActual <= fechaFin)
				{
					frm.cboSemana.SelectedValue =
						row["c_sequence_per"].ToString().Trim();

					return;
				}
			}

			frm.cboSemana.SelectedIndex = -1;
		}
		public void CargarLugarPago(ComboBox combo)
		{
			cargando = true;

			DataTable dt = CboLugarPago();

			DataRow dr = dt.NewRow();
			dr["Código"] = "";
			dr["Nombre"] = " ------ selecciona ------ ";
			dt.Rows.InsertAt(dr, 0);

			combo.DataSource = dt.Copy();
			combo.DisplayMember = "Nombre";
			combo.ValueMember = "Código";
			combo.SelectedIndex = 0;

			cargando = false;
		}
		public DataTable CboLugarPago()
		{
			SQLControl sql = new SQLControl();
			DataTable dt = new DataTable();

			sql.OpenConectionWrite();

			string query = @"
			SELECT 
				p.id_placePayment AS Código,
				p.id_placePayment + ' - ' + p.v_namePlace AS Nombre
			FROM Nom_PlacePayment p
			WHERE p.c_activePlace = 1
			ORDER BY p.id_placePayment";

			SqlCommand cmd = new SqlCommand(query, sql.cnn);

			SqlDataAdapter da = new SqlDataAdapter(cmd);
			da.Fill(dt);

			sql.CloseConectionWrite();

			return dt;
		}
		public void CargarCBOTiposDeduccion(ComboBox cbo)
		{
			SQLControl sql = new SQLControl();
			DataTable dt = new DataTable();

			try
			{
				sql.OpenConectionWrite();

				string query = @"
            SELECT
                id_deduccion,
                v_descripcion_ded,
                RIGHT('00' + LTRIM(RTRIM(id_deduccion)), 2)
                + ' - ' + LTRIM(RTRIM(v_descripcion_ded)) AS TipoDeduccion
            FROM dbo.Nom_Deduccion
            WHERE c_activo_ded = '1'
            ORDER BY TRY_CONVERT(INT, id_deduccion), id_deduccion;";

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				using (SqlDataAdapter da = new SqlDataAdapter(cmd))
				{
					da.Fill(dt);
				}

				// Opción inicial
				DataRow fila = dt.NewRow();

				fila["id_deduccion"] = DBNull.Value;
				fila["v_descripcion_ded"] = "---- Selecciona un tipo de deducción ----";
				fila["TipoDeduccion"] = "---- Selecciona un tipo de deducción ----";

				dt.Rows.InsertAt(fila, 0);

				// Configurar ComboBox
				cbo.DataSource = null;
				cbo.DisplayMember = "TipoDeduccion";
				cbo.ValueMember = "id_deduccion";
				cbo.DataSource = dt;
				cbo.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar tipos de deducción: " + ex.Message);
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
	}
}
