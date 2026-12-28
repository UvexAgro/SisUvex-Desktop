using SisUvex.Catalogos.Metods.Forms.Password;
using SisUvex.Nomina.Asistencia_AS;
using SisUvex.Nomina.Employees.IdEmployeesGenerator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SisUvex.Nomina.Employees.EmployeesCatalog
{
    public partial class FrmEmployeesAdd : Form
    {
        internal ClsEmployees cls = null!;
        private AntdUI.Avatar avaPhoto = null!;
        private Form? photoMenu;
        private Form? dateUnlockMenu;
        private readonly Dictionary<AntdDatePicker, string> dateUnlockTitles = new();
        private readonly HashSet<AntdDatePicker> lockedDatePickers = new();
        private bool initialLoadDone;

        private const string UnlockSvg =
            "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M12 17c1.1 0 2-.9 2-2s-.9-2-2-2-2 .9-2 2 .9 2 2 2zm6-9h-1V6c0-2.76-2.24-5-5-5S7 3.24 7 6h1.9c0-1.71 1.39-3.1 3.1-3.1 1.71 0 3.1 1.39 3.1 3.1v2H6c-1.1 0-2 .9-2 2v10c0 1.1.9 2 2 2h12c1.1 0 2-.9 2-2V10c0-1.1-.9-2-2-2zm0 12H6V10h12v10z\"/></svg>";

        private const string PhotoDownloadSvg =
            "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M19 9h-4V3H9v6H5l7 7 7-7zM5 18v2h14v-2H5z\"/></svg>";
        private const string PhotoLoadSvg =
            "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M9 16h6v-6h4l-7-7-7 7h4v6zm-4 2h14v2H5v-2z\"/></svg>";
        private const string PhotoFolderSvg =
            "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M10 4H4c-1.1 0-1.99.9-1.99 2L2 18c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V8c0-1.1-.9-2-2-2h-8l-2-2z\"/></svg>";
        private const string PhotoRefreshSvg =
            "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M17.65 6.35A7.95 7.95 0 0 0 12 4V1L7 6l5 5V7a5 5 0 1 1-5 5H5a7 7 0 1 0 12.65-5.65z\"/></svg>";

        private const string PhotoPlaceholderSvg =
            "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M12 12c2.21 0 4-1.79 4-4s-1.79-4-4-4-4 1.79-4 4 1.79 4 4 4zm0 2c-2.67 0-8 1.34-8 4v2h16v-2c0-2.66-5.33-4-8-4z\"/></svg>";

        public FrmEmployeesAdd()
        {
            AntdTheme.Apply();
            InitializeComponent();
            DoubleBuffered = true;
            AllowOnlyDigits(txbImss);
            AllowOnlyDigits(txbZipCode);
            ApplyAntdLook();

            Load += FrmEmployeesAdd_Load;
            btnCancel.Click += (_, _) => Close();
            btnSave.Click += (_, _) => cls.BtnAccept(closeForm: false);
            btnSaveAndClose.Click += (_, _) => cls.BtnAccept(closeForm: true);
            dtpDateBirth.TextChanged += (_, _) => RefreshAge();
            txbIdEmployee.TextChanged += (_, _) => UpdateIdEmployeeBorder();
            txbIdEmployee.Leave += (_, _) =>
            {
                if (cls != null && !cls.HasPendingPhoto)
                    cls.LoadEmployeePhoto();
            };
            picPhoto.Resize += (_, _) =>
            {
                if (cls != null)
                    cls.RefitEmployeePhoto();
            };
            pnlPhoto.Resize += (_, _) => ApplyPhotoFrame();
            txbTerminationReason.Leave += (_, _) =>
            {
                string trimmed = txbTerminationReason.Text.Trim();
                if (!string.Equals(txbTerminationReason.Text, trimmed, StringComparison.Ordinal))
                    txbTerminationReason.Text = trimmed;
            };
            ApplyPhotoFrame();
            ShowPhotoPlaceholder(true);
            BindPhotoClicks();
            BindLockedDatePicker(dtpStartDate, "Cambiar fecha de inicio");
            MouseDown += (_, _) =>
            {
                ClosePhotoMenu();
                CloseDateUnlockMenu();
            };
            Deactivate += (_, _) =>
            {
                if (photoMenu != null && !photoMenu.IsDisposed && photoMenu.ContainsFocus)
                    return;
                if (dateUnlockMenu != null && !dateUnlockMenu.IsDisposed && dateUnlockMenu.ContainsFocus)
                    return;
                ClosePhotoMenu();
                CloseDateUnlockMenu();
            };
            rdbMale.CheckedChanged += (_, _) => { if (rdbMale.Checked) rdbFemale.Checked = false; };
            rdbFemale.CheckedChanged += (_, _) => { if (rdbFemale.Checked) rdbMale.Checked = false; };
            chbDocOther.CheckedChanged += (_, _) => UpdateDocOtherState(focusIfChecked: true);
            pnlDocOther.MouseDown += (_, _) =>
            {
                if (!chbDocOther.Checked)
                    chbDocOther.Checked = true;
            };
            UpdateDocOtherState(focusIfChecked: false);
        }

        private void FrmEmployeesAdd_Load(object? sender, EventArgs e)
        {
            PrepareForm();
        }

        /// <summary>
        /// Carga combos, datos y fotografía antes de mostrar el formulario, para que no aparezcan vacíos ni parpadeen.
        /// </summary>
        internal void PrepareForm()
        {
            if (initialLoadDone)
                return;

            initialLoadDone = true;
            cls ??= new();
            cls._frmAdd ??= this;

            SuspendLayout();
            try
            {
                cls.BeginFormAdd();
                UpdateIdEmployeeBorder();
                UpdateFormatBorders();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        protected override void SetVisibleCore(bool value)
        {
            if (value && !initialLoadDone)
            {
                if (!IsHandleCreated)
                    CreateHandle();
                PrepareForm();
            }

            base.SetVisibleCore(value);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        /// <summary>
        /// CURP, RFC e IMSS se validan solo si tienen texto. El borde naranja avisa que el formato no corresponde.
        /// </summary>
        internal void UpdateFormatBorders()
        {
            ApplyFormatBorder(pnlCurp, txbCurp, ClsEmployeeFieldFormat.IsBlankOrValidCurp(txbCurp.Text));
            ApplyFormatBorder(pnlRfc, txbRfc, ClsEmployeeFieldFormat.IsBlankOrValidRfc(txbRfc.Text));
            ApplyFormatBorder(pnlImss, txbImss, ClsEmployeeFieldFormat.IsBlankOrValidImss(txbImss.Text));
        }

        private static void ApplyFormatBorder(AntdUI.Panel panel, TextBox textBox, bool valid)
        {
            Color normal = Color.FromArgb(206, 212, 224);
            Color invalid = Color.FromArgb(249, 115, 22);
            bool emphasize = textBox.Focused;

            if (valid)
            {
                panel.BorderWidth = 1F;
                panel.BorderColor = emphasize ? AntdTheme.Primary : normal;
                return;
            }

            panel.BorderWidth = 2F;
            panel.BorderColor = invalid;
        }

        private static void AllowOnlyDigits(TextBox textBox)
        {
            textBox.KeyPress += (_, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            textBox.TextChanged += (_, _) =>
            {
                string digits = new string(textBox.Text.Where(char.IsDigit).ToArray());
                if (digits == textBox.Text)
                    return;

                int caret = textBox.SelectionStart;
                textBox.Text = digits;
                textBox.SelectionStart = Math.Min(caret, textBox.Text.Length);
            };
        }

        /// <summary>
        /// Mientras se captura un alta, el borde del código queda amarillo si todavía no es válido:
        /// 6 dígitos con Luhn, o 6 caracteres si empieza con letra.
        /// </summary>
        internal void UpdateIdEmployeeBorder()
        {
            Color normal = Color.FromArgb(206, 212, 224);
            Color invalid = Color.FromArgb(234, 179, 8);

            if (txbIdEmployee.ReadOnly || string.IsNullOrWhiteSpace(txbIdEmployee.Text))
            {
                pnlIdEmployee.BorderWidth = 1F;
                pnlIdEmployee.BorderColor = normal;
                return;
            }

            bool valid = ClsIdEmployeeGenerator.IsValidEmployeeId(txbIdEmployee.Text, out _);
            pnlIdEmployee.BorderWidth = valid ? 1F : 2F;
            pnlIdEmployee.BorderColor = valid ? normal : invalid;
        }

        internal int PhotoCornerRadius => Math.Max(0, pnlPhoto.Radius - 1);

        internal Color PhotoFrameColor => pnlPhoto.Back ?? Color.FromArgb(244, 245, 250);

        private void ApplyPhotoFrame()
        {
            const int inset = 1;
            picPhoto.Dock = DockStyle.None;
            if (picPhoto.Region != null)
            {
                picPhoto.Region.Dispose();
                picPhoto.Region = null;
            }

            picPhoto.SetBounds(
                inset,
                inset,
                Math.Max(1, pnlPhoto.Width - (inset * 2)),
                Math.Max(1, pnlPhoto.Height - (inset * 2)));

            if (avaPhoto != null)
            {
                avaPhoto.Radius = PhotoCornerRadius;
                avaPhoto.SetBounds(picPhoto.Left, picPhoto.Top, picPhoto.Width, picPhoto.Height);
            }
        }

        /// <summary>Sin fotografía se muestra el SVG de persona; con foto se oculta y queda el PictureBox.</summary>
        internal void ShowPhotoPlaceholder(bool show)
        {
            EnsurePhotoPlaceholder();
            ApplyPhotoFrame();
            avaPhoto.Visible = show;
            picPhoto.Visible = !show;
            if (show)
                avaPhoto.BringToFront();
            else
                picPhoto.BringToFront();
        }

        private void EnsurePhotoPlaceholder()
        {
            if (avaPhoto != null)
                return;

            avaPhoto = new AntdUI.Avatar
            {
                Name = "avaPhoto",
                ImageSvg = PhotoPlaceholderSvg,
                BackColor = Color.FromArgb(244, 245, 250),
                ForeColor = AntdTheme.TextMuted,
                Square = true,
                Round = false,
                Radius = PhotoCornerRadius,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            pnlPhoto.Controls.Add(avaPhoto);
            toolTip.SetToolTip(avaPhoto, "Fotografía del empleado");
            BindPhotoClick(avaPhoto);
        }

        private void BindPhotoClicks()
        {
            BindPhotoClick(picPhoto);
            BindPhotoClick(pnlPhoto);
            BindPhotoDismissClicks(this);
        }

        private void BindPhotoClick(Control control)
        {
            control.MouseUp += Photo_MouseUp;
        }

        private void BindPhotoDismissClicks(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                if (child == pnlPhoto || child == picPhoto || child == avaPhoto)
                    continue;

                child.MouseDown += (_, _) =>
                {
                    ClosePhotoMenu();
                    CloseDateUnlockMenu();
                };
                if (child.HasChildren)
                    BindPhotoDismissClicks(child);
            }
        }

        private void Photo_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left && e.Button != MouseButtons.Right)
                return;

            if (photoMenu != null && !photoMenu.IsDisposed && photoMenu.Visible)
            {
                ClosePhotoMenu();
                return;
            }

            ShowPhotoMenu();
        }

        private void ShowPhotoMenu()
        {
            ClosePhotoMenu();

            AntdUI.IContextMenuStripItem[] items =
            [
                new AntdUI.ContextMenuStripItem("Descargar foto").SetIcon(PhotoDownloadSvg).SetID("download"),
                new AntdUI.ContextMenuStripItem("Subir foto").SetIcon(PhotoLoadSvg).SetID("load"),
                new AntdUI.ContextMenuStripItem("Refrescar").SetIcon(PhotoRefreshSvg).SetID("refresh"),
                new AntdUI.ContextMenuStripItem("Ir a carpeta").SetIcon(PhotoFolderSvg).SetID("folder")
            ];

            photoMenu = AntdUI.ContextMenuStrip.open(pnlPhoto, item =>
            {
                if (cls == null)
                    return;

                switch (item.ID)
                {
                    case "download":
                        cls.DownloadEmployeePhoto();
                        break;
                    case "load":
                        cls.LoadEmployeePhotoFromFile();
                        break;
                    case "refresh":
                        cls.RefreshEmployeePhoto();
                        break;
                    case "folder":
                        cls.OpenEmployeePhotoFolder();
                        break;
                }
            }, items);
        }

        private void ClosePhotoMenu()
        {
            if (photoMenu == null || photoMenu.IsDisposed)
            {
                photoMenu = null;
                return;
            }

            photoMenu.Close();
            photoMenu = null;
        }

        internal void SetDateLocked(AntdDatePicker picker, bool locked)
        {
            if (locked)
                lockedDatePickers.Add(picker);
            else
                lockedDatePickers.Remove(picker);

            picker.ReadOnly = locked;
            picker.AllowClear = !locked;
            picker.UseContextMenu = !locked;
            picker.BackColor = locked ? Color.FromArgb(238, 240, 244) : Color.White;
            picker.BorderColor = Color.FromArgb(206, 212, 224);
            picker.BorderHover = locked ? Color.FromArgb(206, 212, 224) : Color.FromArgb(140, 66, 186);
            picker.BorderActive = locked ? Color.FromArgb(206, 212, 224) : Color.FromArgb(122, 44, 166);
            toolTip.SetToolTip(
                picker,
                locked
                    ? "Fecha bloqueada. Doble clic o clic derecho para desbloquear."
                    : string.Empty);
        }

        private bool IsDateLocked(AntdDatePicker picker) => lockedDatePickers.Contains(picker);

        private void BindLockedDatePicker(AntdDatePicker picker, string unlockTitle)
        {
            dateUnlockTitles[picker] = unlockTitle;
            picker.MouseDown += (_, e) =>
            {
                if (!IsDateLocked(picker))
                    return;

                if (e.Button == MouseButtons.Left && e.Clicks == 2)
                    BeginInvoke(() => TryUnlockDatePicker(picker));
            };

            picker.MouseUp += (_, e) =>
            {
                if (!IsDateLocked(picker) || e.Button != MouseButtons.Right)
                    return;

                ShowDateUnlockMenu(picker);
            };
        }

        private void ShowDateUnlockMenu(AntdDatePicker picker)
        {
            ClosePhotoMenu();
            CloseDateUnlockMenu();

            AntdUI.IContextMenuStripItem[] items =
            [
                new AntdUI.ContextMenuStripItem("Desbloquear").SetIcon(UnlockSvg).SetID("unlock")
            ];

            dateUnlockMenu = AntdUI.ContextMenuStrip.open(picker, item =>
            {
                if (item.ID == "unlock")
                    BeginInvoke(() => TryUnlockDatePicker(picker));
            }, items);
        }

        private void CloseDateUnlockMenu()
        {
            if (dateUnlockMenu == null || dateUnlockMenu.IsDisposed)
            {
                dateUnlockMenu = null;
                return;
            }

            dateUnlockMenu.Close();
            dateUnlockMenu = null;
        }

        private void TryUnlockDatePicker(AntdDatePicker picker)
        {
            if (!IsDateLocked(picker))
                return;

            CloseDateUnlockMenu();
            dateUnlockTitles.TryGetValue(picker, out string? title);
            if (!FrmPasswordConfirm.Confirm(this, title))
                return;

            SetDateLocked(picker, false);
            picker.Focus();
        }

        internal void RefreshAge()
        {
            if (string.IsNullOrWhiteSpace(dtpDateBirth.Text))
            {
                txbAge.Text = "";
                return;
            }

            DateTime birth = dtpDateBirth.Value.Date;
            if (birth > DateTime.Today)
            {
                txbAge.Text = "";
                return;
            }

            int age = DateTime.Today.Year - birth.Year;
            if (birth > DateTime.Today.AddYears(-age))
                age--;
            txbAge.Text = age.ToString();
        }

        internal void UpdateDocOtherState(bool focusIfChecked)
        {
            bool enabled = chbDocOther.Checked;
            Color back = enabled ? Color.White : Color.FromArgb(238, 240, 244);

            txbDocOther.Enabled = enabled;
            txbDocOther.BackColor = back;
            pnlDocOther.Back = back;

            if (enabled && focusIfChecked && Visible)
                txbDocOther.Focus();
        }

        private void ApplyAntdLook()
        {
            AntdInputHost.Bind(pnlName, txbName);
            AntdInputHost.Bind(pnlLastNamePat, txbLastNamePat);
            AntdInputHost.Bind(pnlLastNameMat, txbLastNameMat);
            AntdInputHost.Bind(pnlCurp, txbCurp, () => !ClsEmployeeFieldFormat.IsBlankOrValidCurp(txbCurp.Text));
            AntdInputHost.Bind(pnlRfc, txbRfc, () => !ClsEmployeeFieldFormat.IsBlankOrValidRfc(txbRfc.Text));
            AntdInputHost.Bind(pnlImss, txbImss, () => !ClsEmployeeFieldFormat.IsBlankOrValidImss(txbImss.Text));
            AntdInputHost.Bind(pnlDocOther, txbDocOther);
            AntdInputHost.Bind(pnlTerminationReason, txbTerminationReason);
            AntdInputHost.Bind(pnlComments, txbComments);
            AntdInputHost.Bind(pnlEmergencyContact, txbEmergencyContact);
            AntdInputHost.Bind(pnlEmergencyPhone, txbEmergencyPhone);
            AntdInputHost.Bind(pnlBeneficiaryName, txbBeneficiaryName);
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
