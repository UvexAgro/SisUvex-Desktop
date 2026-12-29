namespace SisUvex.Configuracion
{
    /// <summary>
    /// Carpetas de AppData\Roaming donde se guardan la configuración y la caché.
    /// Dependen del nombre del ensamblado (AssemblyName) para que otra versión instalada en el
    /// mismo equipo, como SisUvex.Pruebas, no comparta archivos con producción.
    /// </summary>
    internal static class ClsRutasDatos
    {
        private const string EnsambladoProduccion = "SisUvex";

        private static readonly string roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        private static readonly string ensamblado = typeof(ClsRutasDatos).Assembly.GetName().Name!;

        /// <summary>AppData\Roaming\[ensamblado]: impresoras y carpeta de manifiestos.</summary>
        public static readonly string AppDataFolder = Path.Combine(roaming, ensamblado);

        /// <summary>
        /// Conexiones y caché de catálogos. Producción siempre los ha guardado directamente en AppData\Roaming
        /// y debe seguir ahí para no perder la configuración de los usuarios; las demás versiones usan su propia carpeta.
        /// </summary>
        public static readonly string DataDirectory = ensamblado == EnsambladoProduccion ? roaming : AppDataFolder;
    }
}
