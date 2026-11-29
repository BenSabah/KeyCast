using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace KeyCast
{
    public partial class MainForm : Form
    {
        private readonly ThemePalette _theme;
        private readonly Font _keyFont = new Font("Segoe UI", 8.75f);
        private readonly List<RoundedButton> _tabButtons = new List<RoundedButton>();
        private readonly List<FlowLayoutPanel> _tabPages = new List<FlowLayoutPanel>();
        private readonly List<RoundedButton> _selectedTokens = new List<RoundedButton>();
        private readonly Dictionary<string, KeyChip> _chipLookup = new Dictionary<string, KeyChip>(StringComparer.Ordinal);
        private RoundedButton _dragChip;
        private Point _dragStartPoint;
        private bool _didDrag;

        private struct KeyChip
        {
            public readonly string Label;
            public readonly string Token;
            public readonly int Width;
            public readonly bool BreakAfter;

            public KeyChip(string label, string token, int width, bool breakAfter = false)
            {
                Label = label;
                Token = token;
                Width = width;
                BreakAfter = breakAfter;
            }
        }

        public MainForm()
        {
            InitializeComponent();
            if (!DesignMode)
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            _theme = ThemePalette.DetectSystemTheme();
            ApplyTheme();
            AddKeyTab("Common", BuildCommonKeys(), 0);
            AddKeyTab("Combos", BuildComboKeys(), 1);
            AddKeyTab("Letters", BuildKeyboardLetters(), 2);
            AddKeyTab("Numbers", BuildRange('0', '9', 48, false), 3);
            AddKeyTab("Symbols", BuildSymbolKeys(), 4);
            AddKeyTab("Function", BuildRange('1', '1', 56, true), 5);
            SelectKeyTab(0);
            flpSequence.HorizontalScroll.Maximum = 0;
            flpSequence.HorizontalScroll.Enabled = false;
            flpSequence.HorizontalScroll.Visible = false;
            flpSequence.AutoScroll = true;
            flpSequence.Padding = new Padding(6, 6, 6, 6);
            flpSequence.Paint += flpSequence_Paint;
            flpSequence.ControlAdded += (s, e) => flpSequence.Invalidate();
            flpSequence.ControlRemoved += (s, e) => flpSequence.Invalidate();
            flpSequence.Scroll += (s, e) => flpSequence.Invalidate();
            flpSequence.Resize += (s, e) => flpSequence.Invalidate();
            flpSequence.DragEnter += flpSequence_DragEnter;
            flpSequence.DragOver += flpSequence_DragOver;
            flpSequence.DragDrop += flpSequence_DragDrop;
            KeyPreview = true;
            KeyDown += MainForm_KeyDown;
            Shown += (s, e) =>
            {
                NativeWin32.ApplyDarkTitleBar(Handle, _theme.IsDark);
                NativeWin32.ApplyDarkScrollbar(flpSequence.Handle, _theme.IsDark);
                foreach (FlowLayoutPanel page in _tabPages)
                {
                    NativeWin32.ApplyDarkScrollbar(page.Handle, _theme.IsDark);
                }
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ClearWindowItems();
                _keyFont.Dispose();
                if (Icon != null)
                {
                    Icon.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshWindows();
            UpdateTargetInputMode();
            UpdateActionStates();
            SetStatus("Ready — click any key to build a sequence.", _theme.MutedText);
        }

        private void ApplyTheme()
        {
            BackColor = _theme.Background;
            ForeColor = _theme.Text;
            rootLayout.BackColor = _theme.Background;
            footerPanel.BackColor = _theme.Background;
            ctaPanel.BackColor = _theme.Background;

            lblTitle.ForeColor = _theme.Text;
            lblSubtitle.ForeColor = _theme.MutedText;
            lblTarget.ForeColor = _theme.MutedText;
            lblPalette.ForeColor = _theme.MutedText;
            lblPalette.BackColor = _theme.Card;
            lblSeq.ForeColor = _theme.MutedText;
            lblSeq.BackColor = _theme.Card;
            rbAuto.ForeColor = _theme.Text;
            rbManual.ForeColor = _theme.Text;

            foreach (RoundedCard card in new[] { targetCard, paletteCard, seqCard })
            {
                card.FillColor = _theme.Card;
                card.BorderColor = _theme.CardBorder;
            }
            foreach (Control container in new Control[] { targetLayout, targetHeader, targetStack, paletteLayout, tabBar, tabHost, seqLayout, actionsRow, leftActions, rightActions })
            {
                container.BackColor = _theme.Card;
            }
            foreach (RoundedCard wrap in new[] { txtTitleWrap, keysWrap, repeatWrap })
            {
                wrap.FillColor = _theme.InputBack;
                wrap.BorderColor = _theme.CardBorder;
            }

            cboWindows.SetTheme(_theme);
            txtTitle.BackColor = _theme.InputBack;
            txtTitle.ForeColor = _theme.Text;
            flpSequence.BackColor = _theme.InputBack;
            numRepeat.BackColor = _theme.InputBack;
            numRepeat.ForeColor = _theme.Text;

            foreach (RoundedButton btn in new[] { btnRefresh, btnLoad, btnSave, btnRepeat, btnDelete, btnClear, btnClose })
            {
                StyleButton(btn, false);
            }
            StyleButton(btnSend, true);
        }

        private void StyleButton(RoundedButton btn, bool accent)
        {
            btn.NormalColor = accent ? _theme.Accent : _theme.Surface;
            btn.HoverColor = accent ? _theme.AccentHover : _theme.SurfaceHover;
            btn.PressColor = accent ? _theme.AccentPress : _theme.SurfacePress;
            btn.BorderColor = accent ? _theme.Accent : _theme.SurfaceBorder;
            btn.ForeColor = accent ? _theme.AccentText : _theme.Text;
            btn.ShowBorder = !accent;
            btn.Invalidate();
        }

        private struct SequenceToken
        {
            public readonly string Label;
            public readonly string Token;
            public readonly int Width;
            public readonly int GroupIndex;

            public SequenceToken(string label, string token, int width, int groupIndex)
            {
                Label = label;
                Token = token;
                Width = width;
                GroupIndex = groupIndex;
            }
        }

        private void StyleGroupButton(RoundedButton btn, int groupIndex, bool active)
        {
            KeyGroupStyle g = _theme.Groups[groupIndex >= 0 && groupIndex < _theme.Groups.Length ? groupIndex : 0];
            btn.NormalColor = active ? g.ActiveFill : g.Normal;
            btn.HoverColor = active ? g.ActiveHover : g.Hover;
            btn.PressColor = active ? g.ActivePress : g.Press;
            btn.BorderColor = active ? g.ActiveFill : g.Border;
            btn.ForeColor = active ? g.ActiveText : g.Text;
            btn.ShowBorder = true;
            btn.Invalidate();
        }

        private static readonly HashSet<string> SymbolTokens = new HashSet<string>(StringComparer.Ordinal)
        {
            ".", ",", ";", ":", "'", "\"", "/", "\\", "-", "_", "=", "?", "!", "@", "#", "$", "&", "*", "|", "`", "<", ">",
            "{+}", "{^}", "{%}", "{~}", "{(}", "{)}", "{{}", "{}}", "{[}", "{]}"
        };

        private int InferGroupIndex(string token)
        {
            if (IsModifierToken(token)) return 1;
            if (SymbolTokens.Contains(token)) return 4;
            if (token.Length == 1)
            {
                char c = token[0];
                if (c >= '0' && c <= '9') return 3;
                if (char.IsLetter(c)) return 2;
            }
            if (token.StartsWith("{F") && token.EndsWith("}")) return 5;
            return 0;
        }

        private void AddKeyTab(string title, KeyChip[] chips, int index)
        {
            RoundedButton tabBtn = new RoundedButton
            {
                Text = title,
                Size = new Size(76, 26),
                Font = _keyFont,
                CornerRadius = 6,
                Margin = new Padding(0, 0, 6, 0)
            };
            tabBtn.Click += (s, e) => SelectKeyTab(index);
            tabBar.Controls.Add(tabBtn);
            _tabButtons.Add(tabBtn);

            FlowLayoutPanel grid = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = _theme.Card,
                Padding = new Padding(0),
                Visible = false
            };
            grid.HorizontalScroll.Maximum = 0;
            grid.HorizontalScroll.Enabled = false;
            grid.HorizontalScroll.Visible = false;
            grid.HandleCreated += (s, e) => NativeWin32.ApplyDarkScrollbar(grid.Handle, _theme.IsDark);

            List<Panel> separators = new List<Panel>();
            foreach (KeyChip chip in chips)
            {
                if (!_chipLookup.ContainsKey(chip.Token))
                {
                    _chipLookup[chip.Token] = chip;
                }
                RoundedButton btn = new RoundedButton
                {
                    Text = chip.Label,
                    Size = new Size(chip.Width, 30),
                    Font = _keyFont,
                    CornerRadius = 6,
                    Margin = new Padding(0, 0, 6, 6)
                };
                StyleGroupButton(btn, index, false);
                KeyChip captured = chip;
                btn.Click += (s, e) => AppendKey(captured, index);
                grid.Controls.Add(btn);
                if (chip.BreakAfter)
                {
                    grid.SetFlowBreak(btn, true);
                    Panel sep = new Panel
                    {
                        Height = 1,
                        Width = 500,
                        BackColor = _theme.CardBorder,
                        Margin = new Padding(0, 2, 0, 8)
                    };
                    grid.Controls.Add(sep);
                    grid.SetFlowBreak(sep, true);
                    separators.Add(sep);
                }
            }

            if (separators.Count > 0)
            {
                grid.SizeChanged += (s, e) =>
                {
                    int w = Math.Max(80, grid.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8);
                    foreach (Panel sep in separators)
                    {
                        sep.Width = w;
                    }
                };
            }

            tabHost.Controls.Add(grid);
            _tabPages.Add(grid);
        }

        private void SelectKeyTab(int activeIndex)
        {
            for (int i = 0; i < _tabButtons.Count; i++)
            {
                bool active = i == activeIndex;
                StyleGroupButton(_tabButtons[i], i, active);
                _tabPages[i].Visible = active;
            }
        }

        private static KeyChip[] BuildCommonKeys()
        {
            return new[]
            {
                new KeyChip("Enter", "{ENTER}", 62),
                new KeyChip("Space", "{SPACE}", 62),
                new KeyChip("Tab", "{TAB}", 52),
                new KeyChip("Esc", "{ESC}", 50),
                new KeyChip("Backspace", "{BS}", 78),
                new KeyChip("Delete", "{DEL}", 60),
                new KeyChip("Insert", "{INSERT}", 58),
                new KeyChip("Home", "{HOME}", 58),
                new KeyChip("End", "{END}", 50),
                new KeyChip("PgUp", "{PGUP}", 56),
                new KeyChip("PgDn", "{PGDN}", 56),
                new KeyChip("↑ Up", "{UP}", 56),
                new KeyChip("↓ Down", "{DOWN}", 66),
                new KeyChip("← Left", "{LEFT}", 62),
                new KeyChip("→ Right", "{RIGHT}", 66),
                new KeyChip("Num +", "{ADD}", 60),
                new KeyChip("Num -", "{SUBTRACT}", 60),
                new KeyChip("Num ×", "{MULTIPLY}", 60),
                new KeyChip("Num ÷", "{DIVIDE}", 60),
                new KeyChip("CapsLock", "{CAPSLOCK}", 74),
                new KeyChip("NumLock", "{NUMLOCK}", 72),
                new KeyChip("ScrollLock", "{SCROLLLOCK}", 78),
                new KeyChip("Break", "{BREAK}", 58),
                new KeyChip("PrtSc", "{PRTSC}", 56),
                new KeyChip("Help", "{HELP}", 54)
            };
        }

        private static KeyChip[] BuildComboKeys()
        {
            return new[]
            {
                new KeyChip("Ctrl (^)", "^", 66),
                new KeyChip("Alt (%)", "%", 64),
                new KeyChip("Shift (+)", "+", 70)
            };
        }

        private static KeyChip[] BuildSymbolKeys()
        {
            return new[]
            {
                new KeyChip(".", ".", 40),
                new KeyChip(",", ",", 40),
                new KeyChip(";", ";", 40),
                new KeyChip(":", ":", 40),
                new KeyChip("'", "'", 40),
                new KeyChip("\"", "\"", 40),
                new KeyChip("/", "/", 40),
                new KeyChip("\\", "\\", 40),
                new KeyChip("-", "-", 40),
                new KeyChip("_", "_", 40),
                new KeyChip("=", "=", 40),
                new KeyChip("?", "?", 40),
                new KeyChip("!", "!", 40),
                new KeyChip("@", "@", 42),
                new KeyChip("#", "#", 40),
                new KeyChip("$", "$", 40),
                new KeyChip("&", "&", 40),
                new KeyChip("*", "*", 40),
                new KeyChip("|", "|", 40),
                new KeyChip("`", "`", 40),
                new KeyChip("<", "<", 40),
                new KeyChip(">", ">", 40),
                new KeyChip("+", "{+}", 42),
                new KeyChip("^", "{^}", 42),
                new KeyChip("%", "{%}", 42),
                new KeyChip("~", "{~}", 42),
                new KeyChip("(", "{(}", 42),
                new KeyChip(")", "{)}", 42),
                new KeyChip("{", "{{}", 42),
                new KeyChip("}", "{}}", 42),
                new KeyChip("[", "{[}", 42),
                new KeyChip("]", "{]}", 42)
            };
        }

        private static KeyChip[] BuildKeyboardLetters()
        {
            List<List<string>> groups = NativeWin32.GetInstalledKeyboardLetterGroups();
            List<KeyChip> chips = new List<KeyChip>();
            for (int g = 0; g < groups.Count; g++)
            {
                List<string> group = groups[g];
                for (int i = 0; i < group.Count; i++)
                {
                    bool isLastInGroup = (i == group.Count - 1) && (g < groups.Count - 1);
                    chips.Add(new KeyChip(group[i], group[i], 42, isLastInGroup));
                }
            }
            return chips.ToArray();
        }

        private static KeyChip[] BuildRange(char start, char end, int width, bool functionKeys)
        {
            if (functionKeys)
            {
                KeyChip[] fKeys = new KeyChip[16];
                for (int i = 0; i < 16; i++)
                {
                    string label = "F" + (i + 1);
                    fKeys[i] = new KeyChip(label, "{" + label + "}", width);
                }
                return fKeys;
            }

            KeyChip[] chips = new KeyChip[end - start + 1];
            for (int i = 0; i < chips.Length; i++)
            {
                string s = ((char)(start + i)).ToString();
                chips[i] = new KeyChip(s, s, width);
            }
            return chips;
        }

        private void ClearWindowItems()
        {
            foreach (object item in cboWindows.Items)
            {
                WindowEntry entry = item as WindowEntry;
                if (entry != null)
                {
                    entry.Dispose();
                }
            }
            cboWindows.Items.Clear();
        }

        private void RefreshWindows()
        {
            string previous = cboWindows.Text;
            cboWindows.BeginUpdate();
            ClearWindowItems();
            foreach (WindowEntry entry in NativeWin32.GetVisibleWindows(Handle))
            {
                cboWindows.Items.Add(entry);
            }
            cboWindows.EndUpdate();

            int existing = cboWindows.FindStringExact(previous);
            if (existing >= 0)
            {
                cboWindows.SelectedIndex = existing;
            }
            else if (cboWindows.Items.Count > 0)
            {
                cboWindows.SelectedIndex = 0;
            }
        }

        private void UpdateTargetInputMode()
        {
            bool isAuto = rbAuto.Checked;
            cboWindows.Visible = isAuto;
            txtTitleWrap.Visible = !isAuto;
            btnRefresh.Enabled = isAuto;
            if (!isAuto && string.IsNullOrEmpty(txtTitle.Text))
            {
                txtTitle.Text = cboWindows.Text;
            }
        }

        private string GetTargetTitle()
        {
            return (rbAuto.Checked ? cboWindows.Text : txtTitle.Text).Trim();
        }

        private RoundedButton CreateSequenceChip(string label, string token, int width, int groupIndex)
        {
            RoundedButton chip = new RoundedButton
            {
                Text = label,
                Tag = new SequenceToken(label, token, width, groupIndex),
                Size = new Size(width, 30),
                Font = _keyFont,
                CornerRadius = 6,
                Margin = new Padding(0, 0, 6, 6),
                AllowDrop = true
            };
            StyleGroupButton(chip, groupIndex, false);
            chip.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    _dragChip = chip;
                    _dragStartPoint = e.Location;
                    _didDrag = false;
                }
            };
            chip.MouseMove += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && _dragChip == chip)
                {
                    Size dragSize = SystemInformation.DragSize;
                    if (Math.Abs(e.X - _dragStartPoint.X) > dragSize.Width / 2 ||
                        Math.Abs(e.Y - _dragStartPoint.Y) > dragSize.Height / 2)
                    {
                        _didDrag = true;
                        chip.DoDragDrop(chip, DragDropEffects.Move);
                        _dragChip = null;
                    }
                }
            };
            chip.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && _dragChip == chip && !_didDrag)
                {
                    ToggleTokenSelection(chip);
                }
                _dragChip = null;
            };
            chip.DragEnter += flpSequence_DragEnter;
            chip.DragOver += flpSequence_DragOver;
            chip.DragDrop += flpSequence_DragDrop;
            return chip;
        }

        private void flpSequence_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(typeof(RoundedButton)) ? DragDropEffects.Move : DragDropEffects.None;
        }

        private void flpSequence_DragOver(object sender, DragEventArgs e)
        {
            RoundedButton dragged = e.Data.GetData(typeof(RoundedButton)) as RoundedButton;
            if (dragged == null || !flpSequence.Controls.Contains(dragged))
            {
                e.Effect = DragDropEffects.None;
                return;
            }

            e.Effect = DragDropEffects.Move;
            List<RoundedButton> unit = GetUnitForChip(dragged);
            Point clientPt = flpSequence.PointToClient(new Point(e.X, e.Y));
            Control target = flpSequence.GetChildAtPoint(clientPt);

            int insertIndex = -1;
            if (target != null && !unit.Contains(target as RoundedButton))
            {
                insertIndex = flpSequence.Controls.GetChildIndex(target);
            }
            else if (target == null && flpSequence.Controls.Count > unit.Count)
            {
                Control last = flpSequence.Controls[flpSequence.Controls.Count - 1];
                if (clientPt.Y > last.Bottom || (clientPt.Y >= last.Top && clientPt.X > last.Right))
                {
                    insertIndex = flpSequence.Controls.Count - 1;
                }
            }

            if (insertIndex < 0) return;

            int unitStart = flpSequence.Controls.GetChildIndex(unit[0]);
            if (insertIndex == unitStart) return;

            flpSequence.SuspendLayout();
            if (insertIndex < unitStart)
            {
                for (int i = 0; i < unit.Count; i++)
                {
                    flpSequence.Controls.SetChildIndex(unit[i], insertIndex + i);
                }
            }
            else
            {
                for (int i = 0; i < unit.Count; i++)
                {
                    flpSequence.Controls.SetChildIndex(unit[i], insertIndex);
                }
            }
            flpSequence.ResumeLayout();
            flpSequence.Invalidate();
        }

        private void flpSequence_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(typeof(RoundedButton)) is RoundedButton)
            {
                SetStatus("Reordered sequence.", _theme.MutedText);
            }
        }

        private static bool IsModifierToken(string token)
        {
            return token == "^" || token == "%" || token == "+";
        }

        private List<List<RoundedButton>> GetComboGroups()
        {
            List<List<RoundedButton>> groups = new List<List<RoundedButton>>();
            int i = 0;
            int count = flpSequence.Controls.Count;
            while (i < count)
            {
                RoundedButton chip = flpSequence.Controls[i] as RoundedButton;
                if (chip == null) { i++; continue; }

                string token = ((SequenceToken)chip.Tag).Token;
                if (!IsModifierToken(token)) { i++; continue; }

                int start = i;
                while (i < count)
                {
                    RoundedButton cur = flpSequence.Controls[i] as RoundedButton;
                    if (cur == null || !IsModifierToken(((SequenceToken)cur.Tag).Token)) break;
                    i++;
                }

                // Only form a combo group if followed by a non-modifier target chip
                if (i < count && flpSequence.Controls[i] is RoundedButton)
                {
                    List<RoundedButton> group = new List<RoundedButton>(i - start + 1);
                    for (int k = start; k <= i; k++)
                    {
                        group.Add((RoundedButton)flpSequence.Controls[k]);
                    }
                    groups.Add(group);
                    i++;
                }
            }
            return groups;
        }

        private List<RoundedButton> GetUnitForChip(RoundedButton chip)
        {
            foreach (List<RoundedButton> group in GetComboGroups())
            {
                if (group.Contains(chip)) return group;
            }
            return new List<RoundedButton> { chip };
        }

        private void ToggleTokenSelection(RoundedButton chip)
        {
            List<RoundedButton> unit = GetUnitForChip(chip);
            bool select = !_selectedTokens.Contains(chip);
            foreach (RoundedButton c in unit)
            {
                SequenceToken data = (SequenceToken)c.Tag;
                if (select)
                {
                    if (!_selectedTokens.Contains(c)) _selectedTokens.Add(c);
                    StyleGroupButton(c, data.GroupIndex, true);
                }
                else
                {
                    _selectedTokens.Remove(c);
                    StyleGroupButton(c, data.GroupIndex, false);
                }
            }
            flpSequence.Invalidate();
            UpdateActionStates();
        }

        private void flpSequence_Paint(object sender, PaintEventArgs e)
        {
            List<List<RoundedButton>> groups = GetComboGroups();
            if (groups.Count == 0) return;

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            const int pad = 3;
            const int radius = 6;
            const int d = radius * 2;

            foreach (List<RoundedButton> group in groups)
            {
                bool anySelected = false;
                foreach (RoundedButton c in group)
                {
                    if (_selectedTokens.Contains(c)) { anySelected = true; break; }
                }

                // Split group into per-line horizontal segments
                List<Rectangle> segments = new List<Rectangle>();
                int rowTop = group[0].Top;
                Rectangle current = group[0].Bounds;
                for (int i = 1; i < group.Count; i++)
                {
                    Rectangle b = group[i].Bounds;
                    if (Math.Abs(b.Top - rowTop) <= 8)
                    {
                        current = Rectangle.Union(current, b);
                    }
                    else
                    {
                        segments.Add(current);
                        rowTop = b.Top;
                        current = b;
                    }
                }
                segments.Add(current);

                Color baseTone = _theme.Text;
                Color borderColor = Color.FromArgb(anySelected ? 255 : 190, baseTone);
                Color fillColor = Color.FromArgb(anySelected ? 40 : 18, baseTone);

                using (SolidBrush fillBrush = new SolidBrush(fillColor))
                using (Pen pen = new Pen(borderColor, anySelected ? 1.75f : 1.25f))
                {
                    for (int s = 0; s < segments.Count; s++)
                    {
                        Rectangle r = Rectangle.Inflate(segments[s], pad, pad);
                        bool openLeft = s > 0;
                        bool openRight = s < segments.Count - 1;

                        using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
                        {
                            if (!openLeft && !openRight)
                            {
                                path.AddArc(r.X, r.Y, d, d, 180, 90);
                                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                                path.CloseFigure();
                                e.Graphics.FillPath(fillBrush, path);
                                e.Graphics.DrawPath(pen, path);
                            }
                            else
                            {
                                // Fill softly across the segment, draw open-ended border to show continuation
                                e.Graphics.FillRectangle(fillBrush, r);
                                if (!openLeft)
                                {
                                    // Top edge -> open right, left rounded corners -> bottom edge
                                    path.AddLine(r.Right, r.Bottom, r.X + radius, r.Bottom);
                                    path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                                    path.AddArc(r.X, r.Y, d, d, 180, 90);
                                    path.AddLine(r.X + radius, r.Y, r.Right, r.Y);
                                    e.Graphics.DrawPath(pen, path);
                                }
                                else if (!openRight)
                                {
                                    // Open left, right rounded corners
                                    path.AddLine(r.X, r.Y, r.Right - radius, r.Y);
                                    path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                                    path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                                    path.AddLine(r.Right - radius, r.Bottom, r.X, r.Bottom);
                                    e.Graphics.DrawPath(pen, path);
                                }
                                else
                                {
                                    // Middle wrapped row: open on both sides
                                    e.Graphics.DrawLine(pen, r.X, r.Y, r.Right, r.Y);
                                    e.Graphics.DrawLine(pen, r.X, r.Bottom, r.Right, r.Bottom);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void AppendKey(KeyChip chip, int groupIndex)
        {
            flpSequence.Controls.Add(CreateSequenceChip(chip.Label, chip.Token, chip.Width, groupIndex));
            UpdateActionStates();
            SetStatus("Added " + chip.Label, _theme.MutedText);
        }

        private void DeleteSelectedKeys()
        {
            if (_selectedTokens.Count == 0)
            {
                return;
            }

            int removed = _selectedTokens.Count;
            flpSequence.SuspendLayout();
            foreach (RoundedButton chip in _selectedTokens)
            {
                flpSequence.Controls.Remove(chip);
                chip.Dispose();
            }
            _selectedTokens.Clear();
            flpSequence.ResumeLayout();
            UpdateActionStates();
            SetStatus("Removed " + removed + " key(s).", _theme.MutedText);
        }

        private void ClearSequence()
        {
            _selectedTokens.Clear();
            flpSequence.SuspendLayout();
            while (flpSequence.Controls.Count > 0)
            {
                Control c = flpSequence.Controls[0];
                flpSequence.Controls.RemoveAt(0);
                c.Dispose();
            }
            flpSequence.ResumeLayout();
            UpdateActionStates();
        }

        private void UpdateActionStates()
        {
            bool hasItems = flpSequence.Controls.Count > 0;
            bool hasSelection = _selectedTokens.Count > 0;
            btnSave.Enabled = hasItems;
            btnClear.Enabled = hasItems;
            btnDelete.Enabled = hasSelection;
            btnRepeat.Enabled = hasSelection;
        }

        private string BuildKeyString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (Control c in flpSequence.Controls)
            {
                string key = c.Tag is SequenceToken ? ((SequenceToken)c.Tag).Token : c.Text;
                sb.Append(key == "{SPACE}" ? " " : key);
            }
            return sb.ToString();
        }

        private void SetStatus(string message, Color color)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = color;
        }

        private void rbMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTargetInputMode();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshWindows();
            SetStatus("Refreshed — " + cboWindows.Items.Count + " visible windows found.", _theme.MutedText);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteSelectedKeys();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearSequence();
            SetStatus("Cleared sequence.", _theme.MutedText);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && !txtTitle.Focused && !numRepeat.Focused && _selectedTokens.Count > 0)
            {
                DeleteSelectedKeys();
                e.Handled = true;
            }
        }

        private void btnRepeat_Click(object sender, EventArgs e)
        {
            if (_selectedTokens.Count == 0)
            {
                SetStatus("Click one or more keys in the sequence to repeat.", _theme.StatusWarn);
                return;
            }

            // Preserve left-to-right reading order
            List<SequenceToken> snapshot = new List<SequenceToken>(_selectedTokens.Count);
            foreach (Control c in flpSequence.Controls)
            {
                RoundedButton chip = c as RoundedButton;
                if (chip != null && _selectedTokens.Contains(chip))
                {
                    snapshot.Add((SequenceToken)chip.Tag);
                }
            }

            int count = (int)numRepeat.Value;
            flpSequence.SuspendLayout();
            for (int i = 0; i < count; i++)
            {
                foreach (SequenceToken item in snapshot)
                {
                    flpSequence.Controls.Add(CreateSequenceChip(item.Label, item.Token, item.Width, item.GroupIndex));
                }
            }
            flpSequence.ResumeLayout();
            flpSequence.Invalidate();
            SetStatus("Repeated " + snapshot.Count + " key(s) ×" + count + ".", _theme.MutedText);
        }

        private void btnSendKeys_Click(object sender, EventArgs e)
        {
            string targetTitle = GetTargetTitle();
            if (targetTitle.Length == 0)
            {
                SetStatus("Select or enter a target window title.", _theme.StatusWarn);
                return;
            }

            string keys = BuildKeyString();
            if (keys.Length == 0)
            {
                SetStatus("Add at least one key to send.", _theme.StatusWarn);
                return;
            }

            IntPtr handle = NativeWin32.FindWindowByTitle(targetTitle);
            if (handle == IntPtr.Zero)
            {
                SetStatus("Window not found: " + targetTitle, _theme.StatusWarn);
                return;
            }

            try
            {
                NativeWin32.ActivateWindow(handle);
                bool focused = false;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    Thread.Sleep(25);
                    if (NativeWin32.IsForegroundWindow(handle))
                    {
                        focused = true;
                        break;
                    }
                }

                if (!focused)
                {
                    SetStatus("Could not focus window (may be elevated): " + targetTitle, _theme.StatusWarn);
                    return;
                }

                System.Windows.Forms.SendKeys.SendWait(keys);
                SetStatus("Sent " + flpSequence.Controls.Count + " key(s) to " + targetTitle + ".", _theme.StatusSuccess);
            }
            catch (Exception ex)
            {
                SetStatus("Failed: " + ex.Message, _theme.StatusWarn);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (openFileDlg.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                string raw = File.ReadAllText(openFileDlg.FileName);
                bool isLineFormat = raw.StartsWith("#keycast", StringComparison.Ordinal);
                string[] parts;
                if (isLineFormat)
                {
                    string[] lines = raw.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                    List<string> list = new List<string>(lines.Length);
                    for (int i = 1; i < lines.Length; i++)
                    {
                        if (lines[i].Length > 0) list.Add(lines[i]);
                    }
                    parts = list.ToArray();
                }
                else
                {
                    parts = raw.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                }

                flpSequence.SuspendLayout();
                ClearSequence();
                foreach (string part in parts)
                {
                    string key = isLineFormat ? part : part.Trim();
                    if (key.Length > 0)
                    {
                        KeyChip meta;
                        if (_chipLookup.TryGetValue(key, out meta))
                        {
                            flpSequence.Controls.Add(CreateSequenceChip(meta.Label, meta.Token, meta.Width, InferGroupIndex(key)));
                        }
                        else
                        {
                            int w = Math.Max(42, TextRenderer.MeasureText(key, _keyFont).Width + 16);
                            flpSequence.Controls.Add(CreateSequenceChip(key, key, w, InferGroupIndex(key)));
                        }
                    }
                }
                flpSequence.ResumeLayout();
                flpSequence.Invalidate();
                UpdateActionStates();
                SetStatus("Loaded " + flpSequence.Controls.Count + " key(s) from " + Path.GetFileName(openFileDlg.FileName) + ".", _theme.StatusSuccess);
            }
            catch (Exception ex)
            {
                SetStatus("Load failed: " + ex.Message, _theme.StatusWarn);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (saveFileDlg.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                List<string> keys = new List<string>(flpSequence.Controls.Count);
                foreach (Control c in flpSequence.Controls)
                {
                    keys.Add(c.Tag is SequenceToken ? ((SequenceToken)c.Tag).Token : c.Text);
                }

                File.WriteAllText(saveFileDlg.FileName, "#keycast\n" + string.Join("\n", keys));
                SetStatus("Saved " + keys.Count + " key(s) to " + Path.GetFileName(saveFileDlg.FileName) + ".", _theme.StatusSuccess);
            }
            catch (Exception ex)
            {
                SetStatus("Save failed: " + ex.Message, _theme.StatusWarn);
            }
        }
    }
}
