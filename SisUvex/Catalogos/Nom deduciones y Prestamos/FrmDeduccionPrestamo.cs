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
	public partial class FrmDeduccionPrestamo : Form
	{
		internal ClsDeduccionyPrestamo cls;
		public FrmDeduccionPrestamo()
		{
			InitializeComponent();
			cls ??= new();
			cls.frm = this;
		}

		private void FrmDeduccionPrestamo_Load(object sender, EventArgs e)
		{

		}
	}
}
