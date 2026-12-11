using SisUvex.Nomina.Asistencia_AS;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SisUvex.Catalogos.Lot.GrowPlantsRowLot.PlantsRowLotExcelImport
{
    public partial class FrmPlantsRowLotExcelImport : Form
    {
        private readonly ClsPlantsRowLotExcelImport cls;

        private bool _errorsLayoutCaptured;
        private int _errorsGap;
        private int _currentErrorsOccupied;

        private const int WM_SETREDRAW = 0x000B;
        private const uint RDW_INVALIDATE = 0x0001;
        private const uint RDW_ERASE = 0x0004;
        private const uint RDW_ALLCHILDREN = 0x0080;
        private const uint RDW_UPDATENOW = 0x0100;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);

        public FrmPlantsRowLotExcelImport()
        {
            AntdTheme.Apply();
            InitializeComponent();
            cls = new ClsPlantsRowLotExcelImport { frm = this };
        }

        private void FrmPlantsRowLotExcelImport_Load(object sender, EventArgs e)
        {
            CaptureErrorsLayout();
            cls.BeginForm();
        }

        private void CaptureErrorsLayout()
        {
            if (_errorsLayoutCaptured) return;
            _errorsLayoutCaptured = true;

            _errorsGap = Math.Max(0, lblFarm.Top - pnlErrors.Bottom);
            _currentErrorsOccupied = pnlErrors.Height + _errorsGap;
        }

        /// <summary>
        /// Muestra u oculta el panel de errores en la posición de <see cref="pnlErrors"/>,
        /// ajustando verticalmente los controles inferiores y el alto de <see cref="pnlGrid"/>.
        /// </summary>
        public void SetErrorsPanelVisible(bool visible)
        {
            CaptureErrorsLayout();

            int targetHeight = 0;
            if (visible)
            {
                int logicalLines = rtbErrors.Lines.Length;
                int wrappedLines = rtbErrors.IsHandleCreated
                    ? rtbErrors.GetLineFromCharIndex(rtbErrors.TextLength) + 1
                    : logicalLines;
                int visualLines = Math.Max(1, Math.Max(logicalLines, wrappedLines));
                int minHeight = LogicalToDeviceUnits(42);
                int maxHeight = LogicalToDeviceUnits(120);
                int lineHeight = LogicalToDeviceUnits(20);
                int verticalPadding = LogicalToDeviceUnits(18);
                targetHeight = Math.Clamp(visualLines * lineHeight + verticalPadding, minHeight, maxHeight);
            }

            int newOccupied = visible ? targetHeight + _errorsGap : 0;
            int delta = newOccupied - _currentErrorsOccupied;

            bool freeze = IsHandleCreated && Visible;
            if (freeze) SendMessage(Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);

            SuspendLayout();
            try
            {
                if (visible)
                    pnlErrors.Height = targetHeight;

                pnlErrors.Visible = visible;

                if (delta != 0)
                {
                    lblFarm.Top += delta;
                    cboFarm.Top += delta;
                    lblVariety.Top += delta;
                    cboVariety.Top += delta;
                    lblLot.Top += delta;
                    cboLot.Top += delta;
                    btnSavePlants.Top += delta;

                    pnlSurcos.Top += delta;
                    pnlObjetivos.Top += delta;
                    pnlReales.Top += delta;
                    pnlFallas.Top += delta;
                    pnlFormacion.Top += delta;
                    panel1.Top += delta;

                    int newGridTop = pnlGrid.Top + delta;
                    int bottomMargin = LogicalToDeviceUnits(12);
                    int newGridHeight = Math.Max(LogicalToDeviceUnits(120), ClientSize.Height - bottomMargin - newGridTop);
                    pnlGrid.SetBounds(pnlGrid.Left, newGridTop, pnlGrid.Width, newGridHeight);

                    _currentErrorsOccupied = newOccupied;
                }
            }
            finally
            {
                ResumeLayout(true);
                if (freeze)
                {
                    SendMessage(Handle, WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
                    RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero,
                        RDW_INVALIDATE | RDW_ERASE | RDW_ALLCHILDREN | RDW_UPDATENOW);
                }
            }
        }

        private void btnSearchExcel_Click(object sender, EventArgs e)
        {
            cls.BtnSearchExcel();
        }

        private void cboSheetsExcel_SelectedIndexChanged(object sender, EventArgs e)
        {
            cls.CboSheetsExcelChanged();
        }

        private void btnTemplate_Click(object sender, EventArgs e)
        {
            cls.BtnDownloadTemplate();
        }

        private void dgvPlants_SelectionChanged(object sender, EventArgs e)
        {
            cls.DgvPlantsSelectionChanged();
        }

        private void btnSavePlants_Click(object sender, EventArgs e)
        {
            btnSavePlants.Enabled = false;
            try
            {
                cls.BtnSavePlants();
            }
            finally
            {
                btnSavePlants.Enabled = true;
            }
        }
    }
}
