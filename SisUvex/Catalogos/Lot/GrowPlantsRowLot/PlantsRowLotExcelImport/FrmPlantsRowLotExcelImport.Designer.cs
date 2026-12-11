namespace SisUvex.Catalogos.Lot.GrowPlantsRowLot.PlantsRowLotExcelImport
{
    partial class FrmPlantsRowLotExcelImport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPlantsRowLotExcelImport));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new AntdUI.Panel();
            lblTitle = new AntdUI.Label();
            lblExcelPath = new AntdUI.Label();
            pnlExcelPath = new AntdUI.Panel();
            txbExcelPath = new TextBox();
            btnTemplate = new AntdUI.Button();
            pnlGrid = new AntdUI.Panel();
            dgvPlants = new DataGridView();
            n_lotLine = new DataGridViewTextBoxColumn();
            n_plannedPlants = new DataGridViewTextBoxColumn();
            n_actualPlants = new DataGridViewTextBoxColumn();
            n_failedPlants = new DataGridViewTextBoxColumn();
            n_formationStagePlants = new DataGridViewTextBoxColumn();
            btnSavePlants = new AntdUI.Button();
            btnSearchExcel = new AntdUI.Button();
            cboSheetsExcel = new SisUvex.Nomina.Asistencia_AS.AntdComboBox();
            lblSheetExcel = new AntdUI.Label();
            lblVariety = new AntdUI.Label();
            cboVariety = new SisUvex.Nomina.Asistencia_AS.AntdSearchComboBox();
            lblLot = new AntdUI.Label();
            cboLot = new SisUvex.Nomina.Asistencia_AS.AntdSearchComboBox();
            lblSheetExcelInfo = new AntdUI.Label();
            pnlErrors = new AntdUI.Panel();
            rtbErrors = new RichTextBox();
            pnlObjetivos = new AntdUI.Panel();
            txbObjetivos = new TextBox();
            pnlReales = new AntdUI.Panel();
            txbReales = new TextBox();
            pnlFallas = new AntdUI.Panel();
            txbFallas = new TextBox();
            pnlFormacion = new AntdUI.Panel();
            txbFormacion = new TextBox();
            pnlSurcos = new AntdUI.Panel();
            txbSurcos = new TextBox();
            panel1 = new AntdUI.Panel();
            label2 = new AntdUI.Label();
            txbSumSelect = new TextBox();
            label1 = new AntdUI.Label();
            txbCountSelected = new TextBox();
            lblFarm = new AntdUI.Label();
            cboFarm = new SisUvex.Nomina.Asistencia_AS.AntdSearchComboBox();
            pnlHeader.SuspendLayout();
            pnlExcelPath.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlants).BeginInit();
            pnlErrors.SuspendLayout();
            pnlObjetivos.SuspendLayout();
            pnlReales.SuspendLayout();
            pnlFallas.SuspendLayout();
            pnlFormacion.SuspendLayout();
            pnlSurcos.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.Back = Color.FromArgb(122, 44, 166);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Location = new Point(12, 12);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Radius = 8;
            pnlHeader.Size = new Size(1163, 40);
            pnlHeader.TabIndex = 0;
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
            // lblExcelPath
            // 
            lblExcelPath.BackColor = Color.Transparent;
            lblExcelPath.Font = new Font("Segoe UI", 9.5F);
            lblExcelPath.ForeColor = Color.FromArgb(51, 65, 85);
            lblExcelPath.Location = new Point(12, 60);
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
            pnlExcelPath.Location = new Point(103, 60);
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
            // btnTemplate
            // 
            btnTemplate.BackActive = Color.FromArgb(98, 28, 138);
            btnTemplate.BackColor = Color.FromArgb(122, 44, 166);
            btnTemplate.BackHover = Color.FromArgb(140, 66, 186);
            btnTemplate.Cursor = Cursors.Hand;
            btnTemplate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTemplate.ForeColor = Color.White;
            btnTemplate.IconSize = new Size(16, 16);
            btnTemplate.IconSvg = resources.GetString("btnTemplate.IconSvg");
            btnTemplate.Location = new Point(736, 57);
            btnTemplate.Name = "btnTemplate";
            btnTemplate.Radius = 8;
            btnTemplate.Size = new Size(157, 34);
            btnTemplate.TabIndex = 4;
            btnTemplate.Text = "Descargar plantilla";
            btnTemplate.Type = AntdUI.TTypeMini.Primary;
            btnTemplate.Click += btnTemplate_Click;
            // 
            // pnlGrid
            // 
            pnlGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGrid.Back = Color.White;
            pnlGrid.BorderColor = Color.FromArgb(201, 184, 225);
            pnlGrid.BorderWidth = 1F;
            pnlGrid.Controls.Add(dgvPlants);
            pnlGrid.Location = new Point(12, 338);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Radius = 8;
            pnlGrid.Size = new Size(1163, 450);
            pnlGrid.TabIndex = 19;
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
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvPlants.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPlants.ColumnHeadersHeight = 30;
            dgvPlants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPlants.Columns.AddRange(new DataGridViewColumn[] { n_lotLine, n_plannedPlants, n_actualPlants, n_failedPlants, n_formationStagePlants });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(222, 206, 244);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvPlants.DefaultCellStyle = dataGridViewCellStyle2;
            dgvPlants.EnableHeadersVisualStyles = false;
            dgvPlants.GridColor = Color.FromArgb(214, 218, 230);
            dgvPlants.ImeMode = ImeMode.NoControl;
            dgvPlants.Location = new Point(4, 4);
            dgvPlants.Name = "dgvPlants";
            dgvPlants.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvPlants.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvPlants.RowHeadersVisible = false;
            dgvPlants.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvPlants.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvPlants.Size = new Size(1155, 442);
            dgvPlants.TabIndex = 0;
            dgvPlants.SelectionChanged += dgvPlants_SelectionChanged;
            // 
            // n_lotLine
            // 
            n_lotLine.HeaderText = "SURCO";
            n_lotLine.Name = "n_lotLine";
            n_lotLine.ReadOnly = true;
            // 
            // n_plannedPlants
            // 
            n_plannedPlants.HeaderText = "OBJETIVO";
            n_plannedPlants.Name = "n_plannedPlants";
            n_plannedPlants.ReadOnly = true;
            // 
            // n_actualPlants
            // 
            n_actualPlants.HeaderText = "REALES";
            n_actualPlants.Name = "n_actualPlants";
            n_actualPlants.ReadOnly = true;
            // 
            // n_failedPlants
            // 
            n_failedPlants.HeaderText = "FALLAS";
            n_failedPlants.Name = "n_failedPlants";
            n_failedPlants.ReadOnly = true;
            // 
            // n_formationStagePlants
            // 
            n_formationStagePlants.HeaderText = "FORMACION";
            n_formationStagePlants.Name = "n_formationStagePlants";
            n_formationStagePlants.ReadOnly = true;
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
            btnSavePlants.Location = new Point(593, 269);
            btnSavePlants.Name = "btnSavePlants";
            btnSavePlants.Radius = 8;
            btnSavePlants.Size = new Size(133, 33);
            btnSavePlants.TabIndex = 13;
            btnSavePlants.Text = "Guardar plantas";
            btnSavePlants.Type = AntdUI.TTypeMini.Primary;
            btnSavePlants.Click += btnSavePlants_Click;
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
            btnSearchExcel.Location = new Point(467, 56);
            btnSearchExcel.Name = "btnSearchExcel";
            btnSearchExcel.Radius = 8;
            btnSearchExcel.Size = new Size(99, 36);
            btnSearchExcel.TabIndex = 3;
            btnSearchExcel.Text = "Examinar";
            btnSearchExcel.Click += btnSearchExcel_Click;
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
            cboSheetsExcel.Location = new Point(137, 97);
            cboSheetsExcel.Margin = new Padding(0, 3, 3, 3);
            cboSheetsExcel.Name = "cboSheetsExcel";
            cboSheetsExcel.OuterColor = Color.White;
            cboSheetsExcel.Size = new Size(324, 25);
            cboSheetsExcel.TabIndex = 6;
            cboSheetsExcel.SelectedIndexChanged += cboSheetsExcel_SelectedIndexChanged;
            // 
            // lblSheetExcel
            // 
            lblSheetExcel.BackColor = Color.Transparent;
            lblSheetExcel.Font = new Font("Segoe UI", 9.5F);
            lblSheetExcel.ForeColor = Color.FromArgb(51, 65, 85);
            lblSheetExcel.Location = new Point(26, 94);
            lblSheetExcel.Name = "lblSheetExcel";
            lblSheetExcel.Size = new Size(108, 28);
            lblSheetExcel.TabIndex = 5;
            lblSheetExcel.Text = "Hoja seleccionada";
            lblSheetExcel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVariety
            // 
            lblVariety.BackColor = Color.Transparent;
            lblVariety.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic);
            lblVariety.ForeColor = Color.FromArgb(122, 44, 166);
            lblVariety.IconGap = 3;
            lblVariety.IconRatio = 0.85F;
            lblVariety.Location = new Point(12, 240);
            lblVariety.Name = "lblVariety";
            lblVariety.PrefixColor = Color.FromArgb(122, 44, 166);
            lblVariety.PrefixSvg = resources.GetString("lblVariety.PrefixSvg");
            lblVariety.Size = new Size(76, 28);
            lblVariety.TabIndex = 9;
            lblVariety.Text = "Variedad";
            lblVariety.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboVariety
            // 
            cboVariety.BackColor = Color.White;
            cboVariety.BorderColorActive = Color.FromArgb(122, 44, 166);
            cboVariety.BorderColorNormal = Color.FromArgb(206, 212, 224);
            cboVariety.CornerRadius = 6;
            cboVariety.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVariety.Font = new Font("Segoe UI", 10F);
            cboVariety.FormattingEnabled = true;
            cboVariety.Location = new Point(96, 242);
            cboVariety.Margin = new Padding(0, 3, 3, 3);
            cboVariety.Name = "cboVariety";
            cboVariety.OuterColor = Color.White;
            cboVariety.SearchPlaceholder = "Buscar";
            cboVariety.Size = new Size(255, 25);
            cboVariety.TabIndex = 10;
            // 
            // lblLot
            // 
            lblLot.BackColor = Color.Transparent;
            lblLot.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLot.ForeColor = Color.FromArgb(51, 65, 85);
            lblLot.Location = new Point(53, 270);
            lblLot.Name = "lblLot";
            lblLot.Size = new Size(35, 28);
            lblLot.TabIndex = 11;
            lblLot.Text = "Lote";
            lblLot.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboLot
            // 
            cboLot.BackColor = Color.White;
            cboLot.BorderColorActive = Color.FromArgb(122, 44, 166);
            cboLot.BorderColorNormal = Color.FromArgb(206, 212, 224);
            cboLot.CornerRadius = 6;
            cboLot.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLot.Font = new Font("Segoe UI", 10F);
            cboLot.FormattingEnabled = true;
            cboLot.Location = new Point(96, 273);
            cboLot.Margin = new Padding(0, 3, 3, 3);
            cboLot.Name = "cboLot";
            cboLot.OuterColor = Color.White;
            cboLot.SearchPlaceholder = "Buscar";
            cboLot.Size = new Size(491, 25);
            cboLot.TabIndex = 12;
            // 
            // lblSheetExcelInfo
            // 
            lblSheetExcelInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSheetExcelInfo.BackColor = Color.Transparent;
            lblSheetExcelInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSheetExcelInfo.ForeColor = Color.FromArgb(220, 38, 38);
            lblSheetExcelInfo.Location = new Point(467, 102);
            lblSheetExcelInfo.Margin = new Padding(3, 0, 3, 3);
            lblSheetExcelInfo.Name = "lblSheetExcelInfo";
            lblSheetExcelInfo.Size = new Size(708, 20);
            lblSheetExcelInfo.TabIndex = 7;
            lblSheetExcelInfo.Text = "";
            lblSheetExcelInfo.Visible = false;
            // 
            // pnlErrors
            // 
            pnlErrors.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlErrors.Back = Color.FromArgb(254, 242, 242);
            pnlErrors.BorderColor = Color.FromArgb(248, 180, 180);
            pnlErrors.BorderWidth = 1F;
            pnlErrors.Controls.Add(rtbErrors);
            pnlErrors.Location = new Point(12, 128);
            pnlErrors.Name = "pnlErrors";
            pnlErrors.Radius = 8;
            pnlErrors.Size = new Size(1163, 74);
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
            rtbErrors.Size = new Size(1143, 62);
            rtbErrors.TabIndex = 0;
            rtbErrors.Text = "";
            // 
            // pnlObjetivos
            // 
            pnlObjetivos.Back = Color.Lavender;
            pnlObjetivos.BackColor = Color.Transparent;
            pnlObjetivos.BorderColor = Color.FromArgb(206, 212, 224);
            pnlObjetivos.BorderWidth = 1F;
            pnlObjetivos.Controls.Add(txbObjetivos);
            pnlObjetivos.Location = new Point(126, 304);
            pnlObjetivos.Name = "pnlObjetivos";
            pnlObjetivos.Radius = 8;
            pnlObjetivos.Size = new Size(80, 28);
            pnlObjetivos.TabIndex = 15;
            // 
            // txbObjetivos
            // 
            txbObjetivos.BackColor = Color.Lavender;
            txbObjetivos.BorderStyle = BorderStyle.None;
            txbObjetivos.Enabled = false;
            txbObjetivos.Font = new Font("Segoe UI", 10F);
            txbObjetivos.Location = new Point(5, 5);
            txbObjetivos.Name = "txbObjetivos";
            txbObjetivos.ReadOnly = true;
            txbObjetivos.Size = new Size(70, 18);
            txbObjetivos.TabIndex = 0;
            txbObjetivos.TabStop = false;
            txbObjetivos.TextAlign = HorizontalAlignment.Center;
            // 
            // pnlReales
            // 
            pnlReales.Back = Color.Lavender;
            pnlReales.BackColor = Color.Transparent;
            pnlReales.BorderColor = Color.FromArgb(206, 212, 224);
            pnlReales.BorderWidth = 1F;
            pnlReales.Controls.Add(txbReales);
            pnlReales.Location = new Point(226, 304);
            pnlReales.Name = "pnlReales";
            pnlReales.Radius = 8;
            pnlReales.Size = new Size(80, 28);
            pnlReales.TabIndex = 16;
            // 
            // txbReales
            // 
            txbReales.BackColor = Color.Lavender;
            txbReales.BorderStyle = BorderStyle.None;
            txbReales.Enabled = false;
            txbReales.Font = new Font("Segoe UI", 10F);
            txbReales.Location = new Point(5, 5);
            txbReales.Name = "txbReales";
            txbReales.ReadOnly = true;
            txbReales.Size = new Size(70, 18);
            txbReales.TabIndex = 0;
            txbReales.TabStop = false;
            txbReales.TextAlign = HorizontalAlignment.Center;
            // 
            // pnlFallas
            // 
            pnlFallas.Back = Color.Lavender;
            pnlFallas.BackColor = Color.Transparent;
            pnlFallas.BorderColor = Color.FromArgb(206, 212, 224);
            pnlFallas.BorderWidth = 1F;
            pnlFallas.Controls.Add(txbFallas);
            pnlFallas.Location = new Point(326, 304);
            pnlFallas.Name = "pnlFallas";
            pnlFallas.Radius = 8;
            pnlFallas.Size = new Size(80, 28);
            pnlFallas.TabIndex = 17;
            // 
            // txbFallas
            // 
            txbFallas.BackColor = Color.Lavender;
            txbFallas.BorderStyle = BorderStyle.None;
            txbFallas.Enabled = false;
            txbFallas.Font = new Font("Segoe UI", 10F);
            txbFallas.Location = new Point(5, 5);
            txbFallas.Name = "txbFallas";
            txbFallas.ReadOnly = true;
            txbFallas.Size = new Size(70, 18);
            txbFallas.TabIndex = 0;
            txbFallas.TabStop = false;
            txbFallas.TextAlign = HorizontalAlignment.Center;
            // 
            // pnlFormacion
            // 
            pnlFormacion.Back = Color.Lavender;
            pnlFormacion.BackColor = Color.Transparent;
            pnlFormacion.BorderColor = Color.FromArgb(206, 212, 224);
            pnlFormacion.BorderWidth = 1F;
            pnlFormacion.Controls.Add(txbFormacion);
            pnlFormacion.Location = new Point(426, 304);
            pnlFormacion.Name = "pnlFormacion";
            pnlFormacion.Radius = 8;
            pnlFormacion.Size = new Size(80, 28);
            pnlFormacion.TabIndex = 18;
            // 
            // txbFormacion
            // 
            txbFormacion.BackColor = Color.Lavender;
            txbFormacion.BorderStyle = BorderStyle.None;
            txbFormacion.Enabled = false;
            txbFormacion.Font = new Font("Segoe UI", 10F);
            txbFormacion.Location = new Point(5, 5);
            txbFormacion.Name = "txbFormacion";
            txbFormacion.ReadOnly = true;
            txbFormacion.Size = new Size(70, 18);
            txbFormacion.TabIndex = 0;
            txbFormacion.TabStop = false;
            txbFormacion.TextAlign = HorizontalAlignment.Center;
            // 
            // pnlSurcos
            // 
            pnlSurcos.Back = Color.Lavender;
            pnlSurcos.BackColor = Color.Transparent;
            pnlSurcos.BorderColor = Color.FromArgb(206, 212, 224);
            pnlSurcos.BorderWidth = 1F;
            pnlSurcos.Controls.Add(txbSurcos);
            pnlSurcos.Location = new Point(26, 304);
            pnlSurcos.Name = "pnlSurcos";
            pnlSurcos.Radius = 8;
            pnlSurcos.Size = new Size(80, 28);
            pnlSurcos.TabIndex = 14;
            // 
            // txbSurcos
            // 
            txbSurcos.BackColor = Color.Lavender;
            txbSurcos.BorderStyle = BorderStyle.None;
            txbSurcos.Enabled = false;
            txbSurcos.Font = new Font("Segoe UI", 10F);
            txbSurcos.Location = new Point(5, 5);
            txbSurcos.Name = "txbSurcos";
            txbSurcos.ReadOnly = true;
            txbSurcos.Size = new Size(70, 18);
            txbSurcos.TabIndex = 0;
            txbSurcos.TabStop = false;
            txbSurcos.TextAlign = HorizontalAlignment.Center;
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
            panel1.Location = new Point(536, 304);
            panel1.Name = "panel1";
            panel1.Radius = 8;
            panel1.Size = new Size(255, 28);
            panel1.TabIndex = 18;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(51, 65, 85);
            label2.Location = new Point(147, 0);
            label2.Margin = new Padding(3, 3, 0, 3);
            label2.Name = "label2";
            label2.Size = new Size(43, 28);
            label2.TabIndex = 22;
            label2.Text = "Suma:";
            // 
            // txbSumSelect
            // 
            txbSumSelect.BackColor = Color.Lavender;
            txbSumSelect.BorderStyle = BorderStyle.None;
            txbSumSelect.Enabled = false;
            txbSumSelect.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic);
            txbSumSelect.Location = new Point(190, 6);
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
            label1.Text = "Recuento:";
            // 
            // txbCountSelected
            // 
            txbCountSelected.BackColor = Color.Lavender;
            txbCountSelected.BorderStyle = BorderStyle.None;
            txbCountSelected.Enabled = false;
            txbCountSelected.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic);
            txbCountSelected.Location = new Point(74, 5);
            txbCountSelected.Margin = new Padding(0, 3, 3, 3);
            txbCountSelected.Name = "txbCountSelected";
            txbCountSelected.ReadOnly = true;
            txbCountSelected.Size = new Size(49, 18);
            txbCountSelected.TabIndex = 1;
            txbCountSelected.TabStop = false;
            txbCountSelected.TextAlign = HorizontalAlignment.Center;
            // 
            // lblFarm
            // 
            lblFarm.BackColor = Color.Transparent;
            lblFarm.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic);
            lblFarm.ForeColor = Color.FromArgb(122, 44, 166);
            lblFarm.IconGap = 3;
            lblFarm.IconRatio = 0.85F;
            lblFarm.Location = new Point(12, 209);
            lblFarm.Name = "lblFarm";
            lblFarm.PrefixColor = Color.FromArgb(122, 44, 166);
            lblFarm.PrefixSvg = resources.GetString("lblFarm.PrefixSvg");
            lblFarm.Size = new Size(76, 28);
            lblFarm.TabIndex = 20;
            lblFarm.Text = "Campo";
            lblFarm.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboFarm
            // 
            cboFarm.BackColor = Color.White;
            cboFarm.BorderColorActive = Color.FromArgb(122, 44, 166);
            cboFarm.BorderColorNormal = Color.FromArgb(206, 212, 224);
            cboFarm.CornerRadius = 6;
            cboFarm.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFarm.Font = new Font("Segoe UI", 10F);
            cboFarm.FormattingEnabled = true;
            cboFarm.Location = new Point(96, 211);
            cboFarm.Margin = new Padding(0, 3, 3, 3);
            cboFarm.Name = "cboFarm";
            cboFarm.OuterColor = Color.White;
            cboFarm.SearchPlaceholder = "Buscar";
            cboFarm.Size = new Size(255, 25);
            cboFarm.TabIndex = 21;
            // 
            // FrmPlantsRowLotExcelImport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(1187, 800);
            Controls.Add(lblFarm);
            Controls.Add(cboFarm);
            Controls.Add(panel1);
            Controls.Add(pnlSurcos);
            Controls.Add(pnlFormacion);
            Controls.Add(pnlFallas);
            Controls.Add(pnlReales);
            Controls.Add(pnlObjetivos);
            Controls.Add(pnlErrors);
            Controls.Add(lblLot);
            Controls.Add(cboLot);
            Controls.Add(lblVariety);
            Controls.Add(cboVariety);
            Controls.Add(lblSheetExcel);
            Controls.Add(cboSheetsExcel);
            Controls.Add(btnSearchExcel);
            Controls.Add(btnSavePlants);
            Controls.Add(pnlGrid);
            Controls.Add(btnTemplate);
            Controls.Add(lblExcelPath);
            Controls.Add(pnlExcelPath);
            Controls.Add(pnlHeader);
            Controls.Add(lblSheetExcelInfo);
            Name = "FrmPlantsRowLotExcelImport";
            Text = "Registro de plantas de lote por excel";
            Load += FrmPlantsRowLotExcelImport_Load;
            pnlHeader.ResumeLayout(false);
            pnlExcelPath.ResumeLayout(false);
            pnlExcelPath.PerformLayout();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPlants).EndInit();
            pnlErrors.ResumeLayout(false);
            pnlObjetivos.ResumeLayout(false);
            pnlObjetivos.PerformLayout();
            pnlReales.ResumeLayout(false);
            pnlReales.PerformLayout();
            pnlFallas.ResumeLayout(false);
            pnlFallas.PerformLayout();
            pnlFormacion.ResumeLayout(false);
            pnlFormacion.PerformLayout();
            pnlSurcos.ResumeLayout(false);
            pnlSurcos.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel pnlHeader;
        public AntdUI.Label lblTitle;
        private AntdUI.Label lblExcelPath;
        private AntdUI.Panel pnlExcelPath;
        public TextBox txbExcelPath;
        private AntdUI.Button btnTemplate;
        private AntdUI.Panel pnlGrid;
        public DataGridView dgvPlants;
        private AntdUI.Button btnSavePlants;
        private AntdUI.Button btnSearchExcel;
        private DataGridViewTextBoxColumn n_lotLine;
        private DataGridViewTextBoxColumn n_plannedPlants;
        private DataGridViewTextBoxColumn n_actualPlants;
        private DataGridViewTextBoxColumn n_failedPlants;
        private DataGridViewTextBoxColumn n_formationStagePlants;
        public SisUvex.Nomina.Asistencia_AS.AntdComboBox cboSheetsExcel;
        private AntdUI.Label lblSheetExcel;
        private AntdUI.Label lblVariety;
        public SisUvex.Nomina.Asistencia_AS.AntdSearchComboBox cboVariety;
        private AntdUI.Label lblLot;
        public SisUvex.Nomina.Asistencia_AS.AntdSearchComboBox cboLot;
        public AntdUI.Label lblSheetExcelInfo;
        public AntdUI.Panel pnlErrors;
        public RichTextBox rtbErrors;
        private AntdUI.Panel pnlObjetivos;
        public TextBox txbObjetivos;
        private AntdUI.Panel pnlReales;
        public TextBox txbReales;
        private AntdUI.Panel pnlFallas;
        public TextBox txbFallas;
        private AntdUI.Panel pnlFormacion;
        public TextBox txbFormacion;
        private AntdUI.Panel pnlSurcos;
        public TextBox txbSurcos;
        private AntdUI.Panel panel1;
        private AntdUI.Label label2;
        public TextBox txbSumSelect;
        private AntdUI.Label label1;
        public TextBox txbCountSelected;
        private AntdUI.Label lblFarm;
        public SisUvex.Nomina.Asistencia_AS.AntdSearchComboBox cboFarm;
    }
}
