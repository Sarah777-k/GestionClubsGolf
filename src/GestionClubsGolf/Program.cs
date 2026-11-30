using System;
using System.Windows.Forms;
using GestionClubsGolf.Forms.Authentification;
using GestionClubsGolf.Forms.Commun;
using GestionClubsGolf.Forms.Employes;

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
