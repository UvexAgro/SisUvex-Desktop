namespace SisUvex.Catalogos.Metods.DataGridViews
{
    /// <summary>
    /// Acomodo de columnas de un grid para un usuario. Se guarda como JSON en <c>Sys_UserGridLayout</c>
    /// y no depende de WinForms, para que otras plataformas (web, AntdUI) lo lean igual.
    /// Orden, visibilidad y congelado se comparten entre plataformas; el ancho se guarda por plataforma, a 96 DPI.
    /// </summary>
    internal sealed class GridLayout
    {
        public const string PlatformDesktop = "desktop";

        public int Version { get; set; } = 1;
        public List<GridLayoutColumn> Columns { get; set; } = new();

        public GridLayoutColumn? Find(string key) => Columns.FirstOrDefault(c => c.Key == key);
    }

    internal sealed class GridLayoutColumn
    {
        /// <summary>Nombre del campo de origen (alias del SELECT / vista).</summary>
        public string Key { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool Visible { get; set; } = true;
        public bool Frozen { get; set; }
        /// <summary>Ancho por plataforma (<see cref="GridLayout.PlatformDesktop"/>, "web"...).</summary>
        public Dictionary<string, int>? Width { get; set; }
    }
}
