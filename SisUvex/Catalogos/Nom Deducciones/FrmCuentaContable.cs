using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SisUvex.Catalogos.Nom_Deducciones
{
	public partial class FrmCuentaContable : Form
	{
		public string CodigoSeleccionado { get; private set; }
		public FrmCuentaContable()
		{
			InitializeComponent();
		}

		private void FrmCuentaContable_Load(object sender, EventArgs e)
		{
			this.StartPosition = FormStartPosition.CenterScreen;
			CargarCuentasContables();

		}
		public void CargarCuentasContables()
		{
			SQLControl sql = new SQLControl();
			DataTable dt = new DataTable();

			try
			{
				sql.OpenConectionWrite();

				string query = @"
            SELECT
                c_codigo_cta,
                v_nombre_cta
            FROM AgroSmart_SanAndres.dbo.concuenta
            ORDER BY c_codigo_cta;";

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				using (SqlDataAdapter da = new SqlDataAdapter(cmd))
				{
					da.Fill(dt);
				}

				dgvCatalog.DataSource = dt;

				dgvCatalog.AutoSizeColumnsMode =
					DataGridViewAutoSizeColumnsMode.Fill;

				dgvCatalog.Columns["c_codigo_cta"].HeaderText = "Código de cuenta";
				dgvCatalog.Columns["v_nombre_cta"].HeaderText = "Nombre de cuenta";
				EstilizarGrid();
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Error al consultar cuentas contables",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
		private void FiltrarCuentas()
		{
			if (dgvCatalog.DataSource is DataTable dt)
			{
				string buscar = txbDescripccion.Text.Trim().Replace("'", "''");

				dt.DefaultView.RowFilter =
					$"CONVERT(c_codigo_cta, 'System.String') LIKE '%{buscar}%' " +
					$"OR v_nombre_cta LIKE '%{buscar}%'";
			}
		}

		private void txbDescripccion_TextChanged(object sender, EventArgs e)
		{
			FiltrarCuentas();
		}

		private void btnAccept_Click(object sender, EventArgs e)
		{
			if (dgvCatalog.CurrentRow == null)
			{
				MessageBox.Show("Selecciona una cuenta contable.");
				return;
			}

			CodigoSeleccionado = dgvCatalog.CurrentRow
				.Cells["c_codigo_cta"].Value.ToString().Trim();

			this.DialogResult = DialogResult.OK;
			this.Close();
		}
		private void EstilizarGrid()
		{
			dgvCatalog.SuspendLayout();

			// Configuración general
			dgvCatalog.BorderStyle = BorderStyle.None;
			dgvCatalog.BackgroundColor = Color.White;
			dgvCatalog.GridColor = Color.FromArgb(230, 234, 238);
			dgvCatalog.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
			dgvCatalog.RowHeadersVisible = false;
			dgvCatalog.AllowUserToAddRows = false;
			dgvCatalog.AllowUserToResizeRows = false;
			dgvCatalog.ReadOnly = true;
			dgvCatalog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgvCatalog.MultiSelect = false;
			dgvCatalog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

			// Encabezados
			dgvCatalog.EnableHeadersVisualStyles = false;
			dgvCatalog.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
			dgvCatalog.ColumnHeadersHeight = 40;

			dgvCatalog.ColumnHeadersDefaultCellStyle.BackColor =
				Color.FromArgb(35, 103, 149);

			dgvCatalog.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

			dgvCatalog.ColumnHeadersDefaultCellStyle.SelectionBackColor =
				Color.FromArgb(35, 103, 149);

			dgvCatalog.ColumnHeadersDefaultCellStyle.SelectionForeColor =
				Color.White;

			dgvCatalog.ColumnHeadersDefaultCellStyle.Font =
				new Font("Segoe UI", 10, FontStyle.Bold);

			dgvCatalog.ColumnHeadersDefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleCenter;

			// Filas
			dgvCatalog.DefaultCellStyle.Font =
				new Font("Segoe UI", 10, FontStyle.Regular);

			dgvCatalog.DefaultCellStyle.ForeColor =
				Color.FromArgb(55, 65, 75);

			dgvCatalog.DefaultCellStyle.BackColor = Color.White;

			dgvCatalog.AlternatingRowsDefaultCellStyle.BackColor =
				Color.FromArgb(243, 247, 250);

			dgvCatalog.DefaultCellStyle.SelectionBackColor =
				Color.FromArgb(213, 232, 245);

			dgvCatalog.DefaultCellStyle.SelectionForeColor =
				Color.FromArgb(35, 70, 95);

			dgvCatalog.RowTemplate.Height = 35;

			// Alineación y márgenes
			dgvCatalog.DefaultCellStyle.Alignment =
				DataGridViewContentAlignment.MiddleLeft;

			dgvCatalog.DefaultCellStyle.Padding =
				new Padding(8, 0, 5, 0);

			dgvCatalog.ResumeLayout();
		}
	}
}
