using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace ChestCounter;

/// <summary>
/// The replay timeline strip of the Clips tab: a transparent, always-on-top band of ticks that the player aligns with
/// Fortnite's replay timeline. Nothing is drawn in the game; the strip is a separate window, so the counter still only
/// reads replay files. Locked, the mouse goes through it and the game's timeline stays usable.
/// </summary>
[SupportedOSPlatform("windows")]
public static class TimelineOverlay
{
    private static Thread? _thread;
    private static IntPtr _hwnd;
    private static volatile ClipTimelineView _view = ClipTimelineView.Empty;
    private static volatile bool _visible;
    private static volatile bool _unlocked;
    private static Action<int, int, int>? _onGeometry;
    private static Action? _onHotkey;
    private static float _dpi = 1f;
    private static int _height = 46;
    private static IntPtr _brushKey;
    private static WndProcDelegate? _wndProc; // keep the delegate alive for the lifetime of the window class

    private static bool _resizing;
    private static int _resizeSide;
    private static RECT _resizeStart;
    private static POINT _resizeCursor;

    public static bool IsRunning => _hwnd != IntPtr.Zero;
    public static bool IsVisible => _hwnd != IntPtr.Zero && IsWindowVisible(_hwnd);
    public static bool IsUnlocked => _unlocked;

    /// <summary>Ctrl+Shift+T could be registered (another program may already use it).</summary>
    public static bool HotkeyRegistered { get; private set; }

    /// <summary>
    /// Starts the strip (hidden) and keeps the window alive for the whole run, so that Ctrl+Shift+T can show it again.
    /// <paramref name="x"/>/<paramref name="y"/>/<paramref name="width"/>: saved screen rectangle, null the first time.
    /// </summary>
    public static void Start(int? x, int? y, int? width, bool unlocked, Action<int, int, int> onGeometry, Action onHotkey)
    {
        if (_thread != null)
        {
            _unlocked = unlocked;
            _onGeometry = onGeometry;
            _onHotkey = onHotkey;
            if (_hwnd != IntPtr.Zero)
            {
                PostMessageW(_hwnd, WM_APP_UNLOCKED, IntPtr.Zero, IntPtr.Zero);
            }
            return;
        }

        _unlocked = unlocked;
        _onGeometry = onGeometry;
        _onHotkey = onHotkey;
        var ready = new ManualResetEventSlim();
        _thread = new Thread(() =>
        {
            try
            {
                Run(x, y, width, ready);
            }
            catch (Exception ex)
            {
                Console.WriteLine(L.T($"Bande de rediffusion indisponible : {ex.Message}", $"Replay timeline unavailable: {ex.Message}", $"Banda de repetición no disponible: {ex.Message}"));
            }
            finally
            {
                ready.Set();
                _hwnd = IntPtr.Zero;
                HotkeyRegistered = false;
                _thread = null;
            }
        })
        {
            IsBackground = true,
            Name = "TimelineOverlay",
        };
        _thread.SetApartmentState(ApartmentState.STA);
        _thread.Start();
        ready.Wait(TimeSpan.FromSeconds(5));
    }

    public static void Stop()
    {
        var thread = _thread;
        if (thread == null)
        {
            return;
        }
        if (_hwnd != IntPtr.Zero)
        {
            PostMessageW(_hwnd, WM_APP_STOP, IntPtr.Zero, IntPtr.Zero);
        }
        thread.Join(TimeSpan.FromSeconds(3));
    }

    /// <summary>Shows or hides the strip (the window stays alive: the hotkey can bring it back).</summary>
    public static void SetVisible(bool visible)
    {
        _visible = visible;
        if (_hwnd != IntPtr.Zero)
        {
            PostMessageW(_hwnd, WM_APP_VISIBLE, IntPtr.Zero, IntPtr.Zero);
        }
    }

    /// <summary>Unlocked: the strip can be moved and its ends dragged; locked: click-through.</summary>
    public static void SetUnlocked(bool unlocked)
    {
        _unlocked = unlocked;
        if (_hwnd != IntPtr.Zero)
        {
            PostMessageW(_hwnd, WM_APP_UNLOCKED, IntPtr.Zero, IntPtr.Zero);
        }
    }

    /// <summary>Replaces the ticks (selected match, checkboxes, offset).</summary>
    public static void Update(ClipTimelineView view)
    {
        _view = view;
        if (_hwnd != IntPtr.Zero)
        {
            PostMessageW(_hwnd, WM_APP_UPDATE, IntPtr.Zero, IntPtr.Zero);
        }
    }

    /// <summary>Puts the strip back at its default place (above the bottom of the screen).</summary>
    public static void ResetGeometry()
    {
        if (_hwnd != IntPtr.Zero)
        {
            PostMessageW(_hwnd, WM_APP_RESET, IntPtr.Zero, IntPtr.Zero);
        }
    }

    private static void Run(int? x, int? y, int? width, ManualResetEventSlim ready)
    {
        try { SetProcessDPIAware(); } catch { /* already set by the window of the counter */ }
        var screen = GetDC(IntPtr.Zero);
        try
        {
            var dpi = GetDeviceCaps(screen, LOGPIXELSY) / 96f;
            _dpi = dpi > 0.5f ? dpi : 1f;
        }
        finally
        {
            ReleaseDC(IntPtr.Zero, screen);
        }
        _height = S(46);

        var (defaultX, defaultY, defaultWidth) = DefaultGeometry();
        var w = width is { } cw && cw >= S(160) ? cw : defaultWidth;
        var h = _height;
        var px = x ?? defaultX;
        var py = y ?? defaultY;

        var hInstance = GetModuleHandleW(null);
        _wndProc = WindowProc;
        var wc = new WNDCLASSEXW
        {
            cbSize = (uint)Marshal.SizeOf<WNDCLASSEXW>(),
            lpfnWndProc = Marshal.GetFunctionPointerForDelegate(_wndProc),
            hInstance = hInstance,
            hCursor = LoadCursorW(IntPtr.Zero, IDC_SIZEALL),
            lpszClassName = "ChestCounterTimeline",
        };
        if (RegisterClassExW(ref wc) == 0 && Marshal.GetLastWin32Error() != 1410)
        {
            throw new InvalidOperationException("RegisterClassEx failed");
        }

        _hwnd = CreateWindowExW(ExStyle(), wc.lpszClassName, L.T("Bande de rediffusion", "Replay timeline", "Banda de repetición"),
            WS_POPUP, px, py, w, h, IntPtr.Zero, IntPtr.Zero, hInstance, IntPtr.Zero);
        if (_hwnd == IntPtr.Zero)
        {
            throw new InvalidOperationException("CreateWindowEx failed");
        }

        _brushKey = CreateSolidBrush(KeyColor);
        ApplyStyle(_hwnd);
        ApplyVisibility(_hwnd);
        HotkeyRegistered = RegisterHotKey(_hwnd, 1, MOD_CONTROL | MOD_SHIFT | MOD_NOREPEAT, VK_T);
        ready.Set();

        // First placement: tell the counter where the default strip is, so that it is saved like a moved one.
        if (x == null || y == null || width == null)
        {
            _onGeometry?.Invoke(px, py, w);
        }

        while (GetMessageW(out var msg, IntPtr.Zero, 0, 0) > 0)
        {
            TranslateMessage(ref msg);
            DispatchMessageW(ref msg);
        }
    }

    private static (int X, int Y, int Width) DefaultGeometry()
    {
        var mi = new MONITORINFO { cbSize = (uint)Marshal.SizeOf<MONITORINFO>() };
        if (GetMonitorInfoW(MonitorFromWindow(IntPtr.Zero, MONITOR_DEFAULTTOPRIMARY), ref mi))
        {
            var work = mi.rcWork;
            var w = Math.Max(S(260), (int)((work.Right - work.Left) * 0.80));
            var x = work.Left + (work.Right - work.Left - w) / 2;
            var y = Math.Max(work.Top, work.Bottom - S(170));
            return (x, y, w);
        }
        var dw = Math.Max(S(260), (int)(1920 * 0.80));
        return ((1920 - dw) / 2, 1080 - S(170), dw);
    }

    private static int S(double value) => (int)Math.Round(value * _dpi);

    private static uint ExStyle()
    {
        var ex = WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE | WS_EX_LAYERED;
        if (!_unlocked)
        {
            ex |= WS_EX_TRANSPARENT;
        }
        return ex;
    }

    private static void ApplyStyle(IntPtr hwnd)
    {
        var ex = (long)GetWindowLongPtrW(hwnd, GWL_EXSTYLE);
        ex |= WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE | WS_EX_LAYERED;
        if (_unlocked)
        {
            ex &= ~(long)WS_EX_TRANSPARENT;
        }
        else
        {
            ex |= WS_EX_TRANSPARENT;
        }
        SetWindowLongPtrW(hwnd, GWL_EXSTYLE, (IntPtr)ex);
        SetLayeredWindowAttributes(hwnd, KeyColor, 255, LWA_COLORKEY);
        SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_FRAMECHANGED);
        InvalidateRect(hwnd, IntPtr.Zero, true);
    }

    private static void ApplyVisibility(IntPtr hwnd)
    {
        if (_visible)
        {
            ShowWindow(hwnd, SW_SHOWNOACTIVATE);
            SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        }
        else
        {
            ShowWindow(hwnd, SW_HIDE);
        }
    }

    private static IntPtr WindowProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        switch (msg)
        {
            case WM_NCHITTEST:
            {
                if (!_unlocked)
                {
                    return (IntPtr)(-1); // HTTRANSPARENT: the game's timeline keeps the mouse
                }
                GetClientRect(hwnd, out var rc);
                var point = new POINT { X = (short)((long)lParam & 0xFFFF), Y = (short)(((long)lParam >> 16) & 0xFFFF) };
                ScreenToClient(hwnd, ref point);
                var edge = Math.Max(S(8), 6);
                return (IntPtr)(point.X < edge || point.X >= rc.Right - edge ? HTCLIENT : HTCAPTION);
            }

            case WM_SETCURSOR:
                if (((long)lParam & 0xFFFF) == HTCLIENT)
                {
                    SetCursor(LoadCursorW(IntPtr.Zero, IDC_SIZEWE));
                    return (IntPtr)1;
                }
                break;

            case WM_LBUTTONDOWN:
                if (_unlocked)
                {
                    GetClientRect(hwnd, out var rc);
                    var point = new POINT { X = (short)((long)lParam & 0xFFFF), Y = (short)(((long)lParam >> 16) & 0xFFFF) };
                    var edge = Math.Max(S(8), 6);
                    if (point.X < edge || point.X >= rc.Right - edge)
                    {
                        GetCursorPos(out var cursor);
                        GetWindowRect(hwnd, out _resizeStart);
                        _resizeCursor = cursor;
                        _resizeSide = point.X < edge ? -1 : 1;
                        _resizing = true;
                        SetCapture(hwnd);
                    }
                }
                return IntPtr.Zero;

            case WM_MOUSEMOVE:
                if (_resizing)
                {
                    GetCursorPos(out var cursor);
                    var dx = cursor.X - _resizeCursor.X;
                    var left = _resizeStart.Left;
                    var top = _resizeStart.Top;
                    var width = _resizeStart.Right - _resizeStart.Left;
                    var height = _resizeStart.Bottom - _resizeStart.Top;
                    var min = Math.Max(S(160), 120);
                    if (_resizeSide < 0)
                    {
                        left = Math.Min(_resizeStart.Left + dx, _resizeStart.Right - min);
                        width = _resizeStart.Right - left;
                    }
                    else
                    {
                        width = Math.Max(min, _resizeStart.Right - _resizeStart.Left + dx);
                    }
                    SetWindowPos(hwnd, HWND_TOPMOST, left, top, width, height, SWP_NOACTIVATE);
                    InvalidateRect(hwnd, IntPtr.Zero, true);
                    UpdateWindow(hwnd);
                    return IntPtr.Zero;
                }
                break;

            case WM_LBUTTONUP:
                if (_resizing)
                {
                    ReleaseCapture();
                    _resizing = false;
                    SaveGeometry(hwnd);
                }
                return IntPtr.Zero;

            case WM_EXITSIZEMOVE:
                SaveGeometry(hwnd);
                return IntPtr.Zero;

            case WM_HOTKEY:
                if ((long)wParam == 1)
                {
                    _onHotkey?.Invoke();
                }
                return IntPtr.Zero;

            case WM_APP_UPDATE:
                InvalidateRect(hwnd, IntPtr.Zero, true);
                UpdateWindow(hwnd);
                return IntPtr.Zero;

            case WM_APP_VISIBLE:
                ApplyVisibility(hwnd);
                return IntPtr.Zero;

            case WM_APP_UNLOCKED:
                ApplyStyle(hwnd);
                InvalidateRect(hwnd, IntPtr.Zero, true);
                UpdateWindow(hwnd);
                return IntPtr.Zero;

            case WM_APP_RESET:
                ResetToDefault(hwnd);
                return IntPtr.Zero;

            case WM_APP_STOP:
                DestroyWindow(hwnd);
                return IntPtr.Zero;

            case WM_SIZE:
                InvalidateRect(hwnd, IntPtr.Zero, true);
                return IntPtr.Zero;

            case WM_ERASEBKGND:
                return (IntPtr)1;

            case WM_PAINT:
                Paint(hwnd);
                return IntPtr.Zero;

            case WM_DESTROY:
                UnregisterHotKey(hwnd, 1);
                HotkeyRegistered = false;
                if (_brushKey != IntPtr.Zero)
                {
                    DeleteObject(_brushKey);
                    _brushKey = IntPtr.Zero;
                }
                PostQuitMessage(0);
                return IntPtr.Zero;
        }
        return DefWindowProcW(hwnd, msg, wParam, lParam);
    }

    private static void ResetToDefault(IntPtr hwnd)
    {
        var (x, y, w) = DefaultGeometry();
        SetWindowPos(hwnd, HWND_TOPMOST, x, y, w, _height, SWP_NOACTIVATE);
        _onGeometry?.Invoke(x, y, w);
        InvalidateRect(hwnd, IntPtr.Zero, true);
        UpdateWindow(hwnd);
    }

    private static void SaveGeometry(IntPtr hwnd)
    {
        if (GetWindowRect(hwnd, out var r) && r.Right > r.Left)
        {
            _onGeometry?.Invoke(r.Left, r.Top, r.Right - r.Left);
        }
    }

    private static void Paint(IntPtr hwnd)
    {
        var hdc = BeginPaint(hwnd, out var ps);
        try
        {
            GetClientRect(hwnd, out var rc);
            FillRect(hdc, ref rc, _brushKey);
            SetBkMode(hdc, TRANSPARENT);
            var w = rc.Right;
            var h = rc.Bottom;

            if (_unlocked)
            {
                var brush = CreateSolidBrush(Rgb(20, 24, 34));
                var pen = CreatePen(0, 1, Rgb(58, 66, 86));
                var oldPen = SelectObject(hdc, pen);
                var oldBrush = SelectObject(hdc, brush);
                RoundRect(hdc, 0, 0, w, h, S(10), S(10));
                SelectObject(hdc, oldBrush);
                SelectObject(hdc, oldPen);
                DeleteObject(brush);
                DeleteObject(pen);

                // End handles: the two points to put on the playhead at 0:00 and at the end of the replay.
                var handle = CreateSolidBrush(Rgb(231, 180, 64));
                var handlePen = CreatePen(0, 1, Rgb(11, 15, 24));
                var oldHp = SelectObject(hdc, handlePen);
                var oldHb = SelectObject(hdc, handle);
                var hw = Math.Max(4, S(6));
                var hh = Math.Max(10, S(20));
                RoundRect(hdc, S(2), h / 2 - hh / 2, S(2) + hw, h / 2 + hh / 2, S(3), S(3));
                RoundRect(hdc, w - S(2) - hw, h / 2 - hh / 2, w - S(2), h / 2 + hh / 2, S(3), S(3));
                SelectObject(hdc, oldHb);
                SelectObject(hdc, oldHp);
                DeleteObject(handle);
                DeleteObject(handlePen);
            }

            var view = _view;
            if (view.Ticks.Count > 0 && view.End > view.Start)
            {
                var bottom = h - S(3);
                foreach (var tick in view.Ticks)
                {
                    var f = view.Position(tick);
                    if (f < 0 || f > 1)
                    {
                        continue;
                    }
                    var x = (int)Math.Round(f * (w - 1));
                    var kind = ChestKinds.Canonical(tick.Kind);
                    var height = TickHeight(kind, tick.Destroyed);
                    var top = bottom - height;
                    var color = tick.Recorded ? Dim(TickColor(kind, tick.Destroyed), 0.42f) : TickColor(kind, tick.Destroyed);
                    Line(hdc, x, bottom, x, top, Rgb(8, 10, 16), Math.Max(2, S(3.4)));
                    Line(hdc, x, bottom, x, top, color, Math.Max(1, S(1.6)));
                    var r = Math.Max(2, S(3.4));
                    if (tick.Destroyed)
                    {
                        Line(hdc, x - r, top - r, x + r, top + r, Rgb(8, 10, 16), Math.Max(2, S(3)));
                        Line(hdc, x - r, top + r, x + r, top - r, Rgb(8, 10, 16), Math.Max(2, S(3)));
                        Line(hdc, x - r, top - r, x + r, top + r, color, Math.Max(1, S(1.6)));
                        Line(hdc, x - r, top + r, x + r, top - r, color, Math.Max(1, S(1.6)));
                    }
                    else
                    {
                        Disc(hdc, x, top, r + 1, Rgb(8, 10, 16), Rgb(8, 10, 16));
                        Disc(hdc, x, top, r, color, color);
                    }
                }
            }
        }
        finally
        {
            EndPaint(hwnd, ref ps);
        }
    }

    private static int TickHeight(string kind, bool destroyed)
    {
        var baseHeight = destroyed ? 20 : kind switch
        {
            ChestKinds.Buried => 16,
            ChestKinds.Rare or ChestKinds.Extraction or ChestKinds.PosterChest => 20,
            _ => 13,
        };
        return Math.Max(S(6), S(baseHeight));
    }

    private static uint TickColor(string kind, bool destroyed) => destroyed ? Rgb(239, 68, 68) : kind switch
    {
        ChestKinds.Rare => Rgb(167, 139, 250),
        ChestKinds.Buried => Rgb(210, 154, 91),
        ChestKinds.Extraction or ChestKinds.PosterChest => Rgb(52, 211, 200),
        _ => Rgb(242, 184, 75),
    };

    private static void Line(IntPtr hdc, int x1, int y1, int x2, int y2, uint color, int width)
    {
        var pen = CreatePen(0, Math.Max(1, width), color);
        var old = SelectObject(hdc, pen);
        MoveToEx(hdc, x1, y1, IntPtr.Zero);
        LineTo(hdc, x2, y2);
        SelectObject(hdc, old);
        DeleteObject(pen);
    }

    private static void Disc(IntPtr hdc, int cx, int cy, int r, uint fill, uint outline)
    {
        var pen = CreatePen(0, 1, outline);
        var brush = CreateSolidBrush(fill);
        var oldPen = SelectObject(hdc, pen);
        var oldBrush = SelectObject(hdc, brush);
        Ellipse(hdc, cx - r, cy - r, cx + r, cy + r);
        SelectObject(hdc, oldBrush);
        SelectObject(hdc, oldPen);
        DeleteObject(brush);
        DeleteObject(pen);
    }

    private static uint Rgb(byte r, byte g, byte b) => (uint)(r | (g << 8) | (b << 16));

    private static uint Dim(uint color, float factor)
    {
        var r = (byte)Math.Clamp((color & 0xFF) * factor, 0, 255);
        var g = (byte)Math.Clamp(((color >> 8) & 0xFF) * factor, 0, 255);
        var b = (byte)Math.Clamp(((color >> 16) & 0xFF) * factor, 0, 255);
        return Rgb(r, g, b);
    }

    // ---- Win32 --------------------------------------------------------------------------------
    private delegate IntPtr WndProcDelegate(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);

    private const uint KeyColor = 0x00010001;
    private const uint WS_POPUP = 0x80000000;
    private const uint WS_EX_TOPMOST = 0x00000008, WS_EX_TRANSPARENT = 0x00000020, WS_EX_TOOLWINDOW = 0x00000080, WS_EX_LAYERED = 0x00080000, WS_EX_NOACTIVATE = 0x08000000;
    private const int GWL_EXSTYLE = -20, HTCLIENT = 1, HTCAPTION = 2, LOGPIXELSY = 90;
    private const uint LWA_COLORKEY = 0x1;
    private const uint SWP_NOSIZE = 0x1, SWP_NOMOVE = 0x2, SWP_NOACTIVATE = 0x10, SWP_FRAMECHANGED = 0x20;
    private static readonly IntPtr HWND_TOPMOST = new(-1);
    private const uint WM_SIZE = 0x0005, WM_DESTROY = 0x0002, WM_PAINT = 0x000F, WM_ERASEBKGND = 0x0014,
        WM_SETCURSOR = 0x0020, WM_MOUSEMOVE = 0x0200, WM_LBUTTONDOWN = 0x0201, WM_LBUTTONUP = 0x0202,
        WM_NCHITTEST = 0x0084, WM_EXITSIZEMOVE = 0x0232, WM_HOTKEY = 0x0312;
    private const uint WM_APP_UPDATE = 0x8001, WM_APP_VISIBLE = 0x8002, WM_APP_UNLOCKED = 0x8003, WM_APP_STOP = 0x8004, WM_APP_RESET = 0x8005;
    private const uint MOD_CONTROL = 0x2, MOD_SHIFT = 0x4, MOD_NOREPEAT = 0x4000, VK_T = 0x54;
    private const int SW_HIDE = 0, SW_SHOWNOACTIVATE = 4, TRANSPARENT = 1;
    private const uint MONITOR_DEFAULTTOPRIMARY = 1;
    private static readonly IntPtr IDC_SIZEALL = new(32646), IDC_SIZEWE = new(32644);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct WNDCLASSEXW
    {
        public uint cbSize, style;
        public IntPtr lpfnWndProc;
        public int cbClsExtra, cbWndExtra;
        public IntPtr hInstance, hIcon, hCursor, hbrBackground;
        public string? lpszMenuName;
        public string lpszClassName;
        public IntPtr hIconSm;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT { public int X, Y; }

    [StructLayout(LayoutKind.Sequential)]
    private struct MSG
    {
        public IntPtr hwnd;
        public uint message;
        public IntPtr wParam, lParam;
        public uint time;
        public POINT pt;
        public uint lPrivate;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PAINTSTRUCT
    {
        public IntPtr hdc;
        public int fErase;
        public RECT rcPaint;
        public int fRestore, fIncUpdate;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] rgbReserved;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MONITORINFO
    {
        public uint cbSize;
        public RECT rcMonitor, rcWork;
        public uint dwFlags;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern ushort RegisterClassExW(ref WNDCLASSEXW wc);
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateWindowExW(uint exStyle, string className, string windowName, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr DefWindowProcW(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetMessageW(out MSG msg, IntPtr hwnd, uint min, uint max);
    [DllImport("user32.dll")] private static extern bool TranslateMessage(ref MSG msg);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr DispatchMessageW(ref MSG msg);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern bool PostMessageW(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] private static extern void PostQuitMessage(int code);
    [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hwnd, int cmd);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool DestroyWindow(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
    [DllImport("user32.dll")] private static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint key, byte alpha, uint flags);
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);
    [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr hwnd, out RECT rect);
    [DllImport("user32.dll")] private static extern bool InvalidateRect(IntPtr hwnd, IntPtr rect, bool erase);
    [DllImport("user32.dll")] private static extern bool UpdateWindow(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern IntPtr BeginPaint(IntPtr hwnd, out PAINTSTRUCT ps);
    [DllImport("user32.dll")] private static extern bool EndPaint(IntPtr hwnd, ref PAINTSTRUCT ps);
    [DllImport("user32.dll")] private static extern int FillRect(IntPtr hdc, ref RECT rect, IntPtr brush);
    [DllImport("user32.dll")] private static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] private static extern IntPtr GetWindowLongPtrW(IntPtr hwnd, int index);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] private static extern IntPtr SetWindowLongPtrW(IntPtr hwnd, int index, IntPtr value);
    [DllImport("user32.dll")] private static extern IntPtr LoadCursorW(IntPtr instance, IntPtr name);
    [DllImport("user32.dll")] private static extern IntPtr SetCursor(IntPtr cursor);
    [DllImport("user32.dll")] private static extern bool GetCursorPos(out POINT point);
    [DllImport("user32.dll")] private static extern bool ScreenToClient(IntPtr hwnd, ref POINT point);
    [DllImport("user32.dll")] private static extern IntPtr SetCapture(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern bool RegisterHotKey(IntPtr hwnd, int id, uint modifiers, uint vk);
    [DllImport("user32.dll")] private static extern bool UnregisterHotKey(IntPtr hwnd, int id);
    [DllImport("user32.dll")] private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint flags);
    [DllImport("user32.dll")] private static extern bool GetMonitorInfoW(IntPtr monitor, ref MONITORINFO info);
    [DllImport("gdi32.dll")] private static extern int GetDeviceCaps(IntPtr hdc, int index);
    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr CreateFontW(int height, int width, int escapement, int orientation, int weight, uint italic, uint underline, uint strikeOut, uint charSet, uint outPrecision, uint clipPrecision, uint quality, uint pitchAndFamily, string face);
    [DllImport("gdi32.dll")] private static extern IntPtr CreateSolidBrush(uint color);
    [DllImport("gdi32.dll")] private static extern IntPtr CreatePen(int style, int width, uint color);
    [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);
    [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")] private static extern int SetBkMode(IntPtr hdc, int mode);
    [DllImport("gdi32.dll")] private static extern bool MoveToEx(IntPtr hdc, int x, int y, IntPtr old);
    [DllImport("gdi32.dll")] private static extern bool LineTo(IntPtr hdc, int x, int y);
    [DllImport("gdi32.dll")] private static extern bool Ellipse(IntPtr hdc, int l, int t, int r, int b);
    [DllImport("gdi32.dll")] private static extern bool RoundRect(IntPtr hdc, int l, int t, int r, int b, int w, int h);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr GetModuleHandleW(string? name);
}
