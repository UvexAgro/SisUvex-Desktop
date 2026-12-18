using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NPOI.SS.Formula.Functions;

namespace SisUvex.Catalogos.Nom_deduciones_y_Prestamos
{
	public partial class FrmPrincipal : Form
	{
		internal ClsPrincipal cls;
		internal ClsDeduccionyPrestamo clsDP;
		internal ClsContinuas clsC;
		public FrmPrincipal()
		{
			InitializeComponent();
			tabDeducciones.BackColor = Color.FromArgb(255, 255, 255);

			foreach (TabPage pagina in tabDeducciones.TabPages)
			{
				pagina.BackColor = Color.White;
				pagina.Padding = new Padding(3);
			}

			cls ??= new();
			cls.frm = this;

			clsDP ??= new();
			clsDP.frm = this;

			clsC ??= new();
			clsC.frm = this;

			tabDeducciones.SizeMode = TabSizeMode.Fixed;
			tabDeducciones.ItemSize = new Size(195, 65);
			tabDeducciones.Multiline = false;
			tabDeducciones.DrawMode = TabDrawMode.OwnerDrawFixed;

			tabDeducciones.DrawItem += tabDeducciones_DrawItem;

			tabDeducciones.SelectedIndexChanged += (s, e) =>
			{
				tabDeducciones.Invalidate();
			};

			ConfigurarImagenesTabs();

		}

		private void FrmPrincipal_Load(object sender, EventArgs e)
		{
			cls.CargarPeriodos();
			cls.CargarLugarPago(cboLugarPago);
			cls.CargarCBOTiposDeduccion(cboTipoDeduccion);
			clsDP.BeginFormCat();
		}

		private void tabDeducciones_DrawItem(object sender, DrawItemEventArgs e)
		{
			TabPage pagina = tabDeducciones.TabPages[e.Index];

			bool seleccionado = e.Index == tabDeducciones.SelectedIndex;

			e.Graphics.SmoothingMode =
				System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

			e.Graphics.TextRenderingHint =
				System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

			// Colores corporativos
			Color azulPrincipal = Color.FromArgb(35, 103, 149);
			Color fondoNormal = Color.FromArgb(245, 248, 251);
			Color bordeNormal = Color.FromArgb(220, 229, 236);
			Color textoNormal = Color.FromArgb(55, 85, 110);

			Color fondo = seleccionado ? azulPrincipal : fondoNormal;
			Color texto = seleccionado ? Color.White : textoNormal;

			// Espaciado entre pestañas
			Rectangle rect = new Rectangle(
				e.Bounds.X + 3,
				e.Bounds.Y + 3,
				e.Bounds.Width - 6,
				e.Bounds.Height - 6
			);

			// Fondo redondeado
			using (var path = CrearRectanguloRedondeado(rect, 9))
			using (var brush = new SolidBrush(fondo))
			{
				e.Graphics.FillPath(brush, path);

				if (!seleccionado)
				{
					using (Pen pen = new Pen(bordeNormal, 1))
					{
						e.Graphics.DrawPath(pen, path);
					}
				}
			}

			// Icono
			int iconSize = 32;

			int iconX = rect.X + 13;
			int iconY = rect.Y + (rect.Height - iconSize) / 2;

			if (!string.IsNullOrEmpty(pagina.ImageKey) &&
				imgTabs.Images.ContainsKey(pagina.ImageKey))
			{
				Image imagen = imgTabs.Images[pagina.ImageKey];

				e.Graphics.DrawImage(
					imagen,
					new Rectangle(iconX, iconY, iconSize, iconSize)
				);
			}

			// Texto
			Rectangle rectTexto = new Rectangle(
				iconX + iconSize + 9,
				rect.Y,
				rect.Width - iconSize - 28,
				rect.Height
			);

			using (Font fuente = new Font(
				"Tahoma",
				11F,
				FontStyle.Bold))
			{
				TextRenderer.DrawText(
					e.Graphics,
					pagina.Text,
					fuente,
					rectTexto,
					texto,
					TextFormatFlags.HorizontalCenter |
					TextFormatFlags.VerticalCenter |
					TextFormatFlags.SingleLine |
					TextFormatFlags.EndEllipsis
				);
			}
		}
		private System.Drawing.Drawing2D.GraphicsPath
	CrearRectanguloRedondeado(Rectangle rect, int radio)
		{
			var path = new System.Drawing.Drawing2D.GraphicsPath();

			int diametro = radio * 2;

			path.AddArc(rect.X, rect.Y, diametro, diametro, 180, 90);

			path.AddArc(
				rect.Right - diametro,
				rect.Y,
				diametro,
				diametro,
				270,
				90
			);

			path.AddArc(
				rect.Right - diametro,
				rect.Bottom - diametro,
				diametro,
				diametro,
				0,
				90
			);

			path.AddArc(
				rect.X,
				rect.Bottom - diametro,
				diametro,
				diametro,
				90,
				90
			);

			path.CloseFigure();

			return path;
		}
		private void ConfigurarImagenesTabs()
		{
			imgTabs = new ImageList();

			imgTabs.ImageSize = new Size(40, 40);
			imgTabs.ColorDepth = ColorDepth.Depth32Bit;
			imgTabs.TransparentColor = Color.Transparent;

			// Cargar imágenes
			imgTabs.Images.Add(
				"prestamo-seguro",
				(Image)Properties.Resources.ResourceManager.GetObject("Prestamo4")
			);

			imgTabs.Images.Add(
				"continuas-cuenta",
				(Image)Properties.Resources.ResourceManager.GetObject("continuas")
			);

			imgTabs.Images.Add(
				"unicas-dinero",
				(Image)Properties.Resources.ResourceManager.GetObject("Unicas")
			);

			// NUEVA IMAGEN: HISTORIAL
			imgTabs.Images.Add(
				"historial1",
				(Image)Properties.Resources.ResourceManager.GetObject("historial1")
			);

			// Asignar imágenes
			tabDeducciones.ImageList = imgTabs;

			tabPage1.ImageKey = "prestamo-seguro";
			tabPage2.ImageKey = "continuas-cuenta";
			tabPage3.ImageKey = "unicas-dinero";
			tabPage4.ImageKey = "historial1";
		}

		public void cboPeriodo_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cboPeriodo.SelectedValue == null || cboPeriodo.SelectedValue is DataRowView)
				return;

			cls.CargarSemanas();
		}

		private void btnAgregar_Click(object sender, EventArgs e)
		{
			clsDP.OpenFrmPrestamo();
		}

		private void btnRegistroAbono_Click(object sender, EventArgs e)
		{
			clsDP.AbrirFormularioAbono();
		}

		private void btnAgregarContinuas_Click(object sender, EventArgs e)
		{
			clsC.OpenFrmDeduccionContinua();
		}

		private void btnModificarDeduccion_Click(object sender, EventArgs e)
		{
			if (dgvDeduccionesContinuas.CurrentRow == null)
			{
				MessageBox.Show("Seleccione una deducción continua.");
				return;
			}

			string id = dgvDeduccionesContinuas.CurrentRow.Cells["id_deduction"].Value.ToString();

			clsC.OpenFrmModifyDeduccionContinua(id);
		}

		private void btnRegistroDescuento_Click(object sender, EventArgs e)
		{
			FrmRegistroContinuo frm = new FrmRegistroContinuo();
			frm.ShowDialog();
		}

		private void btnModificar_Click(object sender, EventArgs e)
		{
			if (dgvPrestamos.CurrentRow == null)
			{
				MessageBox.Show(
					"Selecciona un préstamo para modificar.",
					"Aviso",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}

			string id = dgvPrestamos.CurrentRow
				.Cells["Código"].Value?.ToString();

			if (string.IsNullOrWhiteSpace(id))
				return;

			clsDP.OpenFrmModifyPrestamo(id);

			if (clsDP.IsModifyUpdate)
			{
				clsDP.RefreshGrid();
			}
		}
	}
}
