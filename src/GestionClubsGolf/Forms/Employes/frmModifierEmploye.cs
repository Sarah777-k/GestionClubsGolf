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
using GestionClubsGolf.Data;

namespace GestionClubsGolf.Forms.Employes
{
    public partial class frmModifierEmploye : Form
    {
        public frmModifierEmploye()
        {
            InitializeComponent();
        }

        public int noEmploye;
        DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        GestionClubsGolf.Data.Employes employeChoisi;
        string msgObligatoire = "Ce champ est obligatoire.";

        private void frmModifierEmploye_Load(object sender, EventArgs e)
        {
            employeChoisi = (from unEmploye in monDataContext.Employes
                             where unEmploye.No == noEmploye
                             select unEmploye).First();

            cmbProvinces.DataSource = (from uneProvince in monDataContext.Provinces
                                       orderby uneProvince.Nom
                                       select uneProvince).ToList();
            cmbProvinces.DisplayMember = "Nom";
            cmbProvinces.ValueMember = "Id";

            cmbTypesEmploye.DataSource = (from unType in monDataContext.TypesEmploye
                                          select unType).ToList();
            cmbTypesEmploye.DisplayMember = "Description";
            cmbTypesEmploye.ValueMember = "No";

            tbNo.Text = employeChoisi.No.ToString();
            tbNom.Text = employeChoisi.Nom;
            tbPrenom.Text = employeChoisi.Prenom;
            cmbSexe.SelectedItem = employeChoisi.Sexe.ToString();
            nudAge.Value = employeChoisi.Age;
            tbNoCivique.Text = employeChoisi.NoCivique.ToString();
            tbRue.Text = employeChoisi.Rue;
            tbVille.Text = employeChoisi.Ville;
            cmbProvinces.SelectedValue = employeChoisi.IdProvince;
            tbCodePostal.Text = employeChoisi.CodePostal;
            tbCourriel.Text = employeChoisi.Courriel;
            tbTelephone.Text = employeChoisi.Telephone;
            tbCellulaire.Text = employeChoisi.Cellulaire;
            cmbTypesEmploye.SelectedValue = employeChoisi.NoTypeEmploye;
            nudSalaire.Value = employeChoisi.SalaireHoraire;
            tbRemarque.Text = employeChoisi.Remarque;
            tbMotDePasse.Text = employeChoisi.MotDePasse;
        }

        private bool validerMdp(string mdp)
        {
            bool lettre = false;
            bool chiffre = false;
            bool special = false;

            foreach (char c in mdp)
            {
                if (char.IsLetter(c)) lettre = true;
                else if (char.IsDigit(c)) chiffre = true;
                else special = true;
            }
            return mdp.Length >= 8 && lettre && chiffre && special;
        }

        private bool validerChampsNoms(string texte)
        {
            foreach (char c in texte)
            {
                if (!char.IsLetter(c) && c != '-' && c != '\'' && c != ' ')
                {
                    return false;
                }
            }
            return true;
        }


        private void tbNom_Validating(object sender, CancelEventArgs e)
        {
            if (tbNom.Text.Trim() == "")
            {
                errorProvider1.SetError(tbNom, msgObligatoire);
                e.Cancel = true;
            }
            else if (!validerChampsNoms(tbNom.Text))
            {
                errorProvider1.SetError(tbNom, "Lettres, trait d'union et apostrophe seulement.");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(tbNom, "");
        }

        private void tbPrenom_Validating(object sender, CancelEventArgs e)
        {
            if (tbPrenom.Text.Trim() == "")
            {
                errorProvider1.SetError(tbPrenom, msgObligatoire);
                e.Cancel = true;
            }
            else if (!validerChampsNoms(tbPrenom.Text))
            {
                errorProvider1.SetError(tbPrenom, "Lettres, trait d'union et apostrophe seulement.");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(tbPrenom, "");
        }

        private void cmbSexe_Validating(object sender, CancelEventArgs e)
        {
            if (cmbSexe.SelectedItem == null)
            {
                errorProvider1.SetError(cmbSexe, "Choisissez le sexe.");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(cmbSexe, "");
        }

        private void tbNoCivique_Validating(object sender, CancelEventArgs e)
        {
            int noCivique;
            if (tbNoCivique.Text.Trim() == "")
            {
                errorProvider1.SetError(tbNoCivique, msgObligatoire);
                e.Cancel = true;
            }
            else if (!int.TryParse(tbNoCivique.Text, out noCivique) || noCivique <= 0)
            {
                errorProvider1.SetError(tbNoCivique, "Nombre positif requis.");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(tbNoCivique, "");
        }

        private void tbRue_Validating(object sender, CancelEventArgs e)
        {
            if (tbRue.Text.Trim() == "")
            {
                errorProvider1.SetError(tbRue, msgObligatoire);
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(tbRue, "");
        }

        private void tbVille_Validating(object sender, CancelEventArgs e)
        {
            if (tbVille.Text.Trim() == "")
            {
                errorProvider1.SetError(tbVille, msgObligatoire);
                e.Cancel = true;
            }
            else if (!validerChampsNoms(tbVille.Text))
            {
                errorProvider1.SetError(tbVille, "Lettres, trait d'union et apostrophe seulement.");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(tbVille, "");
        }

        private void tbCodePostal_Validating(object sender, CancelEventArgs e)
        {
            if (tbCodePostal.Text.Length != 6)
            {
                errorProvider1.SetError(tbCodePostal, "Code postal incomplet.");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(tbCodePostal, "");
        }

        private void tbCourriel_Validating(object sender, CancelEventArgs e)
        {
            if (tbCourriel.Text.Trim() == "")
            {
                errorProvider1.SetError(tbCourriel, msgObligatoire);
                e.Cancel = true;
            }
            else if (!tbCourriel.Text.Contains("@"))
            {
                errorProvider1.SetError(tbCourriel, "Le courriel doit contenir un @.");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(tbCourriel, "");
        }

        private void tbTelephone_Validating(object sender, CancelEventArgs e)
        {
            if (tbTelephone.Text.Length == 0)
            {
                errorProvider1.SetError(tbTelephone, msgObligatoire);
                e.Cancel = true;
            }
            else if (tbTelephone.Text.Length != 10)
            {
                errorProvider1.SetError(tbTelephone, "10 chiffres requis.");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(tbTelephone, "");
        }

        private void tbCellulaire_Validating(object sender, CancelEventArgs e)
        {
            if (tbCellulaire.Text.Length != 0 && tbCellulaire.Text.Length != 10)
            {
                errorProvider1.SetError(tbCellulaire, "10 chiffres ou vide.");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(tbCellulaire, "");
        }

        private void tbMotDePasse_Validating(object sender, CancelEventArgs e)
        {
            if (!validerMdp(tbMotDePasse.Text))
            {
                errorProvider1.SetError(tbMotDePasse, "8 caractères min., avec lettre, chiffre et caractère spécial.");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(tbMotDePasse, "");
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (this.ValidateChildren())
            {
                employeChoisi.Nom = tbNom.Text.Trim();
                employeChoisi.Prenom = tbPrenom.Text.Trim();
                employeChoisi.Sexe = Convert.ToChar(cmbSexe.SelectedItem);
                employeChoisi.Age = Convert.ToInt32(nudAge.Value);
                employeChoisi.NoCivique = int.Parse(tbNoCivique.Text);
                employeChoisi.Rue = tbRue.Text.Trim();
                employeChoisi.Ville = tbVille.Text.Trim();
                employeChoisi.IdProvince = cmbProvinces.SelectedValue.ToString();
                employeChoisi.CodePostal = tbCodePostal.Text;
                employeChoisi.Courriel = tbCourriel.Text.Trim();
                employeChoisi.Telephone = tbTelephone.Text;
                employeChoisi.Cellulaire = tbCellulaire.Text == "" ? null : tbCellulaire.Text;
                employeChoisi.SalaireHoraire = nudSalaire.Value;
                employeChoisi.Remarque = tbRemarque.Text.Trim() == "" ? null : tbRemarque.Text.Trim();
                employeChoisi.MotDePasse = tbMotDePasse.Text;

                try
                {
                    monDataContext.SubmitChanges(ConflictMode.ContinueOnConflict);
                    MessageBox.Show("L'employé a été modifié.", "Modification");
                    this.Close();
                }
                catch (ChangeConflictException)
                {
                    monDataContext.ChangeConflicts.ResolveAll(RefreshMode.KeepChanges);
                    monDataContext.SubmitChanges();
                    MessageBox.Show("Un conflit a été résolu: vos modifications ont été conservées.", "Modification");
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("La modification a échoué : " + ex.Message, "Erreur");
                }
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
