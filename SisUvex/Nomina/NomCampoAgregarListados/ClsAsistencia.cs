using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Drawing.Printing;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using PdfiumViewer;

namespace SisUvex.Nomina.NomCampoAgregarListados
{
	public class ClsAsistencia
	{
		private SQLControl sql = new SQLControl();
		public FrmAsistencia _frmA;
		public FrmListados frm;
		public FrmAgregar frmA;
		public BindingSource bsActividades = new BindingSource();
		private List<EliminacionAsistenciaPendiente>
	eliminacionesPendientes =
	new List<EliminacionAsistenciaPendiente>();
		public class Semana
		{
			public string Secuencia { get; set; }
			public DateTime FechaInicio { get; set; }
			public DateTime FechaFin { get; set; }

			public string Texto
			{
				get
				{
					return $"{Secuencia} - {FechaInicio:dd/MM/yyyy} al {FechaFin:dd/MM/yyyy}";
				}
			}
		}
		public void CargarCuadrillas()
		{
			string query = @"
			SELECT 
				id_workGroup,
				c_order,
				v_nameWorkGroup
			FROM dbo.Nom_WorkGroup
			WHERE c_active = 1
			ORDER BY
				CASE
					WHEN c_order IS NULL OR c_order = '' THEN 1
					ELSE 0
				END,
				c_order,
				id_workGroup";

			DataTable dt = new DataTable();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				{
					using (SqlDataAdapter da = new SqlDataAdapter(cmd))
					{
						da.Fill(dt);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al cargar las cuadrillas:\n" + ex.Message,
					"Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
			finally
			{
				sql.CloseConectionWrite();
			}

			// Columna que se mostrará en el ComboBox
			dt.Columns.Add("Descripcion", typeof(string));

			foreach (DataRow row in dt.Rows)
			{
				string codigo = row["c_order"] == DBNull.Value
					? ""
					: row["c_order"].ToString();

				string nombre = row["v_nameWorkGroup"].ToString();

				row["Descripcion"] =
					(string.IsNullOrWhiteSpace(codigo)
						? nombre
						: codigo + " - " + nombre);
			}

			// Agregar opción "Todos"
			DataRow rowTodos = dt.NewRow();

			rowTodos["id_workGroup"] = 0;
			rowTodos["c_order"] = "";
			rowTodos["v_nameWorkGroup"] = "SIN SELECCIONAR";
			rowTodos["Descripcion"] = "SIN SELECCIONAR";

			dt.Rows.InsertAt(rowTodos, 0);

			// Cargar ComboBox
			_frmA.cboCuadrilla.DataSource = dt;

			// Lo que se muestra
			_frmA.cboCuadrilla.DisplayMember = "Descripcion";

			// Lo que realmente devuelve SelectedValue
			_frmA.cboCuadrilla.ValueMember = "id_workGroup";

			_frmA.cboCuadrilla.DropDownStyle = ComboBoxStyle.DropDown;
			_frmA.cboCuadrilla.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			_frmA.cboCuadrilla.AutoCompleteSource = AutoCompleteSource.ListItems;

			_frmA.cboCuadrilla.SelectedIndex = -1;
			_frmA.cboCuadrilla.Text = "";
		}

		public void CargarSemanas(string idPeriodo)
		{
			string query = @"
			SELECT
				id_period,
				c_sequence_per,
				d_startDate_per,
				d_endDate_per,
				v_name_per
			FROM dbo.Payroll_AttendancePeriod
			WHERE id_period = @idPeriodo
			  AND c_active = '1'
			  AND CAST(d_startDate_per AS DATE) <= CAST(GETDATE() AS DATE)
			ORDER BY
				TRY_CONVERT(INT, c_sequence_per) DESC,
				d_startDate_per DESC;";

			DataTable dt = new DataTable();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				{
					cmd.Parameters.Add("@idPeriodo", SqlDbType.Char, 2)
						.Value = idPeriodo;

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
				return;
			}
			finally
			{
				sql.CloseConectionWrite();
			}

			_frmA.cboSemana.DataSource = null;

			_frmA.cboSemana.DisplayMember = "v_name_per";
			_frmA.cboSemana.ValueMember = "c_sequence_per";
			_frmA.cboSemana.DataSource = dt;

			if (dt.Rows.Count > 0)
				SeleccionarSemanaActual(dt);
			else
				_frmA.cboSemana.SelectedIndex = -1;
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
					_frmA.cboSemana.SelectedValue =
						row["c_sequence_per"];

					return;
				}
			}

			_frmA.cboSemana.SelectedIndex = -1;
		}
		public DataTable CargarEmpleadosCuadrillaSemana(string idCuadrilla, string secuenciaSemana, DateTime fechaInicio, DateTime fechaFin)
		{
			DataTable dt = new DataTable();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(
					"sp_GetEmployeesWorkGroupByWeek",
					sql.cnn))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					cmd.Parameters.AddWithValue(
						"@c_sequence_per",
						secuenciaSemana);

					cmd.Parameters.AddWithValue(
						"@d_startDate_per",
						fechaInicio.Date);

					cmd.Parameters.AddWithValue(
						"@d_endDate_per",
						fechaFin.Date);

					cmd.Parameters.AddWithValue(
						"@id_workGroup",
						idCuadrilla);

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
					"Error al cargar empleados:\n" + ex.Message,
					"Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
			finally
			{
				sql.CloseConectionWrite();
			}

			return dt;
		}
		public DataRow ObtenerSemanaSeleccionada()
		{
			if (_frmA.cboSemana.SelectedIndex == -1)
				return null;

			DataRowView rowView = _frmA.cboSemana.SelectedItem as DataRowView;

			if (rowView == null)
				return null;

			return rowView.Row;
		}



		public void CargarEmpleados()
		{
			if (_frmA.cboCuadrilla.SelectedIndex == -1)
				return;

			if (_frmA.cboSemana.SelectedIndex == -1)
				return;

			string idCuadrilla =
				_frmA.cboCuadrilla.SelectedValue.ToString().Trim();

			DataRow semana = ObtenerSemanaSeleccionada();

			if (semana == null)
				return;

			string secuenciaSemana =
				semana["c_sequence_per"].ToString();

			DateTime fechaInicio =
				Convert.ToDateTime(semana["d_startDate_per"]).Date;

			DateTime fechaFin =
				Convert.ToDateTime(semana["d_endDate_per"]).Date;

			// ==========================================
			// CARGAR EMPLEADOS
			// ==========================================

			DataTable dt = CargarEmpleadosCuadrillaSemana(
				idCuadrilla,
				secuenciaSemana,
				fechaInicio,
				fechaFin);

			if (dt == null)
				return;

			string[] dias =
			{
				"Vie", "Sab", "Dom", "Lun",
				"Mar", "Mie", "Jue"
			};

			// ==========================================
			// COLUMNAS DE ASISTENCIA
			// ==========================================


			foreach (string dia in dias)
			{
				if (!dt.Columns.Contains(dia))
					dt.Columns.Add(dia, typeof(int));
			}

			foreach (DataRow row in dt.Rows)
			{
				foreach (string dia in dias)
					row[dia] = 2;
			}

			// ==========================================
			// MOSTRAR EMPLEADOS
			// ==========================================

			_frmA.dgvAsistencia.DataSource = dt;

			AgregarSeleccionador();

			// No llamar a AgregarColumnasPrefijo().
			// El prefijo se dibuja en la misma celda.

			// ==========================================
			// RESTABLECER BLOQUEOS Y PREFIJOS ANTERIORES
			// ==========================================

			foreach (DataGridViewRow fila in _frmA.dgvAsistencia.Rows)
			{
				if (fila.IsNewRow)
					continue;

				foreach (string dia in dias)
				{
					DataGridViewCell celda = fila.Cells[dia];

					celda.ReadOnly = false;
					celda.Tag = null;
					celda.ToolTipText = "";

					celda.Style.BackColor =
						_frmA.dgvAsistencia.DefaultCellStyle.BackColor;

					celda.Style.SelectionBackColor =
						_frmA.dgvAsistencia.DefaultCellStyle.SelectionBackColor;
				}
			}

			// ==========================================
			// CARGAR ASISTENCIA SEMANAL
			// ==========================================

			DataTable dtAsistencia = CargarAsistenciaSemanal(
				secuenciaSemana,
				fechaInicio,
				fechaFin);

			if (dtAsistencia == null)
				return;

			// ==========================================
			// MARCAR LOS DÍAS DE LA CUADRILLA ACTUAL
			// ==========================================

			foreach (DataRow empleado in dt.Rows)
			{
				string codigo =
					empleado["Codigo"]?.ToString()?.Trim() ?? "";

				if (string.IsNullOrWhiteSpace(codigo))
					continue;

				DataRow[] registros = dtAsistencia.Select(
					$"id_employee = '{codigo.Replace("'", "''")}'");

				if (registros.Length == 0)
					continue;

				DataRow asistencia = registros[0];


				foreach (string dia in dias)
				{
					string sufijo = dia.ToLowerInvariant();

					string valorAsistencia =
						asistencia[$"c_{sufijo}"]?.ToString()?.Trim() ?? "2";

					string grupo =
						asistencia[$"id_workGroup_{sufijo}"]?
							.ToString()?.Trim() ?? "";

					int estado = 2;

					if (int.TryParse(valorAsistencia, out int valor) &&
						(valor == 0 || valor == 1 || valor == 2))
					{
						// Mostrar el estado de SQL solamente si
						// pertenece a la cuadrilla seleccionada.
						if (grupo == idCuadrilla)
							estado = valor;
					}

					empleado[dia] = estado;
				}

			}

			// ==========================================
			// BLOQUEAR DÍAS DE OTRA CUADRILLA
			// ==========================================

			foreach (DataGridViewRow fila in _frmA.dgvAsistencia.Rows)
			{
				if (fila.IsNewRow)
					continue;

				string codigo =
					fila.Cells["Codigo"].Value?.ToString()?.Trim() ?? "";

				if (string.IsNullOrWhiteSpace(codigo))
					continue;

				DataRow[] registros = dtAsistencia.Select(
					$"id_employee = '{codigo.Replace("'", "''")}'");

				if (registros.Length == 0)
					continue;

				DataRow asistencia = registros[0];

				foreach (string dia in dias)
				{
					string sufijo = dia.ToLowerInvariant();

					string valorAsistencia =
					asistencia[$"c_{sufijo}"]?.ToString()?.Trim() ?? "2";

					bool tieneAsistencia =
						valorAsistencia == "0" || valorAsistencia == "1";

					string grupo =
						asistencia[$"id_workGroup_{sufijo}"]?
							.ToString()?.Trim() ?? "";

					BloquearDia(
						fila,
						dia,
						tieneAsistencia,
						idCuadrilla,
						grupo);
				}
			}

			// ==========================================
			// APLICAR COLORES, PREFIJOS Y FALTAS
			// ==========================================

			AplicarFaltasYColores(fechaInicio, fechaFin);

			// ==========================================
			// MOSTRAR
			// ==========================================

			_frmA.dgvAsistencia.Refresh();
			_frmA.dgvAsistencia.Visible = true;
			_frmA.dgvAsistencia.BringToFront();
			_frmA.dgvAsistencia.ClearSelection();
			_frmA.dgvAsistencia.CurrentCell = null;
		}



		private void AplicarFaltasYColores(
			DateTime fechaInicio,
			DateTime fechaFin)
		{
			DataTable dtTipos = ObtenerAsistenciasConColor(
				fechaInicio,
				fechaFin);

			if (dtTipos == null)
				return;

			string[] dias =
			{
		"Vie", "Sab", "Dom", "Lun",
		"Mar", "Mie", "Jue"
	};

			foreach (DataGridViewRow fila in _frmA.dgvAsistencia.Rows)
			{
				if (fila.IsNewRow)
					continue;

				string codigo = fila.Cells["Codigo"].Value?
					.ToString()?.Trim() ?? "";

				if (string.IsNullOrWhiteSpace(codigo))
					continue;

				for (int i = 0; i < dias.Length; i++)
				{
					string dia = dias[i];
					DateTime fecha = fechaInicio.Date.AddDays(i);

					DataGridViewCell celda = fila.Cells[dia];

					// Conservar el bloqueo aplicado por otra cuadrilla.
					bool bloqueadaOtraCuadrilla = celda.ReadOnly;

					DataRow registro = dtTipos.AsEnumerable()
						.FirstOrDefault(r =>
							r["id_employee"].ToString().Trim() == codigo &&
							Convert.ToDateTime(r["Fecha"]).Date == fecha);

					if (registro == null)
					{
						celda.Tag = null;
						celda.ReadOnly = bloqueadaOtraCuadrilla;
						continue;
					}

					string tipo = registro["id_attendanceType"]?
						.ToString()?.Trim() ?? "";

					string prefijo = registro["v_prefix"]?
						.ToString()?.Trim() ?? "";

					string colorHex = registro["v_color"]?
						.ToString()?.Trim() ?? "";

					// Guardar prefijo para dibujarlo dentro de la celda.
					celda.Tag = prefijo;

					// Aplicar el color configurado para el prefijo.
					if (!string.IsNullOrWhiteSpace(colorHex))
					{
						Color color = ColorTranslator.FromHtml(colorHex);

						celda.Style.BackColor = color;
						celda.Style.SelectionBackColor = color;
					}

					// Identificar faltas justificadas e injustificadas.
					bool esFalta = tipo == "03" || tipo == "04";

					// Conservar el valor de asistencia del checkbox.
					// No asignar false, porque podría cambiar el estado a vacío.
					celda.ReadOnly = bloqueadaOtraCuadrilla || esFalta;
				}
			}

			_frmA.dgvAsistencia.Refresh();
		}




		public DataTable ObtenerAsistenciasConColor(
			DateTime fechaInicio,
			DateTime fechaFin)
		{
			SQLControl sql = new SQLControl();
			DataTable dt = new DataTable();

			try
			{
				sql.OpenConectionWrite();

				string consulta = @"
            SELECT
                A.id_employee,
                CAST(A.d_attendance AS DATE) AS Fecha,
                A.id_attendanceType,
                T.v_name,
                T.v_prefix,
                T.v_color,
                T.c_isAbsence
            FROM SisUvex.dbo.Nom_Attendance_AS AS A
            INNER JOIN SisUvex.dbo.Nom_AttendanceType AS T
                ON A.id_attendanceType = T.id_attendanceType
            WHERE A.d_attendance >= @fechaInicio
              AND A.d_attendance < DATEADD(DAY, 1, @fechaFin)
              AND T.c_active = 1
            ORDER BY A.id_employee, A.d_attendance;
        ";

				using (SqlCommand cmd = new SqlCommand(consulta, sql.cnn))
				{
					cmd.Parameters.Add(
						"@fechaInicio", SqlDbType.Date
					).Value = fechaInicio.Date;

					cmd.Parameters.Add(
						"@fechaFin", SqlDbType.Date
					).Value = fechaFin.Date;

					using (SqlDataAdapter da = new SqlDataAdapter(cmd))
					{
						da.Fill(dt);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al consultar los tipos de asistencia:\n" + ex.Message,
					"Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
			finally
			{
				sql.CloseConectionWrite();
			}

			return dt;
		}



		private void BloquearDia(
			DataGridViewRow fila,
			string dia,
			bool tieneAsistencia,
			string idCuadrilla,
			string grupoAsignado)
		{
			if (!fila.DataGridView.Columns.Contains(dia))
				return;

			DataGridViewCell celda = fila.Cells[dia];

			bool otraCuadrilla =
				tieneAsistencia &&
				!string.IsNullOrWhiteSpace(grupoAsignado) &&
				grupoAsignado.Trim() != idCuadrilla.Trim();

			// Guardar el motivo del bloqueo independientemente del prefijo.
			celda.ReadOnly = otraCuadrilla;



			if (otraCuadrilla)
			{
				celda.Tag = celda.Tag ?? "";

				string nombreCuadrilla = ObtenerNombreCuadrilla(
					grupoAsignado.Trim());

				celda.ToolTipText =
					$"El empleado tiene asistencia asignada a la cuadrilla: {nombreCuadrilla}.";
			}
			else
			{
				celda.ToolTipText = "";
			}


		}

		public void AgregarSeleccionador()
		{
			DataGridView dgv = _frmA.dgvAsistencia;

			if (dgv.Columns.Contains("Seleccionar"))
				return;

			DataGridViewCheckBoxColumn chk =
				new DataGridViewCheckBoxColumn();

			chk.Name = "Seleccionar";
			chk.HeaderText = "";
			chk.Width = 40;
			chk.MinimumWidth = 40;

			chk.ReadOnly = false;

			chk.DefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			dgv.Columns.Insert(0, chk);

			// Evita que Fill cambie el tamaño del checkbox
			dgv.Columns["Seleccionar"].AutoSizeMode =
				DataGridViewAutoSizeColumnMode.None;

			dgv.Columns["Seleccionar"].Width = 40;
		}
		public void SeleccionarTodos()
		{
			DataGridView dgv = _frmA.dgvAsistencia;

			bool todosSeleccionados = true;

			foreach (DataGridViewRow fila in dgv.Rows)
			{
				if (fila.IsNewRow)
					continue;

				bool seleccionado =
					fila.Cells["Seleccionar"].Value != null &&
					Convert.ToBoolean(
						fila.Cells["Seleccionar"].Value);

				if (!seleccionado)
				{
					todosSeleccionados = false;
					break;
				}
			}

			bool nuevoValor = !todosSeleccionados;

			foreach (DataGridViewRow fila in dgv.Rows)
			{
				if (fila.IsNewRow)
					continue;

				fila.Cells["Seleccionar"].Value = nuevoValor;
			}

			dgv.EndEdit();
			dgv.Refresh();
		}
		public void ConfigurarGrid()
		{
			_frmA.dgvAsistencia.Columns.Clear();

			DataGridView dgv = _frmA.dgvAsistencia;

			// CONFIGURACIÓN GENERAL

			dgv.ReadOnly = false;

			dgv.EditMode =
				DataGridViewEditMode.EditOnEnter;

			dgv.AutoGenerateColumns = false;

			dgv.AllowUserToAddRows = false;
			dgv.AllowUserToDeleteRows = false;
			dgv.AllowUserToResizeRows = false;

			dgv.RowHeadersVisible = false;

			dgv.SelectionMode =
				DataGridViewSelectionMode.FullRowSelect;

			dgv.MultiSelect = false;

			dgv.BackgroundColor = Color.White;

			dgv.BorderStyle =
				BorderStyle.None;

			dgv.CellBorderStyle =
				DataGridViewCellBorderStyle.SingleHorizontal;

			dgv.GridColor =
				Color.FromArgb(220, 220, 220);

			// TAMAÑO

			dgv.ColumnHeadersHeight = 42;
			dgv.RowTemplate.Height = 28;

			// ENCABEZADO

			dgv.EnableHeadersVisualStyles = false;

			dgv.ColumnHeadersDefaultCellStyle.BackColor =
				Color.FromArgb(22, 32, 45);

			dgv.ColumnHeadersDefaultCellStyle.ForeColor =
				Color.White;

			dgv.ColumnHeadersDefaultCellStyle.Font =
				new Font("Segoe UI", 9, FontStyle.Bold);

			dgv.ColumnHeadersDefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor =
				Color.FromArgb(22, 32, 45);

			dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor =
				Color.White;

			// FILAS

			dgv.DefaultCellStyle.Font =
				new Font("Segoe UI", 9);

			dgv.DefaultCellStyle.BackColor =
				Color.FromArgb(248, 249, 251);

			dgv.DefaultCellStyle.ForeColor =
				Color.FromArgb(40, 40, 40);

			dgv.DefaultCellStyle.SelectionBackColor =
				Color.FromArgb(190, 205, 222);

			dgv.DefaultCellStyle.SelectionForeColor =
				Color.Black;

			dgv.AlternatingRowsDefaultCellStyle.BackColor =
				Color.FromArgb(238, 241, 245);

			// COLUMNAS

			dgv.AutoSizeColumnsMode =
				DataGridViewAutoSizeColumnsMode.Fill;

			// SELECCIONAR

			DataGridViewCheckBoxColumn colSeleccionar =
				new DataGridViewCheckBoxColumn();

			colSeleccionar.Name = "Seleccionar";
			colSeleccionar.HeaderText = "✓";
			colSeleccionar.Width = 40;
			colSeleccionar.MinimumWidth = 40;

			colSeleccionar.AutoSizeMode =
				DataGridViewAutoSizeColumnMode.None;

			colSeleccionar.ReadOnly = false;

			colSeleccionar.DefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			// Encabezado
			colSeleccionar.HeaderCell.Style.BackColor =
				Color.FromArgb(22, 32, 45);

			colSeleccionar.HeaderCell.Style.ForeColor =
				Color.White;

			// Agregar PRIMERO
			dgv.Columns.Add(colSeleccionar);

			// CÓDIGO

			DataGridViewTextBoxColumn colCodigo =
				new DataGridViewTextBoxColumn();

			colCodigo.Name = "Codigo";
			colCodigo.HeaderText = "CÓDIGO";
			colCodigo.DataPropertyName = "Codigo";

			colCodigo.FillWeight = 1.2f;

			colCodigo.ReadOnly = true;

			colCodigo.DefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			colCodigo.HeaderCell.Style.BackColor =
				Color.FromArgb(22, 32, 45);

			colCodigo.HeaderCell.Style.ForeColor =
				Color.White;

			colCodigo.HeaderCell.Style.Font =
				new Font("Segoe UI", 9, FontStyle.Bold);

			colCodigo.HeaderCell.Style.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			dgv.Columns.Add(colCodigo);

			// EMPLEADO

			DataGridViewTextBoxColumn colEmpleado =
				new DataGridViewTextBoxColumn();

			colEmpleado.Name = "Empleado";
			colEmpleado.HeaderText = "EMPLEADO";
			colEmpleado.DataPropertyName = "Empleado";

			colEmpleado.AutoSizeMode =
				DataGridViewAutoSizeColumnMode.Fill;

			colEmpleado.FillWeight = 5;

			colEmpleado.ReadOnly = true;

			colEmpleado.DefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleLeft;

			colEmpleado.HeaderCell.Style.BackColor =
				Color.FromArgb(22, 32, 45);

			colEmpleado.HeaderCell.Style.ForeColor =
				Color.White;

			colEmpleado.HeaderCell.Style.Font =
				new Font("Segoe UI", 9, FontStyle.Bold);

			dgv.Columns.Add(colEmpleado);

			// DÍAS

			AgregarColumnaDia("Vie", "VIE");
			AgregarColumnaDia("Sab", "SÁB");
			AgregarColumnaDia("Dom", "DOM");
			AgregarColumnaDia("Lun", "LUN");
			AgregarColumnaDia("Mar", "MAR");
			AgregarColumnaDia("Mie", "MIÉ");
			AgregarColumnaDia("Jue", "JUE");

			// QUITAR SELECCIÓN INICIAL

			dgv.ClearSelection();
			dgv.CurrentCell = null;
		}
		private void AgregarColumnaDia(string nombre, string encabezado)
		{
			DataGridViewCheckBoxColumn columna =
				new DataGridViewCheckBoxColumn();

			columna.Name = nombre;
			columna.HeaderText = encabezado;
			columna.DataPropertyName = nombre;

			// Tres estados:
			// 1 = asistencia
			// 0 = falta
			// 2 = vacío
			columna.ThreeState = true;
			columna.TrueValue = 1;
			columna.IndeterminateValue = 0;
			columna.FalseValue = 2;

			columna.AutoSizeMode =
				DataGridViewAutoSizeColumnMode.Fill;

			columna.FillWeight = 1;
			columna.ReadOnly = false;

			columna.DefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			_frmA.dgvAsistencia.Columns.Add(columna);
		}
		public void DgvAsistencia_ColumnHeaderMouseClick(
	object sender,
	DataGridViewCellMouseEventArgs e)
		{
			DataGridView dgv = _frmA.dgvAsistencia;

			string nombreColumna =
				dgv.Columns[e.ColumnIndex].Name;

			string[] dias =
			{
				"Vie",
				"Sab",
				"Dom",
				"Lun",
				"Mar",
				"Mie",
				"Jue"
			};

			// SI ES UN DÍA

			if (dias.Contains(nombreColumna))
			{
				bool marcarTodos = false;

				foreach (DataGridViewRow row in dgv.Rows)
				{
					if (row.IsNewRow)
						continue;

					DataGridViewCell celda =
						row.Cells[nombreColumna];

					if (celda.ReadOnly)
						continue;

					bool marcado =
						celda.Value != null &&
						celda.Value != DBNull.Value &&
						Convert.ToBoolean(celda.Value);

					if (!marcado)
					{
						marcarTodos = true;
						break;
					}
				}

				foreach (DataGridViewRow row in dgv.Rows)
				{
					if (row.IsNewRow)
						continue;

					DataGridViewCell celda =
						row.Cells[nombreColumna];

					if (celda.ReadOnly)
						continue;

					// Cambiar visualmente
					celda.Value = marcarTodos;

					// Cambiar también el DataTable
					DataRowView drv =
						row.DataBoundItem as DataRowView;

					if (drv != null)
					{
						drv.Row[nombreColumna] = marcarTodos;
					}
				}

				dgv.EndEdit();
				dgv.Refresh();

				return;
			}

			// CÓDIGO / EMPLEADO

			// NO HACEMOS NADA.

			// El DataGridView realizará su ordenamiento
			// normal y los CheckBox permanecerán ligados
			// al empleado mediante el DataTable.
		}
		public MemoryStream GenerarPdfAsistenciaCuadrilla(DataGridView dgv)
		{
			MemoryStream ms = new MemoryStream();

			// ==========================================
			// CREAR PDF
			// ==========================================

			iText.Kernel.Pdf.PdfWriter writer =
				new iText.Kernel.Pdf.PdfWriter(ms);

			writer.SetCloseStream(false);

			iText.Kernel.Pdf.PdfDocument pdf =
				new iText.Kernel.Pdf.PdfDocument(writer);

			pdf.SetDefaultPageSize(
				iText.Kernel.Geom.PageSize.LETTER);

			iText.Layout.Document document =
				new iText.Layout.Document(pdf);

			document.SetMargins(25, 25, 25, 25);

			// ==========================================
			// COLORES
			// ==========================================

			iText.Kernel.Colors.DeviceRgb colorHeader =
				new iText.Kernel.Colors.DeviceRgb(25, 35, 48);

			iText.Kernel.Colors.DeviceRgb colorBorde =
				new iText.Kernel.Colors.DeviceRgb(90, 90, 90);

			iText.Kernel.Colors.DeviceRgb colorAzul =
				new iText.Kernel.Colors.DeviceRgb(0, 102, 204);

			// ==========================================
			// TÍTULO
			// ==========================================

			iText.Layout.Element.Paragraph titulo =
				new iText.Layout.Element.Paragraph(
					"ASISTENCIA PARA REVISIÓN");

			titulo
				.SetFontSize(16)
				.SetTextAlignment(
					iText.Layout.Properties.TextAlignment.CENTER);

			document.Add(titulo);

			// ==========================================
			// INFORMACIÓN
			// ==========================================

			string cuadrilla = "";

			if (_frmA != null &&
				_frmA.cboCuadrilla != null)
			{
				cuadrilla = _frmA.cboCuadrilla.Text;
			}

			string semana = "";

			if (_frmA != null &&
				_frmA.cboSemana != null)
			{
				semana = _frmA.cboSemana.Text;
			}

			iText.Layout.Element.Table info =
				new iText.Layout.Element.Table(
					iText.Layout.Properties.UnitValue
						.CreatePercentArray(
							new float[] { 1, 1 }))
				.UseAllAvailableWidth();

			iText.Layout.Element.Cell celdaCuadrilla =
				new iText.Layout.Element.Cell()
					.SetBorder(
						iText.Layout.Borders.Border.NO_BORDER)
					.Add(
						new iText.Layout.Element.Paragraph(
							"Cuadrilla: " + cuadrilla)
							.SetFontSize(9));

			iText.Layout.Element.Cell celdaSemana =
				new iText.Layout.Element.Cell()
					.SetBorder(
						iText.Layout.Borders.Border.NO_BORDER)
					.Add(
						new iText.Layout.Element.Paragraph(
							"Semana: " + semana)
							.SetFontSize(9));

			info.AddCell(celdaCuadrilla);
			info.AddCell(celdaSemana);

			document.Add(info);

			// ==========================================
			// ESPACIO
			// ==========================================

			document.Add(
				new iText.Layout.Element.Paragraph(" ")
					.SetFontSize(3));

			// ==========================================
			// TABLA
			// ==========================================

			float[] anchos =
			{
			55,     // Código
			250,    // Empleado
			37,     // Vie
			37,     // Sáb
			37,     // Dom
			37,     // Lun
			37,     // Mar
			37,     // Mié
			37      // Jue
			};

			iText.Layout.Element.Table tabla =
				new iText.Layout.Element.Table(anchos);

			tabla.SetWidth(
				iText.Layout.Properties.UnitValue
					.CreatePercentValue(100));

			// ==========================================
			// ENCABEZADOS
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
					new iText.Layout.Element.Cell();

				celda
					.SetBackgroundColor(colorHeader)
					.SetFontColor(
						iText.Kernel.Colors.ColorConstants.WHITE)
					.SetTextAlignment(
						iText.Layout.Properties.TextAlignment.CENTER)
					.SetVerticalAlignment(
						iText.Layout.Properties.VerticalAlignment.MIDDLE)
					.SetPadding(3)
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
			// COLUMNAS
			// ==========================================

			string[] columnas =
			{
			"Codigo",
			"Empleado",
			"Vie",
			"Sab",
			"Dom",
			"Lun",
			"Mar",
			"Mie",
			"Jue"
			};

			// ==========================================
			// FILAS DE EMPLEADOS
			// ==========================================

			foreach (DataGridViewRow row in dgv.Rows)
			{
				if (row.IsNewRow)
					continue;

				for (int i = 0; i < columnas.Length; i++)
				{
					string nombreColumna =
						columnas[i];

					if (!dgv.Columns.Contains(nombreColumna))
						continue;

					object valor =
						row.Cells[nombreColumna].Value;

					// ======================================
					// CÓDIGO Y EMPLEADO
					// ======================================

					if (i < 2)
					{
						string texto =
							valor == null ||
							valor == DBNull.Value
								? ""
								: valor.ToString();

						iText.Layout.Element.Cell celda =
							new iText.Layout.Element.Cell();

						celda
							.SetPadding(3)
							.SetVerticalAlignment(
								iText.Layout.Properties.VerticalAlignment.MIDDLE)
							.SetBorder(
								new iText.Layout.Borders.SolidBorder(
									colorBorde,
									0.5f));

						celda.Add(
							new iText.Layout.Element.Paragraph(
								texto)
								.SetFontSize(7));

						tabla.AddCell(celda);
					}
					else
					{
						// ==================================
						// CHECKBOX
						// ==================================

						bool marcado = false;

						if (valor != null &&
							valor != DBNull.Value)
						{
							bool.TryParse(
								valor.ToString(),
								out marcado);
						}

						iText.Layout.Element.Cell celda =
							new iText.Layout.Element.Cell();

						celda
							.SetTextAlignment(
								iText.Layout.Properties.TextAlignment.CENTER)
							.SetVerticalAlignment(
								iText.Layout.Properties.VerticalAlignment.MIDDLE)
							.SetPadding(3)
							.SetBorder(
								new iText.Layout.Borders.SolidBorder(
									colorBorde,
									0.5f));

						if (marcado)
						{
							celda.Add(
								new iText.Layout.Element.Paragraph("✓")
									.SetFontSize(9)
									.SetFontColor(colorAzul));
						}
						else
						{
							celda.Add(
								new iText.Layout.Element.Paragraph("□")
									.SetFontSize(8)
									.SetFontColor(
										iText.Kernel.Colors.ColorConstants.DARK_GRAY));
						}

						tabla.AddCell(celda);
					}
				}
			}

			// ==========================================
			// 5 FILAS VACÍAS
			// ==========================================

			for (int fila = 0; fila < 5; fila++)
			{
				for (int i = 0; i < columnas.Length; i++)
				{
					iText.Layout.Element.Cell celda =
						new iText.Layout.Element.Cell();

					celda
						.SetPadding(3)
						.SetMinHeight(22)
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

					// Celda vacía
					celda.Add(
						new iText.Layout.Element.Paragraph(" ")
							.SetFontSize(7));

					tabla.AddCell(celda);
				}
			}

			// ==========================================
			// AGREGAR TABLA AL DOCUMENTO
			// ==========================================

			document.Add(tabla);

			// ==========================================
			// CERRAR
			// ==========================================

			document.Close();

			ms.Position = 0;

			return ms;
		}




		public bool GuardarAsistenciaSemanal(
			string cSequencePer,
			DateTime fechaInicio,
			DateTime fechaFin,
			string idEmployee,

			int asistenciaVie,
			string cuadrillaVie,

			int asistenciaSab,
			string cuadrillaSab,

			int asistenciaDom,
			string cuadrillaDom,

			int asistenciaLun,
			string cuadrillaLun,

			int asistenciaMar,
			string cuadrillaMar,

			int asistenciaMie,
			string cuadrillaMie,

			int asistenciaJue,
			string cuadrillaJue,

			// HORAS DE CADA DÍA
			string hourVie,
			string hourSab,
			string hourDom,
			string hourLun,
			string hourMar,
			string hourMie,
			string hourJue,

			string usuario)
		{
			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(
					"sp_UpdateAsistenciaManual",
					sql.cnn))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					cmd.Parameters.Add("@c_sequence_per", SqlDbType.Char, 2)
						.Value = cSequencePer;

					cmd.Parameters.Add("@d_startDate_per", SqlDbType.Date)
						.Value = fechaInicio.Date;

					cmd.Parameters.Add("@d_endDate_per", SqlDbType.Date)
						.Value = fechaFin.Date;

					cmd.Parameters.Add("@id_employee", SqlDbType.Char, 6)
						.Value = idEmployee;

					// VIERNES
					cmd.Parameters.Add("@c_vie", SqlDbType.Int)
						.Value = asistenciaVie;

					cmd.Parameters.Add("@id_workGroup_vie", SqlDbType.Char, 4)
						.Value = cuadrillaVie ?? "";

					cmd.Parameters.Add("@hour_vie", SqlDbType.Char, 1)
						.Value = hourVie;

					// SÁBADO
					cmd.Parameters.Add("@c_sab", SqlDbType.Int)
						.Value = asistenciaSab;

					cmd.Parameters.Add("@id_workGroup_sab", SqlDbType.Char, 4)
						.Value = cuadrillaSab ?? "";

					cmd.Parameters.Add("@hour_sab", SqlDbType.Char, 1)
						.Value = hourSab;

					// DOMINGO
					cmd.Parameters.Add("@c_dom", SqlDbType.Int)
						.Value = asistenciaDom;

					cmd.Parameters.Add("@id_workGroup_dom", SqlDbType.Char, 4)
						.Value = cuadrillaDom ?? "";

					cmd.Parameters.Add("@hour_dom", SqlDbType.Char, 1)
						.Value = hourDom;

					// LUNES
					cmd.Parameters.Add("@c_lun", SqlDbType.Int)
						.Value = asistenciaLun;

					cmd.Parameters.Add("@id_workGroup_lun", SqlDbType.Char, 4)
						.Value = cuadrillaLun ?? "";

					cmd.Parameters.Add("@hour_lun", SqlDbType.Char, 1)
						.Value = hourLun;

					// MARTES
					cmd.Parameters.Add("@c_mar", SqlDbType.Int)
						.Value = asistenciaMar;

					cmd.Parameters.Add("@id_workGroup_mar", SqlDbType.Char, 4)
						.Value = cuadrillaMar ?? "";

					cmd.Parameters.Add("@hour_mar", SqlDbType.Char, 1)
						.Value = hourMar;

					// MIÉRCOLES
					cmd.Parameters.Add("@c_mie", SqlDbType.Int)
						.Value = asistenciaMie;

					cmd.Parameters.Add("@id_workGroup_mie", SqlDbType.Char, 4)
						.Value = cuadrillaMie ?? "";

					cmd.Parameters.Add("@hour_mie", SqlDbType.Char, 1)
						.Value = hourMie;

					// JUEVES
					cmd.Parameters.Add("@c_jue", SqlDbType.Int)
						.Value = asistenciaJue;

					cmd.Parameters.Add("@id_workGroup_jue", SqlDbType.Char, 4)
						.Value = cuadrillaJue ?? "";

					cmd.Parameters.Add("@hour_jue", SqlDbType.Char, 1)
						.Value = hourJue;

					// USUARIO
					cmd.Parameters.Add("@user", SqlDbType.VarChar, 100)
						.Value = usuario;

					cmd.ExecuteNonQuery();
				}

				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al guardar la asistencia:\n\n" + ex.Message,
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

		public bool GuardarAsistencia()
		{
			_frmA.dgvAsistencia.EndEdit();

			if (_frmA.cboCuadrilla.SelectedIndex == -1)
				return false;

			if (_frmA.cboSemana.SelectedIndex == -1)
				return false;

			DataRow semana = ObtenerSemanaSeleccionada();

			if (semana == null)
				return false;

			string cSequencePer =
				semana["c_sequence_per"].ToString().Trim();

			DateTime fechaInicio =
				Convert.ToDateTime(semana["d_startDate_per"]).Date;

			DateTime fechaFin =
				Convert.ToDateTime(semana["d_endDate_per"]).Date;

			string usuario = User.GetUserName();

			string idCuadrillaActual =
				_frmA.cboCuadrilla.SelectedValue?.ToString().Trim();

			if (string.IsNullOrWhiteSpace(idCuadrillaActual))
				return false;

			// ==========================================
			// HORAS DE LA SEMANA
			// ==========================================

			string horas = _frmA.txbHoras.Text.Trim();

			if (string.IsNullOrWhiteSpace(horas))
				horas = "8";

			if (horas != "8")
			{
				MessageBox.Show("Las horas deben ser 8.");
				return false;
			}

			string[] horasSemana =
			{
				horas, horas, horas, horas,
				horas, horas, horas
			};

			string[] dias =
			{
				"Vie", "Sab", "Dom", "Lun",
				"Mar", "Mie", "Jue"
			};

			string[] columnasAsistencia =
			{
				"c_vie", "c_sab", "c_dom", "c_lun",
				"c_mar", "c_mie", "c_jue"
			};

			string[] columnasGrupo =
			{
				"id_workGroup_vie",
				"id_workGroup_sab",
				"id_workGroup_dom",
				"id_workGroup_lun",
				"id_workGroup_mar",
				"id_workGroup_mie",
				"id_workGroup_jue"
			};

			// ==========================================
			// CARGAR ASISTENCIA EXISTENTE
			// ==========================================

			DataTable dtAsistencia = CargarAsistenciaSemanal(
				cSequencePer,
				fechaInicio,
				fechaFin);

			if (dtAsistencia == null)
				return false;

			if (!dtAsistencia.Columns.Contains("id_employee"))
				return false;

			foreach (string columna in columnasAsistencia)
			{
				if (!dtAsistencia.Columns.Contains(columna))
					return false;
			}

			foreach (string columna in columnasGrupo)
			{
				if (!dtAsistencia.Columns.Contains(columna))
					return false;
			}

			// ==========================================
			// VALIDAR DUPLICADOS EN OTRA CUADRILLA
			// ==========================================

			List<string> conflictos = new List<string>();

			foreach (DataGridViewRow fila in _frmA.dgvAsistencia.Rows)
			{
				if (fila.IsNewRow)
					continue;

				string idEmployee =
					fila.Cells["Codigo"].Value?.ToString().Trim();

				string empleado =
					fila.Cells["Empleado"].Value?.ToString().Trim();

				if (string.IsNullOrWhiteSpace(idEmployee))
					continue;

				DataRow[] registros = dtAsistencia.Select(
					$"id_employee = '{idEmployee.Replace("'", "''")}'");

				DataRow existente =
					registros.Length > 0 ? registros[0] : null;

				if (existente == null)
					continue;

				for (int d = 0; d < dias.Length; d++)
				{
					int estadoNuevo =
						ObtenerEstadoCheckBox(fila, dias[d]);

					if (estadoNuevo != 0 && estadoNuevo != 1)
						continue;

					string valorAsistencia =
						existente[columnasAsistencia[d]] == DBNull.Value
							? ""
							: existente[columnasAsistencia[d]].ToString().Trim();

					bool registroAnterior =
						valorAsistencia == "0" ||
						valorAsistencia == "1";

					string grupoExistente =
						existente[columnasGrupo[d]] == DBNull.Value
							? ""
							: existente[columnasGrupo[d]].ToString().Trim();

					if (registroAnterior &&
						!string.IsNullOrWhiteSpace(grupoExistente) &&
						grupoExistente != idCuadrillaActual)
					{
						conflictos.Add(
							$"Empleado: {empleado} ({idEmployee}) - " +
							$"{dias[d]} " +
							$"{fechaInicio.AddDays(d):dd/MM/yyyy} - " +
							$"Cuadrilla existente: {grupoExistente}");
					}
				}
			}

			if (conflictos.Count > 0)
			{
				MessageBox.Show(
					"No se puede guardar porque los siguientes empleados " +
					"ya tienen un registro en otra cuadrilla:\n\n" +
					string.Join("\n", conflictos),
					"Asistencia duplicada",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning);

				return false;
			}

			// ==========================================
			// GUARDAR ASISTENCIAS Y HORAS
			// ==========================================

			foreach (DataGridViewRow fila in _frmA.dgvAsistencia.Rows)
			{
				if (fila.IsNewRow)
					continue;

				string idEmployee =
					fila.Cells["Codigo"].Value?.ToString().Trim();

				if (string.IsNullOrWhiteSpace(idEmployee))
					continue;

				DataRow[] registros = dtAsistencia.Select(
					$"id_employee = '{idEmployee.Replace("'", "''")}'");

				DataRow existente =
					registros.Length > 0 ? registros[0] : null;

				int[] asistencias = new int[7];
				string[] cuadrillas = new string[7];

				// Leer estados
				for (int d = 0; d < dias.Length; d++)
				{
					asistencias[d] =
						ObtenerEstadoCheckBox(fila, dias[d]);
				}

				// Determinar cuadrillas
				for (int d = 0; d < dias.Length; d++)
				{
					if (existente == null)
					{
						cuadrillas[d] =
							(asistencias[d] == 0 || asistencias[d] == 1)
								? idCuadrillaActual
								: "";

						continue;
					}

					string valorAsistencia =
						existente[columnasAsistencia[d]] == DBNull.Value
							? ""
							: existente[columnasAsistencia[d]].ToString().Trim();

					bool registroAnterior =
						valorAsistencia == "0" ||
						valorAsistencia == "1";

					string grupoExistente =
						existente[columnasGrupo[d]] == DBNull.Value
							? ""
							: existente[columnasGrupo[d]].ToString().Trim();

					if (registroAnterior &&
						!string.IsNullOrWhiteSpace(grupoExistente) &&
						grupoExistente != idCuadrillaActual)
					{
						asistencias[d] =
							Convert.ToInt32(valorAsistencia);

						cuadrillas[d] = grupoExistente;
					}
					else
					{
						cuadrillas[d] =
							(asistencias[d] == 0 || asistencias[d] == 1)
								? idCuadrillaActual
								: "";
					}
				}

				// ======================================
				// GUARDAR LOS SIETE DÍAS Y SUS HORAS
				// ======================================

				bool guardado = GuardarAsistenciaSemanal(
					cSequencePer,
					fechaInicio,
					fechaFin,
					idEmployee,

					asistencias[0], cuadrillas[0],
					asistencias[1], cuadrillas[1],
					asistencias[2], cuadrillas[2],
					asistencias[3], cuadrillas[3],
					asistencias[4], cuadrillas[4],
					asistencias[5], cuadrillas[5],
					asistencias[6], cuadrillas[6],

					horasSemana[0],
					horasSemana[1],
					horasSemana[2],
					horasSemana[3],
					horasSemana[4],
					horasSemana[5],
					horasSemana[6],

					usuario);

				if (!guardado)
				{
					MessageBox.Show(
						$"No se pudo guardar la asistencia del empleado {idEmployee}.",
						"Error al guardar",
						MessageBoxButtons.OK,
						MessageBoxIcon.Error);

					return false;
				}
			}

			// ==========================================
			// APLICAR ELIMINACIONES PENDIENTES
			// ==========================================

			if (!AplicarEliminacionesPendientes())
				return false;

			MessageBox.Show(
				"La asistencia y las horas se guardaron correctamente.",
				"Asistencia",
				MessageBoxButtons.OK,
				MessageBoxIcon.Information);

			return true;
		}


		public int ObtenerEstadoCheckBox(DataGridViewRow fila, string columna)
		{
			object valor = fila.Cells[columna].Value;

			if (valor == null || valor == DBNull.Value)
				return 2;

			// Conservar los estados numéricos 0, 1 y 2.
			if (int.TryParse(valor.ToString(), out int estado))
			{
				if (estado == 0 || estado == 1 || estado == 2)
					return estado;
			}

			// Compatibilidad con valores booleanos.
			if (valor is bool marcado)
				return marcado ? 1 : 2;

			return 2;
		}

		public bool EmpleadoYaTieneAsistencia(string codigoEmpleado, DateTime fecha, string cSequencePer, string idCuadrilla, out string cuadrillaExistente)
		{
			cuadrillaExistente = "";

			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(
					"sp_ValidarAsistenciaEmpleadoDia",
					sql.cnn))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					cmd.Parameters.Add(
						"@id_employee",
						SqlDbType.Char,
						6).Value = codigoEmpleado;

					cmd.Parameters.Add(
						"@c_sequence_per",
						SqlDbType.VarChar).Value = cSequencePer;

					cmd.Parameters.Add(
						"@fecha",
						SqlDbType.Date).Value = fecha.Date;

					cmd.Parameters.Add(
						"@id_workGroup",
						SqlDbType.Char,
						4).Value = idCuadrilla;

					object resultado = cmd.ExecuteScalar();

					if (resultado != null &&
						resultado != DBNull.Value)
					{
						cuadrillaExistente =
							resultado.ToString().Trim();

						return true;
					}
				}

				return false;
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al validar la asistencia del empleado:\n\n" +
					ex.Message,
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

		public DataTable CargarAsistenciaSemanal(string cSequencePer, DateTime fechaInicio, DateTime fechaFin)
		{
			DataTable dt = new DataTable();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand("dbo.sp_GetAsistenciaSemanal", sql.cnn))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					cmd.Parameters.Add("@c_sequence_per", SqlDbType.Char, 2)
						.Value = cSequencePer;

					cmd.Parameters.Add("@d_startDate_per", SqlDbType.Date)
						.Value = fechaInicio.Date;

					cmd.Parameters.Add("@d_endDate_per", SqlDbType.Date)
						.Value = fechaFin.Date;

					using (SqlDataAdapter da = new SqlDataAdapter(cmd))
					{
						da.Fill(dt);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al cargar la asistencia semanal:\n\n" + ex.Message,
					"Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);

				return null;
			}
			finally
			{
				sql.CloseConectionWrite();
			}

			return dt;
		}




		public void DgvAsistencia_CellPainting(
			object sender,
			DataGridViewCellPaintingEventArgs e)
		{
			if (e.RowIndex < 0 || e.ColumnIndex < 0)
				return;

			DataGridView dgv = sender as DataGridView;

			if (dgv == null)
				return;

			string[] dias =
			{
				"Vie", "Sab", "Dom", "Lun",
				"Mar", "Mie", "Jue"
			};

			string columna = dgv.Columns[e.ColumnIndex].Name;

			if (!dias.Contains(columna))
				return;

			DataGridViewCell celda =
				dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];

			object valor = celda.Value;

			// ==========================================
			// OBTENER ESTADO
			// 1 = Asistencia
			// 0 = Falta
			// 2 = Vacío
			// ==========================================

			int estado = 2;

			if (valor != null && valor != DBNull.Value)
			{
				if (int.TryParse(valor.ToString(), out int numero))
				{
					if (numero == 0 || numero == 1 || numero == 2)
						estado = numero;
				}
				else if (valor is bool marcado)
				{
					estado = marcado ? 1 : 2;
				}
			}

			// ==========================================
			// DIBUJAR FONDO RESPETANDO SELECCIÓN
			// ==========================================

			bool seleccionada =
				dgv.Rows[e.RowIndex].Selected ||
				celda.Selected;

			if (seleccionada)
			{
				using (SolidBrush brocha = new SolidBrush(
					celda.InheritedStyle.SelectionBackColor))
				{
					e.Graphics.FillRectangle(
						brocha,
						e.CellBounds);
				}
			}
			else
			{
				e.PaintBackground(e.ClipBounds, true);
			}

			// Dibujar los bordes.
			e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);

			// ==========================================
			// DIBUJAR SÍMBOLO
			// ==========================================

			string simbolo = estado switch
			{
				1 => "✓",
				0 => "✗",
				_ => "□"
			};

			Color color = estado switch
			{
				1 => Color.Green,
				0 => Color.Red,
				_ => Color.Gray
			};

			// Mostrar candado si la celda está bloqueada.
			if (celda.ReadOnly && estado != 0)
			{
				simbolo = "🔒";
				color = Color.Gray;
			}

			using (Font fuente = new Font(
				"Segoe UI",
				12,
				FontStyle.Bold))
			{
				TextRenderer.DrawText(
					e.Graphics,
					simbolo,
					fuente,
					e.CellBounds,
					color,
					TextFormatFlags.HorizontalCenter |
					TextFormatFlags.VerticalCenter |
					TextFormatFlags.NoPadding);
			}

			// ==========================================
			// CONSERVAR PREFIJO DE ASISTENCIA
			// ==========================================

			string prefijo = celda.Tag?.ToString() ?? "";

			if (!string.IsNullOrWhiteSpace(prefijo))
			{
				System.Drawing.Rectangle zonaPrefijo =
					new System.Drawing.Rectangle(
						e.CellBounds.X + e.CellBounds.Width / 2 + 10,
						e.CellBounds.Y,
						e.CellBounds.Width / 2 - 14,
						e.CellBounds.Height);

				TextRenderer.DrawText(
					e.Graphics,
					prefijo,
					celda.InheritedStyle.Font,
					zonaPrefijo,
					seleccionada
						? celda.InheritedStyle.SelectionForeColor
						: celda.InheritedStyle.ForeColor,
					TextFormatFlags.Left |
					TextFormatFlags.VerticalCenter);
			}

			e.Handled = true;
		}


		public List<string> ObtenerEmpleadosSeleccionados()
		{
			List<string> empleados = new List<string>();

			foreach (DataGridViewRow fila in _frmA.dgvAsistencia.Rows)
			{
				if (fila.IsNewRow)
					continue;

				bool seleccionado = false;

				if (fila.Cells["Seleccionar"].Value != null)
				{
					seleccionado = Convert.ToBoolean(
						fila.Cells["Seleccionar"].Value);
				}

				if (seleccionado)
				{
					string codigo = fila.Cells["Codigo"].Value?.ToString();

					if (!string.IsNullOrWhiteSpace(codigo))
					{
						empleados.Add(codigo.Trim());
					}
				}
			}

			return empleados;
		}
		public void ConfigurarGridCAL()
		{
			DataGridView dgv = _frmA.dgvCAL;

			dgv.Columns.Clear();
			dgv.AutoGenerateColumns = false;
			dgv.AllowUserToAddRows = false;
			dgv.ReadOnly = true;
			dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

			// Datos del empleado
			dgv.Columns.Add("Codigo", "Código");
			dgv.Columns["Codigo"].DataPropertyName = "Codigo";

			dgv.Columns.Add("Empleado", "Empleado");
			dgv.Columns["Empleado"].DataPropertyName = "Empleado";

			// Los días los agregaremos dinámicamente
		}
		public void CargarCAL()
		{
			SQLControl sql = new SQLControl();

			try
			{
				if (_frmA.cboSemana.SelectedItem == null)
					return;

				if (_frmA.cboCuadrilla.SelectedValue == null)
					return;

				DataRowView semana =
					_frmA.cboSemana.SelectedItem as DataRowView;

				if (semana == null)
					return;

				string secuencia =
					semana["c_sequence_per"].ToString().Trim();

				DateTime fechaInicio =
					Convert.ToDateTime(
						semana["d_startDate_per"]);

				DateTime fechaFin =
					Convert.ToDateTime(
						semana["d_endDate_per"]);

				string cuadrilla =
					_frmA.cboCuadrilla.SelectedValue
					.ToString()
					.Trim();

				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(
					"sp_GetEmployeeAttendenceWeeklyCAL",
					sql.cnn))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					cmd.Parameters.Add(
						"@c_sequence_per",
						SqlDbType.Char,
						2).Value = secuencia;

					cmd.Parameters.Add(
						"@d_startDate_per",
						SqlDbType.Date).Value = fechaInicio.Date;

					cmd.Parameters.Add(
						"@d_endDate_per",
						SqlDbType.Date).Value = fechaFin.Date;

					cmd.Parameters.Add(
						"@id_workGroup",
						SqlDbType.Char,
						4).Value = cuadrilla;

					using (SqlDataAdapter da =
						new SqlDataAdapter(cmd))
					{
						DataTable dt = new DataTable();

						da.Fill(dt);

						MostrarCAL(dt, fechaInicio, fechaFin);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al cargar los registros de lote y actividad:\n\n" +
					ex.Message,
					"Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
		public bool ExisteAsistenciaEnLaSemana(
	string idCuadrilla,
	string secuenciaSemana,
	DateTime fechaInicio,
	DateTime fechaFin)
		{
			SQLControl sql = new SQLControl();

			try
			{
				string query = @"
            SELECT COUNT(*)
            FROM dbo.Nom_EmployeeAttendanceWeekly
            WHERE c_sequence_per = @secuenciaSemana
              AND d_startDate_per = @fechaInicio
              AND d_endDate_per = @fechaFin
              AND (
                    (id_workGroup_vie = @idCuadrilla AND c_vie = 1)
                 OR (id_workGroup_sab = @idCuadrilla AND c_sab = 1)
                 OR (id_workGroup_dom = @idCuadrilla AND c_dom = 1)
                 OR (id_workGroup_lun = @idCuadrilla AND c_lun = 1)
                 OR (id_workGroup_mar = @idCuadrilla AND c_mar = 1)
                 OR (id_workGroup_mie = @idCuadrilla AND c_mie = 1)
                 OR (id_workGroup_jue = @idCuadrilla AND c_jue = 1)
              );
        ";

				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				{
					cmd.CommandType = CommandType.Text;

					cmd.Parameters.Add(
						"@idCuadrilla",
						SqlDbType.Char,
						4).Value = idCuadrilla;

					cmd.Parameters.Add(
						"@secuenciaSemana",
						SqlDbType.Char,
						2).Value = secuenciaSemana;

					cmd.Parameters.Add(
						"@fechaInicio",
						SqlDbType.Date).Value = fechaInicio.Date;

					cmd.Parameters.Add(
						"@fechaFin",
						SqlDbType.Date).Value = fechaFin.Date;

					int total = Convert.ToInt32(
						cmd.ExecuteScalar());

					return total > 0;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al validar la asistencia:\n\n" + ex.Message,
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
		private void MostrarCAL(DataTable dt, DateTime fechaInicio, DateTime fechaFin)
		{
			DataGridView dgv = _frmA.dgvCAL;

			dgv.Columns.Clear();
			dgv.Rows.Clear();

			dgv.AutoGenerateColumns = false;
			dgv.AllowUserToAddRows = false;
			dgv.ReadOnly = true;

			dgv.BackgroundColor = Color.White;
			dgv.BorderStyle = BorderStyle.None;

			dgv.EnableHeadersVisualStyles = false;

			// ==========================================
			// COLUMNAS FIJAS
			// ==========================================

			dgv.Columns.Add("Codigo", "Código");
			dgv.Columns.Add("Empleado", "Empleado");

			// ==========================================
			// COLUMNAS DE LOS DÍAS
			// ==========================================

			for (DateTime fecha = fechaInicio;
				 fecha <= fechaFin;
				 fecha = fecha.AddDays(1))
			{
				string nombreColumna =
					fecha.ToString("yyyyMMdd");

				dgv.Columns.Add(
					nombreColumna,
					fecha.ToString(
						"ddd dd",
						new System.Globalization.CultureInfo("es-MX")
					));
			}

			// ==========================================
			// AGRUPAR POR EMPLEADO
			// ==========================================

			var empleados = dt.AsEnumerable()
				.GroupBy(row =>
					row["Codigo"].ToString().Trim());

			foreach (var grupo in empleados)
			{
				DataRow primeraFila = grupo.First();

				int indice = dgv.Rows.Add();

				// ==========================================
				// CÓDIGO
				// ==========================================

				dgv.Rows[indice]
					.Cells["Codigo"]
					.Value =
					primeraFila["Codigo"]
						.ToString()
						.Trim();

				// ==========================================
				// EMPLEADO
				// ==========================================

				dgv.Rows[indice]
					.Cells["Empleado"]
					.Value =
					primeraFila["Empleado"]
						.ToString()
						.Trim();

				// ==========================================
				// RECORRER REGISTROS DEL EMPLEADO
				// ==========================================

				foreach (DataRow row in grupo)
				{
					DateTime fecha =
						Convert.ToDateTime(
							row["Fecha"]).Date;

					string nombreColumna =
						fecha.ToString("yyyyMMdd");

					// ======================================
					// CUADRILLA
					// ======================================

					string cuadrilla =
						row["Cuadrilla"] == DBNull.Value
							? ""
							: row["Cuadrilla"]
								.ToString()
								.Trim();

					// ======================================
					// ACTIVIDAD
					// ======================================

					string actividad =
						row["Actividad"] == DBNull.Value
							? ""
							: row["Actividad"]
								.ToString()
								.Trim();

					// ======================================
					// LOTE
					// ======================================

					string lote =
						row["Lote"] == DBNull.Value
							? ""
							: row["Lote"]
								.ToString()
								.Trim();

					// ======================================
					// ARMAR TEXTO
					// ======================================

					string texto = "";

					// Solo nombre de cuadrilla
					if (!string.IsNullOrWhiteSpace(cuadrilla))
					{
						texto += cuadrilla;
					}

					// Código + nombre de actividad
					if (!string.IsNullOrWhiteSpace(actividad))
					{
						if (texto != "")
							texto += "\r\n";

						texto += actividad;
					}

					// Código + nombre de lote
					if (!string.IsNullOrWhiteSpace(lote))
					{
						if (texto != "")
							texto += "\r\n";

						texto += lote;
					}

					// ======================================
					// COLOCAR EN EL DÍA
					// ======================================

					if (dgv.Columns.Contains(nombreColumna))
					{
						dgv.Rows[indice]
							.Cells[nombreColumna]
							.Value = texto;
					}
				}
			}

			// ==========================================
			// CONFIGURACIÓN GENERAL
			// ==========================================

			dgv.AutoSizeColumnsMode =
				DataGridViewAutoSizeColumnsMode.Fill;

			dgv.EnableHeadersVisualStyles = false;

			dgv.ColumnHeadersDefaultCellStyle.BackColor =
				Color.FromArgb(22, 32, 45);

			dgv.ColumnHeadersDefaultCellStyle.ForeColor =
				Color.White;

			dgv.ColumnHeadersDefaultCellStyle.Font =
				new Font(
					"Segoe UI",
					9F,
					FontStyle.Bold);

			dgv.ColumnHeadersDefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor =
				Color.FromArgb(22, 32, 45);

			dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor =
				Color.White;

			dgv.ColumnHeadersHeight = 35;

			// ==========================================
			// ENCABEZADOS
			// ==========================================

			foreach (DataGridViewColumn columna in dgv.Columns)
			{
				columna.HeaderCell.Style.BackColor =
					Color.FromArgb(22, 32, 45);

				columna.HeaderCell.Style.ForeColor =
					Color.White;

				columna.HeaderCell.Style.Font =
					new Font(
						"Segoe UI",
						9F,
						FontStyle.Bold);

				columna.HeaderCell.Style.Alignment =
					DataGridViewContentAlignment.MiddleCenter;
			}

			// ==========================================
			// CELDAS
			// ==========================================

			dgv.DefaultCellStyle.Font =
				new Font("Segoe UI", 9F);

			dgv.DefaultCellStyle.BackColor =
				Color.FromArgb(248, 249, 251);

			dgv.DefaultCellStyle.ForeColor =
				Color.FromArgb(40, 40, 40);

			dgv.DefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			dgv.DefaultCellStyle.SelectionBackColor =
				Color.FromArgb(190, 205, 222);

			dgv.DefaultCellStyle.SelectionForeColor =
				Color.Black;

			// ==========================================
			// FILAS ALTERNADAS
			// ==========================================

			dgv.AlternatingRowsDefaultCellStyle.BackColor =
				Color.FromArgb(238, 241, 245);

			// ==========================================
			// BORDES
			// ==========================================

			dgv.CellBorderStyle =
				DataGridViewCellBorderStyle.Single;

			dgv.GridColor =
				Color.LightGray;

			// ==========================================
			// ALTURA
			// ==========================================

			dgv.AutoSizeRowsMode =
				DataGridViewAutoSizeRowsMode.AllCells;

			dgv.RowTemplate.Height = 28;

			// ==========================================
			// CÓDIGO
			// ==========================================

			dgv.Columns["Codigo"].FillWeight = 45;

			dgv.Columns["Codigo"]
				.DefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			// ==========================================
			// EMPLEADO
			// ==========================================

			dgv.Columns["Empleado"].FillWeight = 120;

			dgv.Columns["Empleado"]
				.DefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleLeft;

			dgv.Columns["Empleado"]
				.DefaultCellStyle.Font =
				new Font(
					"Segoe UI",
					9F,
					FontStyle.Bold);

			// ==========================================
			// DÍAS
			// ==========================================

			foreach (DataGridViewColumn columna in dgv.Columns)
			{
				if (columna.Name == "Codigo" ||
					columna.Name == "Empleado")
					continue;

				columna.FillWeight = 75;

				columna.DefaultCellStyle.Alignment =
					DataGridViewContentAlignment.MiddleCenter;

				columna.DefaultCellStyle.WrapMode =
					DataGridViewTriState.True;
			}

			// ==========================================
			// FINAL
			// ==========================================

			dgv.ClearSelection();
			dgv.CurrentCell = null;
		}
		public void CargarDiasSemana()
		{
			_frmA.cboDia.Items.Clear();

			if (_frmA.cboSemana.SelectedIndex == -1)
				return;

			DataRow semana = ObtenerSemanaSeleccionada();

			if (semana == null)
				return;

			DateTime fechaInicio =
				Convert.ToDateTime(
					semana["d_startDate_per"]
				).Date;

			string[] dias =
			{
				"Vie",
				"Sab",
				"Dom",
				"Lun",
				"Mar",
				"Mie",
				"Jue"
			};

			for (int i = 0; i < 7; i++)
			{
				DateTime fecha = fechaInicio.AddDays(i);

				_frmA.cboDia.Items.Add(
					$"{dias[i]} {fecha:dd}"
				);
			}

			if (_frmA.cboDia.Items.Count > 0)
				_frmA.cboDia.SelectedIndex = 0;
		}
		public DataTable ObtenerActividadLoteDiaAnterior(string idCuadrilla, DateTime fechaAnterior)
		{
			DataTable dt = new DataTable();

			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(
					"sp_GetActividadLoteDiaAnterior",
					sql.cnn))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					cmd.Parameters.Add(
						"@id_workGroup",
						SqlDbType.Char,
						4)
						.Value = idCuadrilla;

					cmd.Parameters.Add(
						"@fechaAnterior",
						SqlDbType.Date)
						.Value = fechaAnterior.Date;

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
					"Error al consultar la actividad, lote y variedad:\n"
					+ ex.Message,
					"Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
			finally
			{
				sql.CloseConectionWrite();
			}

			return dt;
		}
		public bool GuardarActividadLoteDia(string idEmployee, string cSequencePer, DateTime fechaInicio, DateTime fechaFin, DateTime fecha, string idActivity, string idLot, string idVariety, string usuario)
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(
					"sp_UpdateActividadLoteDia",
					sql.cnn))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					cmd.Parameters.Add(
						"@id_employee",
						SqlDbType.Char,
						6)
						.Value = idEmployee;

					cmd.Parameters.Add(
						"@c_sequence_per",
						SqlDbType.Char,
						2)
						.Value = cSequencePer;

					cmd.Parameters.Add(
						"@d_startDate_per",
						SqlDbType.Date)
						.Value = fechaInicio.Date;

					cmd.Parameters.Add(
						"@d_endDate_per",
						SqlDbType.Date)
						.Value = fechaFin.Date;

					cmd.Parameters.Add(
						"@fecha",
						SqlDbType.Date)
						.Value = fecha.Date;

					cmd.Parameters.Add(
						"@id_activity",
						SqlDbType.Char,
						4)
						.Value =
							string.IsNullOrWhiteSpace(idActivity)
								? ""
								: idActivity;

					cmd.Parameters.Add(
						"@id_lot",
						SqlDbType.Char,
						4)
						.Value =
							string.IsNullOrWhiteSpace(idLot)
								? ""
								: idLot;

					// ==========================================
					// VARIEDAD
					// ==========================================

					cmd.Parameters.Add(
						"@id_variety",
						SqlDbType.Char,
						2)
						.Value =
							string.IsNullOrWhiteSpace(idVariety)
								? ""
								: idVariety;

					cmd.Parameters.Add(
						"@user",
						SqlDbType.VarChar,
						100)
						.Value = usuario ?? "";

					cmd.ExecuteNonQuery();
				}

				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al guardar actividad, lote y variedad:\n"
					+ ex.Message,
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
		public void JalarActividadLotePorDia()
		{
			string idCuadrilla =
				_frmA.cboCuadrilla.SelectedValue.ToString().Trim();

			DataRow semana = ObtenerSemanaSeleccionada();

			if (semana == null)
				return;

			string secuencia =
				semana["c_sequence_per"].ToString().Trim();

			DateTime fechaInicio =
				Convert.ToDateTime(
					semana["d_startDate_per"]).Date;

			DateTime fechaFin =
				Convert.ToDateTime(
					semana["d_endDate_per"]).Date;

			// Día seleccionado
			int indiceDia = _frmA.cboDia.SelectedIndex;

			DateTime fechaSeleccionada =
				fechaInicio.AddDays(indiceDia);

			// Día anterior
			DateTime fechaAnterior =
				fechaSeleccionada.AddDays(-1);

			// Si selecciona viernes, no hay día anterior
			if (indiceDia == 0)
			{
				MessageBox.Show(
					"El viernes no tiene un día anterior dentro de esta semana.",
					"Información",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);

				return;
			}

			// Obtener actividad, lote y variedad del día anterior
			DataTable dt =
				ObtenerActividadLoteDiaAnterior(
					idCuadrilla,
					fechaAnterior);

			if (dt.Rows.Count == 0)
			{
				MessageBox.Show(
					"No se encontró actividad y lote del día anterior.",
					"Información",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);

				return;
			}

			bool todoGuardado = true;

			foreach (DataRow row in dt.Rows)
			{
				string idEmployee =
					row["id_employee"].ToString().Trim();

				string idActivity =
					row["id_activity"]?.ToString().Trim();

				string idLot =
					row["id_lot"]?.ToString().Trim();

				string idVariety =
					row["id_variety"]?.ToString().Trim();

				// Guardar solamente si existe actividad o lote
				if (string.IsNullOrWhiteSpace(idActivity) &&
					string.IsNullOrWhiteSpace(idLot))
				{
					continue;
				}

				bool guardado =
					GuardarActividadLoteDia(
						idEmployee,
						secuencia,
						fechaInicio,
						fechaFin,
						fechaSeleccionada,
						idActivity,
						idLot,
						idVariety,
						User.GetUserName());

				if (!guardado)
				{
					todoGuardado = false;
					break;
				}
			}

			// SOLO después de guardar correctamente
			if (todoGuardado)
			{
				CargarCAL();

				MessageBox.Show(
					"Actividad, lote y variedad cargados correctamente.",
					"Información",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);
			}
		}
		public DataTable CargarEmpleadosSinCuadrilla(DateTime fechaInicio, DateTime fechaFin)
		{
			DataTable dt = new DataTable();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand("dbo.sp_EmpleadosSinCuadrilla", sql.cnn))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					cmd.Parameters.Add("@fechaInicio", SqlDbType.Date).Value = fechaInicio.Date;
					cmd.Parameters.Add("@fechaFin", SqlDbType.Date).Value = fechaFin.Date;

					using (SqlDataAdapter da = new SqlDataAdapter(cmd))
					{
						da.Fill(dt);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar empleados sin cuadrilla:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return null;
			}
			finally
			{
				sql.CloseConectionWrite();
			}

			return dt;
		}
		public DataTable ObtenerActividadSemanaAnterior(string idCuadrilla, DateTime fechaInicioAnterior, DateTime fechaFinAnterior)
		{
			DataTable dt = new DataTable();

			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(
					"sp_JalarActividadSemanaAnterior",
					sql.cnn))
				{
					cmd.CommandType =
						CommandType.StoredProcedure;

					cmd.Parameters.Add(
						"@id_workGroup",
						SqlDbType.Char,
						4).Value =
						idCuadrilla;

					cmd.Parameters.Add(
						"@fechaInicioAnterior",
						SqlDbType.Date).Value =
						fechaInicioAnterior.Date;

					cmd.Parameters.Add(
						"@fechaFinAnterior",
						SqlDbType.Date).Value =
						fechaFinAnterior.Date;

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
					"Error al consultar la actividad de la semana anterior:\n" +
					ex.Message,
					"Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
			finally
			{
				sql.CloseConectionWrite();
			}

			return dt;
		}
		public bool GuardarSoloActividadDia(string idEmployee, string cSequencePer, DateTime fechaInicio, DateTime fechaFin, DateTime fecha, string idActivity, string usuario)
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(
					"sp_UpdateSoloActividadDia",
					sql.cnn))
				{
					cmd.CommandType =
						CommandType.StoredProcedure;

					cmd.Parameters.Add(
						"@id_employee",
						SqlDbType.Char,
						6).Value =
						idEmployee;

					cmd.Parameters.Add(
						"@c_sequence_per",
						SqlDbType.Char,
						2).Value =
						cSequencePer;

					cmd.Parameters.Add(
						"@d_startDate_per",
						SqlDbType.Date).Value =
						fechaInicio.Date;

					cmd.Parameters.Add(
						"@d_endDate_per",
						SqlDbType.Date).Value =
						fechaFin.Date;

					cmd.Parameters.Add(
						"@fecha",
						SqlDbType.Date).Value =
						fecha.Date;

					cmd.Parameters.Add(
						"@id_activity",
						SqlDbType.Char,
						4).Value =
						idActivity;

					cmd.Parameters.Add(
						"@user",
						SqlDbType.VarChar,
						100).Value =
						usuario ?? "";

					cmd.ExecuteNonQuery();
				}

				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al guardar la actividad:\n" +
					ex.Message,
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
		public void JalarActividadSemanaAnterior()
		{
			if (_frmA.cboCuadrilla.SelectedIndex == -1)
				return;

			if (_frmA.cboSemana.SelectedIndex == -1)
				return;

			string idCuadrilla =
				_frmA.cboCuadrilla.SelectedValue
				.ToString()
				.Trim();

			DataRow semana =
				ObtenerSemanaSeleccionada();

			if (semana == null)
				return;

			string secuencia =
				semana["c_sequence_per"]
				.ToString()
				.Trim();

			DateTime fechaInicio =
				Convert.ToDateTime(
					semana["d_startDate_per"]).Date;

			DateTime fechaFin =
				Convert.ToDateTime(
					semana["d_endDate_per"]).Date;

			// ==========================================
			// SEMANA ANTERIOR
			// ==========================================

			DateTime fechaInicioAnterior =
				fechaInicio.AddDays(-7);

			DateTime fechaFinAnterior =
				fechaFin.AddDays(-7);

			// ==========================================
			// CONSULTAR TODA LA SEMANA ANTERIOR
			// ==========================================

			DataTable dt =
				ObtenerActividadSemanaAnterior(
					idCuadrilla,
					fechaInicioAnterior,
					fechaFinAnterior);

			if (dt.Rows.Count == 0)
			{
				MessageBox.Show(
					"No se encontró actividad en la semana anterior.",
					"Información",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);

				return;
			}

			int empleadosProcesados = 0;

			// ==========================================
			// RECORRER EMPLEADOS
			// ==========================================

			foreach (DataRow row in dt.Rows)
			{
				string idEmployee =
					row["id_employee"]
					.ToString()
					.Trim();

				// ======================================
				// VIE
				// ======================================

				string actividadVie =
					row["id_activity_vie"]?
					.ToString()
					.Trim();

				if (!string.IsNullOrWhiteSpace(actividadVie))
				{
					GuardarSoloActividadDia(
						idEmployee,
						secuencia,
						fechaInicio,
						fechaFin,
						fechaInicio,
						actividadVie,
						User.GetUserName());
				}

				// ======================================
				// SAB
				// ======================================

				string actividadSab =
					row["id_activity_sab"]?
					.ToString()
					.Trim();

				if (!string.IsNullOrWhiteSpace(actividadSab))
				{
					GuardarSoloActividadDia(
						idEmployee,
						secuencia,
						fechaInicio,
						fechaFin,
						fechaInicio.AddDays(1),
						actividadSab,
						User.GetUserName());
				}

				// ======================================
				// DOM
				// ======================================

				string actividadDom =
					row["id_activity_dom"]?
					.ToString()
					.Trim();

				if (!string.IsNullOrWhiteSpace(actividadDom))
				{
					GuardarSoloActividadDia(
						idEmployee,
						secuencia,
						fechaInicio,
						fechaFin,
						fechaInicio.AddDays(2),
						actividadDom,
						User.GetUserName());
				}

				// ======================================
				// LUN
				// ======================================

				string actividadLun =
					row["id_activity_lun"]?
					.ToString()
					.Trim();

				if (!string.IsNullOrWhiteSpace(actividadLun))
				{
					GuardarSoloActividadDia(
						idEmployee,
						secuencia,
						fechaInicio,
						fechaFin,
						fechaInicio.AddDays(3),
						actividadLun,
						User.GetUserName());
				}

				// ======================================
				// MAR
				// ======================================

				string actividadMar =
					row["id_activity_mar"]?
					.ToString()
					.Trim();

				if (!string.IsNullOrWhiteSpace(actividadMar))
				{
					GuardarSoloActividadDia(
						idEmployee,
						secuencia,
						fechaInicio,
						fechaFin,
						fechaInicio.AddDays(4),
						actividadMar,
						User.GetUserName());
				}

				// ======================================
				// MIE
				// ======================================

				string actividadMie =
					row["id_activity_mie"]?
					.ToString()
					.Trim();

				if (!string.IsNullOrWhiteSpace(actividadMie))
				{
					GuardarSoloActividadDia(
						idEmployee,
						secuencia,
						fechaInicio,
						fechaFin,
						fechaInicio.AddDays(5),
						actividadMie,
						User.GetUserName());
				}

				// ======================================
				// JUE
				// ======================================

				string actividadJue =
					row["id_activity_jue"]?
					.ToString()
					.Trim();

				if (!string.IsNullOrWhiteSpace(actividadJue))
				{
					GuardarSoloActividadDia(
						idEmployee,
						secuencia,
						fechaInicio,
						fechaFin,
						fechaInicio.AddDays(6),
						actividadJue,
						User.GetUserName());
				}

				empleadosProcesados++;
			}

			// ==========================================
			// RECARGAR dgvCAL
			// ==========================================

			CargarCAL();

			// Limpiar selección
			_frmA.dgvCAL.ClearSelection();
			_frmA.dgvCAL.CurrentCell = null;


			MessageBox.Show(
				"Se cargó la actividad de la semana anterior.",
				"Correcto",
				MessageBoxButtons.OK,
				MessageBoxIcon.Information);
		}

		private string ObtenerNombreCuadrilla(string idCuadrilla)
		{
			string nombre = idCuadrilla;

			try
			{
				sql.OpenConectionWrite();

				string query = @"
            SELECT v_nameWorkGroup
            FROM dbo.Nom_WorkGroup
            WHERE id_workGroup = @id_workGroup";

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				{
					cmd.Parameters.Add("@id_workGroup", SqlDbType.Char, 4)
						.Value = idCuadrilla.Trim();

					object resultado = cmd.ExecuteScalar();

					if (resultado != null && resultado != DBNull.Value)
						nombre = resultado.ToString().Trim();
				}
			}
			catch
			{
				// Si ocurre un error, se conserva el código.
			}
			finally
			{
				sql.CloseConectionWrite();
			}

			return nombre;
		}
		public DateTime ObtenerFechaDia(string dia)
		{
			DataRow semana = ObtenerSemanaSeleccionada();

			if (semana == null)
				throw new InvalidOperationException(
					"No hay una semana seleccionada.");

			DateTime fechaInicio =
				Convert.ToDateTime(semana["d_startDate_per"]).Date;

			string[] dias =
			{
		"Vie", "Sab", "Dom", "Lun",
		"Mar", "Mie", "Jue"
	};

			int indice = Array.IndexOf(dias, dia);

			if (indice < 0)
				throw new ArgumentException("Día no válido.");

			return fechaInicio.AddDays(indice);
		}
		public DataTable ObtenerTiposAsistenciaEmpleadoDia(
	string codigo,
	DateTime fecha)
		{
			DataTable dt = new DataTable();

			SQLControl conexion = new SQLControl();

			try
			{
				conexion.OpenConectionWrite();

				string query = @"
            SELECT
                A.id_attendance,
                A.id_attendanceType,
                T.v_name,
                T.v_prefix
            FROM SisUvex.dbo.Nom_Attendance_AS A
            INNER JOIN SisUvex.dbo.Nom_AttendanceType T
                ON A.id_attendanceType = T.id_attendanceType
            WHERE A.id_employee = @empleado
              AND A.d_attendance >= @fecha
              AND A.d_attendance < DATEADD(DAY, 1, @fecha);";

				using (SqlCommand cmd = new SqlCommand(query, conexion.cnn))
				{
					cmd.Parameters.Add("@empleado", SqlDbType.Char, 6)
						.Value = codigo;

					cmd.Parameters.Add("@fecha", SqlDbType.Date)
						.Value = fecha.Date;

					using (SqlDataAdapter da = new SqlDataAdapter(cmd))
					{
						da.Fill(dt);
					}
				}
			}
			finally
			{
				conexion.CloseConectionWrite();
			}

			return dt;
		}
		private class EliminacionAsistenciaPendiente
		{
			public string CodigoEmpleado { get; set; }
			public DateTime Fecha { get; set; }
			public bool DesdeFecha { get; set; }
			public List<string> TiposAsistencia { get; set; }
		}
		public void AgregarEliminacionPendiente(
	string codigo,
	DateTime fecha,
	bool desdeFecha)
		{
			DataTable tipos = ObtenerTiposAsistenciaEmpleadoDia(
				codigo,
				fecha);

			if (tipos == null || tipos.Rows.Count == 0)
				return;

			List<string> idsTipos = tipos.AsEnumerable()
				.Select(r => r["id_attendanceType"].ToString().Trim())
				.Distinct()
				.ToList();

			eliminacionesPendientes.Add(
				new EliminacionAsistenciaPendiente
				{
					CodigoEmpleado = codigo,
					Fecha = fecha.Date,
					DesdeFecha = desdeFecha,
					TiposAsistencia = idsTipos
				});
		}
		private bool AplicarEliminacionesPendientes()
		{
			if (eliminacionesPendientes.Count == 0)
				return true;

			SQLControl conexion = new SQLControl();

			try
			{
				conexion.OpenConectionWrite();

				foreach (var pendiente in eliminacionesPendientes)
				{
					string parametros = string.Join(",",
						pendiente.TiposAsistencia
							.Select((tipo, i) => $"@tipo{i}"));

					string query = $@"
                DELETE FROM SisUvex.dbo.Nom_Attendance_AS
                WHERE id_employee = @empleado
                  AND d_attendance >= @fecha
                  {(pendiente.DesdeFecha
							? ""
							: "AND d_attendance < DATEADD(DAY, 1, @fecha)")}
                  AND id_attendanceType IN ({parametros});";

					using (SqlCommand cmd = new SqlCommand(query, conexion.cnn))
					{
						cmd.Parameters.Add("@empleado", SqlDbType.Char, 6)
							.Value = pendiente.CodigoEmpleado;

						cmd.Parameters.Add("@fecha", SqlDbType.Date)
							.Value = pendiente.Fecha.Date;

						for (int i = 0;
							 i < pendiente.TiposAsistencia.Count;
							 i++)
						{
							cmd.Parameters.Add(
								$"@tipo{i}", SqlDbType.VarChar, 10)
								.Value = pendiente.TiposAsistencia[i];
						}

						cmd.ExecuteNonQuery();
					}
				}

				eliminacionesPendientes.Clear();
				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al eliminar los registros especiales:\n" + ex.Message,
					"Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);

				return false;
			}
			finally
			{
				conexion.CloseConectionWrite();
			}
		}

		public bool ActualizarHoraDia(
			string cSequencePer,
			DateTime fechaInicio,
			DateTime fechaFin,
			string idEmployee,
			string idCuadrilla,
			string dia,
			string horas)
		{
			try
			{
				sql.OpenConectionWrite();

				using (SqlCommand cmd = new SqlCommand(
					"sp_UpdateHorasAsistenciaDia", sql.cnn))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					cmd.Parameters.Add("@c_sequence_per", SqlDbType.Char, 2)
						.Value = cSequencePer;

					cmd.Parameters.Add("@d_startDate_per", SqlDbType.Date)
						.Value = fechaInicio.Date;

					cmd.Parameters.Add("@d_endDate_per", SqlDbType.Date)
						.Value = fechaFin.Date;

					cmd.Parameters.Add("@id_employee", SqlDbType.Char, 6)
						.Value = idEmployee;

					cmd.Parameters.Add("@id_workGroup", SqlDbType.Char, 4)
						.Value = idCuadrilla;

					cmd.Parameters.Add("@dia", SqlDbType.VarChar, 3)
						.Value = dia;

					cmd.Parameters.Add("@hour", SqlDbType.Char, 1)
						.Value = horas;

					cmd.ExecuteNonQuery();
				}

				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error al actualizar horas");
				return false;
			}
			finally
			{
				sql.CloseConectionWrite();
			}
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

			_frmA.cboPeriodo.DataSource = null;

			_frmA.cboPeriodo.DisplayMember =
				"PeriodoMostrar";

			_frmA.cboPeriodo.ValueMember =
				"c_codigo_tem";

			_frmA.cboPeriodo.DataSource = dt;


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
				_frmA.cboPeriodo.SelectedValue =
					periodoActual["c_codigo_tem"].ToString().Trim();
			}
			else
			{
				_frmA.cboPeriodo.SelectedIndex = -1;
			}
		}
	}
}


		