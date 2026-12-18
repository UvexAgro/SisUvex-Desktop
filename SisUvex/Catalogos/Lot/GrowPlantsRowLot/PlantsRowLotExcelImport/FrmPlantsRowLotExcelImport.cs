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

            _errorsGap = Math.Max(0, pnlCardLot.Top - pnlErrors.Bottom);
            _currentErrorsOccupied = pnlErrors.Height + _errorsGap;
        }

        /// <summary>
        /// Muestra u oculta el panel de errores en la posición de <see cref="pnlErrors"/>,
        /// ajustando verticalmente las tarjetas inferiores (<see cref="pnlCardLot"/> y <see cref="pnlCardPlants"/>).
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
                    pnlCardLot.Top += delta;
                    pnlCardPlants.Top += delta;

                    _currentErrorsOccupied = newOccupied;
                }

                SyncFullWidthPanelsBounds();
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

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SyncFullWidthPanelsBounds();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            SyncFullWidthPanelsBounds();
        }

        /// <summary>
        /// Mantiene todas las tarjetas de ancho completo (<see cref="pnlHeader"/>, <see cref="pnlCardExcel"/>,
        /// <see cref="pnlErrors"/>, <see cref="pnlCardLot"/> y <see cref="pnlCardPlants"/> con <see cref="pnlGrid"/>)
        /// siempre ajustadas a los márgenes del formulario, evitando desfases de anclaje al abrir maximizado como ventana MDI.
        /// </summary>
        private void SyncFullWidthPanelsBounds()
        {
            if (pnlHeader == null || pnlCardExcel == null || pnlErrors == null || rtbErrors == null
                || pnlCardLot == null || pnlCardPlants == null || pnlGrid == null || dgvPlants == null)
                return;
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;

            int sideMargin = LogicalToDeviceUnits(12);
            int bottomMargin = LogicalToDeviceUnits(12);
            int fullWidth = Math.Max(LogicalToDeviceUnits(200), ClientSize.Width - sideMargin * 2);

            pnlHeader.SetBounds(sideMargin, pnlHeader.Top, fullWidth, pnlHeader.Height);
            pnlCardExcel.SetBounds(sideMargin, pnlCardExcel.Top, fullWidth, pnlCardExcel.Height);

            int cardInnerMargin = LogicalToDeviceUnits(10);
            if (lblSheetExcelInfo != null)
            {
                lblSheetExcelInfo.Width = Math.Max(
                    LogicalToDeviceUnits(100),
                    pnlCardExcel.ClientSize.Width - lblSheetExcelInfo.Left - cardInnerMargin);
            }

            pnlErrors.SetBounds(sideMargin, pnlErrors.Top, fullWidth, pnlErrors.Height);

            int errPadX = LogicalToDeviceUnits(10);
            int errPadY = LogicalToDeviceUnits(6);
            rtbErrors.SetBounds(
                errPadX,
                errPadY,
                Math.Max(0, pnlErrors.ClientSize.Width - errPadX * 2),
                Math.Max(0, pnlErrors.ClientSize.Height - errPadY * 2));

            pnlCardLot.SetBounds(sideMargin, pnlCardLot.Top, fullWidth, pnlCardLot.Height);

            int cardPlantsHeight = Math.Max(LogicalToDeviceUnits(160), ClientSize.Height - bottomMargin - pnlCardPlants.Top);
            pnlCardPlants.SetBounds(sideMargin, pnlCardPlants.Top, fullWidth, cardPlantsHeight);

            int gridWidth = Math.Max(LogicalToDeviceUnits(160), pnlCardPlants.ClientSize.Width - cardInnerMargin * 2);
            int gridHeight = Math.Max(LogicalToDeviceUnits(100), pnlCardPlants.ClientSize.Height - cardInnerMargin - pnlGrid.Top);
            pnlGrid.SetBounds(cardInnerMargin, pnlGrid.Top, gridWidth, gridHeight);

            int gridPad = LogicalToDeviceUnits(4);
            dgvPlants.SetBounds(
                gridPad,
                gridPad,
                Math.Max(0, pnlGrid.ClientSize.Width - gridPad * 2),
                Math.Max(0, pnlGrid.ClientSize.Height - gridPad * 2));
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
