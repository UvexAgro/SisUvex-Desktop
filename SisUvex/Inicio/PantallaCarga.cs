using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using SisUvex.Configuracion;

namespace SisUvex.Inicio
{
    public partial class PantallaCarga : Form
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;
        private const int WM_ACTIVATE = 0x0006;
        private const int WM_WINDOWPOSCHANGED = 0x0047;
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWA_BORDER_COLOR = 34;
        private const int DWMWCP_ROUND = 2;
        private const uint DWMWA_COLOR_NONE = 0xFFFFFFFE;
        private const int RadioEsquinaFallback = 10;

        private SombraVentana? _sombra;
        private bool _usaRedondeoDwm;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref uint attrValue, int attrSize);

        public PantallaCarga()
        {
            InitializeComponent();
            CentrarVerticalmente(txbUser, pnlUsuario);
            CentrarVerticalmente(txbPassword, pnlPassword);
            if (!DesignMode)
            {
                _sombra = new SombraVentana(this, radio: RadioEsquinaFallback, desplazamientoX: 5, desplazamientoY: 6, difuminado: 10, opacidadMaxima: 85);
                Disposed += (_, _) =>
                {
                    _sombra?.Dispose();
                    _sombra = null;
                };
            }
        }

        private void AplicarEsquinasRedondeadas()
        {
            if (DesignMode || Width < 4 || Height < 4 || !IsHandleCreated)
                return;

            // En Windows 11 DWM redondea las esquinas por hardware con antialiasing perfecto (sin bordes pixelados).
            int preferencia = DWMWCP_ROUND;
            if (DwmSetWindowAttribute(Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preferencia, sizeof(int)) == 0)
            {
                _usaRedondeoDwm = true;
                uint sinBorde = DWMWA_COLOR_NONE;
                _ = DwmSetWindowAttribute(Handle, DWMWA_BORDER_COLOR, ref sinBorde, sizeof(uint));

                if (Region != null)
                {
                    Region anterior = Region;
                    Region = null;
                    anterior.Dispose();
                }

                if (_sombra != null)
                    _sombra.Radio = (int)Math.Round(8 * (DeviceDpi / 96.0));
                return;
            }

            // Fallback para Windows 10 (donde DWMWA_WINDOW_CORNER_PREFERENCE no existe).
            _usaRedondeoDwm = false;
            int radio = (int)Math.Round(RadioEsquinaFallback * (DeviceDpi / 96.0));
            if (_sombra != null)
                _sombra.Radio = radio;

            Region? prev = Region;
            using GraphicsPath path = GraficosLogin.RectanguloRedondeado(new RectangleF(0, 0, Width, Height), radio);
            Region = new Region(path);
            prev?.Dispose();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            AplicarEsquinasRedondeadas();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AplicarEsquinasRedondeadas();
            _sombra?.Sincronizar(forzarRedibujo: true);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
                _sombra?.Sincronizar();
            else
                _sombra?.Ocultar();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_usaRedondeoDwm || Width < 4 || Height < 4)
                return;

            int radio = (int)Math.Round(RadioEsquinaFallback * (DeviceDpi / 96.0));
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using GraphicsPath path = GraficosLogin.RectanguloRedondeado(new RectangleF(0.5F, 0.5F, Width - 1F, Height - 1F), radio);
            using Pen borde = new Pen(Color.FromArgb(30, 0, 0, 0), 1F);
            e.Graphics.DrawPath(borde, path);
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if ((m.Msg == WM_WINDOWPOSCHANGED || m.Msg == WM_ACTIVATE) && Visible && _sombra != null)
                _sombra.Sincronizar();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_sombra != null)
            {
                _sombra.Close();
                _sombra.Dispose();
                _sombra = null;
            }
            base.OnFormClosed(e);
        }

        private static void CentrarVerticalmente(Control campo, Control contenedor)
        {
            campo.Top = Math.Max((contenedor.Height - campo.Height) / 2, 0);
        }

        private void PantallaCarga_Load(object sender, EventArgs e)
        {
            ClsXmlArchivos.CrearXmlInicio();

            ClsXmlArchivos xml = new ClsXmlArchivos();
            xml.PutInTempFile();
            ClsConfig conf = new ClsConfig();
            conf.Leer();
            xml.DeleteXmlConTemp();

            MostrarServidorActivo();
            txbUser.Text = User.GetLastUser();
        }

        private void PantallaCarga_Shown(object sender, EventArgs e)
        {
            _sombra?.Sincronizar(forzarRedibujo: true);
            ValidarConexion();

            if (string.IsNullOrEmpty(txbUser.Text))
                txbUser.Focus();
            else
                txbPassword.Focus();
        }

        /// <summary>
        /// Muestra qué servidor está en uso: su nombre, el texto de conexión y, salvo el servidor 1,
        /// la imagen teñida con el color del servidor.
        /// </summary>
        private void MostrarServidorActivo()
        {
            ConexionServidor activo = ClsConfig.ServidorActivo;

            lblServidorActivo.Text = string.IsNullOrWhiteSpace(activo.Nombre)
                ? $"Servidor {ClsConfig.NumeroServidorActivo}"
                : activo.Nombre;
            lblCadenaConexion.Text = $"{ClsConfig.Server}\\{ClsConfig.DbConn} && {ClsConfig.DbWrite}";
            pnlImagen.ColorFiltro = ClsConfig.NumeroServidorActivo == 1 ? null : activo.ObtenerColor();
        }

        public void ValidarConexion()
        {
            SQLControl sql = new SQLControl();
            try
            {
                sql.OpenConectionWrite();
                sql.CloseConectionWrite();

                sql.OpenConectionRead();

                if (!sql.ValidateConnection())
                {
                    MessageBox.Show("No se pudo conectar a la base de datos.", "Error conexión", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                }
            }
            catch (Exception)
            {
                sql.ChangeConectionSettingsMessege();
            }
            finally
            {
                sql.CloseConectionRead();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            IniciarSesion();
        }

        public void IniciarSesion()
        {
            string userLogin = txbUser.Text.ToUpper();

            if (User.ValidateUserPassword(userLogin, txbPassword.Text))
            {
                User.SetLastUser(userLogin);
                User.SetUserInfo(userLogin);

                Hide();
                FrmMenu menu = new FrmMenu();
                menu.tsslUsuario.Text = "Usuario: " + User.GetUserName();
                menu.Show();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrecta.", "Iniciar sesión");
            }
        }

        private void btnAjustes_Click(object sender, EventArgs e)
        {
            using FrmConfiguracion configuracion = new FrmConfiguracion();
            configuracion.isFrmLoginScreen = false;
            configuracion.ShowDialog(this);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Arrastrar_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
        }
    }//class
}//namespace
