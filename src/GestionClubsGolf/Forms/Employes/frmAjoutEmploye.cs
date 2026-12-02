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

namespace GestionClubsGolf.Forms.Employes
{
    public partial class frmAjoutEmploye : Form
    {
        DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        public frmAjoutEmploye()
        {
            InitializeComponent();
        }

        private void frmAjoutEmploye_Load(object sender, EventArgs e)
        {
            cmbProvinces.DataSource = (from uneProvince in monDataContext.Provinces
                                       orderby uneProvince.Nom
                                       select uneProvince).ToList();
            cmbProvinces.DisplayMember = "Nom";
            cmbProvinces.ValueMember = "Id";

            cmbTypesEmploye.DataSource = (from unType in monDataContext.TypesEmploye
                                          where unType.No != 1
                                          select unType).ToList();
            cmbTypesEmploye.DisplayMember = "Description";
            cmbTypesEmploye.ValueMember = "No";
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

        string msgObligatoire = "Ce champ est obligatoire.";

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
                try
                {
                    var tousLesNos = from unEmploye in monDataContext.Employes
                                     select unEmploye.No;

                    int noEmploye = tousLesNos.Max() + 1;

                    GestionClubsGolf.Data.Employes nouvelEmploye = new GestionClubsGolf.Data.Employes();

                    nouvelEmploye.No = noEmploye;
                    nouvelEmploye.MotDePasse = tbMotDePasse.Text;
                    nouvelEmploye.Nom = tbNom.Text.Trim();
                    nouvelEmploye.Prenom = tbPrenom.Text.Trim();
                    nouvelEmploye.Sexe = Convert.ToChar(cmbSexe.SelectedItem);
                    nouvelEmploye.Age = Convert.ToInt32(nudAge.Value);
                    nouvelEmploye.NoCivique = int.Parse(tbNoCivique.Text);
                    nouvelEmploye.Rue = tbRue.Text.Trim();
                    nouvelEmploye.Ville = tbVille.Text.Trim();
                    nouvelEmploye.IdProvince = cmbProvinces.SelectedValue.ToString();
                    nouvelEmploye.CodePostal = tbCodePostal.Text;
                    nouvelEmploye.Telephone = tbTelephone.Text;
                    if (tbCellulaire.Text.Trim() != "")
                    {
                        nouvelEmploye.Cellulaire = tbCellulaire.Text.Trim();
                    }
                    nouvelEmploye.Courriel = tbCourriel.Text.Trim();
                    nouvelEmploye.SalaireHoraire = nudSalaire.Value;
                    nouvelEmploye.NoTypeEmploye = Convert.ToInt32(cmbTypesEmploye.SelectedValue);
                    if (tbRemarque.Text.Trim() != "")
                    {
                        nouvelEmploye.Remarque = tbRemarque.Text.Trim();
                    }

                    monDataContext.Employes.InsertOnSubmit(nouvelEmploye);
                    monDataContext.SubmitChanges();

                    MessageBox.Show("L'employé " + noEmploye + " a été ajouté.", "Ajout");
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("L'ajout a échoué : " + ex.Message, "Erreur");
                }
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
