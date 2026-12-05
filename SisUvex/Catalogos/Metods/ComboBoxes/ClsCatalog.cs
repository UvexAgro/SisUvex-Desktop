namespace SisUvex.Catalogos.Metods.ComboBoxes
{
    /// <summary>
    /// Datos comunes de un catálogo para el caché de combos:
    /// tabla principal, consultas por clave y tablas que invalidan el caché.
    /// Si <see cref="CacheTables"/> está vacío, el caché observa solo <see cref="TableName"/>.
    /// </summary>
    internal sealed class ClsCatalog
    {
        public string TableName { get; }
        public IReadOnlyList<string> CacheTables { get; }
        public IReadOnlyDictionary<string, string> Queries { get; }

        private ClsCatalog(string tableName, IReadOnlyDictionary<string, string> queries, IReadOnlyList<string> cacheTables)
        {
            TableName = tableName;
            Queries = queries;
            CacheTables = cacheTables;
        }

        public static ClsCatalog Of(string tableName, string key, string query, params string[] cacheTables)
        {
            return Of(tableName, new Dictionary<string, string> { [key] = query }, cacheTables);
        }

        public static ClsCatalog Of(string tableName, IReadOnlyDictionary<string, string> queries, params string[] cacheTables)
        {
            if (queries == null || queries.Count == 0)
                throw new ArgumentException("El catálogo debe registrar al menos una consulta.", nameof(queries));

            return new ClsCatalog(
                tableName,
                new Dictionary<string, string>(queries, StringComparer.Ordinal),
                cacheTables ?? Array.Empty<string>());
        }
    }
}
