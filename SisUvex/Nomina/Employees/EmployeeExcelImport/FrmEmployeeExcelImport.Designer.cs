namespace SisUvex.Nomina.Employees.EmployeeExcelImport
{
    partial class FrmEmployeeExcelImport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEmployeeExcelImport));
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            pnlCardExcel = new AntdUI.Panel();
            lblCardExcel = new AntdUI.Label();
            lblExcelPath = new AntdUI.Label();
            pnlExcelPath = new AntdUI.Panel();
            txbExcelPath = new TextBox();
            btnSearchExcel = new AntdUI.Button();
            btnTemplate = new AntdUI.Button();
            lblSheetExcel = new AntdUI.Label();
            cboSheetsExcel = new SisUvex.Nomina.Asistencia_AS.AntdComboBox();
            lblSheetExcelInfo = new AntdUI.Label();
            pnlHeader = new AntdUI.Panel();
            lblTitle = new AntdUI.Label();
            pnlGrid = new AntdUI.Panel();
            dgvPlants = new DataGridView();
            pnlErrors = new AntdUI.Panel();
            rtbErrors = new RichTextBox();
            panel1 = new AntdUI.Panel();
            label2 = new AntdUI.Label();
            txbSumSelect = new TextBox();
            label1 = new AntdUI.Label();
            txbCountSelected = new TextBox();
            btnSavePlants = new AntdUI.Button();
            panel2 = new AntdUI.Panel();
            pnlCardExcel.SuspendLayout();
            pnlExcelPath.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlants).BeginInit();
            pnlErrors.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCardExcel
            // 
            pnlCardExcel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlCardExcel.Back = Color.White;
            pnlCardExcel.BorderColor = Color.FromArgb(228, 228, 238);
            pnlCardExcel.BorderWidth = 1F;
            pnlCardExcel.Controls.Add(lblCardExcel);
            pnlCardExcel.Controls.Add(lblExcelPath);
            pnlCardExcel.Controls.Add(pnlExcelPath);
            pnlCardExcel.Controls.Add(btnSearchExcel);
            pnlCardExcel.Controls.Add(btnTemplate);
            pnlCardExcel.Controls.Add(lblSheetExcel);
            pnlCardExcel.Controls.Add(cboSheetsExcel);
            pnlCardExcel.Controls.Add(lblSheetExcelInfo);
            pnlCardExcel.Location = new Point(12, 60);
            pnlCardExcel.Name = "pnlCardExcel";
            pnlCardExcel.Radius = 10;
            pnlCardExcel.Size = new Size(1118, 100);
            pnlCardExcel.TabIndex = 4;
            // 
            // lblCardExcel
            // 
            lblCardExcel.BackColor = Color.Transparent;
            lblCardExcel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCardExcel.ForeColor = Color.FromArgb(30, 41, 59);
            lblCardExcel.Location = new Point(12, 4);
            lblCardExcel.Name = "lblCardExcel";
            lblCardExcel.Size = new Size(180, 24);
            lblCardExcel.TabIndex = 0;
            lblCardExcel.Text = "Archivo de Excel";
            // 
            // lblExcelPath
            // 
            lblExcelPath.BackColor = Color.Transparent;
            lblExcelPath.Font = new Font("Segoe UI", 9.5F);
            lblExcelPath.ForeColor = Color.FromArgb(51, 65, 85);
            lblExcelPath.Location = new Point(31, 31);
            lblExcelPath.Name = "lblExcelPath";
            lblExcelPath.Size = new Size(85, 28);
            lblExcelPath.TabIndex = 1;
            lblExcelPath.Text = "Ruta archivo";
            lblExcelPath.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlExcelPath
            // 
            pnlExcelPath.Back = Color.White;
            pnlExcelPath.BackColor = Color.Transparent;
            pnlExcelPath.BorderColor = Color.FromArgb(206, 212, 224);
            pnlExcelPath.BorderWidth = 1F;
            pnlExcelPath.Controls.Add(txbExcelPath);
            pnlExcelPath.Location = new Point(122, 31);
            pnlExcelPath.Name = "pnlExcelPath";
            pnlExcelPath.Radius = 8;
            pnlExcelPath.Size = new Size(358, 28);
            pnlExcelPath.TabIndex = 2;
            // 
            // txbExcelPath
            // 
            txbExcelPath.BackColor = Color.White;
            txbExcelPath.BorderStyle = BorderStyle.None;
            txbExcelPath.Enabled = false;
            txbExcelPath.Font = new Font("Segoe UI", 10F);
            txbExcelPath.Location = new Point(6, 5);
            txbExcelPath.Name = "txbExcelPath";
            txbExcelPath.ReadOnly = true;
            txbExcelPath.Size = new Size(346, 18);
            txbExcelPath.TabIndex = 0;
            txbExcelPath.TabStop = false;
            // 
            // btnSearchExcel
            // 
            btnSearchExcel.BackActive = Color.FromArgb(225, 210, 245);
            btnSearchExcel.BackHover = Color.FromArgb(240, 230, 250);
            btnSearchExcel.BorderWidth = 1.5F;
            btnSearchExcel.Cursor = Cursors.Hand;
            btnSearchExcel.DefaultBack = Color.White;
            btnSearchExcel.DefaultBorderColor = Color.FromArgb(122, 44, 166);
            btnSearchExcel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearchExcel.ForeColor = Color.FromArgb(122, 44, 166);
            btnSearchExcel.IconSize = new Size(16, 16);
            btnSearchExcel.IconSvg = resources.GetString("btnSearchExcel.IconSvg");
            btnSearchExcel.Location = new Point(486, 27);
            btnSearchExcel.Name = "btnSearchExcel";
            btnSearchExcel.Radius = 8;
            btnSearchExcel.Size = new Size(99, 36);
            btnSearchExcel.TabIndex = 3;
            btnSearchExcel.Text = "Examinar";
            // 
            // btnTemplate
            // 
            btnTemplate.BackActive = Color.FromArgb(98, 28, 138);
            btnTemplate.BackColor = Color.FromArgb(122, 44, 166);
            btnTemplate.BackHover = Color.FromArgb(140, 66, 186);
            btnTemplate.Cursor = Cursors.Hand;
            btnTemplate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTemplate.ForeColor = Color.White;
            btnTemplate.IconGap = 0.5F;
            btnTemplate.IconSize = new Size(16, 16);
            btnTemplate.IconSvg = resources.GetString("btnTemplate.IconSvg");
            btnTemplate.Location = new Point(615, 57);
            btnTemplate.Name = "btnTemplate";
            btnTemplate.Radius = 8;
            btnTemplate.Size = new Size(157, 34);
            btnTemplate.TabIndex = 4;
            btnTemplate.Text = "Descargar plantilla";
            btnTemplate.Type = AntdUI.TTypeMini.Primary;
            // 
            // lblSheetExcel
            // 
            lblSheetExcel.BackColor = Color.Transparent;
            lblSheetExcel.Font = new Font("Segoe UI", 9.5F);
            lblSheetExcel.ForeColor = Color.FromArgb(51, 65, 85);
            lblSheetExcel.Location = new Point(8, 65);
            lblSheetExcel.Name = "lblSheetExcel";
            lblSheetExcel.Size = new Size(108, 28);
            lblSheetExcel.TabIndex = 5;
            lblSheetExcel.Text = "Hoja seleccionada";
            lblSheetExcel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboSheetsExcel
            // 
            cboSheetsExcel.BackColor = Color.White;
            cboSheetsExcel.BorderColorActive = Color.FromArgb(122, 44, 166);
            cboSheetsExcel.BorderColorNormal = Color.FromArgb(206, 212, 224);
            cboSheetsExcel.CornerRadius = 6;
            cboSheetsExcel.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSheetsExcel.Font = new Font("Segoe UI", 10F);
            cboSheetsExcel.FormattingEnabled = true;
            cboSheetsExcel.Location = new Point(122, 67);
            cboSheetsExcel.Margin = new Padding(0, 3, 3, 3);
            cboSheetsExcel.Name = "cboSheetsExcel";
            cboSheetsExcel.OuterColor = Color.White;
            cboSheetsExcel.Size = new Size(358, 25);
            cboSheetsExcel.TabIndex = 6;
            // 
            // lblSheetExcelInfo
            // 
            lblSheetExcelInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSheetExcelInfo.BackColor = Color.Transparent;
            lblSheetExcelInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSheetExcelInfo.ForeColor = Color.FromArgb(220, 38, 38);
            lblSheetExcelInfo.Location = new Point(486, 71);
            lblSheetExcelInfo.Margin = new Padding(3, 0, 3, 3);
            lblSheetExcelInfo.Name = "lblSheetExcelInfo";
            lblSheetExcelInfo.Size = new Size(1783, 20);
            lblSheetExcelInfo.TabIndex = 7;
            lblSheetExcelInfo.Text = "";
            lblSheetExcelInfo.Visible = false;
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.Back = Color.FromArgb(122, 44, 166);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Location = new Point(12, 12);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Radius = 8;
            pnlHeader.Size = new Size(1077, 40);
            pnlHeader.TabIndex = 3;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(450, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Tag = "lotData";
            lblTitle.Text = "Registro de plantas de lote por excel";
            // 
            // pnlGrid
            // 
            pnlGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGrid.Back = Color.White;
            pnlGrid.BackColor = SystemColors.ControlLightLight;
            pnlGrid.BorderColor = Color.FromArgb(201, 184, 225);
            pnlGrid.BorderWidth = 1F;
            pnlGrid.Controls.Add(dgvPlants);
            pnlGrid.Location = new Point(18, 293);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Radius = 8;
            pnlGrid.Size = new Size(1142, 381);
            pnlGrid.TabIndex = 7;
            // 
            // dgvPlants
            // 
            dgvPlants.AllowUserToAddRows = false;
            dgvPlants.AllowUserToDeleteRows = false;
            dgvPlants.AllowUserToResizeColumns = false;
            dgvPlants.AllowUserToResizeRows = false;
            dgvPlants.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPlants.BackgroundColor = Color.White;
            dgvPlants.BorderStyle = BorderStyle.None;
            dgvPlants.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvPlants.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvPlants.ColumnHeadersHeight = 30;
            dgvPlants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(222, 206, 244);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvPlants.DefaultCellStyle = dataGridViewCellStyle5;
            dgvPlants.EnableHeadersVisualStyles = false;
            dgvPlants.GridColor = Color.FromArgb(214, 218, 230);
            dgvPlants.ImeMode = ImeMode.NoControl;
            dgvPlants.Location = new Point(4, 4);
            dgvPlants.Name = "dgvPlants";
            dgvPlants.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvPlants.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvPlants.RowHeadersVisible = false;
            dgvPlants.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvPlants.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvPlants.Size = new Size(1134, 373);
            dgvPlants.TabIndex = 0;
            // 
            // pnlErrors
            // 
            pnlErrors.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlErrors.Back = Color.FromArgb(254, 242, 242);
            pnlErrors.BorderColor = Color.FromArgb(248, 180, 180);
            pnlErrors.BorderWidth = 1F;
            pnlErrors.Controls.Add(rtbErrors);
            pnlErrors.Location = new Point(12, 166);
            pnlErrors.Name = "pnlErrors";
            pnlErrors.Radius = 10;
            pnlErrors.Size = new Size(1044, 74);
            pnlErrors.TabIndex = 8;
            pnlErrors.Visible = false;
            // 
            // rtbErrors
            // 
            rtbErrors.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbErrors.BackColor = Color.FromArgb(254, 242, 242);
            rtbErrors.BorderStyle = BorderStyle.None;
            rtbErrors.DetectUrls = false;
            rtbErrors.Font = new Font("Segoe UI", 9F);
            rtbErrors.ForeColor = Color.FromArgb(153, 27, 27);
            rtbErrors.Location = new Point(10, 6);
            rtbErrors.Name = "rtbErrors";
            rtbErrors.ReadOnly = true;
            rtbErrors.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbErrors.Size = new Size(1025, 64);
            rtbErrors.TabIndex = 0;
            rtbErrors.Text = "";
            // 
            // panel1
            // 
            panel1.Back = Color.Lavender;
            panel1.BackColor = Color.Transparent;
            panel1.BorderColor = Color.FromArgb(206, 212, 224);
            panel1.BorderWidth = 1F;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txbSumSelect);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txbCountSelected);
            panel1.Location = new Point(11, 13);
            panel1.Name = "panel1";
            panel1.Radius = 8;
            panel1.Size = new Size(270, 28);
            panel1.TabIndex = 9;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(51, 65, 85);
            label2.Location = new Point(129, 0);
            label2.Margin = new Padding(3, 3, 0, 3);
            label2.Name = "label2";
            label2.Size = new Size(88, 28);
            label2.TabIndex = 22;
            label2.Text = "Seleccionados:";
            // 
            // txbSumSelect
            // 
            txbSumSelect.BackColor = Color.Lavender;
            txbSumSelect.BorderStyle = BorderStyle.None;
            txbSumSelect.Enabled = false;
            txbSumSelect.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic);
            txbSumSelect.Location = new Point(215, 6);
            txbSumSelect.Margin = new Padding(0, 3, 3, 3);
            txbSumSelect.Name = "txbSumSelect";
            txbSumSelect.ReadOnly = true;
            txbSumSelect.Size = new Size(51, 18);
            txbSumSelect.TabIndex = 21;
            txbSumSelect.TabStop = false;
            txbSumSelect.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(51, 65, 85);
            label1.Location = new Point(10, 0);
            label1.Margin = new Padding(3, 3, 0, 3);
            label1.Name = "label1";
            label1.Size = new Size(64, 28);
            label1.TabIndex = 20;
            label1.Text = "Total:";
            // 
            // txbCountSelected
            // 
            txbCountSelected.BackColor = Color.Lavender;
            txbCountSelected.BorderStyle = BorderStyle.None;
            txbCountSelected.Enabled = false;
            txbCountSelected.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic);
            txbCountSelected.Location = new Point(50, 6);
            txbCountSelected.Margin = new Padding(0, 3, 3, 3);
            txbCountSelected.Name = "txbCountSelected";
            txbCountSelected.ReadOnly = true;
            txbCountSelected.Size = new Size(49, 18);
            txbCountSelected.TabIndex = 1;
            txbCountSelected.TabStop = false;
            txbCountSelected.TextAlign = HorizontalAlignment.Center;
            // 
            // btnSavePlants
            // 
            btnSavePlants.BackActive = Color.FromArgb(98, 28, 138);
            btnSavePlants.BackColor = Color.FromArgb(122, 44, 166);
            btnSavePlants.BackHover = Color.FromArgb(140, 66, 186);
            btnSavePlants.Cursor = Cursors.Hand;
            btnSavePlants.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSavePlants.ForeColor = Color.White;
            btnSavePlants.IconSize = new Size(16, 16);
            btnSavePlants.IconSvg = resources.GetString("btnSavePlants.IconSvg");
            btnSavePlants.Location = new Point(287, 10);
            btnSavePlants.Name = "btnSavePlants";
            btnSavePlants.Radius = 8;
            btnSavePlants.Size = new Size(133, 35);
            btnSavePlants.TabIndex = 10;
            btnSavePlants.Text = "Guardar plantas";
            btnSavePlants.Type = AntdUI.TTypeMini.Primary;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.Back = Color.White;
            panel2.BorderColor = Color.FromArgb(228, 228, 238);
            panel2.BorderWidth = 1F;
            panel2.Controls.Add(btnSavePlants);
            panel2.Controls.Add(panel1);
            panel2.Location = new Point(7, 246);
            panel2.Name = "panel2";
            panel2.Radius = 10;
            panel2.Size = new Size(1163, 437);
            panel2.TabIndex = 11;
            // 
            // FrmEmployeeExcelImport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1176, 686);
            Controls.Add(pnlErrors);
            Controls.Add(pnlGrid);
            Controls.Add(pnlCardExcel);
            Controls.Add(pnlHeader);
            Controls.Add(panel2);
            Name = "FrmEmployeeExcelImport";
            Text = "FrmEmployeeExcelImport";
            pnlCardExcel.ResumeLayout(false);
            pnlExcelPath.ResumeLayout(false);
            pnlExcelPath.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPlants).EndInit();
            pnlErrors.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private AntdUI.Panel pnlCardExcel;
        private AntdUI.Label lblCardExcel;
        private AntdUI.Label lblExcelPath;
        private AntdUI.Panel pnlExcelPath;
        public TextBox txbExcelPath;
        private AntdUI.Button btnSearchExcel;
        private AntdUI.Button btnTemplate;
        private AntdUI.Label lblSheetExcel;
        public Asistencia_AS.AntdComboBox cboSheetsExcel;
        public AntdUI.Label lblSheetExcelInfo;
        private AntdUI.Panel pnlHeader;
        public AntdUI.Label lblTitle;
        private AntdUI.Panel pnlGrid;
        public DataGridView dgvPlants;
        public AntdUI.Panel pnlErrors;
        public RichTextBox rtbErrors;
        private AntdUI.Panel panel1;
        private AntdUI.Label label2;
        public TextBox txbSumSelect;
        private AntdUI.Label label1;
        public TextBox txbCountSelected;
        private AntdUI.Button btnSavePlants;
        private AntdUI.Panel panel2;
    }
}