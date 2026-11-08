using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;

namespace KeyCast
{
    internal sealed class WindowEntry : IDisposable
    {
        public string Title { get; private set; }
        public Bitmap IconBitmap { get; private set; }

        public WindowEntry(string title, Bitmap iconBitmap)
        {
            Title = title;
            IconBitmap = iconBitmap;
        }

        public override string ToString()
        {
            return Title;
        }

        public void Dispose()
        {
            if (IconBitmap != null)
            {
                IconBitmap.Dispose();
                IconBitmap = null;
            }
        }
    }

    internal static class NativeWin32
    {
        private const int SW_RESTORE = 9;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const uint WM_GETICON = 0x007F;
        private const int ICON_SMALL = 0;
        private const int ICON_BIG = 1;
        private const int ICON_SMALL2 = 2;
        private const uint SMTO_ABORTIFHUNG = 0x0002;
        private const int GCLP_HICON = -14;
        private const int GCLP_HICONSM = -34;

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, uint fuFlags, uint uTimeout, out IntPtr lpdwResult);

        [DllImport("user32.dll", EntryPoint = "GetClassLong")]
        private static extern uint GetClassLong32(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetClassLongPtr")]
        private static extern IntPtr GetClassLongPtr64(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        private static extern int GetKeyboardLayoutList(int nBuff, [Out] IntPtr[] lpList);

        [DllImport("user32.dll")]
        private static extern uint MapVirtualKeyEx(uint uCode, uint uMapType, IntPtr dwhkl);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int ToUnicodeEx(uint wVirtKey, uint wScanCode, byte[] lpKeyState, StringBuilder pwszBuff, int cchBuff, uint wFlags, IntPtr dwhkl);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

        public static void EnableDpiAwareness()
        {
            try { SetProcessDPIAware(); } catch { }
        }

        public static void ApplyDarkScrollbar(IntPtr hWnd, bool isDark)
        {
            if (hWnd == IntPtr.Zero) return;
            try
            {
                SetWindowTheme(hWnd, isDark ? "DarkMode_Explorer" : "Explorer", null);
            }
            catch { }
        }

        public static void ApplyDarkTitleBar(IntPtr hWnd, bool isDark)
        {
            if (hWnd == IntPtr.Zero) return;
            try
            {
                int value = isDark ? 1 : 0;
                DwmSetWindowAttribute(hWnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref value, sizeof(int));
            }
            catch { }
        }

        public static IntPtr FindWindowByTitle(string title)
        {
            return string.IsNullOrEmpty(title) ? IntPtr.Zero : FindWindow(null, title);
        }

        public static bool IsForegroundWindow(IntPtr hWnd)
        {
            return hWnd != IntPtr.Zero && GetForegroundWindow() == hWnd;
        }

        public static bool ActivateWindow(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero) return false;
            if (IsIconic(hWnd)) ShowWindow(hWnd, SW_RESTORE);
            return SetForegroundWindow(hWnd);
        }

        private static IntPtr GetClassLongPtrSafe(IntPtr hWnd, int index)
        {
            return IntPtr.Size > 4 ? GetClassLongPtr64(hWnd, index) : new IntPtr(GetClassLong32(hWnd, index));
        }

        private static Bitmap ToSmallBitmap(Icon source)
        {
            Bitmap bmp = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                g.DrawIcon(source, new Rectangle(0, 0, 16, 16));
            }
            return bmp;
        }

        private static Bitmap GetWindowIconBitmap(IntPtr hWnd)
        {
            try
            {
                IntPtr hIcon = IntPtr.Zero;
                IntPtr[] iconSizes = { new IntPtr(ICON_SMALL2), new IntPtr(ICON_SMALL), new IntPtr(ICON_BIG) };
                foreach (IntPtr size in iconSizes)
                {
                    IntPtr result;
                    SendMessageTimeout(hWnd, WM_GETICON, size, IntPtr.Zero, SMTO_ABORTIFHUNG, 50, out result);
                    if (result != IntPtr.Zero)
                    {
                        hIcon = result;
                        break;
                    }
                }

                if (hIcon == IntPtr.Zero) hIcon = GetClassLongPtrSafe(hWnd, GCLP_HICONSM);
                if (hIcon == IntPtr.Zero) hIcon = GetClassLongPtrSafe(hWnd, GCLP_HICON);

                if (hIcon != IntPtr.Zero)
                {
                    using (Icon ico = Icon.FromHandle(hIcon))
                    {
                        return ToSmallBitmap(ico);
                    }
                }

                uint pid;
                GetWindowThreadProcessId(hWnd, out pid);
                if (pid != 0)
                {
                    using (Process proc = Process.GetProcessById((int)pid))
                    {
                        string path = proc.MainModule != null ? proc.MainModule.FileName : null;
                        if (!string.IsNullOrEmpty(path))
                        {
                            using (Icon ico = Icon.ExtractAssociatedIcon(path))
                            {
                                if (ico != null) return ToSmallBitmap(ico);
                            }
                        }
                    }
                }
            }
            catch
            {
                // Protected/elevated process or inaccessible module
            }
            return null;
        }

        public static List<List<string>> GetInstalledKeyboardLetterGroups()
        {
            List<List<string>> groups = new List<List<string>>();

            List<string> lower = new List<string>(26);
            List<string> upper = new List<string>(26);
            for (char c = 'a'; c <= 'z'; c++) lower.Add(c.ToString());
            for (char c = 'A'; c <= 'Z'; c++) upper.Add(c.ToString());
            groups.Add(lower);
            groups.Add(upper);

            HashSet<string> globalSeen = new HashSet<string>(StringComparer.Ordinal);
            foreach (string s in lower) globalSeen.Add(s);
            foreach (string s in upper) globalSeen.Add(s);

            try
            {
                int count = GetKeyboardLayoutList(0, null);
                if (count > 0)
                {
                    IntPtr[] layouts = new IntPtr[count];
                    count = GetKeyboardLayoutList(count, layouts);

                    List<uint> vks = new List<uint>();
                    for (uint vk = 0x41; vk <= 0x5A; vk++) vks.Add(vk);
                    for (uint vk = 0xBA; vk <= 0xC0; vk++) vks.Add(vk);
                    for (uint vk = 0xDB; vk <= 0xDF; vk++) vks.Add(vk);
                    vks.Add(0xE2);

                    byte[] state = new byte[256];
                    StringBuilder sb = new StringBuilder(8);

                    for (int i = 0; i < count; i++)
                    {
                        IntPtr hkl = layouts[i];
                        List<string> layoutLetters = new List<string>();
                        foreach (uint vk in vks)
                        {
                            uint scan = MapVirtualKeyEx(vk, 0, hkl);
                            foreach (bool shifted in new[] { false, true })
                            {
                                state[0x10] = shifted ? (byte)0x80 : (byte)0x00;
                                sb.Clear();
                                int res = ToUnicodeEx(vk, scan, state, sb, sb.Capacity, 0x4, hkl);
                                if (res > 0)
                                {
                                    for (int j = 0; j < res && j < sb.Length; j++)
                                    {
                                        char ch = sb[j];
                                        string s = ch.ToString();
                                        if (char.IsLetter(ch) && globalSeen.Add(s))
                                        {
                                            layoutLetters.Add(s);
                                        }
                                    }
                                }
                            }
                        }

                        if (layoutLetters.Count > 0)
                        {
                            layoutLetters.Sort(StringComparer.Ordinal);
                            groups.Add(layoutLetters);
                        }
                    }
                }
            }
            catch
            {
                // Keep ASCII groups if layout enumeration fails
            }

            return groups;
        }

        public static List<WindowEntry> GetVisibleWindows(IntPtr excludeHandle)
        {
            HashSet<string> seen = new HashSet<string>(StringComparer.CurrentCultureIgnoreCase);
            List<WindowEntry> windows = new List<WindowEntry>();

            EnumWindows((hWnd, lParam) =>
            {
                if (hWnd == excludeHandle || !IsWindowVisible(hWnd)) return true;

                int length = GetWindowTextLength(hWnd);
                if (length <= 0) return true;

                StringBuilder buffer = new StringBuilder(length + 1);
                GetWindowText(hWnd, buffer, buffer.Capacity);
                string title = buffer.ToString().Trim();
                if (title.Length > 0 && seen.Add(title))
                {
                    windows.Add(new WindowEntry(title, GetWindowIconBitmap(hWnd)));
                }

                return true;
            }, IntPtr.Zero);

            windows.Sort((a, b) => string.Compare(a.Title, b.Title, StringComparison.CurrentCultureIgnoreCase));
            return windows;
        }
    }
}
