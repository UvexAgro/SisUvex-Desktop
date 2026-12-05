using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SisUvex.Catalogos.Nom_Deducciones
{
	public partial class FrmDeduccion : Form
	{
		public ClsAddDeducciones cls;
		public FrmDeduccion()
		{
			InitializeComponent();
		}

		private void FrmDeduccion_Load(object sender, EventArgs e)
		{
			cls ??= new();
			cls.frm = this;
			cls.BeginFormCat();
			HasEditCatalogsPermission();
		}
		private void HasEditCatalogsPermission() //metodo para dar permisos al usuario 
		{

			if (User.HasEditCatalogsPermission())
				return;


		}

		private void btnAceptar_Click(object sender, EventArgs e)
		{
			cls.OpenFrmDia();
		}

		private void btnModificar_Click(object sender, EventArgs e)
		{
			if (dgvCatalog.CurrentRow == null)
			{
				MessageBox.Show("Seleccione una deducción.");
				return;
			}

			string id = dgvCatalog.CurrentRow.Cells["Código"].Value.ToString().Trim();

			cls.OpenFrmModify(id);
		}

		private void btnEliminar_Click(object sender, EventArgs e)
		{
			if (dgvCatalog.CurrentRow == null)
			{
				MessageBox.Show("Seleccione una deducción.");
				return;
			}

			string id = dgvCatalog.CurrentRow.Cells["Código"].Value.ToString().Trim();

			cls.BtnDelete(id);
		}
	}
}
