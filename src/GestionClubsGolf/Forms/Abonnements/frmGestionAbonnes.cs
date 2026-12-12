using GestionClubsGolf.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Linq;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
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
            // permettre de changer de controle meme si une valeur est invalide
            AutoValidate = AutoValidate.EnableAllowFocusChange;

            // relier les validations aux controles
            txtRue.Validating += txtRue_Validating;
            txtVille.Validating += txtVille_Validating;
            txtCourriel.Validating += txtCourriel_Validating;
            mtbCodePostal.Validating += mtbCodePostal_Validating;
            mtbTelephone.Validating += mtbTelephone_Validating;
            // validation des cellules modifiables
            dgvAbonnes.CellValidating += dgvAbonnes_CellValidating;
            dgvDependants.CellValidating += dgvDependants_CellValidating;
        }

        private void frmGestionAbonnes_Load(object sender, EventArgs e)
        {
            dgvAbonnes.AutoGenerateColumns = false;
            // charger les types d'abonnement
            typesAbonnementBindingSource.DataSource =   monDataContext.TypesAbonnement.ToList();
            // charger les abonnes avec linq to sql
            var listeAbonnes = monDataContext.Abonnements.ToList();
            // lier les donnees au bindingsource
            abonnementsBindingSource.DataSource = listeAbonnes;
            // afficher les abonnes dans la grille
            dgvAbonnes.DataSource = abonnementsBindingSource;
            //pour ne pas prendre les caracteres de masque
            mtbCodePostal.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            mtbTelephone.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            mtbCellulaire.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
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

        private void txtRue_Validating(object sender, CancelEventArgs e)
        {
            // verifier si la rue est vide
            if (string.IsNullOrWhiteSpace(txtRue.Text))
            {
                errorProvider1.SetError(txtRue, "La rue est obligatoire.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtRue, "");
            }
        }

        private void txtVille_Validating(object sender, CancelEventArgs e)
        {
            // verifier si la ville est vide
            if (string.IsNullOrWhiteSpace(txtVille.Text))
            {
                errorProvider1.SetError(txtVille, "La ville est obligatoire.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtVille, "");
            }
        }

        private void txtCourriel_Validating(object sender, CancelEventArgs e)
        {
            // recuperer le courriel saisi
            string courriel = txtCourriel.Text.Trim();

            // verifier si le courriel est vide
            if (string.IsNullOrWhiteSpace(courriel))
            {
                errorProvider1.SetError(
                    txtCourriel, "Le courriel est obligatoire.");

                e.Cancel = true;
                return;
            }

            try
            {
                // verifier le format du courriel
                MailAddress adresse = new MailAddress(courriel);

                // verifier que la saisie contient uniquement une adresse
                if (!string.Equals(adresse.Address, courriel,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new FormatException();
                }

                // retirer l'erreur si le courriel est valide
                errorProvider1.SetError(txtCourriel, "");
            }
            catch (FormatException)
            {
                errorProvider1.SetError(
                    txtCourriel, "Le format du courriel est invalide.");

                e.Cancel = true;
            }
        }

        private void mtbCodePostal_Validating(
            object sender, CancelEventArgs e)
        {
            // verifier si le code postal est complet
            if (!mtbCodePostal.MaskCompleted)
            {
                errorProvider1.SetError(
                    mtbCodePostal, "Le code postal est incomplet.");

                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(mtbCodePostal, "");
            }
        }

        private void mtbTelephone_Validating(
            object sender, CancelEventArgs e)
        {
            // verifier si les 10 chiffres sont saisis
            // le masque du telephone doit etre configure
            if (!mtbTelephone.MaskCompleted)
            {
                errorProvider1.SetError(
                    mtbTelephone, "Le telephone est incomplet.");

                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(mtbTelephone, "");
            }
        }

       


        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            // terminer la saisie en cours dans les deux grilles
            bool abonnesValides = dgvAbonnes.EndEdit();
            bool dependantsValides = dgvDependants.EndEdit();

            if (!abonnesValides || !dependantsValides)
            {
                MessageBox.Show(
                    "Veuillez corriger les erreurs dans les tableaux.");
                return;
            }

            // executer les evenements validating des controles
            if (!ValidateChildren())
            {
                MessageBox.Show(
                    "Veuillez corriger les champs indiques en rouge.");
                return;
            }

            // terminer les modifications des objets lies
            abonnementsBindingSource.EndEdit();
            dependantsBindingSource.EndEdit();

            // verifier s'il existe des modifications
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
                // enregistrer toutes les modifications dans une transaction
                using (var portee = new TransactionScope())
                {
                    monDataContext.SubmitChanges(
                        ConflictMode.ContinueOnConflict);

                    // confirmer la transaction
                    portee.Complete();
                }

                // afficher le succes apres la transaction
                MessageBox.Show("Modifications enregistrees avec succes.");

                abonnementsBindingSource.ResetBindings(false);
                dependantsBindingSource.ResetBindings(false);
            }
            catch (ChangeConflictException)
            {
                MessageBox.Show(
                    "Conflit : les donnees ont ete modifiees par un autre utilisateur.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur SQL : " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void dgvAbonnes_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            // recuperer le nom de la colonne et la valeur saisie
            string champ = dgvAbonnes.Columns[e.ColumnIndex].DataPropertyName;
            string valeur = Convert.ToString(e.FormattedValue).Trim();

            // verifier que le prenom est obligatoire
            if (champ == "Prenom" && string.IsNullOrWhiteSpace(valeur))
            {
                errorProvider1.SetError(dgvAbonnes,
                    "Le prenom est obligatoire.");

                e.Cancel = true;
            }
            // verifier que le sexe est h ou f
            else if (champ == "Sexe" && valeur != "H" && valeur != "F")
            {
                errorProvider1.SetError(dgvAbonnes,
                    "Le sexe doit etre H ou F.");

                e.Cancel = true;
            }
            // verifier que le numero civique est un entier positif
            else if (champ == "NoCivique" &&
                     (!int.TryParse(valeur, out int numero) || numero <= 0))
            {
                errorProvider1.SetError(dgvAbonnes,
                    "Le numero civique doit etre un entier positif.");

                e.Cancel = true;
            }
            else
            {
                // effacer l'erreur si la saisie est valide
                errorProvider1.SetError(dgvAbonnes, "");
            }
        }
        private void dgvDependants_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            // recuperer la propriete de la colonne modifiee
            string champ = dgvDependants.Columns[e.ColumnIndex].DataPropertyName;
            string valeur = Convert.ToString(e.FormattedValue).Trim();

            // verifier le nom et le prenom du dependant
            if ((champ == "Nom" || champ == "Prenom") && string.IsNullOrWhiteSpace(Convert.ToString(e.FormattedValue)))
            {
                errorProvider1.SetError(dgvDependants, "Le nom et le prenom sont obligatoires.");
                e.Cancel = true;
            }
            // verifier le sexe
            else if (champ == "Sexe" && valeur != "H" && valeur != "F")
            {
                errorProvider1.SetError(dgvDependants,
                    "Le sexe doit etre H ou F.");

                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(dgvDependants, "");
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

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            this.Close();
            frmAjouterAbonnement frmAjouterAbonnement = new frmAjouterAbonnement();
            this.Hide();
            frmAjouterAbonnement.ShowDialog();
            this.Show();
        }
    }
}
