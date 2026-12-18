using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Presentation;
using iText.Kernel.Pdf;
using SisUvex.Catalogos.Metods.Controls;
using SisUvex.Catalogos.Metods.DataGridViews;
using SisUvex.Catalogos.Metods.Querys;
using SisUvex.Catalogos.Nom_Deducciones;
using System.Drawing;
using System.Windows.Forms;
using SisUvex.Nomina.Conceptos_Ingresos_Diversos;

namespace SisUvex.Catalogos.Nom_deduciones_y_Prestamos
{
	internal class ClsDeduccionyPrestamo
	{
		public FrmDeduccionPrestamo frmDP;
		public FrmPrincipal frm;
		DataTable dtCatalog;
		ClsControls controlList;
		ClsDGVCatalog? dgv;
		public ClsDeducciones entity;
		public bool IsAddOrModify = true, IsAddUpdate = false, IsModifyUpdate = false;
		public string? idAddModify;
		private string queryCatalog = @"
    SELECT 
        p.id_deduccionprestamo AS [Código],
        p.c_codigo_emp AS [Empleado],

        CONCAT(
            e.v_name, ' ',
            e.v_lastNamePat, ' ',
            e.v_lastNameMat
					) AS [Nombre del empleado],

					CONCAT(
						p.id_deduccion,
						' - ',
						d.v_descripcion_ded
					) AS [Tipo de deducción],

					p.d_aplicacion AS [Fecha de aplicación],
					p.n_saldoinicial AS [Saldo inicial],

					ISNULL(a.TotalAbonado, 0) AS [Total abonado],
					ISNULL(a.TotalCondonado, 0) AS [Total condonado],

					p.n_saldoActual AS [Saldo actual],
					p.n_importeperiodico AS [Importe periódico],
					p.c_activo AS [Activo],

					p.v_autoriza AS [Autoriza],
					p.v_motivo AS [Motivo],

					a.UltimoMovimiento AS [Último movimiento],

					p.userCreate AS [Usuario creación],
					p.dCreate AS [Fecha creación]

				FROM SisUvex.dbo.Nom_deduccionprestamo p

				INNER JOIN SisUvex.dbo.Nom_Deduccion d
					ON p.id_deduccion = d.id_deduccion

				INNER JOIN SisUvex.dbo.Nom_Employees e
					ON p.c_codigo_emp = e.id_employee

				LEFT JOIN
				(
					SELECT
						id_deduccionprestamo,

						SUM(
							CASE
								WHEN ISNULL(c_esPrestamoCondonado, '0') = '0'
								THEN ISNULL(n_importeabonoprestamo, 0)
								ELSE 0
							END
						) AS TotalAbonado,

						SUM(
							CASE
								WHEN c_esPrestamoCondonado = '1'
								THEN ISNULL(n_importeabonoprestamo, 0)
								ELSE 0
							END
						) AS TotalCondonado,

						MAX(dCreate) AS UltimoMovimiento

					FROM SisUvex.dbo.Nom_deduccion_abonoprestamo

					GROUP BY id_deduccionprestamo

				) a
					ON p.id_deduccionprestamo = a.id_deduccionprestamo

				ORDER BY p.id_deduccionprestamo;";

		public string? id_deduccionprestamo { get; set; }
		public string? c_codigo_emp { get; set; }
		public string? id_deduccion { get; set; }
		public DateTime d_aplicacion { get; set; }

		public decimal n_saldoinicial { get; set; }
		public decimal n_saldoActual { get; set; }
		public decimal n_importeperiodico { get; set; }
		public decimal n_condonado { get; set; }

		public string? c_activo { get; set; }
		public string? v_autoriza { get; set; }
		public string? v_motivo { get; set; }

		public void BeginFormCat()
		{
			frm.clsDP ??= this;

			dtCatalog = ClsQuerysDB.GetDataTable(queryCatalog);

			dgv = new ClsDGVCatalog(frm.dgvPrestamos, dtCatalog);

			ConfigurarGridPrestamos();

			dgv.EnableUserLayout("catalogo.prestamos");
		}
		public void OpenFrmPrestamo()
		{
			IsAddOrModify = true;
			IsAddUpdate = false;
			idAddModify = null;

			frmDP = new FrmDeduccionPrestamo();
			frmDP.clsDP = this;

			frmDP.Text = "Añadir Préstamo";
			frmDP.lblTitulo.Text = "Agregar Préstamo";
			frmDP.lblSubtitulo.Text =
				"Captura los datos del préstamo y define sus condiciones de descuento.";

			if (frmDP.ShowDialog() == DialogResult.OK)
			{
				RefreshGrid();
			}
		}
		public void OpenFrmModifyPrestamo(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				MessageBox.Show("Seleccione un préstamo.");
				return;
			}

			IsAddOrModify = false;
			IsAddUpdate = false;
			idAddModify = id;

			frmDP = new FrmDeduccionPrestamo();
			frmDP.clsDP = this;

			frmDP.Text = "Modificar Préstamo";
			frmDP.lblTitulo.Text = "Modificar Préstamo";
			frmDP.lblSubtitulo.Text =
				"Modifica los datos del préstamo y actualiza sus condiciones de descuento.";

			frmDP.ShowDialog();
		}
		public void GenerarIdPrestamo()
		{
			string query = @"
        SELECT RIGHT(
            '0000000000' +
            CAST(
                COALESCE(
                    MAX(TRY_CAST(id_deduccionprestamo AS BIGINT)), 0
                ) + 1 AS VARCHAR(10)
            ), 10)
        FROM SisUvex.dbo.Nom_deduccionprestamo;";

			string nuevoId = ClsQuerysDB.GetData(query);

			frmDP.txbId.Text = nuevoId;
			frmDP.txbId.ReadOnly = true;
		}
		public void AddControlsToList()
		{
			controlList = new ClsControls();

			controlList.ChangeHeadMessage("Para guardar el préstamo debes:");

			controlList.Add(frmDP.txbCodigo, "Selecciona un empleado");
			controlList.Add(frmDP.cboTipoDeducion, "Selecciona el tipo de deducción");
			controlList.Add(frmDP.txbAutorizo, "Ingresa quién autoriza");
			controlList.Add(frmDP.nudInicial, "Ingresa el motivo del préstamo");
		}
		public void LoadControlsModify()
		{
			DataTable dt = ClsQuerysDB.GetDataTable(
				$"SELECT * FROM SisUvex.dbo.Nom_deduccionprestamo " +
				$"WHERE id_deduccionprestamo = '{idAddModify}'");

			if (dt.Rows.Count == 0) return;

			DataRow row = dt.Rows[0];

			frmDP.txbId.Text = row["id_deduccionprestamo"].ToString();
			frmDP.txbCodigo.Text = row["c_codigo_emp"].ToString();
			frmDP.cboTipoDeducion.SelectedValue = row["id_deduccion"].ToString();

			frmDP.dtpFechaAplicacion.Value = Convert.ToDateTime(row["d_aplicacion"]);

			frmDP.nudInicial.Value = Convert.ToDecimal(row["n_saldoinicial"]);
			frmDP.nudActual.Value = Convert.ToDecimal(row["n_saldoActual"]);
			frmDP.nudPeriodico.Value = Convert.ToDecimal(row["n_importeperiodico"]);
			frmDP.nudCondonado.Value = Convert.ToDecimal(row["n_condonado"]);

			frmDP.chkActivo.Checked = row["c_activo"].ToString() == "1";

			frmDP.txbAutorizo.Text = row["v_autoriza"].ToString();
			frmDP.txbMotivo.Text = row["v_motivo"].ToString();
		}
		public void SetEntity()
		{
			id_deduccionprestamo = frmDP.txbId.Text.Trim();

			c_codigo_emp = frmDP.txbCodigo.Text.Trim();

			id_deduccion = frmDP.cboTipoDeducion.SelectedValue?.ToString();

			d_aplicacion = frmDP.dtpFechaAplicacion.Value;

			n_saldoinicial = frmDP.nudInicial.Value;
			n_saldoActual = frmDP.nudActual.Value;
			n_importeperiodico = frmDP.nudPeriodico.Value;
			n_condonado = frmDP.nudCondonado.Value;

			c_activo = frmDP.chkActivo.Checked ? "1" : "0";

			v_autoriza = frmDP.txbAutorizo.Text.Trim();
			v_motivo = frmDP.txbMotivo.Text.Trim();
		}
		public void RefreshGrid()
		{
			dtCatalog = ClsQuerysDB.GetDataTable(queryCatalog);

			frm.dgvPrestamos.DataSource = null;
			frm.dgvPrestamos.DataSource = dtCatalog;

			ClsGridLayoutDgv.SetDataSource(
				frm.dgvPrestamos,
				dtCatalog,
				"catalogo.prestamos");

			// Aplicar el diseño al final
			ConfigurarGridPrestamos();

			frm.dgvPrestamos.AutoSizeColumnsMode =
				DataGridViewAutoSizeColumnsMode.Fill;

			frm.dgvPrestamos.Refresh();
		}
		public void AddProcedure()
		{
			SetEntity();

			var result = AddNomPrestamo();

			IsAddUpdate = result.Item1;

			idAddModify = id_deduccionprestamo;
		}

		public void ModifyProcedure()
		{
			SetEntity();

			var result = UpdateNomPrestamo();

			IsModifyUpdate = result.Item1;
		}
		public (bool, string) AddNomPrestamo()
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				string query = @"
            INSERT INTO SisUvex.dbo.Nom_deduccionprestamo
            (
                id_deduccionprestamo,
                c_codigo_emp,
                id_deduccion,
                d_aplicacion,
                n_saldoinicial,
                n_saldoActual,
                n_importeperiodico,
                n_condonado,
                c_activo,
                v_autoriza,
                v_motivo,
                userCreate,
                dCreate
            )
            VALUES
            (
                @id_deduccionprestamo,
                @c_codigo_emp,
                @id_deduccion,
                @d_aplicacion,
                @n_saldoinicial,
                @n_saldoActual,
                @n_importeperiodico,
                @n_condonado,
                @c_activo,
                @v_autoriza,
                @v_motivo,
                @userCreate,
                GETDATE()
            );";

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				{
					cmd.Parameters.AddWithValue("@id_deduccionprestamo", id_deduccionprestamo);
					cmd.Parameters.AddWithValue("@c_codigo_emp", c_codigo_emp);
					cmd.Parameters.AddWithValue("@id_deduccion", id_deduccion);
					cmd.Parameters.AddWithValue("@d_aplicacion", d_aplicacion);
					cmd.Parameters.AddWithValue("@n_saldoinicial", n_saldoinicial);
					cmd.Parameters.AddWithValue("@n_saldoActual", n_saldoActual);
					cmd.Parameters.AddWithValue("@n_importeperiodico", n_importeperiodico);
					cmd.Parameters.AddWithValue("@n_condonado", n_condonado);
					cmd.Parameters.AddWithValue("@c_activo", c_activo);
					cmd.Parameters.AddWithValue("@v_autoriza", v_autoriza);
					cmd.Parameters.AddWithValue("@v_motivo", v_motivo);
					cmd.Parameters.AddWithValue("@userCreate", Environment.UserName);

					int filas = cmd.ExecuteNonQuery();

					if (filas > 0)
						return (true, "Préstamo registrado correctamente.");

					return (false, "No se pudo registrar el préstamo.");
				}
			}
			catch (Exception ex)
			{
				return (false, "Error al registrar el préstamo: " + ex.Message);
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
		public (bool, string) UpdateNomPrestamo()
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				string query = @"
            UPDATE SisUvex.dbo.Nom_deduccionprestamo
            SET
                c_codigo_emp = @c_codigo_emp,
                id_deduccion = @id_deduccion,
                d_aplicacion = @d_aplicacion,
                n_saldoinicial = @n_saldoinicial,
                n_saldoActual = @n_saldoActual,
                n_importeperiodico = @n_importeperiodico,
                n_condonado = @n_condonado,
                c_activo = @c_activo,
                v_autoriza = @v_autoriza,
                v_motivo = @v_motivo,
                userUpdate = @userUpdate,
                dUpdate = GETDATE()
            WHERE id_deduccionprestamo = @id_deduccionprestamo;";

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				{
					cmd.Parameters.AddWithValue("@id_deduccionprestamo", id_deduccionprestamo);
					cmd.Parameters.AddWithValue("@c_codigo_emp", c_codigo_emp);
					cmd.Parameters.AddWithValue("@id_deduccion", id_deduccion);
					cmd.Parameters.AddWithValue("@d_aplicacion", d_aplicacion);
					cmd.Parameters.AddWithValue("@n_saldoinicial", n_saldoinicial);
					cmd.Parameters.AddWithValue("@n_saldoActual", n_saldoActual);
					cmd.Parameters.AddWithValue("@n_importeperiodico", n_importeperiodico);
					cmd.Parameters.AddWithValue("@n_condonado", n_condonado);
					cmd.Parameters.AddWithValue("@c_activo", c_activo);
					cmd.Parameters.AddWithValue("@v_autoriza", v_autoriza);
					cmd.Parameters.AddWithValue("@v_motivo", v_motivo);
					cmd.Parameters.AddWithValue("@userUpdate", Environment.UserName);

					int filas = cmd.ExecuteNonQuery();

					if (filas > 0)
						return (true, "Préstamo actualizado correctamente.");

					return (false, "No se encontró el préstamo para modificar.");
				}
			}
			catch (Exception ex)
			{
				return (false, "Error al modificar el préstamo: " + ex.Message);
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}


		public void ConfigurarGridPrestamos()
		{
			DataGridView grid = frm.dgvPrestamos;

			// ==========================================
			// CONFIGURACIÓN GENERAL
			// ==========================================

			grid.BackgroundColor = Color.White;
			grid.BorderStyle = BorderStyle.None;

			grid.CellBorderStyle =
				DataGridViewCellBorderStyle.SingleVertical;

			grid.GridColor = Color.FromArgb(215, 225, 235);

			grid.EnableHeadersVisualStyles = false;
			grid.RowHeadersVisible = false;

			grid.ReadOnly = true;
			grid.AllowUserToAddRows = false;
			grid.AllowUserToDeleteRows = false;
			grid.AllowUserToResizeRows = false;
			grid.MultiSelect = false;

			grid.SelectionMode =
				DataGridViewSelectionMode.FullRowSelect;

			grid.AutoSizeRowsMode =
				DataGridViewAutoSizeRowsMode.None;

			grid.AutoSizeColumnsMode =
				DataGridViewAutoSizeColumnsMode.Fill;

			grid.DefaultCellStyle.WrapMode =
				DataGridViewTriState.False;

			// ==========================================
			// ENCABEZADOS
			// ==========================================

			grid.ColumnHeadersDefaultCellStyle.BackColor =
				Color.FromArgb(35, 103, 149);

			grid.ColumnHeadersDefaultCellStyle.ForeColor =
				Color.White;

			grid.ColumnHeadersDefaultCellStyle.Font =
				new System.Drawing.Font(
					"Segoe UI", 9F, System.Drawing.FontStyle.Bold);

			grid.ColumnHeadersDefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			grid.ColumnHeadersDefaultCellStyle.SelectionBackColor =
				Color.FromArgb(35, 103, 149);

			grid.ColumnHeadersDefaultCellStyle.SelectionForeColor =
				Color.White;

			grid.ColumnHeadersHeight = 45;

			grid.ColumnHeadersHeightSizeMode =
				DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

			grid.ColumnHeadersBorderStyle =
				DataGridViewHeaderBorderStyle.None;

			// ==========================================
			// FILAS
			// ==========================================

			grid.DefaultCellStyle.BackColor = Color.White;

			grid.DefaultCellStyle.ForeColor =
				Color.FromArgb(45, 55, 65);

			grid.DefaultCellStyle.Font =
				new System.Drawing.Font(
					"Segoe UI", 9F, System.Drawing.FontStyle.Regular);

			grid.DefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			grid.DefaultCellStyle.SelectionBackColor =
				Color.FromArgb(205, 229, 245);

			grid.DefaultCellStyle.SelectionForeColor =
				Color.FromArgb(25, 65, 95);

			grid.DefaultCellStyle.Padding =
				new Padding(4, 0, 4, 0);

			// FILAS ALTERNADAS

			grid.AlternatingRowsDefaultCellStyle.BackColor =
				Color.FromArgb(239, 246, 251);

			grid.AlternatingRowsDefaultCellStyle.ForeColor =
				Color.FromArgb(45, 55, 65);

			grid.AlternatingRowsDefaultCellStyle.SelectionBackColor =
				Color.FromArgb(205, 229, 245);

			grid.AlternatingRowsDefaultCellStyle.SelectionForeColor =
				Color.FromArgb(25, 65, 95);

			grid.RowTemplate.Height = 38;

			// ==========================================
			// DISTRIBUCIÓN DE COLUMNAS
			// ==========================================

			string[] columnas =
			{
				"Código",
				"Empleado",
				"Tipo de deducción",
				"Fecha de aplicación",
				"Saldo inicial",
				"Saldo actual",
				"Importe periódico",
				"Condonado",
				"Autoriza",
				"Motivo",
				"Usuario creación",
				"Fecha creación"
			};

			float[] pesos =
			{
				1.15F,
				0.90F,
				1.15F,
				1.40F,
				1.05F,
				1.05F,
				1.15F,
				1.00F,
				0.90F,
				1.00F,
				1.10F,
				1.40F
			};

			for (int i = 0; i < columnas.Length; i++)
			{
				if (grid.Columns.Contains(columnas[i]))
				{
					grid.Columns[columnas[i]].FillWeight = pesos[i];

					grid.Columns[columnas[i]].MinimumWidth = 85;

					grid.Columns[columnas[i]].SortMode =
						DataGridViewColumnSortMode.Automatic;
				}
			}

			// ==========================================
			// ALINEACIÓN DE CÓDIGO Y EMPLEADO
			// ==========================================

			string[] columnasCentradas =
			{
				"Código",
				"Empleado",
				"Tipo de deducción"
			};

			foreach (string nombre in columnasCentradas)
			{
				if (grid.Columns.Contains(nombre))
				{
					grid.Columns[nombre].DefaultCellStyle.Alignment =
						DataGridViewContentAlignment.MiddleCenter;
				}
			}

			// ==========================================
			// ALINEACIÓN DE IMPORTES
			// ==========================================

			string[] columnasImporte =
			{
				"Saldo inicial",
				"Saldo actual",
				"Importe periódico",
				"Condonado"
			};

			foreach (string nombre in columnasImporte)
			{
				if (grid.Columns.Contains(nombre))
				{
					grid.Columns[nombre].DefaultCellStyle.Format = "N2";

					grid.Columns[nombre].DefaultCellStyle.Alignment =
						DataGridViewContentAlignment.MiddleRight;

					grid.Columns[nombre].DefaultCellStyle.Padding =
						new Padding(3, 0, 12, 0);
				}
			}

			// ==========================================
			// FORMATO DE FECHAS
			// ==========================================

			if (grid.Columns.Contains("Fecha de aplicación"))
			{
				grid.Columns["Fecha de aplicación"]
					.DefaultCellStyle.Format = "dd/MM/yyyy ";

				grid.Columns["Fecha de aplicación"]
					.DefaultCellStyle.Alignment =
						DataGridViewContentAlignment.MiddleCenter;
			}

			if (grid.Columns.Contains("Fecha creación"))
			{
				grid.Columns["Fecha creación"]
					.DefaultCellStyle.Format = "dd/MM/yyyy ";

				grid.Columns["Fecha creación"]
					.DefaultCellStyle.Alignment =
						DataGridViewContentAlignment.MiddleCenter;
			}

			// ==========================================
			// ALINEACIÓN DE TEXTOS
			// ==========================================

			string[] columnasTexto =
			{
				"Autoriza",
				"Motivo",
				"Usuario creación"
			};

			foreach (string nombre in columnasTexto)
			{
				if (grid.Columns.Contains(nombre))
				{
					grid.Columns[nombre].DefaultCellStyle.Alignment =
						DataGridViewContentAlignment.MiddleLeft;

					grid.Columns[nombre].DefaultCellStyle.Padding =
						new Padding(8, 0, 3, 0);
				}
			}

			// ==========================================
			// FINALIZAR CONFIGURACIÓN
			// ==========================================

			grid.ClearSelection();
		}
		public void AbrirFormularioAbono()
		{
			if (frm.dgvPrestamos.CurrentRow == null)
			{
				MessageBox.Show("Selecciona un préstamo.");
				return;
			}

			DataGridViewRow fila = frm.dgvPrestamos.CurrentRow;

			FrmRegistroAbono frmAbono = new FrmRegistroAbono();

			frmAbono.txbId.Text =
				fila.Cells["Código"].Value?.ToString();

			frmAbono.txbCodigo.Text =
				fila.Cells["Empleado"].Value?.ToString();

			frmAbono.txbNombre.Text =
				fila.Cells["Nombre del empleado"].Value?.ToString();

			frmAbono.txbActual.Text =
				Convert.ToDecimal(
					fila.Cells["Saldo actual"].Value
				).ToString("N2");

			frmAbono.ShowDialog();
		}
	}
}