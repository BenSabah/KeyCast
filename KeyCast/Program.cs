using System;
using System.Windows.Forms;

namespace KeyCast
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            NativeWin32.EnableDpiAwareness();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
