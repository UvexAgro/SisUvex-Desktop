using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;
using SisUvex.Configuracion;
using SisUvex.Migraciones;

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

        private async void PantallaCarga_Shown(object sender, EventArgs e)
        {
            _sombra?.Sincronizar(forzarRedibujo: true);
            if (!ValidarConexion() || !await ActualizarBaseDatos())
                return;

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

        public bool ValidarConexion()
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
                    return false;
                }
                return true;
            }
            catch (Exception)
            {
                sql.ChangeConectionSettingsMessege();
                return false;
            }
            finally
            {
                sql.CloseConectionRead();
            }
        }

        /// <summary>
        /// Revisa y, si hace falta, actualiza la base SisUvex (la de escritura) del servidor en uso con el paquete de
        /// migraciones de esta publicación. Mientras no termine bien, no se puede iniciar sesión. Cambiar de servidor
        /// reinicia la aplicación, así que cada servidor se revisa al empezar a usarlo.
        /// </summary>
        private async Task<bool> ActualizarBaseDatos()
        {
            string textoLogin = btnLogin.Text;
            HabilitarLogin(false);

            SQLControl sql = new SQLControl();
            string cadenaConexion = sql.WriteSvr();
            SQLControl.cadenaConexion = "";     // WriteSvr la deja puesta y la siguiente conexión la reutilizaría

            DatabaseMigrationRunner migraciones = new DatabaseMigrationRunner(
                cadenaConexion,
                Path.Combine(AppContext.BaseDirectory, "DatabaseMigrations"),
                VersionDesktop(),
                ClsLogMigraciones.Escribir,
                () => BeginInvoke(() => btnLogin.Text = "Actualizando base…"));

            while (true)
            {
                btnLogin.Text = "Verificando base…";
                try
                {
                    await Task.Run(migraciones.Aplicar);
                    if (IsDisposed)
                        return false;

                    btnLogin.Text = textoLogin;
                    HabilitarLogin(true);
                    return true;
                }
                catch (MigracionException ex)
                {
                    if (IsDisposed)
                        return false;

                    btnLogin.Text = "Base no disponible";
                    btnAjustes.Enabled = true;
                    string mensaje = $"No se puede iniciar sesión en este servidor.\n\n{ex.Message}\n\nDetalle: {ClsLogMigraciones.RutaArchivo}";
                    if (MessageBox.Show(this, mensaje, "Actualización de la base de datos", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error) != DialogResult.Retry)
                        return false;
                    btnAjustes.Enabled = false;
                }
            }
        }

        private void HabilitarLogin(bool habilitar)
        {
            txbUser.Enabled = habilitar;
            txbPassword.Enabled = habilitar;
            btnLogin.Enabled = habilitar;
            btnAjustes.Enabled = habilitar;
        }

        /// <summary>
        /// Versión que se compara con la compatibilidad del paquete: Version en SisUvex.csproj, igual que en la API.
        /// No es la versión de publicación de ClickOnce.
        /// </summary>
        private static string VersionDesktop()
        {
            return Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;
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
