namespace SisUvex.Nomina.Employees.EmployeeExcelImport
{
    partial class FrmEmployeeTemplateDownload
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new AntdUI.Panel();
            lblTitle = new AntdUI.Label();
            pnlGroups = new AntdUI.Panel();
            flpGroups = new FlowLayoutPanel();
            chbSelectAll = new AntdUI.Checkbox();
            pnlColumns = new AntdUI.Panel();
            flpColumns = new FlowLayoutPanel();
            chbIdSheets = new AntdUI.Checkbox();
            lblIdSheetsInfo = new Label();
            lblSelected = new Label();
            btnCancel = new AntdUI.Button();
            btnDownload = new AntdUI.Button();
            pnlHeader.SuspendLayout();
            pnlGroups.SuspendLayout();
            flpGroups.SuspendLayout();
            pnlColumns.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Back = Color.FromArgb(122, 44, 166);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Location = new Point(12, 12);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Radius = 8;
            pnlHeader.Size = new Size(676, 40);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(640, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Columnas de la plantilla de empleados";
            // 
            // pnlGroups
            // 
            pnlGroups.Back = Color.FromArgb(247, 244, 252);
            pnlGroups.BorderColor = Color.FromArgb(201, 184, 225);
            pnlGroups.BorderWidth = 1F;
            pnlGroups.Controls.Add(flpGroups);
            pnlGroups.Location = new Point(12, 60);
            pnlGroups.Name = "pnlGroups";
            pnlGroups.Radius = 8;
            pnlGroups.Size = new Size(676, 42);
            pnlGroups.TabIndex = 1;
            // 
            // flpGroups
            // 
            flpGroups.AutoScroll = true;
            flpGroups.BackColor = Color.FromArgb(247, 244, 252);
            flpGroups.Controls.Add(chbSelectAll);
            flpGroups.Location = new Point(12, 6);
            flpGroups.Name = "flpGroups";
            flpGroups.Size = new Size(652, 30);
            flpGroups.TabIndex = 0;
            flpGroups.WrapContents = false;
            // 
            // chbSelectAll
            // 
            chbSelectAll.BackColor = Color.Transparent;
            chbSelectAll.Fill = Color.FromArgb(122, 44, 166);
            chbSelectAll.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            chbSelectAll.ForeColor = Color.FromArgb(30, 41, 59);
            chbSelectAll.Margin = new Padding(0, 2, 16, 2);
            chbSelectAll.Name = "chbSelectAll";
            chbSelectAll.Size = new Size(160, 26);
            chbSelectAll.TabIndex = 0;
            chbSelectAll.Text = "Seleccionar todo";
            // 
            // pnlColumns
            // 
            pnlColumns.Back = Color.White;
            pnlColumns.BorderColor = Color.FromArgb(228, 228, 238);
            pnlColumns.BorderWidth = 1F;
            pnlColumns.Controls.Add(flpColumns);
            pnlColumns.Location = new Point(12, 110);
            pnlColumns.Name = "pnlColumns";
            pnlColumns.Radius = 8;
            pnlColumns.Size = new Size(676, 296);
            pnlColumns.TabIndex = 2;
            // 
            // flpColumns
            // 
            flpColumns.AutoScroll = true;
            flpColumns.BackColor = Color.White;
            flpColumns.FlowDirection = FlowDirection.TopDown;
            flpColumns.Location = new Point(12, 12);
            flpColumns.Name = "flpColumns";
            flpColumns.Size = new Size(652, 272);
            flpColumns.TabIndex = 0;
            // 
            // chbIdSheets
            // 
            chbIdSheets.BackColor = Color.Transparent;
            chbIdSheets.Checked = true;
            chbIdSheets.CheckState = CheckState.Checked;
            chbIdSheets.Fill = Color.FromArgb(122, 44, 166);
            chbIdSheets.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            chbIdSheets.ForeColor = Color.FromArgb(30, 41, 59);
            chbIdSheets.Location = new Point(24, 416);
            chbIdSheets.Name = "chbIdSheets";
            chbIdSheets.Size = new Size(130, 26);
            chbIdSheets.TabIndex = 3;
            chbIdSheets.Text = "Hojas con ID";
            // 
            // lblIdSheetsInfo
            // 
            lblIdSheetsInfo.BackColor = Color.Transparent;
            lblIdSheetsInfo.Font = new Font("Segoe UI", 9F);
            lblIdSheetsInfo.ForeColor = Color.FromArgb(100, 116, 139);
            lblIdSheetsInfo.Location = new Point(158, 416);
            lblIdSheetsInfo.Name = "lblIdSheetsInfo";
            lblIdSheetsInfo.Size = new Size(530, 26);
            lblIdSheetsInfo.TabIndex = 4;
            lblIdSheetsInfo.Text = "Agrega una hoja de consulta con los códigos de cada catálogo seleccionado.";
            lblIdSheetsInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSelected
            // 
            lblSelected.BackColor = Color.Transparent;
            lblSelected.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSelected.ForeColor = Color.FromArgb(51, 65, 85);
            lblSelected.Location = new Point(14, 458);
            lblSelected.Name = "lblSelected";
            lblSelected.Size = new Size(380, 24);
            lblSelected.TabIndex = 5;
            lblSelected.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCancel
            // 
            btnCancel.BackActive = Color.FromArgb(226, 232, 240);
            btnCancel.BackHover = Color.FromArgb(241, 245, 249);
            btnCancel.BorderWidth = 1.5F;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DefaultBack = Color.White;
            btnCancel.DefaultBorderColor = Color.FromArgb(148, 163, 184);
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.Location = new Point(440, 453);
            btnCancel.Name = "btnCancel";
            btnCancel.Radius = 8;
            btnCancel.Size = new Size(100, 34);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancelar";
            // 
            // btnDownload
            // 
            btnDownload.BackActive = Color.FromArgb(98, 28, 138);
            btnDownload.BackColor = Color.FromArgb(122, 44, 166);
            btnDownload.BackHover = Color.FromArgb(140, 66, 186);
            btnDownload.Cursor = Cursors.Hand;
            btnDownload.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDownload.ForeColor = Color.White;
            btnDownload.Location = new Point(548, 453);
            btnDownload.Name = "btnDownload";
            btnDownload.Radius = 8;
            btnDownload.Size = new Size(140, 34);
            btnDownload.TabIndex = 6;
            btnDownload.Text = "Descargar";
            btnDownload.Type = AntdUI.TTypeMini.Primary;
            // 
            // FrmEmployeeTemplateDownload
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 250);
            ClientSize = new Size(700, 500);
            Controls.Add(pnlHeader);
            Controls.Add(pnlGroups);
            Controls.Add(pnlColumns);
            Controls.Add(chbIdSheets);
            Controls.Add(lblIdSheetsInfo);
            Controls.Add(lblSelected);
            Controls.Add(btnCancel);
            Controls.Add(btnDownload);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEmployeeTemplateDownload";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Descargar plantilla";
            pnlHeader.ResumeLayout(false);
            pnlGroups.ResumeLayout(false);
            flpGroups.ResumeLayout(false);
            pnlColumns.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel pnlHeader;
        private AntdUI.Label lblTitle;
        private AntdUI.Panel pnlGroups;
        private FlowLayoutPanel flpGroups;
        private AntdUI.Checkbox chbSelectAll;
        private AntdUI.Panel pnlColumns;
        private FlowLayoutPanel flpColumns;
        private AntdUI.Checkbox chbIdSheets;
        private Label lblIdSheetsInfo;
        private Label lblSelected;
        private AntdUI.Button btnCancel;
        private AntdUI.Button btnDownload;
    }
}
