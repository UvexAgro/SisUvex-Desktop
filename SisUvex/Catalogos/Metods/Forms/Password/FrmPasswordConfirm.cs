using System.Drawing.Drawing2D;
using System.Media;
using SisUvex.Nomina.Asistencia_AS;

namespace SisUvex.Catalogos.Metods.Forms.Password
{
    /// <summary>
    /// Cuadro modal con AntdUI para validar la contraseña del usuario activo antes de desbloquear o confirmar una acción.
    /// </summary>
    public partial class FrmPasswordConfirm : Form
    {
        private const string CloseSvg =
            "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"/></svg>";

        private const string LockSvg =
            "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M18 8h-1V6c0-2.76-2.24-5-5-5S7 3.24 7 6v2H6c-1.1 0-2 .9-2 2v10c0 1.1.9 2 2 2h12c1.1 0 2-.9 2-2V10c0-1.1-.9-2-2-2zm-6 9c-1.1 0-2-.9-2-2s.9-2 2-2 2 .9 2 2-.9 2-2 2zm3.1-9H8.9V6c0-1.71 1.39-3.1 3.1-3.1 1.71 0 3.1 1.39 3.1 3.1v2z\"/></svg>";

        private Point dragOffset;
        private bool dragging;

        public bool PasswordConfirmed { get; private set; }

        public FrmPasswordConfirm()
            : this(null)
        {
        }

        public FrmPasswordConfirm(string? title)
        {
            AntdTheme.Apply();
            InitializeComponent();
            DoubleBuffered = true;

            lblTitle.PrefixSvg = LockSvg;
            btnClose.IconSvg = CloseSvg;
            ApplyTitle(title);

            pnlHeader.MouseDown += Header_MouseDown;
            pnlHeader.MouseMove += Header_MouseMove;
            pnlHeader.MouseUp += Header_MouseUp;
            lblTitle.MouseDown += Header_MouseDown;
            lblTitle.MouseMove += Header_MouseMove;
            lblTitle.MouseUp += Header_MouseUp;

            btnClose.Click += (_, _) => CancelDialog();
            btnCancel.Click += (_, _) => CancelDialog();
            btnConfirm.Click += (_, _) => ValidatePassword();
            txbPassword.TextChanged += (_, _) => ClearError();
            txbPassword.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                    ValidatePassword();
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                    CancelDialog();
                }
            };

            KeyPreview = true;
            KeyDown += FrmPasswordConfirm_KeyDown;
            Shown += (_, _) => txbPassword.Focus();
            Paint += FrmPasswordConfirm_Paint;
        }

        public static bool Confirm(IWin32Window? owner = null)
            => Confirm(owner, null);

        public static bool Confirm(string? title)
            => Confirm(null, title);

        public static bool Confirm(IWin32Window? owner, string? title)
        {
            using FrmPasswordConfirm dialog = new(title);
            if (owner == null)
                dialog.ShowDialog();
            else
                dialog.ShowDialog(owner);
            return dialog.PasswordConfirmed;
        }

        private void ApplyTitle(string? title)
        {
            string fullTitle = string.IsNullOrWhiteSpace(title)
                ? "Validación"
                : $"Validación | {title.Trim()}";

            lblTitle.Text = "  " + fullTitle;
            Text = fullTitle;

            int textWidth = TextRenderer.MeasureText(lblTitle.Text, lblTitle.Font).Width;
            int requiredWidth = textWidth + 14 + 28 + 48;
            int width = Math.Max(380, Math.Min(requiredWidth, 560));

            ClientSize = new Size(width, ClientSize.Height);
            pnlHeader.Width = width;
            btnClose.Left = width - 40;
            lblTitle.Width = btnClose.Left - lblTitle.Left - 8;
            lblPrompt.Width = width - 40;
            txbPassword.Width = width - 40;
            lblError.Width = width - 42;
            btnConfirm.Left = width - 20 - btnConfirm.Width;
            btnCancel.Left = btnConfirm.Left - 10 - btnCancel.Width;
        }

        private void ValidatePassword()
        {
            string password = txbPassword.Text ?? string.Empty;
            if (string.IsNullOrEmpty(password))
            {
                ShowError("Ingresa tu contraseña.");
                return;
            }

            string userLogin = User.GetUserName() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(userLogin) && User.ValidateUserPassword(userLogin, password))
            {
                PasswordConfirmed = true;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            ShowError("Contraseña incorrecta.");
        }

        private void ShowError(string message)
        {
            SystemSounds.Hand.Play();
            lblError.Text = message;
            lblError.Visible = true;
            txbPassword.BorderColor = Color.FromArgb(220, 38, 38);
            txbPassword.Focus();
            txbPassword.SelectAll();
        }

        private void ClearError()
        {
            if (!lblError.Visible)
                return;

            lblError.Visible = false;
            lblError.Text = string.Empty;
            txbPassword.BorderColor = Color.FromArgb(206, 212, 224);
        }

        private void CancelDialog()
        {
            PasswordConfirmed = false;
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void FrmPasswordConfirm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                CancelDialog();
            }
        }

        private void Header_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            dragging = true;
            Point screen = sender is Control control ? control.PointToScreen(e.Location) : e.Location;
            dragOffset = new Point(screen.X - Left, screen.Y - Top);
        }

        private void Header_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!dragging)
                return;

            Point screen = sender is Control control ? control.PointToScreen(e.Location) : e.Location;
            Location = new Point(screen.X - dragOffset.X, screen.Y - dragOffset.Y);
        }

        private void Header_MouseUp(object? sender, MouseEventArgs e)
        {
            dragging = false;
        }

        private void FrmPasswordConfirm_Paint(object? sender, PaintEventArgs e)
        {
            using Pen pen = new(AntdTheme.CardBorder);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.DrawRectangle(pen, new Rectangle(0, 0, Width - 1, Height - 1));
        }
    }
}
