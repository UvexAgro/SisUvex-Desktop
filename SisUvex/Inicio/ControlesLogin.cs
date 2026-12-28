using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace SisUvex.Inicio
{
    internal static class GraficosLogin
    {
        public static GraphicsPath RectanguloRedondeado(RectangleF rect, float radio)
        {
            float d = Math.Max(radio * 2, 1F);
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Color Mezclar(Color origen, Color destino, float cantidad)
        {
            int Canal(int a, int b) => (int)Math.Round(a + (b - a) * cantidad);
            return Color.FromArgb(Canal(origen.R, destino.R), Canal(origen.G, destino.G), Canal(origen.B, destino.B));
        }
    }

    /// <summary>Panel con forma de píldora y borde en degradado, dibujado con suavizado.</summary>
    public class PanelPildora : Panel
    {
        private Color _colorInicio = Color.FromArgb(122, 44, 166);
        private Color _colorFin = Color.FromArgb(142, 205, 118);
        private float _grosor = 2F;

        public PanelPildora()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        [Category("Appearance")]
        public Color ColorBordeInicio { get => _colorInicio; set { _colorInicio = value; Invalidate(); } }

        [Category("Appearance")]
        public Color ColorBordeFin { get => _colorFin; set { _colorFin = value; Invalidate(); } }

        [Category("Appearance"), DefaultValue(2F)]
        public float GrosorBorde { get => _grosor; set { _grosor = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? SystemColors.Control);
            if (Width < 4 || Height < 4)
                return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            float mitad = _grosor / 2F;
            RectangleF rect = new RectangleF(mitad, mitad, Width - _grosor - 1, Height - _grosor - 1);
            using GraphicsPath path = GraficosLogin.RectanguloRedondeado(rect, rect.Height / 2F);

            using (SolidBrush relleno = new SolidBrush(BackColor))
                g.FillPath(relleno, path);

            using LinearGradientBrush degradado = new LinearGradientBrush(
                new Rectangle(0, 0, Width, Height), _colorInicio, _colorFin, 20F);
            using Pen lapiz = new Pen(degradado, _grosor);
            g.DrawPath(lapiz, path);
        }
    }

    /// <summary>Botón en forma de píldora con degradado horizontal.</summary>
    public class BotonDegradado : Button
    {
        private Color _colorInicio = Color.FromArgb(112, 40, 160);
        private Color _colorFin = Color.FromArgb(140, 205, 118);
        private bool _encima;
        private bool _presionado;

        public BotonDegradado()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
            ForeColor = Color.White;
        }

        [Category("Appearance")]
        public Color ColorInicio { get => _colorInicio; set { _colorInicio = value; Invalidate(); } }

        [Category("Appearance")]
        public Color ColorFin { get => _colorFin; set { _colorFin = value; Invalidate(); } }

        protected override void OnMouseEnter(EventArgs e) { _encima = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _encima = false; _presionado = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _presionado = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _presionado = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? SystemColors.Control);
            if (Width < 4 || Height < 4)
                return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color inicio = _colorInicio;
            Color fin = _colorFin;
            if (!Enabled)
            {
                inicio = Color.FromArgb(190, 190, 196);
                fin = Color.FromArgb(214, 214, 218);
            }
            else if (_presionado)
            {
                inicio = GraficosLogin.Mezclar(inicio, Color.Black, 0.18F);
                fin = GraficosLogin.Mezclar(fin, Color.Black, 0.18F);
            }
            else if (_encima)
            {
                inicio = GraficosLogin.Mezclar(inicio, Color.White, 0.14F);
                fin = GraficosLogin.Mezclar(fin, Color.White, 0.14F);
            }

            RectangleF rect = new RectangleF(0.5F, 0.5F, Width - 2, Height - 2);
            using GraphicsPath path = GraficosLogin.RectanguloRedondeado(rect, rect.Height / 2F);
            using LinearGradientBrush pincel = new LinearGradientBrush(
                new Rectangle(0, 0, Width, Height), inicio, fin, LinearGradientMode.Horizontal);
            g.FillPath(pincel, path);

            TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width, Height), ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }
    }

    /// <summary>Cuadro de texto que muestra un texto gris cuando está vacío y sin foco.</summary>
    public class TextBoxMarcador : TextBox
    {
        private const int WM_PAINT = 0x000F;
        private string _marcador = "";
        private Color _colorMarcador = Color.FromArgb(150, 150, 156);

        [Category("Appearance"), DefaultValue("")]
        public string Marcador { get => _marcador; set { _marcador = value ?? ""; Invalidate(); } }

        [Category("Appearance")]
        public Color ColorMarcador { get => _colorMarcador; set { _colorMarcador = value; Invalidate(); } }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg != WM_PAINT || Text.Length != 0 || Focused || _marcador.Length == 0)
                return;

            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
            flags |= TextAlign switch
            {
                HorizontalAlignment.Center => TextFormatFlags.HorizontalCenter,
                HorizontalAlignment.Right => TextFormatFlags.Right,
                _ => TextFormatFlags.Left
            };

            using Graphics g = CreateGraphics();
            TextRenderer.DrawText(g, _marcador, Font, ClientRectangle, _colorMarcador, BackColor, flags);
        }
    }

    /// <summary>Panel que dibuja una imagen a todo el área (recortada al centro) y puede verla en blanco y negro.</summary>
    public class PanelImagenFondo : Panel
    {
        private Image? _imagen;
        private Color? _colorFiltro;

        public PanelImagenFondo()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        [Category("Appearance")]
        public Image? Imagen { get => _imagen; set { _imagen = value; Invalidate(); } }

        /// <summary>Color con el que se tiñe la imagen (en tonos de gris). Null = imagen original.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color? ColorFiltro { get => _colorFiltro; set { _colorFiltro = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.FromArgb(64, 64, 64));
            if (Width < 2 || Height < 2)
                return;

            if (_imagen != null)
            {
                float escala = Math.Max((float)Width / _imagen.Width, (float)Height / _imagen.Height);
                float origenAncho = Width / escala;
                float origenAlto = Height / escala;
                RectangleF origen = new RectangleF(
                    (_imagen.Width - origenAncho) / 2F,
                    (_imagen.Height - origenAlto) / 2F,
                    origenAncho,
                    origenAlto);

                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using ImageAttributes atributos = new ImageAttributes();
                if (_colorFiltro.HasValue)
                {
                    // Blanco y negro "teñido": las sombras toman el color del servidor y las luces siguen blancas.
                    // salida = gris * (1 - t) + t, con t proporcional a cada componente del color.
                    Color c = _colorFiltro.Value;
                    const float fuerza = 0.65F;
                    float tr = fuerza * c.R / 255F, tg = fuerza * c.G / 255F, tb = fuerza * c.B / 255F;
                    ColorMatrix matriz = new ColorMatrix(new float[][]
                    {
                        new float[] { 0.299F * (1 - tr), 0.299F * (1 - tg), 0.299F * (1 - tb), 0, 0 },
                        new float[] { 0.587F * (1 - tr), 0.587F * (1 - tg), 0.587F * (1 - tb), 0, 0 },
                        new float[] { 0.114F * (1 - tr), 0.114F * (1 - tg), 0.114F * (1 - tb), 0, 0 },
                        new float[] { 0, 0, 0, 1, 0 },
                        new float[] { tr, tg, tb, 0, 1 }
                    });
                    atributos.SetColorMatrix(matriz);
                }                atributos.SetWrapMode(WrapMode.TileFlipXY);

                g.DrawImage(_imagen, new Rectangle(0, 0, Width, Height),
                    origen.X, origen.Y, origen.Width, origen.Height, GraphicsUnit.Pixel, atributos);
            }

            // Franja oscura abajo para que el texto de conexión se lea sobre cualquier parte de la imagen.
            int alto = Math.Min(72, Height);
            Rectangle franja = new Rectangle(0, Height - alto, Width, alto);
            using LinearGradientBrush sombra = new LinearGradientBrush(
                franja, Color.FromArgb(0, 0, 0, 0), Color.FromArgb(175, 0, 0, 0), LinearGradientMode.Vertical);
            g.FillRectangle(sombra, franja);
        }
    }

    public enum TipoIconoLinea
    {
        Menu,
        Cerrar
    }

    /// <summary>Botón plano que dibuja un icono de líneas (menú de tres rayas o X) con suavizado.</summary>
    public class BotonIconoLinea : Control
    {
        private TipoIconoLinea _tipo = TipoIconoLinea.Menu;
        private Color _colorNormal = Color.FromArgb(150, 150, 158);
        private Color _colorEncima = Color.FromArgb(122, 44, 166);
        private bool _encima;

        public BotonIconoLinea()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
            Cursor = Cursors.Hand;
        }

        [Category("Appearance"), DefaultValue(TipoIconoLinea.Menu)]
        public TipoIconoLinea Tipo { get => _tipo; set { _tipo = value; Invalidate(); } }

        [Category("Appearance")]
        public Color ColorNormal { get => _colorNormal; set { _colorNormal = value; Invalidate(); } }

        [Category("Appearance")]
        public Color ColorEncima { get => _colorEncima; set { _colorEncima = value; Invalidate(); } }

        protected override void OnMouseEnter(EventArgs e) { _encima = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _encima = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? SystemColors.Control);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using Pen lapiz = new Pen(_encima ? _colorEncima : _colorNormal, 1.7F)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };

            float cx = Width / 2F;
            float cy = Height / 2F;

            if (_tipo == TipoIconoLinea.Menu)
            {
                float medio = 10F;
                g.DrawLine(lapiz, cx - medio, cy - 6F, cx + medio, cy - 6F);
                g.DrawLine(lapiz, cx - medio, cy, cx + medio, cy);
                g.DrawLine(lapiz, cx - medio, cy + 6F, cx + medio, cy + 6F);
            }
            else
            {
                float medio = 6F;
                g.DrawLine(lapiz, cx - medio, cy - medio, cx + medio, cy + medio);
                g.DrawLine(lapiz, cx - medio, cy + medio, cx + medio, cy - medio);
            }
        }
    }

    /// <summary>
    /// Ventana layered sin foco ni interacción que proyecta una sombra gaussiana suave
    /// (con desplazamiento hacia abajo y a la derecha) detrás de un formulario sin bordes.
    /// </summary>
    internal sealed class SombraVentana : Form
    {
        private const int WS_EX_LAYERED = 0x00080000;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const int SW_HIDE = 0;
        private const int SW_SHOWNOACTIVATE = 4;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const byte AC_SRC_OVER = 0x00;
        private const byte AC_SRC_ALPHA = 0x01;
        private const int ULW_ALPHA = 0x02;

        private readonly Form _dueno;
        private int _radio;
        private readonly int _desplazamientoX;
        private readonly int _desplazamientoY;
        private readonly int _difuminado;
        private readonly byte _opacidadMaxima;

        private int _margenIzq;
        private int _margenArr;
        private int _margenDer;
        private int _margenAba;
        private Size _ultimoTamanoDueno;

        public SombraVentana(
            Form dueno,
            int radio = 14,
            int desplazamientoX = 5,
            int desplazamientoY = 6,
            int difuminado = 10,
            byte opacidadMaxima = 85)
        {
            _dueno = dueno;
            _radio = radio;
            _desplazamientoX = desplazamientoX;
            _desplazamientoY = desplazamientoY;
            _difuminado = difuminado;
            _opacidadMaxima = opacidadMaxima;

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Enabled = false;
            TabStop = false;

            int radioBlur = Math.Max(1, _difuminado / 2);
            int alcanceBlur = (radioBlur * 3) + 2;
            _margenIzq = Math.Max(4, alcanceBlur - _desplazamientoX);
            _margenArr = Math.Max(4, alcanceBlur - _desplazamientoY);
            _margenDer = alcanceBlur + Math.Max(0, _desplazamientoX);
            _margenAba = alcanceBlur + Math.Max(0, _desplazamientoY);
        }

        public int Radio
        {
            get => _radio;
            set
            {
                if (_radio == value)
                    return;
                _radio = Math.Max(0, value);
                _ultimoTamanoDueno = Size.Empty;
            }
        }

        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
                return cp;
            }
        }

        public void Sincronizar(bool forzarRedibujo = false)
        {
            if (IsDisposed || _dueno.IsDisposed || !_dueno.IsHandleCreated)
                return;

            if (!_dueno.Visible || _dueno.WindowState == FormWindowState.Minimized)
            {
                if (IsHandleCreated)
                    ShowWindow(Handle, SW_HIDE);
                return;
            }

            if (!IsHandleCreated)
                CreateHandle();

            int ancho = _dueno.Width + _margenIzq + _margenDer;
            int alto = _dueno.Height + _margenArr + _margenAba;
            int x = _dueno.Left - _margenIzq;
            int y = _dueno.Top - _margenArr;

            if (forzarRedibujo || _ultimoTamanoDueno != _dueno.Size)
            {
                _ultimoTamanoDueno = _dueno.Size;
                RenderizarSombra(ancho, alto, x, y);
            }

            ShowWindow(Handle, SW_SHOWNOACTIVATE);
            SetWindowPos(Handle, _dueno.Handle, x, y, ancho, alto, SWP_NOACTIVATE | SWP_NOSIZE);
        }

        public void Ocultar()
        {
            if (!IsDisposed && IsHandleCreated)
                ShowWindow(Handle, SW_HIDE);
        }

        private void RenderizarSombra(int ancho, int alto, int x, int y)
        {
            if (ancho <= 0 || alto <= 0)
                return;

            using Bitmap bmp = CrearMapaSombra(ancho, alto);
            IntPtr screenDc = GetDC(IntPtr.Zero);
            IntPtr memDc = CreateCompatibleDC(screenDc);
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr oldBitmap = IntPtr.Zero;

            try
            {
                hBitmap = bmp.GetHbitmap(Color.FromArgb(0));
                oldBitmap = SelectObject(memDc, hBitmap);

                SIZE size = new SIZE { cx = ancho, cy = alto };
                POINT pointSource = new POINT { x = 0, y = 0 };
                POINT topPos = new POINT { x = x, y = y };
                BLENDFUNCTION blend = new BLENDFUNCTION
                {
                    BlendOp = AC_SRC_OVER,
                    BlendFlags = 0,
                    SourceConstantAlpha = 255,
                    AlphaFormat = AC_SRC_ALPHA
                };

                UpdateLayeredWindow(Handle, screenDc, ref topPos, ref size, memDc, ref pointSource, 0, ref blend, ULW_ALPHA);
            }
            finally
            {
                if (oldBitmap != IntPtr.Zero)
                    SelectObject(memDc, oldBitmap);
                if (hBitmap != IntPtr.Zero)
                    DeleteObject(hBitmap);
                DeleteDC(memDc);
                ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        private Bitmap CrearMapaSombra(int ancho, int alto)
        {
            using Bitmap mascara = new Bitmap(ancho, alto, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(mascara))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Silueta desplazada hacia el lado inferior derecho.
                RectangleF rectSombra = new RectangleF(
                    _margenIzq + _desplazamientoX,
                    _margenArr + _desplazamientoY,
                    _dueno.Width,
                    _dueno.Height);
                using GraphicsPath pathSombra = GraficosLogin.RectanguloRedondeado(rectSombra, _radio);
                using SolidBrush pincelSombra = new SolidBrush(Color.FromArgb(_opacidadMaxima, 0, 0, 0));
                g.FillPath(pincelSombra, pathSombra);
            }

            // Extrae el canal alfa y aplica 3 pasadas de box blur separable (aproxima un blur gaussiano suave).
            byte[] alpha = new byte[ancho * alto];
            Rectangle area = new Rectangle(0, 0, ancho, alto);
            BitmapData srcData = mascara.LockBits(area, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                int stride = srcData.Stride;
                byte[] row = new byte[stride];
                for (int y = 0; y < alto; y++)
                {
                    Marshal.Copy(IntPtr.Add(srcData.Scan0, y * stride), row, 0, stride);
                    int dstOffset = y * ancho;
                    for (int x = 0; x < ancho; x++)
                        alpha[dstOffset + x] = row[(x * 4) + 3];
                }
            }
            finally
            {
                mascara.UnlockBits(srcData);
            }

            int radioBlur = Math.Max(1, _difuminado / 2);
            byte[] temp = new byte[alpha.Length];
            for (int pasada = 0; pasada < 3; pasada++)
            {
                BoxBlurHorizontal(alpha, temp, ancho, alto, radioBlur);
                BoxBlurVertical(temp, alpha, ancho, alto, radioBlur);
            }

            // Genera el bitmap final premultiplicado (para negro RGB=0, premultiplicado es simplemente (0,0,0,alpha)).
            Bitmap resultado = new Bitmap(ancho, alto, PixelFormat.Format32bppPArgb);
            BitmapData dstData = resultado.LockBits(area, ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
            try
            {
                int stride = dstData.Stride;
                byte[] row = new byte[stride];
                for (int y = 0; y < alto; y++)
                {
                    Array.Clear(row, 0, row.Length);
                    int srcOffset = y * ancho;
                    for (int x = 0; x < ancho; x++)
                        row[(x * 4) + 3] = alpha[srcOffset + x];
                    Marshal.Copy(row, 0, IntPtr.Add(dstData.Scan0, y * stride), stride);
                }
            }
            finally
            {
                resultado.UnlockBits(dstData);
            }

            return resultado;
        }

        private static void BoxBlurHorizontal(byte[] origen, byte[] destino, int ancho, int alto, int radio)
        {
            float divisor = 1F / ((radio * 2) + 1);
            for (int y = 0; y < alto; y++)
            {
                int fila = y * ancho;
                int suma = origen[fila] * (radio + 1);
                for (int x = 1; x <= radio; x++)
                    suma += origen[fila + Math.Min(x, ancho - 1)];

                for (int x = 0; x < ancho; x++)
                {
                    destino[fila + x] = (byte)Math.Clamp((int)(suma * divisor + 0.5F), 0, 255);
                    int sale = Math.Max(0, x - radio);
                    int entra = Math.Min(ancho - 1, x + radio + 1);
                    suma += origen[fila + entra] - origen[fila + sale];
                }
            }
        }

        private static void BoxBlurVertical(byte[] origen, byte[] destino, int ancho, int alto, int radio)
        {
            float divisor = 1F / ((radio * 2) + 1);
            for (int x = 0; x < ancho; x++)
            {
                int suma = origen[x] * (radio + 1);
                for (int y = 1; y <= radio; y++)
                    suma += origen[Math.Min(y, alto - 1) * ancho + x];

                for (int y = 0; y < alto; y++)
                {
                    destino[y * ancho + x] = (byte)Math.Clamp((int)(suma * divisor + 0.5F), 0, 255);
                    int sale = Math.Max(0, y - radio);
                    int entra = Math.Min(alto - 1, y + radio + 1);
                    suma += origen[entra * ancho + x] - origen[sale * ancho + x];
                }
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int x, y; }

        [StructLayout(LayoutKind.Sequential)]
        private struct SIZE { public int cx, cy; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UpdateLayeredWindow(
            IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize,
            IntPtr hdcSrc, ref POINT pprSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);

        [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hDC);
        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr hObject);
    }
}
