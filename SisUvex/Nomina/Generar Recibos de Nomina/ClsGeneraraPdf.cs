using System;
using System.Data;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

using iText.IO.Font.Constants;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace SisUvex.Nomina.Generar_Recibos_de_Nomina
{
	public class ClsGeneraraPdf
	{
		public FrmRecibos frm;
		public ClsRecibos cls = new ClsRecibos();
		DeviceRgb grisPagoNeto = new DeviceRgb(190, 190, 190);


		public void GenerarPDF()
		{
			try
			{
				var filas = frm.dgvRecibo.Rows
					.Cast<DataGridViewRow>()
					.Where(f =>
						!f.IsNewRow &&
						f.Cells["Codigo"].Value != null &&
						!string.IsNullOrWhiteSpace(
							f.Cells["Codigo"].Value.ToString()))
					.OrderBy(f =>
						f.Cells["CodigoLugarPago"].Value?.ToString().Trim())
					.ThenBy(f =>
						f.Cells["NombreCompleto"].Value?.ToString().Trim())
					.ToList();

				if (filas.Count == 0)
				{
					MessageBox.Show(
						"No hay recibos para generar.",
						"Recibos",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning);
					return;
				}

				if (!frm.rbCfdi.Checked && !frm.rbNormal.Checked)
				{
					MessageBox.Show("Selecciona el tipo de recibo.");
					return;
				}

				if (!frm.rbContinuo.Checked && !frm.rbEntrecruzado.Checked)
				{
					MessageBox.Show("Selecciona el método de impresión.");
					return;
				}

				bool esCfdi = frm.rbCfdi.Checked;
				bool esContinuo = frm.rbContinuo.Checked;

				using (SaveFileDialog guardar = new SaveFileDialog())
				{
					guardar.Filter = "Archivo PDF (*.pdf)|*.pdf";

					string nombreArchivo = ObtenerNombreArchivo(filas);

					guardar.FileName = esCfdi
						? $"{nombreArchivo}_CFDI.pdf"
						: $"{nombreArchivo}_Normal.pdf";

					guardar.Title = "Guardar recibos";

					if (guardar.ShowDialog() != DialogResult.OK)
						return;

					GenerarDocumentoRecibos(
						filas,
						guardar.FileName,
						esCfdi,
						esContinuo
					);

					Process.Start(new ProcessStartInfo
					{
						FileName = guardar.FileName,
						UseShellExecute = true
					});
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al generar el PDF:\n" + ex.Message,
					"Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
		}


		private void GenerarDocumentoRecibos(
	List<DataGridViewRow> filas,
	string ruta,
	bool esCfdi,
	bool esContinuo)
		{
			using (PdfWriter writer = new PdfWriter(ruta))
			using (PdfDocument pdf = new PdfDocument(writer))
			using (Document documento = new Document(pdf, PageSize.LETTER))
			{
				documento.SetMargins(0, 0, 0, 0);

				PdfFont bold = PdfFontFactory.CreateFont(
					StandardFonts.HELVETICA_BOLD);

				// Tamaño de hoja carta
				float anchoHoja = 612f;
				float alturaMitad = 396f;

				// Agrupar por lugar de pago
				var grupos = filas
					.GroupBy(f =>
						f.Cells["CodigoLugarPago"].Value?
							.ToString().Trim() ?? "")
					.ToList();

				foreach (var grupo in grupos)
				{
					List<DataGridViewRow> recibos = grupo.ToList();

					int totalRecibos = recibos.Count;

					// Cantidad de recibos de la mitad superior
					int mitadSuperior = (totalRecibos + 1) / 2;

					// Total de hojas del lugar de pago
					int totalHojas = mitadSuperior;

					string codigoLugar = grupo.Key;

					string nombreLugar = Valor(
						recibos[0],
						"LugarPago");

					for (int hoja = 0; hoja < totalHojas; hoja++)
					{
						// Crear una hoja carta nueva
						pdf.AddNewPage(PageSize.LETTER);

						int pagina = pdf.GetNumberOfPages();

						int indiceArriba;
						int indiceAbajo;

						// =====================================
						// DISTRIBUCIÓN CONTINUA
						// =====================================

						if (esContinuo)
						{
							indiceArriba = hoja;

							indiceAbajo = hoja + mitadSuperior;
						}
						// =====================================
						// DISTRIBUCIÓN ENTRECRUZADA
						// =====================================
						else
						{
							indiceArriba = hoja * 2;

							indiceAbajo = indiceArriba + 1;
						}

						// =====================================
						// RECIBO SUPERIOR
						// =====================================

						if (indiceArriba < totalRecibos)
						{
							Div reciboArriba = CrearDivRecibo(
								recibos[indiceArriba],
								esCfdi,
								alturaMitad,
								pagina,
								alturaMitad
							);

							documento.Add(reciboArriba);
						}

						// =====================================
						// RECIBO INFERIOR
						// =====================================

						if (indiceAbajo < totalRecibos)
						{
							Div reciboAbajo = CrearDivRecibo(
								recibos[indiceAbajo],
								esCfdi,
								alturaMitad,
								pagina,
								0
							);

							documento.Add(reciboAbajo);
						}
						// Dibujar únicamente la división central
						AgregarLineaDivision(pdf, pagina);

						// =====================================
						// NUMERACIÓN DE HOJA
						// =====================================

						AgregarNumeroHoja(
							pdf,
							pagina,
							codigoLugar,
							nombreLugar,
							hoja + 1,
							totalHojas,
							bold
						);
					}
				}
			}
		}
		private Div CrearDivRecibo(
	DataGridViewRow fila,
	bool esCfdi,
	float altura,
	int pagina,
	float posicionY)
		{
			Div recibo = new Div()
				.SetWidth(612f)
				.SetHeight(altura)
				.SetMinHeight(altura)
				.SetMaxHeight(altura)
				.SetFixedPosition(
					pagina,
					0,
					posicionY,
					612f)
				.SetMargin(0)
				.SetPadding(esCfdi ? 2 : 3)
				.SetBorder(Border.NO_BORDER);

			if (esCfdi)
			{
				CrearReciboCFDI(recibo, fila);
			}
			else
			{
				CrearReciboNormal(recibo, fila);
			}

			return recibo;
		}
		private void AgregarNumeroHoja(
	PdfDocument pdf,
	int pagina,
	string codigoLugar,
	string nombreLugar,
	int numeroHoja,
	int totalHojas,
	PdfFont bold)
		{
			string texto =
				$"Lugar: {codigoLugar} - {nombreLugar}    " +
				$"Hoja {numeroHoja} de {totalHojas}";

			var paginaPdf = pdf.GetPage(pagina);

			var lienzo = new iText.Kernel.Pdf.Canvas.PdfCanvas(
				paginaPdf.NewContentStreamAfter(),
				paginaPdf.GetResources(),
				pdf);

			float tamano = 5;
			float anchoTexto = bold.GetWidth(texto, tamano);
			float posicionX = 612 - anchoTexto - 8;

			lienzo.BeginText()
				.SetFontAndSize(bold, tamano)
				.MoveText(posicionX, 5)
				.ShowText(texto)
				.EndText();
		}

		private string ObtenerNombreArchivo(List<DataGridViewRow> filas)
		{
			// Si es un solo empleado, utilizar su código
			if (filas.Count == 1)
			{
				string codigo = filas[0].Cells["Codigo"].Value?.ToString().Trim();

				return $"Recibo_{codigo}";
			}

			// Buscar la columna del lugar de pago
			string[] columnasLugar =
			{
				"LugarPago",
				"Lugar de pago",
				"c_codigo_lug"
			};

			string nombreColumna = columnasLugar.FirstOrDefault(
				c => frm.dgvRecibo.Columns.Contains(c));

			if (nombreColumna != null)
			{
				var lugares = filas
					.Select(f => f.Cells[nombreColumna].Value?.ToString().Trim())
					.Where(v => !string.IsNullOrWhiteSpace(v))
					.Distinct()
					.ToList();

				if (lugares.Count == 1)
					return $"Recibos_{lugares[0]}";
			}

			return "Recibos_Varios_Lugares";
		}

		private void AgregarLineaDivision(PdfDocument pdf, int pagina)
		{
			var paginaPdf = pdf.GetPage(pagina);

			var lienzo = new iText.Kernel.Pdf.Canvas.PdfCanvas(
				paginaPdf.NewContentStreamAfter(),
				paginaPdf.GetResources(),
				pdf);

			lienzo.SaveState();

			lienzo.SetStrokeColor(new DeviceRgb(80, 80, 80));
			lienzo.SetLineWidth(0.7f);

			// Línea exactamente a la mitad de la hoja carta
			lienzo.MoveTo(0, 396);
			lienzo.LineTo(612, 396);
			lienzo.Stroke();

			lienzo.RestoreState();
		}
		private iText.Layout.Element.Image CrearFranjaCurva()
		{
			using (System.Drawing.Bitmap bitmap =
				new System.Drawing.Bitmap(1200, 100))
			using (System.Drawing.Graphics g =
				System.Drawing.Graphics.FromImage(bitmap))
			using (System.IO.MemoryStream ms =
				new System.IO.MemoryStream())
			{
				g.SmoothingMode =
					System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

				g.Clear(System.Drawing.Color.White);

				using (System.Drawing.Drawing2D.LinearGradientBrush fondo =
					new System.Drawing.Drawing2D.LinearGradientBrush(
						new System.Drawing.Rectangle(0, 0, 1200, 100),
						System.Drawing.Color.FromArgb(245, 245, 245),
						System.Drawing.Color.FromArgb(190, 190, 190),
						System.Drawing.Drawing2D.LinearGradientMode.Vertical))
				{
					using (System.Drawing.Drawing2D.GraphicsPath curva =
						new System.Drawing.Drawing2D.GraphicsPath())
					{
						curva.AddBezier(
							0, 0,
							250, 35,
							350, 0,
							600, 18);

						curva.AddBezier(
							600, 18,
							850, 35,
							1000, 0,
							1200, 0);

						curva.AddLine(1200, 100, 0, 100);
						curva.CloseFigure();

						g.FillPath(fondo, curva);
					}
				}

				using (System.Drawing.Pen linea =
					new System.Drawing.Pen(
						System.Drawing.Color.FromArgb(100, 100, 100), 2))
				{
					g.DrawBezier(
						linea,
						0, 40,
						250, 65,
						400, 5,
						650, 18);
				}

				bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);

				iText.Layout.Element.Image imagen =
					new iText.Layout.Element.Image(
						iText.IO.Image.ImageDataFactory.Create(ms.ToArray()));

				imagen.SetWidth(
					iText.Layout.Properties.UnitValue.CreatePercentValue(100));

				imagen.SetHeight(24);

				return imagen;
			}
		}



		private void AgregarEncabezado(Div contenedor,PdfFont bold,DeviceRgb negro,DeviceRgb grisOscuro,bool esNormal = false)
		{
			float alturaLogo = esNormal ? 43 : 43;
			float alturaFranja = 18;

			Table encabezado = new Table(
				UnitValue.CreatePercentArray(new float[] { 16, 84 }))
				.UseAllAvailableWidth();

			encabezado.AddCell(
				CeldaLogo(grisOscuro)
					.SetHeight(alturaLogo));

			encabezado.AddCell(
				new Cell()
					.Add(new Paragraph("UVEX AGRO INTERNACIONAL")
						.SetFont(bold)
						.SetFontSize(17)
						.SetFontColor(negro)
						.SetTextAlignment(TextAlignment.CENTER)
						.SetMargin(0))
					.SetVerticalAlignment(VerticalAlignment.MIDDLE)
					.SetBorder(Border.NO_BORDER));

			contenedor.Add(encabezado);

			contenedor.Add(
			CrearFranjaCurva()
				.SetHeight(alturaFranja)
				.SetMarginTop(-2)
				.SetMarginBottom(1));
		}






		private void CrearReciboCFDI(
			Div contenedor,
			DataGridViewRow fila)
		{
			PdfFont bold = PdfFontFactory.CreateFont(
				StandardFonts.HELVETICA_BOLD);

			PdfFont regular = PdfFontFactory.CreateFont(
				StandardFonts.HELVETICA);

			DeviceRgb negro = new DeviceRgb(25, 25, 25);
			DeviceRgb gris = new DeviceRgb(215, 215, 215);
			DeviceRgb grisOscuro = new DeviceRgb(55, 55, 55);
			DeviceRgb blanco = new DeviceRgb(255, 255, 255);

			contenedor.SetPadding(2);

			// =========================================
			// ENCABEZADO
			// =========================================

			AgregarEncabezado(
				contenedor, bold, negro, grisOscuro);

			// =========================================
			// DATOS DEL EMPLEADO
			// =========================================

			Table datos = new Table(
	UnitValue.CreatePercentArray(
		new float[] { 20, 30, 20, 30 }))
	.UseAllAvailableWidth()
	.SetMarginTop(3)
	.SetMarginBottom(3);

			// FILA 1
			AgregarDato(datos, "Registro Patronal:",
				Valor(fila, "RegistroPatronal"), bold, regular);

			AgregarDato(datos, "Lugar de Pago:",
				$"{Valor(fila, "CodigoLugarPago")} - {Valor(fila, "LugarPago")}",
				bold, regular);

			// FILA 2
			AgregarDato(datos, "No. Afiliación al IMSS:",
				Valor(fila, "NumeroIMSS"), bold, regular);

			AgregarDato(datos, "Semana:",
				Valor(fila, "Semana"), bold, regular);

			// FILA 3
			AgregarDato(datos, "Código:",
				Valor(fila, "Codigo"), bold, regular);

			AgregarDato(datos, "Desde:",
				ObtenerFecha(frm.dtpFechaInicial.Value), bold, regular);

			// FILA 4
			AgregarDato(datos, "Empleado:",
				Valor(fila, "NombreCompleto"), bold, regular);

			AgregarDato(datos, "Hasta:",
				ObtenerFecha(frm.dtpFechaFinal.Value), bold, regular);

			// FILA 5
			AgregarDato(datos, "RFC:",
				Valor(fila, "RFC"), bold, regular);

			AgregarCeldaVacia(datos);
			AgregarCeldaVacia(datos);

			contenedor.Add(datos);

			AgregarLinea(contenedor, negro, 1, 4);

			// =========================================
			// TABLA PRINCIPAL
			// =========================================

			Table principal = new Table(
				UnitValue.CreatePercentArray(
					new float[] { 52, 48 }))
				.UseAllAvailableWidth();

			// =========================================
			// PERCEPCIONES
			// =========================================

			Table percepciones = new Table(
				UnitValue.CreatePercentArray(
					new float[] { 72, 28 }))
				.UseAllAvailableWidth();

			EncabezadoSeccion(
				percepciones, "PERCEPCIONES", gris, bold);

			AgregarConcepto(
				percepciones,
				"Sueldo Ordinario:",
				Valor(fila, "SueldoOrdinario"),
				regular, bold);

			AgregarConcepto(
				percepciones,
				"Séptimo Día:",
				Valor(fila, "SeptimoDia"),
				regular, bold);

			AgregarConcepto(
				percepciones,
				"Horas Extras:",
				Valor(fila, "HorasExtras"),
				regular, bold);

			AgregarConcepto(
				percepciones,
				"Domingo:",
				Valor(fila, "Domingo"),
				regular, bold);

			AgregarConcepto(
				percepciones,
				"Prima Dominical:",
				Valor(fila, "PrimaDominical"),
				regular, bold);

			AgregarConcepto(
				percepciones,
				"Productividad:",
				Valor(fila, "Productividad"),
				regular, bold);

			AgregarTotal(
				percepciones,
				"Total Percepciones:",
				Valor(fila, "TotalPercepciones"),
				bold,
				gris);

			// =========================================
			// DEDUCCIONES
			// =========================================

			Table deducciones = new Table(
				UnitValue.CreatePercentArray(
					new float[] { 72, 28 }))
				.UseAllAvailableWidth();

			EncabezadoSeccion(
				deducciones, "DEDUCCIONES", gris, bold);

			decimal totalDeducciones = 0;

			// =========================================
			// OBTENER DESCUENTOS
			// =========================================

			DataTable dtDeducciones =
				cls.ObtenerDesgloseDeducciones(
					Valor(fila, "Codigo"),
					Valor(fila, "Semana"));

			// =========================================
			// MOSTRAR DESCUENTOS
			// =========================================

			if (dtDeducciones != null)
			{
				foreach (DataRow descuento in dtDeducciones.Rows)
				{
					string concepto =
						descuento["Concepto"].ToString().Trim();

					decimal importe = 0;

					decimal.TryParse(
						descuento["Importe"].ToString(),
						NumberStyles.Any,
						CultureInfo.InvariantCulture,
						out importe);

					AgregarConcepto(
						deducciones,
						concepto,
						importe.ToString("N2"),
						regular,
						bold);

					totalDeducciones += importe;
				}
			}

			// =========================================
			// TOTAL DE DEDUCCIONES
			// =========================================

			AgregarTotal(
				deducciones,
				"Total Deducción:",
				totalDeducciones.ToString("N2"),
				bold,
				gris);

			// =========================================
			// INFORMACIÓN DE PRÉSTAMOS
			// =========================================

			Table informacionPrestamos = new Table(
				UnitValue.CreatePercentArray(
					new float[] { 72, 28 }))
				.UseAllAvailableWidth()
				.SetMarginTop(7);

			bool tienePrestamos = false;

			if (dtDeducciones != null &&
				dtDeducciones.Columns.Contains("SaldoPendiente"))
			{
				foreach (DataRow descuento in dtDeducciones.Rows)
				{
					decimal saldoPendiente = 0;

					decimal.TryParse(
						descuento["SaldoPendiente"].ToString(),
						NumberStyles.Any,
						CultureInfo.InvariantCulture,
						out saldoPendiente);

					if (saldoPendiente > 0)
					{
						if (!tienePrestamos)
						{
							EncabezadoSeccion(
								informacionPrestamos,
								"INFORMACIÓN DE PRÉSTAMOS",
								gris,
								bold);

							tienePrestamos = true;
						}

						string concepto =
							descuento["Concepto"].ToString().Trim();

						AgregarConcepto(
						informacionPrestamos,
						"Saldo pendiente:",
						saldoPendiente.ToString("N2"),
						regular,
						bold);
					}
				}
			}

			// =========================================
			// COLUMNA DERECHA
			// =========================================

			Div columnaDerecha = new Div();

			columnaDerecha.Add(deducciones);

			if (tienePrestamos)
			{
				columnaDerecha.Add(informacionPrestamos);
			}

			// =========================================
			// PAGO NETO
			// =========================================

			Table neto = CrearTablaPagoNeto(
				"PAGO NETO:",
				Valor(fila, "ImporteNeto"),
				bold,
				blanco,
				grisPagoNeto);

			neto.SetMarginTop(12);

			columnaDerecha.Add(neto);

			// =========================================
			// DISTRIBUCIÓN DE LAS DOS COLUMNAS
			// =========================================

			principal.AddCell(
				new Cell()
					.Add(percepciones)
					.SetBorder(Border.NO_BORDER)
					.SetPaddingRight(7));

			principal.AddCell(
				new Cell()
					.Add(columnaDerecha)
					.SetBorderLeft(
						new SolidBorder(grisOscuro, 0.8f))
					.SetBorderTop(Border.NO_BORDER)
					.SetBorderRight(Border.NO_BORDER)
					.SetBorderBottom(Border.NO_BORDER)
					.SetPaddingLeft(7));

			contenedor.Add(principal);

			// =========================================
			// TEXTO LEGAL
			// =========================================

			contenedor.Add(new Div().SetHeight(12));

			contenedor.Add(
				new Paragraph(
					"RECIBÍ DE LA EMPRESA ARRIBA MENCIONADA LA CANTIDAD NETA A QUE ESTE DOCUMENTO SE REFIERE. " +
					"ESTA LIQUIDACIÓN ES REALIZADA SOBRE LA BASE DEL SALARIO INTEGRADO CON LOS CONCEPTOS A QUE SE REFIERE " +
					"EL ART. 84 DE LA LEY FEDERAL DEL TRABAJO, INCLUYENDO VACACIONES, PRIMA VACACIONAL, AGUINALDO Y REPARTO DE UTILIDADES.")
					.SetFont(regular)
					.SetFontSize(5.5f)
					.SetFixedLeading(6)
					.SetTextAlignment(TextAlignment.JUSTIFIED)
					.SetMarginTop(2)
					.SetMarginBottom(1)
					.SetKeepTogether(true));

			// =========================================
			// ESPACIO ANTES DE LAS FIRMAS
			// =========================================

			contenedor.Add(new Div().SetHeight(12));

			AgregarFirmas(contenedor, bold);
		}



		private string ObtenerFecha(DateTime fecha)
		{
			return fecha.ToString("dd/MM/yyyy");
		}






		private void CrearReciboNormal(
			Div contenedor,
			DataGridViewRow fila)
		{
			PdfFont bold = PdfFontFactory.CreateFont(
				StandardFonts.HELVETICA_BOLD);

			PdfFont regular = PdfFontFactory.CreateFont(
				StandardFonts.HELVETICA);

			DeviceRgb negro = new DeviceRgb(25, 25, 25);
			DeviceRgb gris = new DeviceRgb(215, 215, 215);
			DeviceRgb grisOscuro = new DeviceRgb(55, 55, 55);
			DeviceRgb blanco = new DeviceRgb(255, 255, 255);

			contenedor.SetPadding(3);

			// =========================================
			// ENCABEZADO
			// =========================================

			AgregarEncabezado(
				contenedor, bold, negro, grisOscuro, true);

			// =========================================
			// DATOS DEL EMPLEADO
			// =========================================

			Table datos = new Table(
			UnitValue.CreatePercentArray(
				new float[] { 20, 30, 20, 30 }))
			.UseAllAvailableWidth()
			.SetMarginTop(3)
			.SetMarginBottom(3);

			// FILA 1
			AgregarDato(datos, "Registro Patronal:",
				Valor(fila, "RegistroPatronal"), bold, regular);

			AgregarDato(datos, "Lugar de Pago:",
				$"{Valor(fila, "CodigoLugarPago")} - {Valor(fila, "LugarPago")}",
				bold, regular);

			// FILA 2
			AgregarDato(datos, "No. Afiliación al IMSS:",
				Valor(fila, "NumeroIMSS"), bold, regular);

			AgregarDato(datos, "Semana:",
				Valor(fila, "Semana"), bold, regular);

			// FILA 3
			AgregarDato(datos, "Código:",
				Valor(fila, "Codigo"), bold, regular);

			AgregarDato(datos, "Desde:",
				ObtenerFecha(frm.dtpFechaInicial.Value), bold, regular);

			// FILA 4
			AgregarDato(datos, "Empleado:",
				Valor(fila, "NombreCompleto"), bold, regular);

			AgregarDato(datos, "Hasta:",
				ObtenerFecha(frm.dtpFechaFinal.Value), bold, regular);

			// FILA 5
			AgregarDato(datos, "RFC:",
				Valor(fila, "RFC"), bold, regular);

			AgregarCeldaVacia(datos);
			AgregarCeldaVacia(datos);

			contenedor.Add(datos);
			AgregarLinea(contenedor, negro, 1, 5);

			// =========================================
			// CUERPO: DOS COLUMNAS
			// =========================================

			Table cuerpo = new Table(
				UnitValue.CreatePercentArray(
					new float[] { 51, 49 }))
				.UseAllAvailableWidth();

			// =========================================
			// PERCEPCIONES DIARIAS
			// =========================================

			Table diarias = new Table(
				UnitValue.CreatePercentArray(
					new float[] { 65, 35 }))
				.UseAllAvailableWidth();

			EncabezadoSeccion(
				diarias, "PERCEPCIONES DIARIAS", gris, bold);

			string[] dias =
			{
				"Viernes", "Sábado", "Domingo",
				"Lunes", "Martes", "Miércoles", "Jueves"
			};

			string[] columnas =
			{
				"Viernes", "Sabado", "Domingo",
				"Lunes", "Martes", "Miercoles", "Jueves"
			};

			for (int i = 0; i < dias.Length; i++)
			{
				AgregarConcepto(
					diarias,
					dias[i] + ":",
					Valor(fila, columnas[i]),
					regular,
					bold);
			}

			AgregarTotal(
				diarias,
				"Total Percepciones:",
				Valor(fila, "TotalPercepciones"),
				bold,
				gris);

			// =========================================
			// DEDUCCIONES
			// =========================================

			Table deducciones = new Table(
				UnitValue.CreatePercentArray(
					new float[] { 72, 28 }))
				.UseAllAvailableWidth();

			EncabezadoSeccion(
				deducciones, "DEDUCCIONES", gris, bold);

			DataTable dtDeducciones =
				cls.ObtenerDesgloseDeducciones(
					Valor(fila, "Codigo"),
					Valor(fila, "Semana"));

			// =========================================
			// MOSTRAR DESCUENTOS
			// =========================================

			if (dtDeducciones != null)
			{
				foreach (DataRow descuento in dtDeducciones.Rows)
				{
					string concepto =
						descuento["Concepto"].ToString().Trim();

					decimal importe = 0;

					decimal.TryParse(
						descuento["Importe"].ToString(),
						NumberStyles.Any,
						CultureInfo.InvariantCulture,
						out importe);

					AgregarConcepto(
						deducciones,
						concepto,
						importe.ToString("N2"),
						regular,
						bold);
				}
			}

			// =========================================
			// TOTAL DE DEDUCCIONES
			// =========================================

			AgregarTotal(
				deducciones,
				"Total Descuentos:",
				Valor(fila, "TotalDeducciones"),
				bold,
				gris);

			// =========================================
			// INFORMACIÓN DE PRÉSTAMOS
			// =========================================

			Table informacionPrestamos = new Table(
				UnitValue.CreatePercentArray(
					new float[] { 72, 28 }))
				.UseAllAvailableWidth()
				.SetMarginTop(7);

			bool tienePrestamos = false;

			if (dtDeducciones != null &&
				dtDeducciones.Columns.Contains("SaldoPendiente"))
			{
				foreach (DataRow descuento in dtDeducciones.Rows)
				{
					decimal saldoPendiente = 0;

					decimal.TryParse(
						descuento["SaldoPendiente"].ToString(),
						NumberStyles.Any,
						CultureInfo.InvariantCulture,
						out saldoPendiente);

					if (saldoPendiente > 0)
					{
						if (!tienePrestamos)
						{
							EncabezadoSeccion(
								informacionPrestamos,
								"INFORMACIÓN DE PRÉSTAMOS",
								gris,
								bold);

							tienePrestamos = true;
						}

						string concepto =
							descuento["Concepto"].ToString().Trim();

						AgregarConcepto(
						informacionPrestamos,
						"Saldo pendiente:",
						saldoPendiente.ToString("N2"),
						regular,
						bold);
					}
				}
			}

			// =========================================
			// COLUMNA DERECHA
			// =========================================

			Div columnaDerecha = new Div();

			columnaDerecha.Add(deducciones);

			if (tienePrestamos)
			{
				columnaDerecha.Add(informacionPrestamos);
			}

			// =========================================
			// PAGO NETO
			// =========================================

			Table neto = CrearTablaPagoNeto(
				"PAGO NETO:",
				Valor(fila, "ImporteNeto"),
				bold,
				blanco,
				grisPagoNeto);

			neto.SetMarginTop(12);

			columnaDerecha.Add(neto);

			// =========================================
			// DISTRIBUCIÓN DE LAS DOS COLUMNAS
			// =========================================

			cuerpo.AddCell(
				new Cell()
					.Add(diarias)
					.SetBorder(Border.NO_BORDER)
					.SetPaddingRight(7));

			cuerpo.AddCell(
				new Cell()
					.Add(columnaDerecha)
					.SetBorderLeft(
						new SolidBorder(grisOscuro, 0.8f))
					.SetBorderTop(Border.NO_BORDER)
					.SetBorderRight(Border.NO_BORDER)
					.SetBorderBottom(Border.NO_BORDER)
					.SetPaddingLeft(7));

			contenedor.Add(cuerpo);

			// =========================================
			// FIRMAS
			// =========================================

			AgregarFirmas(contenedor, bold);
		}



		private void AgregarFirmas(Div contenedor, PdfFont bold)
		{
			Table firmas = new Table(
				UnitValue.CreatePercentArray(new float[] { 50, 50 }))
				.UseAllAvailableWidth()
				.SetMarginTop(8)
				.SetMarginBottom(0)
				.SetKeepTogether(true);

			firmas.AddCell(CrearCeldaFirma(
				"Firma del Trabajador", bold));

			firmas.AddCell(CrearCeldaFirma(
				"Firma del Empleador", bold));

			contenedor.Add(firmas);
		}

		private Cell CrearCeldaFirma(string texto, PdfFont bold)
		{
			return new Cell()
				.Add(new Paragraph("____________________________")
					.SetFont(bold)
					.SetFontSize(8)
					.SetTextAlignment(TextAlignment.CENTER)
					.SetMarginBottom(2)
					.SetMarginTop(0))
				.Add(new Paragraph(texto)
					.SetFont(bold)
					.SetFontSize(8)
					.SetTextAlignment(TextAlignment.CENTER)
					.SetMargin(0))
				.SetBorder(Border.NO_BORDER)
				.SetPadding(2);
		}


		private void AgregarLinea(
			Div contenedor,
			DeviceRgb color,
			float grosor,
			float margenInferior)
		{
			contenedor.Add(
				new Paragraph(" ")
					.SetBorderBottom(new SolidBorder(color, grosor))
					.SetMarginTop(1)
					.SetMarginBottom(margenInferior)
					.SetFixedLeading(1));
		}


		private string Valor(DataGridViewRow fila, params string[] columnas)
		{
			foreach (string columna in columnas)
			{
				if (frm.dgvRecibo.Columns.Contains(columna))
				{
					object valor = fila.Cells[columna].Value;

					if (valor != null && valor != DBNull.Value)
						return valor.ToString().Trim();
				}
			}

			return "";
		}

		private string Dinero(string valor)
		{
			if (decimal.TryParse(valor, out decimal cantidad))
				return cantidad.ToString("N2");

			return "0.00";
		}


		private void AgregarDato(
	Table tabla,
	string etiqueta,
	string valor,
	PdfFont bold,
	PdfFont regular)
		{
			tabla.AddCell(
				new Cell()
					.Add(new Paragraph(etiqueta)
						.SetFont(bold)
						.SetFontSize(7.5f)
						.SetMargin(0))
					.SetBorder(Border.NO_BORDER)
					.SetPaddingTop(3)
					.SetPaddingBottom(3)
					.SetPaddingLeft(3)
					.SetPaddingRight(2));

			tabla.AddCell(
				new Cell()
					.Add(new Paragraph(valor ?? "")
						.SetFont(regular)
						.SetFontSize(7.5f)
						.SetMargin(0))
					.SetBorder(Border.NO_BORDER)
					.SetPaddingTop(3)
					.SetPaddingBottom(3)
					.SetPaddingLeft(2)
					.SetPaddingRight(3));
		}

		private void AgregarCeldaVacia(Table tabla)
		{
			tabla.AddCell(
				new Cell()
					.Add(new Paragraph(" ").SetFontSize(7))
					.SetBorder(Border.NO_BORDER)
					.SetPadding(1));
		}


		private void EncabezadoSeccion(
	Table tabla,
	string titulo,
	DeviceRgb gris,
	PdfFont bold)
		{
			tabla.AddHeaderCell(
				new Cell(1, 2)
					.Add(new Paragraph(titulo)
						.SetFont(bold)
						.SetFontSize(9.5f)
						.SetFontColor(new DeviceRgb(35, 35, 35))
						.SetTextAlignment(TextAlignment.CENTER)
						.SetMargin(0))
					.SetBackgroundColor(gris)
					.SetBorder(Border.NO_BORDER)
					.SetPaddingTop(7)
					.SetPaddingBottom(7)
					.SetPaddingLeft(5)
					.SetPaddingRight(5));
		}




		private void AgregarConcepto(
	Table tabla,
	string concepto,
	string importe,
	PdfFont regular,
	PdfFont bold)
		{
			DeviceRgb linea = new DeviceRgb(220, 220, 220);

			tabla.AddCell(
				new Cell()
					.Add(new Paragraph(concepto)
						.SetFont(regular)
						.SetFontSize(8)
						.SetFixedLeading(10)
						.SetMargin(0))
					.SetBorderBottom(new SolidBorder(linea, 0.5f))
					.SetBorderLeft(Border.NO_BORDER)
					.SetBorderRight(Border.NO_BORDER)
					.SetBorderTop(Border.NO_BORDER)
					.SetPaddingTop(3)
					.SetPaddingBottom(3)
					.SetPaddingLeft(4)
					.SetPaddingRight(3));

			tabla.AddCell(
				new Cell()
					.Add(new Paragraph(Dinero(importe))
						.SetFont(regular)
						.SetFontSize(8)
						.SetFixedLeading(10)
						.SetTextAlignment(TextAlignment.RIGHT)
						.SetMargin(0))
					.SetBorderBottom(new SolidBorder(linea, 0.5f))
					.SetBorderLeft(Border.NO_BORDER)
					.SetBorderRight(Border.NO_BORDER)
					.SetBorderTop(Border.NO_BORDER)
					.SetPaddingTop(3)
					.SetPaddingBottom(3)
					.SetPaddingLeft(3)
					.SetPaddingRight(4));
		}


		private void AgregarTotal(
		Table tabla,
		string concepto,
		string importe,
		PdfFont bold,
		DeviceRgb gris)
		{
			tabla.AddCell(
				new Cell()
					.Add(new Paragraph(concepto)
						.SetFont(bold)
						.SetFontSize(8.5f)
						.SetMargin(0))
					.SetBackgroundColor(gris)
					.SetBorder(Border.NO_BORDER)
					.SetPaddingTop(6)
					.SetPaddingBottom(6)
					.SetPaddingLeft(5)
					.SetPaddingRight(3));

			tabla.AddCell(
				new Cell()
					.Add(new Paragraph(Dinero(importe))
						.SetFont(bold)
						.SetFontSize(8.5f)
						.SetTextAlignment(TextAlignment.RIGHT)
						.SetMargin(0))
					.SetBackgroundColor(gris)
					.SetBorder(Border.NO_BORDER)
					.SetPaddingTop(6)
					.SetPaddingBottom(6)
					.SetPaddingLeft(3)
					.SetPaddingRight(5));
		}

		private Cell CeldaLogo(DeviceRgb fondo)
		{
			byte[] imagenBytes;

			using (MemoryStream ms = new MemoryStream())
			{
				Properties.Resources.Logotipo_UVEX_en_blanco_y_negro.Save(
					ms, ImageFormat.Png);

				imagenBytes = ms.ToArray();
			}

			iText.Layout.Element.Image logo =
				new iText.Layout.Element.Image(
					ImageDataFactory.Create(imagenBytes));

			logo.ScaleToFit(48, 43);

			return new Cell()
				.Add(logo)
				.SetWidth(58)
				.SetHeight(48)
				.SetBackgroundColor(
					new DeviceRgb(255, 255, 255))
				.SetBorder(Border.NO_BORDER)
				.SetPadding(2)
				.SetVerticalAlignment(
					VerticalAlignment.MIDDLE)
				.SetTextAlignment(
					TextAlignment.LEFT);
		}


		private Table CrearTablaPagoNeto(
			string titulo,
			string importe,
			PdfFont bold,
			DeviceRgb blanco,
			DeviceRgb grisOscuro)
		{
			Table neto = new Table(
				UnitValue.CreatePercentArray(new float[] { 55, 45 }))
				.UseAllAvailableWidth()
				.SetMarginTop(5);

			neto.AddCell(
				new Cell()
					.Add(new Paragraph(titulo)
						.SetFont(bold)
						.SetFontSize(12)
						.SetFontColor(blanco)
						.SetTextAlignment(TextAlignment.CENTER)
						.SetMargin(0))
					.SetBackgroundColor(grisOscuro)
					.SetVerticalAlignment(VerticalAlignment.MIDDLE)
					.SetBorder(Border.NO_BORDER)
					.SetPadding(6));

			neto.AddCell(
				new Cell()
					.Add(new Paragraph("$ " + Dinero(importe))
						.SetFont(bold)
						.SetFontSize(15)
						.SetFontColor(blanco)
						.SetTextAlignment(TextAlignment.CENTER)
						.SetMargin(0))
					.SetBackgroundColor(new DeviceRgb(105, 105, 105))
					.SetVerticalAlignment(VerticalAlignment.MIDDLE)
					.SetBorder(Border.NO_BORDER)
					.SetPadding(6));

			return neto;
		}



		public void GenerarPDFParaImprimir()
		{
			try
			{
				var filas = frm.dgvRecibo.Rows
					.Cast<DataGridViewRow>()
					.Where(f =>
						!f.IsNewRow &&
						f.Cells["Codigo"].Value != null &&
						!string.IsNullOrWhiteSpace(
							f.Cells["Codigo"].Value.ToString()))
					.OrderBy(f =>
						f.Cells["CodigoLugarPago"].Value?.ToString().Trim())
					.ThenBy(f =>
						f.Cells["NombreCompleto"].Value?.ToString().Trim())
					.ToList();

				if (filas.Count == 0)
				{
					MessageBox.Show(
						"No hay recibos para imprimir.",
						"Recibos",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning);
					return;
				}

				if (!frm.rbCfdi.Checked && !frm.rbNormal.Checked)
				{
					MessageBox.Show("Selecciona el tipo de recibo.");
					return;
				}

				if (!frm.rbContinuo.Checked && !frm.rbEntrecruzado.Checked)
				{
					MessageBox.Show("Selecciona el método de impresión.");
					return;
				}

				bool esCfdi = frm.rbCfdi.Checked;
				bool esContinuo = frm.rbContinuo.Checked;

				string carpeta = System.IO.Path.Combine(
				System.IO.Path.GetTempPath(),
				"SisUvex_Impresiones");

				System.IO.Directory.CreateDirectory(carpeta);

				string nombre = $"Recibos_{Guid.NewGuid():N}.pdf";

				string ruta = System.IO.Path.Combine(carpeta, nombre);

				GenerarDocumentoRecibos(
					filas,
					ruta,
					esCfdi,
					esContinuo
				);

				Process.Start(new ProcessStartInfo
				{
					FileName = ruta,
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al preparar los recibos:\n" + ex.Message,
					"Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
		}

		private Div CrearDivRecibo(
			DataGridViewRow fila,
			bool esCfdi,
			float altura)
		{
			Div recibo = new Div()
				.SetWidth(UnitValue.CreatePercentValue(100))
				.SetHeight(altura)
				.SetMinHeight(altura)
				.SetMaxHeight(altura)
				.SetMargin(0)
				.SetPadding(esCfdi ? 2 : 3)
				.SetBorder(new SolidBorder(
					new DeviceRgb(65, 65, 65), 0.5f));

			if (esCfdi)
				CrearReciboCFDI(recibo, fila);
			else
				CrearReciboNormal(recibo, fila);

			return recibo;
		}

	}
}
