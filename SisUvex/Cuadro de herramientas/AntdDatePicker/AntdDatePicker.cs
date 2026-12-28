using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SisUvex.Nomina.Asistencia_AS
{
    /// <summary>
    /// <see cref="AntdUI.DatePicker"/> con apariencia AntdUI y edición por teclado/mouse estilo
    /// <see cref="DateTimePicker"/> de Windows Forms (solo números, segmentos día/mes/año con flechas
    /// arriba/abajo y sobrescritura automática), exponiendo <see cref="Value"/> como <see cref="DateTime"/>.
    /// </summary>
    [ToolboxItem(true)]
    [ToolboxBitmap(typeof(DateTimePicker))]
    [Description("Selector de fecha con apariencia AntdUI y edición por segmentos estilo DateTimePicker de Windows Forms.")]
    public class AntdDatePicker : AntdUI.DatePicker
    {
        private const int WM_IME_COMPOSITION = 0x010F;
        private const int WM_IME_CHAR = 0x0286;

        private enum SegmentKind
        {
            Day,
            Month,
            Year,
            Year2,
            Hour24,
            Minute,
            Second
        }

        private readonly struct FormatToken
        {
            public readonly bool IsSegment;
            public readonly SegmentKind Kind;
            public readonly string Pattern;

            public FormatToken(string literal)
            {
                IsSegment = false;
                Kind = default;
                Pattern = literal;
            }

            public FormatToken(SegmentKind kind, string pattern)
            {
                IsSegment = true;
                Kind = kind;
                Pattern = pattern;
            }
        }

        private readonly struct DateSegment
        {
            public readonly SegmentKind Kind;
            public readonly int Start;
            public readonly int Length;

            public DateSegment(SegmentKind kind, int start, int length)
            {
                Kind = kind;
                Start = start;
                Length = length;
            }

            public int End => Start + Length;
        }

        private bool _maskedDateInput = true;
        private int _activeSegment;
        private string _digitBuffer = string.Empty;
        private bool _justAutoAdvanced;
        private bool _updatingInternally;
        private bool _mouseDownOnText;
        private bool _allSelected;
        private Rectangle _calendarIconRect;

        public AntdDatePicker()
        {
            AntdTheme.ApplyLocalization();
            // Sin esto, al escribir la fecha con el teclado el valor interno no cambia hasta confirmar la fecha
            // completa, y un botón (que no quita el foco) leía todavía la fecha anterior.
            EnabledValueTextChange = true;
            Format = "dd/MM/yyyy";
            ImeMode = ImeMode.Disable;
        }

        [Category("Comportamiento")]
        [DefaultValue(true)]
        [Description("Edición de fecha por segmentos estilo DateTimePicker de Windows Forms (solo números, flechas arriba/abajo y sobrescritura).")]
        public bool MaskedDateInput
        {
            get => _maskedDateInput;
            set
            {
                _maskedDateInput = value;
                ImeMode = value ? ImeMode.Disable : ImeMode.NoControl;
                ResetTypingState();
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new DateTime Value
        {
            get => TryParseTypedText(out DateTime typed) ? typed : (base.Value ?? DateTime.Today);
            set
            {
                ResetTypingState();
                base.Value = value;
            }
        }

        public void ClearValue()
        {
            ResetTypingState();
            base.Value = null;
            Text = string.Empty;
        }

        private bool IsMaskedActive =>
            _maskedDateInput &&
            !DesignMode &&
            LicenseManager.UsageMode != LicenseUsageMode.Designtime;

        private void ResetTypingState()
        {
            _digitBuffer = string.Empty;
            _justAutoAdvanced = false;
            _allSelected = false;
        }

        protected override void PaintRIcon(AntdUI.Canvas g, Rectangle rect_r)
        {
            _calendarIconRect = rect_r;
            base.PaintRIcon(g, rect_r);
        }

        private bool IsPointInCalendarIcon(Point pt)
        {
            if (!ShowIcon)
                return false;

            if (!_calendarIconRect.IsEmpty)
                return pt.X >= _calendarIconRect.Left - 4;

            return pt.X >= Width - Math.Max(28, Height);
        }

        protected override void OnClickContent(MouseEventArgs e)
        {
            if (ReadOnly)
                return;

            if (!IsMaskedActive)
            {
                base.OnClickContent(e);
                return;
            }

            // Clic en el ícono de calendario (o en el campo cuando está vacío) despliega/cierra el calendario.
            if (IsPointInCalendarIcon(e.Location) || !TryGetCurrentDate(out _))
            {
                base.OnClickContent(e);
                return;
            }

            // Clic sobre la fecha ya escrita: cierra el popup si estaba abierto y mantiene el segmento seleccionado.
            if (ExpandDrop)
                ExpandDrop = false;
        }

        protected override void OnClearValue()
        {
            if (ReadOnly)
                return;

            ResetTypingState();
            base.OnClearValue();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);

            if (!IsMaskedActive || ReadOnly || _mouseDownOnText)
                return;

            ResetTypingState();
            _activeSegment = 0;
            if (TryGetCurrentDate(out _))
                SelectSegment(0);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            if (IsMaskedActive && !ReadOnly)
            {
                CommitPartialYearIfNeeded();
                ResetTypingState();
            }

            base.OnLostFocus(e);
        }

        protected override void OnValueChanged(DateTime? e)
        {
            base.OnValueChanged(e);

            if (!IsMaskedActive || _updatingInternally)
                return;

            ResetTypingState();
            if (Focused && !ReadOnly && e.HasValue && IsHandleCreated)
            {
                BeginInvoke(() =>
                {
                    if (!IsDisposed && Focused && !ReadOnly && TryGetCurrentDate(out _))
                        SelectSegment(_activeSegment);
                });
            }
        }

        protected override void OnOpenContextMenu()
        {
            if (IsMaskedActive)
                return;

            base.OnOpenContextMenu();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            _mouseDownOnText = IsMaskedActive &&
                               !ReadOnly &&
                               e.Button == MouseButtons.Left &&
                               !IsPointInCalendarIcon(e.Location) &&
                               TryGetCurrentDate(out _);

            base.OnMouseDown(e);

            if (!_mouseDownOnText)
                return;

            if (TryGetCurrentDate(out DateTime dt))
            {
                int caret = SelectionStart;
                CommitPartialYearIfNeeded();
                ResetTypingState();
                if (!TryGetCurrentDate(out dt))
                    return;
                List<DateSegment> segments = BuildSegments(dt);
                int index = FindSegmentIndexForCaret(segments, caret);
                SelectSegment(index);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_mouseDownOnText && e.Button == MouseButtons.Left)
                return;

            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            bool wasTextClick = _mouseDownOnText;
            _mouseDownOnText = false;

            base.OnMouseUp(e);

            if (wasTextClick && !ReadOnly && TryGetCurrentDate(out _))
                SelectSegment(_activeSegment);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (IsMaskedActive && Focused && !ReadOnly && !ExpandDrop && e.Delta != 0)
            {
                StepSegment(e.Delta > 0 ? 1 : -1);
                return;
            }

            base.OnMouseWheel(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (IsMaskedActive && (m.Msg == WM_IME_CHAR || m.Msg == WM_IME_COMPOSITION))
                return;

            base.WndProc(ref m);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (!IsMaskedActive)
                return base.ProcessCmdKey(ref msg, keyData);

            if (ReadOnly)
            {
                // Evita que Down/F4/Alt+Down abran el calendario cuando el control está bloqueado.
                if (keyData is Keys.Down or Keys.F4 or (Keys.Alt | Keys.Down))
                    return true;
                return base.ProcessCmdKey(ref msg, keyData);
            }

            if (keyData == Keys.F4 || keyData == (Keys.Alt | Keys.Down))
            {
                ExpandDrop = !ExpandDrop;
                return true;
            }

            if (keyData == Keys.Escape && ExpandDrop)
            {
                ExpandDrop = false;
                return true;
            }

            if (ExpandDrop && keyData == Keys.Enter)
                return base.ProcessCmdKey(ref msg, keyData);

            switch (keyData)
            {
                case Keys.Up:
                case Keys.Shift | Keys.Up:
                    StepSegment(1);
                    return true;

                case Keys.Down:
                case Keys.Shift | Keys.Down:
                    StepSegment(-1);
                    return true;

                case Keys.Left:
                case Keys.Shift | Keys.Left:
                    MoveSegment(-1);
                    return true;

                case Keys.Right:
                case Keys.Shift | Keys.Right:
                    MoveSegment(1);
                    return true;

                case Keys.Home:
                case Keys.Shift | Keys.Home:
                case Keys.Control | Keys.Home:
                    CommitPartialYearIfNeeded();
                    ResetTypingState();
                    SelectSegment(0);
                    return true;

                case Keys.End:
                case Keys.Shift | Keys.End:
                case Keys.Control | Keys.End:
                    CommitPartialYearIfNeeded();
                    ResetTypingState();
                    SelectLastSegment();
                    return true;

                case Keys.Back:
                case Keys.Control | Keys.Back:
                    HandleBackspace(ctrl: keyData == (Keys.Control | Keys.Back));
                    return true;

                case Keys.Delete:
                    HandleDelete();
                    return true;

                case Keys.Control | Keys.A:
                    SelectAllDate();
                    return true;

                case Keys.Control | Keys.C:
                    CopyDateToClipboard();
                    return true;

                case Keys.Control | Keys.X:
                    HandleCut();
                    return true;

                case Keys.Control | Keys.V:
                    HandlePaste();
                    return true;

                case Keys.Control | Keys.Z:
                case Keys.Control | Keys.Y:
                    return true;

                case Keys.Enter:
                    CommitPartialYearIfNeeded();
                    ResetTypingState();
                    if (TryGetCurrentDate(out _))
                        SelectSegment(_activeSegment);
                    return false;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        public override void ProcessShortcutKeys(ShortcutKeys keyData)
        {
            if (!IsMaskedActive)
            {
                base.ProcessShortcutKeys(keyData);
                return;
            }

            if (ReadOnly)
            {
                if (keyData == ShortcutKeys.ControlC)
                    CopyDateToClipboard();
                return;
            }

            switch (keyData)
            {
                case ShortcutKeys.Up:
                case ShortcutKeys.UpShift:
                    StepSegment(1);
                    return;
                case ShortcutKeys.Down:
                case ShortcutKeys.DownShift:
                    StepSegment(-1);
                    return;
                case ShortcutKeys.Left:
                case ShortcutKeys.LeftShift:
                    MoveSegment(-1);
                    return;
                case ShortcutKeys.Right:
                case ShortcutKeys.RightShift:
                    MoveSegment(1);
                    return;
                case ShortcutKeys.Home:
                case ShortcutKeys.HomeShift:
                case ShortcutKeys.HomeControl:
                case ShortcutKeys.HomeControlShift:
                    CommitPartialYearIfNeeded();
                    ResetTypingState();
                    SelectSegment(0);
                    return;
                case ShortcutKeys.End:
                case ShortcutKeys.EndShift:
                case ShortcutKeys.EndControl:
                case ShortcutKeys.EndControlShift:
                    CommitPartialYearIfNeeded();
                    ResetTypingState();
                    SelectLastSegment();
                    return;
                case ShortcutKeys.Back:
                case ShortcutKeys.BackControl:
                    HandleBackspace(ctrl: keyData == ShortcutKeys.BackControl);
                    return;
                case ShortcutKeys.Delete:
                    HandleDelete();
                    return;
                case ShortcutKeys.ControlA:
                    SelectAllDate();
                    return;
                case ShortcutKeys.ControlC:
                    CopyDateToClipboard();
                    return;
                case ShortcutKeys.ControlX:
                    HandleCut();
                    return;
                case ShortcutKeys.ControlV:
                    HandlePaste();
                    return;
                case ShortcutKeys.ControlZ:
                case ShortcutKeys.ControlY:
                case ShortcutKeys.PageUp:
                case ShortcutKeys.PageDown:
                    return;
                default:
                    base.ProcessShortcutKeys(keyData);
                    return;
            }
        }

        protected override bool Verify(char key, out string? change)
        {
            if (!IsMaskedActive)
                return base.Verify(key, out change);

            change = null;
            if (ReadOnly || char.IsControl(key))
                return false;

            if (key >= '0' && key <= '9')
            {
                HandleDigit(key - '0');
                return false;
            }

            if (key is '/' or '-' or '.' or ':' or ' ')
            {
                HandleSeparator();
                return false;
            }

            // Bloquea cualquier letra o símbolo no permitido.
            return false;
        }

        private void HandleSeparator()
        {
            if (!TryGetCurrentDate(out _))
                return;

            // Si acabamos de avanzar automáticamente al completar el segmento anterior (p. ej. "05/"),
            // ignoramos la diagonal para que el usuario no se salte el mes al escribir "05/03/2026".
            if (_justAutoAdvanced)
            {
                _justAutoAdvanced = false;
                return;
            }

            CommitPartialYearIfNeeded();
            _digitBuffer = string.Empty;
            _allSelected = false;
            AdvanceSegment(autoAdvanced: false, wrap: false);
        }

        private void HandleDigit(int digit)
        {
            if (!TryGetCurrentDate(out DateTime dt))
            {
                dt = ClampToMinMax(DateTime.Today);
                _activeSegment = 0;
                ResetTypingState();
                ApplyDateValue(dt, keepSelection: false);
            }

            List<DateSegment> segments = BuildSegments(dt);
            if (segments.Count == 0)
                return;

            if (_allSelected)
            {
                _activeSegment = 0;
                ResetTypingState();
            }

            _justAutoAdvanced = false;
            _activeSegment = Math.Clamp(_activeSegment, 0, segments.Count - 1);
            DateSegment seg = segments[_activeSegment];

            switch (seg.Kind)
            {
                case SegmentKind.Day:
                    HandleDayDigit(dt, digit, segments.Count);
                    break;

                case SegmentKind.Month:
                    HandleMonthDigit(dt, digit, segments.Count);
                    break;

                case SegmentKind.Year:
                    HandleYearDigit(dt, digit, segments.Count);
                    break;

                case SegmentKind.Year2:
                    HandleYear2Digit(dt, digit, segments.Count);
                    break;

                case SegmentKind.Hour24:
                    HandleTwoDigitRange(dt, digit, 23, segments.Count,
                        (d, v) => new DateTime(d.Year, d.Month, d.Day, v, d.Minute, d.Second));
                    break;

                case SegmentKind.Minute:
                    HandleTwoDigitRange(dt, digit, 59, segments.Count,
                        (d, v) => new DateTime(d.Year, d.Month, d.Day, d.Hour, v, d.Second));
                    break;

                case SegmentKind.Second:
                    HandleTwoDigitRange(dt, digit, 59, segments.Count,
                        (d, v) => new DateTime(d.Year, d.Month, d.Day, d.Hour, d.Minute, v));
                    break;
            }
        }

        private void HandleDayDigit(DateTime dt, int digit, int segmentCount)
        {
            int maxDay = DateTime.DaysInMonth(dt.Year, dt.Month);

            if (_digitBuffer.Length == 0)
            {
                if (digit == 0)
                {
                    _digitBuffer = "0";
                    SelectSegment(_activeSegment);
                    return;
                }

                int day = Math.Min(digit, maxDay);
                DateTime next = ClampToMinMax(new DateTime(dt.Year, dt.Month, day, dt.Hour, dt.Minute, dt.Second));

                if (digit >= 4)
                {
                    _digitBuffer = string.Empty;
                    ApplyDateValue(next, keepSelection: false);
                    AdvanceSegment(autoAdvanced: true, wrap: false, segmentCount);
                }
                else
                {
                    _digitBuffer = digit.ToString(CultureInfo.InvariantCulture);
                    ApplyDateValue(next, keepSelection: true);
                }
                return;
            }

            int first = _digitBuffer[0] - '0';
            int combined = first * 10 + digit;
            _digitBuffer = string.Empty;

            int finalDay;
            if (combined == 0)
                finalDay = 1;
            else if (combined <= maxDay)
                finalDay = combined;
            else if (combined <= 31)
                finalDay = maxDay;
            else
                finalDay = digit >= 1 ? Math.Min(digit, maxDay) : maxDay;

            DateTime updated = ClampToMinMax(new DateTime(dt.Year, dt.Month, finalDay, dt.Hour, dt.Minute, dt.Second));
            ApplyDateValue(updated, keepSelection: false);
            AdvanceSegment(autoAdvanced: true, wrap: false, segmentCount);
        }

        private void HandleMonthDigit(DateTime dt, int digit, int segmentCount)
        {
            if (_digitBuffer.Length == 0)
            {
                if (digit == 0)
                {
                    _digitBuffer = "0";
                    SelectSegment(_activeSegment);
                    return;
                }

                int safeDay = Math.Min(dt.Day, DateTime.DaysInMonth(dt.Year, digit));
                DateTime next = ClampToMinMax(new DateTime(dt.Year, digit, safeDay, dt.Hour, dt.Minute, dt.Second));

                if (digit >= 2)
                {
                    _digitBuffer = string.Empty;
                    ApplyDateValue(next, keepSelection: false);
                    AdvanceSegment(autoAdvanced: true, wrap: false, segmentCount);
                }
                else
                {
                    _digitBuffer = "1";
                    ApplyDateValue(next, keepSelection: true);
                }
                return;
            }

            int first = _digitBuffer[0] - '0';
            int combined = first * 10 + digit;
            _digitBuffer = string.Empty;

            int finalMonth;
            if (first == 0)
                finalMonth = Math.Clamp(combined, 1, 12);
            else if (combined <= 12)
                finalMonth = combined;
            else
                finalMonth = digit >= 1 ? digit : 12;

            int clampedDay = Math.Min(dt.Day, DateTime.DaysInMonth(dt.Year, finalMonth));
            DateTime updated = ClampToMinMax(new DateTime(dt.Year, finalMonth, clampedDay, dt.Hour, dt.Minute, dt.Second));
            ApplyDateValue(updated, keepSelection: false);
            AdvanceSegment(autoAdvanced: true, wrap: false, segmentCount);
        }

        private void HandleYearDigit(DateTime dt, int digit, int segmentCount)
        {
            _digitBuffer += (char)('0' + digit);

            if (!int.TryParse(_digitBuffer, NumberStyles.None, CultureInfo.InvariantCulture, out int parsedYear))
            {
                _digitBuffer = string.Empty;
                SelectSegment(_activeSegment);
                return;
            }

            bool completed = _digitBuffer.Length >= 4;
            if (completed)
                _digitBuffer = string.Empty;

            if (parsedYear < 1)
            {
                SelectSegment(_activeSegment);
                return;
            }

            int safeYear = Math.Clamp(parsedYear, 1, 9999);
            int safeDay = Math.Min(dt.Day, DateTime.DaysInMonth(safeYear, dt.Month));
            DateTime next = new DateTime(safeYear, dt.Month, safeDay, dt.Hour, dt.Minute, dt.Second);

            if (completed)
            {
                next = ClampToMinMax(next);
                ApplyDateValue(next, keepSelection: false);
                if (_activeSegment < segmentCount - 1)
                    AdvanceSegment(autoAdvanced: true, wrap: false, segmentCount);
                else
                    SelectSegment(_activeSegment);
            }
            else
            {
                // Mientras se capturan 1-3 dígitos (p. ej. 1 -> 19 -> 199 -> 1995), no clamplear a MinDate.
                ApplyDateValue(next, keepSelection: true);
            }
        }

        private void HandleYear2Digit(DateTime dt, int digit, int segmentCount)
        {
            _digitBuffer += (char)('0' + digit);
            int twoDigit = int.Parse(_digitBuffer, CultureInfo.InvariantCulture);
            int fullYear = CultureInfo.CurrentCulture.Calendar.ToFourDigitYear(twoDigit);
            int safeDay = Math.Min(dt.Day, DateTime.DaysInMonth(fullYear, dt.Month));
            DateTime next = ClampToMinMax(new DateTime(fullYear, dt.Month, safeDay, dt.Hour, dt.Minute, dt.Second));

            if (_digitBuffer.Length >= 2)
            {
                _digitBuffer = string.Empty;
                ApplyDateValue(next, keepSelection: false);
                if (_activeSegment < segmentCount - 1)
                    AdvanceSegment(autoAdvanced: true, wrap: false, segmentCount);
                else
                    SelectSegment(_activeSegment);
            }
            else
            {
                ApplyDateValue(next, keepSelection: true);
            }
        }

        private void HandleTwoDigitRange(DateTime dt, int digit, int max, int segmentCount, Func<DateTime, int, DateTime> build)
        {
            if (_digitBuffer.Length == 0)
            {
                DateTime next = ClampToMinMax(build(dt, digit));
                if (digit * 10 > max)
                {
                    _digitBuffer = string.Empty;
                    ApplyDateValue(next, keepSelection: false);
                    AdvanceSegment(autoAdvanced: true, wrap: false, segmentCount);
                }
                else
                {
                    _digitBuffer = digit.ToString(CultureInfo.InvariantCulture);
                    ApplyDateValue(next, keepSelection: true);
                }
                return;
            }

            int first = _digitBuffer[0] - '0';
            int combined = first * 10 + digit;
            _digitBuffer = string.Empty;

            int finalVal = combined <= max ? combined : digit;
            DateTime updated = ClampToMinMax(build(dt, finalVal));
            ApplyDateValue(updated, keepSelection: false);
            AdvanceSegment(autoAdvanced: true, wrap: false, segmentCount);
        }

        private void StepSegment(int delta)
        {
            if (!TryGetCurrentDate(out DateTime dt))
            {
                dt = ClampToMinMax(DateTime.Today);
                _activeSegment = 0;
                ResetTypingState();
                ApplyDateValue(dt, keepSelection: true);
                return;
            }

            CommitPartialYearIfNeeded();
            if (!TryGetCurrentDate(out dt))
                return;

            ResetTypingState();
            List<DateSegment> segments = BuildSegments(dt);
            if (segments.Count == 0)
                return;

            _activeSegment = Math.Clamp(_activeSegment, 0, segments.Count - 1);
            DateSegment seg = segments[_activeSegment];
            DateTime next = dt;

            switch (seg.Kind)
            {
                case SegmentKind.Day:
                {
                    int maxDay = DateTime.DaysInMonth(dt.Year, dt.Month);
                    int nextDay = ((dt.Day - 1 + delta) % maxDay + maxDay) % maxDay + 1;
                    next = new DateTime(dt.Year, dt.Month, nextDay, dt.Hour, dt.Minute, dt.Second);
                    break;
                }
                case SegmentKind.Month:
                {
                    int nextMonth = ((dt.Month - 1 + delta) % 12 + 12) % 12 + 1;
                    int safeDay = Math.Min(dt.Day, DateTime.DaysInMonth(dt.Year, nextMonth));
                    next = new DateTime(dt.Year, nextMonth, safeDay, dt.Hour, dt.Minute, dt.Second);
                    break;
                }
                case SegmentKind.Year:
                case SegmentKind.Year2:
                {
                    int nextYear = Math.Clamp(dt.Year + delta, 1, 9999);
                    int safeDay = Math.Min(dt.Day, DateTime.DaysInMonth(nextYear, dt.Month));
                    next = new DateTime(nextYear, dt.Month, safeDay, dt.Hour, dt.Minute, dt.Second);
                    break;
                }
                case SegmentKind.Hour24:
                {
                    int nextHour = ((dt.Hour + delta) % 24 + 24) % 24;
                    next = new DateTime(dt.Year, dt.Month, dt.Day, nextHour, dt.Minute, dt.Second);
                    break;
                }
                case SegmentKind.Minute:
                {
                    int nextMin = ((dt.Minute + delta) % 60 + 60) % 60;
                    next = new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, nextMin, dt.Second);
                    break;
                }
                case SegmentKind.Second:
                {
                    int nextSec = ((dt.Second + delta) % 60 + 60) % 60;
                    next = new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, nextSec);
                    break;
                }
            }

            next = ClampToMinMax(next);
            ApplyDateValue(next, keepSelection: true);
        }

        private void MoveSegment(int delta)
        {
            if (!TryGetCurrentDate(out DateTime dt))
                return;

            CommitPartialYearIfNeeded();
            ResetTypingState();

            List<DateSegment> segments = BuildSegments(dt);
            if (segments.Count == 0)
                return;

            int nextIndex = ((_activeSegment + delta) % segments.Count + segments.Count) % segments.Count;
            SelectSegment(nextIndex);
        }

        private void AdvanceSegment(bool autoAdvanced, bool wrap, int? knownCount = null)
        {
            int count = knownCount ?? (TryGetCurrentDate(out DateTime dt) ? BuildSegments(dt).Count : 0);
            if (count <= 0)
                return;

            int nextIndex = _activeSegment + 1;
            if (nextIndex >= count)
                nextIndex = wrap ? 0 : count - 1;

            _justAutoAdvanced = autoAdvanced && nextIndex != _activeSegment;
            SelectSegment(nextIndex);
        }

        private void HandleBackspace(bool ctrl)
        {
            if (!TryGetCurrentDate(out DateTime dt))
                return;

            if (ctrl || _allSelected)
            {
                ClearValue();
                return;
            }

            if (_digitBuffer.Length > 0)
            {
                _digitBuffer = _digitBuffer[..^1];
                List<DateSegment> segments = BuildSegments(dt);
                if (_digitBuffer.Length > 0 &&
                    _activeSegment >= 0 &&
                    _activeSegment < segments.Count &&
                    segments[_activeSegment].Kind == SegmentKind.Year &&
                    int.TryParse(_digitBuffer, NumberStyles.None, CultureInfo.InvariantCulture, out int partialYear) &&
                    partialYear >= 1)
                {
                    int safeDay = Math.Min(dt.Day, DateTime.DaysInMonth(partialYear, dt.Month));
                    ApplyDateValue(new DateTime(partialYear, dt.Month, safeDay, dt.Hour, dt.Minute, dt.Second), keepSelection: true);
                    return;
                }

                SelectSegment(_activeSegment);
                return;
            }

            if (_activeSegment > 0)
                SelectSegment(_activeSegment - 1);
            else
                SelectSegment(0);
        }

        private void HandleDelete()
        {
            if (!TryGetCurrentDate(out _))
                return;

            ClearValue();
        }

        private void SelectAllDate()
        {
            if (!TryGetCurrentDate(out _))
                return;

            CommitPartialYearIfNeeded();
            _digitBuffer = string.Empty;
            _justAutoAdvanced = false;
            _allSelected = true;
            SelectAll();
        }

        private void CopyDateToClipboard()
        {
            string text = (Text ?? string.Empty).Trim();
            if (text.Length == 0)
                return;

            try
            {
                Clipboard.SetText(text);
            }
            catch
            {
                // Ignora si el portapapeles está bloqueado por otro proceso.
            }
        }

        private void HandleCut()
        {
            CopyDateToClipboard();
            ClearValue();
        }

        private void HandlePaste()
        {
            string raw;
            try
            {
                if (!Clipboard.ContainsText())
                    return;
                raw = Clipboard.GetText().Trim();
            }
            catch
            {
                return;
            }

            if (TryParseDateString(raw, out DateTime parsed))
            {
                ResetTypingState();
                ApplyDateValue(ClampToMinMax(parsed), keepSelection: true);
            }
        }

        private void CommitPartialYearIfNeeded()
        {
            if (_digitBuffer.Length is < 1 or >= 4)
                return;

            if (!TryGetCurrentDate(out DateTime dt))
                return;

            List<DateSegment> segments = BuildSegments(dt);
            if (_activeSegment < 0 || _activeSegment >= segments.Count)
                return;

            if (segments[_activeSegment].Kind != SegmentKind.Year)
                return;

            if (!int.TryParse(_digitBuffer, NumberStyles.None, CultureInfo.InvariantCulture, out int partial))
                return;

            int resolvedYear = _digitBuffer.Length <= 2
                ? CultureInfo.CurrentCulture.Calendar.ToFourDigitYear(partial)
                : Math.Clamp(partial, 1, 9999);

            int safeDay = Math.Min(dt.Day, DateTime.DaysInMonth(resolvedYear, dt.Month));
            DateTime normalized = ClampToMinMax(new DateTime(resolvedYear, dt.Month, safeDay, dt.Hour, dt.Minute, dt.Second));
            _digitBuffer = string.Empty;
            ApplyDateValue(normalized, keepSelection: false);
        }

        private void ApplyDateValue(DateTime next, bool keepSelection)
        {
            _updatingInternally = true;
            try
            {
                string expectedText = next.ToString(GetEffectiveFormat(), CultureInfo.InvariantCulture);
                base.Value = next;
                if (!string.Equals(Text, expectedText, StringComparison.Ordinal))
                    Text = expectedText;
            }
            finally
            {
                _updatingInternally = false;
            }

            if (keepSelection && Focused)
                SelectSegment(_activeSegment);
        }

        private void SelectSegment(int index)
        {
            if (!TryGetCurrentDate(out DateTime dt))
                return;

            List<DateSegment> segments = BuildSegments(dt);
            if (segments.Count == 0)
                return;

            _activeSegment = Math.Clamp(index, 0, segments.Count - 1);
            _allSelected = false;
            DateSegment seg = segments[_activeSegment];
            Select(seg.Start, seg.Length);
        }

        private void SelectLastSegment()
        {
            if (!TryGetCurrentDate(out DateTime dt))
                return;

            List<DateSegment> segments = BuildSegments(dt);
            if (segments.Count > 0)
                SelectSegment(segments.Count - 1);
        }

        private static int FindSegmentIndexForCaret(List<DateSegment> segments, int caret)
        {
            if (segments.Count == 0)
                return 0;

            for (int i = 0; i < segments.Count; i++)
            {
                if (caret <= segments[i].End)
                    return i;
            }

            return segments.Count - 1;
        }

        private DateTime ClampToMinMax(DateTime value)
        {
            if (MinDate.HasValue && value < MinDate.Value)
                value = MinDate.Value;
            if (MaxDate.HasValue && value > MaxDate.Value)
                value = MaxDate.Value;
            return value;
        }

        private string GetEffectiveFormat()
            => string.IsNullOrWhiteSpace(Format) ? "dd/MM/yyyy" : Format;

        private bool TryGetCurrentDate(out DateTime date)
        {
            string text = (Text ?? string.Empty).Trim();
            if (text.Length == 0)
            {
                date = default;
                return false;
            }

            if (TryParseTypedText(out date))
                return true;

            if (base.Value.HasValue)
            {
                date = base.Value.Value;
                return true;
            }

            date = default;
            return false;
        }

        private List<DateSegment> BuildSegments(DateTime dt)
        {
            List<FormatToken> tokens = ParseFormatTokens(GetEffectiveFormat());
            List<DateSegment> segments = new(tokens.Count);
            int pos = 0;

            foreach (FormatToken token in tokens)
            {
                if (!token.IsSegment)
                {
                    pos += token.Pattern.Length;
                    continue;
                }

                string part = FormatSingleToken(dt, token);
                segments.Add(new DateSegment(token.Kind, pos, part.Length));
                pos += part.Length;
            }

            return segments;
        }

        private static string FormatSingleToken(DateTime dt, FormatToken token)
        {
            string pattern = token.Pattern.Length == 1 ? "%" + token.Pattern : token.Pattern;
            return dt.ToString(pattern, CultureInfo.InvariantCulture);
        }

        private static List<FormatToken> ParseFormatTokens(string format)
        {
            List<FormatToken> tokens = new();
            int i = 0;

            while (i < format.Length)
            {
                char c = format[i];

                if (c == '\\' && i + 1 < format.Length)
                {
                    tokens.Add(new FormatToken(format[i + 1].ToString()));
                    i += 2;
                    continue;
                }

                if (c is '\'' or '"')
                {
                    int end = format.IndexOf(c, i + 1);
                    if (end > i)
                    {
                        tokens.Add(new FormatToken(format.Substring(i + 1, end - i - 1)));
                        i = end + 1;
                        continue;
                    }
                }

                int run = 1;
                while (i + run < format.Length && format[i + run] == c)
                    run++;

                string chunk = format.Substring(i, run);
                switch (c)
                {
                    case 'd' when run <= 2:
                        tokens.Add(new FormatToken(SegmentKind.Day, chunk));
                        break;
                    case 'M' when run <= 2:
                        tokens.Add(new FormatToken(SegmentKind.Month, chunk));
                        break;
                    case 'y' when run >= 3:
                        tokens.Add(new FormatToken(SegmentKind.Year, chunk));
                        break;
                    case 'y' when run <= 2:
                        tokens.Add(new FormatToken(SegmentKind.Year2, chunk));
                        break;
                    case 'H' when run <= 2:
                        tokens.Add(new FormatToken(SegmentKind.Hour24, chunk));
                        break;
                    case 'm' when run <= 2:
                        tokens.Add(new FormatToken(SegmentKind.Minute, chunk));
                        break;
                    case 's' when run <= 2:
                        tokens.Add(new FormatToken(SegmentKind.Second, chunk));
                        break;
                    default:
                        tokens.Add(new FormatToken(chunk));
                        break;
                }

                i += run;
            }

            return tokens;
        }

        /// <summary>
        /// Si lo que se ve escrito en el cuadro es una fecha completa y válida (aunque el control todavía no la haya
        /// confirmado), se usa esa: lo que el usuario ve es lo que se consulta.
        /// </summary>
        private bool TryParseTypedText(out DateTime date)
        {
            string text = (Text ?? string.Empty).Trim();
            if (text.Length == 0)
            {
                date = default;
                return false;
            }

            string format = GetEffectiveFormat();
            string shortFormat = format.Replace("dd", "d").Replace("MM", "M");
            return DateTime.TryParseExact(text, new[] { format, shortFormat },
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date);
        }

        private bool TryParseDateString(string raw, out DateTime date)
        {
            string format = GetEffectiveFormat();
            string shortFormat = format.Replace("dd", "d").Replace("MM", "M");
            string[] formats =
            {
                format,
                shortFormat,
                "dd/MM/yyyy",
                "d/M/yyyy",
                "yyyy-MM-dd",
                "yyyy/MM/dd",
                "dd-MM-yyyy",
                "d-M-yyyy"
            };

            return DateTime.TryParseExact(raw, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date)
                || DateTime.TryParse(raw, CultureInfo.CurrentCulture, DateTimeStyles.None, out date);
        }
    }
}
