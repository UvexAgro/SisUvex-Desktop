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
	public partial class FrmAddDeducciones : Form
	{
		public ClsAddDeducciones cls;
		public FrmAddDeducciones()
		{
			InitializeComponent();
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void FrmAddDeducciones_Load(object sender, EventArgs e)
		{
			this.StartPosition = FormStartPosition.CenterScreen;
			cls.BeginFormAdd();
		}

		private void btnAccept_Click(object sender, EventArgs e)
		{
			cls.BtnAccept();
		}

		private void btnBuscar_Click(object sender, EventArgs e)
		{
			using (FrmCuentaContable frm = new FrmCuentaContable())
			{
				if (frm.ShowDialog() == DialogResult.OK)
				{
					txbCuenta.Text = frm.CodigoSeleccionado;
				}
			}
		}

	}
}
