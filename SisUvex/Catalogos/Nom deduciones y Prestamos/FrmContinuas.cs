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
	public partial class FrmContinuas : Form
	{
		internal ClsPrincipal cls;
		internal ClsContinuas clsC;
		public FrmContinuas()
		{
			InitializeComponent();
			cls ??= new();
			cls.frmC = this;

			clsC ??= new();
			clsC.frmC = this;
		}

		private void FrmContinuas_Load(object sender, EventArgs e)
		{
			cls.CargarCBOTiposDeduccion(cboTipoDeducion);

		}
	}
}
