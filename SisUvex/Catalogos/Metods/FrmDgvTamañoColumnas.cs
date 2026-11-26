using System.Data;
using SisUvex.Catalogos.Metods.Querys;

namespace SisUvex.Catalogos.Metods
{
    public partial class FrmDgvTamañoColumnas : Form
    {
        bool syncingWidth;
        readonly Dictionary<string, NumericUpDown> widthEditors = new();

        public FrmDgvTamañoColumnas()
        {
            InitializeComponent();
            dgvColumns.ColumnWidthChanged += dgvColumns_ColumnWidthChanged;
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            string query = rtbxQuery.Text.Trim();
            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Escribe una consulta para cargar el grid.", "Columnas");
                return;
            }

            UseWaitCursor = true;
            try
            {
                DataTable table = ClsQuerysDB.GetDataTable(query);
                dgvColumns.DataSource = table;
                FitColumnsToCellText();
                BuildColumnWidthEditors();
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        /// <summary>Ajusta cada columna al texto de sus celdas y deja el ancho fijo para poder editarlo.</summary>
        void FitColumnsToCellText()
        {
            dgvColumns.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            foreach (DataGridViewColumn column in dgvColumns.Columns)
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            dgvColumns.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            foreach (DataGridViewColumn column in dgvColumns.Columns)
            {
                int width = Math.Max(column.Width, column.MinimumWidth);
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                column.Width = width;
            }
        }

        void BuildColumnWidthEditors()
        {
            flpColumns.SuspendLayout();
            while (flpColumns.Controls.Count > 0)
            {
                Control child = flpColumns.Controls[0];
                flpColumns.Controls.RemoveAt(0);
                child.Dispose();
            }
            widthEditors.Clear();

            foreach (DataGridViewColumn column in dgvColumns.Columns.Cast<DataGridViewColumn>().OrderBy(c => c.DisplayIndex))
            {
                string caption = string.IsNullOrWhiteSpace(column.HeaderText) ? column.Name : column.HeaderText;

                FlowLayoutPanel pair = new()
                {
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    WrapContents = false,
                    FlowDirection = FlowDirection.LeftToRight,
                    Margin = new Padding(0, 2, 16, 2)
                };

                Label label = new()
                {
                    AutoSize = true,
                    Text = caption,
                    Margin = new Padding(0, 6, 4, 0)
                };

                NumericUpDown width = new()
                {
                    Width = 64,
                    Minimum = 20,
                    Maximum = 4000,
                    Increment = 1,
                    Value = Math.Min(4000, Math.Max(20, column.Width)),
                    Tag = column.Name,
                    Margin = new Padding(0, 2, 0, 0)
                };
                width.ValueChanged += widthEditor_ValueChanged;

                pair.Controls.Add(label);
                pair.Controls.Add(width);
                flpColumns.Controls.Add(pair);
                widthEditors[column.Name] = width;
            }

            flpColumns.ResumeLayout();
        }

        void widthEditor_ValueChanged(object? sender, EventArgs e)
        {
            if (syncingWidth || sender is not NumericUpDown width || width.Tag is not string columnName)
                return;
            if (!dgvColumns.Columns.Contains(columnName))
                return;

            syncingWidth = true;
            dgvColumns.Columns[columnName].Width = (int)width.Value;
            syncingWidth = false;
        }

        void dgvColumns_ColumnWidthChanged(object? sender, DataGridViewColumnEventArgs e)
        {
            if (syncingWidth || e.Column == null)
                return;
            if (!widthEditors.TryGetValue(e.Column.Name, out NumericUpDown? width))
                return;

            decimal value = e.Column.Width;
            if (value < width.Minimum)
                value = width.Minimum;
            if (value > width.Maximum)
                width.Maximum = value;

            syncingWidth = true;
            width.Value = value;
            syncingWidth = false;
        }

        void btnText_Click(object sender, EventArgs e)
        {
            if (dgvColumns.Columns.Count == 0)
            {
                rtbxText.Text = string.Empty;
                return;
            }

            rtbxText.Text = string.Join(", ",
                dgvColumns.Columns.Cast<DataGridViewColumn>()
                    .OrderBy(c => c.DisplayIndex)
                    .Select(c =>
                    {
                        string caption = string.IsNullOrWhiteSpace(c.HeaderText) ? c.Name : c.HeaderText;
                        return $"{caption} = {c.Width}";
                    }));
        }
    }
}
