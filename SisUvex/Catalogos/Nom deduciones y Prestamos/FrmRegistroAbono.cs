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

namespace SisUvex.Catalogos.Nom_deduciones_y_Prestamos
{
	public partial class FrmRegistroAbono : Form
	{
		internal ClsRegistroPrestamo clsRA;
		public FrmRegistroAbono()
		{
			InitializeComponent();
			clsRA ??= new();
			clsRA.frmRA = this;
		}

		private void FrmRegistroAbono_Load(object sender, EventArgs e)
		{

		}

		private void btnAgregar_Click(object sender, EventArgs e)
		{
			clsRA.GuardarAbono();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			this.DialogResult = DialogResult.Cancel;
			this.Close();
		}
	}
}
