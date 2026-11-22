using System.Globalization;
using System.Text.RegularExpressions;

namespace FitZoneGym
{
    /// <summary>
    /// Input validation for forms. Create one per form, register each field, then call Validate() in the Save/OK handler.
    ///  - typing a character that is not allowed (for example a letter in a phone number) is blocked and a warning balloon appears;
    ///  - pasted text is cleaned the same way;
    ///  - a red icon appears next to a field that is empty or has a wrong format;
    ///  - Validate() checks everything again, focuses the first bad field and shows why.
    /// The services still validate on their own, so the rules are enforced even if a form forgets to call the guard.
    /// </summary>
    public sealed class InputGuard
    {
        private static readonly ToolTip Tip = new ToolTip
        {
            IsBalloon = true,
            ToolTipIcon = ToolTipIcon.Warning,
            ToolTipTitle = "Invalid input",
            ShowAlways = true,
            AutoPopDelay = 5000,
        };

        private sealed class Field { public Control Control; public Func<string> Check; }

        private readonly ErrorProvider _err;
        private readonly List<Field> _fields = new List<Field>();
        private bool _busy;

        public InputGuard(ContainerControl owner)
        {
            _err = new ErrorProvider { ContainerControl = owner, BlinkStyle = ErrorBlinkStyle.NeverBlink };
        }

        /// <summary>Shows the warning balloon under a control.</summary>
        public static void Warn(Control c, string message)
        {
            if (c == null || c.IsDisposed || !c.IsHandleCreated) return;
            System.Media.SystemSounds.Beep.Play();
            Tip.Show(message, c, 0, c.Height + 2, 3500);
        }

        // ---- character rules ------------------------------------------------------------------
        private static bool PhoneChar(char c) { return char.IsDigit(c) && c < 128 || c == '+' || c == '-' || c == ' ' || c == '(' || c == ')'; }
        private static bool NameChar(char c) { return char.IsLetter(c) || c == ' ' || c == '.' || c == '\'' || c == '-'; }
        private static bool UserChar(char c) { return c < 128 && (char.IsLetterOrDigit(c) || c == '_' || c == '.'); }
        private static bool RefChar(char c) { return c < 128 && (char.IsLetterOrDigit(c) || c == '-' || c == '_' || c == '/' || c == '#' || c == ' '); }
        private static bool NoSpace(char c) { return !char.IsWhiteSpace(c) && !char.IsControl(c); }
        private static bool AnyText(char c) { return !char.IsControl(c) || c == '\r' || c == '\n' || c == '\t'; }

        // ---- text boxes -----------------------------------------------------------------------
        /// <summary>Phone number: digits, spaces, + - ( ) only; 7 to 15 digits.</summary>
        public InputGuard Phone(TextBox tb, string label, bool required)
        {
            return AddText(tb, label, PhoneChar, label + " accepts numbers only (0-9, + - ( ) and spaces). Letters are not allowed.", 20, required, s =>
            {
                int digits = s.Count(char.IsDigit);
                if (digits < 7 || digits > 15) return label + " must contain 7 to 15 digits.";
                if (s.LastIndexOf('+') > 0) return "The + sign can only be at the start of the " + label.ToLowerInvariant() + ".";
                return null;
            });
        }

        /// <summary>Person name: letters, spaces, . ' - only.</summary>
        public InputGuard PersonName(TextBox tb, string label, bool required, int max = 100)
        {
            return AddText(tb, label, NameChar, label + " accepts letters only (spaces, . ' - are also allowed). Numbers and symbols are not allowed.", max, required, s =>
                s.Any(char.IsLetter) ? null : label + " must contain letters.");
        }

        public InputGuard Email(TextBox tb, string label, bool required)
        {
            return AddText(tb, label, NoSpace, label + " cannot contain spaces.", 100, required, s =>
                Regex.IsMatch(s, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ? null : "Enter a valid " + label.ToLowerInvariant() + " (example: name@email.com).");
        }

        /// <summary>Username: 3-30 characters, letters, digits, _ or .</summary>
        public InputGuard Username(TextBox tb, string label, bool required)
        {
            return AddText(tb, label, UserChar, label + " accepts letters, numbers, _ and . only (no spaces or symbols).", 30, required, s =>
                s.Length < 3 ? label + " must be at least 3 characters." : null);
        }

        /// <summary>Password. strict = the new-password rules (8+ characters, letters and numbers). Otherwise only "no spaces".</summary>
        public InputGuard Password(TextBox tb, string label, bool required, bool strict)
        {
            return AddText(tb, label, NoSpace, label + " cannot contain spaces.", 64, required, s =>
            {
                if (!strict) return null;
                if (s.Length < 8) return label + " must be at least 8 characters long.";
                if (!s.Any(char.IsLetter) || !s.Any(char.IsDigit)) return label + " must contain both letters and numbers.";
                return null;
            }, false);
        }

        /// <summary>Reference / receipt number: letters, digits, - _ / # and spaces.</summary>
        public InputGuard Reference(TextBox tb, string label, bool required)
        {
            return AddText(tb, label, RefChar, label + " accepts letters, numbers, - _ / # only. Other symbols are not allowed.", 50, required, null);
        }

        /// <summary>Free text (address, notes, description): any characters, but limited length.</summary>
        public InputGuard Text(TextBox tb, string label, bool required, int max)
        {
            return AddText(tb, label, AnyText, null, max, required, null);
        }

        private InputGuard AddText(TextBox tb, string label, Func<char, bool> ok, string badCharMsg, int max, bool required, Func<string, string> format, bool trim = true)
        {
            if (Ui.IsDesignTime) return this;
            tb.MaxLength = max;

            tb.KeyPress += (s, e) =>
            {
                if (char.IsControl(e.KeyChar) && e.KeyChar != '\r' && e.KeyChar != '\n' && e.KeyChar != '\t') return;   // backspace, Ctrl+C ...
                if (!ok(e.KeyChar)) { e.Handled = true; if (badCharMsg != null) Warn(tb, badCharMsg); return; }
                if (tb.TextLength >= max && tb.SelectionLength == 0) { e.Handled = true; Warn(tb, label + " is limited to " + max + " characters."); }
            };

            tb.TextChanged += (s, e) =>
            {
                if (_busy) return;
                string t = tb.Text;
                string clean = badCharMsg == null ? t : new string(t.Where(ok).ToArray());
                if (badCharMsg != null && clean != t)       // pasted text with bad characters
                {
                    _busy = true;
                    int caret = Math.Max(0, tb.SelectionStart - (t.Length - clean.Length));
                    tb.Text = clean;
                    tb.SelectionStart = Math.Min(caret, clean.Length);
                    _busy = false;
                    Warn(tb, badCharMsg);
                }
                if (_err.GetError(tb).Length > 0) _err.SetError(tb, Evaluate(tb, label, required, format, trim) ?? "");
            };

            tb.Validating += (s, e) => _err.SetError(tb, Evaluate(tb, label, required, format, trim) ?? "");

            _fields.Add(new Field { Control = tb, Check = () => Evaluate(tb, label, required, format, trim) });
            return this;
        }

        private static string Evaluate(TextBox tb, string label, bool required, Func<string, string> format, bool trim)
        {
            string s = trim ? tb.Text.Trim() : tb.Text;
            if (s.Length == 0) return required ? label + " is required." : null;
            return format == null ? null : format(s);
        }

        /// <summary>Makes a text box required only while 'when' returns true (for example: reference number for non-cash payments).</summary>
        public InputGuard RequiredWhen(TextBox tb, string label, Func<bool> when)
        {
            if (Ui.IsDesignTime) return this;
            _fields.Add(new Field { Control = tb, Check = () => when() && tb.Text.Trim().Length == 0 ? label + " is required for this payment method." : null });
            return this;
        }

        // ---- numbers --------------------------------------------------------------------------
        /// <summary>NumericUpDown: only digits (and the decimal point when it has decimals); the typed value must be inside its Minimum..Maximum.</summary>
        public InputGuard Number(NumericUpDown nud, string label)
        {
            if (Ui.IsDesignTime) return this;
            nud.KeyPress += (s, e) =>
            {
                char c = e.KeyChar;
                if (char.IsControl(c) || char.IsDigit(c) && c < 128) return;
                string dec = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
                string grp = CultureInfo.CurrentCulture.NumberFormat.NumberGroupSeparator;
                if (nud.DecimalPlaces > 0 && c.ToString() == dec && !nud.Text.Contains(dec)) return;
                if (nud.ThousandsSeparator && c.ToString() == grp) return;
                if (nud.Minimum < 0 && c == '-' && !nud.Text.Contains("-")) return;
                e.Handled = true;
                Warn(nud, label + " accepts numbers only" + (nud.DecimalPlaces > 0 ? " (use " + dec + " for decimals)." : " (whole numbers)."));
            };
            nud.Validating += (s, e) => _err.SetError(nud, CheckNumber(nud, label) ?? "");
            _fields.Add(new Field { Control = nud, Check = () => CheckNumber(nud, label) });
            return this;
        }

        private static string CheckNumber(NumericUpDown nud, string label)
        {
            string t = nud.Text.Trim();
            if (t.Length == 0) return label + " is required.";
            decimal v;
            if (!decimal.TryParse(t, NumberStyles.Number, CultureInfo.CurrentCulture, out v)) return label + " must be a number.";
            if (v < nud.Minimum || v > nud.Maximum)
                return label + " must be between " + nud.Minimum.ToString("N" + nud.DecimalPlaces) + " and " + nud.Maximum.ToString("N" + nud.DecimalPlaces) + ".";
            return null;
        }

        // ---- dropdowns and dates --------------------------------------------------------------
        public InputGuard Required(ComboBox cbo, string label)
        {
            if (Ui.IsDesignTime) return this;
            cbo.SelectedIndexChanged += (s, e) => { if (cbo.SelectedIndex >= 0) _err.SetError(cbo, ""); };
            _fields.Add(new Field { Control = cbo, Check = () => cbo.SelectedIndex < 0 && string.IsNullOrWhiteSpace(cbo.Text) ? "Select a " + label.ToLowerInvariant() + "." : null });
            return this;
        }

        /// <summary>Date must be inside min..max (either can be null). The functions run at validation time so "today" is always current.</summary>
        public InputGuard Date(DateTimePicker dtp, string label, Func<DateTime?> min, Func<DateTime?> max, string tooEarly = null, string tooLate = null)
        {
            if (Ui.IsDesignTime) return this;
            Func<string> check = () =>
            {
                DateTime d = dtp.Value.Date;
                DateTime? lo = min == null ? null : min(), hi = max == null ? null : max();
                if (lo.HasValue && d < lo.Value.Date) return tooEarly ?? label + " cannot be before " + lo.Value.ToString("MMM d, yyyy", CultureInfo.InvariantCulture) + ".";
                if (hi.HasValue && d > hi.Value.Date) return tooLate ?? label + " cannot be after " + hi.Value.ToString("MMM d, yyyy", CultureInfo.InvariantCulture) + ".";
                return null;
            };
            dtp.ValueChanged += (s, e) => { if (_err.GetError(dtp).Length > 0) _err.SetError(dtp, check() ?? ""); };
            dtp.Validating += (s, e) => _err.SetError(dtp, check() ?? "");
            _fields.Add(new Field { Control = dtp, Check = check });
            return this;
        }

        public InputGuard NotInFuture(DateTimePicker dtp, string label) { return Date(dtp, label, null, () => DateTime.Today, null, label + " cannot be in the future."); }
        public InputGuard NotInPast(DateTimePicker dtp, string label) { return Date(dtp, label, () => DateTime.Today, null, label + " cannot be in the past.", null); }

        // ---- run all checks -------------------------------------------------------------------
        /// <summary>Checks every registered field that is visible and enabled. Shows the first problem and returns false.</summary>
        public bool Validate()
        {
            Control first = null; string firstMsg = null;
            foreach (var f in _fields)
            {
                if (!f.Control.Visible || !f.Control.Enabled) { _err.SetError(f.Control, ""); continue; }
                string m = f.Check();
                _err.SetError(f.Control, m ?? "");
                if (m != null && first == null) { first = f.Control; firstMsg = m; }
            }
            if (first == null) return true;
            first.Focus();
            Warn(first, firstMsg);
            return false;
        }

        /// <summary>Removes the red icons (use after the form is reset).</summary>
        public void Clear() { foreach (var f in _fields) _err.SetError(f.Control, ""); }
    }
}
