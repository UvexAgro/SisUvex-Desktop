using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using SisUvex.Nomina.Asistencia_AS;

namespace SisUvex.Nomina.CONTRATO.Nom_employees_pairNumber_WorkGroup
{
    public partial class FrmNomEmployesPairNumberWgp : Form
    {
        private const int WS_EX_COMPOSITED = 0x02000000;

        private ClsNomEmployesPairNumberWgp? cls;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_COMPOSITED;
                return cp;
            }
        }

        public FrmNomEmployesPairNumberWgp()
        {
            AntdTheme.Apply();
            InitializeComponent();
            DoubleBuffered = true;
            EnableDoubleBuffering(dgvReport);
            ApplyAntdLook();
        }

        private static void EnableDoubleBuffering(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(control, true, null);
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
            SuspendLayout();
            try
            {
                cls = new ClsNomEmployesPairNumberWgp();
                cls.frm = this;
                cls.BeginForm();
            }
            finally
            {
                ResumeLayout(true);
            }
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
