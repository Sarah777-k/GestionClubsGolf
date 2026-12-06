using GestionClubsGolf.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Abonnements
{
    public partial class frmReabonnement : Form
    {
        DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        public frmReabonnement()
        {
            InitializeComponent();
        }
        private void frmReabonnement_Load(object sender, EventArgs e)
        {
            // charger les id d'abonnement et son nom dsans la combobox
            cboAbonnement.SelectedIndex = -1;
            chargerAbonnementsAdmissibles();
        }
        private void chargerAbonnementsAdmissibles()
        {
            using (var contexte = new DataClasses1DataContext())
            {
                // recuperer les abonnements avec linq to sql
                var abonnements = contexte.Abonnements
                    .Select(a => new
                    {
                        a.Id,
                        a.Nom,
                        a.Prenom,
                        a.DateAbonnement
                    })
                    .ToList();

                // recuperer les dates de renouvellement avec linq to sql
                var renouvellements = contexte.Reabonnements
                    .Select(r => new
                    {
                        r.IdAbonnement,
                        r.DateRenouvellement
                    })
                    .ToList();

                // filtrer les abonnements admissibles
                var admissibles = abonnements
                    .Where(a =>
                    {
                        var dates = renouvellements
                            .Where(r => r.IdAbonnement == a.Id)
                            .Select(r => r.DateRenouvellement)
                            .ToList();

                        // derniere date connue ou date de l'abonnement initial
                        DateTime derniereDate = dates.Count > 0
                            ? dates.Max()
                            : a.DateAbonnement;

                        bool unAnEcoule = DateTime.Today >=
                            derniereDate.Date.AddYears(1);

                        bool dejaRenouveleCetteAnnee = dates.Any(d =>
                            d.Year == DateTime.Today.Year);

                        return unAnEcoule && !dejaRenouveleCetteAnnee;
                    })
                    .OrderBy(a => a.Nom)
                    .ThenBy(a => a.Prenom)
                    .Select(a => new
                    {
                        a.Id,
                        Affichage = a.Id + " - " +
                            a.Prenom.Trim() + " " + a.Nom.Trim()
                    })
                    .ToList();

                cboAbonnement.DataSource = admissibles;
                cboAbonnement.DisplayMember = "Affichage";
                cboAbonnement.ValueMember = "Id";
                cboAbonnement.SelectedIndex = -1;

                if (admissibles.Count == 0)
                {
                    btnEnregistrer.Enabled = false;
                    MessageBox.Show("Aucun abonnement ne peut etre renouvele aujourd'hui.");
                }
                else
                {
                    btnEnregistrer.Enabled = true;
                }
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {

        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {

        }

        private void btnMenu_Click(object sender, EventArgs e)
        {

        }
    }
}
