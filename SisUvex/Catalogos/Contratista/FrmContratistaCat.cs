
using SisUvex.Catalogos.Metods.DataGridViews;

namespace SisUvex.Catalogos.Contratista
{
    public partial class FrmContratistaCat : Form
    {
        ClsContratista cls = new ClsContratista();
        bool _dgvStatus = true; //Verdadero vista de activos, Falso de activos e inactivos
        public FrmContratistaCat()
        {
            InitializeComponent();

            _dgvStatus = true;

        }

        private void CatalogoActualizarHijo(object sender, FrmContratistaAñadir.UpdateEventArgs args)
        {
            CargarCatalogo();
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            FrmContratistaAñadir frmAñadir = new FrmContratistaAñadir(this);
            frmAñadir.lblTitulo.Text = "Añadir contratista";
            frmAñadir.añadirModificar = true;
            frmAñadir.Text = "Añadir contratista";
            frmAñadir.cboActivo.SelectedIndex = 1;
            frmAñadir.txbId.Text = cls.SiguienteContratista();
            frmAñadir.UpdateEventHandler += CatalogoActualizarHijo;
            frmAñadir.ShowDialog();

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            CatalogoModificar();
        }
        private void dgvCatalogo_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            CatalogoModificar();
        }
        private void btnEliminados_Click(object sender, EventArgs e)
        {
            _dgvStatus = false;
            CargarCatalogo();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCatalogo.Rows.Count > 0)
            {
                cls.EliminarContratista(dgvCatalogo.SelectedRows[0].Cells[1].Value.ToString());

                CargarCatalogo();
            }
        }

        private void btnRecuperar_Click(object sender, EventArgs e)
        {
            if (dgvCatalogo.Rows.Count > 0)
            {
                cls.RecuperarContratista(dgvCatalogo.SelectedRows[0].Cells[1].Value.ToString());

                CargarCatalogo();
            }
        }

        public void FrmContratistaCat_Load(object sender, EventArgs e)
        {
            CargarCatalogo();
        }

        private void CargarCatalogo()
        {
            ClsGridLayoutDgv.SetDataSource(dgvCatalogo, cls.CatalogoActualizar(_dgvStatus), "catalogo.contractor",
                () => ClsDGVCatalog.DgvApplyCellFormattingEvent(dgvCatalogo));
        }

        private void CatalogoModificar()
        {
            if (dgvCatalogo.Rows.Count > 0)
            {
                FrmContratistaAñadir frmAñadir = new FrmContratistaAñadir(this);
                frmAñadir.lblTitulo.Text = "Modificar contratista";
                frmAñadir.cboActivo.SelectedIndex = Int32.Parse(dgvCatalogo.SelectedRows[0].Cells[0].Value.ToString());
                frmAñadir.txbId.Text = dgvCatalogo.SelectedRows[0].Cells[1].Value.ToString();
                frmAñadir.txbNombre.Text = dgvCatalogo.SelectedRows[0].Cells[2].Value.ToString();
                frmAñadir.añadirModificar = false;
                frmAñadir.Text = "Modificar contratista";
                frmAñadir.UpdateEventHandler += CatalogoActualizarHijo;

                frmAñadir.ShowDialog();
            }
        }


    }
}