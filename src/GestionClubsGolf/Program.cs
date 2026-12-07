using GestionClubsGolf.Forms.Authentification;
using GestionClubsGolf.Forms.Commun;
using GestionClubsGolf.Forms.Depenses;
using GestionClubsGolf.Forms.Employes;
using GestionClubsGolf.Forms.Parties;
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
            Application.Run(new frmChoixAnneeParties());
        }
    }
}
