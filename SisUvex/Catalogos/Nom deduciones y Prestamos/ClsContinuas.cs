using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SisUvex.Catalogos.Nom_deduciones_y_Prestamos
{
	internal class ClsContinuas
	{
		public FrmContinuas frmC;
		public FrmPrincipal frm;
		public bool IsAddOrModify = true, IsAddUpdate = false, IsModifyUpdate = false;
		public string? idAddModify;

		public void OpenFrmDeduccionContinua()
		{
			IsAddOrModify = true;
			IsAddUpdate = false;
			idAddModify = null;

			frmC = new FrmContinuas();
			frmC.clsC = this;

			frmC.Text = "Añadir Deducción Continua";
			frmC.lblTitulo.Text = "Deducciones Continuas - Agregar";
			frmC.lblSubtitulo.Text =
				"Registra descuentos recurrentes y establece sus condiciones de aplicación para mantener un control de las deducciones del empleado.";

			frmC.ShowDialog();
		}
		public void OpenFrmModifyDeduccionContinua(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				MessageBox.Show("Seleccione una deducción continua.");
				return;
			}

			IsAddOrModify = false;
			IsAddUpdate = false;
			idAddModify = id;

			frmC = new FrmContinuas();
			frmC.clsC = this;

			frmC.Text = "Modificar Deducción Continua";
			frmC.lblTitulo.Text = "Deducciones Continuas - Modificar";
			frmC.lblSubtitulo.Text =
				"Modifica los datos de la deducción continua y actualiza sus condiciones de aplicación.";

			frmC.ShowDialog();
		}
	}
}
