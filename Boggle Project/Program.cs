using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Boggle_Project
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Starts the WinForms app and opens the main menu.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMenu());
        }
    }
}
