namespace SisUvex.Catalogos.Metods.Forms.Password
{
    partial class FrmPasswordConfirm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            lblTitle = new AntdUI.Label();
            btnClose = new AntdUI.Button();
            lblPrompt = new AntdUI.Label();
            txbPassword = new AntdUI.Input();
            lblError = new Label();
            btnCancel = new AntdUI.Button();
            btnConfirm = new AntdUI.Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(122, 44, 166);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(380, 44);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.PrefixColor = Color.White;
            lblTitle.Size = new Size(280, 26);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "  Validación";
            // 
            // btnClose
            // 
            btnClose.BackActive = Color.FromArgb(98, 28, 138);
            btnClose.BackHover = Color.FromArgb(140, 66, 186);
            btnClose.BorderWidth = 0F;
            btnClose.Cursor = Cursors.Hand;
            btnClose.DefaultBack = Color.FromArgb(122, 44, 166);
            btnClose.DefaultBorderColor = Color.FromArgb(122, 44, 166);
            btnClose.ForeColor = Color.White;
            btnClose.IconSize = new Size(14, 14);
            btnClose.Location = new Point(340, 6);
            btnClose.Name = "btnClose";
            btnClose.Radius = 6;
            btnClose.Size = new Size(32, 32);
            btnClose.TabIndex = 4;
            // 
            // lblPrompt
            // 
            lblPrompt.BackColor = Color.Transparent;
            lblPrompt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPrompt.ForeColor = Color.FromArgb(30, 41, 59);
            lblPrompt.Location = new Point(20, 58);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(340, 22);
            lblPrompt.TabIndex = 1;
            lblPrompt.Text = "Ingresa tu contraseña para confirmar";
            // 
            // txbPassword
            // 
            txbPassword.BackColor = Color.White;
            txbPassword.BorderActive = Color.FromArgb(122, 44, 166);
            txbPassword.BorderColor = Color.FromArgb(206, 212, 224);
            txbPassword.BorderHover = Color.FromArgb(140, 66, 186);
            txbPassword.BorderWidth = 1F;
            txbPassword.Font = new Font("Segoe UI", 10F);
            txbPassword.ForeColor = Color.FromArgb(30, 41, 59);
            txbPassword.Location = new Point(20, 86);
            txbPassword.Name = "txbPassword";
            txbPassword.Radius = 8;
            txbPassword.Size = new Size(340, 34);
            txbPassword.TabIndex = 0;
            txbPassword.UseSystemPasswordChar = true;
            // 
            // lblError
            // 
            lblError.BackColor = Color.Transparent;
            lblError.Font = new Font("Segoe UI", 8.5F);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(22, 123);
            lblError.Name = "lblError";
            lblError.Size = new Size(338, 18);
            lblError.TabIndex = 5;
            lblError.Visible = false;
            // 
            // btnCancel
            // 
            btnCancel.BackActive = Color.FromArgb(225, 210, 245);
            btnCancel.BackHover = Color.FromArgb(240, 230, 250);
            btnCancel.BorderWidth = 1.5F;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DefaultBack = Color.White;
            btnCancel.DefaultBorderColor = Color.FromArgb(122, 44, 166);
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(122, 44, 166);
            btnCancel.Location = new Point(150, 148);
            btnCancel.Name = "btnCancel";
            btnCancel.Radius = 8;
            btnCancel.Size = new Size(100, 34);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancelar";
            // 
            // btnConfirm
            // 
            btnConfirm.BackActive = Color.FromArgb(98, 28, 138);
            btnConfirm.BackColor = Color.FromArgb(122, 44, 166);
            btnConfirm.BackHover = Color.FromArgb(140, 66, 186);
            btnConfirm.BorderWidth = 0F;
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(260, 148);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Radius = 8;
            btnConfirm.Size = new Size(100, 34);
            btnConfirm.TabIndex = 1;
            btnConfirm.Text = "Confirmar";
            btnConfirm.Type = AntdUI.TTypeMini.Primary;
            // 
            // FrmPasswordConfirm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(380, 198);
            ControlBox = false;
            Controls.Add(btnConfirm);
            Controls.Add(btnCancel);
            Controls.Add(lblError);
            Controls.Add(txbPassword);
            Controls.Add(lblPrompt);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPasswordConfirm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Validación";
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private AntdUI.Label lblTitle = null!;
        private AntdUI.Button btnClose = null!;
        private AntdUI.Label lblPrompt = null!;
        private AntdUI.Input txbPassword = null!;
        private Label lblError = null!;
        private AntdUI.Button btnCancel = null!;
        private AntdUI.Button btnConfirm = null!;
    }
}
