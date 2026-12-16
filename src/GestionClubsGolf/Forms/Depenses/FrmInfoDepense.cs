using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionClubsGolf.Data;

namespace GestionClubsGolf.Forms.Depenses
{
    public partial class FrmInfoDepense : Form
    {
        public FrmInfoDepense()
        {
            InitializeComponent();
        }
        public int noDepense;

        private void FrmInfoDepense_Load(object sender, EventArgs e)
        {
            DataClasses1DataContext leContext = new DataClasses1DataContext();

            // retrouver la depense qui vient d'etre enregistree
            GestionClubsGolf.Data.Depenses laDepense = (from uneDepense in leContext.Depenses
                                                        where uneDepense.No == noDepense
                                                        select uneDepense).First();

            // les objets lies a la depense
            var abonne = laDepense.Abonnements;
            var service = laDepense.Services;
            var employe = service.Employes;

            // total des depenses de cet abonne pour l'annee de la depense
            decimal totalDepense = (from uneDepense in leContext.Depenses
                                    where uneDepense.IdAbonnement == laDepense.IdAbonnement
                                       && uneDepense.DateDepense.Year == laDepense.DateDepense.Year
                                    select uneDepense.Montant).Sum();

            // depense obligatoire pour son type d'abonnement cette annee
            decimal depenseObligatoire = (from unPrix in leContext.PrixDepensesAbonnements
                                          where unPrix.NoTypeAbonnement == abonne.NoTypeAbonnement
                                             && unPrix.Annee == laDepense.DateDepense.Year
                                          select unPrix.DepensesObligatoires).First();

            // montant qui reste a depenser
            decimal reste = depenseObligatoire - totalDepense;
            if (reste < 0)
            {
                reste = 0;
            }

            tbAbonne.Text = abonne.Prenom + " " + abonne.Nom;
            tbDate.Text = laDepense.DateDepense.ToShortDateString();
            tbMontant.Text = laDepense.Montant.ToString("C2");
            tbService.Text = service.TypeService;
            tbEmploye.Text = employe.Prenom + " " + employe.Nom;
            tbTotal.Text = totalDepense.ToString("C2");
            tbReste.Text = reste.ToString("C2");
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
