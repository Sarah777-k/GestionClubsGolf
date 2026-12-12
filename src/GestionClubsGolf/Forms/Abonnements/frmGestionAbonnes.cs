using GestionClubsGolf.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Linq;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Abonnements
{
    public partial class frmGestionAbonnes : Form
    {
        private DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        public frmGestionAbonnes()
        {
            InitializeComponent();
        }

        private void frmGestionAbonnes_Load(object sender, EventArgs e)
        {
            // charger les types d'abonnement
            typesAbonnementBindingSource.DataSource =   monDataContext.TypesAbonnement.ToList();
            // charger les abonnes avec linq to sql
            var listeAbonnes = monDataContext.Abonnements.ToList();
            // lier les donnees au bindingsource
            abonnementsBindingSource.DataSource = listeAbonnes;

            // afficher les abonnes dans la grille
            dgvAbonnes.DataSource = abonnementsBindingSource;
            // charger les provinces
            cboProvince.DisplayMember = "Nom";
            cboProvince.ValueMember = "Id";
            cboProvince.DataSource = monDataContext.Provinces.ToList();
            cboProvince.DropDownStyle = ComboBoxStyle.DropDownList;

            // relier les champs a l'abonne selectionne
            // adresse
            txtRue.DataBindings.Add("Text",
                abonnementsBindingSource, "Rue", true,
                DataSourceUpdateMode.OnValidation);

            txtVille.DataBindings.Add("Text",
                abonnementsBindingSource, "Ville", true,
                DataSourceUpdateMode.OnValidation);

            cboProvince.DataBindings.Add("SelectedValue",
                abonnementsBindingSource, "IdProvince", true,
                DataSourceUpdateMode.OnValidation);

            mtbCodePostal.DataBindings.Add("Text",
                abonnementsBindingSource, "CodePostal", true,
                DataSourceUpdateMode.OnValidation);

            // contact
            mtbTelephone.DataBindings.Add("Text",
                abonnementsBindingSource, "Telephone", true,
                DataSourceUpdateMode.OnValidation);

            mtbCellulaire.DataBindings.Add("Text",
                abonnementsBindingSource, "Cellulaire", true,
                DataSourceUpdateMode.OnValidation);

            txtCourriel.DataBindings.Add("Text",
                abonnementsBindingSource, "Courriel", true,
                DataSourceUpdateMode.OnValidation);

            txtRemarque.DataBindings.Add("Text",
                abonnementsBindingSource, "Remarque", true,
                DataSourceUpdateMode.OnValidation);

            
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            // valider la modification de la cellule active
            if (!dgvAbonnes.EndEdit() || !dgvDependants.EndEdit())
            {
                MessageBox.Show("Une cellule contient une valeur invalide.");
                return;
            }

            // executer les validations des controles
            if (!ValidateChildren())
            {
                MessageBox.Show("Veuillez corriger les erreurs.");
                return;
            }

            // terminer les modifications des bindingsources
            abonnementsBindingSource.EndEdit();
            dependantsBindingSource.EndEdit();

            // verifier si des objets ont ete modifies
            var changements = monDataContext.GetChangeSet();

            if (changements.Updates.Count == 0 &&
                changements.Inserts.Count == 0 &&
                changements.Deletes.Count == 0)
            {
                MessageBox.Show("Aucune modification a enregistrer.");
                return;
            }

            try
            {
                // toutes les modifications doivent etre atomiques
                using (var portee = new TransactionScope())
                {
                    // enregistrer les abonnes et leurs dependants
                    // les deux bindingsources utilisent le meme contexte
                    monDataContext.SubmitChanges(
                        ConflictMode.ContinueOnConflict);

                    // confirmer si toutes les operations ont reussi
                    portee.Complete();
                }

                // afficher la reussite seulement apres la transaction
                MessageBox.Show("Modifications enregistrees avec succes.");

                // actualiser l'affichage
                abonnementsBindingSource.ResetBindings(false);
                dependantsBindingSource.ResetBindings(false);
            }
            catch (ChangeConflictException)
            {
                // un autre utilisateur a modifie les donnees
                MessageBox.Show(
                    "Conflit d'acces : des donnees ont ete modifiees " +
                    "par un autre utilisateur.\n" +
                    "Utilisez Annuler pour recharger les donnees.");
            }
            catch (SqlException ex)
            {
                // erreur de contrainte ou autre erreur sql
                MessageBox.Show("Erreur SQL : " + ex.Message);
            }
            catch (Exception ex)
            {
                // gerer les autres erreurs
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void RechargerDonnees()
        {
            // conserver l'ancien contexte temporairement
            DataClasses1DataContext ancienContexte = monDataContext;

            // creer un nouveau contexte avec les donnees sql
            var nouveauContexte = new DataClasses1DataContext();

            // charger les nouvelles listes
            var abonnes = nouveauContexte.Abonnements.ToList();
            var types = nouveauContexte.TypesAbonnement.ToList();
            var provinces = nouveauContexte.Provinces.ToList();

            // remplacer le contexte
            monDataContext = nouveauContexte;

            // actualiser les bindingsources
            abonnementsBindingSource.DataSource = abonnes;
            typesAbonnementBindingSource.DataSource = types;

            // actualiser les provinces
            cboProvince.DataSource = provinces;

            // les dependants suivent le bindingsource parent
            dependantsBindingSource.ResetBindings(false);

            // liberer l'ancien contexte sans enregistrer ses changements
            ancienContexte.Dispose();
        }


        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            // confirmer l'annulation des modifications
            DialogResult reponse = MessageBox.Show(
                "Annuler toutes les modifications non enregistrees ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (reponse == DialogResult.Yes)
            {
                // abandonner les modifications en memoire
                RechargerDonnees();

                MessageBox.Show("Modifications annulees.");
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
