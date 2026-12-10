using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPOI.SS.Formula.Functions;
using SisUvex.Nomina.Conceptos_Ingresos_Diversos;

namespace SisUvex.Nomina.NomCampoAgregarListados
{
	public class ClsListados
	{
		public FrmListados frm;
		public FrmAgregar frmA;
		public void CargarCuadrillas()
		{
			SQLControl sql = new SQLControl();
			DataTable dt = new DataTable();

			try
			{
				sql.OpenConectionWrite();

				string query = @"
            SELECT
                id_workGroup AS ID,
                c_order AS Codigo,
                v_nameWorkGroup AS [Cuadrilla]
            FROM Nom_WorkGroup
            WHERE c_active = 1
            ORDER BY
                CASE
                    WHEN c_order IS NULL OR c_order = '' THEN 1
                    ELSE 0
                END,
                c_order,
                id_workGroup";

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				using (SqlDataAdapter da = new SqlDataAdapter(cmd))
				{
					da.Fill(dt);
				}

				frm.dgvCuadrilla.DataSource = dt;

				// Ocultar el ID real, pero conservarlo para usarlo internamente
				if (frm.dgvCuadrilla.Columns.Contains("ID"))
				{
					frm.dgvCuadrilla.Columns["ID"].Visible = false;
				}

				// Agregar CheckBox solamente una vez
				if (!frm.dgvCuadrilla.Columns.Contains("Imprimir"))
				{
					DataGridViewCheckBoxColumn seleccionar =
						new DataGridViewCheckBoxColumn();

					seleccionar.Name = "Imprimir";
					seleccionar.HeaderText = "";
					seleccionar.ReadOnly = false;
					seleccionar.Width = 55;

					frm.dgvCuadrilla.Columns.Insert(0, seleccionar);
				}

				// Aplicar estilo
				EstiloDgvCuadrilla();
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Error al cargar cuadrillas",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
		public void CargarSemanas(string idPeriodo)
		{
			SQLControl sql = new SQLControl();

			string query = @"
    SELECT
        id_period,
        c_sequence_per,
        d_startDate_per,
        d_endDate_per,
        v_name_per
    FROM dbo.Payroll_AttendancePeriod
    WHERE c_active = '1'
      AND id_period = @id_period
      AND CAST(d_startDate_per AS DATE) <= CAST(GETDATE() AS DATE)
    ORDER BY d_startDate_per DESC";

			DataTable dt = new DataTable();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				{
					cmd.Parameters.Add(
						"@id_period",
						SqlDbType.Char,
						2).Value = idPeriodo;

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

			// ==========================================
			// CREAR TEXTO DEL COMBO
			// ==========================================

			if (!dt.Columns.Contains("SemanaMostrar"))
			{
				dt.Columns.Add("SemanaMostrar", typeof(string));
			}

			foreach (DataRow row in dt.Rows)
			{
				DateTime fechaInicio =
					Convert.ToDateTime(row["d_startDate_per"]).Date;

				DateTime fechaFin =
					Convert.ToDateTime(row["d_endDate_per"]).Date;

				row["SemanaMostrar"] =
					"Semana " +
					row["c_sequence_per"].ToString().Trim() +
					" | " +
					fechaInicio.ToString("dd/MM/yyyy") +
					" - " +
					fechaFin.ToString("dd/MM/yyyy");
			}

			// ==========================================
			// CARGAR COMBO
			// ==========================================

			frm.cboSemana.DataSource = null;

			frm.cboSemana.DisplayMember = "SemanaMostrar";
			frm.cboSemana.ValueMember = "c_sequence_per";
			frm.cboSemana.DataSource = dt;

			// ==========================================
			// SELECCIONAR SEMANA ACTUAL
			// ==========================================

			if (dt.Rows.Count > 0)
				SeleccionarSemanaActual(dt);
			else
				frm.cboSemana.SelectedIndex = -1;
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
                c_activo_tem
            FROM dbo.Nom_AgriculturalCycle
            ORDER BY c_codigo_tem DESC;";

				using (SqlCommand cmd =
					new SqlCommand(query, sql.cnn))
				using (SqlDataAdapter da =
					new SqlDataAdapter(cmd))
				{
					da.Fill(dt);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al cargar los períodos:\n\n" +
					ex.Message,
					"Períodos",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);

				return;
			}
			finally
			{
				sql.CloseConectionWrite();
			}


			// ==========================================
			// COLUMNA PARA MOSTRAR
			// ==========================================

			if (!dt.Columns.Contains("PeriodoMostrar"))
			{
				dt.Columns.Add(
					"PeriodoMostrar",
					typeof(string));
			}

			foreach (DataRow row in dt.Rows)
			{
				row["PeriodoMostrar"] =
					row["c_codigo_tem"].ToString().Trim()
					+ " - "
					+ row["v_nombre_tem"].ToString().Trim();
			}


			// ==========================================
			// CONFIGURAR COMBO
			// ==========================================

			frm.cboPeriodo.DataSource = null;

			frm.cboPeriodo.DisplayMember =
				"PeriodoMostrar";

			frm.cboPeriodo.ValueMember =
				"c_codigo_tem";

			frm.cboPeriodo.DataSource = dt;


			// ==========================================
			// SELECCIONAR PERÍODO ACTIVO MÁS RECIENTE
			// ==========================================

			DataRow periodoActual = dt.AsEnumerable()
				.Where(r =>
					r["c_activo_tem"] != DBNull.Value &&
					Convert.ToInt32(r["c_activo_tem"]) == 1)
				.OrderByDescending(r =>
					Convert.ToInt32(r["c_codigo_tem"]))
				.FirstOrDefault();

			if (periodoActual != null)
			{
				frm.cboPeriodo.SelectedValue =
					periodoActual["c_codigo_tem"].ToString().Trim();
			}
			else
			{
				frm.cboPeriodo.SelectedIndex = -1;
			}
		}

		public void CrearColumnasListado()
		{
			DataGridView dgv = frm.dgvListado;

			dgv.Columns.Clear();

			dgv.Columns.Add("Codigo", "Código");
			dgv.Columns.Add("Nombre", "Empleado");
			dgv.Columns.Add("LugarPago", "Lugar de Pago");

			// Código real para guardar en BD
			dgv.Columns.Add("IdLugarPago", "IdLugarPago");

			dgv.Columns["IdLugarPago"].Visible = false;
		}
		public void CargarEmpleadosCuadrilla(string idCuadrilla, string secuenciaSemana, DateTime fechaInicio, DateTime fechaFin)
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(
					"sp_GetEmployeeWeeklyList",
					sql.cnn))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					cmd.Parameters.AddWithValue(
						"@c_sequence_per",
						secuenciaSemana);

					cmd.Parameters.AddWithValue(
						"@d_startDate",
						fechaInicio.Date);

					cmd.Parameters.AddWithValue(
						"@d_endDate",
						fechaFin.Date);

					cmd.Parameters.AddWithValue(
						"@id_workGroup",
						idCuadrilla);

					using (SqlDataAdapter da =
						new SqlDataAdapter(cmd))
					{
						DataTable dt = new DataTable();

						da.Fill(dt);

						frm.dgvListado.Rows.Clear();

						foreach (DataRow row in dt.Rows)
						{
							frm.dgvListado.Rows.Add(
								row["id_employee"].ToString(),

								row["Empleado"].ToString(),

								row["LugarPago"] == DBNull.Value
									? ""
									: row["LugarPago"].ToString(),

								row["id_paymentPlace"] == DBNull.Value
									? ""
									: row["id_paymentPlace"].ToString()
							);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Error al cargar empleados",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
		public bool EliminarEmpleadoCuadrilla(string idEmpleado, string idCuadrilla, string secuenciaSemana, DateTime fechaInicio, DateTime fechaFin)
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				string query = @"
            DELETE FROM dbo.Nom_EmployeeAttendenceList
            WHERE id_employee = @idEmpleado
              AND id_workGroup = @idCuadrilla
              AND c_sequence_per = @secuenciaSemana
              AND d_startDate_per = @fechaInicio
              AND d_endDate_per = @fechaFin;
        ";

				int filasEliminadas;

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				{
					cmd.Parameters.AddWithValue("@idEmpleado", idEmpleado);
					cmd.Parameters.AddWithValue("@idCuadrilla", idCuadrilla);
					cmd.Parameters.AddWithValue("@secuenciaSemana", secuenciaSemana);
					cmd.Parameters.AddWithValue("@fechaInicio", fechaInicio.Date);
					cmd.Parameters.AddWithValue("@fechaFin", fechaFin.Date);

					filasEliminadas = cmd.ExecuteNonQuery();
				}

				if (filasEliminadas > 0)
				{
					string queryWeekly = @"
                DELETE FROM dbo.Nom_EmployeeAttendanceWeekly
                WHERE id_employee = @idEmpleado
                  AND c_sequence_per = @secuenciaSemana
                  AND d_startDate_per = @fechaInicio;
            ";

					using (SqlCommand cmdWeekly =
						new SqlCommand(queryWeekly, sql.cnn))
					{
						cmdWeekly.Parameters.AddWithValue("@idEmpleado", idEmpleado);
						cmdWeekly.Parameters.AddWithValue("@secuenciaSemana", secuenciaSemana);
						cmdWeekly.Parameters.AddWithValue("@fechaInicio", fechaInicio.Date);

						cmdWeekly.ExecuteNonQuery();
					}
				}

				return filasEliminadas > 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Error al quitar empleado",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);

				return false;
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}

		public void ActualizarEmpleadosCuadrilla(
		string idCuadrilla,
		string secuenciaSemana,
		string idPeriodo,
		DateTime fechaInicio,
		DateTime fechaFin,
		DataGridView dgvEmpleados)
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				using (SqlTransaction transaction =
					sql.cnn.BeginTransaction())
				{
					try
					{
						foreach (DataGridViewRow fila in dgvEmpleados.Rows)
						{
							if (fila.IsNewRow)
								continue;

							string codigo =
								fila.Cells["Codigo"]
								.Value?
								.ToString()
								.Trim();

							if (string.IsNullOrWhiteSpace(codigo))
								continue;


							// ==========================================
							// VALIDAR SI YA EXISTE EN ESA CUADRILLA
							// Y EN ESA SEMANA
							// ==========================================

							using (SqlCommand cmdExiste =
								new SqlCommand(@"
                        SELECT COUNT(*)
                        FROM dbo.Nom_EmployeeAttendenceList
                        WHERE id_employee = @id_employee
                          AND id_workGroup = @id_workGroup
                          AND id_period = @id_period
                          AND c_sequence_per = @c_sequence_per
                          AND d_startDate_per = @d_startDate_per
                          AND d_endDate_per = @d_endDate_per",
									sql.cnn,
									transaction))
							{
								cmdExiste.Parameters.Add(
									"@id_employee",
									SqlDbType.Char,
									6).Value =
									codigo;

								cmdExiste.Parameters.Add(
									"@id_workGroup",
									SqlDbType.Char,
									3).Value =
									idCuadrilla;

								cmdExiste.Parameters.Add(
									"@id_period",
									SqlDbType.Char,
									2).Value =
									idPeriodo;

								cmdExiste.Parameters.Add(
									"@c_sequence_per",
									SqlDbType.Char,
									2).Value =
									secuenciaSemana;

								cmdExiste.Parameters.Add(
									"@d_startDate_per",
									SqlDbType.Date).Value =
									fechaInicio.Date;

								cmdExiste.Parameters.Add(
									"@d_endDate_per",
									SqlDbType.Date).Value =
									fechaFin.Date;

								int existe =
									Convert.ToInt32(
										cmdExiste.ExecuteScalar());

								if (existe > 0)
									continue;
							}


							// ==========================================
							// INSERTAR EMPLEADO
							// ==========================================

							using (SqlCommand cmd =
								new SqlCommand(
									"sp_AddEmployeeWeeklyList",
									sql.cnn,
									transaction))
							{
								cmd.CommandType =
									CommandType.StoredProcedure;


								// ======================================
								// PERIODO
								// ======================================

								cmd.Parameters.Add(
									"@id_period",
									SqlDbType.Char,
									2).Value =
									idPeriodo;


								// ======================================
								// SEMANA
								// ======================================

								cmd.Parameters.Add(
									"@c_sequence_per",
									SqlDbType.Char,
									2).Value =
									secuenciaSemana;


								// ======================================
								// FECHAS
								// ======================================

								cmd.Parameters.Add(
									"@d_startDate_per",
									SqlDbType.Date).Value =
									fechaInicio.Date;

								cmd.Parameters.Add(
									"@d_endDate_per",
									SqlDbType.Date).Value =
									fechaFin.Date;


								// ======================================
								// EMPLEADO
								// ======================================

								cmd.Parameters.Add(
									"@id_employee",
									SqlDbType.Char,
									6).Value =
									codigo;


								// ======================================
								// CUADRILLA
								// ======================================

								cmd.Parameters.Add(
									"@id_workGroup",
									SqlDbType.Char,
									3).Value =
									idCuadrilla;


								// ======================================
								// USUARIO
								// ======================================

								cmd.Parameters.Add(
									"@userCreate",
									SqlDbType.VarChar,
									100).Value =
									User.GetUserName();


								cmd.ExecuteNonQuery();
							}
						}

						transaction.Commit();

						MessageBox.Show(
							"Los empleados se guardaron correctamente.",
							"Lista semanal",
							MessageBoxButtons.OK,
							MessageBoxIcon.Information);
					}
					catch
					{
						transaction.Rollback();
						throw;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Error al guardar empleados",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
		public bool ExisteEmpleadoEnCuadrilla(string idEmpleado, string idCuadrilla, string secuenciaSemana, DateTime fechaInicio, DateTime fechaFin)
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				string query = @"
				SELECT COUNT(*)
				FROM dbo.Nom_EmployeeAttendenceList
				WHERE id_employee = @id_employee
				  AND id_workGroup = @id_workGroup
				  AND c_sequence_per = @c_sequence_per
				  AND CAST(d_startDate_per AS DATE) = @d_startDate
				  AND CAST(d_endDate_per AS DATE) = @d_endDate";

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				{
					cmd.Parameters.Add(
						"@id_employee",
						SqlDbType.Char,
						6).Value = idEmpleado;

					cmd.Parameters.Add(
						"@id_workGroup",
						SqlDbType.Char,
						3).Value = idCuadrilla;

					cmd.Parameters.Add(
						"@c_sequence_per",
						SqlDbType.Char,
						2).Value = secuenciaSemana;

					cmd.Parameters.Add(
						"@d_startDate",
						SqlDbType.Date).Value = fechaInicio.Date;

					cmd.Parameters.Add(
						"@d_endDate",
						SqlDbType.Date).Value = fechaFin.Date;

					int cantidad =
						Convert.ToInt32(cmd.ExecuteScalar());

					return cantidad > 0;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al verificar el empleado:\n" + ex.Message,
					"Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);

				return false;
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
		public void ActualizarTotalEmpleados()
		{
			int total = frm.dgvListado.Rows.Count;

			frm.lblNumeroTotal.Text = total.ToString();
		}

		public void MostrarEmpleados()
		{
			int total = frm.dgvListado.Rows.Count;

			if (frm.dgvListado.AllowUserToAddRows)
				total--;

			if (total > 0)
			{
				// Hay empleados → quitar panel
				frm.pnlSinEmpleados.Visible = false;
			}
			else
			{
				// No hay empleados → mostrar panel
				frm.pnlSinEmpleados.Visible = true;
			}
		}
		public bool CopiarEmpleadosSemanaAnterior(
	string idPeriodoAnterior,
	string secuenciaSemanaAnterior,
	DateTime fechaInicioAnterior,
	DateTime fechaFinAnterior,
	string idPeriodoNueva,
	string secuenciaSemanaNueva,
	DateTime fechaInicioNueva,
	DateTime fechaFinNueva)
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(
					"sp_CopyEmployeesFromPreviousWeek",
					sql.cnn))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					// ==========================================
					// SEMANA ANTERIOR
					// ==========================================

					cmd.Parameters.AddWithValue(
						"@id_period_anterior",
						idPeriodoAnterior);

					cmd.Parameters.AddWithValue(
						"@c_sequence_per_anterior",
						secuenciaSemanaAnterior);

					cmd.Parameters.AddWithValue(
						"@d_startDate_anterior",
						fechaInicioAnterior.Date);

					cmd.Parameters.AddWithValue(
						"@d_endDate_anterior",
						fechaFinAnterior.Date);


					// ==========================================
					// SEMANA NUEVA
					// ==========================================

					cmd.Parameters.AddWithValue(
						"@id_period_nueva",
						idPeriodoNueva);

					cmd.Parameters.AddWithValue(
						"@c_sequence_per_nueva",
						secuenciaSemanaNueva);

					cmd.Parameters.AddWithValue(
						"@d_startDate_nueva",
						fechaInicioNueva.Date);

					cmd.Parameters.AddWithValue(
						"@d_endDate_nueva",
						fechaFinNueva.Date);


					// ==========================================
					// USUARIO
					// ==========================================

					cmd.Parameters.AddWithValue(
						"@userCreate",
						User.GetUserName());


					// ==========================================
					// EJECUTAR
					// ==========================================

					int resultado = Convert.ToInt32(
						cmd.ExecuteScalar());

					return resultado == 1;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Error al copiar empleados",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);

				return false;
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
		public List<string> ObtenerCuadrillasSeleccionadas()
		{
			List<string> cuadrillas = new List<string>();

			foreach (DataGridViewRow fila in frm.dgvCuadrilla.Rows)
			{
				if (fila.IsNewRow)
					continue;

				bool seleccionada = Convert.ToBoolean(
					fila.Cells["Imprimir"].Value ?? false
				);

				if (seleccionada)
				{
					// ID = id_workGroup real
					string idCuadrilla =
						fila.Cells["ID"].Value?.ToString();

					if (!string.IsNullOrWhiteSpace(idCuadrilla))
					{
						cuadrillas.Add(idCuadrilla);
					}
				}
			}

			return cuadrillas;
		}
		public DataTable ObtenerEmpleadosCuadrilla(string idCuadrilla, string idSemana)
		{
			SQLControl sql = new SQLControl();
			DataTable dt = new DataTable();

			string query = @"
        SELECT
            A.id_workGroup,
            W.c_order,
            W.v_nameWorkGroup AS Cuadrilla,
            A.id_employee AS Codigo,

            CONCAT(
                E.v_lastNamePat, ' ',
                E.v_lastNameMat, ' ',
                E.v_name
            ) AS Nom_Employee,

            A.c_sequence_per,
            A.d_startDate_per,
            A.d_endDate_per

        FROM dbo.Nom_EmployeeAttendenceList AS A

        INNER JOIN dbo.Nom_Employees AS E
            ON E.id_employee = A.id_employee

        INNER JOIN dbo.Nom_WorkGroup AS W
            ON W.id_workGroup = A.id_workGroup

        WHERE A.id_workGroup = @id_workGroup
          AND A.c_sequence_per = @c_sequence_per

        ORDER BY
            W.c_order,
            E.v_lastNamePat,
            E.v_lastNameMat,
            E.v_name";

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				{
					cmd.CommandType = CommandType.Text;

					cmd.Parameters.AddWithValue(
						"@id_workGroup",
						idCuadrilla);

					cmd.Parameters.AddWithValue(
						"@c_sequence_per",
						idSemana);

					using (SqlDataAdapter da = new SqlDataAdapter(cmd))
					{
						da.Fill(dt);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Error al consultar empleados de la cuadrilla",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
			finally
			{
				sql.CloseConectionWrite();
			}

			return dt;
		}
		public MemoryStream GenerarPdfListasCuadrillas(List<string> cuadrillasSeleccionadas, string idSemana)
		{
			MemoryStream ms = new MemoryStream();

			iText.Kernel.Pdf.PdfWriter writer =
				new iText.Kernel.Pdf.PdfWriter(ms);

			writer.SetCloseStream(false);

			iText.Kernel.Pdf.PdfDocument pdf =
				new iText.Kernel.Pdf.PdfDocument(writer);

			// ==========================================
			// HOJA CARTA HORIZONTAL
			// ==========================================

			pdf.SetDefaultPageSize(
				iText.Kernel.Geom.PageSize.LETTER.Rotate());

			iText.Layout.Document document =
				new iText.Layout.Document(pdf);

			// ==========================================
			// MÁRGENES
			// ==========================================

			document.SetMargins(25, 20, 25, 30);

			bool primeraLista = true;

			foreach (string idCuadrilla in cuadrillasSeleccionadas)
			{
				DataTable dt =
					ObtenerEmpleadosCuadrilla(
						idCuadrilla,
						idSemana);

				if (dt.Rows.Count == 0)
					continue;

				// ==========================================
				// SALTO DE PÁGINA
				// ==========================================

				if (!primeraLista)
				{
					document.Add(
						new iText.Layout.Element.AreaBreak(
							iText.Layout.Properties.AreaBreakType.NEXT_PAGE));
				}

				// ==========================================
				// CREAR CUADRILLA
				// ==========================================

				CrearPaginaAsistenciaCuadrilla(
					document,
					dt);

				primeraLista = false;
			}

			// ==========================================
			// CERRAR DOCUMENTO
			// ==========================================

			document.Close();

			ms.Position = 0;

			return ms;
		}
		private void CrearPaginaAsistenciaCuadrilla(iText.Layout.Document document, DataTable dt)
		{
			// ==========================================
			// COLORES
			// ==========================================

			iText.Kernel.Colors.DeviceRgb colorHeader =
				new iText.Kernel.Colors.DeviceRgb(25, 35, 48);

			iText.Kernel.Colors.DeviceRgb colorBorde =
				new iText.Kernel.Colors.DeviceRgb(90, 90, 90);


			// ==========================================
			// INFORMACIÓN
			// ==========================================

			string cuadrilla =
				dt.Rows[0]["c_order"].ToString()
				+ " - "
				+ dt.Rows[0]["Cuadrilla"].ToString();

			string semana =
				dt.Rows[0]["c_sequence_per"]?.ToString() ?? "";

			string rangoSemana =
				ObtenerRangoSemana(dt);


			// ==========================================
			// TABLA
			// ==========================================

			float[] anchos =
			{
		10,       // CÓDIGO
		23,       // EMPLEADO
		9.5714f,  // VIE
		9.5714f,  // SÁB
		9.5714f,  // DOM
		9.5714f,  // LUN
		9.5714f,  // MAR
		9.5714f,  // MIÉ
		9.5714f   // JUE
	};

			iText.Layout.Element.Table tabla =
				new iText.Layout.Element.Table(
					iText.Layout.Properties.UnitValue
						.CreatePercentArray(anchos))
				.UseAllAvailableWidth();


			// ==========================================
			// ENCABEZADO CUADRILLA + SEMANA
			// ==========================================

			iText.Layout.Element.Cell celdaInfo =
				new iText.Layout.Element.Cell(1, 9)
					.SetBorder(
						iText.Layout.Borders.Border.NO_BORDER)
					.SetPadding(0)
					.SetPaddingBottom(5);


			iText.Layout.Element.Table info =
				new iText.Layout.Element.Table(
					iText.Layout.Properties.UnitValue
						.CreatePercentArray(
							new float[] { 75, 25 }))
				.UseAllAvailableWidth();


			// ==========================================
			// CUADRILLA
			// ==========================================

			info.AddCell(
				new iText.Layout.Element.Cell()
					.SetBorder(
						iText.Layout.Borders.Border.NO_BORDER)
					.SetPadding(0)
					.SetTextAlignment(
						iText.Layout.Properties.TextAlignment.LEFT)
					.Add(
						new iText.Layout.Element.Paragraph(
							"Cuadrilla: " + cuadrilla)
							.SetFontSize(10)
							.SetMargin(0))
			);


			// ==========================================
			// SEMANA
			// ==========================================

			info.AddCell(
				new iText.Layout.Element.Cell()
					.SetBorder(
						iText.Layout.Borders.Border.NO_BORDER)
					.SetPadding(0)
					.SetTextAlignment(
						iText.Layout.Properties.TextAlignment.RIGHT)
					.Add(
						new iText.Layout.Element.Paragraph(
							$"Semana: {semana} | {rangoSemana}")
							.SetFontSize(10)
							.SetMargin(0))
			);

			celdaInfo.Add(info);


			// ==========================================
			// HEADER PARA QUE SE REPITA
			// ==========================================

			tabla.AddHeaderCell(celdaInfo);


			// ==========================================
			// FILA LOTE
			// ==========================================

			// COLUMNA CÓDIGO - VACÍA
			tabla.AddHeaderCell(
				new iText.Layout.Element.Cell()
					.SetMinHeight(18)
					.SetBorder(
						new iText.Layout.Borders.SolidBorder(
							colorBorde,
							0.5f))
			);

			// COLUMNA EMPLEADO - LOTE
			tabla.AddHeaderCell(
				new iText.Layout.Element.Cell()
					.SetTextAlignment(
						iText.Layout.Properties.TextAlignment.LEFT)
					.SetVerticalAlignment(
						iText.Layout.Properties.VerticalAlignment.MIDDLE)
					.SetPadding(4)
					.SetMinHeight(20)
					.SetBorder(
						new iText.Layout.Borders.SolidBorder(
							colorBorde,
							0.5f))
					.Add(
						new iText.Layout.Element.Paragraph("LOTE")
							.SetFontSize(8)
							.SetMargin(0))
			);

			// COLUMNAS DE LOS DÍAS
			for (int i = 0; i < 7; i++)
			{
				tabla.AddHeaderCell(
					new iText.Layout.Element.Cell()
						.SetMinHeight(20)
						.SetBorder(
							new iText.Layout.Borders.SolidBorder(
								colorBorde,
								0.5f))
						.Add(
							new iText.Layout.Element.Paragraph("")
								.SetMargin(0))
				);
			}

			// ==========================================
			// FILA ACTIVIDAD
			// ==========================================

			// COLUMNA CÓDIGO - VACÍA
			tabla.AddHeaderCell(
				new iText.Layout.Element.Cell()
					.SetMinHeight(18)
					.SetBorder(
						new iText.Layout.Borders.SolidBorder(
							colorBorde,
							0.5f))
			);

			// COLUMNA EMPLEADO - ACTIVIDAD
			tabla.AddHeaderCell(
				new iText.Layout.Element.Cell()
					.SetTextAlignment(
						iText.Layout.Properties.TextAlignment.LEFT)
					.SetVerticalAlignment(
						iText.Layout.Properties.VerticalAlignment.MIDDLE)
					.SetPadding(4)
					.SetMinHeight(20)
					.SetBorder(
						new iText.Layout.Borders.SolidBorder(
							colorBorde,
							0.5f))
					.Add(
						new iText.Layout.Element.Paragraph("ACTIVIDAD")
							.SetFontSize(8)
							.SetMargin(0))
			);

			// COLUMNAS DE LOS DÍAS
			for (int i = 0; i < 7; i++)
			{
				tabla.AddHeaderCell(
					new iText.Layout.Element.Cell()
						.SetMinHeight(20)
						.SetBorder(
							new iText.Layout.Borders.SolidBorder(
								colorBorde,
								0.5f))
						.Add(
							new iText.Layout.Element.Paragraph("")
								.SetMargin(0))
				);
			}


			// ==========================================
			// ENCABEZADOS PRINCIPALES
			// ==========================================

			string[] encabezados =
			{
				"CÓDIGO",
				"EMPLEADO",
				"VIE",
				"SÁB",
				"DOM",
				"LUN",
				"MAR",
				"MIÉ",
				"JUE"
			};

			foreach (string encabezado in encabezados)
			{
				iText.Layout.Element.Cell celda =
					new iText.Layout.Element.Cell()
						.SetBackgroundColor(colorHeader)
						.SetFontColor(
							iText.Kernel.Colors.ColorConstants.WHITE)
						.SetTextAlignment(
							iText.Layout.Properties.TextAlignment.CENTER)
						.SetVerticalAlignment(
							iText.Layout.Properties.VerticalAlignment.MIDDLE)
						.SetPadding(5)
						.SetMinHeight(28)
						.SetBorder(
							new iText.Layout.Borders.SolidBorder(
								colorBorde,
								0.5f));

				celda.Add(
					new iText.Layout.Element.Paragraph(
						encabezado)
						.SetFontSize(9)
						.SetMargin(0));

				tabla.AddHeaderCell(celda);
			}


			// ==========================================
			// EMPLEADOS
			// ==========================================

			foreach (DataRow fila in dt.Rows)
			{
				string[] valores =
				{
			fila["Codigo"]?.ToString() ?? "",
			fila["Nom_Employee"]?.ToString() ?? "",
			"", // VIE
			"", // SÁB
			"", // DOM
			"", // LUN
			"", // MAR
			"", // MIÉ
			""  // JUE
		};

				for (int i = 0; i < valores.Length; i++)
				{
					iText.Layout.Element.Cell celda =
						new iText.Layout.Element.Cell()
							.SetPadding(2)
							.SetMinHeight(16)
							.SetBorder(
								new iText.Layout.Borders.SolidBorder(
									colorBorde,
									0.5f))
							.SetVerticalAlignment(
								iText.Layout.Properties.VerticalAlignment.MIDDLE);

					if (i >= 2)
					{
						celda.SetTextAlignment(
							iText.Layout.Properties.TextAlignment.CENTER);
					}
					else
					{
						celda.SetTextAlignment(
							iText.Layout.Properties.TextAlignment.LEFT);
					}

					celda.Add(
						new iText.Layout.Element.Paragraph(
							valores[i])
							.SetFontSize(8)
							.SetMargin(0));

					tabla.AddCell(celda);
				}
			}


			// ==========================================
			// FILAS VACÍAS
			// ==========================================

			for (int fila = 0; fila < 2; fila++)
			{
				for (int i = 0; i < 9; i++)
				{
					iText.Layout.Element.Cell celda =
						new iText.Layout.Element.Cell()
							.SetMinHeight(15)
							.SetPadding(2)
							.SetBorder(
								new iText.Layout.Borders.SolidBorder(
									colorBorde,
									0.5f));

					if (i >= 2)
					{
						celda.SetTextAlignment(
							iText.Layout.Properties.TextAlignment.CENTER);
					}

					celda.Add(
						new iText.Layout.Element.Paragraph(" ")
							.SetFontSize(9)
							.SetMargin(0));

					tabla.AddCell(celda);
				}
			}


			// ==========================================
			// AGREGAR TABLA AL DOCUMENTO
			// ==========================================

			document.Add(tabla);
		}
		private string ObtenerRangoSemana(DataTable dt)
		{
			if (dt == null || dt.Rows.Count == 0)
				return "";

			DateTime fechaInicio;
			DateTime fechaFin;

			if (!DateTime.TryParse(
				dt.Rows[0]["d_startDate_per"]?.ToString(),
				out fechaInicio))
				return "";

			if (!DateTime.TryParse(
				dt.Rows[0]["d_endDate_per"]?.ToString(),
				out fechaFin))
				return "";

			return $"{fechaInicio:dd/MM/yyyy} - {fechaFin:dd/MM/yyyy}";
		}
		public bool ExisteEmpleadosSemana(string secuenciaSemana, DateTime fechaInicio, DateTime fechaFin)
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				string query = @"
            SELECT COUNT(*)
            FROM dbo.Nom_EmployeeAttendenceList
            WHERE c_sequence_per = @secuenciaSemana
              AND d_startDate_per = @fechaInicio
              AND d_endDate_per = @fechaFin ";

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				{
					cmd.Parameters.AddWithValue(
						"@secuenciaSemana",
						secuenciaSemana);

					cmd.Parameters.AddWithValue(
						"@fechaInicio",
						fechaInicio.Date);

					cmd.Parameters.AddWithValue(
						"@fechaFin",
						fechaFin.Date);

					int cantidad = Convert.ToInt32(
						cmd.ExecuteScalar());

					return cantidad > 0;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Error al verificar semana",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);

				return false;
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}

		public void btnCopiarDatosDeLaSemanaAnterior()
		{
			if (frm.cboSemana.SelectedIndex < 0)
			{
				MessageBox.Show(
					"Seleccione una semana.",
					"Semana",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);

				return;
			}

			// ==========================================
			// OBTENER SEMANA SELECCIONADA
			// ==========================================

			DataRowView semanaSeleccionada =
				frm.cboSemana.SelectedItem as DataRowView;

			if (semanaSeleccionada == null)
			{
				MessageBox.Show(
					"No se pudo obtener la semana seleccionada.",
					"Semana",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning);

				return;
			}

			string idPeriodo =
				semanaSeleccionada["id_period"]?.ToString().Trim();

			string secuenciaSemana =
				semanaSeleccionada["c_sequence_per"]?.ToString().Trim();

			DateTime fechaInicio =
				Convert.ToDateTime(
					semanaSeleccionada["d_startDate_per"]).Date;

			DateTime fechaFin =
				Convert.ToDateTime(
					semanaSeleccionada["d_endDate_per"]).Date;


			if (string.IsNullOrWhiteSpace(idPeriodo))
			{
				MessageBox.Show(
					"La semana seleccionada no tiene un ID de período.",
					"Semana",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning);

				return;
			}


			// ==========================================
			// VARIABLES SEMANA ANTERIOR
			// ==========================================

			string idPeriodoAnterior = "";
			string secuenciaSemanaAnterior = "";

			DateTime fechaInicioAnterior;
			DateTime fechaFinAnterior;


			// ==========================================
			// SI ES SEMANA 01, BUSCAR PERIODO ANTERIOR
			// ==========================================

			if (Convert.ToInt32(secuenciaSemana) == 1)
			{
				SQLControl sql = new SQLControl();

				try
				{
					sql.OpenConectionWrite();

					// ==========================================
					// OBTENER PERIODO ANTERIOR
					// ==========================================

					string queryPeriodo = @"
                SELECT TOP 1
                    c_codigo_tem
                FROM dbo.Nom_AgriculturalCycle
                WHERE TRY_CONVERT(INT, c_codigo_tem)
                      < TRY_CONVERT(INT, @idPeriodo)
                ORDER BY TRY_CONVERT(INT, c_codigo_tem) DESC;";

					using (SqlCommand cmd =
						new SqlCommand(queryPeriodo, sql.cnn))
					{
						cmd.Parameters.AddWithValue(
							"@idPeriodo",
							idPeriodo);

						object resultado = cmd.ExecuteScalar();

						if (resultado == null ||
							resultado == DBNull.Value)
						{
							MessageBox.Show(
								"No se encontró un período anterior.",
								"Semana",
								MessageBoxButtons.OK,
								MessageBoxIcon.Information);

							return;
						}

						idPeriodoAnterior =
							resultado.ToString().Trim();
					}


					// ==========================================
					// OBTENER ULTIMA SEMANA DEL PERIODO ANTERIOR
					// ==========================================

					string querySemana = @"
                SELECT TOP 1
                    id_period,
                    c_sequence_per,
                    d_startDate_per,
                    d_endDate_per
                FROM dbo.Payroll_AttendancePeriod
                WHERE id_period = @idPeriodoAnterior
                ORDER BY
                    TRY_CONVERT(INT, c_sequence_per) DESC,
                    d_startDate_per DESC;";

					using (SqlCommand cmd =
						new SqlCommand(querySemana, sql.cnn))
					{
						cmd.Parameters.AddWithValue(
							"@idPeriodoAnterior",
							idPeriodoAnterior);

						using (SqlDataReader reader =
							cmd.ExecuteReader())
						{
							if (!reader.Read())
							{
								MessageBox.Show(
									"No se encontraron semanas registradas " +
									"en el período anterior.",
									"Semana",
									MessageBoxButtons.OK,
									MessageBoxIcon.Warning);

								return;
							}

							idPeriodoAnterior =
								reader["id_period"].ToString().Trim();

							secuenciaSemanaAnterior =
								reader["c_sequence_per"].ToString().Trim();

							fechaInicioAnterior =
								Convert.ToDateTime(
									reader["d_startDate_per"]).Date;

							fechaFinAnterior =
								Convert.ToDateTime(
									reader["d_endDate_per"]).Date;
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(
						"Error al obtener la última semana del período anterior:\n\n" +
						ex.Message,
						"Semana",
						MessageBoxButtons.OK,
						MessageBoxIcon.Error);

					return;
				}
				finally
				{
					sql.CloseConectionWrite();
				}
			}
			else
			{
				// ==========================================
				// SEMANAS NORMALES DEL MISMO PERIODO
				// ==========================================

				int indiceSemanaAnterior =
					frm.cboSemana.SelectedIndex + 1;

				if (indiceSemanaAnterior >= frm.cboSemana.Items.Count)
				{
					MessageBox.Show(
						"No existe una semana anterior.",
						"Semana",
						MessageBoxButtons.OK,
						MessageBoxIcon.Information);

					return;
				}

				DataRowView semanaAnterior =
					frm.cboSemana.Items[indiceSemanaAnterior]
					as DataRowView;

				if (semanaAnterior == null)
				{
					MessageBox.Show(
						"No se pudo obtener la semana anterior.",
						"Semana",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning);

					return;
				}

				idPeriodoAnterior =
					semanaAnterior["id_period"].ToString().Trim();

				secuenciaSemanaAnterior =
					semanaAnterior["c_sequence_per"].ToString().Trim();

				fechaInicioAnterior =
					Convert.ToDateTime(
						semanaAnterior["d_startDate_per"]).Date;

				fechaFinAnterior =
					Convert.ToDateTime(
						semanaAnterior["d_endDate_per"]).Date;
			}


			// ==========================================
			// VERIFICAR DATOS DE LA SEMANA ACTUAL
			// ==========================================

			bool existeDatos = ExisteEmpleadosSemana(
				secuenciaSemana,
				fechaInicio,
				fechaFin);


			// ==========================================
			// CONFIRMAR ACTUALIZACION
			// ==========================================

			if (existeDatos)
			{
				DialogResult resultado = MessageBox.Show(
					"La semana seleccionada ya tiene empleados registrados.\n\n" +
					"¿Está seguro de volver a realizar la acción?\n\n" +
					"Se copiarán nuevamente TODOS los empleados de la semana anterior " +
					"y se perderán los cambios realizados en la semana actual.",
					"Actualizar semana",
					MessageBoxButtons.YesNo,
					MessageBoxIcon.Warning,
					MessageBoxDefaultButton.Button2);

				if (resultado != DialogResult.Yes)
					return;
			}


			// ==========================================
			// COPIAR SEMANA ANTERIOR → SEMANA ACTUAL
			// ==========================================

			bool copiado = CopiarEmpleadosSemanaAnterior(
				idPeriodoAnterior,
				secuenciaSemanaAnterior,
				fechaInicioAnterior,
				fechaFinAnterior,
				idPeriodo,
				secuenciaSemana,
				fechaInicio,
				fechaFin);


			// ==========================================
			// RESULTADO
			// ==========================================

			if (copiado)
			{
				MessageBox.Show(
					$"Los empleados de la semana {secuenciaSemanaAnterior} " +
					$"del período {idPeriodoAnterior} fueron copiados " +
					$"correctamente a la semana {secuenciaSemana} " +
					$"del período {idPeriodo}.",
					"Actualizar semana",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);


				// ==========================================
				// RECARGAR EMPLEADOS
				// ==========================================

				if (frm.dgvCuadrilla.CurrentRow != null)
				{
					string idCuadrilla =
						frm.dgvCuadrilla.CurrentRow
						.Cells["Codigo"]
						.Value?
						.ToString()
						.Trim();

					if (!string.IsNullOrWhiteSpace(idCuadrilla))
					{
						CargarEmpleadosCuadrilla(
							idCuadrilla,
							secuenciaSemana,
							fechaInicio,
							fechaFin);

						ActualizarTotalEmpleados();
						MostrarEmpleados();
					}
				}
			}
		}


		public bool ActualizarActividadEmpleadoSemana(
			string idPeriodo,
			string secuenciaSemana,
			DateTime fechaInicio,
			DateTime fechaFin,
			DateTime fechaInicioAnterior,
			DateTime fechaFinAnterior)
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(
					"sp_UpdateEmployeeActivityFromWeekly",
					sql.cnn))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					cmd.Parameters.Add("@id_period", SqlDbType.Char, 2)
						.Value = idPeriodo;

					cmd.Parameters.Add("@c_sequence_per", SqlDbType.Char, 2)
						.Value = secuenciaSemana;

					cmd.Parameters.Add("@d_startDate_per", SqlDbType.Date)
						.Value = fechaInicio.Date;

					cmd.Parameters.Add("@d_endDate_per", SqlDbType.Date)
						.Value = fechaFin.Date;

					cmd.Parameters.Add("@d_startDate_anterior", SqlDbType.Date)
						.Value = fechaInicioAnterior.Date;

					cmd.Parameters.Add("@d_endDate_anterior", SqlDbType.Date)
						.Value = fechaFinAnterior.Date;

					cmd.ExecuteNonQuery();

					return true;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Actualizar actividad",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);

				return false;
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}


		public void ActividadEmpleadoSemana()
		{
			if (frm.cboSemana.SelectedIndex < 0)
			{
				MessageBox.Show(
					"Seleccione una semana.",
					"Semana",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);

				return;
			}

			// ==========================================
			// OBTENER SEMANA ACTUAL
			// ==========================================

			DataRowView semanaActual =
				frm.cboSemana.SelectedItem as DataRowView;

			if (semanaActual == null)
				return;

			string idPeriodo =
				semanaActual["id_period"].ToString().Trim();

			string secuenciaSemana =
				semanaActual["c_sequence_per"].ToString().Trim();

			DateTime fechaInicio =
				Convert.ToDateTime(
					semanaActual["d_startDate_per"]).Date;

			DateTime fechaFin =
				Convert.ToDateTime(
					semanaActual["d_endDate_per"]).Date;


			// ==========================================
			// OBTENER SEMANA ANTERIOR
			// ==========================================

			string idPeriodoAnterior = "";
			string secuenciaSemanaAnterior = "";

			DateTime fechaInicioAnterior;
			DateTime fechaFinAnterior;


			if (Convert.ToInt32(secuenciaSemana) == 1)
			{
				// ==========================================
				// BUSCAR ÚLTIMA SEMANA DEL PERIODO ANTERIOR
				// ==========================================

				SQLControl sql = new SQLControl();

				try
				{
					sql.OpenConectionWrite();

					// Obtener periodo anterior
					string queryPeriodo = @"
                SELECT TOP 1 c_codigo_tem
                FROM dbo.Nom_AgriculturalCycle
                WHERE TRY_CONVERT(INT, c_codigo_tem)
                    < TRY_CONVERT(INT, @idPeriodo)
                ORDER BY TRY_CONVERT(INT, c_codigo_tem) DESC;";

					using (SqlCommand cmd =
						new SqlCommand(queryPeriodo, sql.cnn))
					{
						cmd.Parameters.AddWithValue(
							"@idPeriodo", idPeriodo);

						object resultado = cmd.ExecuteScalar();

						if (resultado == null ||
							resultado == DBNull.Value)
						{
							MessageBox.Show(
								"No existe un período anterior.",
								"Semana",
								MessageBoxButtons.OK,
								MessageBoxIcon.Information);

							return;
						}

						idPeriodoAnterior = resultado.ToString().Trim();
					}

					// Obtener última semana del periodo anterior
					string querySemana = @"
                SELECT TOP 1
                    id_period,
                    c_sequence_per,
                    d_startDate_per,
                    d_endDate_per
                FROM dbo.Payroll_AttendancePeriod
                WHERE id_period = @idPeriodoAnterior
                ORDER BY
                    TRY_CONVERT(INT, c_sequence_per) DESC,
                    d_startDate_per DESC;";

					using (SqlCommand cmd =
						new SqlCommand(querySemana, sql.cnn))
					{
						cmd.Parameters.AddWithValue(
							"@idPeriodoAnterior",
							idPeriodoAnterior);

						using (SqlDataReader reader = cmd.ExecuteReader())
						{
							if (!reader.Read())
							{
								MessageBox.Show(
									"No se encontró la última semana del período anterior.",
									"Semana",
									MessageBoxButtons.OK,
									MessageBoxIcon.Warning);

								return;
							}

							idPeriodoAnterior =
								reader["id_period"].ToString().Trim();

							secuenciaSemanaAnterior =
								reader["c_sequence_per"].ToString().Trim();

							fechaInicioAnterior =
								Convert.ToDateTime(
									reader["d_startDate_per"]).Date;

							fechaFinAnterior =
								Convert.ToDateTime(
									reader["d_endDate_per"]).Date;
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(
						ex.Message,
						"Obtener semana anterior",
						MessageBoxButtons.OK,
						MessageBoxIcon.Error);

					return;
				}
				finally
				{
					sql.CloseConectionWrite();
				}
			}
			else
			{
				// ==========================================
				// SEMANA ANTERIOR DEL MISMO PERIODO
				// ==========================================

				int indiceSemanaAnterior =
					frm.cboSemana.SelectedIndex + 1;

				if (indiceSemanaAnterior >= frm.cboSemana.Items.Count)
				{
					MessageBox.Show(
						"No existe una semana anterior.",
						"Semana",
						MessageBoxButtons.OK,
						MessageBoxIcon.Information);

					return;
				}

				DataRowView semanaAnterior =
					frm.cboSemana.Items[indiceSemanaAnterior]
					as DataRowView;

				if (semanaAnterior == null)
					return;

				idPeriodoAnterior =
					semanaAnterior["id_period"].ToString().Trim();

				secuenciaSemanaAnterior =
					semanaAnterior["c_sequence_per"].ToString().Trim();

				fechaInicioAnterior =
					Convert.ToDateTime(
						semanaAnterior["d_startDate_per"]).Date;

				fechaFinAnterior =
					Convert.ToDateTime(
						semanaAnterior["d_endDate_per"]).Date;
			}


			// ==========================================
			// ACTUALIZAR ACTIVIDADES
			// ==========================================

			bool actualizado = ActualizarActividadEmpleadoSemana(
				idPeriodo,
				secuenciaSemana,
				fechaInicio,
				fechaFin,
				fechaInicioAnterior,
				fechaFinAnterior);


			// ==========================================
			// RESULTADO
			// ==========================================

			if (actualizado)
			{
				MessageBox.Show(
					$"Las actividades se actualizaron correctamente.\n\n" +
					$"Semana origen: {secuenciaSemanaAnterior} - " +
					$"Período {idPeriodoAnterior}\n" +
					$"Semana destino: {secuenciaSemana} - " +
					$"Período {idPeriodo}",
					"Actualizar actividad",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);
			}
			else
			{
				MessageBox.Show(
					"No se pudieron actualizar las actividades de los empleados.",
					"Actualizar actividad",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning);
			}
		}

		public void EstiloDgvCuadrilla()
		{
			DataGridView dgv = frm.dgvCuadrilla;

			// =====================================================
			// CONFIGURACIÓN GENERAL
			// =====================================================

			dgv.BackgroundColor = Color.White;
			dgv.BorderStyle = BorderStyle.None;
			dgv.CellBorderStyle =
				DataGridViewCellBorderStyle.SingleHorizontal;

			dgv.GridColor =
				Color.FromArgb(225, 228, 235);

			dgv.EnableHeadersVisualStyles = false;

			dgv.AllowUserToAddRows = false;
			dgv.AllowUserToDeleteRows = false;
			dgv.AllowUserToResizeRows = false;
			dgv.AllowUserToResizeColumns = false;

			// Permitir edición para el CheckBox
			dgv.ReadOnly = false;

			dgv.RowHeadersVisible = false;

			dgv.SelectionMode =
				DataGridViewSelectionMode.FullRowSelect;

			dgv.MultiSelect = false;

			dgv.EditMode =
				DataGridViewEditMode.EditOnEnter;

			// =====================================================
			// ENCABEZADO
			// =====================================================

			dgv.ColumnHeadersDefaultCellStyle.BackColor =
				Color.FromArgb(42, 67, 128);

			dgv.ColumnHeadersDefaultCellStyle.ForeColor =
				Color.White;

			dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor =
				Color.FromArgb(42, 67, 128);

			dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor =
				Color.White;

			dgv.ColumnHeadersDefaultCellStyle.Font =
				new Font("Segoe UI", 8F, FontStyle.Bold);

			dgv.ColumnHeadersDefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			dgv.ColumnHeadersHeight = 26;

			// =====================================================
			// FILAS
			// =====================================================

			dgv.DefaultCellStyle.Font =
				new Font("Segoe UI", 12F);

			dgv.DefaultCellStyle.Padding =
				new Padding(1, 0, 1, 0);

			dgv.DefaultCellStyle.SelectionBackColor =
				Color.FromArgb(220, 229, 250);

			dgv.DefaultCellStyle.SelectionForeColor =
				Color.FromArgb(30, 45, 80);

			dgv.RowTemplate.Height = 20;

			dgv.AlternatingRowsDefaultCellStyle.BackColor =
				Color.FromArgb(247, 249, 253);

			dgv.AutoSizeColumnsMode =
				DataGridViewAutoSizeColumnsMode.Fill;

			// =====================================================
			// ID - OCULTO
			// =====================================================

			if (dgv.Columns.Contains("ID"))
			{
				dgv.Columns["ID"].Visible = false;
				dgv.Columns["ID"].ReadOnly = true;
			}

			// =====================================================
			// CHECKBOX
			// =====================================================

			if (dgv.Columns.Contains("Imprimir"))
			{
				dgv.Columns["Imprimir"].ReadOnly = false;

				dgv.Columns["Imprimir"].FillWeight = 35;

				dgv.Columns["Imprimir"].DefaultCellStyle.Alignment =
					DataGridViewContentAlignment.MiddleCenter;
			}

			// =====================================================
			// CÓDIGO
			// =====================================================

			if (dgv.Columns.Contains("Codigo"))
			{
				dgv.Columns["Codigo"].ReadOnly = true;

				dgv.Columns["Codigo"].FillWeight = 35;

				dgv.Columns["Codigo"].DefaultCellStyle.Alignment =
					DataGridViewContentAlignment.MiddleCenter;
			}

			// =====================================================
			// CUADRILLA
			// =====================================================

			if (dgv.Columns.Contains("Cuadrilla"))
			{
				dgv.Columns["Cuadrilla"].ReadOnly = true;

				dgv.Columns["Cuadrilla"].FillWeight = 75;

				dgv.Columns["Cuadrilla"].DefaultCellStyle.Alignment =
					DataGridViewContentAlignment.MiddleLeft;
			}
		}
		public void EstiloDgvListado()
		{
			DataGridView dgv = frm.dgvListado;

			// GENERAL

			dgv.BackgroundColor = Color.White;

			dgv.BorderStyle =
				BorderStyle.None;

			dgv.CellBorderStyle =
				DataGridViewCellBorderStyle.SingleHorizontal;

			dgv.GridColor =
				Color.FromArgb(225, 228, 235);

			dgv.EnableHeadersVisualStyles = false;

			dgv.AllowUserToAddRows = false;
			dgv.AllowUserToResizeRows = false;
			dgv.AllowUserToResizeColumns = false;

			dgv.ReadOnly = true;


			// SELECCIÓN

			dgv.SelectionMode =
				DataGridViewSelectionMode.FullRowSelect;

			dgv.MultiSelect = true;

			dgv.AllowUserToAddRows = false;


			// ENCABEZADO

			dgv.ColumnHeadersDefaultCellStyle.BackColor =
				Color.FromArgb(42, 67, 128);

			dgv.ColumnHeadersDefaultCellStyle.ForeColor =
				Color.White;

			dgv.ColumnHeadersDefaultCellStyle.Font =
				new Font(
					"Segoe UI",
					9F,
					FontStyle.Bold);

			dgv.ColumnHeadersDefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			dgv.ColumnHeadersHeight = 36;

			dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor =
				Color.FromArgb(42, 67, 128);

			dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor =
				Color.White;


			// FILAS

			dgv.DefaultCellStyle.Font =
				new Font("Segoe UI", 9F);

			dgv.DefaultCellStyle.ForeColor =
				Color.FromArgb(45, 45, 55);

			dgv.DefaultCellStyle.BackColor =
				Color.White;


			// SELECCIÓN

			dgv.DefaultCellStyle.SelectionBackColor =
				Color.FromArgb(220, 229, 250);

			dgv.DefaultCellStyle.SelectionForeColor =
				Color.FromArgb(30, 45, 80);

			dgv.DefaultCellStyle.Padding =
				new Padding(6, 0, 6, 0);

			dgv.RowTemplate.Height = 32;


			// ALTERNADAS

			dgv.AlternatingRowsDefaultCellStyle.BackColor =
				Color.FromArgb(247, 249, 253);

			// COLUMNAS

			dgv.AutoSizeColumnsMode =
				DataGridViewAutoSizeColumnsMode.Fill;

			dgv.Columns["Codigo"].FillWeight = 15;

			dgv.Columns["Nombre"].FillWeight = 50;

			dgv.Columns["LugarPago"].FillWeight = 35;

			// ALINEACIÓN

			dgv.Columns["Codigo"].DefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			dgv.Columns["Nombre"].DefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleLeft;

			dgv.Columns["LugarPago"].DefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleLeft;
		}
		public DataTable imprimirporAactividad(string idCuadrilla, string idSemana)
		{
			SQLControl sql = new SQLControl();
			DataTable dt = new DataTable();

			string query = @"
				SELECT
				A.id_workGroup,
				W.c_order,
				W.v_nameWorkGroup AS Cuadrilla,

				A.id_employee AS Codigo,

				CONCAT(
					E.v_lastNamePat, ' ',
					E.v_lastNameMat, ' ',
					E.v_name
				) AS Nom_Employee,

				X.Dia,

				DATEADD(
					DAY,
					X.NumDia,
					A.d_startDate_per
				) AS Fecha,

				TAB.v_descripcion_tab AS Actividad

			FROM dbo.Nom_EmployeeAttendenceList AS A

			INNER JOIN dbo.Nom_Employees AS E
				ON E.id_employee = A.id_employee

			INNER JOIN dbo.Nom_WorkGroup AS W
				ON W.id_workGroup = A.id_workGroup

			CROSS APPLY
			(
				VALUES
					('VIE', 0),
					('SÁB', 1),
					('DOM', 2),
					('LUN', 3),
					('MAR', 4),
					('MIÉ', 5),
					('JUE', 6)

			) AS X(Dia, NumDia)

			LEFT JOIN dbo.Nom_Tabulador AS TAB
				ON TAB.c_codigo_tab = A.id_activity

			WHERE A.id_workGroup = @id_workGroup
			  AND A.c_sequence_per = @c_sequence_per

			ORDER BY
				W.c_order,
				E.v_lastNamePat,
				E.v_lastNameMat,
				E.v_name,
				X.NumDia;
				";

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd =
					new SqlCommand(query, sql.cnn))
				{
					cmd.Parameters.AddWithValue(
						"@id_workGroup",
						idCuadrilla);

					cmd.Parameters.AddWithValue(
						"@c_sequence_per",
						idSemana);

					using (SqlDataAdapter da =
						new SqlDataAdapter(cmd))
					{
						da.Fill(dt);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Error al consultar empleados",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
			finally
			{
				sql.CloseConectionWrite();
			}

			return dt;
		}
		public MemoryStream PdfListasCuadrillas(
		List<string> cuadrillasSeleccionadas,
		string idSemana,
		bool horizontal)
		{
			MemoryStream ms = new MemoryStream();

			iText.Kernel.Pdf.PdfWriter writer =
				new iText.Kernel.Pdf.PdfWriter(ms);

			writer.SetCloseStream(false);

			iText.Kernel.Pdf.PdfDocument pdf =
				new iText.Kernel.Pdf.PdfDocument(writer);


			// ==========================================
			// TAMAÑO DE HOJA
			// ==========================================

			if (horizontal)
			{
				pdf.SetDefaultPageSize(
					iText.Kernel.Geom.PageSize.LETTER.Rotate());
			}
			else
			{
				pdf.SetDefaultPageSize(
					iText.Kernel.Geom.PageSize.LETTER);
			}


			iText.Layout.Document document =
				new iText.Layout.Document(pdf);


			// ==========================================
			// MÁRGENES
			// ==========================================

			document.SetMargins(25, 20, 25, 20);


			string[] dias =
			{
		"VIE",
		"SÁB",
		"DOM",
		"LUN",
		"MAR",
		"MIÉ",
		"JUE"
	};


			bool primeraPagina = true;


			foreach (string idCuadrilla in cuadrillasSeleccionadas)
			{
				DataTable dt =
					imprimirporAactividad(
						idCuadrilla,
						idSemana);

				if (dt.Rows.Count == 0)
					continue;


				foreach (string dia in dias)
				{
					DataRow[] filas =
						dt.Select(
							"Dia = '" +
							dia.Replace("'", "''") +
							"'");

					if (filas.Length == 0)
						continue;


					DataTable dtDia =
						dt.Clone();

					foreach (DataRow fila in filas)
					{
						dtDia.ImportRow(fila);
					}


					if (!primeraPagina)
					{
						document.Add(
							new iText.Layout.Element.AreaBreak(
								iText.Layout.Properties.AreaBreakType
									.NEXT_PAGE));
					}


					CrearPaginaListaPorDia(
						document,
						dtDia,
						dia,
						idSemana,
						horizontal);


					primeraPagina = false;
				}
			}


			document.Close();

			ms.Position = 0;

			return ms;
		}
		private void CrearPaginaListaPorDia(
	iText.Layout.Document document,
	DataTable dt,
	string dia,
	string idSemana,
	bool horizontal)
		{
			// ==========================================
			// COLORES
			// ==========================================

			iText.Kernel.Colors.DeviceRgb colorHeader =
				new iText.Kernel.Colors.DeviceRgb(25, 35, 48);

			iText.Kernel.Colors.DeviceRgb colorBorde =
				new iText.Kernel.Colors.DeviceRgb(90, 90, 90);


			// ==========================================
			// INFORMACIÓN
			// ==========================================

			string cuadrilla =
				dt.Rows[0]["c_order"].ToString()
				+ " - "
				+ dt.Rows[0]["Cuadrilla"].ToString();


			DateTime fecha =
				Convert.ToDateTime(dt.Rows[0]["Fecha"]);

			string fechaTexto =
				dia + " " + fecha.ToString("dd/MM/yyyy");


			// ==========================================
			// ENCABEZADO
			// ==========================================

			iText.Layout.Element.Table info =
				new iText.Layout.Element.Table(
					iText.Layout.Properties.UnitValue
						.CreatePercentArray(
							new float[] { 1, 1, 1 }))
				.UseAllAvailableWidth();


			info.AddCell(
				new iText.Layout.Element.Cell()
					.SetBorder(
						iText.Layout.Borders.Border.NO_BORDER)
					.Add(
						new iText.Layout.Element.Paragraph(
							"Cuadrilla: " + cuadrilla)
							.SetFontSize(10)));


			info.AddCell(
				new iText.Layout.Element.Cell()
					.SetBorder(
						iText.Layout.Borders.Border.NO_BORDER)
					.SetTextAlignment(
						iText.Layout.Properties.TextAlignment.CENTER)
					.Add(
						new iText.Layout.Element.Paragraph(
							"Día: " + fechaTexto)
							.SetFontSize(10)));


			info.AddCell(
				new iText.Layout.Element.Cell()
					.SetBorder(
						iText.Layout.Borders.Border.NO_BORDER)
					.SetTextAlignment(
						iText.Layout.Properties.TextAlignment.RIGHT)
					.Add(
						new iText.Layout.Element.Paragraph(
							"Semana: " + idSemana)
							.SetFontSize(10)));


			document.Add(info);


			document.Add(
				new iText.Layout.Element.Paragraph(" ")
					.SetFontSize(3));


			// ==========================================
			// ANCHOS SEGÚN ORIENTACIÓN
			// ==========================================

			float[] anchos;

			if (horizontal)
			{
				// CARTA HORIZONTAL
				anchos = new float[]
				{
			10, // CÓDIGO
            25, // EMPLEADO
            20, // ACTIVIDAD
            10, // HORAS
            10, // TURNO
            15, // LOTE
            10  // SUELDO
				};
			}
			else
			{
				// CARTA VERTICAL
				anchos = new float[]
				{
			12, // CÓDIGO
            30, // EMPLEADO
            20, // ACTIVIDAD
            8,  // HORAS
            8,  // TURNO
            12, // LOTE
            10  // SUELDO
				};
			}


			// ==========================================
			// TABLA
			// ==========================================

			iText.Layout.Element.Table tabla =
				new iText.Layout.Element.Table(
					iText.Layout.Properties.UnitValue
						.CreatePercentArray(anchos))
				.UseAllAvailableWidth();


			// ==========================================
			// ENCABEZADOS
			// ==========================================

			string[] encabezados =
			{
		"CÓDIGO",
		"EMPLEADO",
		"ACTIVIDAD",
		"HORAS",
		"TURNO",
		"LOTE",
		"SUELDO"
	};


			foreach (string encabezado in encabezados)
			{
				iText.Layout.Element.Cell celda =
					new iText.Layout.Element.Cell()
						.SetBackgroundColor(colorHeader)
						.SetFontColor(
							iText.Kernel.Colors.ColorConstants.WHITE)
						.SetTextAlignment(
							iText.Layout.Properties.TextAlignment.CENTER)
						.SetVerticalAlignment(
							iText.Layout.Properties.VerticalAlignment.MIDDLE)
						.SetPadding(5)
						.SetMinHeight(28)
						.SetBorder(
							new iText.Layout.Borders.SolidBorder(
								colorBorde,
								0.5f));

				celda.Add(
					new iText.Layout.Element.Paragraph(
						encabezado)
						.SetFontSize(8));

				tabla.AddHeaderCell(celda);
			}


			// ==========================================
			// EMPLEADOS
			// ==========================================

			foreach (DataRow fila in dt.Rows)
			{
				string codigo =
					fila["Codigo"]?.ToString() ?? "";

				string empleado =
					fila["Nom_Employee"]?.ToString() ?? "";

				string actividad =
					fila["Actividad"]?.ToString() ?? "";

				string[] valores =
				{
		codigo,
		empleado,
		actividad,
		"",
		"",
		"",
		""
	};

				for (int i = 0; i < valores.Length; i++)
				{
					iText.Layout.Element.Cell celda =
						new iText.Layout.Element.Cell()
							.SetPaddingTop(1)
							.SetPaddingBottom(1)
							.SetPaddingLeft(2)
							.SetPaddingRight(2)
							.SetMinHeight(18)
							.SetVerticalAlignment(
								iText.Layout.Properties.VerticalAlignment.MIDDLE)
							.SetBorder(
								new iText.Layout.Borders.SolidBorder(
									colorBorde,
									0.5f));

					if (i == 0 || i >= 3)
					{
						celda.SetTextAlignment(
							iText.Layout.Properties.TextAlignment.CENTER);
					}
					else
					{
						celda.SetTextAlignment(
							iText.Layout.Properties.TextAlignment.LEFT);
					}

					celda.Add(
						new iText.Layout.Element.Paragraph(
							valores[i])
							.SetFontSize(8)
							.SetMargin(0));

					tabla.AddCell(celda);
				}
			}


			// ==========================================
			// FILAS VACÍAS
			// ==========================================

			for (int fila = 0; fila < 2; fila++)
			{
				for (int i = 0; i < 7; i++)
				{
					iText.Layout.Element.Cell celda =
						new iText.Layout.Element.Cell()
							.SetMinHeight(18)
							.SetPaddingTop(1)
							.SetPaddingBottom(1)
							.SetPaddingLeft(2)
							.SetPaddingRight(2)
							.SetVerticalAlignment(
								iText.Layout.Properties.VerticalAlignment.MIDDLE)
							.SetBorder(
								new iText.Layout.Borders.SolidBorder(
									colorBorde,
									0.5f));

					celda.Add(
						new iText.Layout.Element.Paragraph(" ")
							.SetFontSize(8)
							.SetMargin(0));

					tabla.AddCell(celda);
				}
			}

			document.Add(tabla);
		}
		public MemoryStream GenerarPdfListasCuadrillas(List<string> cuadrillasSeleccionadas,string idSemana,bool horizontal)
		{
			MemoryStream ms = new MemoryStream();

			iText.Kernel.Pdf.PdfWriter writer =
				new iText.Kernel.Pdf.PdfWriter(ms);

			writer.SetCloseStream(false);

			iText.Kernel.Pdf.PdfDocument pdf =
				new iText.Kernel.Pdf.PdfDocument(writer);

			// ==========================================
			// ORIENTACIÓN
			// ==========================================

			if (horizontal)
			{
				pdf.SetDefaultPageSize(
					iText.Kernel.Geom.PageSize.LETTER.Rotate());
			}
			else
			{
				pdf.SetDefaultPageSize(
					iText.Kernel.Geom.PageSize.LETTER);
			}

			iText.Layout.Document document =
				new iText.Layout.Document(pdf);

			document.SetMargins(25, 20, 25, 20);


			// ==========================================
			// CUADRILLAS
			// ==========================================

			foreach (string idCuadrilla in cuadrillasSeleccionadas)
			{
				DataTable dt =
					ObtenerEmpleadosCuadrilla(
						idCuadrilla,
						idSemana);

				if (dt.Rows.Count == 0)
					continue;


				// ==========================================
				// AGREGAR CUADRILLA
				// SIN SALTO DE PÁGINA
				// ==========================================

				CrearPaginaAsistenciaCuadrilla(
					document,
					dt,
					horizontal);
			}


			// ==========================================
			// CERRAR DOCUMENTO
			// ==========================================

			document.Close();

			ms.Position = 0;

			return ms;
		}
		public MemoryStream GenerarPdfListas(
	List<string> cuadrillasSeleccionadas,
	string idSemana,
	bool horizontal)
		{
			MemoryStream ms = new MemoryStream();

			iText.Kernel.Pdf.PdfWriter writer =
				new iText.Kernel.Pdf.PdfWriter(ms);

			writer.SetCloseStream(false);

			iText.Kernel.Pdf.PdfDocument pdf =
				new iText.Kernel.Pdf.PdfDocument(writer);

			// ==========================================
			// ORIENTACIÓN
			// ==========================================

			if (horizontal)
			{
				pdf.SetDefaultPageSize(
					iText.Kernel.Geom.PageSize.LETTER.Rotate());
			}
			else
			{
				pdf.SetDefaultPageSize(
					iText.Kernel.Geom.PageSize.LETTER);
			}

			iText.Layout.Document document =
				new iText.Layout.Document(pdf);

			document.SetMargins(25, 20, 25, 20);


			// ==========================================
			// CONTROL DE PRIMERA CUADRILLA
			// ==========================================

			bool primeraCuadrilla = true;


			// ==========================================
			// CUADRILLAS
			// ==========================================

			foreach (string idCuadrilla in cuadrillasSeleccionadas)
			{
				DataTable dt =
					ObtenerEmpleadosCuadrilla(
						idCuadrilla,
						idSemana);

				if (dt.Rows.Count == 0)
					continue;


				// ==========================================
				// SALTO DE PÁGINA
				// ANTES DE CADA CUADRILLA EXCEPTO LA PRIMERA
				// ==========================================

				if (!primeraCuadrilla)
				{
					document.Add(
						new iText.Layout.Element.AreaBreak(
							iText.Layout.Properties.AreaBreakType.NEXT_PAGE));
				}


				// ==========================================
				// AGREGAR CUADRILLA
				// ==========================================

				CrearPaginaAsistenciaCuadrilla(
					document,
					dt,
					horizontal);


				primeraCuadrilla = false;
			}


			// ==========================================
			// CERRAR DOCUMENTO
			// ==========================================

			document.Close();

			ms.Position = 0;

			return ms;
		}
		private void CrearPaginaAsistenciaCuadrilla(iText.Layout.Document document,DataTable dt,bool horizontal)
		{
			// ==========================================
			// COLORES
			// ==========================================

			iText.Kernel.Colors.DeviceRgb colorHeader =
				new iText.Kernel.Colors.DeviceRgb(25, 35, 48);

			iText.Kernel.Colors.DeviceRgb colorBorde =
				new iText.Kernel.Colors.DeviceRgb(90, 90, 90);


			// ==========================================
			// INFORMACIÓN
			// ==========================================

			string cuadrilla =
				dt.Rows[0]["c_order"].ToString()
				+ " - "
				+ dt.Rows[0]["Cuadrilla"].ToString();

			string semana =
				dt.Rows[0]["c_sequence_per"]?.ToString() ?? "";

			string rangoSemana =
				ObtenerRangoSemana(dt);


			// ==========================================
			// ANCHOS
			// ==========================================

			float[] anchos;

			if (horizontal)
			{
				// ======================================
				// CARTA HORIZONTAL
				// ======================================

				anchos = new float[]
				{
			12, // CÓDIGO
			30, // EMPLEADO
			8,  // VIE
			8,  // SÁB
			8,  // DOM
			8,  // LUN
			8,  // MAR
			8,  // MIÉ
			8   // JUE
				};
			}
			else
			{
				// ======================================
				// CARTA VERTICAL
				// ======================================

				anchos = new float[]
				{
			14, // CÓDIGO
			32, // EMPLEADO
			9,  // VIE
			9,  // SÁB
			9,  // DOM
			9,  // LUN
			9,  // MAR
			9,  // MIÉ
			9   // JUE
				};
			}


			// ==========================================
			// TABLA
			// ==========================================

			iText.Layout.Element.Table tabla =
				new iText.Layout.Element.Table(
					iText.Layout.Properties.UnitValue
						.CreatePercentArray(anchos))
				.UseAllAvailableWidth();

			tabla.SetHorizontalAlignment(
				iText.Layout.Properties.HorizontalAlignment.CENTER);


			// ==========================================
			// ENCABEZADO CUADRILLA + SEMANA
			// ==========================================

			iText.Layout.Element.Cell celdaInfo =
				new iText.Layout.Element.Cell(1, 9)
					.SetBorder(
						iText.Layout.Borders.Border.NO_BORDER)
					.SetPadding(0)
					.SetPaddingBottom(5);


			iText.Layout.Element.Table info =
				new iText.Layout.Element.Table(
					iText.Layout.Properties.UnitValue
						.CreatePercentArray(
							new float[] { 75, 25 }))
				.UseAllAvailableWidth();


			// ==========================================
			// CUADRILLA
			// ==========================================

			info.AddCell(
				new iText.Layout.Element.Cell()
					.SetBorder(
						iText.Layout.Borders.Border.NO_BORDER)
					.SetPadding(0)
					.SetTextAlignment(
						iText.Layout.Properties.TextAlignment.LEFT)
					.Add(
						new iText.Layout.Element.Paragraph(
							"Cuadrilla: " + cuadrilla)
							.SetFontSize(10)
							.SetMargin(0))
			);


			// ==========================================
			// SEMANA
			// ==========================================

			info.AddCell(
				new iText.Layout.Element.Cell()
					.SetBorder(
						iText.Layout.Borders.Border.NO_BORDER)
					.SetPadding(0)
					.SetTextAlignment(
						iText.Layout.Properties.TextAlignment.RIGHT)
					.Add(
						new iText.Layout.Element.Paragraph(
							$"Semana: {semana} | {rangoSemana}")
							.SetFontSize(10)
							.SetMargin(0))
			);

			celdaInfo.Add(info);


			// ==========================================
			// HEADER REPETIBLE
			// ==========================================

			tabla.AddHeaderCell(celdaInfo);


			// ==========================================
			// FILA LOTE
			// ==========================================

			// CÓDIGO VACÍO
			tabla.AddHeaderCell(
				new iText.Layout.Element.Cell()
					.SetMinHeight(
						horizontal ? 14 : 13)
					.SetPadding(0)
					.SetBorder(
						new iText.Layout.Borders.SolidBorder(
							colorBorde,
							0.5f))
			);


			// LOTE EN EMPLEADO
			tabla.AddHeaderCell(
				new iText.Layout.Element.Cell()
					.SetTextAlignment(
						iText.Layout.Properties.TextAlignment.LEFT)
					.SetVerticalAlignment(
						iText.Layout.Properties.VerticalAlignment.MIDDLE)
					.SetPadding(2)
					.SetMinHeight(
						horizontal ? 14 : 13)
					.SetBorder(
						new iText.Layout.Borders.SolidBorder(
							colorBorde,
							0.5f))
					.Add(
						new iText.Layout.Element.Paragraph("LOTE")
							.SetFontSize(
								horizontal ? 8 : 7)
							.SetMargin(0))
			);


			// DÍAS DE LOTE
			for (int i = 0; i < 7; i++)
			{
				tabla.AddHeaderCell(
					new iText.Layout.Element.Cell()
						.SetMinHeight(
							horizontal ? 14 : 13)
						.SetPadding(0)
						.SetBorder(
							new iText.Layout.Borders.SolidBorder(
								colorBorde,
								0.5f))
						.Add(
							new iText.Layout.Element.Paragraph("")
								.SetMargin(0))
				);
			}


			// ==========================================
			// FILA ACTIVIDAD
			// ==========================================

			// CÓDIGO VACÍO
			tabla.AddHeaderCell(
				new iText.Layout.Element.Cell()
					.SetMinHeight(
						horizontal ? 14 : 13)
					.SetPadding(0)
					.SetBorder(
						new iText.Layout.Borders.SolidBorder(
							colorBorde,
							0.5f))
			);


			// ACTIVIDAD EN EMPLEADO
			tabla.AddHeaderCell(
				new iText.Layout.Element.Cell()
					.SetTextAlignment(
						iText.Layout.Properties.TextAlignment.LEFT)
					.SetVerticalAlignment(
						iText.Layout.Properties.VerticalAlignment.MIDDLE)
					.SetPadding(2)
					.SetMinHeight(
						horizontal ? 14 : 13)
					.SetBorder(
						new iText.Layout.Borders.SolidBorder(
							colorBorde,
							0.5f))
					.Add(
						new iText.Layout.Element.Paragraph("ACTIVIDAD")
							.SetFontSize(
								horizontal ? 8 : 7)
							.SetMargin(0))
			);


			// DÍAS DE ACTIVIDAD
			for (int i = 0; i < 7; i++)
			{
				tabla.AddHeaderCell(
					new iText.Layout.Element.Cell()
						.SetMinHeight(
							horizontal ? 14 : 13)
						.SetPadding(0)
						.SetBorder(
							new iText.Layout.Borders.SolidBorder(
								colorBorde,
								0.5f))
						.Add(
							new iText.Layout.Element.Paragraph("")
								.SetMargin(0))
				);
			}


			// ==========================================
			// ENCABEZADOS PRINCIPALES
			// ==========================================

			string[] encabezados =
			{
		"CÓDIGO",
		"EMPLEADO",
		"VIE",
		"SÁB",
		"DOM",
		"LUN",
		"MAR",
		"MIÉ",
		"JUE"
	};


			foreach (string encabezado in encabezados)
			{
				iText.Layout.Element.Cell celda =
					new iText.Layout.Element.Cell()
						.SetBackgroundColor(colorHeader)
						.SetFontColor(
							iText.Kernel.Colors.ColorConstants.WHITE)
						.SetTextAlignment(
							iText.Layout.Properties.TextAlignment.CENTER)
						.SetVerticalAlignment(
							iText.Layout.Properties.VerticalAlignment.MIDDLE)
						.SetPadding(
							horizontal ? 4 : 3)
						.SetMinHeight(
							horizontal ? 28 : 25)
						.SetBorder(
							new iText.Layout.Borders.SolidBorder(
								colorBorde,
								0.5f));


				celda.Add(
					new iText.Layout.Element.Paragraph(
						encabezado)
						.SetFontSize(
							horizontal ? 8 : 7)
						.SetMargin(0));


				tabla.AddHeaderCell(celda);
			}


			// ==========================================
			// EMPLEADOS
			// ==========================================

			foreach (DataRow fila in dt.Rows)
			{
				string codigo =
					fila["Codigo"]?.ToString() ?? "";

				string empleado =
					fila["Nom_Employee"]?.ToString() ?? "";


				string[] valores =
				{
			codigo,
			empleado,
			"", // VIE
			"", // SÁB
			"", // DOM
			"", // LUN
			"", // MAR
			"", // MIÉ
			""  // JUE
		};


				for (int i = 0; i < valores.Length; i++)
				{
					iText.Layout.Element.Cell celda =
						new iText.Layout.Element.Cell()
							.SetPaddingTop(1)
							.SetPaddingBottom(1)
							.SetPaddingLeft(2)
							.SetPaddingRight(2)

							// FILAS DE EMPLEADOS
							.SetMinHeight(
								horizontal ? 16 : 15)

							.SetBorder(
								new iText.Layout.Borders.SolidBorder(
									colorBorde,
									0.5f))

							.SetVerticalAlignment(
								iText.Layout.Properties.VerticalAlignment.MIDDLE);


					if (i >= 2)
					{
						celda.SetTextAlignment(
							iText.Layout.Properties.TextAlignment.CENTER);
					}
					else
					{
						celda.SetTextAlignment(
							iText.Layout.Properties.TextAlignment.LEFT);
					}


					celda.Add(
						new iText.Layout.Element.Paragraph(
							valores[i])
							.SetFontSize(
								horizontal ? 8 : 7)
							.SetMargin(0));


					tabla.AddCell(celda);
				}
			}


			// ==========================================
			// FILAS VACÍAS
			// ==========================================

			for (int fila = 0; fila < 2; fila++)
			{
				for (int i = 0; i < 9; i++)
				{
					iText.Layout.Element.Cell celda =
						new iText.Layout.Element.Cell()
							.SetMinHeight(
								horizontal ? 16 : 15)
							.SetPaddingTop(1)
							.SetPaddingBottom(1)
							.SetPaddingLeft(2)
							.SetPaddingRight(2)
							.SetBorder(
								new iText.Layout.Borders.SolidBorder(
									colorBorde,
									0.5f));


					if (i >= 2)
					{
						celda.SetTextAlignment(
							iText.Layout.Properties.TextAlignment.CENTER);
					}


					celda.Add(
						new iText.Layout.Element.Paragraph(" ")
							.SetFontSize(
								horizontal ? 8 : 7)
							.SetMargin(0));


					tabla.AddCell(celda);
				}
			}


			// ==========================================
			// AGREGAR TABLA
			// ==========================================

			document.Add(tabla);
		}
	}
}

