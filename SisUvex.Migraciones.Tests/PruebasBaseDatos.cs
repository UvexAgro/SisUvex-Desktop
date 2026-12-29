using System.Data.SqlClient;
using Xunit;

namespace SisUvex.Migraciones.Tests
{
    /// <summary>
    /// Pruebas contra un SQL Server local. Se omiten si no existe la variable SISUVEX_PRUEBAS_SQL con la conexión de un
    /// administrador de la instancia. Cada prueba crea y elimina su propia base.
    /// </summary>
    public sealed class PruebasBaseDatos : IDisposable
    {
        private const string V1 = "20260102.0900";
        private const string V2 = "20260103.0900";

        private readonly string? _servidor = Environment.GetEnvironmentVariable("SISUVEX_PRUEBAS_SQL");
        private readonly string _base = "SisUvexPrueba_" + Guid.NewGuid().ToString("N");
        private readonly PaquetePrueba _paquete = new();
        private readonly List<string> _log = new();

        private string Conexion => new SqlConnectionStringBuilder(_servidor) { InitialCatalog = _base, Pooling = false }.ConnectionString;

        private void Preparar(bool conEsquema)
        {
            Skip.If(string.IsNullOrWhiteSpace(_servidor), "Falta la variable SISUVEX_PRUEBAS_SQL.");
            string origen = new SqlConnectionStringBuilder(_servidor).DataSource.ToLowerInvariant();
            Assert.True(new[] { ".", "(local)", "localhost", "127.0.0.1", "(localdb)" }.Contains(origen.Split('\\', ',')[0]),
                "Estas pruebas solo se ejecutan contra un SQL Server de este equipo.");

            Sql($"CREATE DATABASE [{_base}];", _servidor);
            Sql("CREATE TABLE dbo.Cliente (id INT NOT NULL CONSTRAINT PK_Cliente PRIMARY KEY);");
            Sql("CREATE VIEW dbo.vw_Cliente AS SELECT id FROM dbo.Cliente;");
            using (var cnn = new SqlConnection(Conexion))
            {
                cnn.Open();
                _paquete.Huella = SchemaFingerprint.ComputeFromDatabase(cnn, File.ReadAllText(Path.Combine(_paquete.Ruta, "verification", "Export-Schema.sql")));
            }
            if (!conEsquema)
                Sql("DROP VIEW dbo.vw_Cliente; DROP TABLE dbo.Cliente;");
        }

        private void Sql(string sql, string? conexion = null)
        {
            using var cnn = new SqlConnection(conexion ?? Conexion);
            cnn.Open();
            new SqlCommand(sql, cnn).ExecuteNonQuery();
        }

        private T Valor<T>(string sql)
        {
            using var cnn = new SqlConnection(Conexion);
            cnn.Open();
            return (T)new SqlCommand(sql, cnn).ExecuteScalar();
        }

        private int FilasHistorial() => Valor<int>("SELECT COUNT(*) FROM dbo.flyway_schema_history");
        private bool Existe(string objeto) => Valor<int>($"SELECT CASE WHEN OBJECT_ID('{objeto}') IS NULL THEN 0 ELSE 1 END") == 1;

        private ResultadoMigracion Aplicar(string? conexion = null)
        {
            _paquete.Escribir();
            return new DatabaseMigrationRunner(conexion ?? Conexion, _paquete.Ruta, "1.0.0", m => { lock (_log) _log.Add(m); }).Aplicar();
        }

        private string ErrorAlAplicar(string? conexion = null) => Assert.Throws<MigracionException>(() => Aplicar(conexion)).Message;

        [SkippableFact]
        public void Base_vacia_ejecuta_bootstrap_y_la_segunda_vez_no_hace_nada()
        {
            Preparar(conEsquema: false);
            _paquete.Versionada(V1, "tabla", "CREATE TABLE dbo.Pedido (id INT);\nGO\nINSERT dbo.Pedido VALUES (1);")
                .Repetible("vista", "CREATE OR ALTER VIEW dbo.vw_Pedido AS SELECT id FROM dbo.Pedido;");

            Assert.Equal(new ResultadoMigracion(2, V1, V1, false), Aplicar());
            Assert.Equal(new ResultadoMigracion(0, V1, V1, false), Aplicar());
            Assert.Equal(3, FilasHistorial());
            Assert.True(Existe("dbo.vw_Pedido"));
        }

        [SkippableFact]
        public void Base_existente_que_coincide_registra_el_baseline()
        {
            Preparar(conEsquema: true);
            Assert.Equal(0, Aplicar().Aplicadas);
            Assert.Equal("BASELINE", Valor<string>("SELECT type FROM dbo.flyway_schema_history"));
        }

        [SkippableFact]
        public void Base_existente_que_no_coincide_no_se_modifica()
        {
            Preparar(conEsquema: true);
            Sql("ALTER TABLE dbo.Cliente ADD extra INT;");
            Assert.Contains("no coincide con el baseline", ErrorAlAplicar());
            Assert.False(Existe("dbo.flyway_schema_history"));
        }

        [SkippableFact]
        public void Repetible_se_reaplica_solo_si_cambia()
        {
            Preparar(conEsquema: true);
            _paquete.Repetible("vista", "CREATE OR ALTER VIEW dbo.vw_R AS SELECT 1 AS n;");
            Assert.Equal(1, Aplicar().Aplicadas);
            Assert.Equal(0, Aplicar().Aplicadas);
            _paquete.Repetible("vista", "CREATE OR ALTER VIEW dbo.vw_R AS SELECT 2 AS n;");
            Assert.Equal(1, Aplicar().Aplicadas);
            Assert.Equal(2, Valor<int>("SELECT n FROM dbo.vw_R"));
        }

        [SkippableFact]
        public void Checksum_alterado_detiene_la_actualizacion()
        {
            Preparar(conEsquema: true);
            _paquete.Versionada(V1, "tabla", "CREATE TABLE dbo.Pedido (id INT);");
            Aplicar();
            _paquete.Versionada(V1, "tabla", "CREATE TABLE dbo.Pedido (id BIGINT);").Versionada(V2, "otra", "CREATE TABLE dbo.Otra (id INT);");
            Assert.Contains("checksum", ErrorAlAplicar());
            Assert.False(Existe("dbo.Otra"));
        }

        [SkippableFact]
        public void Script_que_falla_se_revierte_y_se_puede_corregir()
        {
            Preparar(conEsquema: true);
            _paquete.Versionada(V1, "tabla", "CREATE TABLE dbo.Pedido (id INT);")
                .Versionada(V2, "falla", "CREATE TABLE dbo.Parcial (id INT);\nGO\nSELECT * FROM dbo.NoExiste;");
            Assert.Contains("V20260103_0900__falla.sql", ErrorAlAplicar());
            Assert.True(Existe("dbo.Pedido"));
            Assert.False(Existe("dbo.Parcial"));
            Assert.Equal(2, FilasHistorial());

            _paquete.Versionada(V2, "falla", "CREATE TABLE dbo.Parcial (id INT);");
            Assert.Equal(1, Aplicar().Aplicadas);
        }

        [SkippableFact]
        public void Bootstrap_que_falla_deja_la_base_vacia()
        {
            Preparar(conEsquema: false);
            File.AppendAllText(Path.Combine(_paquete.Ruta, "bootstrap", "Base.sql"), "SELECT * FROM dbo.NoExiste;");
            ErrorAlAplicar();
            Assert.Equal(0, Valor<int>("SELECT COUNT(*) FROM sys.tables"));
        }

        [SkippableFact]
        public void Migracion_fallida_en_el_historial_detiene_la_actualizacion()
        {
            Preparar(conEsquema: true);
            Aplicar();
            Sql($"INSERT dbo.flyway_schema_history VALUES (2, '{V1}', 'x', 'SQL', 'V_x.sql', 1, 'x', GETDATE(), 0, 0);");
            Assert.Contains("migraciones fallidas", ErrorAlAplicar());
        }

        [SkippableFact]
        public void Base_mas_nueva_que_el_paquete_no_se_toca()
        {
            Preparar(conEsquema: true);
            Aplicar();
            Sql($"INSERT dbo.flyway_schema_history VALUES (2, '{V2}', 'x', 'SQL', 'V_x.sql', 1, 'x', GETDATE(), 0, 1);");
            _paquete.Versionada(V1, "tabla", "CREATE TABLE dbo.Pedido (id INT);");
            Assert.Equal(new ResultadoMigracion(0, V2, V1, true), Aplicar());
            Assert.False(Existe("dbo.Pedido"));
        }

        [SkippableFact]
        public async Task Ejecuciones_simultaneas_aplican_una_sola_vez()
        {
            Preparar(conEsquema: true);
            _paquete.Versionada(V1, "lenta", "WAITFOR DELAY '00:00:02'; CREATE TABLE dbo.Pedido (id INT);").Escribir();
            ResultadoMigracion[] resultados = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(() =>
                new DatabaseMigrationRunner(Conexion, _paquete.Ruta, "1.0.0", _ => { }).Aplicar())));
            Assert.Equal(1, resultados.Sum(r => r.Aplicadas));
            Assert.Equal(2, FilasHistorial());
        }

        [SkippableFact]
        public void Usuario_sin_permisos()
        {
            Preparar(conEsquema: true);
            string clave = "Aa1!" + Guid.NewGuid().ToString("N");
            Sql($"CREATE LOGIN [{_base}] WITH PASSWORD = '{clave}';", _servidor);
            Sql($"CREATE USER [{_base}] FOR LOGIN [{_base}];");
            string limitada = new SqlConnectionStringBuilder(Conexion) { IntegratedSecurity = false, UserID = _base, Password = clave }.ConnectionString;

            // Sin historial visible no debe creer que la base está vacía.
            Assert.Contains("no puede consultar el historial", ErrorAlAplicar(limitada));

            // Con la base al día basta con poder leer; con pendientes se explica que faltan permisos y no cambia nada.
            Aplicar();
            Sql($"ALTER ROLE db_datareader ADD MEMBER [{_base}]; ALTER ROLE db_datawriter ADD MEMBER [{_base}];");
            Assert.Equal(0, Aplicar(limitada).Aplicadas);
            _paquete.Versionada(V1, "tabla", "CREATE TABLE dbo.Pedido (id INT);");
            Assert.Contains("no tiene los permisos necesarios", ErrorAlAplicar(limitada));
            Assert.Equal(1, FilasHistorial());
        }

        [SkippableFact]
        public void Bases_del_sistema_se_rechazan()
        {
            Preparar(conEsquema: true);
            string master = new SqlConnectionStringBuilder(Conexion) { InitialCatalog = "master" }.ConnectionString;
            Assert.Contains("Debe ser la base SisUvex", ErrorAlAplicar(master));
        }

        public void Dispose()
        {
            _paquete.Dispose();
            if (string.IsNullOrWhiteSpace(_servidor))
                return;
            Sql($@"
IF DB_ID('{_base}') IS NOT NULL BEGIN ALTER DATABASE [{_base}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{_base}]; END
IF SUSER_ID('{_base}') IS NOT NULL DROP LOGIN [{_base}];", _servidor);
        }
    }
}