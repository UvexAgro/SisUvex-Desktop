namespace SisUvex.Catalogos.Metods
{
    partial class FrmDgvTamañoColumnas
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
            pnlQuery = new Panel();
            lblQuery = new Label();
            btnQuery = new Button();
            rtbxQuery = new RichTextBox();
            pnlSizes = new Panel();
            lblSizes = new Label();
            flpColumns = new FlowLayoutPanel();
            pnlText = new Panel();
            lblTexto = new Label();
            btnText = new Button();
            rtbxText = new RichTextBox();
            dgvColumns = new DataGridView();
            pnlQuery.SuspendLayout();
            pnlSizes.SuspendLayout();
            pnlText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvColumns).BeginInit();
            SuspendLayout();
            // 
            // pnlQuery
            // 
            pnlQuery.Controls.Add(rtbxQuery);
            pnlQuery.Controls.Add(btnQuery);
            pnlQuery.Controls.Add(lblQuery);
            pnlQuery.Dock = DockStyle.Top;
            pnlQuery.Location = new Point(0, 0);
            pnlQuery.Name = "pnlQuery";
            pnlQuery.Padding = new Padding(8, 6, 8, 4);
            pnlQuery.Size = new Size(984, 92);
            pnlQuery.TabIndex = 0;
            // 
            // lblQuery
            // 
            lblQuery.AutoSize = true;
            lblQuery.Location = new Point(8, 6);
            lblQuery.Name = "lblQuery";
            lblQuery.Size = new Size(37, 15);
            lblQuery.TabIndex = 0;
            lblQuery.Text = "Query";
            // 
            // btnQuery
            // 
            btnQuery.Location = new Point(8, 26);
            btnQuery.Name = "btnQuery";
            btnQuery.Size = new Size(75, 52);
            btnQuery.TabIndex = 1;
            btnQuery.Text = "Cargar";
            btnQuery.UseVisualStyleBackColor = true;
            btnQuery.Click += btnQuery_Click;
            // 
            // rtbxQuery
            // 
            rtbxQuery.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rtbxQuery.Location = new Point(89, 26);
            rtbxQuery.Name = "rtbxQuery";
            rtbxQuery.Size = new Size(883, 52);
            rtbxQuery.TabIndex = 2;
            rtbxQuery.Text = "";
            // 
            // pnlSizes
            // 
            pnlSizes.Controls.Add(flpColumns);
            pnlSizes.Controls.Add(lblSizes);
            pnlSizes.Dock = DockStyle.Top;
            pnlSizes.Location = new Point(0, 92);
            pnlSizes.Name = "pnlSizes";
            pnlSizes.Padding = new Padding(8, 4, 8, 4);
            pnlSizes.Size = new Size(984, 110);
            pnlSizes.TabIndex = 1;
            // 
            // lblSizes
            // 
            lblSizes.AutoSize = true;
            lblSizes.Location = new Point(8, 4);
            lblSizes.Name = "lblSizes";
            lblSizes.Size = new Size(99, 15);
            lblSizes.TabIndex = 0;
            lblSizes.Text = "Columna/Tamaño";
            // 
            // flpColumns
            // 
            flpColumns.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpColumns.AutoScroll = true;
            flpColumns.FlowDirection = FlowDirection.LeftToRight;
            flpColumns.Location = new Point(8, 22);
            flpColumns.Name = "flpColumns";
            flpColumns.Size = new Size(968, 80);
            flpColumns.TabIndex = 1;
            flpColumns.WrapContents = true;
            // 
            // pnlText
            // 
            pnlText.Controls.Add(rtbxText);
            pnlText.Controls.Add(btnText);
            pnlText.Controls.Add(lblTexto);
            pnlText.Dock = DockStyle.Top;
            pnlText.Location = new Point(0, 202);
            pnlText.Name = "pnlText";
            pnlText.Padding = new Padding(8, 4, 8, 4);
            pnlText.Size = new Size(984, 78);
            pnlText.TabIndex = 2;
            // 
            // lblTexto
            // 
            lblTexto.AutoSize = true;
            lblTexto.Location = new Point(8, 4);
            lblTexto.Name = "lblTexto";
            lblTexto.Size = new Size(34, 15);
            lblTexto.TabIndex = 0;
            lblTexto.Text = "Texto";
            // 
            // btnText
            // 
            btnText.Location = new Point(8, 22);
            btnText.Name = "btnText";
            btnText.Size = new Size(75, 46);
            btnText.TabIndex = 1;
            btnText.Text = "Cargar";
            btnText.UseVisualStyleBackColor = true;
            btnText.Click += btnText_Click;
            // 
            // rtbxText
            // 
            rtbxText.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rtbxText.Location = new Point(89, 22);
            rtbxText.Name = "rtbxText";
            rtbxText.ReadOnly = true;
            rtbxText.Size = new Size(883, 46);
            rtbxText.TabIndex = 2;
            rtbxText.Text = "";
            // 
            // dgvColumns
            // 
            dgvColumns.AllowUserToAddRows = false;
            dgvColumns.AllowUserToDeleteRows = false;
            dgvColumns.AllowUserToOrderColumns = false;
            dgvColumns.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvColumns.Dock = DockStyle.Fill;
            dgvColumns.Location = new Point(0, 280);
            dgvColumns.Name = "dgvColumns";
            dgvColumns.ReadOnly = true;
            dgvColumns.RowHeadersVisible = false;
            dgvColumns.Size = new Size(984, 281);
            dgvColumns.TabIndex = 3;
            // 
            // FrmDgvTamañoColumnas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 561);
            Controls.Add(dgvColumns);
            Controls.Add(pnlText);
            Controls.Add(pnlSizes);
            Controls.Add(pnlQuery);
            MinimumSize = new Size(640, 420);
            Name = "FrmDgvTamañoColumnas";
            Text = "FrmDgvTamañoColumnas";
            pnlQuery.ResumeLayout(false);
            pnlQuery.PerformLayout();
            pnlSizes.ResumeLayout(false);
            pnlSizes.PerformLayout();
            pnlText.ResumeLayout(false);
            pnlText.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvColumns).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlQuery;
        private Label lblQuery;
        private Button btnQuery;
        private RichTextBox rtbxQuery;
        private Panel pnlSizes;
        private Label lblSizes;
        private FlowLayoutPanel flpColumns;
        private Panel pnlText;
        private Label lblTexto;
        private Button btnText;
        private RichTextBox rtbxText;
        private DataGridView dgvColumns;
    }
}
