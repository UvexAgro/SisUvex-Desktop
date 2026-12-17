using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SisUvex.Catalogos.Nom_deduciones_y_Prestamos
{
	public partial class FrmUnicas : Form
	{
		internal ClsPrincipal cls;

		public FrmUnicas()
		{
			InitializeComponent();
			cls ??= new();
			cls.frmU = this;
		}

		private void FrmUnicas_Load(object sender, EventArgs e)
		{
			cls.CargarCBOTiposDeduccion(cboTipoDeducion);
		}
	}
}
