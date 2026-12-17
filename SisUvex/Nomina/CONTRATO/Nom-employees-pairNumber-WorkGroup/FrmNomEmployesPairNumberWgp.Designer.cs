namespace SisUvex.Nomina.CONTRATO.Nom_employees_pairNumber_WorkGroup
{
    partial class FrmNomEmployesPairNumberWgp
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmNomEmployesPairNumberWgp));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new AntdUI.Panel();
            buttonShadow1 = new AntdUI.ButtonShadow();
            lblTitle = new AntdUI.Label();
            pnlCardFilters = new AntdUI.Panel();
            lblCardFilters = new AntdUI.Label();
            label4 = new AntdUI.Label();
            cboSeason = new SisUvex.Nomina.Asistencia_AS.AntdComboBox();
            lblField = new AntdUI.Label();
            cboContractor = new SisUvex.Nomina.Asistencia_AS.AntdComboBox();
            label10 = new AntdUI.Label();
            cboWorkGroup = new SisUvex.Nomina.Asistencia_AS.AntdComboBox();
            label1 = new AntdUI.Label();
            cboUser = new SisUvex.Nomina.Asistencia_AS.AntdComboBox();
            chbEmployees = new AntdUI.Switch();
            lblChbEmployees = new AntdUI.Label();
            btnSearch = new AntdUI.Button();
            btnExcel = new AntdUI.Button();
            pnlCardInfo = new AntdUI.Panel();
            lblCardInfo = new AntdUI.Label();
            label8 = new AntdUI.Label();
            lblSeason = new AntdUI.Label();
            label3 = new AntdUI.Label();
            lblContractor = new AntdUI.Label();
            label2 = new AntdUI.Label();
            lblWorkGroup = new AntdUI.Label();
            label6 = new AntdUI.Label();
            lblUser = new AntdUI.Label();
            pnlGrid = new AntdUI.Panel();
            dgvReport = new DataGridView();
            toolTip = new ToolTip(components);
            pnlHeader.SuspendLayout();
            pnlCardFilters.SuspendLayout();
            pnlCardInfo.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.Back = Color.FromArgb(122, 44, 166);
            pnlHeader.Controls.Add(buttonShadow1);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Location = new Point(12, 12);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Radius = 8;
            pnlHeader.Size = new Size(1096, 40);
            pnlHeader.TabIndex = 0;
            // 
            // buttonShadow1
            // 
            buttonShadow1.Location = new Point(675, 10);
            buttonShadow1.Name = "buttonShadow1";
            buttonShadow1.Size = new Size(75, 23);
            buttonShadow1.TabIndex = 1;
            buttonShadow1.Text = "buttonShadow1";
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(540, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Empleados por número / pareja (POR ANOTADOR)";
            // 
            // pnlCardFilters
            // 
            pnlCardFilters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlCardFilters.Back = Color.White;
            pnlCardFilters.BorderColor = Color.FromArgb(228, 228, 238);
            pnlCardFilters.BorderWidth = 1F;
            pnlCardFilters.Controls.Add(lblCardFilters);
            pnlCardFilters.Controls.Add(label4);
            pnlCardFilters.Controls.Add(cboSeason);
            pnlCardFilters.Controls.Add(lblField);
            pnlCardFilters.Controls.Add(cboContractor);
            pnlCardFilters.Controls.Add(label10);
            pnlCardFilters.Controls.Add(cboWorkGroup);
            pnlCardFilters.Controls.Add(label1);
            pnlCardFilters.Controls.Add(cboUser);
            pnlCardFilters.Controls.Add(chbEmployees);
            pnlCardFilters.Controls.Add(lblChbEmployees);
            pnlCardFilters.Controls.Add(btnSearch);
            pnlCardFilters.Location = new Point(12, 60);
            pnlCardFilters.Name = "pnlCardFilters";
            pnlCardFilters.Radius = 10;
            pnlCardFilters.Size = new Size(1096, 110);
            pnlCardFilters.TabIndex = 1;
            // 
            // lblCardFilters
            // 
            lblCardFilters.BackColor = Color.Transparent;
            lblCardFilters.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCardFilters.ForeColor = Color.FromArgb(30, 41, 59);
            lblCardFilters.Location = new Point(14, 6);
            lblCardFilters.Name = "lblCardFilters";
            lblCardFilters.Size = new Size(90, 24);
            lblCardFilters.TabIndex = 0;
            lblCardFilters.Text = "Filtros";
            // 
            // label4
            // 
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9.5F);
            label4.ForeColor = Color.FromArgb(51, 65, 85);
            label4.Location = new Point(14, 36);
            label4.Name = "label4";
            label4.Size = new Size(80, 28);
            label4.TabIndex = 1;
            label4.Text = "Temporada";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboSeason
            // 
            cboSeason.BackColor = Color.White;
            cboSeason.BorderColorActive = Color.FromArgb(122, 44, 166);
            cboSeason.BorderColorNormal = Color.FromArgb(206, 212, 224);
            cboSeason.CornerRadius = 6;
            cboSeason.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSeason.Font = new Font("Segoe UI", 10F);
            cboSeason.FormattingEnabled = true;
            cboSeason.Location = new Point(100, 38);
            cboSeason.Margin = new Padding(0, 3, 3, 3);
            cboSeason.Name = "cboSeason";
            cboSeason.OuterColor = Color.White;
            cboSeason.Size = new Size(300, 25);
            cboSeason.TabIndex = 2;
            // 
            // lblField
            // 
            lblField.BackColor = Color.Transparent;
            lblField.Font = new Font("Segoe UI", 9.5F);
            lblField.ForeColor = Color.FromArgb(51, 65, 85);
            lblField.Location = new Point(14, 70);
            lblField.Name = "lblField";
            lblField.Size = new Size(80, 28);
            lblField.TabIndex = 3;
            lblField.Text = "Contratista";
            lblField.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboContractor
            // 
            cboContractor.BackColor = Color.White;
            cboContractor.BorderColorActive = Color.FromArgb(122, 44, 166);
            cboContractor.BorderColorNormal = Color.FromArgb(206, 212, 224);
            cboContractor.CornerRadius = 6;
            cboContractor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboContractor.Font = new Font("Segoe UI", 10F);
            cboContractor.FormattingEnabled = true;
            cboContractor.Location = new Point(100, 72);
            cboContractor.Margin = new Padding(0, 3, 3, 3);
            cboContractor.Name = "cboContractor";
            cboContractor.OuterColor = Color.White;
            cboContractor.Size = new Size(300, 25);
            cboContractor.TabIndex = 4;
            // 
            // label10
            // 
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Segoe UI", 9.5F);
            label10.ForeColor = Color.FromArgb(51, 65, 85);
            label10.Location = new Point(418, 36);
            label10.Name = "label10";
            label10.Size = new Size(74, 28);
            label10.TabIndex = 5;
            label10.Text = "Cuadrilla";
            label10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboWorkGroup
            // 
            cboWorkGroup.BackColor = Color.White;
            cboWorkGroup.BorderColorActive = Color.FromArgb(122, 44, 166);
            cboWorkGroup.BorderColorNormal = Color.FromArgb(206, 212, 224);
            cboWorkGroup.CornerRadius = 6;
            cboWorkGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cboWorkGroup.Font = new Font("Segoe UI", 10F);
            cboWorkGroup.FormattingEnabled = true;
            cboWorkGroup.Location = new Point(498, 38);
            cboWorkGroup.Margin = new Padding(0, 3, 3, 3);
            cboWorkGroup.Name = "cboWorkGroup";
            cboWorkGroup.OuterColor = Color.White;
            cboWorkGroup.Size = new Size(320, 25);
            cboWorkGroup.TabIndex = 6;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.5F);
            label1.ForeColor = Color.FromArgb(51, 65, 85);
            label1.Location = new Point(418, 70);
            label1.Name = "label1";
            label1.Size = new Size(74, 28);
            label1.TabIndex = 7;
            label1.Text = "Anotador";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboUser
            // 
            cboUser.BackColor = Color.White;
            cboUser.BorderColorActive = Color.FromArgb(122, 44, 166);
            cboUser.BorderColorNormal = Color.FromArgb(206, 212, 224);
            cboUser.CornerRadius = 6;
            cboUser.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUser.Font = new Font("Segoe UI", 10F);
            cboUser.FormattingEnabled = true;
            cboUser.Location = new Point(498, 72);
            cboUser.Margin = new Padding(0, 3, 3, 3);
            cboUser.Name = "cboUser";
            cboUser.OuterColor = Color.White;
            cboUser.Size = new Size(320, 25);
            cboUser.TabIndex = 8;
            // 
            // chbEmployees
            // 
            chbEmployees.BackColor = Color.Transparent;
            chbEmployees.Cursor = Cursors.Hand;
            chbEmployees.Fill = Color.FromArgb(122, 44, 166);
            chbEmployees.FillHover = Color.FromArgb(140, 66, 186);
            chbEmployees.Location = new Point(460, 8);
            chbEmployees.Name = "chbEmployees";
            chbEmployees.Size = new Size(32, 24);
            chbEmployees.TabIndex = 9;
            chbEmployees.CheckedChanged += chbEmployees_CheckedChanged;
            // 
            // lblChbEmployees
            // 
            lblChbEmployees.BackColor = Color.Transparent;
            lblChbEmployees.Cursor = Cursors.Hand;
            lblChbEmployees.Font = new Font("Segoe UI", 9.5F);
            lblChbEmployees.ForeColor = Color.FromArgb(51, 65, 85);
            lblChbEmployees.Location = new Point(498, 6);
            lblChbEmployees.Name = "lblChbEmployees";
            lblChbEmployees.Size = new Size(141, 28);
            lblChbEmployees.TabIndex = 10;
            lblChbEmployees.Text = "Empleados sin registros";
            lblChbEmployees.Click += lblChbEmployees_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackActive = Color.FromArgb(98, 28, 138);
            btnSearch.BackColor = Color.FromArgb(122, 44, 166);
            btnSearch.BackHover = Color.FromArgb(140, 66, 186);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.IconSize = new Size(16, 16);
            btnSearch.IconSvg = resources.GetString("btnSearch.IconSvg");
            btnSearch.Location = new Point(838, 64);
            btnSearch.Name = "btnSearch";
            btnSearch.Radius = 8;
            btnSearch.Size = new Size(97, 36);
            btnSearch.TabIndex = 10;
            btnSearch.Text = "Buscar";
            btnSearch.Type = AntdUI.TTypeMini.Primary;
            btnSearch.Click += btnSearch_Click;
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
            btnExcel.Location = new Point(838, 38);
            btnExcel.Name = "btnExcel";
            btnExcel.Radius = 8;
            btnExcel.Size = new Size(97, 36);
            btnExcel.TabIndex = 11;
            btnExcel.Text = "Excel";
            btnExcel.Click += btnExcel_Click;
            // 
            // pnlCardInfo
            // 
            pnlCardInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlCardInfo.Back = Color.White;
            pnlCardInfo.BorderColor = Color.FromArgb(228, 228, 238);
            pnlCardInfo.BorderWidth = 1F;
            pnlCardInfo.Controls.Add(btnExcel);
            pnlCardInfo.Controls.Add(lblCardInfo);
            pnlCardInfo.Controls.Add(label8);
            pnlCardInfo.Controls.Add(lblSeason);
            pnlCardInfo.Controls.Add(label3);
            pnlCardInfo.Controls.Add(lblContractor);
            pnlCardInfo.Controls.Add(label2);
            pnlCardInfo.Controls.Add(lblWorkGroup);
            pnlCardInfo.Controls.Add(label6);
            pnlCardInfo.Controls.Add(lblUser);
            pnlCardInfo.Location = new Point(12, 178);
            pnlCardInfo.Name = "pnlCardInfo";
            pnlCardInfo.Radius = 10;
            pnlCardInfo.Size = new Size(1096, 80);
            pnlCardInfo.TabIndex = 2;
            // 
            // lblCardInfo
            // 
            lblCardInfo.BackColor = Color.Transparent;
            lblCardInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCardInfo.ForeColor = Color.FromArgb(30, 41, 59);
            lblCardInfo.Location = new Point(14, 5);
            lblCardInfo.Name = "lblCardInfo";
            lblCardInfo.Size = new Size(90, 24);
            lblCardInfo.TabIndex = 0;
            lblCardInfo.Text = "Detalles";
            // 
            // label8
            // 
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI", 9.5F);
            label8.ForeColor = Color.FromArgb(120, 130, 150);
            label8.Location = new Point(14, 30);
            label8.Name = "label8";
            label8.Size = new Size(80, 22);
            label8.TabIndex = 1;
            label8.Text = "Temporada:";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSeason
            // 
            lblSeason.BackColor = Color.Transparent;
            lblSeason.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSeason.ForeColor = Color.FromArgb(30, 41, 59);
            lblSeason.Location = new Point(100, 30);
            lblSeason.Name = "lblSeason";
            lblSeason.Size = new Size(360, 22);
            lblSeason.TabIndex = 2;
            lblSeason.Text = "";
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9.5F);
            label3.ForeColor = Color.FromArgb(120, 130, 150);
            label3.Location = new Point(14, 52);
            label3.Name = "label3";
            label3.Size = new Size(80, 22);
            label3.TabIndex = 3;
            label3.Text = "Contratista:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblContractor
            // 
            lblContractor.BackColor = Color.Transparent;
            lblContractor.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblContractor.ForeColor = Color.FromArgb(30, 41, 59);
            lblContractor.Location = new Point(100, 52);
            lblContractor.Name = "lblContractor";
            lblContractor.Size = new Size(360, 22);
            lblContractor.TabIndex = 4;
            lblContractor.Text = "";
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9.5F);
            label2.ForeColor = Color.FromArgb(120, 130, 150);
            label2.Location = new Point(474, 30);
            label2.Name = "label2";
            label2.Size = new Size(74, 22);
            label2.TabIndex = 5;
            label2.Text = "Cuadrilla:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblWorkGroup
            // 
            lblWorkGroup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblWorkGroup.BackColor = Color.Transparent;
            lblWorkGroup.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblWorkGroup.ForeColor = Color.FromArgb(30, 41, 59);
            lblWorkGroup.Location = new Point(554, 30);
            lblWorkGroup.Name = "lblWorkGroup";
            lblWorkGroup.Size = new Size(528, 22);
            lblWorkGroup.TabIndex = 6;
            lblWorkGroup.Text = "";
            // 
            // label6
            // 
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 9.5F);
            label6.ForeColor = Color.FromArgb(120, 130, 150);
            label6.Location = new Point(474, 52);
            label6.Name = "label6";
            label6.Size = new Size(74, 22);
            label6.TabIndex = 7;
            label6.Text = "Anotador:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblUser
            // 
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblUser.BackColor = Color.Transparent;
            lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(30, 41, 59);
            lblUser.Location = new Point(554, 52);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(528, 22);
            lblUser.TabIndex = 8;
            lblUser.Text = "";
            // 
            // pnlGrid
            // 
            pnlGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGrid.Back = Color.White;
            pnlGrid.BorderColor = Color.FromArgb(201, 184, 225);
            pnlGrid.BorderWidth = 1F;
            pnlGrid.Controls.Add(dgvReport);
            pnlGrid.Location = new Point(12, 266);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Radius = 8;
            pnlGrid.Size = new Size(1096, 442);
            pnlGrid.TabIndex = 3;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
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
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(1088, 434);
            dgvReport.TabIndex = 0;
            // 
            // FrmNomEmployesPairNumberWgp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMinSize = new Size(1060, 620);
            BackColor = Color.FromArgb(244, 245, 250);
            ClientSize = new Size(1120, 720);
            Controls.Add(pnlGrid);
            Controls.Add(pnlCardInfo);
            Controls.Add(pnlCardFilters);
            Controls.Add(pnlHeader);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmNomEmployesPairNumberWgp";
            Text = "Empleados por número / pareja (POR ANOTADOR)";
            Load += FrmNomEmployesPairNumberWgp_Load;
            pnlHeader.ResumeLayout(false);
            pnlCardFilters.ResumeLayout(false);
            pnlCardInfo.ResumeLayout(false);
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel pnlHeader;
        public AntdUI.Label lblTitle;
        private AntdUI.Panel pnlCardFilters;
        private AntdUI.Label lblCardFilters;
        private AntdUI.Label label4;
        public SisUvex.Nomina.Asistencia_AS.AntdComboBox cboSeason;
        private AntdUI.Label lblField;
        public SisUvex.Nomina.Asistencia_AS.AntdComboBox cboContractor;
        private AntdUI.Label label10;
        public SisUvex.Nomina.Asistencia_AS.AntdComboBox cboWorkGroup;
        private AntdUI.Label label1;
        public SisUvex.Nomina.Asistencia_AS.AntdComboBox cboUser;
        public AntdUI.Switch chbEmployees;
        private AntdUI.Label lblChbEmployees;
        private AntdUI.Button btnSearch;
        private AntdUI.Button btnExcel;
        private AntdUI.Panel pnlCardInfo;
        private AntdUI.Label lblCardInfo;
        private AntdUI.Label label8;
        public AntdUI.Label lblSeason;
        private AntdUI.Label label3;
        public AntdUI.Label lblContractor;
        private AntdUI.Label label2;
        public AntdUI.Label lblWorkGroup;
        private AntdUI.Label label6;
        public AntdUI.Label lblUser;
        private AntdUI.Panel pnlGrid;
        public DataGridView dgvReport;
        private ToolTip toolTip;
        private AntdUI.ButtonShadow buttonShadow1;
    }
}
