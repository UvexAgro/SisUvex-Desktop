using SisUvex.Nomina.Asistencia_AS;
using System.Runtime.InteropServices;

namespace SisUvex.Nomina.Employees.EmployeeExcelImport
{
    public partial class FrmEmployeeExcelImport : Form
    {
        internal readonly ClsEmployeeExcelImport cls;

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

        public FrmEmployeeExcelImport()
        {
            AntdTheme.Apply();
            InitializeComponent();

            Text = "Registro de empleados por excel";
            BackColor = AntdTheme.FormBack;
            btnSavePlants.Text = "Guardar";

            cls = new ClsEmployeeExcelImport { frm = this };

            Load += (_, _) =>
            {
                CaptureErrorsLayout();
                cls.BeginForm();
            };
            btnSearchExcel.Click += (_, _) => cls.BtnSearchExcel();
            btnTemplate.Click += (_, _) => cls.BtnDownloadTemplate();
            btnSavePlants.Click += (_, _) => cls.BtnSaveEmployees();
            cboSheetsExcel.SelectedIndexChanged += (_, _) => cls.CboSheetsExcelChanged();
            dgvEmployees.SelectionChanged += (_, _) => cls.DgvEmployeesSelectionChanged();
        }

        private void CaptureErrorsLayout()
        {
            if (_errorsLayoutCaptured) return;
            _errorsLayoutCaptured = true;

            _errorsGap = Math.Max(0, panel2.Top - pnlErrors.Bottom);
            _currentErrorsOccupied = pnlErrors.Height + _errorsGap;
        }

        /// <summary>Muestra u oculta el panel de errores y recorre la tarjeta del grid.</summary>
        public void SetErrorsPanelVisible(bool visible)
        {
            CaptureErrorsLayout();

            int targetHeight = 0;
            if (visible)
            {
                int lines = Math.Max(rtbErrors.Lines.Length, rtbErrors.GetLineFromCharIndex(rtbErrors.TextLength) + 1);
                int maxHeight = Math.Max(LogicalToDeviceUnits(120), Math.Min(LogicalToDeviceUnits(220), ClientSize.Height / 3));
                targetHeight = Math.Clamp(lines * LogicalToDeviceUnits(18) + LogicalToDeviceUnits(18), LogicalToDeviceUnits(42), maxHeight);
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
                panel2.Top += delta;
                _currentErrorsOccupied = newOccupied;

                SyncFullWidthPanelsBounds();
            }
            finally
            {
                ResumeLayout(true);
                if (freeze)
                {
                    SendMessage(Handle, WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
                    RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_ERASE | RDW_ALLCHILDREN | RDW_UPDATENOW);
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

        /// <summary>Ajusta las tarjetas a los márgenes del formulario, también al abrirlo maximizado como MDI.</summary>
        private void SyncFullWidthPanelsBounds()
        {
            if (pnlHeader == null || pnlCardExcel == null || pnlErrors == null || panel2 == null || dgvEmployees == null)
                return;
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;

            int margin = LogicalToDeviceUnits(12);
            int fullWidth = Math.Max(LogicalToDeviceUnits(200), ClientSize.Width - margin * 2);

            pnlHeader.SetBounds(margin, pnlHeader.Top, fullWidth, pnlHeader.Height);
            pnlCardExcel.SetBounds(margin, pnlCardExcel.Top, fullWidth, pnlCardExcel.Height);
            pnlErrors.SetBounds(margin, pnlErrors.Top, fullWidth, pnlErrors.Height);

            int inner = LogicalToDeviceUnits(10);
            lblSheetExcelInfo.Width = Math.Max(LogicalToDeviceUnits(100), pnlCardExcel.ClientSize.Width - lblSheetExcelInfo.Left - inner);

            int padY = LogicalToDeviceUnits(6);
            rtbErrors.SetBounds(inner, padY,
                Math.Max(0, pnlErrors.ClientSize.Width - inner * 2),
                Math.Max(0, pnlErrors.ClientSize.Height - padY * 2));

            int cardHeight = Math.Max(LogicalToDeviceUnits(160), ClientSize.Height - margin - panel2.Top);
            panel2.SetBounds(margin, panel2.Top, fullWidth, cardHeight);

            pnlGrid.SetBounds(inner, pnlGrid.Top,
                Math.Max(LogicalToDeviceUnits(160), panel2.ClientSize.Width - inner * 2),
                Math.Max(LogicalToDeviceUnits(100), panel2.ClientSize.Height - inner - pnlGrid.Top));

            int gridPad = LogicalToDeviceUnits(4);
            dgvEmployees.SetBounds(gridPad, gridPad,
                Math.Max(0, pnlGrid.ClientSize.Width - gridPad * 2),
                Math.Max(0, pnlGrid.ClientSize.Height - gridPad * 2));
        }
    }
}
