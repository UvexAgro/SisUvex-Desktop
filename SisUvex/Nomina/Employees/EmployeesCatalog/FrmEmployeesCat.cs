using System.Media;
using SisUvex.Catalogos.Metods;
using SisUvex.Nomina.Asistencia_AS;
using System;
using System.Windows.Forms;

namespace SisUvex.Nomina.Employees.EmployeesCatalog
{
    public partial class FrmEmployeesCat : Form
    {
        internal ClsEmployees cls = null!;

        public FrmEmployeesCat()
        {
            AntdTheme.Apply();
            InitializeComponent();
            ApplyAntdLook();

            Load += FrmEmployeesCat_Load;
            btnSearch.Click += (_, _) => cls.ApplyCatalogFilter();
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
            cls ??= new();
            cls._frmCat ??= this;
            cls.BeginFormCat();
        }

        private void OpenFrmModifyFromCat()
        {
            if (dgvCatalog.SelectedRows.Count == 0)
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
            if (dgvCatalog.SelectedRows.Count == 0)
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
