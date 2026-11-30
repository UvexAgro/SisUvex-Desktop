using NPOI.SS.UserModel;
using SisUvex.Catalogos.Metods.Querys;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SisUvex.Catalogos.Metods.DataGridViews
{
    internal class ClsDGVCatalog
    {
        public string idColumn = ClsObject.Column.id;
        public string id2Column = "id2"; //PARA CUANDO TIENE 2 IDs COMPUESTAS
        public string activeColumn = ClsObject.Column.active;
        private string activeColumnHide = ClsObject.Column.active + "2";
        List<string?> lsHideColumns = new();
        readonly List<string?> lsAuditColumns = new();
        //public string queryCatalog;
        public DataGridView dgvCatalog;
        public DataTable dtCatalog;
        //public Button btnRemoved;

        /// <summary>Configuración de búsqueda <c>OR + LIKE</c> sobre <see cref="dtCatalog"/> (instancia vinculada a este DGV de catálogo).</summary>
        public CatalogDataViewTextSearch TextSearch { get; }

        ///===== LAS COLUMNAS ACTIVE Y ACTIVE2, la 1 es el que muestra y jala el valor para cambiar el color a rojo y verde, el active2 es para mantener el valor y para seguir mostrando la fila por ejemplo: si está mostrando solo "activos" pero la fila seleccionada se hizo "inactivo" sin esta columna se desapareceria de las filas mostradas, con esta columna lo sigue mostrando, para efectos prácticos y el usuario siga viendo esa fila y reconozca cual fue la modificada. ===///

        public ClsDGVCatalog(DataGridView dgvCatalog, DataTable dtCatalog)
            : this(dgvCatalog, dtCatalog, null, null)
        {
        }

        public ClsDGVCatalog(DataGridView dgvCatalog, DataTable dtCatalog, string? idColumnName, string? activeColumnName)
        {
            if (!string.IsNullOrWhiteSpace(idColumnName))
                idColumn = idColumnName;
            if (!string.IsNullOrWhiteSpace(activeColumnName))
                activeColumn = activeColumnName;

            this.dtCatalog = dtCatalog;
            this.dgvCatalog = dgvCatalog;
            TextSearch = new CatalogDataViewTextSearch(dtCatalog);
            PrepareGridForBinding(this.dgvCatalog);
            this.dgvCatalog.DataSource = dtCatalog;

            if (dtCatalog.Columns.Contains(activeColumn))
                LoadDGVCatalogWithActiveColumn2();

            ApplyOneShotAutoSize(this.dgvCatalog);
        }

        private sealed class ClickFilter
        {
            public Delegate? Filter;
            public Delegate? Handlers;
        }

        private sealed class GridState
        {
            public readonly HashSet<string> AttachedFormatters = new();
            public DataGridViewAutoSizeColumnMode? OneShotAutoSize;
            public readonly ClickFilter MouseDoubleClick = new();
            public readonly ClickFilter DoubleClick = new();
            public readonly ClickFilter CellMouseDoubleClick = new();
            public readonly ClickFilter CellDoubleClick = new();
        }

        private static readonly ConditionalWeakTable<DataGridView, GridState> gridStates = new();

        /// <summary>
        /// Registra un manejador de formato por grid y clave. Devuelve false si ya estaba registrado,
        /// para no acumular manejadores <c>CellFormatting</c> cada vez que se vuelve a enlazar el catálogo.
        /// </summary>
        private static bool TryRegisterFormatter(DataGridView dgv, string key)
        {
            return gridStates.GetOrCreateValue(dgv).AttachedFormatters.Add(key);
        }

        public static void EnableDoubleBuffer(DataGridView dgv)
        {
            typeof(DataGridView)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(dgv, true);
        }

        /// <summary>
        /// Los modos <c>AllCells</c> del diseñador miden todas las filas en cada enlace. Se cambian por un ajuste
        /// único sobre las filas visibles (<see cref="ApplyOneShotAutoSize"/>). Otros modos (Fill, None...) se respetan.
        /// </summary>
        public static void PrepareGridForBinding(DataGridView dgv)
        {
            EnableDoubleBuffer(dgv);
            IgnoreDoubleClickOutsideCells(dgv);
            ClsGridLayoutDgv.TryGet(dgv)?.BeforeBinding();

            GridState state = gridStates.GetOrCreateValue(dgv);
            state.OneShotAutoSize ??= dgv.AutoSizeColumnsMode switch
            {
                DataGridViewAutoSizeColumnsMode.AllCells or DataGridViewAutoSizeColumnsMode.DisplayedCells
                    => DataGridViewAutoSizeColumnMode.DisplayedCells,
                DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader or DataGridViewAutoSizeColumnsMode.DisplayedCellsExceptHeader
                    => DataGridViewAutoSizeColumnMode.DisplayedCellsExceptHeader,
                _ => DataGridViewAutoSizeColumnMode.None
            };

            if (state.OneShotAutoSize != DataGridViewAutoSizeColumnMode.None)
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            bool multiLineCells = dgv.DefaultCellStyle.WrapMode == DataGridViewTriState.True;
            if (!multiLineCells && dgv.AutoSizeRowsMode is DataGridViewAutoSizeRowsMode.AllCells or DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders)
                dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        }

        /// <summary>
        /// El doble clic solo abre el formulario cuando cae en una celda de datos.
        /// En el encabezado y en la línea para ajustar el ancho de la columna, el manejador del formulario no se ejecuta.
        /// </summary>
        private static void IgnoreDoubleClickOutsideCells(DataGridView dgv)
        {
            GridState state = gridStates.GetOrCreateValue(dgv);

            InstallDoubleClickFilter(dgv, typeof(Control), "s_mouseDoubleClickEvent", state.MouseDoubleClick, handlers =>
            {
                var call = (MouseEventHandler)handlers;
                return (MouseEventHandler)((_, e) =>
                {
                    if (IsDataCell(dgv, e.X, e.Y))
                        call(dgv, e);
                });
            });

            InstallDoubleClickFilter(dgv, typeof(Control), "s_doubleClickEvent", state.DoubleClick, handlers =>
            {
                var call = (EventHandler)handlers;
                return (EventHandler)((_, _) =>
                {
                    Point point = dgv.PointToClient(Cursor.Position);
                    if (IsDataCell(dgv, point.X, point.Y))
                        call(dgv, EventArgs.Empty);
                });
            });

            InstallDoubleClickFilter(dgv, typeof(DataGridView), "s_cellMouseDoubleClickEvent", state.CellMouseDoubleClick, handlers =>
            {
                var call = (DataGridViewCellMouseEventHandler)handlers;
                return (DataGridViewCellMouseEventHandler)((_, e) =>
                {
                    // X/Y son relativos a la celda; el encabezado y el divisor llegan con índice negativo.
                    if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                        call(dgv, e);
                });
            });

            InstallDoubleClickFilter(dgv, typeof(DataGridView), "s_cellDoubleClickEvent", state.CellDoubleClick, handlers =>
            {
                var call = (DataGridViewCellEventHandler)handlers;
                return (DataGridViewCellEventHandler)((_, e) =>
                {
                    if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                        call(dgv, e);
                });
            });
        }

        private static bool IsDataCell(DataGridView dgv, int x, int y)
        {
            DataGridView.HitTestInfo hit = dgv.HitTest(x, y);
            return hit.Type == DataGridViewHitTestType.Cell && hit.RowIndex >= 0 && hit.ColumnIndex >= 0;
        }

        /// <summary>
        /// Envuelve los manejadores ya suscritos. Se vuelve a armar en cada carga por si el formulario suscribió otro después.
        /// </summary>
        private static void InstallDoubleClickFilter(
            DataGridView dgv,
            Type declaringType,
            string eventFieldName,
            ClickFilter slot,
            Func<Delegate, Delegate> createFilter)
        {
            object? key = declaringType
                .GetField(eventFieldName, BindingFlags.Static | BindingFlags.NonPublic)
                ?.GetValue(null);
            if (key == null)
                return;

            if (typeof(Component).GetProperty("Events", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(dgv) is not EventHandlerList list)
                return;

            Delegate? chain = list[key];
            Delegate? added = WithoutHandler(chain, slot.Filter);

            // Sin manejadores nuevos: el filtro que ya está suscrito sigue sirviendo.
            if (slot.Filter != null && added == null)
                return;

            Delegate? handlers = CombineHandlers(slot.Handlers, added);
            if (handlers == null)
                return;

            if (chain != null)
            {
                foreach (Delegate handler in chain.GetInvocationList())
                    list.RemoveHandler(key, handler);
            }

            slot.Handlers = handlers;
            slot.Filter = createFilter(handlers);
            list.AddHandler(key, slot.Filter);
        }

        private static Delegate? CombineHandlers(Delegate? current, Delegate? added)
        {
            if (added == null)
                return current;

            Delegate? result = current;
            foreach (Delegate handler in added.GetInvocationList())
            {
                if (result != null && result.GetInvocationList().Contains(handler))
                    continue;

                result = result == null ? handler : Delegate.Combine(result, handler);
            }

            return result;
        }

        private static Delegate? WithoutHandler(Delegate? chain, Delegate? exclude)
        {
            if (chain == null)
                return null;

            Delegate? result = null;
            foreach (Delegate handler in chain.GetInvocationList())
            {
                if (exclude != null && handler == exclude)
                    continue;

                result = result == null ? handler : Delegate.Combine(result, handler);
            }

            return result;
        }

        public static void ApplyOneShotAutoSize(DataGridView dgv)
        {
            if (gridStates.TryGetValue(dgv, out GridState? state)
                && state.OneShotAutoSize is DataGridViewAutoSizeColumnMode mode
                && mode != DataGridViewAutoSizeColumnMode.None)
                AutoSizeColumnsOnce(dgv, mode);
        }

        /// <summary>
        /// Ajusta el ancho de las columnas una sola vez (sin dejar el grid en modo automático).
        /// Las columnas con ancho fijo (<see cref="SetColumnWidth(string, int)"/>) no se tocan.
        /// </summary>
        public static void AutoSizeColumnsOnce(DataGridView dgv, DataGridViewAutoSizeColumnMode mode = DataGridViewAutoSizeColumnMode.DisplayedCells)
        {
            if (dgv == null)
                return;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (!col.Visible || col.AutoSizeMode == DataGridViewAutoSizeColumnMode.None)
                    continue;

                col.Width = Math.Max(col.MinimumWidth, col.GetPreferredWidth(mode, true));
            }
        }

        public void LoadDGVCatalogWithActiveColumn2()
        {
            activeColumnHide = activeColumn + "2";

            HideActiveColumn2();

            SetFilterActivesOnly();

            DgvApplyCellFormattingEvent(dgvCatalog, activeColumn, idColumn);
        }

        public void AddHideColumn(string? columnName)
        {
            lsHideColumns.Add(columnName);
        }

        public void HideColumnsList()
        {
            foreach (string? columnName in lsHideColumns)
            {
                if (dgvCatalog.Columns.Contains(columnName))
                    dgvCatalog.Columns[columnName].Visible = false;
            }
        }

        /// <summary>Columnas de auditoría u opcionales: ocultas por defecto y visibles con <see cref="SetAuditColumnsVisible"/>.</summary>
        public void AddAuditColumn(string? columnName)
        {
            if (string.IsNullOrWhiteSpace(columnName))
                return;
            if (!lsAuditColumns.Contains(columnName))
                lsAuditColumns.Add(columnName);
        }

        public void SetAuditColumnsVisible(bool visible)
        {
            RebindCatalogColumns(visible);
        }

        /// <summary>
        /// Regenera columnas del DGV desde <see cref="dtCatalog"/> (respeta ordinal del SELECT)
        /// y aplica visibilidad de auditoría. Evita que WinForms mueva columnas al final al usar Visible.
        /// </summary>
        public void RebindCatalogColumns(bool auditColumnsVisible)
        {
            if (dtCatalog == null || dgvCatalog == null)
                return;

            PrepareGridForBinding(dgvCatalog);
            dgvCatalog.SuspendLayout();
            try
            {
                dgvCatalog.AutoGenerateColumns = true;
                dgvCatalog.DataSource = null;
                dgvCatalog.DataSource = dtCatalog;

                ApplyPersistentHiddenColumns();
                HideColumnsList();

                foreach (string? columnName in lsAuditColumns)
                {
                    DataGridViewColumn? col = FindGridColumn(columnName);
                    if (col != null)
                        col.Visible = auditColumnsVisible;
                }
            }
            finally
            {
                dgvCatalog.ResumeLayout(true);
            }

            ApplyOneShotAutoSize(dgvCatalog);
            ClsGridLayoutDgv.TryGet(dgvCatalog)?.Apply();
        }

        /// <summary>
        /// Activa el acomodo de columnas por usuario (arrastrar encabezados, menú con clic derecho, guardado al cerrar).
        /// Llamar al final del enlace, después de <see cref="HideColumnsList"/>.
        /// </summary>
        /// <param name="gridKey">Llave lógica, la misma en todas las plataformas (p. ej. <c>archivo.workPlan</c>, <c>catalogo.gtin</c>).</param>
        public void EnableUserLayout(string gridKey, int version = 1)
        {
            ClsGridLayoutDgv.Attach(dgvCatalog, gridKey, version).Apply();
        }

        void ApplyPersistentHiddenColumns()
        {
            if (dgvCatalog.Columns.Contains(activeColumn))
                dgvCatalog.Columns[activeColumn].Visible = false;
            if (dgvCatalog.Columns.Contains(activeColumnHide))
                dgvCatalog.Columns[activeColumnHide].Visible = false;
        }

        DataGridViewColumn? FindGridColumn(string? columnName)
        {
            if (string.IsNullOrWhiteSpace(columnName) || dgvCatalog == null)
                return null;

            foreach (DataGridViewColumn col in dgvCatalog.Columns)
            {
                if (string.Equals(col.DataPropertyName, columnName, StringComparison.Ordinal)
                    || string.Equals(col.Name, columnName, StringComparison.Ordinal))
                    return col;
            }

            return null;
        }

        public void SetColumnWidth(string columnName, int width)
        {
            SetColumnWidth(dgvCatalog, columnName, width);
        }
        public static void SetColumnWidth(DataGridView dgv, string columnName, int width)
        {
            if (dgv == null || !dgv.Columns.Contains(columnName))
                return;
            dgv.Columns[columnName].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

            dgv.Columns[columnName].Width = width;
        }
        private void HideActiveColumn2()
        {
            if (dgvCatalog.Columns.Contains(activeColumnHide))
                dgvCatalog.Columns[activeColumnHide].Visible = false;
            else
            {
                DataColumn dc = new DataColumn(activeColumnHide, typeof(string));
                dc.DefaultValue = "1";
                dtCatalog.Columns.Add(dc);
                dc.SetOrdinal(dtCatalog.Columns.Count - 1);

                dgvCatalog.Columns[activeColumnHide].Visible = false;
            }
        }

        public void SetFilterActivesOnly()
        {
            dtCatalog.DefaultView.RowFilter = $"{activeColumnHide} = '1'";
        }

        public void SetFilterNull()
        {
            dtCatalog.DefaultView.RowFilter = "";
        }

        public void CopyActiveValuesToHiddenColumn()
        {
            if (dtCatalog.Columns.Contains(activeColumnHide))
            {
                foreach (DataRow row in dtCatalog.Rows)
                {
                    row[activeColumnHide] = row[activeColumn];
                }
                dtCatalog.AcceptChanges();
            }
        }
        public void ChangeActiveCell(DataGridView? dgv, string activeValue)
        {
            //Este método evita que se recorran las filas en el dgv, ya que moviendole desde el dtCatalog si pasa eso
            if (dgv == null || dgv.Rows.Count == 0 || !dgv.Columns.Contains(activeColumn))
                return;

            dgv.SelectedRows[0].Cells[activeColumn].Value = activeValue;
        }

        public void ChangeActiveCell(string id, string activeValue)
        {
            DataRow[] rows = dtCatalog.Select($"{idColumn} = '{id}'");
            if (rows.Length > 0)
                rows[0][activeColumn] = activeValue;
            dtCatalog.AcceptChanges();
        }
        public void ChangeActiveCell(string id, string id2, string activeValue)
        { //SE OCUPA HABERLE DADO EL VALOR DE id2Column ANTERIORMENTE
            DataRow[] rows = dtCatalog.Select($"{idColumn} = '{id}' AND {id2Column} = '{id2}'");
            if (rows.Length > 0)
                rows[0][activeColumn] = activeValue;
            dtCatalog.AcceptChanges();
        }
        public void AddMultipleNewRowsToDGV(DataTable newRows)
        {
            foreach (DataRow newRow in newRows.Rows)
            {
                DataRow dr = dtCatalog.NewRow();
                foreach (DataColumn dc in dtCatalog.Columns)
                {
                    if (newRows.Columns.Contains(dc.ColumnName))
                    {
                        dr[dc.ColumnName] = newRow[dc.ColumnName];
                    }
                }
                if (dtCatalog.Columns.Contains(activeColumnHide))
                {
                    dr[activeColumnHide] = "1";
                }
                TextSearch.SetKeyForRowIfColumnExists(dr);
                dtCatalog.Rows.Add(dr);
            }
            dtCatalog.AcceptChanges();
        }

        public void AddNewRowToDGV(DataTable newRows)
        {
            foreach (DataRow newRow in newRows.Rows)
            {
                DataRow dr = dtCatalog.NewRow();
                foreach (DataColumn dc in dtCatalog.Columns)
                {
                    if (newRow.Table.Columns.Contains(dc.ColumnName))
                    {
                        dr[dc.ColumnName] = newRow[dc.ColumnName];
                    }
                }
                if (dtCatalog.Columns.Contains(activeColumnHide))
                {
                    dr[activeColumnHide] = "1";
                }
                TextSearch.SetKeyForRowIfColumnExists(dr);
                dtCatalog.Rows.Add(dr);

                SafeSelectRowInDGV(dr);
            }
            dtCatalog.AcceptChanges();
        }

        //public void ModifyIdRowInDGV(DataTable modifyRows)
        //{
        //    foreach (DataRow newRow in modifyRows.Rows)
        //    {
        //        DataRow[] existingRows = dtCatalog.Select($"{idColumn} = '{newRow[idColumn]}'");
        //        if (existingRows.Length > 0)
        //        {
        //            DataRow dr = existingRows[0];
        //            foreach (DataColumn dc in dtCatalog.Columns)
        //            {
        //                if (newRow.Table.Columns.Contains(dc.ColumnName))
        //                {
        //                    dr[dc.ColumnName] = newRow[dc.ColumnName];
        //                }
        //            }
        //            if (dtCatalog.Columns.Contains(activeColumnHide))
        //            {
        //                dr[activeColumnHide] = "1";
        //            }

        //            SafeSelectRowInDGV(dr);
        //        }
        //        else
        //        {
        //            DataRow dr = dtCatalog.NewRow();
        //            foreach (DataColumn dc in dtCatalog.Columns)
        //            {
        //                if (newRow.Table.Columns.Contains(dc.ColumnName))
        //                {
        //                    dr[dc.ColumnName] = newRow[dc.ColumnName];
        //                }
        //            }
        //            if (dtCatalog.Columns.Contains(activeColumnHide))
        //            {
        //                dr[activeColumnHide] = "1";
        //            }
        //            dtCatalog.Rows.Add(dr);

        //            SafeSelectRowInDGV(dr);
        //        }
        //    }
        //    dtCatalog.AcceptChanges();
        //}
        public void ModifyIdRowInDGV(DataTable modifyRows)
        {
            if (modifyRows.Rows.Count == 0) return;

            // Primero agrupamos las filas nuevas por ID para procesarlas por grupos
            var groupedRows = modifyRows.AsEnumerable()
                .GroupBy(row => row[idColumn].ToString())
                .ToList();

            foreach (var group in groupedRows)
            {
                string currentId = group.Key;
                DataRow[] existingRows = dtCatalog.Select($"{idColumn} = '{currentId}'");

                // Determinar la posición donde insertar (la primera coincidencia)
                int insertPosition = existingRows.Length > 0 ?
                    dtCatalog.Rows.IndexOf(existingRows[0]) :
                    dtCatalog.Rows.Count;

                // Eliminar todas las filas existentes con este ID
                foreach (DataRow existingRow in existingRows)
                {
                    dtCatalog.Rows.Remove(existingRow);
                }

                // Insertar todas las nuevas filas con este ID en la posición correcta
                int currentPosition = insertPosition;
                foreach (DataRow newRow in group)
                {
                    DataRow dr = dtCatalog.NewRow();

                    // Copiar los valores
                    foreach (DataColumn dc in dtCatalog.Columns)
                    {
                        if (newRow.Table.Columns.Contains(dc.ColumnName))
                        {
                            dr[dc.ColumnName] = newRow[dc.ColumnName];
                        }
                    }

                    if (dtCatalog.Columns.Contains(activeColumnHide))
                    {
                        dr[activeColumnHide] = "1";
                    }

                    TextSearch.SetKeyForRowIfColumnExists(dr);
                    // Insertar en la posición correcta
                    dtCatalog.Rows.InsertAt(dr, currentPosition);
                    currentPosition++;

                    SafeSelectRowInDGV(dr);
                }
            }

            dtCatalog.AcceptChanges();
        }


        public void ModifyIdRowInDGV_With2Ids(DataTable modifyRows) //PARA CUANDO TIENE 2 IDs COMPUESTAS
        {   //Darle el valor a id2Column antes de usar este método
            //Se cambió a este método para que use la función estática de Metods, ya que es un proceso más complejo y así se puede reutilizar en otros lugares sin necesidad de crear una instancia de ClsDGVCatalog
            Metods.ModifyIdRowInDGV_With2Ids(modifyRows, dtCatalog, idColumn, id2Column, activeColumnHide);
        }
        /// <summary>
        /// Estilos reutilizables para formato condicional en <see cref="DataGridView"/>.
        /// </summary>
        public sealed class CellFormat
        {
            public Color? BackColor { get; init; }
            public Color? ForeColor { get; init; }
            public System.Drawing.FontStyle? FontStyleValue { get; init; }

            /// <summary>Si es true, no modifica la fuente de la celda (solo colores).</summary>
            public bool KeepFont { get; init; }

            /// <summary>Activo: fondo verde claro, texto verde oscuro, negritas (columna ID).</summary>
            public static CellFormat Active_1 { get; } = new()
            {
                BackColor = Color.LightGreen,
                ForeColor = Color.DarkGreen,
                FontStyleValue = System.Drawing.FontStyle.Bold
            };

            // Alias solicitados por el usuario (para que el código se lea como el resto del proyecto).
            public static CellFormat active_1 => Active_1;

            /// <summary>Inactivo: fondo tomate, texto rojo oscuro, negritas (columna ID).</summary>
            public static CellFormat Active_0 { get; } = new()
            {
                BackColor = Color.Tomato,
                ForeColor = Color.DarkRed,
                FontStyleValue = System.Drawing.FontStyle.Bold
            };

            // Alias solicitados por el usuario (para que el código se lea como el resto del proyecto).
            public static CellFormat active_0 => Active_0;

            /// <summary>Activo en la propia columna visible: verde claro / verde.</summary>
            public static CellFormat ActiveColumn_1 { get; } = new()
            {
                BackColor = Color.LightGreen,
                ForeColor = Color.Green
            };

            /// <summary>Inactivo en la propia columna visible: tomate / rojo.</summary>
            public static CellFormat ActiveColumn_0 { get; } = new()
            {
                BackColor = Color.Tomato,
                ForeColor = Color.Red
            };

            /// <summary>Inactivo suave: solo fondo rosa claro, sin cambiar fuente.</summary>
            public static CellFormat SoftInactive { get; } = new()
            {
                BackColor = Color.MistyRose,
                KeepFont = true
            };

            public static CellFormat soft_inactive => SoftInactive;

            private readonly ConditionalWeakTable<Font, Font> fontCache = new();

            public void Apply(DataGridViewCellStyle cellStyle, Font gridFont)
            {
                if (BackColor.HasValue)
                    cellStyle.BackColor = BackColor.Value;
                if (ForeColor.HasValue)
                    cellStyle.ForeColor = ForeColor.Value;
                if (!KeepFont && FontStyleValue.HasValue)
                {
                    System.Drawing.FontStyle style = FontStyleValue.Value;
                    cellStyle.Font = fontCache.GetValue(gridFont, f => new Font(f, style));
                }
            }
        }

        private static readonly ConditionalWeakTable<Font, Font> boldFontCache = new();

        private static Font GetBoldFont(Font baseFont) => boldFontCache.GetValue(baseFont, f => new Font(f, FontStyle.Bold));

        /// <summary>
        /// Aplica <paramref name="format"/> a <paramref name="targetColumnName"/> cuando el valor de
        /// <paramref name="conditionColumnName"/> coincide con <paramref name="conditionValue"/>.
        /// </summary>
        public static void DgvApplyConditionalCellFormat(
            DataGridView dataGridView,
            string targetColumnName,
            string conditionColumnName,
            string conditionValue,
            CellFormat format)
        {
            if (dataGridView == null || format == null)
                return;
            if (!dataGridView.Columns.Contains(targetColumnName) || !dataGridView.Columns.Contains(conditionColumnName))
                return;
            if (!TryRegisterFormatter(dataGridView, $"cell|{targetColumnName}|{conditionColumnName}|{conditionValue}|{RuntimeHelpers.GetHashCode(format)}"))
                return;

            dataGridView.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;
                if (dataGridView.Columns[e.ColumnIndex].Name != targetColumnName)
                    return;

                DataGridViewRow row = dataGridView.Rows[e.RowIndex];
                if (!MatchesConditionValue(row.Cells[conditionColumnName].Value, conditionValue))
                    return;

                format.Apply(e.CellStyle, dataGridView.Font);
            };
        }

        /// <summary>
        /// Aplica <paramref name="format"/> a todas las celdas de la fila cuando el valor de
        /// <paramref name="conditionColumnName"/> coincide con <paramref name="conditionValue"/>.
        /// </summary>
        public static void DgvApplyConditionalRowFormat(
            DataGridView dataGridView,
            string conditionColumnName,
            string conditionValue,
            CellFormat format)
        {
            if (dataGridView == null || format == null)
                return;
            if (!dataGridView.Columns.Contains(conditionColumnName))
                return;
            if (!TryRegisterFormatter(dataGridView, $"row|{conditionColumnName}|{conditionValue}|{RuntimeHelpers.GetHashCode(format)}"))
                return;

            dataGridView.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0)
                    return;

                DataGridViewRow row = dataGridView.Rows[e.RowIndex];
                if (!MatchesConditionValue(row.Cells[conditionColumnName].Value, conditionValue))
                    return;

                format.Apply(e.CellStyle, dataGridView.Font);
            };
        }

        private static bool MatchesConditionValue(object? cellValue, string conditionValue)
        {
            if (cellValue == null || cellValue == DBNull.Value)
                return conditionValue is "0" or "";

            string text = cellValue.ToString() ?? string.Empty;

            if (string.Equals(text, conditionValue, StringComparison.OrdinalIgnoreCase))
                return true;

            if (conditionValue == "1")
                return text == "1" || text.Equals("true", StringComparison.OrdinalIgnoreCase);

            if (conditionValue == "0")
                return text == "0" || text.Equals("false", StringComparison.OrdinalIgnoreCase);

            return false;
        }

        public static void DgvApplyCellFormattingEvent(DataGridView dataGridView)
        {
            DgvApplyCellFormattingEvent(dataGridView, ClsObject.Column.active, ClsObject.Column.id);
        }
        public static void DgvApplyCellFormattingEvent(DataGridView dataGridView, string activeColumnName, string idColumnName)
        {
            if (!dataGridView.Columns.Contains(activeColumnName))
                return;

            if (dataGridView.Columns.Contains(idColumnName)) // SI CONTIENE LA COLUMNA ID ("Código")
            {
                dataGridView.Columns[idColumnName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; //centrado

                dataGridView.Columns[activeColumnName].Visible = false; // Ocultar columna activos

                if (!TryRegisterFormatter(dataGridView, $"active-id|{activeColumnName}|{idColumnName}"))
                    return;

                dataGridView.CellFormatting += (sender, e) =>
                {
                    if (e.RowIndex < 0 || e.ColumnIndex < 0 || !dataGridView.Columns.Contains(activeColumnName))
                        return;

                    if (dataGridView.Columns[e.ColumnIndex].Name == idColumnName)
                    {
                        DataGridViewRow row = dataGridView.Rows[e.RowIndex];
                        if (row.Cells[activeColumnName].Value != null && row.Cells[activeColumnName].Value != DBNull.Value)
                        {

                            string activeValue = row.Cells[activeColumnName].Value.ToString() ?? "0";
                            bool isActive = activeValue == "1" || activeValue.Equals("true", StringComparison.OrdinalIgnoreCase);

                            e.CellStyle.BackColor = isActive ? Color.LightGreen : Color.Tomato;
                            e.CellStyle.ForeColor = isActive ? Color.DarkGreen : Color.DarkRed;
                            //e.CellStyle.SelectionBackColor = isActive ? Color.LightGreen : Color.Tomato;
                            //e.CellStyle.SelectionForeColor = isActive ? Color.DarkGreen : Color.DarkRed;

                            e.CellStyle.Font = GetBoldFont(dataGridView.Font); //Negritas/Bold
                        }
                    }
                };
            }
            else // SINO, MANTIENE LA COLUMNA ACTIVO DE COLORES
            {
                if (TryRegisterFormatter(dataGridView, $"active-col|{activeColumnName}"))
                {
                    dataGridView.CellFormatting += (sender, e) =>
                    {
                        if (e.RowIndex < 0 || e.ColumnIndex < 0)
                            return;

                        if (dataGridView.Columns[e.ColumnIndex].Name == activeColumnName)
                        {
                            bool isChecked = false;

                            if (e.Value != null && e.Value != DBNull.Value)
                            {
                                string valueText = e.Value.ToString() ?? "0";
                                isChecked = valueText == "1" || valueText.Equals("true", StringComparison.OrdinalIgnoreCase);
                            }

                            e.CellStyle.BackColor = isChecked ? Color.LightGreen : Color.Tomato;
                            e.CellStyle.ForeColor = isChecked ? Color.Green : Color.Red;
                        }
                    };
                }

                // ==== COLUMNA ACTIVO CON CHECKBOX
                ConvertToCheckBoxColumn(dataGridView, activeColumnName);
            }
        }
        public static void DgvApplyCellFormattingEventSecundarySoftInactive(DataGridView dataGridView, string activeColumnName, string idColumnName)
        {
            if (!dataGridView.Columns.Contains(activeColumnName))
                return;

            if (dataGridView.Columns.Contains(idColumnName)) // SI CONTIENE LA COLUMNA ID ("Código")
            {
                dataGridView.Columns[activeColumnName].Visible = false; // Ocultar columna activos

                if (!TryRegisterFormatter(dataGridView, $"soft-inactive|{activeColumnName}|{idColumnName}"))
                    return;

                dataGridView.CellFormatting += (sender, e) =>
                {
                    if (e.RowIndex < 0 || e.ColumnIndex < 0 || !dataGridView.Columns.Contains(activeColumnName))
                        return;

                    if (dataGridView.Columns[e.ColumnIndex].Name == idColumnName)
                    {
                        DataGridViewRow row = dataGridView.Rows[e.RowIndex];
                        if (row.Cells[activeColumnName].Value != null && row.Cells[activeColumnName].Value != DBNull.Value)
                        {

                            string activeValue = row.Cells[activeColumnName].Value.ToString() ?? "0";
                            bool isActive = activeValue == "1" || activeValue.Equals("true", StringComparison.OrdinalIgnoreCase);

                            if (!isActive)
                                e.CellStyle.BackColor = Color.MistyRose;

                            //if (!isActive)
                                //e.CellStyle.ForeColor = Color.DarkRed;

                                //e.CellStyle.SelectionBackColor = isActive ? Color.LightGreen : Color.Tomato;
                                //e.CellStyle.SelectionForeColor = isActive ? Color.DarkGreen : Color.DarkRed;

                                //e.CellStyle.Font = new Font(dataGridView.Font, FontStyle.Bold); //Negritas/Bold
                        }
                    }
                };
            }
        }
        public static void ConvertToCheckBoxColumn(DataGridView dgv, string columnName)
        {
            var oldCol = dgv.Columns[columnName];

            DataGridViewCheckBoxColumn checkCol = new DataGridViewCheckBoxColumn
            {
                Name = oldCol.Name,
                HeaderText = oldCol.HeaderText,
                DataPropertyName = oldCol.DataPropertyName,
                TrueValue = "1",
                FalseValue = "0",
                Width = oldCol.Width
            };

            int index = oldCol.Index;
            dgv.Columns.RemoveAt(index);
            dgv.Columns.Insert(index, checkCol);
        }

        private void SafeSelectRowInDGV(DataRow dataRow)
        {
            if (dgvCatalog.Rows.Count == 0 || string.IsNullOrEmpty(idColumn))
                return;

            foreach (DataGridViewRow dgvRow in dgvCatalog.Rows)
            {
                if (dgvRow.Cells[idColumn].Value?.ToString() == dataRow[idColumn].ToString())
                {
                    DataGridViewCell visibleCell = dgvRow.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible); // Buscar la primera celda visible de la fila

                    if (visibleCell != null)
                    {
                        dgvCatalog.CurrentCell = visibleCell;
                        dgvRow.Selected = true;
                        dgvCatalog.FirstDisplayedScrollingRowIndex = dgvRow.Index;
                    }

                    break;
                }
            }
        }
        public void DeleteRowInDGV(string id)
		{
			if (!dtCatalog.Columns.Contains(idColumn))
				return;

			DataRow[] rows = dtCatalog.Select($"{idColumn} = '{id}'");

			foreach (DataRow row in rows)
			{
				dtCatalog.Rows.Remove(row);
			}

			dtCatalog.AcceptChanges();
		}

        /// <summary>
        /// Búsqueda: añade columnas fuente con <see cref="AddColumn(s)"/>, luego
        /// <see cref="EnsureTextSearchKeyColumnWithAllRowKeys"/>, y usa <see cref="GetAlphanumericRowFilterExpression"/>
        /// (clave en columna <see cref="TextSearchKeyColumn"/>; equivale a concatenar, quitar no alfanuméricos y contener, p. ej. <c>77UA1Z</c> y <c>77-UA-1Z</c>).
        /// <see cref="GetRowFilterExpression(string)"/> sigue disponible para búsqueda OR+LIKE literal (sin clave de columna).
        /// </summary>
        public sealed class CatalogDataViewTextSearch
        {
            /// <summary>Columna interna en <see cref="DataTable"/>; oculta en DGV. Solo en memoria.</summary>
            public const string TextSearchKeyColumn = "__textSearchKey";

            private DataTable? _dataTable;
            private readonly List<string> _columnNames = new();
            private volatile bool _textSearchKeyColumnFullyPopulated;

            public CatalogDataViewTextSearch(DataTable dataTable) => _dataTable = dataTable;

            public void Bind(DataTable dataTable)
            {
                _dataTable = dataTable;
                _textSearchKeyColumnFullyPopulated = false;
            }

            public void AddColumn(string? columnName)
            {
                if (string.IsNullOrWhiteSpace(columnName))
                    return;
                if (!_columnNames.Contains(columnName))
                    _columnNames.Add(columnName);
            }

            public void AddColumns(params string[]? columnNames)
            {
                if (columnNames == null)
                    return;
                foreach (string? c in columnNames)
                    AddColumn(c);
            }

            public void ClearColumns() => _columnNames.Clear();

            /// <summary>Antes de aplicar <see cref="DataView.RowFilter"/> de negocio; solo limpia el filtro del <see cref="DataView"/>.</summary>
            public void ResetForRowFilterAfterTextSearch()
            {
                if (_dataTable == null)
                    return;
                _dataTable.DefaultView.RowFilter = string.Empty;
            }

            private void EnsureTextSearchKeyColumnExists()
            {
                if (_dataTable == null)
                    return;
                if (!_dataTable.Columns.Contains(TextSearchKeyColumn))
                {
                    var c = new DataColumn(TextSearchKeyColumn, typeof(string)) { DefaultValue = string.Empty, AllowDBNull = true };
                    _dataTable.Columns.Add(c);
                }
            }

            /// <summary>Crea la columna <see cref="TextSearchKeyColumn"/> (si hace falta) y rellena la clave alfanumérica de todas las filas.</summary>
            public void EnsureTextSearchKeyColumnWithAllRowKeys()
            {
                if (_dataTable == null)
                    return;
                EnsureTextSearchKeyColumnExists();
                PopulateTextSearchKeyForAllRowsSync();
            }

            private void PopulateTextSearchKeyForAllRowsSync()
            {
                if (_dataTable == null)
                    return;
                EnsureTextSearchKeyColumnExists();
                foreach (DataRow r in _dataTable.Rows)
                {
                    if (r.RowState != DataRowState.Deleted)
                        SetKeyForRow(r);
                }
                _dataTable.AcceptChanges();
                _textSearchKeyColumnFullyPopulated = true;
            }

            /// <summary>
            /// Crea la columna de clave (vacía) y rellenamiento completo <b>en otro hilo</b> (cálculo) + <see cref="Control.BeginInvoke(Delegate)"/>
            /// para asignar al <see cref="DataTable"/>. Evita congelar la UI con tablas muy grandes. Si aún no terminó, la búsqueda alfanumérica
            /// fuerza rellenado sincrónico. Si <paramref name="invokeTarget"/> es null, hace rellenado completo al momento.
            /// </summary>
            public void PopulateTextSearchKeyColumnInBackground(Control? invokeTarget)
            {
                if (_dataTable == null || _columnNames.Count == 0)
                {
                    _textSearchKeyColumnFullyPopulated = true;
                    return;
                }

                EnsureTextSearchKeyColumnExists();
                _textSearchKeyColumnFullyPopulated = false;

                if (invokeTarget == null)
                {
                    PopulateTextSearchKeyForAllRowsSync();
                    return;
                }

                if (invokeTarget.IsDisposed)
                {
                    PopulateTextSearchKeyForAllRowsSync();
                    return;
                }

                var table = _dataTable;
                int n = table.Rows.Count;
                var concats = new string?[n];
                for (int i = 0; i < n; i++)
                {
                    DataRow r = table.Rows[i];
                    if (r.RowState == DataRowState.Deleted)
                    {
                        concats[i] = null;
                        continue;
                    }
                    concats[i] = BuildRawConcatStringForKey(r);
                }

                _ = Task.Run(() =>
                {
                    var keys = new string[n];
                    for (int i = 0; i < n; i++)
                    {
                        if (string.IsNullOrEmpty(concats[i]))
                            keys[i] = string.Empty;
                        else
                            keys[i] = ToAlphanumericKey(concats[i]!);
                    }

                    void WriteKeys()
                    {
                        if (invokeTarget.IsDisposed)
                            return;
                        for (int i = 0; i < n; i++)
                        {
                            if (i >= table.Rows.Count)
                                break;
                            DataRow r = table.Rows[i];
                            if (r.RowState != DataRowState.Deleted)
                                r[TextSearchKeyColumn] = keys[i] ?? string.Empty;
                        }
                        table.AcceptChanges();
                        _textSearchKeyColumnFullyPopulated = true;
                    }

                    if (invokeTarget.IsDisposed)
                    {
                        return;
                    }

                    try
                    {
                        if (invokeTarget.IsHandleCreated)
                        {
                            invokeTarget.BeginInvoke((Action)WriteKeys);
                        }
                        else
                        {
                            void OnHandleCreated(object? s, EventArgs e)
                            {
                                invokeTarget.HandleCreated -= OnHandleCreated;
                                if (!invokeTarget.IsDisposed)
                                {
                                    try { invokeTarget.BeginInvoke((Action)WriteKeys); } catch { }
                                }
                            }
                            invokeTarget.HandleCreated += OnHandleCreated;
                        }
                    }
                    catch
                    {
                        // Sin UI válida, no bloquea.
                    }
                });
            }

            public void SetKeyForRowIfColumnExists(DataRow? row)
            {
                if (row == null || _dataTable == null || !row.Table.Columns.Contains(TextSearchKeyColumn))
                    return;
                SetKeyForRow(row);
            }

            public void SetKeyForRow(DataRow? row)
            {
                if (row == null || _dataTable == null || !row.Table.Columns.Contains(TextSearchKeyColumn))
                    return;
                row[TextSearchKeyColumn] = BuildAlphanumericKeyForRow(row);
            }

            private string BuildRawConcatStringForKey(DataRow r)
            {
                if (_columnNames.Count == 0)
                    return string.Empty;
                var all = new StringBuilder(128);
                foreach (string c in _columnNames)
                {
                    if (r.Table.Columns.Contains(c))
                        all.Append(CellAsString(r, c));
                }
                return all.ToString();
            }

            private string BuildAlphanumericKeyForRow(DataRow r) => ToAlphanumericKey(BuildRawConcatStringForKey(r));

            private string CellAsString(DataRow r, string column)
            {
                if (r == null || !r.Table.Columns.Contains(column))
                    return string.Empty;
                object? o = r[column];
                if (o == null || o == DBNull.Value)
                    return string.Empty;
                return o.ToString() ?? string.Empty;
            }

            /// <summary>Like normalizado sobre <see cref="TextSearchKeyColumn"/>; columnas añadidas. Si el rellenado en segundo plano no acabó, se completa aquí (sincrónico).</summary>
            public string GetAlphanumericRowFilterExpression(string? textToFilter)
            {
                if (string.IsNullOrWhiteSpace(textToFilter) || _dataTable == null
                    || _columnNames.Count == 0)
                    return string.Empty;
                if (!_textSearchKeyColumnFullyPopulated)
                    PopulateTextSearchKeyForAllRowsSync();
                if (!_dataTable.Columns.Contains(TextSearchKeyColumn))
                    return string.Empty;
                string n = ToAlphanumericKey(textToFilter);
                if (n.Length == 0)
                    return string.Empty;
                string pat = EscapeDataViewLikeLiteral(n);
                if (string.IsNullOrEmpty(pat))
                    return string.Empty;
                return "( [" + TextSearchKeyColumn + "] LIKE '*" + pat + "*' )";
            }

            /// <summary>Solo letras y números (mayúsculas); se usa para celdas, columna de clave y término de búsqueda.</summary>
            public static string ToAlphanumericKey(string? s)
            {
                if (string.IsNullOrEmpty(s))
                    return string.Empty;
                var sb = new StringBuilder(s.Length);
                foreach (char c in s)
                {
                    if (char.IsLetterOrDigit(c))
                        sb.Append(char.ToUpperInvariant(c));
                }
                return sb.ToString();
            }

            /// <summary>Expresión con paréntesis y OR de <c>LIKE '*término*'</c> (texto en celdas, sin clave alfanumérica).</summary>
            public string GetRowFilterExpression(string? textToFilter)
            {
                if (string.IsNullOrWhiteSpace(textToFilter) || _dataTable == null)
                    return string.Empty;

                string pat = EscapeDataViewLikeLiteral(textToFilter.Trim());
                if (string.IsNullOrEmpty(pat))
                    return string.Empty;

                var orClause = new StringBuilder();
                for (int i = 0; i < _columnNames.Count; i++)
                {
                    string col = _columnNames[i];
                    if (!_dataTable.Columns.Contains(col))
                        continue;
                    if (orClause.Length > 0)
                        orClause.Append(" OR ");
                    orClause.Append('[');
                    orClause.Append(col);
                    orClause.Append("] LIKE '*");
                    orClause.Append(pat);
                    orClause.Append("*'");
                }

                return orClause.Length == 0 ? string.Empty : "(" + orClause + ")";
            }

            /// <summary>
            /// Asigna <see cref="DataView.RowFilter"/> a la búsqueda. Si <paramref name="textToFilter"/> está vacío, no hace nada
            /// (el llamador debe poner su filtro base, p. ej. activos, línea).
            /// </summary>
            public void SetTextFilterToDefaultView(string? textToFilter)
            {
                if (string.IsNullOrWhiteSpace(textToFilter) || _dataTable == null)
                    return;
                string expr = GetRowFilterExpression(textToFilter);
                if (string.IsNullOrEmpty(expr))
                    return;
                _dataTable.DefaultView.RowFilter = expr;
            }

            private static string EscapeDataViewLikeLiteral(string? text)
            {
                if (string.IsNullOrEmpty(text))
                    return string.Empty;
                var sb = new StringBuilder(text.Length);
                foreach (char ch in text)
                {
                    switch (ch)
                    {
                        case '*': sb.Append("[*]"); break;
                        case '?': sb.Append("[?]"); break;
                        case '#': sb.Append("[#]"); break;
                        case '[': sb.Append("[[]"); break;
                        case ']': sb.Append("[]]"); break;
                        case '\'': sb.Append("''"); break;
                        default: sb.Append(ch); break;
                    }
                }
                return sb.ToString();
            }
        }

        static public class Metods
        {
            public static void  ModifyIdRowInDGV(DataTable modifyRows, DataTable dtOriginal, string idColumn, string? activeColumnHide)
            {
                if (modifyRows.Rows.Count == 0) return;

                // Primero agrupamos las filas nuevas por ID para procesarlas por grupos
                var groupedRows = modifyRows.AsEnumerable()
                    .GroupBy(row => row[idColumn].ToString())
                    .ToList();

                foreach (var group in groupedRows)
                {
                    string currentId = group.Key;
                    DataRow[] existingRows = dtOriginal.Select($"{idColumn} = '{currentId}'");

                    // Determinar la posición donde insertar (la primera coincidencia)
                    int insertPosition = existingRows.Length > 0 ?
                        dtOriginal.Rows.IndexOf(existingRows[0]) :
                        dtOriginal.Rows.Count;

                    // Eliminar todas las filas existentes con este ID
                    foreach (DataRow existingRow in existingRows)
                    {
                        dtOriginal.Rows.Remove(existingRow);
                    }

                    // Insertar todas las nuevas filas con este ID en la posición correcta
                    int currentPosition = insertPosition;
                    foreach (DataRow newRow in group)
                    {
                        DataRow dr = dtOriginal.NewRow();

                        // Copiar los valores
                        foreach (DataColumn dc in dtOriginal.Columns)
                        {
                            if (newRow.Table.Columns.Contains(dc.ColumnName))
                            {
                                dr[dc.ColumnName] = newRow[dc.ColumnName];
                            }
                        }

                        if (activeColumnHide != null && dtOriginal.Columns.Contains(activeColumnHide))
                        {
                            dr[activeColumnHide] = "1";
                        }

                        // Insertar en la posición correcta
                        dtOriginal.Rows.InsertAt(dr, currentPosition);
                        currentPosition++;

                        //SafeSelectRowInDGV(dr);
                    }
                }

                dtOriginal.AcceptChanges();
            }

            public static void ModifyIdRowInDGV_With2Ids(DataTable modifyRows, DataTable dtOriginal, string idColumn1, string idColumn2, string? activeColumnHide) //PARA CUANDO TIENE 2 IDs COMPUESTAS
            {   //Darle el valor a id2Column antes de usar este método

                if (modifyRows == null || modifyRows.Rows.Count == 0) return;
                if (string.IsNullOrWhiteSpace(idColumn2)) return;

                // Validaciones básicas
                if (!dtOriginal.Columns.Contains(idColumn1))
                    throw new ArgumentException($"dtCatalog no contiene la columna '{idColumn1}'");

                if (!dtOriginal.Columns.Contains(idColumn2))
                    throw new ArgumentException($"dtCatalog no contiene la columna '{idColumn2}'");

                if (!modifyRows.Columns.Contains(idColumn1))
                    throw new ArgumentException($"modifyRows no contiene la columna '{idColumn1}'");

                if (!modifyRows.Columns.Contains(idColumn2))
                    throw new ArgumentException($"modifyRows no contiene la columna '{idColumn2}'");

                // Helper para evitar errores en DataTable.Select por comillas simples
                static string EscapeForSelect(string value) => (value ?? "").Replace("'", "''");

                // Agrupar por la combinación (idColumn + id2Column)
                var groupedRows = modifyRows.AsEnumerable()
                    .GroupBy(row => new
                    {
                        Id1 = row[idColumn1]?.ToString() ?? "",
                        Id2 = row[idColumn2]?.ToString() ?? ""
                    })
                    .ToList();

                foreach (var group in groupedRows)
                {
                    string currentId1 = group.Key.Id1;
                    string currentId2 = group.Key.Id2;

                    string filter =
                        $"{idColumn1} = '{EscapeForSelect(currentId1)}' AND {idColumn2} = '{EscapeForSelect(currentId2)}'";

                    DataRow[] existingRows = dtOriginal.Select(filter);

                    // Determinar la posición donde insertar (la primera coincidencia)
                    int insertPosition = existingRows.Length > 0
                        ? dtOriginal.Rows.IndexOf(existingRows[0])
                        : dtOriginal.Rows.Count;

                    // Eliminar todas las filas existentes con esta combinación de IDs
                    foreach (DataRow existingRow in existingRows)
                        dtOriginal.Rows.Remove(existingRow);

                    // Insertar todas las nuevas filas con esta combinación en la posición correcta
                    int currentPosition = insertPosition;

                    foreach (DataRow newRow in group)
                    {
                        DataRow dr = dtOriginal.NewRow();

                        // Copiar valores (solo columnas existentes en dtOriginal)
                        foreach (DataColumn dc in dtOriginal.Columns)
                        {
                            if (modifyRows.Columns.Contains(dc.ColumnName))
                                dr[dc.ColumnName] = newRow[dc.ColumnName];
                        }

                        if (activeColumnHide != null && dtOriginal.Columns.Contains(activeColumnHide))
                            dr[activeColumnHide] = "1";

                        dtOriginal.Rows.InsertAt(dr, currentPosition);
                        currentPosition++;

                        //SafeSelectRowInDGV(dr);
                    }
                }

                dtOriginal.AcceptChanges();
            }
        }
    }
}
