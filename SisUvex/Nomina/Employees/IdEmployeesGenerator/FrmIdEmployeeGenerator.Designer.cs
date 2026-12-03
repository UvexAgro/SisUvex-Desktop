namespace SisUvex.Nomina.Employees.IdEmployeesGenerator
{
    partial class FrmIdEmployeeGenerator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmIdEmployeeGenerator));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new AntdUI.Panel();
            lblTitle = new AntdUI.Label();
            btnOpenFrmAttendanceType = new AntdUI.Button();
            btnExcel = new AntdUI.Button();
            btnLoad = new AntdUI.Button();
            btnPrint = new AntdUI.Button();
            pnlEmployeeInput = new AntdUI.Panel();
            nudCant = new NumericUpDown();
            label1 = new AntdUI.Label();
            pnlGrid = new AntdUI.Panel();
            dgvReport = new DataGridView();
            Number = new DataGridViewTextBoxColumn();
            Id = new DataGridViewTextBoxColumn();
            label2 = new AntdUI.Label();
            panel1 = new AntdUI.Panel();
            txbIdEmployee = new TextBox();
            button1 = new AntdUI.Button();
            pnlHeader.SuspendLayout();
            pnlEmployeeInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCant).BeginInit();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.Back = Color.FromArgb(122, 44, 166);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnOpenFrmAttendanceType);
            pnlHeader.Location = new Point(12, 12);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Radius = 8;
            pnlHeader.Size = new Size(640, 40);
            pnlHeader.TabIndex = 8;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(318, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Tag = "lotData";
            lblTitle.Text = "Generar códigos de empleados";
            // 
            // btnOpenFrmAttendanceType
            // 
            btnOpenFrmAttendanceType.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOpenFrmAttendanceType.Cursor = Cursors.Hand;
            btnOpenFrmAttendanceType.DefaultBack = Color.White;
            btnOpenFrmAttendanceType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOpenFrmAttendanceType.ForeColor = Color.FromArgb(122, 44, 166);
            btnOpenFrmAttendanceType.IconSize = new Size(15, 15);
            btnOpenFrmAttendanceType.IconSvg = resources.GetString("btnOpenFrmAttendanceType.IconSvg");
            btnOpenFrmAttendanceType.Location = new Point(1701, 5);
            btnOpenFrmAttendanceType.Name = "btnOpenFrmAttendanceType";
            btnOpenFrmAttendanceType.Radius = 8;
            btnOpenFrmAttendanceType.Size = new Size(138, 30);
            btnOpenFrmAttendanceType.TabIndex = 1;
            btnOpenFrmAttendanceType.Text = "Tipo de asistencia";
            // 
            // btnExcel
            // 
            btnExcel.BackActive = Color.FromArgb(225, 210, 245);
            btnExcel.BackHover = Color.FromArgb(240, 230, 250);
            btnExcel.BorderWidth = 1.5F;
            btnExcel.Cursor = Cursors.Hand;
            btnExcel.DefaultBack = Color.White;
            btnExcel.DefaultBorderColor = Color.FromArgb(122, 44, 166);
            btnExcel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnExcel.ForeColor = Color.FromArgb(122, 44, 166);
            btnExcel.IconSize = new Size(16, 16);
            btnExcel.IconSvg = resources.GetString("btnExcel.IconSvg");
            btnExcel.Location = new Point(569, 102);
            btnExcel.Name = "btnExcel";
            btnExcel.Radius = 8;
            btnExcel.Size = new Size(88, 36);
            btnExcel.TabIndex = 10;
            btnExcel.Text = "Excel";
            btnExcel.Click += btnExcel_Click;
            // 
            // btnLoad
            // 
            btnLoad.BackActive = Color.FromArgb(98, 28, 138);
            btnLoad.BackColor = Color.FromArgb(122, 44, 166);
            btnLoad.BackHover = Color.FromArgb(140, 66, 186);
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoad.ForeColor = Color.White;
            btnLoad.IconSize = new Size(16, 16);
            btnLoad.IconSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M8 5v14l11-7z\"/></svg>";
            btnLoad.Location = new Point(211, 103);
            btnLoad.Name = "btnLoad";
            btnLoad.Radius = 8;
            btnLoad.Size = new Size(103, 34);
            btnLoad.TabIndex = 9;
            btnLoad.Text = "Cargar";
            btnLoad.Type = AntdUI.TTypeMini.Primary;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackActive = Color.FromArgb(225, 210, 245);
            btnPrint.BackHover = Color.FromArgb(240, 230, 250);
            btnPrint.BorderWidth = 1.5F;
            btnPrint.Cursor = Cursors.Hand;
            btnPrint.DefaultBack = Color.White;
            btnPrint.DefaultBorderColor = Color.FromArgb(122, 44, 166);
            btnPrint.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPrint.ForeColor = Color.FromArgb(122, 44, 166);
            btnPrint.IconSize = new Size(16, 16);
            btnPrint.IconSvg = resources.GetString("btnPrint.IconSvg");
            btnPrint.Location = new Point(485, 102);
            btnPrint.Name = "btnPrint";
            btnPrint.Radius = 8;
            btnPrint.Size = new Size(78, 36);
            btnPrint.TabIndex = 11;
            btnPrint.Text = "Pdf";
            btnPrint.Click += btnPrint_Click;
            // 
            // pnlEmployeeInput
            // 
            pnlEmployeeInput.Back = Color.White;
            pnlEmployeeInput.BackColor = Color.Transparent;
            pnlEmployeeInput.BorderColor = Color.FromArgb(206, 212, 224);
            pnlEmployeeInput.BorderWidth = 1F;
            pnlEmployeeInput.Controls.Add(nudCant);
            pnlEmployeeInput.Location = new Point(81, 106);
            pnlEmployeeInput.Name = "pnlEmployeeInput";
            pnlEmployeeInput.Radius = 8;
            pnlEmployeeInput.Size = new Size(128, 28);
            pnlEmployeeInput.TabIndex = 12;
            // 
            // nudCant
            // 
            nudCant.BackColor = Color.White;
            nudCant.BorderStyle = BorderStyle.None;
            nudCant.Font = new Font("Segoe UI", 10F);
            nudCant.Location = new Point(6, 5);
            nudCant.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudCant.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCant.Name = "nudCant";
            nudCant.Size = new Size(116, 21);
            nudCant.TabIndex = 0;
            nudCant.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.5F);
            label1.ForeColor = Color.FromArgb(51, 65, 85);
            label1.Location = new Point(19, 106);
            label1.Name = "label1";
            label1.Size = new Size(60, 28);
            label1.TabIndex = 13;
            label1.Text = "Cantidad";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlGrid
            // 
            pnlGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGrid.Back = Color.White;
            pnlGrid.BorderColor = Color.FromArgb(201, 184, 225);
            pnlGrid.BorderWidth = 1F;
            pnlGrid.Controls.Add(dgvReport);
            pnlGrid.Location = new Point(12, 144);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Radius = 8;
            pnlGrid.Size = new Size(640, 634);
            pnlGrid.TabIndex = 14;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AllowUserToResizeColumns = false;
            dgvReport.AllowUserToResizeRows = false;
            dgvReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.BorderStyle = BorderStyle.None;
            dgvReport.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReport.ColumnHeadersHeight = 30;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReport.Columns.AddRange(new DataGridViewColumn[] { Number, Id });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(222, 206, 244);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvReport.DefaultCellStyle = dataGridViewCellStyle2;
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.GridColor = Color.FromArgb(214, 218, 230);
            dgvReport.ImeMode = ImeMode.NoControl;
            dgvReport.Location = new Point(4, 4);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvReport.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvReport.RowHeadersVisible = false;
            dgvReport.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvReport.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvReport.Size = new Size(632, 626);
            dgvReport.TabIndex = 0;
            // 
            // Number
            // 
            Number.FillWeight = 20F;
            Number.HeaderText = "N°";
            Number.Name = "Number";
            Number.ReadOnly = true;
            Number.Width = 30;
            // 
            // Id
            // 
            Id.HeaderText = "Código";
            Id.Name = "Id";
            Id.ReadOnly = true;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9.5F);
            label2.ForeColor = Color.FromArgb(51, 65, 85);
            label2.Location = new Point(16, 76);
            label2.Name = "label2";
            label2.Size = new Size(63, 28);
            label2.TabIndex = 17;
            label2.Text = "A partir del";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panel1
            // 
            panel1.Back = Color.White;
            panel1.BackColor = Color.Transparent;
            panel1.BorderColor = Color.FromArgb(206, 212, 224);
            panel1.BorderWidth = 1F;
            panel1.Controls.Add(txbIdEmployee);
            panel1.Location = new Point(81, 76);
            panel1.Name = "panel1";
            panel1.Radius = 8;
            panel1.Size = new Size(128, 28);
            panel1.TabIndex = 16;
            // 
            // txbIdEmployee
            // 
            txbIdEmployee.BackColor = Color.White;
            txbIdEmployee.BorderStyle = BorderStyle.None;
            txbIdEmployee.CharacterCasing = CharacterCasing.Upper;
            txbIdEmployee.Font = new Font("Segoe UI", 10F);
            txbIdEmployee.Location = new Point(6, 5);
            txbIdEmployee.MaxLength = 6;
            txbIdEmployee.Name = "txbIdEmployee";
            txbIdEmployee.Size = new Size(116, 18);
            txbIdEmployee.TabIndex = 1;
            txbIdEmployee.KeyPress += txbIdEmployee_KeyPress;
            // 
            // button1
            // 
            button1.BackActive = Color.FromArgb(225, 210, 245);
            button1.BackHover = Color.FromArgb(240, 230, 250);
            button1.BorderWidth = 1.5F;
            button1.Cursor = Cursors.Hand;
            button1.DefaultBack = Color.White;
            button1.DefaultBorderColor = Color.FromArgb(122, 44, 166);
            button1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button1.ForeColor = Color.FromArgb(122, 44, 166);
            button1.IconSize = new Size(16, 16);
            button1.IconSvg = resources.GetString("button1.IconSvg");
            button1.Location = new Point(380, 102);
            button1.Name = "button1";
            button1.Radius = 8;
            button1.Size = new Size(99, 36);
            button1.TabIndex = 18;
            button1.Text = "Imprimir";
            button1.Click += button1_Click;
            // 
            // FrmIdEmployeeGenerator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(664, 790);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(pnlGrid);
            Controls.Add(label1);
            Controls.Add(pnlEmployeeInput);
            Controls.Add(btnPrint);
            Controls.Add(btnExcel);
            Controls.Add(btnLoad);
            Controls.Add(pnlHeader);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmIdEmployeeGenerator";
            Text = "FrmIdEmployeeGenerator";
            Load += FrmIdEmployeeGenerator_Load;
            pnlHeader.ResumeLayout(false);
            pnlEmployeeInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudCant).EndInit();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel pnlHeader;
        public AntdUI.Label lblTitle;
        private AntdUI.Button btnOpenFrmAttendanceType;
        private AntdUI.Button btnExcel;
        private AntdUI.Button btnLoad;
        private AntdUI.Button btnPrint;
        private AntdUI.Panel pnlEmployeeInput;
        public NumericUpDown nudCant;
        private AntdUI.Label label1;
        private AntdUI.Panel pnlGrid;
        public DataGridView dgvReport;
        private AntdUI.Label label2;
        private AntdUI.Panel panel1;
        public TextBox txbIdEmployee;
        private DataGridViewTextBoxColumn Number;
        private DataGridViewTextBoxColumn Id;
        private AntdUI.Button button1;
    }
}