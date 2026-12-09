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
            btnOpenFrmAttendanceType = new AntdUI.Button();
            label2 = new AntdUI.Label();
            panel1 = new AntdUI.Panel();
            txbIdEmployee = new TextBox();
            button1 = new AntdUI.Button();
            pnlGrid = new AntdUI.Panel();
            dgvPlants = new DataGridView();
            button2 = new AntdUI.Button();
            btnSearchExcel = new AntdUI.Button();
            n_lotLine = new DataGridViewTextBoxColumn();
            n_plannedPlants = new DataGridViewTextBoxColumn();
            n_actualPlants = new DataGridViewTextBoxColumn();
            n_failedPlants = new DataGridViewTextBoxColumn();
            n_formationStagePlants = new DataGridViewTextBoxColumn();
            cboSheetsExcel = new SisUvex.Nomina.Asistencia_AS.AntdMultiSelectComboBox();
            label1 = new AntdUI.Label();
            label3 = new AntdUI.Label();
            antdMultiSelectComboBox1 = new SisUvex.Nomina.Asistencia_AS.AntdMultiSelectComboBox();
            label4 = new AntdUI.Label();
            antdMultiSelectComboBox2 = new SisUvex.Nomina.Asistencia_AS.AntdMultiSelectComboBox();
            lblSheetExcelInfo = new AntdUI.Label();
            pnlErrors = new AntdUI.Panel();
            panel2 = new AntdUI.Panel();
            txbObjetivos = new TextBox();
            panel3 = new AntdUI.Panel();
            txbReales = new TextBox();
            panel4 = new AntdUI.Panel();
            txbFallas = new TextBox();
            panel5 = new AntdUI.Panel();
            txbFormacion = new TextBox();
            panel6 = new AntdUI.Panel();
            txbSurcos = new TextBox();
            pnlHeader.SuspendLayout();
            panel1.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlants).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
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
            pnlHeader.Size = new Size(1130, 40);
            pnlHeader.TabIndex = 9;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(394, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Tag = "lotData";
            lblTitle.Text = "Registro de plantas de lote por excel";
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
            btnOpenFrmAttendanceType.Location = new Point(2831, 5);
            btnOpenFrmAttendanceType.Name = "btnOpenFrmAttendanceType";
            btnOpenFrmAttendanceType.Radius = 8;
            btnOpenFrmAttendanceType.Size = new Size(138, 30);
            btnOpenFrmAttendanceType.TabIndex = 1;
            btnOpenFrmAttendanceType.Text = "Tipo de asistencia";
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9.5F);
            label2.ForeColor = Color.FromArgb(51, 65, 85);
            label2.Location = new Point(12, 60);
            label2.Name = "label2";
            label2.Size = new Size(85, 28);
            label2.TabIndex = 19;
            label2.Text = "Ruta archivo";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panel1
            // 
            panel1.Back = Color.White;
            panel1.BackColor = Color.Transparent;
            panel1.BorderColor = Color.FromArgb(206, 212, 224);
            panel1.BorderWidth = 1F;
            panel1.Controls.Add(txbIdEmployee);
            panel1.Location = new Point(103, 60);
            panel1.Name = "panel1";
            panel1.Radius = 8;
            panel1.Size = new Size(358, 28);
            panel1.TabIndex = 18;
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
            txbIdEmployee.Size = new Size(346, 18);
            txbIdEmployee.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackActive = Color.FromArgb(98, 28, 138);
            button1.BackColor = Color.FromArgb(122, 44, 166);
            button1.BackHover = Color.FromArgb(140, 66, 186);
            button1.Cursor = Cursors.Hand;
            button1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.IconSize = new Size(16, 16);
            button1.IconSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M8 5v14l11-7z\"/></svg>";
            button1.Location = new Point(710, 58);
            button1.Name = "button1";
            button1.Radius = 8;
            button1.Size = new Size(158, 34);
            button1.TabIndex = 21;
            button1.Text = "Descargar plantilla";
            button1.Type = AntdUI.TTypeMini.Primary;
            // 
            // pnlGrid
            // 
            pnlGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGrid.Back = Color.White;
            pnlGrid.BorderColor = Color.FromArgb(201, 184, 225);
            pnlGrid.BorderWidth = 1F;
            pnlGrid.Controls.Add(dgvPlants);
            pnlGrid.Location = new Point(12, 264);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Radius = 8;
            pnlGrid.Size = new Size(1130, 388);
            pnlGrid.TabIndex = 22;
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
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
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
            dgvPlants.Size = new Size(1122, 380);
            dgvPlants.TabIndex = 0;
            // 
            // button2
            // 
            button2.BackActive = Color.FromArgb(98, 28, 138);
            button2.BackColor = Color.FromArgb(122, 44, 166);
            button2.BackHover = Color.FromArgb(140, 66, 186);
            button2.Cursor = Cursors.Hand;
            button2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.IconSize = new Size(16, 16);
            button2.IconSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M8 5v14l11-7z\"/></svg>";
            button2.Location = new Point(760, 195);
            button2.Name = "button2";
            button2.Radius = 8;
            button2.Size = new Size(133, 34);
            button2.TabIndex = 23;
            button2.Text = "Guardar plantas";
            button2.Type = AntdUI.TTypeMini.Primary;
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
            btnSearchExcel.TabIndex = 24;
            btnSearchExcel.Text = "Examinar";
            // 
            // n_lotLine
            // 
            n_lotLine.HeaderText = "SURCOS";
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
            cboSheetsExcel.SearchPlaceholder = "Buscar";
            cboSheetsExcel.Size = new Size(324, 25);
            cboSheetsExcel.TabIndex = 25;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.5F);
            label1.ForeColor = Color.FromArgb(51, 65, 85);
            label1.Location = new Point(26, 94);
            label1.Name = "label1";
            label1.Size = new Size(108, 28);
            label1.TabIndex = 26;
            label1.Text = "Hoja seleccionada";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9.5F);
            label3.ForeColor = Color.FromArgb(51, 65, 85);
            label3.Location = new Point(12, 197);
            label3.Name = "label3";
            label3.Size = new Size(58, 28);
            label3.TabIndex = 28;
            label3.Text = "Variedad";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // antdMultiSelectComboBox1
            // 
            antdMultiSelectComboBox1.BackColor = Color.White;
            antdMultiSelectComboBox1.BorderColorActive = Color.FromArgb(122, 44, 166);
            antdMultiSelectComboBox1.BorderColorNormal = Color.FromArgb(206, 212, 224);
            antdMultiSelectComboBox1.CornerRadius = 6;
            antdMultiSelectComboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            antdMultiSelectComboBox1.Font = new Font("Segoe UI", 10F);
            antdMultiSelectComboBox1.FormattingEnabled = true;
            antdMultiSelectComboBox1.Location = new Point(73, 200);
            antdMultiSelectComboBox1.Margin = new Padding(0, 3, 3, 3);
            antdMultiSelectComboBox1.Name = "antdMultiSelectComboBox1";
            antdMultiSelectComboBox1.OuterColor = Color.White;
            antdMultiSelectComboBox1.SearchPlaceholder = "Buscar";
            antdMultiSelectComboBox1.Size = new Size(273, 25);
            antdMultiSelectComboBox1.TabIndex = 27;
            // 
            // label4
            // 
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9.5F);
            label4.ForeColor = Color.FromArgb(51, 65, 85);
            label4.Location = new Point(385, 197);
            label4.Name = "label4";
            label4.Size = new Size(35, 28);
            label4.TabIndex = 30;
            label4.Text = "Lote";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // antdMultiSelectComboBox2
            // 
            antdMultiSelectComboBox2.BackColor = Color.White;
            antdMultiSelectComboBox2.BorderColorActive = Color.FromArgb(122, 44, 166);
            antdMultiSelectComboBox2.BorderColorNormal = Color.FromArgb(206, 212, 224);
            antdMultiSelectComboBox2.CornerRadius = 6;
            antdMultiSelectComboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            antdMultiSelectComboBox2.Font = new Font("Segoe UI", 10F);
            antdMultiSelectComboBox2.FormattingEnabled = true;
            antdMultiSelectComboBox2.Location = new Point(423, 200);
            antdMultiSelectComboBox2.Margin = new Padding(0, 3, 3, 3);
            antdMultiSelectComboBox2.Name = "antdMultiSelectComboBox2";
            antdMultiSelectComboBox2.OuterColor = Color.White;
            antdMultiSelectComboBox2.SearchPlaceholder = "Buscar";
            antdMultiSelectComboBox2.Size = new Size(324, 25);
            antdMultiSelectComboBox2.TabIndex = 29;
            // 
            // lblSheetExcelInfo
            // 
            lblSheetExcelInfo.BackColor = Color.Transparent;
            lblSheetExcelInfo.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSheetExcelInfo.ForeColor = Color.FromArgb(120, 130, 150);
            lblSheetExcelInfo.Location = new Point(137, 115);
            lblSheetExcelInfo.Margin = new Padding(3, 0, 3, 3);
            lblSheetExcelInfo.Name = "lblSheetExcelInfo";
            lblSheetExcelInfo.Size = new Size(455, 31);
            lblSheetExcelInfo.TabIndex = 31;
            lblSheetExcelInfo.Text = "ℹ Sin listado: indica Últimos días (empleados con importe). Vacío = sin ese límite";
            // 
            // pnlErrors
            // 
            pnlErrors.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlErrors.Back = Color.White;
            pnlErrors.BorderColor = Color.FromArgb(201, 184, 225);
            pnlErrors.BorderWidth = 1F;
            pnlErrors.Location = new Point(12, 146);
            pnlErrors.Name = "pnlErrors";
            pnlErrors.Radius = 8;
            pnlErrors.Size = new Size(1130, 45);
            pnlErrors.TabIndex = 23;
            // 
            // panel2
            // 
            panel2.Back = Color.Lavender;
            panel2.BackColor = Color.Transparent;
            panel2.BorderColor = Color.FromArgb(206, 212, 224);
            panel2.BorderWidth = 1F;
            panel2.Controls.Add(txbObjetivos);
            panel2.Location = new Point(135, 234);
            panel2.Name = "panel2";
            panel2.Radius = 8;
            panel2.Size = new Size(70, 28);
            panel2.TabIndex = 19;
            // 
            // txbObjetivos
            // 
            txbObjetivos.BackColor = Color.Lavender;
            txbObjetivos.BorderStyle = BorderStyle.None;
            txbObjetivos.CharacterCasing = CharacterCasing.Upper;
            txbObjetivos.Font = new Font("Segoe UI", 10F);
            txbObjetivos.Location = new Point(6, 5);
            txbObjetivos.MaxLength = 6;
            txbObjetivos.Name = "txbObjetivos";
            txbObjetivos.Size = new Size(60, 18);
            txbObjetivos.TabIndex = 1;
            txbObjetivos.TextAlign = HorizontalAlignment.Center;
            // 
            // panel3
            // 
            panel3.Back = Color.Lavender;
            panel3.BackColor = Color.Transparent;
            panel3.BorderColor = Color.FromArgb(206, 212, 224);
            panel3.BorderWidth = 1F;
            panel3.Controls.Add(txbReales);
            panel3.Location = new Point(232, 234);
            panel3.Name = "panel3";
            panel3.Radius = 8;
            panel3.Size = new Size(70, 28);
            panel3.TabIndex = 20;
            // 
            // txbReales
            // 
            txbReales.BackColor = Color.Lavender;
            txbReales.BorderStyle = BorderStyle.None;
            txbReales.CharacterCasing = CharacterCasing.Upper;
            txbReales.Font = new Font("Segoe UI", 10F);
            txbReales.Location = new Point(6, 5);
            txbReales.MaxLength = 6;
            txbReales.Name = "txbReales";
            txbReales.Size = new Size(60, 18);
            txbReales.TabIndex = 1;
            txbReales.TextAlign = HorizontalAlignment.Center;
            // 
            // panel4
            // 
            panel4.Back = Color.Lavender;
            panel4.BackColor = Color.Transparent;
            panel4.BorderColor = Color.FromArgb(206, 212, 224);
            panel4.BorderWidth = 1F;
            panel4.Controls.Add(txbFallas);
            panel4.Location = new Point(336, 234);
            panel4.Name = "panel4";
            panel4.Radius = 8;
            panel4.Size = new Size(70, 28);
            panel4.TabIndex = 20;
            // 
            // txbFallas
            // 
            txbFallas.BackColor = Color.Lavender;
            txbFallas.BorderStyle = BorderStyle.None;
            txbFallas.CharacterCasing = CharacterCasing.Upper;
            txbFallas.Font = new Font("Segoe UI", 10F);
            txbFallas.Location = new Point(6, 5);
            txbFallas.MaxLength = 6;
            txbFallas.Name = "txbFallas";
            txbFallas.Size = new Size(60, 18);
            txbFallas.TabIndex = 1;
            txbFallas.TextAlign = HorizontalAlignment.Center;
            // 
            // panel5
            // 
            panel5.Back = Color.Lavender;
            panel5.BackColor = Color.Transparent;
            panel5.BorderColor = Color.FromArgb(206, 212, 224);
            panel5.BorderWidth = 1F;
            panel5.Controls.Add(txbFormacion);
            panel5.Location = new Point(432, 234);
            panel5.Name = "panel5";
            panel5.Radius = 8;
            panel5.Size = new Size(70, 28);
            panel5.TabIndex = 20;
            // 
            // txbFormacion
            // 
            txbFormacion.BackColor = Color.Lavender;
            txbFormacion.BorderStyle = BorderStyle.None;
            txbFormacion.CharacterCasing = CharacterCasing.Upper;
            txbFormacion.Font = new Font("Segoe UI", 10F);
            txbFormacion.Location = new Point(6, 5);
            txbFormacion.MaxLength = 6;
            txbFormacion.Name = "txbFormacion";
            txbFormacion.Size = new Size(60, 18);
            txbFormacion.TabIndex = 1;
            txbFormacion.TextAlign = HorizontalAlignment.Center;
            // 
            // panel6
            // 
            panel6.Back = Color.Lavender;
            panel6.BackColor = Color.Transparent;
            panel6.BorderColor = Color.FromArgb(206, 212, 224);
            panel6.BorderWidth = 1F;
            panel6.Controls.Add(txbSurcos);
            panel6.Location = new Point(35, 234);
            panel6.Name = "panel6";
            panel6.Radius = 8;
            panel6.Size = new Size(70, 28);
            panel6.TabIndex = 20;
            // 
            // txbSurcos
            // 
            txbSurcos.BackColor = Color.Lavender;
            txbSurcos.BorderStyle = BorderStyle.None;
            txbSurcos.CharacterCasing = CharacterCasing.Upper;
            txbSurcos.Font = new Font("Segoe UI", 10F);
            txbSurcos.Location = new Point(6, 5);
            txbSurcos.MaxLength = 6;
            txbSurcos.Name = "txbSurcos";
            txbSurcos.Size = new Size(60, 18);
            txbSurcos.TabIndex = 1;
            txbSurcos.TextAlign = HorizontalAlignment.Center;
            // 
            // FrmPlantsRowLotExcelImport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(1154, 664);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(pnlErrors);
            Controls.Add(label4);
            Controls.Add(antdMultiSelectComboBox2);
            Controls.Add(label3);
            Controls.Add(antdMultiSelectComboBox1);
            Controls.Add(label1);
            Controls.Add(cboSheetsExcel);
            Controls.Add(btnSearchExcel);
            Controls.Add(button2);
            Controls.Add(pnlGrid);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(pnlHeader);
            Controls.Add(lblSheetExcelInfo);
            Name = "FrmPlantsRowLotExcelImport";
            Text = "FrmPlantsRowLotExcelImport";
            Load += FrmPlantsRowLotExcelImport_Load;
            pnlHeader.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPlants).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel pnlHeader;
        public AntdUI.Label lblTitle;
        private AntdUI.Button btnOpenFrmAttendanceType;
        private AntdUI.Label label2;
        private AntdUI.Panel panel1;
        public TextBox txbIdEmployee;
        private AntdUI.Button button1;
        private AntdUI.Panel pnlGrid;
        public DataGridView dgvPlants;
        private AntdUI.Button button2;
        private AntdUI.Button btnSearchExcel;
        private DataGridViewTextBoxColumn n_lotLine;
        private DataGridViewTextBoxColumn n_plannedPlants;
        private DataGridViewTextBoxColumn n_actualPlants;
        private DataGridViewTextBoxColumn n_failedPlants;
        private DataGridViewTextBoxColumn n_formationStagePlants;
        public SisUvex.Nomina.Asistencia_AS.AntdMultiSelectComboBox cboSheetsExcel;
        private AntdUI.Label label1;
        private AntdUI.Label label3;
        public SisUvex.Nomina.Asistencia_AS.AntdMultiSelectComboBox antdMultiSelectComboBox1;
        private AntdUI.Label label4;
        public SisUvex.Nomina.Asistencia_AS.AntdMultiSelectComboBox antdMultiSelectComboBox2;
        private AntdUI.Label lblSheetExcelInfo;
        private AntdUI.Panel pnlErrors;
        private AntdUI.Panel panel2;
        public TextBox txbObjetivos;
        private AntdUI.Panel panel3;
        public TextBox txbReales;
        private AntdUI.Panel panel4;
        public TextBox txbFallas;
        private AntdUI.Panel panel5;
        public TextBox txbFormacion;
        private AntdUI.Panel panel6;
        public TextBox txbSurcos;
    }
}