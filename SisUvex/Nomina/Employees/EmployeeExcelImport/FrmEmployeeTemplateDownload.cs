using SisUvex.Nomina.Asistencia_AS;

namespace SisUvex.Nomina.Employees.EmployeeExcelImport
{
    public partial class FrmEmployeeTemplateDownload : Form
    {
        private readonly ClsEmployeeExcelImport cls;
        private readonly List<(EmployeeExcelColumn Column, AntdUI.Checkbox Check)> _checks = [];
        private readonly List<(HashSet<EmployeeExcelColumn> Columns, AntdUI.Checkbox Check)> _groups = [];
        private bool _updating;

        internal FrmEmployeeTemplateDownload(ClsEmployeeExcelImport cls)
        {
            AntdTheme.Apply();
            InitializeComponent();
            this.cls = cls;

            Load += (_, _) => BuildChecks();
            chbSelectAll.CheckedChanged += (_, _) =>
            {
                if (!_updating)
                    SelectColumns(_ => chbSelectAll.Checked);
            };
            btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
            btnDownload.Click += (_, _) =>
            {
                if (cls.DownloadTemplate(this, SelectedColumns, chbIdSheets.Checked))
                    DialogResult = DialogResult.OK;
            };
        }

        internal List<EmployeeExcelColumn> SelectedColumns
            => _checks.Where(c => c.Check.Checked).Select(c => c.Column).ToList();

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void BuildChecks()
        {
            Font font = new("Segoe UI", 10F);
            int width = flpColumns.ClientSize.Width / 3;
            int height = flpColumns.ClientSize.Height / 9;

            flpColumns.SuspendLayout();
            foreach (EmployeeExcelColumn column in cls.Columns)
            {
                AntdUI.Checkbox check = CreateCheck(column.Required ? $"{column.Header} (obligatoria)" : column.Header, font);
                check.Size = new Size(width, height);
                check.Margin = Padding.Empty;
                check.Checked = true;
                check.Enabled = !column.Required;
                check.CheckedChanged += (_, _) => { if (!_updating) RefreshState(); };
                _checks.Add((column, check));
                flpColumns.Controls.Add(check);
            }
            flpColumns.ResumeLayout();

            foreach (EmployeeColumnGroup group in ClsEmployeeExcelImport.GetColumnGroups())
            {
                HashSet<string> names = group.Columns.Select(ClsEmployeeExcelImport.NormalizeHeader).ToHashSet();
                HashSet<EmployeeExcelColumn> members = cls.Columns
                    .Where(c => names.Contains(ClsEmployeeExcelImport.NormalizeHeader(c.DbColumn))
                             || names.Contains(ClsEmployeeExcelImport.NormalizeHeader(c.Header)))
                    .ToHashSet();

                AntdUI.Checkbox check = CreateCheck(group.Name, chbSelectAll.Font);
                check.Margin = chbSelectAll.Margin;
                check.Size = new Size(TextRenderer.MeasureText(group.Name, check.Font).Width + LogicalToDeviceUnits(40), chbSelectAll.Height);
                check.CheckedChanged += (_, _) =>
                {
                    if (_updating) return;
                    // Marcar un grupo deja solo sus columnas; desmarcarlo quita esas columnas.
                    if (check.Checked)
                        SelectColumns(members.Contains);
                    else
                        SelectColumns(c => !members.Contains(c) && IsSelected(c));
                };
                _groups.Add((members, check));
                flpGroups.Controls.Add(check);
            }

            RefreshState();
        }

        private static AntdUI.Checkbox CreateCheck(string text, Font font) => new()
        {
            Text = text,
            Font = font,
            Fill = AntdTheme.Primary,
            ForeColor = AntdTheme.TextStrong,
            BackColor = Color.Transparent,
        };

        private bool IsSelected(EmployeeExcelColumn column)
            => _checks.Any(c => c.Column == column && c.Check.Checked);

        private void SelectColumns(Func<EmployeeExcelColumn, bool> select)
        {
            _updating = true;
            try
            {
                foreach (var (column, check) in _checks)
                    check.Checked = column.Required || select(column);
            }
            finally
            {
                _updating = false;
            }
            RefreshState();
        }

        private void RefreshState()
        {
            _updating = true;
            try
            {
                chbSelectAll.Checked = _checks.All(c => c.Check.Checked);
                foreach (var (members, check) in _groups)
                    check.Checked = _checks.All(c => c.Check.Checked == (c.Column.Required || members.Contains(c.Column)));
            }
            finally
            {
                _updating = false;
            }

            int selected = _checks.Count(c => c.Check.Checked);
            lblSelected.Text = $"{selected} de {_checks.Count} columnas seleccionadas";
            btnDownload.Enabled = selected > 0;
        }
    }
}
