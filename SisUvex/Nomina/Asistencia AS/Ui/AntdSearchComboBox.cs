using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace SisUvex.Nomina.Asistencia_AS
{
    /// <summary>
    /// <see cref="AntdComboBox"/> de selección única con cuadro de búsqueda y ventana flotante redimensionable
    /// desde la esquina inferior derecha (sin casillas ni botones Aceptar/Cancelar: un clic o Enter selecciona).
    /// Conserva toda la compatibilidad con <see cref="ComboBox"/> (DataSource, ValueMember, SelectedIndex, etc.).
    /// </summary>
    public class AntdSearchComboBox : AntdComboBox
    {
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_CHAR = 0x0102;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONDBLCLK = 0x0203;
        private const int WM_MOUSEWHEEL = 0x020A;
        private const int CB_SHOWDROPDOWN = 0x014F;

        private SearchComboPopup? _popup;
        private long _closedTick = -10_000;
        private Size? _savedPopupSize;

        /// <summary>Texto del cuadro de búsqueda cuando no hay nada escrito.</summary>
        [Category("Appearance")]
        public string SearchPlaceholder { get; set; } = "Buscar";

        protected override bool ForceActive => _popup != null;

        private List<SearchComboPopup.Entry> BuildEntries()
        {
            var list = new List<SearchComboPopup.Entry>(Items.Count);
            for (int i = 0; i < Items.Count; i++)
            {
                string text = GetItemText(Items[i]) ?? string.Empty;
                list.Add(new SearchComboPopup.Entry(i, text));
            }
            return list;
        }

        private void OpenPopup(string? initialSearch)
        {
            if (_popup != null || !Enabled || !IsHandleCreated) return;
            if (Environment.TickCount64 - _closedTick < 250) return;

            var entries = BuildEntries();
            int defaultWidth = Math.Max(Width, 280);
            var popup = new SearchComboPopup(
                entries,
                SelectedIndex,
                defaultWidth,
                _savedPopupSize,
                SearchPlaceholder,
                initialSearch);

            _popup = popup;
            popup.FormClosed += (_, _) =>
            {
                _savedPopupSize = popup.ClientSize;
                _popup = null;
                _closedTick = Environment.TickCount64;

                if (popup.SelectedEntryIndex is int chosen
                    && chosen >= 0
                    && chosen < Items.Count
                    && SelectedIndex != chosen)
                {
                    SelectedIndex = chosen;
                }

                Invalidate();
                if (!IsDisposed && Enabled)
                    Focus();
            };

            Rectangle below = RectangleToScreen(new Rectangle(0, 0, Width, Height));
            popup.ShowNear(below);
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _popup != null && !_popup.IsDisposed)
                _popup.Close();
            base.Dispose(disposing);
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case WM_LBUTTONDOWN:
                case WM_LBUTTONDBLCLK:
                    if (Enabled)
                    {
                        Focus();
                        OpenPopup(null);
                    }
                    return;

                case WM_MOUSEWHEEL:
                case CB_SHOWDROPDOWN:
                    return;

                case WM_KEYDOWN:
                case WM_SYSKEYDOWN:
                {
                    Keys key = (Keys)(int)m.WParam;
                    if (key is Keys.F4 or Keys.Down or Keys.Up or Keys.Space or Keys.Return)
                        OpenPopup(null);
                    else if (key is Keys.Delete or Keys.Back)
                    {
                        if (Items.Count > 0 && SelectedIndex != 0)
                            SelectedIndex = 0;
                    }
                    return;
                }

                case WM_CHAR:
                {
                    char c = (char)(int)m.WParam;
                    if (!char.IsControl(c))
                        OpenPopup(c.ToString());
                    return;
                }
            }

            base.WndProc(ref m);
        }
    }

    /// <summary>Ventana flotante de selección única: cuadro de búsqueda, lista filtrable y esquina redimensionable.</summary>
    internal sealed class SearchComboPopup : Form
    {
        public sealed class Entry
        {
            public Entry(int index, string text)
            {
                Index = index;
                Text = text;
            }

            public int Index { get; }
            public string Text { get; }
        }

        private sealed class BufferedListBox : ListBox
        {
            public BufferedListBox()
            {
                DoubleBuffered = true;
                SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
            }

            protected override void OnSizeChanged(EventArgs e)
            {
                base.OnSizeChanged(e);
                Invalidate();
            }
        }

        private readonly List<Entry> _all;
        private readonly List<Entry> _visible = new();
        private readonly int _currentSelectedIndex;
        private readonly ListBox _list;
        private readonly TextBox _search;
        private readonly Label _empty;
        private readonly Label _count;
        private readonly AntdUI.Panel _searchHost;
        private int _hoverIndex = -1;
        private bool _closing;

        public int? SelectedEntryIndex { get; private set; }

        private int S(int v) => (int)Math.Round(v * DeviceDpi / 96f);

        public SearchComboPopup(
            List<Entry> entries,
            int currentSelectedIndex,
            int defaultWidth,
            Size? savedSize,
            string placeholder,
            string? initialSearch)
        {
            _all = entries;
            _currentSelectedIndex = currentSelectedIndex;

            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            KeyPreview = true;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5F);
            DoubleBuffered = true;

            Size initialSize = savedSize ?? new Size(S(defaultWidth), S(300));
            ClientSize = new Size(
                Math.Max(S(220), initialSize.Width),
                Math.Max(S(180), initialSize.Height));

            int w = ClientSize.Width;
            int h = ClientSize.Height;
            int pad = S(8);
            int footerHeight = S(24);

            _searchHost = new AntdUI.Panel
            {
                Back = Color.White,
                BorderColor = AntdTheme.InputBorder,
                BorderWidth = 1F,
                Radius = 8,
                Location = new Point(pad, pad),
                Size = new Size(w - pad * 2, S(34)),
                Cursor = Cursors.IBeam,
            };
            _search = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(S(10), S(7)),
                Width = _searchHost.Width - S(20),
                Cursor = Cursors.IBeam,
            };
            _searchHost.MouseDown += (_, _) => _search.Focus();
            _searchHost.Controls.Add(_search);

            Label hint = new()
            {
                AutoSize = false,
                Text = placeholder,
                ForeColor = AntdTheme.TextMuted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F),
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(S(10), S(5)),
                Size = new Size(_search.Width, S(24)),
                Cursor = Cursors.IBeam,
            };
            hint.MouseDown += (_, _) => _search.Focus();
            _searchHost.Controls.Add(hint);
            hint.BringToFront();
            _search.TextChanged += (_, _) => hint.Visible = _search.TextLength == 0;
            AntdInputHost.Bind(_searchHost, _search);

            int listTop = pad * 2 + S(34);
            _list = new BufferedListBox
            {
                BorderStyle = BorderStyle.None,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = S(28),
                IntegralHeight = false,
                Location = new Point(pad, listTop),
                Size = new Size(w - pad * 2, h - listTop - footerHeight),
                BackColor = Color.White,
                Cursor = Cursors.Hand,
            };

            _empty = new Label
            {
                AutoSize = false,
                Text = "Sin resultados",
                ForeColor = AntdTheme.TextMuted,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = _list.Location,
                Size = new Size(_list.Width, S(40)),
                Visible = false,
            };

            _count = new Label
            {
                AutoSize = false,
                ForeColor = AntdTheme.TextMuted,
                Font = new Font("Segoe UI", 8.25F),
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(pad + S(2), h - footerHeight + S(2)),
                Size = new Size(w - pad * 2 - S(20), footerHeight - S(4)),
            };

            _searchHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _search.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            hint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _list.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _empty.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _count.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            MinimumSize = new Size(S(220), S(180));

            Controls.Add(_searchHost);
            Controls.Add(_list);
            Controls.Add(_empty);
            Controls.Add(_count);

            _search.TextChanged += (_, _) => ApplyFilter();
            _search.KeyDown += Search_KeyDown;
            _list.DrawItem += List_DrawItem;
            _list.MouseMove += List_MouseMove;
            _list.MouseLeave += (_, _) => SetHover(-1);
            _list.MouseUp += List_MouseUp;
            _list.KeyDown += List_KeyDown;
            Deactivate += (_, _) => Finish(null);

            if (!string.IsNullOrEmpty(initialSearch))
                _search.Text = initialSearch;
            ApplyFilter();

            Shown += (_, _) =>
            {
                _search.Focus();
                _search.SelectionStart = _search.TextLength;
            };
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x00020000; // CS_DROPSHADOW
                return cp;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using Pen p = new(AntdTheme.InputBorder);
            e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1);

            using Pen sep = new(Color.FromArgb(235, 235, 243));
            int sepY = _list.Bottom + S(2);
            e.Graphics.DrawLine(sep, S(8), sepY, Width - S(8), sepY);

            // Tirador de redimensionado (esquina inferior derecha).
            using SolidBrush dot = new(Color.FromArgb(150, 150, 165));
            int d = Math.Max(2, S(2));
            int gap = Math.Max(2, S(4));
            for (int i = 0; i < 3; i++)
                for (int j = 0; j <= i; j++)
                    e.Graphics.FillRectangle(dot,
                        Width - S(4) - d - j * gap,
                        Height - S(4) - d - (2 - i) * gap,
                        d, d);
        }

        private const int WM_NCHITTEST = 0x0084;
        private const int HTBOTTOMRIGHT = 17;

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCHITTEST)
            {
                base.WndProc(ref m);
                if ((int)m.Result == 1) // HTCLIENT
                {
                    long lp = m.LParam.ToInt64();
                    Point pt = PointToClient(new Point((short)(lp & 0xFFFF), (short)((lp >> 16) & 0xFFFF)));
                    int grip = S(16);
                    if (pt.X >= Width - grip && pt.Y >= Height - grip)
                        m.Result = (IntPtr)HTBOTTOMRIGHT;
                }
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            _list?.Invalidate();
            _searchHost?.Invalidate();
            Invalidate();
        }

        public void ShowNear(Rectangle owner)
        {
            Rectangle area = Screen.FromRectangle(owner).WorkingArea;
            if (Width > area.Width) Width = area.Width;
            if (Height > area.Height) Height = area.Height;

            int x = Math.Min(Math.Max(owner.Left, area.Left), area.Right - Width);
            int y = owner.Bottom + 2;
            if (y + Height > area.Bottom)
                y = Math.Max(area.Top, owner.Top - Height - 2);

            Location = new Point(x, y);
            Show();
            Activate();
        }

        private void Finish(int? selectedIndex)
        {
            if (_closing) return;
            _closing = true;
            SelectedEntryIndex = selectedIndex;
            Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Finish(null);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ── Filtro y selección ────────────────────────────────────────────────

        private static bool Matches(string text, string term)
            => CultureInfo.CurrentCulture.CompareInfo.IndexOf(
                   text, term, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

        private void ApplyFilter()
        {
            string term = _search.Text.Trim();
            _visible.Clear();
            _visible.AddRange(term.Length == 0 ? _all : _all.Where(e => Matches(e.Text, term)));

            _hoverIndex = -1;
            _list.BeginUpdate();
            _list.Items.Clear();
            foreach (Entry e in _visible)
                _list.Items.Add(e);

            if (_visible.Count > 0)
            {
                int activeIdx = _visible.FindIndex(e => e.Index == _currentSelectedIndex);
                _list.SelectedIndex = activeIdx >= 0 ? activeIdx : 0;
            }
            _list.EndUpdate();

            _empty.Visible = _visible.Count == 0;
            _count.Text = term.Length == 0
                ? $"{_all.Count} elementos"
                : $"{_visible.Count} de {_all.Count}";
        }

        private void SetHover(int index)
        {
            if (_hoverIndex == index) return;
            int prev = _hoverIndex;
            _hoverIndex = index;

            if (prev >= 0 && prev < _list.Items.Count)
                _list.Invalidate(_list.GetItemRectangle(prev));
            if (_hoverIndex >= 0 && _hoverIndex < _list.Items.Count)
                _list.Invalidate(_list.GetItemRectangle(_hoverIndex));
        }

        private void List_MouseMove(object? sender, MouseEventArgs e)
        {
            int index = _list.IndexFromPoint(e.Location);
            SetHover(index >= 0 && index < _list.Items.Count ? index : -1);
        }

        private void List_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            int index = _list.IndexFromPoint(e.Location);
            if (index < 0 || index >= _list.Items.Count) return;

            if (_list.Items[index] is Entry entry)
                Finish(entry.Index);
        }

        private void List_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                if (_list.SelectedItem is Entry entry)
                    Finish(entry.Index);
            }
            else if (e.KeyCode == Keys.Up && _list.SelectedIndex <= 0)
            {
                e.Handled = true;
                _search.Focus();
            }
        }

        private void Search_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                if (_list.SelectedItem is Entry selected)
                    Finish(selected.Index);
                else if (_visible.Count > 0)
                    Finish(_visible[0].Index);
            }
            else if (e.KeyCode == Keys.Down && _list.Items.Count > 0)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                _list.Focus();
                if (_list.SelectedIndex < 0)
                    _list.SelectedIndex = 0;
            }
        }

        // ── Dibujo ────────────────────────────────────────────────────────────

        private void List_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _list.Items.Count) return;

            Graphics g = e.Graphics;
            Rectangle r = e.Bounds;
            if (_list.Items[e.Index] is not Entry entry) return;

            bool isCurrent = entry.Index == _currentSelectedIndex;
            bool isFocused = (e.State & DrawItemState.Selected) != 0 && _list.Focused;
            bool isHovered = e.Index == _hoverIndex;

            Color backColor = isHovered || isFocused
                ? AntdTheme.PrimarySoft
                : isCurrent
                    ? Color.FromArgb(247, 242, 253)
                    : Color.White;

            using (SolidBrush back = new(backColor))
                g.FillRectangle(back, r);

            Color foreColor = isCurrent ? AntdTheme.Primary : AntdTheme.TextStrong;
            Font font = isCurrent ? new Font(_list.Font, FontStyle.Bold) : _list.Font;
            Rectangle textRect = new(r.X + S(10), r.Y, r.Width - S(16), r.Height);

            try
            {
                TextRenderer.DrawText(g, entry.Text, font, textRect, foreColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            finally
            {
                if (isCurrent) font.Dispose();
            }
        }
    }
}
