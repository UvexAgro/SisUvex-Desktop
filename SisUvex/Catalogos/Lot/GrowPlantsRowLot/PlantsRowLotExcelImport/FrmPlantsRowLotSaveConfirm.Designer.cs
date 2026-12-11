namespace SisUvex.Catalogos.Lot.GrowPlantsRowLot.PlantsRowLotExcelImport
{
    partial class FrmPlantsRowLotSaveConfirm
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
            DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle24 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle25 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle30 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle26 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle27 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle28 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle29 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle22 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle23 = new DataGridViewCellStyle();
            pnlHeader = new AntdUI.Panel();
            lblTitle = new AntdUI.Label();
            pnlLotInfo = new AntdUI.Panel();
            lblLotName = new Label();
            lblLotCaption = new Label();
            pnlNewSection = new AntdUI.Panel();
            dgvNew = new DataGridView();
            lblNewSurcosInfo = new Label();
            lblNewHeader = new Label();
            pnlModifySection = new AntdUI.Panel();
            dgvModify = new DataGridView();
            colModDesc = new DataGridViewTextBoxColumn();
            colModOld = new DataGridViewTextBoxColumn();
            colModNew = new DataGridViewTextBoxColumn();
            colModDiff = new DataGridViewTextBoxColumn();
            lblModifySurcosInfo = new Label();
            lblModifyHeader = new Label();
            pnlActions = new Panel();
            btnConfirm = new AntdUI.Button();
            btnInsertOnly = new AntdUI.Button();
            btnCancel = new AntdUI.Button();
            lblQuestion = new Label();
            toolTip = new ToolTip(components);
            colNewDesc = new DataGridViewTextBoxColumn();
            colNewTotal = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            pnlLotInfo.SuspendLayout();
            pnlNewSection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNew).BeginInit();
            pnlModifySection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvModify).BeginInit();
            pnlActions.SuspendLayout();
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
            pnlHeader.Size = new Size(545, 40);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(580, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Confirmar guardado de plantas";
            // 
            // pnlLotInfo
            // 
            pnlLotInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLotInfo.Back = Color.FromArgb(247, 244, 252);
            pnlLotInfo.BorderColor = Color.FromArgb(201, 184, 225);
            pnlLotInfo.BorderWidth = 1F;
            pnlLotInfo.Controls.Add(lblLotName);
            pnlLotInfo.Controls.Add(lblLotCaption);
            pnlLotInfo.Location = new Point(12, 60);
            pnlLotInfo.Name = "pnlLotInfo";
            pnlLotInfo.Radius = 8;
            pnlLotInfo.Size = new Size(545, 36);
            pnlLotInfo.TabIndex = 1;
            // 
            // lblLotName
            // 
            lblLotName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblLotName.AutoEllipsis = true;
            lblLotName.BackColor = Color.Transparent;
            lblLotName.Font = new Font("Segoe UI", 9.5F);
            lblLotName.ForeColor = Color.FromArgb(30, 41, 59);
            lblLotName.Location = new Point(58, 8);
            lblLotName.Name = "lblLotName";
            lblLotName.Size = new Size(475, 20);
            lblLotName.TabIndex = 1;
            lblLotName.Text = "-";
            lblLotName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLotCaption
            // 
            lblLotCaption.BackColor = Color.Transparent;
            lblLotCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLotCaption.ForeColor = Color.FromArgb(90, 33, 128);
            lblLotCaption.Location = new Point(12, 8);
            lblLotCaption.Name = "lblLotCaption";
            lblLotCaption.Size = new Size(44, 20);
            lblLotCaption.TabIndex = 0;
            lblLotCaption.Text = "Lote:";
            lblLotCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlNewSection
            // 
            pnlNewSection.Back = Color.White;
            pnlNewSection.BorderColor = Color.FromArgb(134, 239, 172);
            pnlNewSection.BorderWidth = 1F;
            pnlNewSection.Controls.Add(dgvNew);
            pnlNewSection.Controls.Add(lblNewSurcosInfo);
            pnlNewSection.Controls.Add(lblNewHeader);
            pnlNewSection.Location = new Point(12, 104);
            pnlNewSection.Name = "pnlNewSection";
            pnlNewSection.Radius = 8;
            pnlNewSection.Size = new Size(190, 198);
            pnlNewSection.TabIndex = 2;
            // 
            // dgvNew
            // 
            dgvNew.AllowUserToAddRows = false;
            dgvNew.AllowUserToDeleteRows = false;
            dgvNew.AllowUserToResizeColumns = false;
            dgvNew.AllowUserToResizeRows = false;
            dgvNew.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNew.BackgroundColor = Color.White;
            dgvNew.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle21.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle21.BackColor = Color.FromArgb(240, 253, 244);
            dataGridViewCellStyle21.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dataGridViewCellStyle21.ForeColor = Color.FromArgb(22, 101, 52);
            dataGridViewCellStyle21.SelectionBackColor = Color.FromArgb(240, 253, 244);
            dataGridViewCellStyle21.SelectionForeColor = Color.FromArgb(22, 101, 52);
            dataGridViewCellStyle21.WrapMode = DataGridViewTriState.True;
            dgvNew.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle21;
            dgvNew.ColumnHeadersHeight = 28;
            dgvNew.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvNew.Columns.AddRange(new DataGridViewColumn[] { colNewDesc, colNewTotal });
            dataGridViewCellStyle24.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle24.BackColor = Color.White;
            dataGridViewCellStyle24.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle24.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle24.SelectionBackColor = Color.FromArgb(240, 253, 244);
            dataGridViewCellStyle24.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle24.WrapMode = DataGridViewTriState.False;
            dgvNew.DefaultCellStyle = dataGridViewCellStyle24;
            dgvNew.EnableHeadersVisualStyles = false;
            dgvNew.GridColor = Color.FromArgb(220, 232, 224);
            dgvNew.Location = new Point(12, 54);
            dgvNew.MultiSelect = false;
            dgvNew.Name = "dgvNew";
            dgvNew.ReadOnly = true;
            dgvNew.RowHeadersVisible = false;
            dgvNew.ScrollBars = ScrollBars.None;
            dgvNew.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNew.Size = new Size(166, 132);
            dgvNew.TabIndex = 2;
            dgvNew.TabStop = false;
            // 
            // lblNewSurcosInfo
            // 
            lblNewSurcosInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblNewSurcosInfo.AutoEllipsis = true;
            lblNewSurcosInfo.BackColor = Color.Transparent;
            lblNewSurcosInfo.Font = new Font("Segoe UI", 9F);
            lblNewSurcosInfo.ForeColor = Color.FromArgb(51, 65, 85);
            lblNewSurcosInfo.Location = new Point(12, 30);
            lblNewSurcosInfo.Name = "lblNewSurcosInfo";
            lblNewSurcosInfo.Size = new Size(166, 20);
            lblNewSurcosInfo.TabIndex = 1;
            lblNewSurcosInfo.Text = "Surcos: 0   |   Rangos: ()";
            lblNewSurcosInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNewHeader
            // 
            lblNewHeader.BackColor = Color.Transparent;
            lblNewHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNewHeader.ForeColor = Color.FromArgb(22, 101, 52);
            lblNewHeader.Location = new Point(12, 8);
            lblNewHeader.Name = "lblNewHeader";
            lblNewHeader.Size = new Size(166, 22);
            lblNewHeader.TabIndex = 0;
            lblNewHeader.Text = "Surcos nuevos a añadir";
            lblNewHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlModifySection
            // 
            pnlModifySection.Back = Color.White;
            pnlModifySection.BorderColor = Color.FromArgb(201, 184, 225);
            pnlModifySection.BorderWidth = 1F;
            pnlModifySection.Controls.Add(dgvModify);
            pnlModifySection.Controls.Add(lblModifySurcosInfo);
            pnlModifySection.Controls.Add(lblModifyHeader);
            pnlModifySection.Location = new Point(212, 104);
            pnlModifySection.Name = "pnlModifySection";
            pnlModifySection.Radius = 8;
            pnlModifySection.Size = new Size(344, 198);
            pnlModifySection.TabIndex = 3;
            // 
            // dgvModify
            // 
            dgvModify.AllowUserToAddRows = false;
            dgvModify.AllowUserToDeleteRows = false;
            dgvModify.AllowUserToResizeColumns = false;
            dgvModify.AllowUserToResizeRows = false;
            dgvModify.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvModify.BackgroundColor = Color.White;
            dgvModify.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle25.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle25.BackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle25.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dataGridViewCellStyle25.ForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle25.SelectionBackColor = Color.FromArgb(237, 228, 248);
            dataGridViewCellStyle25.SelectionForeColor = Color.FromArgb(48, 20, 78);
            dataGridViewCellStyle25.WrapMode = DataGridViewTriState.True;
            dgvModify.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle25;
            dgvModify.ColumnHeadersHeight = 28;
            dgvModify.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvModify.Columns.AddRange(new DataGridViewColumn[] { colModDesc, colModOld, colModNew, colModDiff });
            dataGridViewCellStyle30.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle30.BackColor = Color.White;
            dataGridViewCellStyle30.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle30.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle30.SelectionBackColor = Color.FromArgb(245, 240, 252);
            dataGridViewCellStyle30.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle30.WrapMode = DataGridViewTriState.False;
            dgvModify.DefaultCellStyle = dataGridViewCellStyle30;
            dgvModify.EnableHeadersVisualStyles = false;
            dgvModify.GridColor = Color.FromArgb(214, 218, 230);
            dgvModify.Location = new Point(12, 54);
            dgvModify.MultiSelect = false;
            dgvModify.Name = "dgvModify";
            dgvModify.ReadOnly = true;
            dgvModify.RowHeadersVisible = false;
            dgvModify.ScrollBars = ScrollBars.None;
            dgvModify.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvModify.Size = new Size(320, 132);
            dgvModify.TabIndex = 2;
            dgvModify.TabStop = false;
            // 
            // colModDesc
            // 
            dataGridViewCellStyle26.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle26.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle26.Padding = new Padding(8, 0, 0, 0);
            colModDesc.DefaultCellStyle = dataGridViewCellStyle26;
            colModDesc.FillWeight = 31F;
            colModDesc.HeaderText = "Descripción";
            colModDesc.Name = "colModDesc";
            colModDesc.ReadOnly = true;
            colModDesc.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colModOld
            // 
            dataGridViewCellStyle27.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle27.Padding = new Padding(0, 0, 10, 0);
            colModOld.DefaultCellStyle = dataGridViewCellStyle27;
            colModOld.FillWeight = 23F;
            colModOld.HeaderText = "Viejo";
            colModOld.Name = "colModOld";
            colModOld.ReadOnly = true;
            colModOld.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colModNew
            // 
            dataGridViewCellStyle28.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle28.Padding = new Padding(0, 0, 10, 0);
            colModNew.DefaultCellStyle = dataGridViewCellStyle28;
            colModNew.FillWeight = 23F;
            colModNew.HeaderText = "Nuevo";
            colModNew.Name = "colModNew";
            colModNew.ReadOnly = true;
            colModNew.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colModDiff
            // 
            dataGridViewCellStyle29.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle29.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle29.Padding = new Padding(0, 0, 10, 0);
            colModDiff.DefaultCellStyle = dataGridViewCellStyle29;
            colModDiff.FillWeight = 23F;
            colModDiff.HeaderText = "Diferencia";
            colModDiff.Name = "colModDiff";
            colModDiff.ReadOnly = true;
            colModDiff.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // lblModifySurcosInfo
            // 
            lblModifySurcosInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblModifySurcosInfo.AutoEllipsis = true;
            lblModifySurcosInfo.BackColor = Color.Transparent;
            lblModifySurcosInfo.Font = new Font("Segoe UI", 9F);
            lblModifySurcosInfo.ForeColor = Color.FromArgb(51, 65, 85);
            lblModifySurcosInfo.Location = new Point(12, 30);
            lblModifySurcosInfo.Name = "lblModifySurcosInfo";
            lblModifySurcosInfo.Size = new Size(320, 20);
            lblModifySurcosInfo.TabIndex = 1;
            lblModifySurcosInfo.Text = "Surcos: 0   |   Rangos: ()";
            lblModifySurcosInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblModifyHeader
            // 
            lblModifyHeader.BackColor = Color.Transparent;
            lblModifyHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblModifyHeader.ForeColor = Color.FromArgb(122, 44, 166);
            lblModifyHeader.Location = new Point(12, 8);
            lblModifyHeader.Name = "lblModifyHeader";
            lblModifyHeader.Size = new Size(320, 22);
            lblModifyHeader.TabIndex = 0;
            lblModifyHeader.Text = "Surcos existentes a modificar";
            lblModifyHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlActions
            // 
            pnlActions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlActions.BackColor = Color.Transparent;
            pnlActions.Controls.Add(btnConfirm);
            pnlActions.Controls.Add(btnInsertOnly);
            pnlActions.Controls.Add(btnCancel);
            pnlActions.Controls.Add(lblQuestion);
            pnlActions.Location = new Point(12, 308);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(545, 71);
            pnlActions.TabIndex = 4;
            // 
            // btnConfirm
            // 
            btnConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConfirm.BackActive = Color.FromArgb(98, 28, 138);
            btnConfirm.BackColor = Color.FromArgb(122, 44, 166);
            btnConfirm.BackHover = Color.FromArgb(140, 66, 186);
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(387, 31);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Radius = 8;
            btnConfirm.Size = new Size(160, 34);
            btnConfirm.TabIndex = 3;
            btnConfirm.Text = "Añadir y modificar";
            btnConfirm.Type = AntdUI.TTypeMini.Primary;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnInsertOnly
            // 
            btnInsertOnly.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnInsertOnly.BackActive = Color.FromArgb(225, 210, 245);
            btnInsertOnly.BackHover = Color.FromArgb(240, 230, 250);
            btnInsertOnly.BorderWidth = 1.5F;
            btnInsertOnly.Cursor = Cursors.Hand;
            btnInsertOnly.DefaultBack = Color.White;
            btnInsertOnly.DefaultBorderColor = Color.FromArgb(122, 44, 166);
            btnInsertOnly.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnInsertOnly.ForeColor = Color.FromArgb(122, 44, 166);
            btnInsertOnly.Location = new Point(227, 31);
            btnInsertOnly.Name = "btnInsertOnly";
            btnInsertOnly.Radius = 8;
            btnInsertOnly.Size = new Size(152, 34);
            btnInsertOnly.TabIndex = 2;
            btnInsertOnly.Text = "Solo añadir nuevos";
            btnInsertOnly.Click += btnInsertOnly_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.BackActive = Color.FromArgb(226, 232, 240);
            btnCancel.BackHover = Color.FromArgb(241, 245, 249);
            btnCancel.BorderWidth = 1.5F;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DefaultBack = Color.White;
            btnCancel.DefaultBorderColor = Color.FromArgb(148, 163, 184);
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.Location = new Point(127, 31);
            btnCancel.Name = "btnCancel";
            btnCancel.Radius = 8;
            btnCancel.Size = new Size(92, 34);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancelar";
            btnCancel.Click += btnCancel_Click;
            // 
            // lblQuestion
            // 
            lblQuestion.BackColor = Color.Transparent;
            lblQuestion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblQuestion.ForeColor = Color.FromArgb(51, 65, 85);
            lblQuestion.Location = new Point(2, 9);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(188, 22);
            lblQuestion.TabIndex = 0;
            lblQuestion.Text = "¿Confirmar guardado?";
            lblQuestion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // colNewDesc
            // 
            dataGridViewCellStyle22.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle22.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle22.Padding = new Padding(8, 0, 0, 0);
            colNewDesc.DefaultCellStyle = dataGridViewCellStyle22;
            colNewDesc.FillWeight = 59.39086F;
            colNewDesc.HeaderText = "Descripción";
            colNewDesc.Name = "colNewDesc";
            colNewDesc.ReadOnly = true;
            colNewDesc.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colNewTotal
            // 
            dataGridViewCellStyle23.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle23.Padding = new Padding(0, 0, 12, 0);
            colNewTotal.DefaultCellStyle = dataGridViewCellStyle23;
            colNewTotal.FillWeight = 40.60914F;
            colNewTotal.HeaderText = "Nuevo";
            colNewTotal.Name = "colNewTotal";
            colNewTotal.ReadOnly = true;
            colNewTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // FrmPlantsRowLotSaveConfirm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(569, 379);
            Controls.Add(pnlActions);
            Controls.Add(pnlModifySection);
            Controls.Add(pnlNewSection);
            Controls.Add(pnlLotInfo);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPlantsRowLotSaveConfirm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Confirmar guardado de plantas";
            Shown += FrmPlantsRowLotSaveConfirm_Shown;
            pnlHeader.ResumeLayout(false);
            pnlLotInfo.ResumeLayout(false);
            pnlNewSection.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNew).EndInit();
            pnlModifySection.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvModify).EndInit();
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel pnlHeader;
        private AntdUI.Label lblTitle;
        private AntdUI.Panel pnlLotInfo;
        private Label lblLotCaption;
        private Label lblLotName;
        private AntdUI.Panel pnlNewSection;
        private Label lblNewHeader;
        private Label lblNewSurcosInfo;
        private DataGridView dgvNew;
        private DataGridViewTextBoxColumn colNewDesc;
        private DataGridViewTextBoxColumn colNewTotal;
        private AntdUI.Panel pnlModifySection;
        private Label lblModifyHeader;
        private Label lblModifySurcosInfo;
        private DataGridView dgvModify;
        private DataGridViewTextBoxColumn colModDesc;
        private DataGridViewTextBoxColumn colModOld;
        private DataGridViewTextBoxColumn colModNew;
        private DataGridViewTextBoxColumn colModDiff;
        private Panel pnlActions;
        private Label lblQuestion;
        private AntdUI.Button btnCancel;
        private AntdUI.Button btnInsertOnly;
        private AntdUI.Button btnConfirm;
        private ToolTip toolTip;
    }
}
