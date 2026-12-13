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
using System.Transactions;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Depenses
{

    public partial class frmModificationPrixAbonnements : Form
    {
        private DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        private DataTable tableTarifs = new DataTable();
        // annee utilisee uniquement pour les tests
        private int anneeTarifs = DateTime.Today.Year;
        public frmModificationPrixAbonnements()
        {
            InitializeComponent();
        }


        private void frmModificationPrixAbonnements_Load(object sender, EventArgs e)
        {
            // generer les colonnes a partir du datatable
            dgvPrixAbonnements.AutoGenerateColumns = true;
            // preparer les colonnes de la table en memoire
            tableTarifs.Columns.Add("NoTypeAbonnement", typeof(int));
            tableTarifs.Columns.Add("Description", typeof(string));
            tableTarifs.Columns.Add("Prix", typeof(decimal));
            tableTarifs.Columns.Add("DepensesObligatoires", typeof(decimal));
            tableTarifs.Columns.Add("Remarque", typeof(string));    

            // charger tous les types d'abonnement
            var types = monDataContext.TypesAbonnement
                .OrderBy(t => t.No)
                .ToList();

            // charger l'historique des prix
            var historique = monDataContext.PrixDepensesAbonnements.ToList();

            // recuperer le dernier prix de chaque type
            foreach (var type in types)
            {
                var dernierPrix = historique
                    .Where(p => p.NoTypeAbonnement == type.No && p.Annee <= anneeTarifs)
                    .OrderByDescending(p => p.Annee)
                    .FirstOrDefault();

                // ajouter une ligne dans la grille
                tableTarifs.Rows.Add(
                    type.No,
                    type.Description,
                    dernierPrix != null ? dernierPrix.Prix : 0m,
                    dernierPrix != null ? dernierPrix.DepensesObligatoires : 0m,
                    dernierPrix != null ? dernierPrix.Remarque : string.Empty
                );
            }

            // afficher les prix dans la grille
            dgvPrixAbonnements.DataSource = tableTarifs;
            // cacher le numero du type d'abonnement
            dgvPrixAbonnements.Columns["NoTypeAbonnement"].Visible = false;



            // verifier si les prix ont deja ete enregistres cette annee
            int anneeCourante = anneeTarifs;

            bool dejaModifie = historique.Any(p => p.Annee == anneeCourante);

            // interdire une deuxieme modification dans la meme annee
            dgvPrixAbonnements.ReadOnly = dejaModifie;
            btnEnregistrer.Enabled = !dejaModifie;
            btnEnregistrer.Visible = !dejaModifie;

            // empecher la modification de la description
            dgvPrixAbonnements.Columns["Description"].ReadOnly = true;

            if (dejaModifie)
            {
                MessageBox.Show(
                    "Les prix de " + anneeCourante +
                    " sont deja enregistres. Modification impossible cette annee.");
            }
        }

        private bool ValiderSaisies()
        {
            // effacer les anciennes erreurs
            errMessage.Clear();

            // verifier tous les types d'abonnement
            foreach (DataRow ligne in tableTarifs.Rows)
            {
                decimal prix = Convert.ToDecimal(ligne["Prix"]);
                decimal depenses = Convert.ToDecimal(ligne["DepensesObligatoires"]);

                // verifier que le prix est positif
                if (prix <= 0)
                {
                    errMessage.SetError(dgvPrixAbonnements,
                        "Le prix doit etre superieur a 0.");
                    return false;
                }

                // verifier que les depenses ne sont pas negatives
                if (depenses < 0)
                {
                    errMessage.SetError(dgvPrixAbonnements,
                        "Les depenses obligatoires ne peuvent pas etre negatives.");
                    return false;
                }
            }

            return true;
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            // terminer la modification de la cellule
            if (!dgvPrixAbonnements.EndEdit())
            {
                MessageBox.Show("Veuillez corriger la cellule invalide.");
                return;
            }

            // verifier les prix et les depenses
            if (!ValiderSaisies())
            {
                MessageBox.Show("Veuillez corriger les erreurs.");
                return;
            }

            try
            {
                using (TransactionScope transaction = new TransactionScope())
                {
                    // verifier si les prix existent deja pour cette annee
                    bool dejaModifie = monDataContext.PrixDepensesAbonnements
                        .Any(p => p.Annee == anneeTarifs);

                    if (dejaModifie)
                    {
                        MessageBox.Show("Les prix de cette annee sont deja enregistres.");
                        return;
                    }

                    // enregistrer tous les types d'abonnement
                    foreach (DataRow ligne in tableTarifs.Rows)
                    {
                        int noType = Convert.ToInt32(ligne["NoTypeAbonnement"]);
                        decimal prix = Convert.ToDecimal(ligne["Prix"]);
                        decimal depenses = Convert.ToDecimal(ligne["DepensesObligatoires"]);
                        string remarque = ligne["Remarque"] != DBNull.Value ? ligne["Remarque"].ToString() : string.Empty;

                        // creer le prix pour la nouvelle annee
                        PrixDepensesAbonnements nouveauPrix =
                            new PrixDepensesAbonnements
                            {
                                NoTypeAbonnement = noType,
                                Annee = anneeTarifs,
                                Prix = prix,
                                DepensesObligatoires = depenses,
                                Remarque = remarque
                            };

                        // preparer l'insertion
                        monDataContext.PrixDepensesAbonnements
                            .InsertOnSubmit(nouveauPrix);
                    }

                    // enregistrer tous les prix dans sql
                    monDataContext.SubmitChanges(
                        ConflictMode.ContinueOnConflict);

                    // confirmer la transaction
                    transaction.Complete();
                }

                // bloquer les modifications apres l'enregistrement
                dgvPrixAbonnements.ReadOnly = true;
                this.Close();

                MessageBox.Show("Les prix ont ete enregistres avec succes.");
            }
            catch (ChangeConflictException)
            {
                MessageBox.Show("Erreur de concurrence : les prix ont ete modifies par un autre utilisateur. Veuillez recharger les données.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement : " + ex.Message);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            // annuler la modification de la cellule active
            dgvPrixAbonnements.CancelEdit();

            // recuperer les prix enregistres
            var historique = monDataContext.PrixDepensesAbonnements.ToList();

            // restaurer les valeurs de chaque type d'abonnement
            foreach (DataRow ligne in tableTarifs.Rows)
            {
                int noType = Convert.ToInt32(ligne["NoTypeAbonnement"]);

                var dernierPrix = historique
                    .Where(p => p.NoTypeAbonnement == noType &&
                                p.Annee <= anneeTarifs)
                    .OrderByDescending(p => p.Annee)
                    .FirstOrDefault();

                if (dernierPrix != null)
                {
                    ligne["Prix"] = dernierPrix.Prix;
                    ligne["DepensesObligatoires"] =
                        dernierPrix.DepensesObligatoires;
                }
            }

            // actualiser la grille
            dgvPrixAbonnements.Refresh();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
} 
