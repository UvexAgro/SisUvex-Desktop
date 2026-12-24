using System.Drawing.Drawing2D;
using System.Media;
using SisUvex.Catalogos.Metods.Forms.BigResult;
using SisUvex.Nomina.Asistencia_AS;

namespace SisUvex.Catalogos.Metods.Forms.MessageBoxAntUI
{
    /// <summary>
    /// Cuadro de mensaje con el mismo uso que <see cref="MessageBox"/> y controles AntdUI.
    /// El texto se puede seleccionar y la ventana no usa la barra ni la X de Windows.
    /// </summary>
    public partial class MessageBoxAntUI : Form
    {
        private const int IconCloseSvg = 0;
        private static readonly string CloseSvg =
            "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"/></svg>";

        private readonly Panel pnlHeader = new();
        private readonly RichTextBox txbCaption = new();
        private readonly RichTextBox txbMessage = new();
        private readonly PictureBox picIcon = new();
        private readonly AntdUI.Button btnClose = new();
        private readonly List<AntdUI.Button> actionButtons = new();
        private readonly MessageBoxButtons buttons;
        private readonly MessageBoxIcon icon;
        private readonly int iconIndex;
        private Image? messageIcon;
        private bool hasIcon;

        private Point dragOffset;
        private bool dragging;

        public MessageBoxAntUI()
            : this(string.Empty, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None, FrmBigResultTextIcon.None)
        {
        }

        private MessageBoxAntUI(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, int iconIndex)
        {
            this.buttons = buttons;
            this.icon = icon;
            this.iconIndex = iconIndex;
            AntdTheme.Apply();
            BuildUi();
            ApplyContent(text, caption);
            ApplyButtons();
            LayoutDialog();
        }

        public static DialogResult Show(string text)
            => Show(null, text, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None);

        public static DialogResult Show(string text, string caption)
            => Show(null, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None);

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons)
            => Show(null, text, caption, buttons, MessageBoxIcon.None);

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
            => Show(null, text, caption, buttons, icon);

        public static DialogResult Show(IWin32Window? owner, string text)
            => Show(owner, text, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None);

        public static DialogResult Show(IWin32Window? owner, string text, string caption)
            => Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None);

        public static DialogResult Show(IWin32Window? owner, string text, string caption, MessageBoxButtons buttons)
            => Show(owner, text, caption, buttons, MessageBoxIcon.None);

        public static DialogResult Show(IWin32Window? owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            using MessageBoxAntUI dialog = new(text ?? string.Empty, caption ?? string.Empty, buttons, icon, IconIndex(icon));
            PlayIconSound(icon);
            return owner == null ? dialog.ShowDialog() : dialog.ShowDialog(owner);
        }

        /// <summary>Muestra el aviso con la paloma verde de confirmación.</summary>
        public static DialogResult ShowSuccess(string text, string caption)
        {
            using MessageBoxAntUI dialog = new(text ?? string.Empty, caption ?? string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None, FrmBigResultTextIcon.Correct);
            SystemSounds.Asterisk.Play();
            return dialog.ShowDialog();
        }

        private void BuildUi()
        {
            SuspendLayout();

            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(460, 210);
            ControlBox = false;
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MessageBoxAntUI";
            Padding = new Padding(0);
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "MessageBoxAntUI";

            pnlHeader.BackColor = AntdTheme.Primary;
            pnlHeader.MouseDown += Header_MouseDown;
            pnlHeader.MouseMove += Header_MouseMove;
            pnlHeader.MouseUp += Header_MouseUp;

            txbCaption.BorderStyle = BorderStyle.None;
            txbCaption.DetectUrls = false;
            txbCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txbCaption.ForeColor = Color.White;
            txbCaption.BackColor = AntdTheme.Primary;
            txbCaption.ReadOnly = true;
            txbCaption.ScrollBars = RichTextBoxScrollBars.None;
            txbCaption.TabStop = false;
            txbCaption.MouseDown += Header_MouseDown;
            txbCaption.MouseMove += Header_MouseMove;
            txbCaption.MouseUp += Header_MouseUp;

            txbMessage.BorderStyle = BorderStyle.None;
            txbMessage.DetectUrls = false;
            txbMessage.Font = new Font("Segoe UI", 9.5F);
            txbMessage.ForeColor = AntdTheme.TextNormal;
            txbMessage.BackColor = Color.White;
            txbMessage.ReadOnly = true;
            txbMessage.ScrollBars = RichTextBoxScrollBars.Vertical;
            txbMessage.TabStop = true;

            picIcon.BackColor = Color.White;
            picIcon.Size = new Size(40, 40);
            picIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picIcon.TabStop = false;

            btnClose.Cursor = Cursors.Hand;
            btnClose.DefaultBack = AntdTheme.Primary;
            btnClose.BackHover = AntdTheme.PrimaryHover;
            btnClose.BackActive = AntdTheme.PrimaryActive;
            btnClose.DefaultBorderColor = AntdTheme.Primary;
            btnClose.BorderWidth = 0F;
            btnClose.ForeColor = Color.White;
            btnClose.IconSvg = CloseSvg;
            btnClose.IconSize = new Size(14, 14);
            btnClose.Radius = 6;
            btnClose.Size = new Size(32, 32);
            btnClose.TabIndex = 20;
            btnClose.Type = AntdUI.TTypeMini.Default;
            btnClose.Click += (_, _) => CloseWith(CloseResult());

            pnlHeader.Controls.Add(txbCaption);
            pnlHeader.Controls.Add(btnClose);
            Controls.Add(pnlHeader);
            Controls.Add(txbMessage);
            Controls.Add(picIcon);

            MouseDown += Header_MouseDown;
            MouseMove += Header_MouseMove;
            MouseUp += Header_MouseUp;
            Paint += MessageBoxAntUI_Paint;
            Shown += MessageBoxAntUI_Shown;
            KeyPreview = true;
            KeyDown += MessageBoxAntUI_KeyDown;

            ResumeLayout(false);
        }

        private void ApplyContent(string text, string caption)
        {
            txbCaption.Text = string.IsNullOrWhiteSpace(caption) ? "SisUvex" : caption;
            txbMessage.Text = text ?? string.Empty;
            Text = txbCaption.Text;

            messageIcon?.Dispose();
            messageIcon = LoadMessageIcon(iconIndex);
            hasIcon = messageIcon != null;
            picIcon.Image = messageIcon;
            picIcon.Visible = hasIcon;
            picIcon.BringToFront();
        }

        private void ApplyButtons()
        {
            foreach ((string label, DialogResult result, bool primary) in ButtonDefinitions(buttons))
            {
                AntdUI.Button button = CreateActionButton(label, primary);
                button.Click += (_, _) => CloseWith(result);
                actionButtons.Add(button);
                Controls.Add(button);
            }

            if (actionButtons.Count > 0)
                AcceptButton = null;
        }

        private void LayoutDialog()
        {
            const int pad = 18;
            const int headerHeight = 44;
            const int iconSize = 40;
            int width = 460;
            int textLeft = hasIcon ? pad + iconSize + 12 : pad;
            int textWidth = width - textLeft - pad;

            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Size = new Size(width, headerHeight);
            txbCaption.Location = new Point(pad, 10);
            txbCaption.Size = new Size(width - pad - 52, 26);
            btnClose.Location = new Point(width - 40, 6);

            picIcon.Size = new Size(iconSize, iconSize);
            picIcon.Location = new Point(pad, headerHeight + 12);

            int messageHeight = MeasureMessageHeight(textWidth);
            txbMessage.Location = new Point(textLeft, headerHeight + 12);
            txbMessage.Size = new Size(textWidth, messageHeight);

            int buttonsTop = Math.Max(txbMessage.Bottom, hasIcon ? picIcon.Bottom : 0) + 16;
            int right = width - pad;
            for (int i = actionButtons.Count - 1; i >= 0; i--)
            {
                AntdUI.Button button = actionButtons[i];
                button.Location = new Point(right - button.Width, buttonsTop);
                right = button.Left - 8;
            }

            ClientSize = new Size(width, buttonsTop + 36 + pad);
            if (hasIcon)
                picIcon.BringToFront();
        }

        private int MeasureMessageHeight(int textWidth)
        {
            Size proposed = new(textWidth, int.MaxValue);
            Size measured = TextRenderer.MeasureText(
                string.IsNullOrEmpty(txbMessage.Text) ? " " : txbMessage.Text,
                txbMessage.Font,
                proposed,
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);

            int height = Math.Max(48, measured.Height + 8);
            return Math.Min(height, 280);
        }

        private AntdUI.Button CreateActionButton(string text, bool primary)
        {
            AntdUI.Button button = new()
            {
                Text = text,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Radius = 8,
                Size = new Size(Math.Max(96, TextRenderer.MeasureText(text, new Font("Segoe UI", 9.5F, FontStyle.Bold)).Width + 28), 34),
                TabIndex = IconCloseSvg
            };

            if (primary)
            {
                button.Type = AntdUI.TTypeMini.Primary;
                button.BackColor = AntdTheme.Primary;
                button.BackHover = AntdTheme.PrimaryHover;
                button.BackActive = AntdTheme.PrimaryActive;
                button.ForeColor = Color.White;
                button.BorderWidth = 0F;
            }
            else
            {
                button.BorderWidth = 1.5F;
                button.DefaultBack = Color.White;
                button.DefaultBorderColor = AntdTheme.Primary;
                button.ForeColor = AntdTheme.Primary;
                button.BackHover = AntdTheme.PrimarySoft;
                button.BackActive = AntdTheme.PrimarySofter;
            }

            return button;
        }

        private static IEnumerable<(string Label, DialogResult Result, bool Primary)> ButtonDefinitions(MessageBoxButtons buttons)
        {
            return buttons switch
            {
                MessageBoxButtons.OKCancel => new[]
                {
                    ("Aceptar", DialogResult.OK, true),
                    ("Cancelar", DialogResult.Cancel, false)
                },
                MessageBoxButtons.YesNo => new[]
                {
                    ("Sí", DialogResult.Yes, true),
                    ("No", DialogResult.No, false)
                },
                MessageBoxButtons.YesNoCancel => new[]
                {
                    ("Sí", DialogResult.Yes, true),
                    ("No", DialogResult.No, false),
                    ("Cancelar", DialogResult.Cancel, false)
                },
                MessageBoxButtons.RetryCancel => new[]
                {
                    ("Reintentar", DialogResult.Retry, true),
                    ("Cancelar", DialogResult.Cancel, false)
                },
                MessageBoxButtons.AbortRetryIgnore => new[]
                {
                    ("Anular", DialogResult.Abort, false),
                    ("Reintentar", DialogResult.Retry, true),
                    ("Omitir", DialogResult.Ignore, false)
                },
                _ => new[] { ("Aceptar", DialogResult.OK, true) }
            };
        }

        private DialogResult CloseResult()
        {
            return buttons switch
            {
                MessageBoxButtons.OKCancel or MessageBoxButtons.YesNoCancel or MessageBoxButtons.RetryCancel => DialogResult.Cancel,
                MessageBoxButtons.YesNo => DialogResult.No,
                MessageBoxButtons.AbortRetryIgnore => DialogResult.Abort,
                _ => DialogResult.OK
            };
        }

        private void CloseWith(DialogResult result)
        {
            DialogResult = result;
            Close();
        }

        private void MessageBoxAntUI_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                CloseWith(CloseResult());
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter && actionButtons.Count > 0)
            {
                actionButtons[0].PerformClick();
                e.Handled = true;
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

        private void MessageBoxAntUI_Shown(object? sender, EventArgs e)
        {
            if (!hasIcon)
                return;

            picIcon.Visible = true;
            picIcon.BringToFront();
            picIcon.Invalidate();
        }

        private void MessageBoxAntUI_Paint(object? sender, PaintEventArgs e)
        {
            using Pen pen = new(AntdTheme.CardBorder);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = new(0, 0, Width - 1, Height - 1);
            e.Graphics.DrawRectangle(pen, bounds);

            if (messageIcon != null)
                e.Graphics.DrawImage(messageIcon, picIcon.Bounds);
        }

        private static int IconIndex(MessageBoxIcon icon)
        {
            return icon switch
            {
                MessageBoxIcon.Error => FrmBigResultTextIcon.Error,
                MessageBoxIcon.Warning => FrmBigResultTextIcon.Warning,
                MessageBoxIcon.Information => FrmBigResultTextIcon.Information,
                MessageBoxIcon.Question => FrmBigResultTextIcon.Question,
                _ => FrmBigResultTextIcon.None
            };
        }

        private static Image? LoadMessageIcon(int index)
        {
            if (index == FrmBigResultTextIcon.None)
                return null;

            return FrmBigResultText.GetIconImage(index);
        }

        private static void PlayIconSound(MessageBoxIcon icon)
        {
            switch (icon)
            {
                case MessageBoxIcon.Error:
                    SystemSounds.Hand.Play();
                    break;
                case MessageBoxIcon.Warning:
                    SystemSounds.Exclamation.Play();
                    break;
                case MessageBoxIcon.Question:
                    SystemSounds.Question.Play();
                    break;
                case MessageBoxIcon.Information:
                    SystemSounds.Asterisk.Play();
                    break;
            }
        }
    }
}
