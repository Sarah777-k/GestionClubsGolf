using GestionClubsGolf.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Linq;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Parties
{
    public partial class FrmInscriptionPartieGolf : Form
    {
        private DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        public FrmInscriptionPartieGolf()
        {
            InitializeComponent();
           
        }

        private void FrmInscriptionPartieGolf_Load(object sender, EventArgs e)
        {
            // charger les abonnes avec leur nom complet
            var listeAbonnes = monDataContext.Abonnements
                .OrderBy(a => a.Nom)
                .ThenBy(a => a.Prenom)
                .Select(a => new
                {
                    a.Id,
                    NomComplet = a.Id + " - " + a.Nom + " " + a.Prenom
                })
                .ToList();

            // configurer la liste des abonnes
            cboAbonnement.DisplayMember = "NomComplet";
            cboAbonnement.ValueMember = "Id";
            cboAbonnement.DataSource = listeAbonnes;
            cboAbonnement.SelectedIndex = -1;

            // charger les terrains de golf
            cboTerrain.DisplayMember = "Nom";
            cboTerrain.ValueMember = "No";
            cboTerrain.DataSource = monDataContext.Terrains
                .OrderBy(t => t.Nom)
                .ToList();
            cboTerrain.SelectedIndex = -1;

            // configurer la saisie du pointage
            nudPointage.Minimum = 1;
            nudPointage.Maximum = 300;
            nudPointage.Value = 1;
        }
        private bool ValiderSaisies()
        {
            // effacer les anciennes erreurs
            errorProvider1.Clear();

            bool valide = true;

            // verifier l'abonnement
            if (cboAbonnement.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboAbonnement,
                    "Veuillez selectionner un abonné.");
                valide = false;
            }

            // verifier le terrain
            if (cboTerrain.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboTerrain,
                    "Veuillez selectionner un terrain.");
                valide = false;
            }

            // verifier le pointage
            if (nudPointage.Value <= 0)
            {
                errorProvider1.SetError(nudPointage,
                    "Le pointage doit etre superieur à 0.");
                valide = false;
            }

            return valide;
        }
        //une partie ne peut pas être inscrite si l'abonné n'a pas renouvelé son abonnement pour l'année courante
        private bool AbonnementActif(string idAbonnement)
        {
            int annee = DateTime.Today.Year;

            // verifier un premier abonnement cette annee
            bool nouvelAbonnement = monDataContext.Abonnements.Any(a =>
                a.Id == idAbonnement &&
                a.DateAbonnement.Year == annee);

            // verifier un reabonnement cette annee
            bool renouvellement = monDataContext.Reabonnements.Any(r =>
                r.IdAbonnement == idAbonnement &&
                r.DateRenouvellement.Year == annee);

            return nouvelAbonnement || renouvellement;
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!ValiderSaisies())
            {
                return;
            }

            // recuperer les valeurs selectionnees
            string idAbonnement = cboAbonnement.SelectedValue.ToString();
            int noTerrain = Convert.ToInt32(cboTerrain.SelectedValue);
            int pointage = Convert.ToInt32(nudPointage.Value);
            DateTime datePartie = DateTime.Today;

            // verifier si l'abonnement est actif
            if (!AbonnementActif(idAbonnement))
            {
                errorProvider1.SetError(cboAbonnement,
                    "Cet abonnement n'est pas actif pour cette année.");

                MessageBox.Show(
                       "Cet abonne n'a pas d'abonnement actif pour l'annee " +
                       DateTime.Today.Year +
                       ". Veuillez effectuer son reabonnement avant d'inscrire une partie.",
                       "Abonnement inactif",
                       MessageBoxButtons.OK,
                       MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // verifier si cette partie existe deja
                bool existe = monDataContext.PartieJouees.Any(p =>
                    p.IdAbonnement == idAbonnement &&
                    p.NoTerrain == noTerrain &&
                    p.DatePartie == datePartie);
                //combinaison cle primaire (IdAbonnement, NoTerrain, DatePartie) doit etre unique
                if (existe) 
                {
                    MessageBox.Show(
                        "Une partie existe déjà pour cet abonné, " +
                        "ce terrain et cette date.");
                    return;
                }

                // creer une nouvelle partie
                PartieJouees nouvellePartie = new PartieJouees
                {
                    IdAbonnement = idAbonnement,
                    NoTerrain = noTerrain,
                    DatePartie = datePartie,
                    Pointage = pointage,
                    Remarque = string.IsNullOrWhiteSpace(txtRemarque.Text)
                        ? null : txtRemarque.Text.Trim()
                };

                // ajouter la partie
                monDataContext.PartieJouees.InsertOnSubmit(nouvellePartie);

                // enregistrer dans la base de donnees
                monDataContext.SubmitChanges(
                    ConflictMode.ContinueOnConflict);

                MessageBox.Show("Partie de golf enregistrée avec succès.");

               this.Close();

            }
            catch (ChangeConflictException)
            {
                MessageBox.Show(
                    "Conflit d'accès : les données ont été modifiées par un autre utilisateur veuillez recharger la page.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de l'enregistrement : " + ex.Message);
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            // vider les saisies sans enregistrer
            cboAbonnement.SelectedIndex = -1;
            cboTerrain.SelectedIndex = -1;
            nudPointage.Value = 1;
            txtRemarque.Clear();
            errorProvider1.Clear();
        }
    }
}
