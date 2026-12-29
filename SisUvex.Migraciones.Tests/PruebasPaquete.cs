using System.Security.Cryptography;
using System.Text.Json;
using Xunit;

namespace SisUvex.Migraciones.Tests
{
    /// <summary>Pruebas que no necesitan SQL Server.</summary>
    public class PruebasPaquete
    {
        private const string SinServidor = "Data Source=127.0.0.1,1;Initial Catalog=X;User ID=x;Password=x;Connect Timeout=1";

        private static string RutaReal => Path.Combine(AppContext.BaseDirectory, "DatabaseMigrations");

        private static MigracionException Falla(string ruta, string version = "1.0.0")
        {
            return Assert.Throws<MigracionException>(() => new DatabaseMigrationRunner(SinServidor, ruta, version, _ => { }).Aplicar());
        }

        [Fact]
        public void El_paquete_incluido_conserva_los_hashes_del_manifiesto()
        {
            // Falla si git convirtió los finales de línea o si alguien editó un script a mano.
            using JsonDocument json = JsonDocument.Parse(File.ReadAllText(Path.Combine(RutaReal, "manifest.json")));
            JsonElement raiz = json.RootElement;
            var archivos = raiz.GetProperty("files").EnumerateArray().Concat(raiz.GetProperty("verification").EnumerateArray())
                .Select(f => (Ruta: f.GetProperty("path").GetString()!, Hash: f.GetProperty("sha256").GetString()!))
                .Append((Ruta: raiz.GetProperty("baseline").GetProperty("bootstrapScript").GetString()!, Hash: raiz.GetProperty("baseline").GetProperty("bootstrapSha256").GetString()!))
                .ToList();

            Assert.All(archivos, a => Assert.Equal(a.Hash, Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(RutaReal, a.Ruta)))).ToLowerInvariant()));
            Assert.Equal(archivos.Count + 1, Directory.GetFiles(RutaReal, "*", SearchOption.AllDirectories).Length);
        }

        [Fact]
        public void Un_archivo_alterado_se_rechaza_antes_de_conectar()
        {
            using var paquete = new PaquetePrueba().Escribir();
            File.AppendAllText(Path.Combine(paquete.Ruta, "bootstrap", "Base.sql"), " ");
            Assert.Contains("SHA-256", Falla(paquete.Ruta).Message);
        }

        [Fact]
        public void Un_archivo_faltante_se_rechaza()
        {
            using var paquete = new PaquetePrueba().Escribir();
            File.Delete(Path.Combine(paquete.Ruta, "verification", "Export-Schema.sql"));
            Assert.Contains("Falta un archivo", Falla(paquete.Ruta).Message);
        }

        [Theory]
        [InlineData("0.9.0", "como mínimo 1.0.0")]
        [InlineData("26.5.20.51", "máximo admitido es 1.0.0")]
        public void Una_version_de_Desktop_fuera_de_rango_se_rechaza(string version, string mensaje)
        {
            using var paquete = new PaquetePrueba().Escribir();
            Assert.Contains(mensaje, Falla(paquete.Ruta, version).Message);
        }

        [Fact]
        public void La_version_del_ensamblado_admite_el_sufijo_de_git()
        {
            using var paquete = new PaquetePrueba().Escribir();
            Assert.DoesNotContain("no es compatible", Falla(paquete.Ruta, "1.0.0+93f16b6").Message);
        }
    }
}