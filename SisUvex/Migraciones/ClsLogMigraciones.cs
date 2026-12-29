using System.Reflection;

namespace SisUvex.Migraciones
{
    /// <summary>Bitácora de las migraciones: %APPDATA%\[ensamblado]\logs\migraciones-aaaaMM.log.</summary>
    internal static class ClsLogMigraciones
    {
        public static string RutaArchivo => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            Assembly.GetExecutingAssembly().GetName().Name ?? "SisUvex",
            "logs",
            $"migraciones-{DateTime.Now:yyyyMM}.log");

        public static void Escribir(string mensaje)
        {
            try
            {
                string ruta = RutaArchivo;
                Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
                File.AppendAllText(ruta, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [Flyway] {mensaje}{Environment.NewLine}");
            }
            catch (Exception)
            {
                // No poder escribir la bitácora no debe impedir el inicio de sesión.
            }
        }
    }
}