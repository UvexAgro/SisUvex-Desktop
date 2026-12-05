using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using SisUvex.Catalogos.Metods;
using SisUvex.Catalogos.Metods.ComboBoxes;
using SisUvex.Catalogos.Metods.Controls;
using SisUvex.Catalogos.Metods.DataGridViews;
using SisUvex.Catalogos.Metods.Querys;
using static SisUvex.Catalogos.Metods.ClsObject;

namespace SisUvex.Catalogos.Nom_Deducciones
{
	public class ClsAddDeducciones
	{
		public FrmDeduccion frm;
		public FrmAddDeducciones frmAdd;
		ClsControls controlList;
		public bool IsAddOrModify = true, IsAddUpdate = false, IsModifyUpdate = false;
		public string? idAddModify;
		ClsDGVCatalog? dgv;
		DataTable dtCatalog;
		public ClsDeducciones entity;
		private string queryCatalog = @"
			SELECT 
				id_deduccion AS [Código],
				v_descripcion_ded AS [Descripción],
				c_prioridad AS [Prioridad],
				n_importefijo_ded AS [Importe fijo],
				c_codigo_cta AS [Cuenta contable],
				c_activo_ded AS [Activo]
			FROM SisUvex.dbo.Nom_Deduccion
			ORDER BY id_deduccion;";
		public void BeginFormCat()
		{
			frm.cls ??= this;

			dtCatalog = ClsQuerysDB.GetDataTable(queryCatalog);
			dgv = new ClsDGVCatalog(frm.dgvCatalog, dtCatalog);
<<<<<<< HEAD
			EstilizarGrid();
=======
			dgv.EnableUserLayout("catalogo.deduction");
>>>>>>> origin
		}

		public void OpenFrmDia()
		{
			IsAddOrModify = true;
			IsAddUpdate = false;
			idAddModify = null;

			frmAdd = new FrmAddDeducciones();
			frmAdd.cls = this;

			frmAdd.Text = "Añadir Deducción";
			frmAdd.lblTitulo.Text = "Agregar - Catálogo Deducciones";
			frmAdd.lblSub.Text = "Registro de nueva deducción";

			frmAdd.ShowDialog();
		}
		public void OpenFrmModify(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				MessageBox.Show("Seleccione una deducción.");
				return;
			}

			IsAddOrModify = false;
			idAddModify = id;

			frmAdd = new FrmAddDeducciones();
			frmAdd.cls = this;

			frmAdd.Text = "Modificar Deducción";
			frmAdd.lblTitulo.Text = "Modificar - Catálogo Deducciones";
			frmAdd.lblSub.Text = "Modificar información de la deducción";

			frmAdd.ShowDialog();
		}
		public void BeginFormAdd()
		{
			AddControlsToList();

			if (IsAddOrModify)
			{
				frmAdd.txbId.Text = ClsQuerysDB.GetData(@"
            SELECT RIGHT('00' + CAST(
                COALESCE(MAX(TRY_CAST(id_deduccion AS INT)), 0) + 1
                AS VARCHAR(10)), 2)
            FROM SisUvex.dbo.Nom_Deduccion");
			}
			else
			{
				LoadControlsModify();
			}
		}
		public void AddControlsToList()
		{
			controlList = new ClsControls();

			controlList.ChangeHeadMessage("Para guardar la deducción debes:");

			controlList.Add(frmAdd.txbDescripccion, "Ingresa una descripción");
			controlList.Add(frmAdd.txbPrioridad, "Ingresa una prioridad");
			controlList.Add(frmAdd.txbCuenta, "Selecciona una cuenta contable");
		}
		public void LoadControlsModify()
		{
			DataTable dt = ClsQuerysDB.GetDataTable(
				$"SELECT * FROM SisUvex.dbo.Nom_Deduccion " +
				$"WHERE id_deduccion = '{idAddModify}'");

			if (dt.Rows.Count == 0) return;

			DataRow row = dt.Rows[0];

			frmAdd.txbId.Text =
				row["id_deduccion"].ToString().Trim();

			frmAdd.txbDescripccion.Text =
				row["v_descripcion_ded"].ToString();

			frmAdd.txbPrioridad.Text =
				row["c_prioridad"].ToString().Trim();

			// Importe fijo
			frmAdd.ndImporte.Value =
				row["n_importefijo_ded"] == DBNull.Value
				? 0
				: Convert.ToDecimal(row["n_importefijo_ded"]);

			// Cuenta contable
			frmAdd.txbCuenta.Text =
				row["c_codigo_cta"].ToString().Trim();
		}
		public ClsDeducciones SetEntity()
		{
			entity = new ClsDeducciones();

			entity.id_deduccion = frmAdd.txbId.Text.Trim();
			entity.v_descripcion_ded = frmAdd.txbDescripccion.Text.Trim();

			entity.c_prioridad = frmAdd.txbPrioridad.Text.Trim();

			decimal importe;
			entity.n_importefijo_ded =
				decimal.TryParse(frmAdd.ndImporte.Text, out importe)
				? importe
				: (decimal?)null;

			entity.c_codigo_cta = frmAdd.txbCuenta.Text.Trim();

			entity.c_activo_ded = "1";

			return entity;
		}
		public void AddProcedure()
		{
			var data = SetEntity();

			if (data == null) return;

			var result = data.AddNomDeductions();

			IsAddUpdate = result.Item1;

			idAddModify = data.id_deduccion;
		}

		public void ModifyProcedure()
		{
			var data = SetEntity();
			if (data == null) return;

			var result = data.UpdateNomDeductions();
			IsModifyUpdate = result.Item1;
		}
		public void BtnAccept()
		{
			if (!ValidarDatos())
				return;

			if (IsAddOrModify)
			{
				AddProcedure();

				if (IsAddUpdate)
				{
					MessageBox.Show("Deducción agregada correctamente.");

					RefreshGrid();

					frmAdd.DialogResult = DialogResult.OK;
					frmAdd.Close();
				}
				else
				{
					MessageBox.Show("No se pudo agregar la deducción.");
				}
			}
			else
			{
				ModifyProcedure();

				if (IsModifyUpdate)
				{
					MessageBox.Show("Deducción modificada correctamente.");

					RefreshGrid();

					frmAdd.DialogResult = DialogResult.OK;
					frmAdd.Close();
				}
				else
				{
					MessageBox.Show("No se pudo modificar la deducción.");
				}
			}
		}

		public void BtnDelete(string id)
		{
			if (string.IsNullOrWhiteSpace(id))
			{
				MessageBox.Show("Seleccione una deducción.");
				return;
			}

			DialogResult r = MessageBox.Show(
				"¿Desea eliminar la deducción seleccionada?",
				"Eliminar deducción",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Question);

			if (r != DialogResult.Yes)
				return;

			entity = new ClsDeducciones();
			entity.id_deduccion = id;

			var result = entity.DeleteNomDeductions();

			if (result.Item1)
			{
				MessageBox.Show(
					"Deducción eliminada correctamente.",
					"Eliminar",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);

				RefreshGrid();
			}
			else
			{
				MessageBox.Show(
					"No se pudo eliminar la deducción.\n" + result.Item2,
					"Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
		}

		public void ModifyRowByIdInDGVCatalog()
		{
			DataTable newIdRow = ClsQuerysDB.GetDataTable(
				queryCatalog + $" WHERE id_Deductions = '{idAddModify}'");
			dgv.ModifyIdRowInDGV(newIdRow);
		}
		public void RefreshGrid()
		{
			dtCatalog = ClsQuerysDB.GetDataTable(queryCatalog);
<<<<<<< HEAD

			frm.dgvCatalog.DataSource = null;
			frm.dgvCatalog.DataSource = dtCatalog;

			EstilizarGrid();
		}
		public void EstilizarGrid()
		{
			frm.dgvCatalog.SuspendLayout();

			DataGridView dgvCatalog = frm.dgvCatalog;

			dgvCatalog.BackgroundColor = System.Drawing.Color.White;
			dgvCatalog.BorderStyle = BorderStyle.None;
			dgvCatalog.GridColor = System.Drawing.Color.FromArgb(230, 235, 240);

			dgvCatalog.CellBorderStyle =
				DataGridViewCellBorderStyle.SingleHorizontal;

			dgvCatalog.RowHeadersVisible = false;
			dgvCatalog.AllowUserToAddRows = false;
			dgvCatalog.AllowUserToResizeRows = false;
			dgvCatalog.ReadOnly = true;
			dgvCatalog.MultiSelect = false;

			dgvCatalog.SelectionMode =
				DataGridViewSelectionMode.FullRowSelect;

			dgvCatalog.AutoSizeColumnsMode =
				DataGridViewAutoSizeColumnsMode.Fill;

			dgvCatalog.RowTemplate.Height = 36;

			// ENCABEZADOS
			dgvCatalog.EnableHeadersVisualStyles = false;
			dgvCatalog.ColumnHeadersBorderStyle =
				DataGridViewHeaderBorderStyle.None;

			dgvCatalog.ColumnHeadersHeight = 42;

			dgvCatalog.ColumnHeadersDefaultCellStyle.BackColor =
				System.Drawing.Color.FromArgb(35, 103, 149);

			dgvCatalog.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;

			dgvCatalog.ColumnHeadersDefaultCellStyle.SelectionBackColor =
				System.Drawing.Color.FromArgb(35, 103, 149);

			dgvCatalog.ColumnHeadersDefaultCellStyle.SelectionForeColor =
				System.Drawing.Color.White;

			dgvCatalog.ColumnHeadersDefaultCellStyle.Font =
				new Font("Segoe UI", 10, FontStyle.Bold);

			dgvCatalog.ColumnHeadersDefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			// FILAS
			dgvCatalog.DefaultCellStyle.Font =
				new Font("Segoe UI", 9.5f, FontStyle.Regular);

			dgvCatalog.DefaultCellStyle.ForeColor =
				System.Drawing.Color.FromArgb(55, 65, 75);

			dgvCatalog.DefaultCellStyle.BackColor = System.Drawing.Color.White;

			dgvCatalog.AlternatingRowsDefaultCellStyle.BackColor =
				System.Drawing.Color.FromArgb(244, 248, 251);

			// SELECCIÓN
			dgvCatalog.DefaultCellStyle.SelectionBackColor =
				System.Drawing.Color.FromArgb(35, 103, 149);

			dgvCatalog.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

			dgvCatalog.DefaultCellStyle.Padding =
				new Padding(8, 0, 5, 0);

			// COLUMNA CÓDIGO
			if (dgvCatalog.Columns.Contains("Código"))
			{
				dgvCatalog.Columns["Código"].FillWeight = 45;

				dgvCatalog.Columns["Código"].DefaultCellStyle.Alignment =
					DataGridViewContentAlignment.MiddleCenter;

				dgvCatalog.Columns["Código"].DefaultCellStyle.BackColor =
					System.Drawing.Color.FromArgb(225, 245, 232);

				dgvCatalog.Columns["Código"].DefaultCellStyle.ForeColor =
					System.Drawing.Color.FromArgb(30, 110, 65);

				dgvCatalog.Columns["Código"].DefaultCellStyle.Font =
					new Font("Segoe UI", 9.5f, FontStyle.Bold);
			}

			// ANCHOS
			if (dgvCatalog.Columns.Contains("Descripción"))
				dgvCatalog.Columns["Descripción"].FillWeight = 160;

			if (dgvCatalog.Columns.Contains("Prioridad"))
			{
				dgvCatalog.Columns["Prioridad"].FillWeight = 65;
				dgvCatalog.Columns["Prioridad"].DefaultCellStyle.Alignment =
					DataGridViewContentAlignment.MiddleCenter;
			}

			if (dgvCatalog.Columns.Contains("Importe fijo"))
			{
				dgvCatalog.Columns["Importe fijo"].FillWeight = 90;
				dgvCatalog.Columns["Importe fijo"].DefaultCellStyle.Format = "N2";
				dgvCatalog.Columns["Importe fijo"].DefaultCellStyle.Alignment =
					DataGridViewContentAlignment.MiddleRight;
			}
			foreach (DataGridViewColumn columna in dgvCatalog.Columns)
			{
				columna.DefaultCellStyle.Alignment =
					DataGridViewContentAlignment.MiddleCenter;

				columna.HeaderCell.Style.Alignment =
					DataGridViewContentAlignment.MiddleCenter;
			}

			if (dgvCatalog.Columns.Contains("Cuenta contable"))
				dgvCatalog.Columns["Cuenta contable"].FillWeight = 105;

			frm.dgvCatalog.ResumeLayout();
		}
		public bool ValidarDatos()
		{
			if (string.IsNullOrWhiteSpace(frmAdd.txbDescripccion.Text))
			{
				MessageBox.Show("Ingresa la descripción de la deducción.");
				frmAdd.txbDescripccion.Focus();
				return false;
			}

			if (string.IsNullOrWhiteSpace(frmAdd.txbPrioridad.Text))
			{
				MessageBox.Show("Ingresa la prioridad.");
				frmAdd.txbPrioridad.Focus();
				return false;
			}

			if (string.IsNullOrWhiteSpace(frmAdd.txbCuenta.Text))
			{
				MessageBox.Show("Selecciona una cuenta contable.");
				frmAdd.txbCuenta.Focus();
				return false;
			}

			return true;
=======
			ClsGridLayoutDgv.SetDataSource(frm.dgvCatalog, dtCatalog, "catalogo.deduction");
>>>>>>> origin
		}
	}
}
