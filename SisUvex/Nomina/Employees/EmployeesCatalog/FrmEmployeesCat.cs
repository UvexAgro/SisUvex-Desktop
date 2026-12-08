using SisUvex.Nomina.Asistencia_AS;
using System;
using System.Windows.Forms;

namespace SisUvex.Nomina.Employees.EmployeesCatalog
{
    public partial class FrmEmployeesCat : Form
    {
        public FrmEmployeesCat()
        {
            AntdTheme.Apply();
            InitializeComponent();
            ApplyAntdLook();
        }

        private void ApplyAntdLook()
        {
            AntdInputHost.Bind(pnlSearchInput, txbSearch);

            toolTip.SetToolTip(txbSearch, "Buscar por código, nombre, apellidos, CURP, RFC o N.° IMSS");
            toolTip.SetToolTip(btnSearch, "Aplicar filtros y consultar empleados");
            toolTip.SetToolTip(btnClearFilters, "Restablecer todos los filtros");
            toolTip.SetToolTip(btnAdd, "Registrar un nuevo empleado");
            toolTip.SetToolTip(btnModify, "Modificar el empleado seleccionado");
            toolTip.SetToolTip(btnRemove, "Dar de baja al empleado seleccionado");
            toolTip.SetToolTip(btnRecover, "Recuperar al empleado seleccionado");
            toolTip.SetToolTip(chbRemoved, "Mostrar u ocultar empleados inactivos / eliminados");
            toolTip.SetToolTip(btnExcel, "Exportar listado a Excel");
        }

        /// <summary>Evita que los scrolls "salten" solos al enfocar un control (solo se mueven con el usuario).</summary>
        protected override System.Drawing.Point ScrollToControl(Control activeControl)
            => DisplayRectangle.Location;
    }
}
