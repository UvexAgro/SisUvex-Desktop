namespace SisUvex.Migraciones
{
    /// <summary>Error de migración con un mensaje que se puede mostrar al usuario.</summary>
    public sealed class MigracionException : Exception
    {
        public MigracionException(string message, Exception? innerException = null) : base(message, innerException)
        {
        }
    }
}