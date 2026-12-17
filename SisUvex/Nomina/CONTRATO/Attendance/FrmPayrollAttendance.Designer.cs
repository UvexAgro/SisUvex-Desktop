namespace SisUvex.Nomina.CONTRATO.Attendance
{
    partial class FrmPayrollAttendance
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPayrollAttendance));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new AntdUI.Panel();
            lblTitle = new AntdUI.Label();
            pnlCardFilters = new AntdUI.Panel();
            lblCardFilters = new AntdUI.Label();
            lblSeason = new AntdUI.Label();
            cboSeason = new SisUvex.Nomina.Asistencia_AS.AntdComboBox();
            lblContractor = new AntdUI.Label();
            cboContractor = new SisUvex.Nomina.Asistencia_AS.AntdComboBox();
            lblWorkGroup = new AntdUI.Label();
            cboWorkGroup = new SisUvex.Nomina.Asistencia_AS.AntdComboBox();
            lblUser = new AntdUI.Label();
            cboUser = new SisUvex.Nomina.Asistencia_AS.AntdComboBox();
            lblDateFrom = new AntdUI.Label();
            dtpDate1 = new SisUvex.Nomina.Asistencia_AS.AntdDatePicker();
            lblDateTo = new AntdUI.Label();
            dtpDate2 = new SisUvex.Nomina.Asistencia_AS.AntdDatePicker();
            btnLoad = new AntdUI.Button();
            btnExcel = new AntdUI.Button();
            pnlCardExcel = new AntdUI.Panel();
            label2 = new AntdUI.Label();
            chbSheetAnotador = new AntdUI.Checkbox();
            chbSheetConcentrado = new AntdUI.Checkbox();
            chbSheetCuadrilla = new AntdUI.Checkbox();
            chbSheetResumen = new AntdUI.Checkbox();
            pnlCount = new AntdUI.Panel();
            label1 = new AntdUI.Label();
            txbSelectedCount = new TextBox();
            pnlGrid = new AntdUI.Panel();
            dgvReport = new DataGridView();
            toolTip = new ToolTip(components);
            panel1 = new AntdUI.Panel();
            pnlHeader.SuspendLayout();
            pnlCardFilters.SuspendLayout();
            pnlCardExcel.SuspendLayout();
            pnlCount.SuspendLayout();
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
            pnlHeader.Location = new Point(12, 12);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Radius = 8;
            pnlHeader.Size = new Size(1216, 40);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(640, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Asistencia contrato";
            // 
            // pnlCardFilters
            // 
            pnlCardFilters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlCardFilters.Back = Color.White;
            pnlCardFilters.BorderColor = Color.FromArgb(228, 228, 238);
            pnlCardFilters.BorderWidth = 1F;
            pnlCardFilters.Controls.Add(lblCardFilters);
            pnlCardFilters.Controls.Add(lblSeason);
            pnlCardFilters.Controls.Add(cboSeason);
            pnlCardFilters.Controls.Add(lblContractor);
            pnlCardFilters.Controls.Add(cboContractor);
            pnlCardFilters.Controls.Add(lblWorkGroup);
            pnlCardFilters.Controls.Add(cboWorkGroup);
            pnlCardFilters.Controls.Add(lblUser);
            pnlCardFilters.Controls.Add(cboUser);
            pnlCardFilters.Controls.Add(lblDateFrom);
            pnlCardFilters.Controls.Add(dtpDate1);
            pnlCardFilters.Controls.Add(lblDateTo);
            pnlCardFilters.Controls.Add(dtpDate2);
            pnlCardFilters.Controls.Add(btnLoad);
            pnlCardFilters.Location = new Point(12, 60);
            pnlCardFilters.Name = "pnlCardFilters";
            pnlCardFilters.Radius = 10;
            pnlCardFilters.Size = new Size(1216, 92);
            pnlCardFilters.TabIndex = 1;
            // 
            // lblCardFilters
            // 
            lblCardFilters.BackColor = Color.Transparent;
            lblCardFilters.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCardFilters.ForeColor = Color.FromArgb(30, 41, 59);
            lblCardFilters.Location = new Point(14, 6);
            lblCardFilters.Name = "lblCardFilters";
            lblCardFilters.Size = new Size(52, 24);
            lblCardFilters.TabIndex = 0;
            lblCardFilters.Text = "Filtros";
            // 
            // lblSeason
            // 
            lblSeason.BackColor = Color.Transparent;
            lblSeason.Font = new Font("Segoe UI", 9.5F);
            lblSeason.ForeColor = Color.FromArgb(51, 65, 85);
            lblSeason.Location = new Point(72, 13);
            lblSeason.Name = "lblSeason";
            lblSeason.Size = new Size(84, 28);
            lblSeason.TabIndex = 1;
            lblSeason.Text = "Temporada";
            lblSeason.TextAlign = ContentAlignment.MiddleRight;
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
            cboSeason.Location = new Point(162, 15);
            cboSeason.Margin = new Padding(0, 3, 3, 3);
            cboSeason.Name = "cboSeason";
            cboSeason.OuterColor = Color.White;
            cboSeason.Size = new Size(216, 25);
            cboSeason.TabIndex = 2;
            // 
            // lblContractor
            // 
            lblContractor.BackColor = Color.Transparent;
            lblContractor.Font = new Font("Segoe UI", 9.5F);
            lblContractor.ForeColor = Color.FromArgb(51, 65, 85);
            lblContractor.Location = new Point(72, 51);
            lblContractor.Name = "lblContractor";
            lblContractor.Size = new Size(84, 28);
            lblContractor.TabIndex = 3;
            lblContractor.Text = "Contratista";
            lblContractor.TextAlign = ContentAlignment.MiddleRight;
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
            cboContractor.Location = new Point(162, 53);
            cboContractor.Margin = new Padding(0, 3, 3, 3);
            cboContractor.Name = "cboContractor";
            cboContractor.OuterColor = Color.White;
            cboContractor.Size = new Size(216, 25);
            cboContractor.TabIndex = 4;
            // 
            // lblWorkGroup
            // 
            lblWorkGroup.BackColor = Color.Transparent;
            lblWorkGroup.Font = new Font("Segoe UI", 9.5F);
            lblWorkGroup.ForeColor = Color.FromArgb(51, 65, 85);
            lblWorkGroup.Location = new Point(384, 13);
            lblWorkGroup.Name = "lblWorkGroup";
            lblWorkGroup.Size = new Size(74, 28);
            lblWorkGroup.TabIndex = 5;
            lblWorkGroup.Text = "Cuadrilla";
            lblWorkGroup.TextAlign = ContentAlignment.MiddleRight;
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
            cboWorkGroup.Location = new Point(464, 15);
            cboWorkGroup.Margin = new Padding(0, 3, 3, 3);
            cboWorkGroup.Name = "cboWorkGroup";
            cboWorkGroup.OuterColor = Color.White;
            cboWorkGroup.Size = new Size(216, 25);
            cboWorkGroup.TabIndex = 6;
            // 
            // lblUser
            // 
            lblUser.BackColor = Color.Transparent;
            lblUser.Font = new Font("Segoe UI", 9.5F);
            lblUser.ForeColor = Color.FromArgb(51, 65, 85);
            lblUser.Location = new Point(384, 51);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(74, 28);
            lblUser.TabIndex = 7;
            lblUser.Text = "Anotador";
            lblUser.TextAlign = ContentAlignment.MiddleRight;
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
            cboUser.Location = new Point(464, 53);
            cboUser.Margin = new Padding(0, 3, 3, 3);
            cboUser.Name = "cboUser";
            cboUser.OuterColor = Color.White;
            cboUser.Size = new Size(216, 25);
            cboUser.TabIndex = 8;
            // 
            // lblDateFrom
            // 
            lblDateFrom.BackColor = Color.Transparent;
            lblDateFrom.Font = new Font("Segoe UI", 9.5F);
            lblDateFrom.ForeColor = Color.FromArgb(51, 65, 85);
            lblDateFrom.Location = new Point(686, 12);
            lblDateFrom.Name = "lblDateFrom";
            lblDateFrom.Size = new Size(52, 28);
            lblDateFrom.TabIndex = 9;
            lblDateFrom.Text = "Desde";
            lblDateFrom.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpDate1
            // 
            dtpDate1.BorderActive = Color.FromArgb(122, 44, 166);
            dtpDate1.BorderColor = Color.FromArgb(206, 212, 224);
            dtpDate1.BorderHover = Color.FromArgb(140, 66, 186);
            dtpDate1.EnabledValueTextChange = true;
            dtpDate1.Font = new Font("Segoe UI", 10F);
            dtpDate1.Format = "dd/MM/yyyy";
            dtpDate1.Location = new Point(744, 10);
            dtpDate1.Name = "dtpDate1";
            dtpDate1.Size = new Size(122, 34);
            dtpDate1.TabIndex = 10;
            // 
            // lblDateTo
            // 
            lblDateTo.BackColor = Color.Transparent;
            lblDateTo.Font = new Font("Segoe UI", 9.5F);
            lblDateTo.ForeColor = Color.FromArgb(51, 65, 85);
            lblDateTo.Location = new Point(686, 50);
            lblDateTo.Name = "lblDateTo";
            lblDateTo.Size = new Size(52, 28);
            lblDateTo.TabIndex = 11;
            lblDateTo.Text = "Hasta";
            lblDateTo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpDate2
            // 
            dtpDate2.BorderActive = Color.FromArgb(122, 44, 166);
            dtpDate2.BorderColor = Color.FromArgb(206, 212, 224);
            dtpDate2.BorderHover = Color.FromArgb(140, 66, 186);
            dtpDate2.EnabledValueTextChange = true;
            dtpDate2.Font = new Font("Segoe UI", 10F);
            dtpDate2.Format = "dd/MM/yyyy";
            dtpDate2.Location = new Point(744, 48);
            dtpDate2.Name = "dtpDate2";
            dtpDate2.Size = new Size(122, 34);
            dtpDate2.TabIndex = 12;
            // 
            // btnLoad
            // 
            btnLoad.BackActive = Color.FromArgb(98, 28, 138);
            btnLoad.BackColor = Color.FromArgb(122, 44, 166);
            btnLoad.BackHover = Color.FromArgb(140, 66, 186);
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoad.ForeColor = Color.White;
            btnLoad.IconGap = 0.5F;
            btnLoad.IconSize = new Size(16, 16);
            btnLoad.IconSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M8 5v14l11-7z\"/></svg>";
            btnLoad.Location = new Point(879, 30);
            btnLoad.Name = "btnLoad";
            btnLoad.Radius = 8;
            btnLoad.Size = new Size(155, 33);
            btnLoad.TabIndex = 13;
            btnLoad.Text = "Cargar asistencias";
            btnLoad.Type = AntdUI.TTypeMini.Primary;
            btnLoad.Click += btnLoad_Click;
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
            btnExcel.IconGap = 0.5F;
            btnExcel.IconSize = new Size(16, 16);
            btnExcel.IconSvg = resources.GetString("btnExcel.IconSvg");
            btnExcel.Location = new Point(169, 10);
            btnExcel.Name = "btnExcel";
            btnExcel.Radius = 8;
            btnExcel.Size = new Size(99, 36);
            btnExcel.TabIndex = 14;
            btnExcel.Text = "Excel";
            btnExcel.Click += btnExcel_Click;
            // 
            // pnlCardExcel
            // 
            pnlCardExcel.Back = Color.White;
            pnlCardExcel.BorderColor = Color.FromArgb(228, 228, 238);
            pnlCardExcel.BorderWidth = 1F;
            pnlCardExcel.Controls.Add(label2);
            pnlCardExcel.Controls.Add(chbSheetAnotador);
            pnlCardExcel.Controls.Add(chbSheetConcentrado);
            pnlCardExcel.Controls.Add(btnExcel);
            pnlCardExcel.Controls.Add(chbSheetCuadrilla);
            pnlCardExcel.Controls.Add(chbSheetResumen);
            pnlCardExcel.Location = new Point(12, 158);
            pnlCardExcel.Name = "pnlCardExcel";
            pnlCardExcel.Radius = 10;
            pnlCardExcel.Size = new Size(509, 56);
            pnlCardExcel.TabIndex = 2;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(30, 41, 59);
            label2.Location = new Point(14, 5);
            label2.Name = "label2";
            label2.Size = new Size(142, 24);
            label2.TabIndex = 14;
            label2.Text = "Descargar reporte";
            // 
            // chbSheetAnotador
            // 
            chbSheetAnotador.BackColor = Color.White;
            chbSheetAnotador.Checked = true;
            chbSheetAnotador.CheckState = CheckState.Checked;
            chbSheetAnotador.Cursor = Cursors.Hand;
            chbSheetAnotador.Fill = Color.FromArgb(122, 44, 166);
            chbSheetAnotador.Font = new Font("Segoe UI", 8.25F);
            chbSheetAnotador.ForeColor = Color.FromArgb(122, 44, 166);
            chbSheetAnotador.Location = new Point(292, 10);
            chbSheetAnotador.Margin = new Padding(0);
            chbSheetAnotador.Name = "chbSheetAnotador";
            chbSheetAnotador.Size = new Size(94, 18);
            chbSheetAnotador.TabIndex = 1;
            chbSheetAnotador.Text = "Por anotador";
            // 
            // chbSheetConcentrado
            // 
            chbSheetConcentrado.BackColor = Color.White;
            chbSheetConcentrado.Checked = true;
            chbSheetConcentrado.CheckState = CheckState.Checked;
            chbSheetConcentrado.Cursor = Cursors.Hand;
            chbSheetConcentrado.Fill = Color.FromArgb(122, 44, 166);
            chbSheetConcentrado.Font = new Font("Segoe UI", 8.25F);
            chbSheetConcentrado.ForeColor = Color.FromArgb(122, 44, 166);
            chbSheetConcentrado.Location = new Point(403, 10);
            chbSheetConcentrado.Margin = new Padding(0);
            chbSheetConcentrado.Name = "chbSheetConcentrado";
            chbSheetConcentrado.Size = new Size(94, 18);
            chbSheetConcentrado.TabIndex = 3;
            chbSheetConcentrado.Text = "Concentrado";
            // 
            // chbSheetCuadrilla
            // 
            chbSheetCuadrilla.BackColor = Color.White;
            chbSheetCuadrilla.Checked = true;
            chbSheetCuadrilla.CheckState = CheckState.Checked;
            chbSheetCuadrilla.Cursor = Cursors.Hand;
            chbSheetCuadrilla.Fill = Color.FromArgb(122, 44, 166);
            chbSheetCuadrilla.Font = new Font("Segoe UI", 8.25F);
            chbSheetCuadrilla.ForeColor = Color.FromArgb(122, 44, 166);
            chbSheetCuadrilla.Location = new Point(292, 28);
            chbSheetCuadrilla.Margin = new Padding(0);
            chbSheetCuadrilla.Name = "chbSheetCuadrilla";
            chbSheetCuadrilla.Size = new Size(94, 18);
            chbSheetCuadrilla.TabIndex = 2;
            chbSheetCuadrilla.Text = "Por cuadrilla";
            // 
            // chbSheetResumen
            // 
            chbSheetResumen.BackColor = Color.White;
            chbSheetResumen.Checked = true;
            chbSheetResumen.CheckState = CheckState.Checked;
            chbSheetResumen.Cursor = Cursors.Hand;
            chbSheetResumen.Fill = Color.FromArgb(122, 44, 166);
            chbSheetResumen.Font = new Font("Segoe UI", 8.25F);
            chbSheetResumen.ForeColor = Color.FromArgb(122, 44, 166);
            chbSheetResumen.Location = new Point(403, 28);
            chbSheetResumen.Margin = new Padding(0);
            chbSheetResumen.Name = "chbSheetResumen";
            chbSheetResumen.Size = new Size(94, 18);
            chbSheetResumen.TabIndex = 4;
            chbSheetResumen.Text = "Resumen";
            // 
            // pnlCount
            // 
            pnlCount.Back = Color.Lavender;
            pnlCount.BackColor = Color.Transparent;
            pnlCount.BorderColor = Color.FromArgb(206, 212, 224);
            pnlCount.BorderWidth = 1F;
            pnlCount.Controls.Add(label1);
            pnlCount.Controls.Add(txbSelectedCount);
            pnlCount.Location = new Point(16, 14);
            pnlCount.Name = "pnlCount";
            pnlCount.Radius = 8;
            pnlCount.Size = new Size(123, 28);
            pnlCount.TabIndex = 19;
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
            // txbSelectedCount
            // 
            txbSelectedCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txbSelectedCount.BackColor = Color.Lavender;
            txbSelectedCount.BorderStyle = BorderStyle.None;
            txbSelectedCount.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic);
            txbSelectedCount.ForeColor = Color.FromArgb(51, 65, 85);
            txbSelectedCount.Location = new Point(68, 5);
            txbSelectedCount.Name = "txbSelectedCount";
            txbSelectedCount.ReadOnly = true;
            txbSelectedCount.Size = new Size(51, 18);
            txbSelectedCount.TabIndex = 6;
            txbSelectedCount.TabStop = false;
            txbSelectedCount.Text = "0";
            txbSelectedCount.TextAlign = HorizontalAlignment.Center;
            // 
            // pnlGrid
            // 
            pnlGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGrid.Back = Color.White;
            pnlGrid.BorderColor = Color.FromArgb(201, 184, 225);
            pnlGrid.BorderWidth = 1F;
            pnlGrid.Controls.Add(dgvReport);
            pnlGrid.Location = new Point(12, 220);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Radius = 8;
            pnlGrid.Size = new Size(1216, 488);
            pnlGrid.TabIndex = 3;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AllowUserToResizeRows = false;
            dgvReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.BorderStyle = BorderStyle.None;
            dgvReport.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dgvReport.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReport.ColumnHeadersHeight = 46;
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
            dgvReport.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvReport.Size = new Size(1208, 480);
            dgvReport.TabIndex = 0;
            dgvReport.CellFormatting += dgvReport_CellFormatting;
            dgvReport.CellPainting += dgvReport_CellPainting;
            dgvReport.SelectionChanged += dgvReport_SelectionChanged;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Back = Color.White;
            panel1.BorderColor = Color.FromArgb(228, 228, 238);
            panel1.BorderWidth = 1F;
            panel1.Controls.Add(pnlCount);
            panel1.Location = new Point(527, 158);
            panel1.Name = "panel1";
            panel1.Radius = 10;
            panel1.Size = new Size(701, 56);
            panel1.TabIndex = 15;
            // 
            // FrmPayrollAttendance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMinSize = new Size(1200, 680);
            BackColor = Color.FromArgb(244, 245, 250);
            ClientSize = new Size(1240, 720);
            Controls.Add(panel1);
            Controls.Add(pnlGrid);
            Controls.Add(pnlCardExcel);
            Controls.Add(pnlCardFilters);
            Controls.Add(pnlHeader);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1100, 640);
            Name = "FrmPayrollAttendance";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Asistencia contrato";
            Load += FrmPayrollAttendance_Load;
            pnlHeader.ResumeLayout(false);
            pnlCardFilters.ResumeLayout(false);
            pnlCardExcel.ResumeLayout(false);
            pnlCount.ResumeLayout(false);
            pnlCount.PerformLayout();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel pnlHeader;
        public AntdUI.Label lblTitle;
        private AntdUI.Panel pnlCardFilters;
        private AntdUI.Label lblCardFilters;
        private AntdUI.Label lblSeason;
        public SisUvex.Nomina.Asistencia_AS.AntdComboBox cboSeason;
        private AntdUI.Label lblContractor;
        public SisUvex.Nomina.Asistencia_AS.AntdComboBox cboContractor;
        private AntdUI.Label lblWorkGroup;
        public SisUvex.Nomina.Asistencia_AS.AntdComboBox cboWorkGroup;
        private AntdUI.Label lblUser;
        public SisUvex.Nomina.Asistencia_AS.AntdComboBox cboUser;
        private AntdUI.Label lblDateFrom;
        public SisUvex.Nomina.Asistencia_AS.AntdDatePicker dtpDate1;
        private AntdUI.Label lblDateTo;
        public SisUvex.Nomina.Asistencia_AS.AntdDatePicker dtpDate2;
        public AntdUI.Button btnLoad;
        public AntdUI.Button btnExcel;
        private AntdUI.Panel pnlCardExcel;
        public AntdUI.Checkbox chbSheetAnotador;
        public AntdUI.Checkbox chbSheetCuadrilla;
        public AntdUI.Checkbox chbSheetConcentrado;
        public AntdUI.Checkbox chbSheetResumen;
        public TextBox txbSelectedCount;
        private AntdUI.Panel pnlGrid;
        public DataGridView dgvReport;
        private ToolTip toolTip;
        private AntdUI.Panel pnlCount;
        private AntdUI.Label label1;
        private AntdUI.Label label2;
        private AntdUI.Panel panel1;
    }
}
