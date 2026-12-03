using ClosedXML.Excel;
using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using PdfiumViewer;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace SisUvex.Nomina.Employees.IdEmployeesGenerator
{
    internal sealed class ClsIdEmployeeGeneratorReport
    {
        private const string ReportTitle = "Códigos de empleados disponibles";
        private const string ExcelFontName = "Aptos Narrow";

        private static readonly XLColor ExcelHeaderFill = XLColor.FromHtml("#C2D6E8");
        private static readonly DeviceRgb PdfHeaderFill = new DeviceRgb(194, 214, 232);
        private static readonly DeviceRgb PdfBorderColor = new DeviceRgb(64, 64, 64);
        private static readonly DeviceRgb PdfFooterColor = new DeviceRgb(80, 80, 80);

        public readonly record struct AvailableIdRow(int Number, string Code);

        // ── Exportar a Excel ──────────────────────────────────────────────────

        public void ExportToExcel(IReadOnlyList<AvailableIdRow> rows, IWin32Window? owner = null)
        {
            if (rows == null || rows.Count == 0)
            {
                MessageBox.Show(owner, "No hay códigos generados para exportar a Excel.", ReportTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime createdAt = DateTime.Now;
            string userName = GetCurrentUserName();

            using var dlg = new SaveFileDialog
            {
                Title = "Guardar archivo de Excel",
                FileName = $"Codigos_Empleados_Disponibles_{createdAt:yyyy-MM-dd}.xlsx",
                Filter = "Archivo de Excel (*.xlsx)|*.xlsx|Todos los archivos (*.*)|*.*",
                FilterIndex = 1,
                AddExtension = true,
                DefaultExt = "xlsx",
                OverwritePrompt = true
            };

            if (dlg.ShowDialog(owner) != DialogResult.OK)
                return;

            string filePath = dlg.FileName;

            if (IsFileLocked(filePath))
            {
                MessageBox.Show(owner,
                    $"El archivo '{filePath}' está abierto. Ciérralo e inténtalo de nuevo.",
                    "Archivo bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Códigos disponibles");

            ws.Style.Font.FontName = ExcelFontName;
            ws.Style.Font.FontSize = 11;

            // Fila 1: Título y Fecha
            ws.Cell(1, 1).Value = ReportTitle;
            ws.Range(1, 1, 1, 3).Style.Font.SetBold().Font.SetItalic();
            ws.Cell(1, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

            ws.Cell(1, 4).Value = "Fecha:";
            ws.Cell(1, 4).Style.Font.SetBold().Font.SetItalic();
            ws.Cell(1, 4).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            ws.Cell(1, 5).Value = createdAt.ToString("dd/MM/yyyy");
            ws.Cell(1, 5).Style.Font.SetBold().Font.SetItalic();
            ws.Cell(1, 5).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

            // Fila 2: Usuario que abrió la aplicación
            ws.Cell(2, 1).Value = $"Por: {userName}";
            ws.Cell(2, 1).Style.Font.SetBold().Font.SetItalic();
            ws.Cell(2, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

            // Fila 3: Encabezados de tabla
            string[] headers = { "N°", "Código", "Nombre", "Lugar de pago", "Fecha" };
            ws.Row(3).Height = 15;
            for (int col = 1; col <= headers.Length; col++)
            {
                ws.Cell(3, col).Value = headers[col - 1];
            }

            var headerRange = ws.Range(3, 1, 3, headers.Length);
            headerRange.Style.Font.SetBold();
            headerRange.Style.Fill.SetBackgroundColor(ExcelHeaderFill);
            headerRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            headerRange.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            headerRange.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            headerRange.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);

            // Filas de datos (4 en adelante)
            int startDataRow = 4;
            for (int i = 0; i < rows.Count; i++)
            {
                int r = startDataRow + i;
                ws.Row(r).Height = 15;

                var cellNum = ws.Cell(r, 1);
                cellNum.Value = rows[i].Number;
                cellNum.Style.Font.SetBold();
                cellNum.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cellNum.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                var cellCode = ws.Cell(r, 2);
                cellCode.Style.NumberFormat.Format = "@";
                cellCode.Value = rows[i].Code;
                cellCode.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cellCode.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            }

            int endDataRow = startDataRow + rows.Count - 1;
            var dataRange = ws.Range(startDataRow, 1, endDataRow, headers.Length);
            dataRange.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            dataRange.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);

            // Anchos de columna equivalentes a Libro1.xlsx
            ws.Column(1).Width = 5.5;
            ws.Column(2).Width = 11.0;
            ws.Column(3).Width = 40.0;
            ws.Column(4).Width = 15.0;
            ws.Column(5).Width = 13.5;

            // Configuración de página para impresión desde Excel
            ws.PageSetup.PageOrientation = XLPageOrientation.Portrait;
            ws.PageSetup.PaperSize = XLPaperSize.LetterPaper;
            ws.PageSetup.Margins.Left = 0.7;
            ws.PageSetup.Margins.Right = 0.7;
            ws.PageSetup.Margins.Top = 0.75;
            ws.PageSetup.Margins.Bottom = 0.75;
            ws.PageSetup.Margins.Header = 0.3;
            ws.PageSetup.Margins.Footer = 0.3;
            ws.PageSetup.FitToPages(1, 0);
            ws.PageSetup.SetRowsToRepeatAtTop(1, 3);
            ws.PageSetup.Footer.Right.AddText("Página ");
            ws.PageSetup.Footer.Right.AddText(XLHFPredefinedText.PageNumber, XLHFOccurrence.AllPages);
            ws.PageSetup.Footer.Right.AddText(" de ");
            ws.PageSetup.Footer.Right.AddText(XLHFPredefinedText.NumberOfPages, XLHFOccurrence.AllPages);

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                wb.SaveAs(filePath);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }

            DialogResult res = MessageBox.Show(owner,
                "Archivo de Excel generado correctamente.\n\n¿Deseas abrir el archivo?",
                ReportTitle,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (res == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
        }

        // ── Exportar a PDF ────────────────────────────────────────────────────

        public void ExportToPdf(IReadOnlyList<AvailableIdRow> rows, IWin32Window? owner = null)
        {
            if (rows == null || rows.Count == 0)
            {
                MessageBox.Show(owner, "No hay códigos generados para exportar a PDF.", ReportTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime createdAt = DateTime.Now;
            string userName = GetCurrentUserName();

            using var dlg = new SaveFileDialog
            {
                Title = "Guardar archivo PDF",
                FileName = $"Codigos_Empleados_Disponibles_{createdAt:yyyy-MM-dd}.pdf",
                Filter = "Archivo PDF (*.pdf)|*.pdf|Todos los archivos (*.*)|*.*",
                FilterIndex = 1,
                AddExtension = true,
                DefaultExt = "pdf",
                OverwritePrompt = true
            };

            if (dlg.ShowDialog(owner) != DialogResult.OK)
                return;

            string filePath = dlg.FileName;

            if (IsFileLocked(filePath))
            {
                MessageBox.Show(owner,
                    $"El archivo '{filePath}' está abierto. Ciérralo e inténtalo de nuevo.",
                    "Archivo bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                byte[] pdfBytes = BuildPdfBytes(rows, createdAt, userName);
                File.WriteAllBytes(filePath, pdfBytes);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }

            DialogResult res = MessageBox.Show(owner,
                "Archivo PDF generado correctamente.\n\n¿Deseas abrir el archivo?",
                ReportTitle,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (res == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
        }

        // ── Imprimir directamente (mismo formato PDF en memoria, sin archivo) ─

        public void PrintReport(IReadOnlyList<AvailableIdRow> rows, IWin32Window? owner = null)
        {
            if (rows == null || rows.Count == 0)
            {
                MessageBox.Show(owner, "No hay códigos generados para imprimir.", ReportTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime createdAt = DateTime.Now;
            string userName = GetCurrentUserName();

            byte[] pdfBytes;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                pdfBytes = BuildPdfBytes(rows, createdAt, userName);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }

            using var ms = new MemoryStream(pdfBytes);
            using var pdfDoc = PdfiumViewer.PdfDocument.Load(ms);
            using PrintDocument printDoc = pdfDoc.CreatePrintDocument(PdfPrintMode.ShrinkToMargin);

            printDoc.DocumentName = ReportTitle;
            printDoc.OriginAtMargins = false;
            printDoc.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
            printDoc.QueryPageSettings += (_, e) => e.PageSettings.Margins = new Margins(0, 0, 0, 0);
            printDoc.PrinterSettings.MinimumPage = 1;
            printDoc.PrinterSettings.MaximumPage = pdfDoc.PageCount;
            printDoc.PrinterSettings.FromPage = 1;
            printDoc.PrinterSettings.ToPage = pdfDoc.PageCount;

            using var printDialog = new PrintDialog
            {
                Document = printDoc,
                AllowSomePages = true,
                AllowSelection = false,
                UseEXDialog = true
            };

            if (printDialog.ShowDialog(owner) == DialogResult.OK)
            {
                Cursor.Current = Cursors.WaitCursor;
                try
                {
                    printDoc.Print();
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        // ── Constructor interno del PDF (compartido entre PDF e Imprimir) ─────

        private static byte[] BuildPdfBytes(IReadOnlyList<AvailableIdRow> rows, DateTime createdAt, string userName)
        {
            using var ms = new MemoryStream();
            using var writer = new PdfWriter(ms);
            writer.SetCloseStream(false);
            using var pdf = new iText.Kernel.Pdf.PdfDocument(writer);
            // immediateFlush = false permite escribir "Página X de Y" en todas las hojas al final.
            using var document = new Document(pdf, PageSize.LETTER, false);

            const float marginH = 18f;
            const float marginTop = 18f;
            const float marginBottom = 30f;
            document.SetMargins(marginTop, marginH, marginBottom, marginH);

            PdfFont fontRegular = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            PdfFont fontBold = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            PdfFont fontBoldItalic = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLDOBLIQUE);

            Border cellBorder = new SolidBorder(PdfBorderColor, 0.5f);

            // Proporciones equivalentes a los anchos de Libro1.xlsx: N° | Código | Nombre | Lugar de pago | Fecha
            float[] columnWidths = { 5.5f, 11.0f, 40.0f, 15.0f, 13.5f };
            var table = new Table(UnitValue.CreatePercentArray(columnWidths))
                .UseAllAvailableWidth();

            // ── Encabezado repetible en todas las hojas ──
            // Fila 1: Título (A1:C1) | Fecha: (D1) | Valor fecha (E1)
            table.AddHeaderCell(new Cell(1, 3)
                .Add(new Paragraph(ReportTitle).SetFont(fontBoldItalic).SetFontSize(11f).SetMargin(0))
                .SetBorder(Border.NO_BORDER)
                .SetPadding(0)
                .SetPaddingBottom(2f)
                .SetTextAlignment(TextAlignment.LEFT)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE));

            table.AddHeaderCell(new Cell(1, 1)
                .Add(new Paragraph("Fecha:").SetFont(fontBoldItalic).SetFontSize(10.5f).SetMargin(0))
                .SetBorder(Border.NO_BORDER)
                .SetPadding(0)
                .SetPaddingRight(4f)
                .SetPaddingBottom(2f)
                .SetTextAlignment(TextAlignment.RIGHT)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE));

            table.AddHeaderCell(new Cell(1, 1)
                .Add(new Paragraph(createdAt.ToString("dd/MM/yyyy")).SetFont(fontBoldItalic).SetFontSize(10.5f).SetMargin(0))
                .SetBorder(Border.NO_BORDER)
                .SetPadding(0)
                .SetPaddingBottom(2f)
                .SetTextAlignment(TextAlignment.LEFT)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE));

            // Fila 2: Por: Usuario
            table.AddHeaderCell(new Cell(1, 5)
                .Add(new Paragraph($"Por: {userName}").SetFont(fontBoldItalic).SetFontSize(10f).SetMargin(0))
                .SetBorder(Border.NO_BORDER)
                .SetPadding(0)
                .SetPaddingBottom(6f)
                .SetTextAlignment(TextAlignment.LEFT)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE));

            // Fila 3: Columnas del título de la tabla
            string[] headers = { "N°", "Código", "Nombre", "Lugar de pago", "Fecha" };
            foreach (string header in headers)
            {
                table.AddHeaderCell(new Cell()
                    .Add(new Paragraph(header).SetFont(fontBold).SetFontSize(9.5f).SetMargin(0))
                    .SetBackgroundColor(PdfHeaderFill)
                    .SetBorder(cellBorder)
                    .SetPaddingTop(3f)
                    .SetPaddingBottom(3f)
                    .SetPaddingLeft(3f)
                    .SetPaddingRight(3f)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetVerticalAlignment(VerticalAlignment.MIDDLE));
            }

            // ── Filas de datos ──
            const float dataRowMinHeight = 15.5f;
            foreach (AvailableIdRow item in rows)
            {
                table.AddCell(new Cell()
                    .Add(new Paragraph(item.Number.ToString()).SetFont(fontBold).SetFontSize(9.5f).SetMargin(0))
                    .SetBorder(cellBorder)
                    .SetMinHeight(dataRowMinHeight)
                    .SetPaddingTop(1.5f)
                    .SetPaddingBottom(1.5f)
                    .SetPaddingLeft(2f)
                    .SetPaddingRight(2f)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetVerticalAlignment(VerticalAlignment.MIDDLE));

                table.AddCell(new Cell()
                    .Add(new Paragraph(item.Code).SetFont(fontRegular).SetFontSize(9.5f).SetMargin(0))
                    .SetBorder(cellBorder)
                    .SetMinHeight(dataRowMinHeight)
                    .SetPaddingTop(1.5f)
                    .SetPaddingBottom(1.5f)
                    .SetPaddingLeft(2f)
                    .SetPaddingRight(2f)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetVerticalAlignment(VerticalAlignment.MIDDLE));

                // Columnas en blanco: Nombre, Lugar de pago, Fecha
                for (int emptyCol = 0; emptyCol < 3; emptyCol++)
                {
                    table.AddCell(new Cell()
                        .Add(new Paragraph("\u00A0").SetFont(fontRegular).SetFontSize(9.5f).SetMargin(0))
                        .SetBorder(cellBorder)
                        .SetMinHeight(dataRowMinHeight)
                        .SetPaddingTop(1.5f)
                        .SetPaddingBottom(1.5f));
                }
            }

            document.Add(table);

            // ── Pie de página con número de hoja actual y total de hojas ──
            int totalPages = pdf.GetNumberOfPages();
            for (int pageNum = 1; pageNum <= totalPages; pageNum++)
            {
                iText.Kernel.Geom.Rectangle pageSize = pdf.GetPage(pageNum).GetPageSize();
                Paragraph footer = new Paragraph($"Página {pageNum} de {totalPages}")
                    .SetFont(fontRegular)
                    .SetFontSize(8.5f)
                    .SetFontColor(PdfFooterColor);

                document.ShowTextAligned(
                    footer,
                    pageSize.GetWidth() - marginH,
                    12f,
                    pageNum,
                    TextAlignment.RIGHT,
                    VerticalAlignment.BOTTOM,
                    0f);
            }

            document.Close();
            return ms.ToArray();
        }

        private static string GetCurrentUserName()
        {
            string? userName = User.GetUserName();
            return string.IsNullOrWhiteSpace(userName) ? "SINUSUARIO" : userName.Trim();
        }

        private static bool IsFileLocked(string filePath)
        {
            if (!File.Exists(filePath))
                return false;

            try
            {
                using FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
                return false;
            }
            catch (IOException)
            {
                return true;
            }
        }
    }
}
