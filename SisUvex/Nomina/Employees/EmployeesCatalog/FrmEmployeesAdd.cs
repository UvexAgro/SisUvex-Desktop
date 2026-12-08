using SisUvex.Nomina.Asistencia_AS;
using System;
using System.Windows.Forms;

namespace SisUvex.Nomina.Employees.EmployeesCatalog
{
    public partial class FrmEmployeesAdd : Form
    {
        public FrmEmployeesAdd()
        {
            AntdTheme.Apply();
            InitializeComponent();
            ApplyAntdLook();
        }

        private void ApplyAntdLook()
        {
            AntdInputHost.Bind(pnlName, txbName);
            AntdInputHost.Bind(pnlLastNamePat, txbLastNamePat);
            AntdInputHost.Bind(pnlLastNameMat, txbLastNameMat);
            AntdInputHost.Bind(pnlCurp, txbCurp);
            AntdInputHost.Bind(pnlRfc, txbRfc);
            AntdInputHost.Bind(pnlImss, txbImss);
            AntdInputHost.Bind(pnlTerminationReason, txbTerminationReason);
            AntdInputHost.Bind(pnlObservations, txbObservations);
            AntdInputHost.Bind(pnlComments, txbComments);
            AntdInputHost.Bind(pnlAccident, txbAccident);
            AntdInputHost.Bind(pnlEmail, txbEmail);
            AntdInputHost.Bind(pnlPhone, txbPhone);
            AntdInputHost.Bind(pnlZipCode, txbZipCode);

            toolTip.SetToolTip(picPhoto, "Fotografía del empleado");
            toolTip.SetToolTip(btnCancel, "Cancelar y cerrar sin guardar");
            toolTip.SetToolTip(btnSave, "Guardar cambios del empleado");
            toolTip.SetToolTip(btnSaveAndClose, "Guardar cambios y cerrar el formulario");
        }

        /// <summary>Evita que los scrolls "salten" solos al enfocar un control (solo se mueven con el usuario).</summary>
        protected override System.Drawing.Point ScrollToControl(Control activeControl)
            => DisplayRectangle.Location;

        private void pnlCardPersonal_Click(object sender, EventArgs e)
        {

        }
    }
}
