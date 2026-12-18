namespace SisUvex.Nomina.Employees.EmployeesCatalog
{
    partial class FrmEmployeesCat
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new AntdUI.Panel();
            lblTitle = new AntdUI.Label();
            pnlCardFilters = new AntdUI.Panel();
            divFilters = new AntdUI.Panel();
            lblCardFilters = new AntdUI.Label();
            lblSearch = new AntdUI.Label();
            pnlSearchInput = new AntdUI.Panel();
            txbSearch = new TextBox();
            lblPaymentPlace = new AntdUI.Label();
            cboPaymentPlace = new Asistencia_AS.AntdMultiSelectComboBox();
            lblSeason = new AntdUI.Label();
            cboSeason = new Asistencia_AS.AntdSearchComboBox();
            lblWorkGroup = new AntdUI.Label();
            cboWorkGroup = new Asistencia_AS.AntdMultiSelectComboBox();
            lblActive = new AntdUI.Label();
            cboActive = new Asistencia_AS.AntdComboBox();
            lblProductionLine = new AntdUI.Label();
            cboProductionLine = new Asistencia_AS.AntdSearchComboBox();
            lblDinerProvider = new AntdUI.Label();
            cboDinerProvider = new Asistencia_AS.AntdSearchComboBox();
            lblEmployeeType = new AntdUI.Label();
            cboEmployeeType = new Asistencia_AS.AntdComboBox();
            chbFilterByDate = new AntdUI.Checkbox();
            dtpDateFrom = new Asistencia_AS.AntdDatePicker();
            lblDateTo = new AntdUI.Label();
            dtpDateTo = new Asistencia_AS.AntdDatePicker();
            btnClearFilters = new AntdUI.Button();
            btnSearch = new AntdUI.Button();
            pnlCardActions = new AntdUI.Panel();
            lblCardActions = new AntdUI.Label();
            btnAdd = new AntdUI.Button();
            btnModify = new AntdUI.Button();
            btnRemove = new AntdUI.Button();
            btnRecover = new AntdUI.Button();
            chbRemoved = new Asistencia_AS.AntdToggleButton();
            btnExcel = new AntdUI.Button();
            lblTotalCaption = new AntdUI.Label();
            lblTotalCount = new Label();
            pnlGrid = new AntdUI.Panel();
            dgvCatalog = new DataGridView();
            toolTip = new ToolTip(components);
            pnlHeader.SuspendLayout();
            pnlCardFilters.SuspendLayout();
            divFilters.SuspendLayout();
            pnlSearchInput.SuspendLayout();
            pnlCardActions.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCatalog).BeginInit();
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
            pnlHeader.Size = new Size(1209, 40);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.PrefixColor = Color.White;
            lblTitle.PrefixSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M16 11c1.66 0 2.99-1.34 2.99-3S17.66 5 16 5c-1.66 0-3 1.34-3 3s1.34 3 3 3zm-8 0c1.66 0 2.99-1.34 2.99-3S9.66 5 8 5C6.34 5 5 6.34 5 8s1.34 3 3 3zm0 2c-2.33 0-7 1.17-7 3.5V19h14v-2.5c0-2.33-4.67-3.5-7-3.5zm8 0c-.29 0-.62.02-.97.05 1.16.84 1.97 1.97 1.97 3.45V19h6v-2.5c0-2.33-4.67-3.5-7-3.5z\"/></svg>";
            lblTitle.Size = new Size(360, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "  Padrón de empleados";
            // 
            // pnlCardFilters
            // 
            pnlCardFilters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlCardFilters.Back = Color.White;
            pnlCardFilters.BorderColor = Color.FromArgb(228, 228, 238);
            pnlCardFilters.BorderWidth = 1F;
            pnlCardFilters.Controls.Add(divFilters);
            pnlCardFilters.Controls.Add(lblSearch);
            pnlCardFilters.Controls.Add(pnlSearchInput);
            pnlCardFilters.Controls.Add(lblPaymentPlace);
            pnlCardFilters.Controls.Add(cboPaymentPlace);
            pnlCardFilters.Controls.Add(lblSeason);
            pnlCardFilters.Controls.Add(cboSeason);
            pnlCardFilters.Controls.Add(lblWorkGroup);
            pnlCardFilters.Controls.Add(cboWorkGroup);
            pnlCardFilters.Controls.Add(lblActive);
            pnlCardFilters.Controls.Add(cboActive);
            pnlCardFilters.Controls.Add(lblProductionLine);
            pnlCardFilters.Controls.Add(cboProductionLine);
            pnlCardFilters.Controls.Add(lblDinerProvider);
            pnlCardFilters.Controls.Add(cboDinerProvider);
            pnlCardFilters.Controls.Add(lblEmployeeType);
            pnlCardFilters.Controls.Add(cboEmployeeType);
            pnlCardFilters.Controls.Add(chbFilterByDate);
            pnlCardFilters.Controls.Add(dtpDateFrom);
            pnlCardFilters.Controls.Add(lblDateTo);
            pnlCardFilters.Controls.Add(dtpDateTo);
            pnlCardFilters.Controls.Add(btnClearFilters);
            pnlCardFilters.Controls.Add(btnSearch);
            pnlCardFilters.Location = new Point(12, 60);
            pnlCardFilters.Name = "pnlCardFilters";
            pnlCardFilters.Radius = 10;
            pnlCardFilters.Size = new Size(1209, 148);
            pnlCardFilters.TabIndex = 1;
            // 
            // divFilters
            // 
            divFilters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            divFilters.Back = Color.FromArgb(240, 232, 252);
            divFilters.BackColor = Color.Transparent;
            divFilters.Controls.Add(lblCardFilters);
            divFilters.Location = new Point(1, 1);
            divFilters.Name = "divFilters";
            divFilters.Radius = 8;
            divFilters.Size = new Size(1207, 28);
            divFilters.TabIndex = 0;
            // 
            // lblCardFilters
            // 
            lblCardFilters.BackColor = Color.Transparent;
            lblCardFilters.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCardFilters.ForeColor = Color.FromArgb(98, 28, 138);
            lblCardFilters.Location = new Point(12, 2);
            lblCardFilters.Name = "lblCardFilters";
            lblCardFilters.PrefixColor = Color.FromArgb(122, 44, 166);
            lblCardFilters.PrefixSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M10 18h4v-2h-4v2zM3 6v2h18V6H3zm3 7h12v-2H6v2z\"/></svg>";
            lblCardFilters.Size = new Size(240, 24);
            lblCardFilters.TabIndex = 0;
            lblCardFilters.Text = "  Filtros de búsqueda";
            // 
            // lblSearch
            // 
            lblSearch.BackColor = Color.Transparent;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(30, 41, 59);
            lblSearch.Location = new Point(16, 34);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(305, 18);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Buscar (Código / Nombre / CURP / RFC / IMSS):";
            // 
            // pnlSearchInput
            // 
            pnlSearchInput.Back = Color.White;
            pnlSearchInput.BackColor = Color.Transparent;
            pnlSearchInput.BorderColor = Color.FromArgb(206, 212, 224);
            pnlSearchInput.BorderWidth = 1F;
            pnlSearchInput.Controls.Add(txbSearch);
            pnlSearchInput.Location = new Point(16, 53);
            pnlSearchInput.Name = "pnlSearchInput";
            pnlSearchInput.Radius = 8;
            pnlSearchInput.Size = new Size(305, 28);
            pnlSearchInput.TabIndex = 2;
            // 
            // txbSearch
            // 
            txbSearch.BackColor = Color.White;
            txbSearch.BorderStyle = BorderStyle.None;
            txbSearch.Font = new Font("Segoe UI", 10F);
            txbSearch.ForeColor = Color.FromArgb(30, 41, 59);
            txbSearch.Location = new Point(9, 5);
            txbSearch.Name = "txbSearch";
            txbSearch.Size = new Size(287, 18);
            txbSearch.TabIndex = 0;
            // 
            // lblPaymentPlace
            // 
            lblPaymentPlace.BackColor = Color.Transparent;
            lblPaymentPlace.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPaymentPlace.ForeColor = Color.FromArgb(30, 41, 59);
            lblPaymentPlace.Location = new Point(335, 34);
            lblPaymentPlace.Name = "lblPaymentPlace";
            lblPaymentPlace.Size = new Size(160, 18);
            lblPaymentPlace.TabIndex = 3;
            lblPaymentPlace.Text = "Lugar de Pago:";
            // 
            // cboPaymentPlace
            // 
            cboPaymentPlace.BackColor = Color.White;
            cboPaymentPlace.BorderColorActive = Color.FromArgb(122, 44, 166);
            cboPaymentPlace.BorderColorNormal = Color.FromArgb(206, 212, 224);
            cboPaymentPlace.CornerRadius = 6;
            cboPaymentPlace.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaymentPlace.Font = new Font("Segoe UI", 10F);
            cboPaymentPlace.FormattingEnabled = true;
            cboPaymentPlace.Location = new Point(335, 55);
            cboPaymentPlace.Margin = new Padding(0, 3, 3, 3);
            cboPaymentPlace.Name = "cboPaymentPlace";
            cboPaymentPlace.OuterColor = Color.White;
            cboPaymentPlace.SearchPlaceholder = "Buscar";
            cboPaymentPlace.Size = new Size(245, 25);
            cboPaymentPlace.TabIndex = 4;
            // 
            // lblSeason
            // 
            lblSeason.BackColor = Color.Transparent;
            lblSeason.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSeason.ForeColor = Color.FromArgb(30, 41, 59);
            lblSeason.Location = new Point(594, 34);
            lblSeason.Name = "lblSeason";
            lblSeason.Size = new Size(140, 18);
            lblSeason.TabIndex = 5;
            lblSeason.Text = "Temporada:";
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
            cboSeason.Location = new Point(594, 55);
            cboSeason.Margin = new Padding(0, 3, 3, 3);
            cboSeason.Name = "cboSeason";
            cboSeason.OuterColor = Color.White;
            cboSeason.SearchPlaceholder = "Buscar";
            cboSeason.Size = new Size(195, 25);
            cboSeason.TabIndex = 6;
            // 
            // lblWorkGroup
            // 
            lblWorkGroup.BackColor = Color.Transparent;
            lblWorkGroup.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblWorkGroup.ForeColor = Color.FromArgb(30, 41, 59);
            lblWorkGroup.Location = new Point(803, 34);
            lblWorkGroup.Name = "lblWorkGroup";
            lblWorkGroup.Size = new Size(160, 18);
            lblWorkGroup.TabIndex = 7;
            lblWorkGroup.Text = "Grupo de Trabajo:";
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
            cboWorkGroup.Location = new Point(803, 55);
            cboWorkGroup.Margin = new Padding(0, 3, 3, 3);
            cboWorkGroup.Name = "cboWorkGroup";
            cboWorkGroup.OuterColor = Color.White;
            cboWorkGroup.SearchPlaceholder = "Buscar";
            cboWorkGroup.Size = new Size(235, 25);
            cboWorkGroup.TabIndex = 8;
            // 
            // lblActive
            // 
            lblActive.BackColor = Color.Transparent;
            lblActive.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblActive.ForeColor = Color.FromArgb(30, 41, 59);
            lblActive.Location = new Point(1052, 34);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(100, 18);
            lblActive.TabIndex = 9;
            lblActive.Text = "Estatus:";
            // 
            // cboActive
            // 
            cboActive.BackColor = Color.White;
            cboActive.BorderColorActive = Color.FromArgb(122, 44, 166);
            cboActive.BorderColorNormal = Color.FromArgb(206, 212, 224);
            cboActive.CornerRadius = 6;
            cboActive.DropDownStyle = ComboBoxStyle.DropDownList;
            cboActive.Font = new Font("Segoe UI", 10F);
            cboActive.FormattingEnabled = true;
            cboActive.Location = new Point(1052, 55);
            cboActive.Margin = new Padding(0, 3, 3, 3);
            cboActive.Name = "cboActive";
            cboActive.OuterColor = Color.White;
            cboActive.Size = new Size(141, 25);
            cboActive.TabIndex = 10;
            // 
            // lblProductionLine
            // 
            lblProductionLine.BackColor = Color.Transparent;
            lblProductionLine.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProductionLine.ForeColor = Color.FromArgb(30, 41, 59);
            lblProductionLine.Location = new Point(16, 87);
            lblProductionLine.Name = "lblProductionLine";
            lblProductionLine.Size = new Size(160, 18);
            lblProductionLine.TabIndex = 11;
            lblProductionLine.Text = "Línea de Producción:";
            // 
            // cboProductionLine
            // 
            cboProductionLine.BackColor = Color.White;
            cboProductionLine.BorderColorActive = Color.FromArgb(122, 44, 166);
            cboProductionLine.BorderColorNormal = Color.FromArgb(206, 212, 224);
            cboProductionLine.CornerRadius = 6;
            cboProductionLine.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProductionLine.Font = new Font("Segoe UI", 10F);
            cboProductionLine.FormattingEnabled = true;
            cboProductionLine.Location = new Point(16, 107);
            cboProductionLine.Margin = new Padding(0, 3, 3, 3);
            cboProductionLine.Name = "cboProductionLine";
            cboProductionLine.OuterColor = Color.White;
            cboProductionLine.SearchPlaceholder = "Buscar";
            cboProductionLine.Size = new Size(195, 25);
            cboProductionLine.TabIndex = 12;
            // 
            // lblDinerProvider
            // 
            lblDinerProvider.BackColor = Color.Transparent;
            lblDinerProvider.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDinerProvider.ForeColor = Color.FromArgb(30, 41, 59);
            lblDinerProvider.Location = new Point(225, 87);
            lblDinerProvider.Name = "lblDinerProvider";
            lblDinerProvider.Size = new Size(180, 18);
            lblDinerProvider.TabIndex = 13;
            lblDinerProvider.Text = "Proveedor de Alimentos:";
            // 
            // cboDinerProvider
            // 
            cboDinerProvider.BackColor = Color.White;
            cboDinerProvider.BorderColorActive = Color.FromArgb(122, 44, 166);
            cboDinerProvider.BorderColorNormal = Color.FromArgb(206, 212, 224);
            cboDinerProvider.CornerRadius = 6;
            cboDinerProvider.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDinerProvider.Font = new Font("Segoe UI", 10F);
            cboDinerProvider.FormattingEnabled = true;
            cboDinerProvider.Location = new Point(225, 107);
            cboDinerProvider.Margin = new Padding(0, 3, 3, 3);
            cboDinerProvider.Name = "cboDinerProvider";
            cboDinerProvider.OuterColor = Color.White;
            cboDinerProvider.SearchPlaceholder = "Buscar";
            cboDinerProvider.Size = new Size(205, 25);
            cboDinerProvider.TabIndex = 14;
            // 
            // lblEmployeeType
            // 
            lblEmployeeType.BackColor = Color.Transparent;
            lblEmployeeType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmployeeType.ForeColor = Color.FromArgb(30, 41, 59);
            lblEmployeeType.Location = new Point(444, 87);
            lblEmployeeType.Name = "lblEmployeeType";
            lblEmployeeType.Size = new Size(100, 18);
            lblEmployeeType.TabIndex = 15;
            lblEmployeeType.Text = "E / P:";
            // 
            // cboEmployeeType
            // 
            cboEmployeeType.BackColor = Color.White;
            cboEmployeeType.BorderColorActive = Color.FromArgb(122, 44, 166);
            cboEmployeeType.BorderColorNormal = Color.FromArgb(206, 212, 224);
            cboEmployeeType.CornerRadius = 6;
            cboEmployeeType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmployeeType.Font = new Font("Segoe UI", 10F);
            cboEmployeeType.FormattingEnabled = true;
            cboEmployeeType.Location = new Point(444, 107);
            cboEmployeeType.Margin = new Padding(0, 3, 3, 3);
            cboEmployeeType.Name = "cboEmployeeType";
            cboEmployeeType.OuterColor = Color.White;
            cboEmployeeType.Size = new Size(136, 25);
            cboEmployeeType.TabIndex = 16;
            // 
            // chbFilterByDate
            // 
            chbFilterByDate.BackColor = Color.Transparent;
            chbFilterByDate.Fill = Color.FromArgb(122, 44, 166);
            chbFilterByDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chbFilterByDate.ForeColor = Color.FromArgb(30, 41, 59);
            chbFilterByDate.Location = new Point(594, 85);
            chbFilterByDate.Name = "chbFilterByDate";
            chbFilterByDate.Size = new Size(190, 20);
            chbFilterByDate.TabIndex = 17;
            chbFilterByDate.Text = "Fecha de Inicio:";
            // 
            // dtpDateFrom
            // 
            dtpDateFrom.BorderActive = Color.FromArgb(122, 44, 166);
            dtpDateFrom.BorderColor = Color.FromArgb(206, 212, 224);
            dtpDateFrom.BorderHover = Color.FromArgb(140, 66, 186);
            dtpDateFrom.EnabledValueTextChange = true;
            dtpDateFrom.Font = new Font("Segoe UI", 10F);
            dtpDateFrom.Format = "dd/MM/yyyy";
            dtpDateFrom.Location = new Point(590, 102);
            dtpDateFrom.Name = "dtpDateFrom";
            dtpDateFrom.Size = new Size(146, 34);
            dtpDateFrom.TabIndex = 18;
            // 
            // lblDateTo
            // 
            lblDateTo.BackColor = Color.Transparent;
            lblDateTo.Font = new Font("Segoe UI", 9.5F);
            lblDateTo.ForeColor = Color.FromArgb(51, 65, 85);
            lblDateTo.Location = new Point(738, 106);
            lblDateTo.Name = "lblDateTo";
            lblDateTo.Size = new Size(18, 26);
            lblDateTo.TabIndex = 19;
            lblDateTo.Text = "a";
            lblDateTo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dtpDateTo
            // 
            dtpDateTo.BorderActive = Color.FromArgb(122, 44, 166);
            dtpDateTo.BorderColor = Color.FromArgb(206, 212, 224);
            dtpDateTo.BorderHover = Color.FromArgb(140, 66, 186);
            dtpDateTo.EnabledValueTextChange = true;
            dtpDateTo.Font = new Font("Segoe UI", 10F);
            dtpDateTo.Format = "dd/MM/yyyy";
            dtpDateTo.Location = new Point(758, 102);
            dtpDateTo.Name = "dtpDateTo";
            dtpDateTo.Size = new Size(146, 34);
            dtpDateTo.TabIndex = 20;
            // 
            // btnClearFilters
            // 
            btnClearFilters.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearFilters.BackActive = Color.FromArgb(225, 210, 245);
            btnClearFilters.BackHover = Color.FromArgb(240, 230, 250);
            btnClearFilters.BorderWidth = 1.5F;
            btnClearFilters.Cursor = Cursors.Hand;
            btnClearFilters.DefaultBack = Color.White;
            btnClearFilters.DefaultBorderColor = Color.FromArgb(122, 44, 166);
            btnClearFilters.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClearFilters.ForeColor = Color.FromArgb(122, 44, 166);
            btnClearFilters.IconSize = new Size(16, 16);
            btnClearFilters.IconSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M15 16h4v2h-4zm0-8h7v2h-7zm0 4h6v2h-6zM3 18c0 1.1.9 2 2 2h6c1.1 0 2-.9 2-2V8H3v10zM14 5h-3l-1-1H6L5 5H2v2h12z\"/></svg>";
            btnClearFilters.Location = new Point(975, 103);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Radius = 8;
            btnClearFilters.Size = new Size(104, 34);
            btnClearFilters.TabIndex = 21;
            btnClearFilters.Text = "Limpiar";
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BackActive = Color.FromArgb(98, 28, 138);
            btnSearch.BackColor = Color.FromArgb(122, 44, 166);
            btnSearch.BackHover = Color.FromArgb(140, 66, 186);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.IconSize = new Size(16, 16);
            btnSearch.IconSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M15.5 14h-.79l-.28-.27A6.471 6.471 0 0 0 16 9.5 6.5 6.5 0 1 0 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z\"/></svg>";
            btnSearch.Location = new Point(1089, 103);
            btnSearch.Name = "btnSearch";
            btnSearch.Radius = 8;
            btnSearch.Size = new Size(104, 34);
            btnSearch.TabIndex = 22;
            btnSearch.Text = "Buscar";
            btnSearch.Type = AntdUI.TTypeMini.Primary;
            // 
            // pnlCardActions
            // 
            pnlCardActions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlCardActions.Back = Color.White;
            pnlCardActions.BorderColor = Color.FromArgb(228, 228, 238);
            pnlCardActions.BorderWidth = 1F;
            pnlCardActions.Controls.Add(lblCardActions);
            pnlCardActions.Controls.Add(btnAdd);
            pnlCardActions.Controls.Add(btnModify);
            pnlCardActions.Controls.Add(btnRemove);
            pnlCardActions.Controls.Add(btnRecover);
            pnlCardActions.Controls.Add(chbRemoved);
            pnlCardActions.Controls.Add(btnExcel);
            pnlCardActions.Controls.Add(lblTotalCaption);
            pnlCardActions.Controls.Add(lblTotalCount);
            pnlCardActions.Location = new Point(12, 214);
            pnlCardActions.Name = "pnlCardActions";
            pnlCardActions.Radius = 10;
            pnlCardActions.Size = new Size(1209, 46);
            pnlCardActions.TabIndex = 2;
            // 
            // lblCardActions
            // 
            lblCardActions.BackColor = Color.Transparent;
            lblCardActions.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCardActions.ForeColor = Color.FromArgb(30, 41, 59);
            lblCardActions.Location = new Point(16, 9);
            lblCardActions.Name = "lblCardActions";
            lblCardActions.Size = new Size(78, 28);
            lblCardActions.TabIndex = 0;
            lblCardActions.Text = "Acciones";
            // 
            // btnAdd
            // 
            btnAdd.BackActive = Color.FromArgb(98, 28, 138);
            btnAdd.BackColor = Color.FromArgb(122, 44, 166);
            btnAdd.BackHover = Color.FromArgb(140, 66, 186);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.IconSize = new Size(16, 16);
            btnAdd.IconSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M19 13h-6v6h-2v-6H5v-2h6V5h2v6h6v2z\"/></svg>";
            btnAdd.Location = new Point(98, 5);
            btnAdd.Name = "btnAdd";
            btnAdd.Radius = 8;
            btnAdd.Size = new Size(100, 36);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Añadir";
            btnAdd.Type = AntdUI.TTypeMini.Primary;
            // 
            // btnModify
            // 
            btnModify.BackActive = Color.FromArgb(225, 210, 245);
            btnModify.BackHover = Color.FromArgb(240, 230, 250);
            btnModify.BorderWidth = 1.5F;
            btnModify.Cursor = Cursors.Hand;
            btnModify.DefaultBack = Color.White;
            btnModify.DefaultBorderColor = Color.FromArgb(122, 44, 166);
            btnModify.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnModify.ForeColor = Color.FromArgb(122, 44, 166);
            btnModify.IconSize = new Size(16, 16);
            btnModify.IconSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M3 17.25V21h3.75L17.81 9.94l-3.75-3.75L3 17.25zM20.71 7.04a.996.996 0 0 0 0-1.41l-2.34-2.34a.996.996 0 0 0-1.41 0l-1.83 1.83 3.75 3.75 1.83-1.83z\"/></svg>";
            btnModify.Location = new Point(206, 5);
            btnModify.Name = "btnModify";
            btnModify.Radius = 8;
            btnModify.Size = new Size(114, 36);
            btnModify.TabIndex = 2;
            btnModify.Text = "Modificar";
            // 
            // btnRemove
            // 
            btnRemove.BackActive = Color.FromArgb(225, 210, 245);
            btnRemove.BackHover = Color.FromArgb(240, 230, 250);
            btnRemove.BorderWidth = 1.5F;
            btnRemove.Cursor = Cursors.Hand;
            btnRemove.DefaultBack = Color.White;
            btnRemove.DefaultBorderColor = Color.FromArgb(122, 44, 166);
            btnRemove.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRemove.ForeColor = Color.FromArgb(122, 44, 166);
            btnRemove.IconSize = new Size(16, 16);
            btnRemove.IconSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M6 19c0 1.1.9 2 2 2h8c1.1 0 2-.9 2-2V7H6v12zM19 4h-3.5l-1-1h-5l-1 1H5v2h14V4z\"/></svg>";
            btnRemove.Location = new Point(328, 5);
            btnRemove.Name = "btnRemove";
            btnRemove.Radius = 8;
            btnRemove.Size = new Size(106, 36);
            btnRemove.TabIndex = 3;
            btnRemove.Text = "Eliminar";
            // 
            // btnRecover
            // 
            btnRecover.BackActive = Color.FromArgb(225, 210, 245);
            btnRecover.BackHover = Color.FromArgb(240, 230, 250);
            btnRecover.BorderWidth = 1.5F;
            btnRecover.Cursor = Cursors.Hand;
            btnRecover.DefaultBack = Color.White;
            btnRecover.DefaultBorderColor = Color.FromArgb(122, 44, 166);
            btnRecover.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRecover.ForeColor = Color.FromArgb(122, 44, 166);
            btnRecover.IconSize = new Size(16, 16);
            btnRecover.IconSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M13 3a9 9 0 0 0-9 9H1l3.89 3.89.07.14L9 12H6c0-3.87 3.13-7 7-7s7 3.13 7 7-3.13 7-7 7c-1.93 0-3.68-.79-4.94-2.06l-1.42 1.42A8.954 8.954 0 0 0 13 21a9 9 0 0 0 0-18z\"/></svg>";
            btnRecover.Location = new Point(442, 5);
            btnRecover.Name = "btnRecover";
            btnRecover.Radius = 8;
            btnRecover.Size = new Size(114, 36);
            btnRecover.TabIndex = 4;
            btnRecover.Text = "Recuperar";
            // 
            // chbRemoved
            // 
            chbRemoved.AutoToggle = true;
            chbRemoved.BackHover = Color.FromArgb(240, 230, 250);
            chbRemoved.BorderWidth = 1.5F;
            chbRemoved.Cursor = Cursors.Hand;
            chbRemoved.DefaultBack = Color.White;
            chbRemoved.DefaultBorderColor = Color.FromArgb(206, 212, 224);
            chbRemoved.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chbRemoved.ForeColor = Color.FromArgb(122, 44, 166);
            chbRemoved.IconSize = new Size(16, 16);
            chbRemoved.IconSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M12 4.5C7 4.5 2.73 7.61 1 12c1.73 4.39 6 7.5 11 7.5s9.27-3.11 11-7.5c-1.73-4.39-6-7.5-11-7.5zM12 17c-2.76 0-5-2.24-5-5s2.24-5 5-5 5 2.24 5 5-2.24 5-5 5zm0-8c-1.66 0-3 1.34-3 3s1.34 3 3 3 3-1.34 3-3-1.34-3-3-3z\"/></svg>";
            chbRemoved.Location = new Point(564, 5);
            chbRemoved.Name = "chbRemoved";
            chbRemoved.Radius = 8;
            chbRemoved.Size = new Size(118, 36);
            chbRemoved.TabIndex = 5;
            chbRemoved.Text = "Eliminados";
            chbRemoved.ToggleBack = Color.FromArgb(122, 44, 166);
            chbRemoved.ToggleBackActive = Color.FromArgb(98, 28, 138);
            chbRemoved.ToggleBackHover = Color.FromArgb(140, 66, 186);
            chbRemoved.ToggleFore = Color.White;
            chbRemoved.ToggleForeActive = Color.White;
            chbRemoved.ToggleForeHover = Color.White;
            chbRemoved.ToggleIconSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M12 4.5C7 4.5 2.73 7.61 1 12c1.73 4.39 6 7.5 11 7.5s9.27-3.11 11-7.5c-1.73-4.39-6-7.5-11-7.5zM12 17c-2.76 0-5-2.24-5-5s2.24-5 5-5 5 2.24 5 5-2.24 5-5 5zm0-8c-1.66 0-3 1.34-3 3s1.34 3 3 3 3-1.34 3-3-1.34-3-3-3z\"/></svg>";
            chbRemoved.ToggleText = "Eliminados";
            chbRemoved.ToggleType = AntdUI.TTypeMini.Primary;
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
            btnExcel.IconSvg = "<svg viewBox=\"0 0 24 24\" xmlns=\"http://www.w3.org/2000/svg\"><path d=\"M20 2H4c-1.1 0-2 .9-2 2v16c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V4c0-1.1-.9-2-2-2zM8 20H4v-4h4v4zm0-6H4v-4h4v4zm0-6H4V4h4v4zm6 12h-4v-4h4v4zm0-6h-4v-4h4v4zm0-6h-4V4h4v4zm6 12h-4v-4h4v4zm0-6h-4v-4h4v4zm0-6h-4V4h4v4z\"/></svg>";
            btnExcel.Location = new Point(690, 5);
            btnExcel.Name = "btnExcel";
            btnExcel.Radius = 8;
            btnExcel.Size = new Size(92, 36);
            btnExcel.TabIndex = 6;
            btnExcel.Text = "Excel";
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalCaption.BackColor = Color.Transparent;
            lblTotalCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTotalCaption.ForeColor = Color.FromArgb(120, 130, 150);
            lblTotalCaption.Location = new Point(1030, 10);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(82, 26);
            lblTotalCaption.TabIndex = 7;
            lblTotalCaption.Text = "Registros:";
            lblTotalCaption.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalCount
            // 
            lblTotalCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalCount.BackColor = Color.Transparent;
            lblTotalCount.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTotalCount.ForeColor = Color.FromArgb(120, 130, 150);
            lblTotalCount.Location = new Point(1116, 9);
            lblTotalCount.Margin = new Padding(0);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(76, 26);
            lblTotalCount.TabIndex = 8;
            lblTotalCount.Text = "0";
            lblTotalCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlGrid
            // 
            pnlGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGrid.Back = Color.White;
            pnlGrid.BorderColor = Color.FromArgb(201, 184, 225);
            pnlGrid.BorderWidth = 1F;
            pnlGrid.Controls.Add(dgvCatalog);
            pnlGrid.Location = new Point(12, 266);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Radius = 8;
            pnlGrid.Size = new Size(1209, 479);
            pnlGrid.TabIndex = 3;
            // 
            // dgvCatalog
            // 
            dgvCatalog.AllowUserToAddRows = false;
            dgvCatalog.AllowUserToDeleteRows = false;
            dgvCatalog.AllowUserToResizeRows = false;
            dgvCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCatalog.BackgroundColor = Color.White;
            dgvCatalog.BorderStyle = BorderStyle.None;
            dgvCatalog.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCatalog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCatalog.ColumnHeadersHeight = 30;
            dgvCatalog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(222, 206, 244);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCatalog.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCatalog.EnableHeadersVisualStyles = false;
            dgvCatalog.GridColor = Color.FromArgb(214, 218, 230);
            dgvCatalog.ImeMode = ImeMode.NoControl;
            dgvCatalog.Location = new Point(4, 4);
            dgvCatalog.MultiSelect = false;
            dgvCatalog.Name = "dgvCatalog";
            dgvCatalog.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvCatalog.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvCatalog.RowHeadersVisible = false;
            dgvCatalog.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvCatalog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCatalog.Size = new Size(1201, 471);
            dgvCatalog.TabIndex = 0;
            // 
            // FrmEmployeesCat
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMinSize = new Size(1233, 680);
            BackColor = Color.FromArgb(244, 245, 250);
            ClientSize = new Size(1233, 757);
            Controls.Add(pnlGrid);
            Controls.Add(pnlCardActions);
            Controls.Add(pnlCardFilters);
            Controls.Add(pnlHeader);
            Name = "FrmEmployeesCat";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Padrón de empleados";
            pnlHeader.ResumeLayout(false);
            pnlCardFilters.ResumeLayout(false);
            divFilters.ResumeLayout(false);
            pnlSearchInput.ResumeLayout(false);
            pnlSearchInput.PerformLayout();
            pnlCardActions.ResumeLayout(false);
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCatalog).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel pnlHeader;
        public AntdUI.Label lblTitle;
        private AntdUI.Panel pnlCardFilters;
        private AntdUI.Panel divFilters;
        private AntdUI.Label lblCardFilters;
        private AntdUI.Label lblSearch;
        private AntdUI.Panel pnlSearchInput;
        public TextBox txbSearch;
        private AntdUI.Label lblPaymentPlace;
        public Asistencia_AS.AntdMultiSelectComboBox cboPaymentPlace;
        private AntdUI.Label lblSeason;
        public Asistencia_AS.AntdSearchComboBox cboSeason;
        private AntdUI.Label lblWorkGroup;
        public Asistencia_AS.AntdMultiSelectComboBox cboWorkGroup;
        private AntdUI.Label lblActive;
        public Asistencia_AS.AntdComboBox cboActive;
        private AntdUI.Label lblProductionLine;
        public Asistencia_AS.AntdSearchComboBox cboProductionLine;
        private AntdUI.Label lblDinerProvider;
        public Asistencia_AS.AntdSearchComboBox cboDinerProvider;
        private AntdUI.Label lblEmployeeType;
        public Asistencia_AS.AntdComboBox cboEmployeeType;
        public AntdUI.Checkbox chbFilterByDate;
        public Asistencia_AS.AntdDatePicker dtpDateFrom;
        private AntdUI.Label lblDateTo;
        public Asistencia_AS.AntdDatePicker dtpDateTo;
        public AntdUI.Button btnClearFilters;
        public AntdUI.Button btnSearch;
        private AntdUI.Panel pnlCardActions;
        private AntdUI.Label lblCardActions;
        public AntdUI.Button btnAdd;
        public AntdUI.Button btnModify;
        public AntdUI.Button btnRemove;
        public AntdUI.Button btnRecover;
        public Asistencia_AS.AntdToggleButton chbRemoved;
        public AntdUI.Button btnExcel;
        private AntdUI.Label lblTotalCaption;
        public Label lblTotalCount;
        private AntdUI.Panel pnlGrid;
        public DataGridView dgvCatalog;
        private ToolTip toolTip;
    }
}
