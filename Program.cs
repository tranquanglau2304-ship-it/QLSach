using System;
using System.Windows.Forms;

namespace QLSach
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetDefaultFont(new System.Drawing.Font("Microsoft Sans Serif", 8.25f));
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmQuanLySach());
        }
    }
}
