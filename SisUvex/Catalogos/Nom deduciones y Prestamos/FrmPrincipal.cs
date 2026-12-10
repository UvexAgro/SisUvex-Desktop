using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SisUvex.Catalogos.Nom_deduciones_y_Prestamos
{
	public partial class FrmPrincipal : Form
	{
		public FrmPrincipal()
		{
			InitializeComponent();
			tabDeducciones.DrawMode = TabDrawMode.OwnerDrawFixed;
			tabDeducciones.SizeMode = TabSizeMode.Fixed;
			tabDeducciones.ItemSize = new Size(145, 42);
			tabDeducciones.Font = new Font("Segoe UI", 10, FontStyle.Bold);

			tabDeducciones.DrawItem += tabDeducciones_DrawItem;
			ConfigurarImagenesTabs();
		}

		private void FrmPrincipal_Load(object sender, EventArgs e)
		{

		}

		private void tabDeducciones_DrawItem(object sender, DrawItemEventArgs e)
		{
			TabPage pagina = tabDeducciones.TabPages[e.Index];

			bool seleccionado = e.Index == tabDeducciones.SelectedIndex;

			// Colores SisUvex
			Color azul = Color.FromArgb(31, 95, 145);
			Color azulClaro = Color.FromArgb(232, 240, 246);

			Color fondo = seleccionado ? azul : azulClaro;
			Color colorTexto = seleccionado ? Color.White : azul;

			// Dibujar fondo
			using (SolidBrush brush = new SolidBrush(fondo))
			{
				e.Graphics.FillRectangle(brush, e.Bounds);
			}

			// Configuración del icono
			int iconSize = 34;
			int iconX = e.Bounds.X + 10;
			int iconY = e.Bounds.Y + (e.Bounds.Height - iconSize) / 2;

			// Dibujar icono
			if (!string.IsNullOrEmpty(pagina.ImageKey) &&
				imgTabs.Images.ContainsKey(pagina.ImageKey))
			{
				Image imagen = imgTabs.Images[pagina.ImageKey];

				e.Graphics.DrawImage(
					imagen,
					new Rectangle(iconX, iconY, iconSize, iconSize)
				);
			}

			// Dibujar texto
			Rectangle rectTexto = new Rectangle(
				iconX + iconSize + 5,
				e.Bounds.Y,
				e.Bounds.Width - iconSize - 22,
				e.Bounds.Height
			);

			using (Font fuente = new Font("Segoe UI", 10, FontStyle.Bold))
			{
				TextRenderer.DrawText(
					e.Graphics,
					pagina.Text,
					fuente,
					rectTexto,
					colorTexto,
					TextFormatFlags.HorizontalCenter |
					TextFormatFlags.VerticalCenter |
					TextFormatFlags.SingleLine
				);
			}

			// Borde de la pestaña seleccionada
			if (seleccionado)
			{
				using (Pen pen = new Pen(Color.FromArgb(15, 70, 110), 2))
				{
					e.Graphics.DrawRectangle(
						pen,
						e.Bounds.X,
						e.Bounds.Y,
						e.Bounds.Width - 1,
						e.Bounds.Height - 1
					);
				}
			}
		}

		private void ConfigurarImagenesTabs()
		{
			imgTabs = new ImageList();

			imgTabs.ImageSize = new Size(40, 40);
			imgTabs.ColorDepth = ColorDepth.Depth32Bit;
			imgTabs.TransparentColor = Color.Transparent;

			// Cargar imágenes desde Resources.resx
			imgTabs.Images.Add(
				"prestamo-seguro",
				(Image)Properties.Resources.ResourceManager
					.GetObject("Prestamo4")
			);

			imgTabs.Images.Add(
				"continuas-cuenta",
				(Image)Properties.Resources.ResourceManager
					.GetObject("continuas")
			);

			imgTabs.Images.Add(
				"unicas-dinero",
				(Image)Properties.Resources.ResourceManager
					.GetObject("Unicas")
			);

			// Asignar imágenes
			tabDeducciones.ImageList = imgTabs;

			tabPage1.ImageKey = "prestamo-seguro";
			tabPage2.ImageKey = "continuas-cuenta";
			tabPage3.ImageKey = "unicas-dinero";
		}


	}
}
