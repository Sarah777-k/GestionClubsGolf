using System;
using System.Windows.Forms;
using GestionClubsGolf.Forms.Authentification;
using GestionClubsGolf.Forms.Commun;

namespace GestionClubsGolf
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new frmConnexion());
            Application.Run(new frmMenu()); 
        }
    }
}
