using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NPOI.SS.Formula.Functions;
using SisUvex.Catalogos.Metods.Forms.SelectionForms;
using SisUvex.Catalogos.Metods.Querys;

namespace SisUvex.Catalogos.Nom_deduciones_y_Prestamos
{
	public partial class FrmDeduccionPrestamo : Form
	{
		internal ClsPrincipal cls;
		internal ClsDeduccionyPrestamo clsDP;
		public FrmDeduccionPrestamo()
		{
			InitializeComponent();
			cls ??= new();
			cls.frmDP = this;

			clsDP ??= new();
			clsDP.frmDP = this;
		}

		private void FrmDeduccionPrestamo_Load(object sender, EventArgs e)
		{
			cls.CargarCBOTiposDeduccion(cboTipoDeducion);
			if (clsDP.IsAddOrModify)
			{
				clsDP.GenerarIdPrestamo();
			}
			else
			{
				clsDP.LoadControlsModify();
				txbId.ReadOnly = true;
			}
		}

		private void btnBuscar_Click(object sender, EventArgs e)
		{
			ClsSelectionForm sel = new ClsSelectionForm();

			sel.OpenSelectionForm("EmployeeBasic", "Código");

			if (sel.SelectedRow != null && sel.SelectedRow.Rows.Count > 0)
			{
				DataRow empleado = sel.SelectedRow.Rows[0];

				// Obtener código
				txbCodigo.Text = empleado["Código"].ToString();

				// Obtener nombre completo
				txbNombre.Text = string.Join(" ", new[]
				{
			empleado["Nombre"].ToString(),
			empleado["A. paterno"].ToString(),
			empleado["A. materno"].ToString()
		}.Where(x => !string.IsNullOrWhiteSpace(x)));
			}
		}

		private void txbCodigo_Leave(object sender, EventArgs e)
		{
			string codigo = txbCodigo.Text.Trim();

			if (string.IsNullOrWhiteSpace(codigo))
			{
				txbNombre.Clear();
				return;
			}

			string query = @"
        SELECT
            CONCAT_WS(' ',
                v_name,
                v_lastNamePat,
                v_lastNameMat
            ) AS Nombre
        FROM Nom_Employees
        WHERE id_employee = @codigo";

			Dictionary<string, object> parameters = new()
	{
		{ "@codigo", codigo }
	};

			DataTable dt = ClsQuerysDB.ExecuteParameterizedQuery(query, parameters);

			if (dt.Rows.Count > 0)
			{
				txbNombre.Text = dt.Rows[0]["Nombre"].ToString();
			}
			else
			{
				txbNombre.Clear();
				System.Media.SystemSounds.Hand.Play();
			}
		}

		private void btnAgregar_Click(object sender, EventArgs e)
		{
			try
			{
				clsDP.AddControlsToList();

				if (!clsDP.IsAddOrModify)
				{
					clsDP.ModifyProcedure();

					if (clsDP.IsModifyUpdate)
					{
						MessageBox.Show(
							"Préstamo modificado correctamente.",
							"Correcto",
							MessageBoxButtons.OK,
							MessageBoxIcon.Information);

						this.DialogResult = DialogResult.OK;
						this.Close();
					}
				}
				else
				{
					clsDP.AddProcedure();

					if (clsDP.IsAddUpdate)
					{
						MessageBox.Show(
							"Préstamo agregado correctamente.",
							"Correcto",
							MessageBoxButtons.OK,
							MessageBoxIcon.Information);

						this.DialogResult = DialogResult.OK;
						this.Close();
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}

		private void btnCancelar_Click(object sender, EventArgs e)
		{
			this.DialogResult = DialogResult.Cancel;
			this.Close();
		}
	}
}
