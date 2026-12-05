using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Forms;
using Microsoft.Win32;

class Config {
    public bool Enabled = true;
    public bool DockWave = true;
    public bool ShowBorder = true;
    public bool ShowGlow = true;
    public bool ShowReflection = true;
    public float ZoomScale = 1.38f;
    public int AnimSpeed = 14;
    public int GlowAlpha = 145;
    public int CornerRadius = 10;
    public Color GlowColor = Color.FromArgb(165, 215, 255);

    static string IniPath {
        get {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TaskbarHoverZoom");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "settings.ini");
        }
    }

    public void Save() {
        try {
            File.WriteAllLines(IniPath, new[] {
                "Enabled=" + Enabled,
                "DockWave=" + DockWave,
                "ShowBorder=" + ShowBorder,
                "ShowGlow=" + ShowGlow,
                "ShowReflection=" + ShowReflection,
                "ZoomScale=" + ZoomScale.ToString(System.Globalization.CultureInfo.InvariantCulture),
                "AnimSpeed=" + AnimSpeed,
                "GlowAlpha=" + GlowAlpha,
                "CornerRadius=" + CornerRadius,
                "GlowColor=" + GlowColor.ToArgb()
            });
        } catch { }
    }

    public void Load() {
        try {
            if (!File.Exists(IniPath)) return;
            foreach (var line in File.ReadAllLines(IniPath)) {
                var kv = line.Split('=');
                if (kv.Length != 2) continue;
                string k = kv[0].Trim(), v = kv[1].Trim();
                if (k == "Enabled") bool.TryParse(v, out Enabled);
                else if (k == "DockWave") bool.TryParse(v, out DockWave);
                else if (k == "ShowBorder") bool.TryParse(v, out ShowBorder);
                else if (k == "ShowGlow") bool.TryParse(v, out ShowGlow);
                else if (k == "ShowReflection") bool.TryParse(v, out ShowReflection);
                else if (k == "ZoomScale") float.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out ZoomScale);
                else if (k == "AnimSpeed") int.TryParse(v, out AnimSpeed);
                else if (k == "GlowAlpha") int.TryParse(v, out GlowAlpha);
                else if (k == "CornerRadius") int.TryParse(v, out CornerRadius);
                else if (k == "GlowColor") { int argb; if (int.TryParse(v, out argb)) GlowColor = Color.FromArgb(argb); }
            }
        } catch { }
    }
}

class SettingsForm : Form {
    Config _cfg;
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    public SettingsForm(Config cfg) {
        _cfg = cfg;
        Text = "TaskbarHoverZoom Settings";
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new System.Drawing.Size(350, 529);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(24, 24, 28);
        ForeColor = Color.FromArgb(235, 240, 250);
        Font = new Font("Segoe UI", 9.5f);

        int y = 16;
        AddCheck("Enable Hover Zoom", _cfg.Enabled, ref y, v => { _cfg.Enabled = v; _cfg.Save(); });
        AddCheck("Dock Wave (Neighbor Zoom)", _cfg.DockWave, ref y, v => { _cfg.DockWave = v; _cfg.Save(); });
        AddCheck("Show Border", _cfg.ShowBorder, ref y, v => { _cfg.ShowBorder = v; _cfg.Save(); });
        AddCheck("Show Glow Effect", _cfg.ShowGlow, ref y, v => { _cfg.ShowGlow = v; _cfg.Save(); });
        AddCheck("Show Mirror Reflection", _cfg.ShowReflection, ref y, v => { _cfg.ShowReflection = v; _cfg.Save(); });

        y += 6;
        AddSlider("Zoom Scale", 115, 170, (int)(_cfg.ZoomScale * 100), ref y, v => (v / 100f).ToString("0.00") + "x", v => { _cfg.ZoomScale = v / 100f; _cfg.Save(); });
        AddSlider("Animation Speed", 6, 30, _cfg.AnimSpeed, ref y, v => v.ToString(), v => { _cfg.AnimSpeed = v; _cfg.Save(); });
        AddSlider("Glow Intensity", 0, 255, _cfg.GlowAlpha, ref y, v => v.ToString(), v => { _cfg.GlowAlpha = v; _cfg.Save(); });
        AddSlider("Corner Radius", 0, 20, _cfg.CornerRadius, ref y, v => v + " px", v => { _cfg.CornerRadius = v; _cfg.Save(); });

        var btnColor = new Button {
            Text = "Pick Glow Color", Left = 20, Top = y + 4, Width = 140, Height = 30,
            FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(40, 42, 50), ForeColor = Color.White
        };
        var pnlSwatch = new Panel { Left = 172, Top = y + 7, Width = 34, Height = 24, BackColor = _cfg.GlowColor, BorderStyle = BorderStyle.FixedSingle };
        btnColor.Click += (s, e) => {
            using (var cd = new ColorDialog { Color = _cfg.GlowColor, FullOpen = true }) {
                if (cd.ShowDialog() == DialogResult.OK) {
                    _cfg.GlowColor = cd.Color;
                    pnlSwatch.BackColor = cd.Color;
                    _cfg.Save();
                }
            }
        };
        Controls.Add(btnColor);
        Controls.Add(pnlSwatch);
        y += 46;

        bool isStartup = false;
        try { using (var rk = Registry.CurrentUser.OpenSubKey(RunKey, false)) isStartup = rk != null && rk.GetValue("TaskbarHoverZoom") != null; } catch { }
        AddCheck("Run at Windows Startup", isStartup, ref y, v => {
            try {
                using (var rk = Registry.CurrentUser.OpenSubKey(RunKey, true)) {
                    if (v) rk.SetValue("TaskbarHoverZoom", "\"" + Application.ExecutablePath + "\"");
                    else rk.DeleteValue("TaskbarHoverZoom", false);
                }
            } catch { }
        });

        FormClosing += (s, e) => { if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); } };
    }

    CheckBox AddCheck(string text, bool val, ref int y, Action<bool> onChange) {
        var c = new CheckBox { Text = text, Checked = val, Left = 20, Top = y, Width = 310, Height = 24, AutoSize = false };
        c.CheckedChanged += (s, e) => onChange(c.Checked);
        Controls.Add(c);
        y += 28;
        return c;
    }

    void AddSlider(string title, int min, int max, int val, ref int y, Func<int, string> fmt, Action<int> onChange) {
        var lbl = new Label { Text = title + ": " + fmt(val), Left = 20, Top = y, Width = 310, Height = 20, AutoSize = false };
        var tb = new TrackBar { AutoSize = false, Minimum = min, Maximum = max, Value = Math.Max(min, Math.Min(max, val)), Left = 14, Top = y + 22, Width = 318, TickStyle = TickStyle.None, Height = 26 };
        tb.ValueChanged += (s, e) => { lbl.Text = title + ": " + fmt(tb.Value); onChange(tb.Value); };
        Controls.Add(lbl);
        Controls.Add(tb);
        y += 56;
    }
}

class TrackedIcon {
    public Bitmap Bmp;
    public Rectangle OrigRect;
    public float Current;  // 0.0 (normal) -> 1.0 (full zoom)
    public float Velocity; // spring velocity for silky S-curve ease-in-out
    public float Target;   // 0.0, neighbor, or 1.0 (center)
    public float OffsetX;
    public float OffsetY;
    public float TargetOffsetX;
    public float TargetOffsetY;
}

class OverlayForm : Form {
    const int WS_EX_LAYERED = 0x80000;
    const int WS_EX_TRANSPARENT = 0x20;
    const int WS_EX_TOPMOST = 0x8;
    const int WS_EX_TOOLWINDOW = 0x80;
    const int WS_EX_NOACTIVATE = 0x08000000;
    const int ULW_ALPHA = 2;
    const byte AC_SRC_OVER = 0;
    const byte AC_SRC_ALPHA = 1;
    static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    const uint SWP_NOSIZE = 0x0001;
    const uint SWP_NOMOVE = 0x0002;
    const uint SWP_NOACTIVATE = 0x0010;
    const uint SWP_SHOWWINDOW = 0x0040;

    [StructLayout(LayoutKind.Sequential)] struct POINT { public int x, y; }
    [StructLayout(LayoutKind.Sequential)] struct SIZE { public int cx, cy; }
    [StructLayout(LayoutKind.Sequential, Pack = 1)] struct BLENDFUNCTION { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }

    [DllImport("user32.dll", SetLastError = true)] static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);
    [DllImport("user32.dll", SetLastError = true)] static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr hWnd);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr hDC);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr hdc);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr hObject);

    public OverlayForm() { FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true; }
    protected override CreateParams CreateParams { get { var cp = base.CreateParams; cp.ExStyle |= WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE; return cp; } }
    protected override bool ShowWithoutActivation { get { return true; } }

    public void EnsureTopMost() {
        SetWindowPos(Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
    }

    public void RenderTracked(List<TrackedIcon> items, int pad, Config cfg) {
        if (items == null || items.Count == 0) return;

        // Sort ascending by Current so the most-zoomed (hovered) icon is always drawn on top
        items.Sort((a, b) => a.Current.CompareTo(b.Current));

        var drawRects = new Rectangle[items.Count];
        int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;

        for (int i = 0; i < items.Count; i++) {
            var it = items[i];
            float p = Math.Max(0f, Math.Min(1f, it.Current));
            float scale = 1.0f + (cfg.ZoomScale - 1.0f) * p;
            int w = (int)Math.Round(it.OrigRect.Width * scale);
            int h = (int)Math.Round(it.OrigRect.Height * scale);
            int lift = (int)Math.Round(5.0f * p);
            int x = it.OrigRect.X + (it.OrigRect.Width - w) / 2 + (int)Math.Round(it.OffsetX * p);
            int y = it.OrigRect.Y + it.OrigRect.Height - h - lift + (int)Math.Round(it.OffsetY * p);
            drawRects[i] = new Rectangle(x, y, w, h);

            minX = Math.Min(minX, x - pad);
            minY = Math.Min(minY, y - pad);
            maxX = Math.Max(maxX, x + w + pad);
            maxY = Math.Max(maxY, y + h + pad + (cfg.ShowReflection ? 10 : 0));
        }

        int totalW = Math.Max(4, maxX - minX);
        int totalH = Math.Max(4, maxY - minY);

        using (var canvas = new Bitmap(totalW, totalH, PixelFormat.Format32bppPArgb)) {
            using (var g = Graphics.FromImage(canvas)) {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.Bilinear;
                g.CompositingQuality = CompositingQuality.HighSpeed;
                g.Clear(Color.Transparent);

                for (int i = 0; i < items.Count; i++) {
                    var it = items[i];
                    float p = Math.Max(0f, Math.Min(1f, it.Current));
                    if (p <= 0.005f) continue;

                    var r = drawRects[i];
                    var localRect = new Rectangle(r.X - minX, r.Y - minY, r.Width, r.Height);

                    if (cfg.ShowGlow && cfg.GlowAlpha > 0) {
                        int ga = (int)(cfg.GlowAlpha * p);
                        if (ga > 1) {
                            var glowRect = new Rectangle(localRect.X - pad, localRect.Y - pad, localRect.Width + pad * 2, localRect.Height + pad * 2);
                            using (var gp = new GraphicsPath()) {
                                gp.AddEllipse(glowRect);
                                using (var pgb = new PathGradientBrush(gp)) {
                                    pgb.CenterColor = Color.FromArgb(ga, cfg.GlowColor.R, cfg.GlowColor.G, cfg.GlowColor.B);
                                    pgb.SurroundColors = new[] { Color.FromArgb(0, cfg.GlowColor.R, cfg.GlowColor.G, cfg.GlowColor.B) };
                                    g.FillPath(pgb, gp);
                                }
                            }
                        }
                    }

                    if (cfg.CornerRadius > 0) {
                        int cr = Math.Min(cfg.CornerRadius, Math.Min(localRect.Width, localRect.Height) / 2);
                        using (var clipPath = RoundedRect(localRect, cr)) {
                            g.SetClip(clipPath);
                            g.DrawImage(it.Bmp, localRect);
                            g.ResetClip();
                            if (cfg.ShowBorder) {
                                int ba = (int)(145 * p);
                                if (ba > 2) {
                                    using (var pen = new Pen(Color.FromArgb(ba, cfg.GlowColor.R, cfg.GlowColor.G, cfg.GlowColor.B), p > 0.5f ? 1.3f : 1.0f))
                                        g.DrawPath(pen, clipPath);
                                }
                            }
                        }
                    } else {
                        g.DrawImage(it.Bmp, localRect);
                        if (cfg.ShowBorder) {
                            int ba = (int)(145 * p);
                            if (ba > 2) {
                                using (var pen = new Pen(Color.FromArgb(ba, cfg.GlowColor.R, cfg.GlowColor.G, cfg.GlowColor.B), p > 0.5f ? 1.3f : 1.0f))
                                    g.DrawRectangle(pen, localRect);
                            }
                        }
                    }

                    if (cfg.ShowReflection && p > 0.15f) {
                        int refH = Math.Max(4, (int)Math.Round(10f * p));
                        int strips = 2;
                        float srcBandH = (it.Bmp.Height * 0.28f) / strips;
                        float dstBandH = (float)refH / strips;
                        for (int s = 0; s < strips; s++) {
                            float alpha = 0.30f * p * (1f - (float)s / strips);
                            if (alpha <= 0.01f) continue;
                            var cm = new ColorMatrix { Matrix33 = alpha };
                            using (var ia = new ImageAttributes()) {
                                ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                                // Sample from bottom of icon upward (mirrored), shifted 12px higher
                                float sy = it.Bmp.Height - (s + 1) * srcBandH;
                                var dstR = new Rectangle(localRect.X, localRect.Bottom - 11 + (int)(s * dstBandH), localRect.Width, (int)Math.Ceiling(dstBandH));
                                g.DrawImage(it.Bmp, dstR, 0, sy + srcBandH, it.Bmp.Width, -srcBandH, GraphicsUnit.Pixel, ia);
                            }
                        }
                    }
                }
            }

            IntPtr screenDc = GetDC(IntPtr.Zero);
            IntPtr memDc = CreateCompatibleDC(screenDc);
            IntPtr hBitmap = canvas.GetHbitmap(Color.FromArgb(0));
            IntPtr oldBitmap = SelectObject(memDc, hBitmap);
            var size = new SIZE { cx = totalW, cy = totalH };
            var src = new POINT { x = 0, y = 0 };
            var dst = new POINT { x = minX, y = minY };
            var blend = new BLENDFUNCTION { BlendOp = AC_SRC_OVER, BlendFlags = 0, SourceConstantAlpha = 255, AlphaFormat = AC_SRC_ALPHA };
            UpdateLayeredWindow(Handle, screenDc, ref dst, ref size, memDc, ref src, 0, ref blend, ULW_ALPHA);
            EnsureTopMost();
            SelectObject(memDc, oldBitmap);
            DeleteObject(hBitmap);
            DeleteDC(memDc);
            ReleaseDC(IntPtr.Zero, screenDc);
        }
    }

    static GraphicsPath RoundedRect(Rectangle b, int r) {
        int d = r * 2;
        var p = new GraphicsPath();
        p.AddArc(b.X, b.Y, d, d, 180, 90);
        p.AddArc(b.Right - d, b.Y, d, d, 270, 90);
        p.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
        p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}

class Program {
    delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);
    const int WH_MOUSE_LL = 14;
    const int WM_LBUTTONDOWN = 0x0201;

    [StructLayout(LayoutKind.Sequential)] struct MSLLHOOKSTRUCT {
        public System.Drawing.Point pt;
        public uint mouseData, flags, time;
        public IntPtr dwExtraInfo;
    }

    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(System.Drawing.Point pt);
    [DllImport("user32.dll", CharSet = CharSet.Auto)] static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);
    [DllImport("user32.dll", SetLastError = true)] static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);
    [DllImport("user32.dll", SetLastError = true)] static extern bool UnhookWindowsHookEx(IntPtr hhk);
    [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
    [DllImport("kernel32.dll", CharSet = CharSet.Auto)] static extern IntPtr GetModuleHandle(string lpModuleName);
    [DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint uPeriod);
    [DllImport("winmm.dll")] static extern uint timeEndPeriod(uint uPeriod);

    static Config _cfg = new Config();
    static OverlayForm _overlay;
    static SettingsForm _settings;
    static Dictionary<Rectangle, TrackedIcon> _tracked = new Dictionary<Rectangle, TrackedIcon>();
    static Dictionary<Rectangle, float> _lastDesired = new Dictionary<Rectangle, float>();
    static Rectangle _activeHitRect = Rectangle.Empty;
    static Rectangle _activeCenterRect = Rectangle.Empty;
    static Rectangle _leftNeighborRect = Rectangle.Empty;
    static Rectangle _rightNeighborRect = Rectangle.Empty;
    static Rectangle _outerLeftRect = Rectangle.Empty;
    static Rectangle _outerRightRect = Rectangle.Empty;
    static AutomationElement _activeEl = null;
    static LowLevelMouseProc _mouseProc;
    static IntPtr _mouseHook = IntPtr.Zero;
    static System.Windows.Forms.Timer _timer;
    static bool _highResActive = false;
    static int _tbTopY = 0;
    static int _topMostThrottle = 0;
    static int _missFrames = 0;
    static Stopwatch _frameSw = new Stopwatch();
    const int PAD = 14;
    const float NEIGHBOR_TARGET = 0.28f;
    const float SPRING_IN_CENTER = 15.5f; // smooth & responsive zoom-in without abrupt pop
    const float SPRING_SMOOTH = 12.5f;    // smooth curve for zoom-out & neighbors

    [STAThread]
    static void Main() {
        bool createdNew;
        using (var mutex = new Mutex(true, "TaskbarHoverZoom_SingleInstance_Mutex", out createdNew)) {
            if (!createdNew) return;
            try { SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            _cfg.Load();

            _overlay = new OverlayForm();
            _settings = new SettingsForm(_cfg);
            Icon appIcon = SystemIcons.Application;
            try { appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? SystemIcons.Application; } catch { }
            _settings.Icon = appIcon;

            var tray = new NotifyIcon {
                Icon = appIcon,
                Text = "TaskbarHoverZoom",
                Visible = true
            };
            var menu = new ContextMenuStrip();
            menu.Items.Add("Settings", null, (s, e) => { _settings.Show(); _settings.Activate(); });
            menu.Items.Add("Exit", null, (s, e) => { tray.Visible = false; Application.Exit(); });
            tray.ContextMenuStrip = menu;
            tray.DoubleClick += (s, e) => { _settings.Show(); _settings.Activate(); };

            _tbTopY = Screen.PrimaryScreen.WorkingArea.Bottom;
            SystemEvents.DisplaySettingsChanged += (s, e) => { _tbTopY = Screen.PrimaryScreen.WorkingArea.Bottom; };

            _mouseProc = new LowLevelMouseProc(MouseHookCallback);
            using (var curProc = Process.GetCurrentProcess())
            using (var curMod = curProc.MainModule) {
                _mouseHook = SetWindowsHookEx(WH_MOUSE_LL, _mouseProc, GetModuleHandle(curMod.ModuleName), 0);
            }

            _frameSw.Start();
            _timer = new System.Windows.Forms.Timer { Interval = 25 };
            _timer.Tick += (s, e) => Tick();
            _timer.Start();
            Application.Run();
            if (_mouseHook != IntPtr.Zero) UnhookWindowsHookEx(_mouseHook);
            SetHighResMode(false);
            ClearAll();
            tray.Visible = false;
        }
    }

    static void SetHighResMode(bool enable) {
        if (enable == _highResActive) return;
        _highResActive = enable;
        if (enable) {
            timeBeginPeriod(1);
            if (_timer != null) _timer.Interval = 8; // 120fps
        } else {
            timeEndPeriod(1);
            if (_timer != null) _timer.Interval = 25; // fast idle detection, ~0% CPU
        }
    }

    static IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam) {
        if (nCode >= 0 && wParam == (IntPtr)WM_LBUTTONDOWN && _cfg.Enabled && _activeEl != null && !_activeHitRect.IsEmpty) {
            var info = (MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(MSLLHOOKSTRUCT));
            var pt = info.pt;
            // Only intercept when clicking on the upper zoomed part ABOVE the real taskbar edge
            if (pt.Y < _tbTopY && _activeHitRect.Contains(pt)) {
                var elToInvoke = _activeEl;
                _overlay.BeginInvoke((Action)(() => {
                    try {
                        object pat;
                        if (elToInvoke.TryGetCurrentPattern(InvokePattern.Pattern, out pat)) {
                            ((InvokePattern)pat).Invoke();
                        }
                    } catch { }
                }));
                return (IntPtr)1; // swallow click so it doesn't hit desktop/window behind
            }
        }
        return CallNextHookEx(_mouseHook, nCode, wParam, lParam);
    }

    static bool TryGetButtonRect(AutomationElement el, out Rectangle rect) {
        rect = Rectangle.Empty;
        if (el == null) return false;
        try {
            if (el.Current.ControlType != ControlType.Button && el.Current.ControlType != ControlType.MenuItem) return false;
            var r = el.Current.BoundingRectangle;
            if (r.IsEmpty || r.Width < 20 || r.Width > 70 || r.Height < 20 || r.Height > 60) return false;
            rect = new Rectangle((int)r.X + 4, (int)r.Y + 2, (int)r.Width - 8, (int)r.Height - 4);
            return rect.Width > 8 && rect.Height > 8;
        } catch { return false; }
    }

    static Bitmap CaptureRect(Rectangle r) {
        var bmp = new Bitmap(r.Width, r.Height);
        using (var g = Graphics.FromImage(bmp)) g.CopyFromScreen(r.Location, System.Drawing.Point.Empty, r.Size);
        return bmp;
    }

    static void ClearAll() {
        foreach (var kv in _tracked) if (kv.Value.Bmp != null) kv.Value.Bmp.Dispose();
        _tracked.Clear();
    }

    static void UpdateDynamicWaveTargets(System.Drawing.Point pos) {
        if (!_cfg.DockWave || _activeHitRect.IsEmpty || _activeCenterRect.IsEmpty) return;
        float centerX = _activeCenterRect.X + _activeCenterRect.Width / 2f;
        float halfW = Math.Max(10f, _activeHitRect.Width / 2f);
        float nx = Math.Max(-1f, Math.Min(1f, (pos.X - centerX) / halfW));

        float leftT = nx <= 0f
            ? NEIGHBOR_TARGET + (-nx) * (0.90f - NEIGHBOR_TARGET)
            : NEIGHBOR_TARGET - nx * (NEIGHBOR_TARGET - 0.10f);
        float rightT = nx >= 0f
            ? NEIGHBOR_TARGET + nx * (0.90f - NEIGHBOR_TARGET)
            : NEIGHBOR_TARGET - (-nx) * (NEIGHBOR_TARGET - 0.10f);

        if (!_leftNeighborRect.IsEmpty && _lastDesired.ContainsKey(_leftNeighborRect))
            _lastDesired[_leftNeighborRect] = leftT;
        if (!_rightNeighborRect.IsEmpty && _lastDesired.ContainsKey(_rightNeighborRect))
            _lastDesired[_rightNeighborRect] = rightT;

        if (!_outerLeftRect.IsEmpty && _lastDesired.ContainsKey(_outerLeftRect))
            _lastDesired[_outerLeftRect] = leftT * 0.28f;
        if (!_outerRightRect.IsEmpty && _lastDesired.ContainsKey(_outerRightRect))
            _lastDesired[_outerRightRect] = rightT * 0.28f;

        // Subtle bounded magnetic follow (±4.5px X, ±3px Y) on the hovered center icon
        float centerY = _activeCenterRect.Y + _activeCenterRect.Height / 2f;
        float halfH = Math.Max(10f, _activeHitRect.Height / 2f);
        float ny = Math.Max(-1f, Math.Min(1f, (pos.Y - centerY) / halfH));
        foreach (var kv in _tracked) {
            if (kv.Key == _activeCenterRect) {
                kv.Value.TargetOffsetX = nx * 4.5f;
                kv.Value.TargetOffsetY = ny * 3.0f;
            } else {
                kv.Value.TargetOffsetX = 0f;
                kv.Value.TargetOffsetY = 0f;
            }
        }
    }

    static void Tick() {
        float dt = (float)_frameSw.Elapsed.TotalSeconds;
        _frameSw.Restart();
        if (dt > 0.05f) dt = 0.05f;

        var pos = Cursor.Position;
        bool inZoomedHit = !_activeHitRect.IsEmpty && _activeHitRect.Contains(pos);
        bool onTaskbar = _cfg.Enabled && Control.MouseButtons == MouseButtons.None && (pos.Y >= _tbTopY - 2 || inZoomedHit);

        if (!onTaskbar && _tracked.Count == 0) {
            SetHighResMode(false);
            return;
        }
        SetHighResMode(true);

        if (!onTaskbar) {
            _activeHitRect = Rectangle.Empty;
            _activeCenterRect = Rectangle.Empty;
            _leftNeighborRect = Rectangle.Empty;
            _rightNeighborRect = Rectangle.Empty;
            _activeEl = null;
            _lastDesired.Clear();
            _missFrames = 0;
            foreach (var kv in _tracked) kv.Value.Target = 0f;
        } else if (inZoomedHit) {
            // Mouse is still inside the hovered/zoomed icon -> update neighbor wave dynamically by cursor X!
            _missFrames = 0;
            UpdateDynamicWaveTargets(pos);
            foreach (var kv in _tracked) kv.Value.Target = _lastDesired.ContainsKey(kv.Key) ? _lastDesired[kv.Key] : 0f;
        } else {
            bool found = false;
            IntPtr hwnd = WindowFromPoint(pos);
            var sb = new StringBuilder(64);
            GetClassName(hwnd, sb, sb.Capacity);
            string cls = sb.ToString();
            if (cls == "MSTaskListWClass" || cls == "Shell_TrayWnd") {
                try {
                    var el = AutomationElement.FromPoint(new System.Windows.Point(pos.X, pos.Y));
                    Rectangle centerRect;
                    if (TryGetButtonRect(el, out centerRect)) {
                        found = true;
                        _missFrames = 0;
                        _activeEl = el;
                        // Full zoomed visual area (left, right, and top) for symmetric hysteresis & upper-click
                        var rawR = el.Current.BoundingRectangle;
                        int extraX = (int)Math.Ceiling(centerRect.Width * (_cfg.ZoomScale - 1.0f) / 2.0f);
                        int extraTop = (int)Math.Ceiling(centerRect.Height * (_cfg.ZoomScale - 1.0f)) + 8;
                        _activeHitRect = new Rectangle((int)rawR.X - extraX, (int)rawR.Y - extraTop, (int)rawR.Width + extraX * 2, (int)rawR.Height + extraTop);

                        _activeCenterRect = centerRect;
                        _leftNeighborRect = Rectangle.Empty;
                        _rightNeighborRect = Rectangle.Empty;
                        _outerLeftRect = Rectangle.Empty;
                        _outerRightRect = Rectangle.Empty;

                        var desired = new Dictionary<Rectangle, float>();
                        desired[centerRect] = 1.0f;

                        if (_cfg.DockWave) {
                            try {
                                var prev = TreeWalker.ControlViewWalker.GetPreviousSibling(el);
                                Rectangle pr;
                                if (TryGetButtonRect(prev, out pr) && Math.Abs(pr.Y - centerRect.Y) < 10 && Math.Abs(pr.Right - centerRect.Left) < 30) {
                                    _leftNeighborRect = pr;
                                    desired[pr] = NEIGHBOR_TARGET;
                                    var prev2 = TreeWalker.ControlViewWalker.GetPreviousSibling(prev);
                                    Rectangle pr2;
                                    if (TryGetButtonRect(prev2, out pr2) && Math.Abs(pr2.Y - pr.Y) < 10 && Math.Abs(pr2.Right - pr.Left) < 30) {
                                        _outerLeftRect = pr2;
                                        desired[pr2] = 0f;
                                    }
                                }
                            } catch { }
                            try {
                                var next = TreeWalker.ControlViewWalker.GetNextSibling(el);
                                Rectangle nr;
                                if (TryGetButtonRect(next, out nr) && Math.Abs(nr.Y - centerRect.Y) < 10 && Math.Abs(nr.Left - centerRect.Right) < 30) {
                                    _rightNeighborRect = nr;
                                    desired[nr] = NEIGHBOR_TARGET;
                                    var next2 = TreeWalker.ControlViewWalker.GetNextSibling(next);
                                    Rectangle nr2;
                                    if (TryGetButtonRect(next2, out nr2) && Math.Abs(nr2.Y - nr.Y) < 10 && Math.Abs(nr2.Left - nr.Right) < 30) {
                                        _outerRightRect = nr2;
                                        desired[nr2] = 0f;
                                    }
                                }
                            } catch { }
                        }

                        foreach (var kv in desired) {
                            if (!_tracked.ContainsKey(kv.Key)) {
                                float initCur = (kv.Key == centerRect) ? 0.20f : 0f;
                                _tracked[kv.Key] = new TrackedIcon { Bmp = CaptureRect(kv.Key), OrigRect = kv.Key, Current = initCur, Target = kv.Value };
                            }
                        }

                        _lastDesired = desired;
                        UpdateDynamicWaveTargets(pos);
                        foreach (var kv in _tracked) kv.Value.Target = _lastDesired.ContainsKey(kv.Key) ? _lastDesired[kv.Key] : 0f;
                    }
                } catch { }
            }

            if (!found) {
                _missFrames++;
                if (_missFrames >= 3) {
                    _activeHitRect = Rectangle.Empty;
                    _activeCenterRect = Rectangle.Empty;
                    _leftNeighborRect = Rectangle.Empty;
                    _rightNeighborRect = Rectangle.Empty;
                    _activeEl = null;
                    _lastDesired.Clear();
                    foreach (var kv in _tracked) kv.Value.Target = 0f;
                }
            }
        }

        if (_tracked.Count == 0) {
            if (_overlay.Visible) _overlay.Visible = false;
            return;
        }

        // Smooth 60fps spring using user-configured Animation Speed
        float baseOmega = Math.Max(6f, Math.Min(30f, (float)_cfg.AnimSpeed));
        bool anyChanged = false;
        var toRemove = new List<Rectangle>();

        foreach (var kv in _tracked) {
            var it = kv.Value;
            float diff = it.Current - it.Target;
            if (Math.Abs(diff) > 0.0015f || Math.Abs(it.Velocity) > 0.005f) {
                float omega = baseOmega;
                float expTerm = (float)Math.Exp(-omega * dt);
                float temp = (it.Velocity + omega * diff) * dt;
                it.Velocity = (it.Velocity - omega * temp) * expTerm;
                it.Current = it.Target + (diff + temp) * expTerm;
                if (it.Current < 0f) { it.Current = 0f; it.Velocity = 0f; }
                anyChanged = true;
            } else {
                it.Current = it.Target;
                it.Velocity = 0f;
            }
            if (!_lastDesired.ContainsKey(kv.Key) && it.Target == 0f && it.Current < 0.008f && Math.Abs(it.Velocity) < 0.05f) {
                toRemove.Add(kv.Key);
                anyChanged = true;
            }
            float oxDiff = it.TargetOffsetX - it.OffsetX;
            float oyDiff = it.TargetOffsetY - it.OffsetY;
            if (Math.Abs(oxDiff) > 0.05f || Math.Abs(oyDiff) > 0.05f) {
                float oAlpha = 1f - (float)Math.Exp(-14f * dt);
                it.OffsetX += oxDiff * oAlpha;
                it.OffsetY += oyDiff * oAlpha;
                anyChanged = true;
            }
        }

        foreach (var r in toRemove) {
            if (_tracked[r].Bmp != null) _tracked[r].Bmp.Dispose();
            _tracked.Remove(r);
        }

        if (_tracked.Count == 0) {
            if (_overlay.Visible) _overlay.Visible = false;
            if (!onTaskbar) SetHighResMode(false);
            return;
        }

        if (!_overlay.Visible) {
            _overlay.Visible = true;
            anyChanged = true;
        }

        if (anyChanged) {
            _topMostThrottle = 0;
            _overlay.RenderTracked(new List<TrackedIcon>(_tracked.Values), PAD, _cfg);
        } else {
            _topMostThrottle++;
            if (_topMostThrottle >= 15) {
                _topMostThrottle = 0;
                _overlay.EnsureTopMost();
            }
        }
    }
}
