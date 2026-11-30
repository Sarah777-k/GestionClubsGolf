using GestionClubsGolf.Forms.Depenses;
using System;
using System.Windows.Forms;

namespace GestionClubsGolf
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Application.Run(new Menu()); 
            Application.Run(new frmDepensesAbonnement());
        }
    }
}
