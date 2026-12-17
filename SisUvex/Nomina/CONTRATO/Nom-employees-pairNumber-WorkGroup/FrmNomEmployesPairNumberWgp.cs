using System;
using System.Drawing;
using System.Windows.Forms;
using SisUvex.Nomina.Asistencia_AS;

namespace SisUvex.Nomina.CONTRATO.Nom_employees_pairNumber_WorkGroup
{
    public partial class FrmNomEmployesPairNumberWgp : Form
    {
        private ClsNomEmployesPairNumberWgp? cls;

        public FrmNomEmployesPairNumberWgp()
        {
            AntdTheme.Apply();
            InitializeComponent();
            ApplyAntdLook();
        }

        private void ApplyAntdLook()
        {
            toolTip.SetToolTip(btnSearch, "Consultar empleados según los filtros seleccionados");
            toolTip.SetToolTip(btnExcel, "Exportar reporte a Excel");
            toolTip.SetToolTip(chbEmployees, "Mostrar empleados activos en padrón sin registros en la temporada");
            toolTip.SetToolTip(lblChbEmployees, "Mostrar empleados activos en padrón sin registros en la temporada");
        }

        protected override Point ScrollToControl(Control activeControl)
            => DisplayRectangle.Location;

        private void FrmNomEmployesPairNumberWgp_Load(object sender, EventArgs e)
        {
            cls = new ClsNomEmployesPairNumberWgp();
            cls.frm = this;
            cls.BeginForm();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            cls?.BtnLoadReport();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            cls?.BtnGenerateExcelReport();
        }

        private void chbEmployees_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {

        }

        private void lblChbEmployees_Click(object sender, EventArgs e)
        {
            chbEmployees.Checked = !chbEmployees.Checked;
        }
    }
}
