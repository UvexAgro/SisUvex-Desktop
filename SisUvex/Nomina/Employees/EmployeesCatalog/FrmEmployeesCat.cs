using System.Media;
using SisUvex.Catalogos.Metods;
using SisUvex.Catalogos.Metods.Forms.MessageBoxAntUI;
using SisUvex.Nomina.Asistencia_AS;
using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SisUvex.Nomina.Employees.EmployeesCatalog
{
    public partial class FrmEmployeesCat : Form
    {
        internal ClsEmployees cls = null!;
        private bool initialLoadDone;
        private bool catalogRowsRequested;
        private AntdUI.Spin? gridSpin;

        public FrmEmployeesCat()
        {
            AntdTheme.Apply();
            InitializeComponent();
            DoubleBuffered = true;
            ApplyAntdLook();

            Load += FrmEmployeesCat_Load;
            btnSearch.Click += (_, _) => cls.ApplyCatalogFilter();
            txbSearch.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter)
                    return;

                e.SuppressKeyPress = true;
                e.Handled = true;
                cls.ApplyCatalogFilter();
            };
            btnClearFilters.Click += (_, _) => cls.ClearFilters();
            btnAdd.Click += (_, _) =>
            {
                cls.OpenFrmAdd();
                if (cls.IsAddUpdate)
                    cls.AddNewRowByIdInDGVCatalog();
            };
            btnModify.Click += (_, _) => OpenFrmModifyFromCat();
            btnRemove.Click += (_, _) => ChangeActive("0");
            btnRecover.Click += (_, _) => ChangeActive("1");
            chbRemoved.CheckedChanged += (_, _) => cls.ApplyCatalogFilter();
            btnExcel.Click += (_, _) => cls.BtnExcel();
            dgvCatalog.CellMouseDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                    OpenFrmModifyFromCat();
            };
        }

        private void FrmEmployeesCat_Load(object? sender, EventArgs e)
        {
            PrepareCatalog();
        }

        /// <summary>
        /// Carga los filtros antes de mostrar el catálogo. El listado se consulta después, porque son muchos registros.
        /// </summary>
        private void PrepareCatalog()
        {
            if (initialLoadDone)
                return;

            initialLoadDone = true;
            cls ??= new();
            cls._frmCat ??= this;

            SuspendLayout();
            try
            {
                cls.BeginFormCat();
                ShowCatalogLoading(true);
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        private void StartCatalogRowsLoad()
        {
            if (catalogRowsRequested || IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke(async () => await LoadCatalogRowsAsync());
        }

        private async Task LoadCatalogRowsAsync()
        {
            if (catalogRowsRequested)
                return;

            catalogRowsRequested = true;
            ShowCatalogLoading(true);
            try
            {
                DataTable table = await Task.Run(() => cls.QueryCatalogTable());
                if (IsDisposed)
                    return;

                cls.BindCatalogTable(table);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBoxAntUI.Show(ex.Message, "Padrón de empleados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                    ShowCatalogLoading(false);
            }
        }

        private void ShowCatalogLoading(bool show)
        {
            EnsureGridSpin();
            gridSpin!.Visible = show;
            if (show)
                gridSpin.BringToFront();

            dgvCatalog.Visible = !show;
            btnSearch.Loading = show;
            btnAdd.Enabled = !show;
            btnModify.Enabled = !show;
            btnRemove.Enabled = !show;
            btnRecover.Enabled = !show;
            btnExcel.Enabled = !show;
        }

        private void EnsureGridSpin()
        {
            if (gridSpin != null)
                return;

            gridSpin = new AntdUI.Spin
            {
                Name = "spinCatalog",
                Dock = DockStyle.Fill,
                Text = "Cargando empleados...",
                BackColor = Color.White,
                ForeColor = AntdTheme.Primary,
                Font = new Font("Segoe UI", 10F),
                Visible = false
            };
            pnlGrid.Controls.Add(gridSpin);
        }

        protected override void SetVisibleCore(bool value)
        {
            if (value && !initialLoadDone)
            {
                if (!IsHandleCreated)
                    CreateHandle();
                PrepareCatalog();
            }

            base.SetVisibleCore(value);

            if (value)
                StartCatalogRowsLoad();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        private void OpenFrmModifyFromCat()
        {
            if (!cls.CatalogReady || dgvCatalog.SelectedRows.Count == 0)
            {
                SystemSounds.Exclamation.Play();
                return;
            }

            cls.OpenFrmModify(dgvCatalog.SelectedRows[0].Cells[ClsObject.Column.id].Value?.ToString());
            if (cls.IsModifyUpdate)
                cls.ModifyRowByIdInDGVCatalog();
        }

        private void ChangeActive(string activeValue)
        {
            if (!cls.CatalogReady || dgvCatalog.SelectedRows.Count == 0)
            {
                SystemSounds.Exclamation.Play();
                return;
            }

            string? id = dgvCatalog.SelectedRows[0].Cells[ClsObject.Column.id].Value?.ToString();
            if (!string.IsNullOrEmpty(id))
                cls.BtnActiveProcedure(id, activeValue);
        }

        private void ApplyAntdLook()
        {
            AntdInputHost.Bind(pnlSearchInput, txbSearch);

            toolTip.SetToolTip(txbSearch, "Buscar por código, nombre, apellidos, CURP, RFC o N.° IMSS");
            toolTip.SetToolTip(btnSearch, "Aplicar filtros y consultar empleados");
            toolTip.SetToolTip(btnClearFilters, "Restablecer todos los filtros");
            toolTip.SetToolTip(btnAdd, "Registrar un nuevo empleado");
            toolTip.SetToolTip(btnModify, "Modificar el empleado seleccionado");
            toolTip.SetToolTip(btnRemove, "Dar de baja al empleado seleccionado");
            toolTip.SetToolTip(btnRecover, "Recuperar al empleado seleccionado");
            toolTip.SetToolTip(chbRemoved, "Mostrar u ocultar empleados inactivos / eliminados");
            toolTip.SetToolTip(btnExcel, "Exportar listado a Excel");
        }

        /// <summary>Evita que los scrolls "salten" solos al enfocar un control (solo se mueven con el usuario).</summary>
        protected override System.Drawing.Point ScrollToControl(Control activeControl)
            => DisplayRectangle.Location;
    }
}
