using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using SisUvex.Nomina.Asistencia_AS;

namespace SisUvex.Nomina.CONTRATO.Attendance
{
    public partial class FrmPayrollAttendance : Form
    {
        private const int WS_EX_COMPOSITED = 0x02000000;

        private ClsPayrollAttendance? cls;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_COMPOSITED;
                return cp;
            }
        }

        public FrmPayrollAttendance()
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
            btnLoad.IconSvg = AntdIcons.Play;
            btnExcel.IconSvg = AntdIcons.Document;

            toolTip.SetToolTip(btnLoad, "Cargar asistencias según los filtros seleccionados");
            toolTip.SetToolTip(btnExcel, "Exportar el reporte a Excel");
            toolTip.SetToolTip(cboSeason, "Al cambiar la temporada se actualizan la fecha inicial y la final");
            toolTip.SetToolTip(dtpDate1, "Fecha inicial del reporte");
            toolTip.SetToolTip(dtpDate2, "Fecha final del reporte");
            toolTip.SetToolTip(txbSelectedCount, "Celdas de asistencia (A) que están seleccionadas");
            toolTip.SetToolTip(chbSheetAnotador, "Hoja agrupada por contratista, cuadrilla y anotador");
            toolTip.SetToolTip(chbSheetCuadrilla, "Hoja agrupada por contratista y cuadrilla");
            toolTip.SetToolTip(chbSheetConcentrado, "Hoja con todas las cuadrillas en una sola tabla");
            toolTip.SetToolTip(chbSheetResumen, "Hoja con el total de asistencias por empleado");
        }

        protected override Point ScrollToControl(Control activeControl)
            => DisplayRectangle.Location;

        private void FrmPayrollAttendance_Load(object sender, EventArgs e)
        {
            SuspendLayout();
            try
            {
                cls = new ClsPayrollAttendance();
                cls.frm = this;
                cls.BeginForm();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            cls?.BtnLoadReport();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            cls?.BtnGenerateExcelReport();
        }

        private void dgvReport_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            cls?.FormatCell(e);
        }

        private void dgvReport_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            cls?.PaintGroupCell(e);
        }

        private void dgvReport_SelectionChanged(object sender, EventArgs e)
        {
            cls?.UpdateSelectedCount();
        }
    }
}
