using System.Runtime.CompilerServices;

namespace SisUvex.Catalogos.Metods.DataGridViews
{
    /// <summary>
    /// Adaptador entre <see cref="GridLayout"/> y un <see cref="DataGridView"/>: aplica el acomodo del usuario
    /// después de cada enlace, ofrece el menú del encabezado (clic derecho) y guarda al cerrar el formulario.
    /// Solo oculta columnas: las que el código oculta (ids, Activo2, auditoría...) nunca se vuelven visibles.
    /// </summary>
    internal sealed class ClsGridLayoutDgv
    {
        private static readonly ConditionalWeakTable<DataGridView, ClsGridLayoutDgv> attached = new();

        private readonly record struct ColumnState(int DisplayIndex, bool Visible, bool Frozen, int Width);

        private readonly DataGridView dgv;
        private readonly string gridKey;
        private readonly int version;

        private GridLayout? layout;
        private bool loaded;
        private bool pendingSave;
        private bool formHooked;
        private readonly HashSet<string> userHidden = new(StringComparer.Ordinal);
        private Dictionary<string, ColumnState> snapshot = new(StringComparer.Ordinal);

        private ClsGridLayoutDgv(DataGridView dgv, string gridKey, int version)
        {
            this.dgv = dgv;
            this.gridKey = gridKey;
            this.version = version;

            dgv.AllowUserToOrderColumns = true;
            dgv.ColumnHeaderMouseClick += OnColumnHeaderMouseClick;
        }

        /// <param name="gridKey">Llave lógica e independiente del formulario (p. ej. <c>archivo.workPlan</c>, <c>archivo.workPlan.gtin</c>), la misma en todas las plataformas.</param>
        /// <param name="version">Al subirla se descartan los acomodos guardados con una versión distinta.</param>
        public static ClsGridLayoutDgv Attach(DataGridView dgv, string gridKey, int version = 1)
        {
            if (attached.TryGetValue(dgv, out ClsGridLayoutDgv? existing))
                return existing;

            var adapter = new ClsGridLayoutDgv(dgv, gridKey, version);
            attached.Add(dgv, adapter);
            return adapter;
        }

        public static ClsGridLayoutDgv? TryGet(DataGridView dgv)
        {
            return attached.TryGetValue(dgv, out ClsGridLayoutDgv? adapter) ? adapter : null;
        }

        /// <summary>
        /// Asigna el origen de datos y aplica el acomodo. <paramref name="configure"/> corre después de enlazar
        /// y antes del acomodo: ahí se ocultan las columnas técnicas.
        /// </summary>
        public static void SetDataSource(DataGridView dgv, object? dataSource, string gridKey, Action? configure = null, int version = 1)
        {
            ClsDGVCatalog.PrepareGridForBinding(dgv);
            dgv.DataSource = dataSource;
            configure?.Invoke();
            ClsDGVCatalog.ApplyOneShotAutoSize(dgv);
            Attach(dgv, gridKey, version).Apply();
        }

        /// <summary>Vuelve a aplicar el acomodo si el grid ya lo tiene. Para recargas hechas por una clase compartida.</summary>
        public static void RebindIfAttached(DataGridView dgv, object? dataSource)
        {
            ClsGridLayoutDgv? layout = TryGet(dgv);
            if (layout != null)
                ClsDGVCatalog.PrepareGridForBinding(dgv);

            dgv.DataSource = dataSource;

            if (layout != null)
            {
                ClsDGVCatalog.ApplyOneShotAutoSize(dgv);
                layout.Apply();
            }
        }

        /// <summary>Aplica el acomodo a las columnas actuales. Llamar después de enlazar y de ocultar columnas por código.</summary>
        public void Apply()
        {
            HookForm();

            if (!loaded)
            {
                layout = ClsGridLayoutStore.Get(gridKey);
                if (layout != null && layout.Version != version)
                    layout = null;
                loaded = true;
            }

            userHidden.Clear();

            if (layout != null && dgv.Columns.Count > 0)
            {
                List<DataGridViewColumn> columns = ApplyOrder(layout);

                DataGridViewColumn? lastFrozen = null;
                foreach (DataGridViewColumn c in columns)
                {
                    GridLayoutColumn? saved = layout.Find(Key(c));
                    if (saved == null)
                        continue;

                    if (!saved.Visible)
                    {
                        if (c.Visible && VisibleCount() > 1)
                            c.Visible = false;

                        if (!c.Visible)
                            userHidden.Add(Key(c));
                    }

                    if (TracksWidth(c) && saved.Width != null && saved.Width.TryGetValue(GridLayout.PlatformDesktop, out int width))
                        c.Width = Math.Max(c.MinimumWidth, FromLogical(width));

                    if (saved.Frozen && c.Visible)
                        lastFrozen = c;
                }

                ReapplyAfterBinding(lastFrozen == null ? null : Key(lastFrozen));
            }

            TakeSnapshot();
        }

        private List<DataGridViewColumn> ApplyOrder(GridLayout source)
        {
            List<DataGridViewColumn> columns = dgv.Columns.Cast<DataGridViewColumn>()
                .OrderBy(c => source.Find(Key(c))?.Order ?? int.MaxValue)
                .ThenBy(c => c.DisplayIndex)
                .ToList();

            foreach (DataGridViewColumn c in columns)
                c.Frozen = false;

            for (int i = 0; i < columns.Count; i++)
                columns[i].DisplayIndex = i;

            return columns;
        }

        /// <summary>
        /// Antes de cambiar el DataSource: conserva los cambios pendientes y descongela, porque WinForms lanza
        /// InvalidOperationException si al regenerar columnas queda una congelada después de una que no lo está.
        /// </summary>
        public void BeforeBinding()
        {
            CapturePending();
            Unfreeze();
        }

        /// <summary>
        /// Al mostrarse el formulario (después del Load) el DataGridView vuelve a insertar sus columnas enlazadas:
        /// conserva visibilidad y ancho pero recalcula el orden. Por eso el orden y el congelado se vuelven a aplicar
        /// cuando termina de procesarse el mensaje actual.
        /// </summary>
        private void ReapplyAfterBinding(string? frozenKey)
        {
            void Reapply()
            {
                if (dgv.IsDisposed || layout == null)
                    return;

                ApplyOrder(layout);

                DataGridViewColumn? column = frozenKey == null
                    ? null
                    : dgv.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => Key(c) == frozenKey);

                if (column != null && column.Visible)
                {
                    try
                    {
                        column.Frozen = true;
                    }
                    catch (InvalidOperationException)
                    {
                    }
                }

                TakeSnapshot();
            }

            if (dgv.IsHandleCreated)
                dgv.BeginInvoke(Reapply);
            else
                Reapply();
        }

        /// <summary>
        /// Conserva en memoria los cambios del usuario antes de que se regeneren las columnas (nueva búsqueda).
        /// Se guardan en la base de datos al cerrar el formulario.
        /// </summary>
        public void CapturePending()
        {
            GridLayout? changed = BuildChangedLayout();
            if (changed == null)
                return;

            layout = changed;
            pendingSave = true;
            TakeSnapshot();
        }

        public void SaveIfChanged()
        {
            CapturePending();
            if (!pendingSave || layout == null)
                return;

            ClsGridLayoutStore.Save(gridKey, layout);
            pendingSave = false;
        }

        public void Reset()
        {
            ClsGridLayoutStore.Delete(gridKey);
            layout = null;
            pendingSave = false;

            foreach (DataGridViewColumn c in dgv.Columns)
                c.Frozen = false;

            foreach (DataGridViewColumn c in dgv.Columns.Cast<DataGridViewColumn>().OrderBy(c => c.Index).ToList())
                c.DisplayIndex = c.Index;

            foreach (DataGridViewColumn c in dgv.Columns)
            {
                if (userHidden.Contains(Key(c)))
                    c.Visible = true;
            }
            userHidden.Clear();

            ClsDGVCatalog.AutoSizeColumnsOnce(dgv, DataGridViewAutoSizeColumnMode.DisplayedCells);
            TakeSnapshot();
        }

        private GridLayout? BuildChangedLayout()
        {
            if (dgv.Columns.Count == 0 || snapshot.Count == 0)
                return null;

            bool changed = false;
            GridLayout result = ClsGridLayoutStore.Clone(layout) ?? new GridLayout { Version = version };

            foreach (DataGridViewColumn c in dgv.Columns)
            {
                string key = Key(c);
                if (!IsManageable(c) || !snapshot.TryGetValue(key, out ColumnState before))
                    continue;

                bool widthChanged = TracksWidth(c) && c.Visible && before.Width != c.Width;
                if (before.DisplayIndex != c.DisplayIndex || before.Visible != c.Visible || before.Frozen != c.Frozen || widthChanged)
                    changed = true;

                GridLayoutColumn? entry = result.Find(key);
                if (entry == null)
                {
                    entry = new GridLayoutColumn { Key = key };
                    result.Columns.Add(entry);
                }

                entry.Order = c.DisplayIndex;
                entry.Visible = c.Visible;
                entry.Frozen = c.Frozen && c.Visible;

                if (widthChanged || (c.Visible && entry.Width?.ContainsKey(GridLayout.PlatformDesktop) == true))
                {
                    entry.Width ??= new Dictionary<string, int>();
                    entry.Width[GridLayout.PlatformDesktop] = ToLogical(c.Width);
                }
            }

            return changed ? result : null;
        }

        private void TakeSnapshot()
        {
            snapshot = new Dictionary<string, ColumnState>(StringComparer.Ordinal);
            foreach (DataGridViewColumn c in dgv.Columns)
                snapshot[Key(c)] = new ColumnState(c.DisplayIndex, c.Visible, c.Frozen, c.Width);
        }

        private void HookForm()
        {
            if (formHooked)
                return;

            Form? form = dgv.FindForm();
            if (form == null)
                return;

            form.FormClosing += (_, _) => SaveIfChanged();
            formHooked = true;
        }

        private void OnColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.ColumnIndex < 0)
                return;

            DataGridViewColumn column = dgv.Columns[e.ColumnIndex];
            var menu = new ContextMenuStrip();

            var hideItem = new ToolStripMenuItem($"Ocultar \"{HeaderText(column)}\"", null, (_, _) => SetVisible(column, false));
            hideItem.Enabled = VisibleCount() > 1;
            menu.Items.Add(hideItem);

            menu.Items.Add(column.Frozen
                ? new ToolStripMenuItem("Descongelar columnas", null, (_, _) => Unfreeze())
                : new ToolStripMenuItem("Congelar hasta esta columna", null, (_, _) => FreezeThrough(column)));

            var columnsItem = new ToolStripMenuItem("Columnas");
            foreach (DataGridViewColumn c in dgv.Columns.Cast<DataGridViewColumn>().Where(IsManageable).OrderBy(c => c.DisplayIndex))
            {
                var item = new ToolStripMenuItem(HeaderText(c)) { Checked = c.Visible, CheckOnClick = true };
                item.CheckedChanged += (_, _) =>
                {
                    if (!item.Checked && VisibleCount() <= 1)
                    {
                        item.Checked = true;
                        return;
                    }
                    SetVisible(c, item.Checked);
                };
                columnsItem.DropDownItems.Add(item);
            }
            columnsItem.DropDown.Closing += (_, args) =>
            {
                if (args.CloseReason == ToolStripDropDownCloseReason.ItemClicked)
                    args.Cancel = true;
            };

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(columnsItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Ajustar anchos al contenido", null, (_, _) => ClsDGVCatalog.AutoSizeColumnsOnce(dgv, DataGridViewAutoSizeColumnMode.AllCells));
            menu.Items.Add("Restablecer diseño", null, (_, _) => Reset());

            menu.Closed += (_, _) => dgv.BeginInvoke(menu.Dispose);
            menu.Show(Cursor.Position);
        }

        private void SetVisible(DataGridViewColumn column, bool visible)
        {
            if (!visible && VisibleCount() <= 1)
                return;

            column.Visible = visible;
            if (visible)
                userHidden.Remove(Key(column));
            else
                userHidden.Add(Key(column));
        }

        private void FreezeThrough(DataGridViewColumn column)
        {
            Unfreeze();
            column.Frozen = true;
        }

        private void Unfreeze()
        {
            foreach (DataGridViewColumn c in dgv.Columns)
                c.Frozen = false;
        }

        private bool IsManageable(DataGridViewColumn column) => column.Visible || userHidden.Contains(Key(column));

        private int VisibleCount() => dgv.Columns.Cast<DataGridViewColumn>().Count(c => c.Visible);

        private static bool TracksWidth(DataGridViewColumn column) => column.InheritedAutoSizeMode == DataGridViewAutoSizeColumnMode.None;

        private static string Key(DataGridViewColumn column) =>
            string.IsNullOrEmpty(column.DataPropertyName) ? column.Name : column.DataPropertyName;

        private static string HeaderText(DataGridViewColumn column) => column.HeaderText.Replace("\n", " ");

        private int ToLogical(int width) => (int)Math.Round(width * 96.0 / dgv.DeviceDpi);

        private int FromLogical(int width) => (int)Math.Round(width * dgv.DeviceDpi / 96.0);
    }
}
