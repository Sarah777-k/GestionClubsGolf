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
using GestionClubsGolf.Forms.Commun;

namespace GestionClubsGolf.Forms.Employes
{
    public partial class frmGestionEmployes : Form
    {
        public frmGestionEmployes()
        {
            InitializeComponent();
            dgvEmployes.AutoGenerateColumns = false;
            dgvEmployes.DataSource = employesBindingSource;
        }

        DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        private void chargerEmployes()
        {
            monDataContext = new DataClasses1DataContext();

            employesBindingSource.DataSource = from unEmploye in monDataContext.Employes
                                               orderby unEmploye.No
                                               select unEmploye;
        }

        private void frmGestionEmployes_Load(object sender, EventArgs e)
        {
            chargerEmployes();
        }
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            frmAjoutEmploye leAjout = new frmAjoutEmploye();
            leAjout.ShowDialog();
            chargerEmployes();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            GestionClubsGolf.Data.Employes employeChoisi = (GestionClubsGolf.Data.Employes)employesBindingSource.Current;

            if (employeChoisi == null)
            {
                MessageBox.Show("Veuillez selectionner un employé.", "Modification");
                return;
            }

            frmModifierEmploye laModification = new frmModifierEmploye();
            laModification.noEmploye = employeChoisi.No;
            laModification.ShowDialog();
            chargerEmployes();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            GestionClubsGolf.Data.Employes employeChoisi = (GestionClubsGolf.Data.Employes)employesBindingSource.Current;

            if (employeChoisi == null)
            {
                MessageBox.Show("Veuillez selectionner un employé.", "Suppression");
                return;
            }

            if (employeChoisi.NoTypeEmploye == 1)
            {
                MessageBox.Show("L'administrateur ne peut pas être supprimé.", "Suppression");
                return;
            }

            if (employeChoisi.No == Session.employeConnecte.No)
            {
                MessageBox.Show("Vous ne pouvez pas vous auto-supprimer.", "Suppression");
                return;
            }

            if (employeChoisi.Services.Count() > 0)
            {
                MessageBox.Show("Un employé offrant des services ne peut pas être supprimé.", "Suppression");
                return;
            }

            DialogResult reponse = MessageBox.Show("Voulez-vous vraiment supprimer " + employeChoisi.Prenom +
                                                    " " + employeChoisi.Nom + " ?","Confirmation", MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);

            if (reponse == DialogResult.Yes)
            {
                try
                {
                    monDataContext.Employes.DeleteOnSubmit(employeChoisi);
                    monDataContext.SubmitChanges();
                    MessageBox.Show("L'employé a été supprimé.", "Suppression");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("La suppression a échoué : " + ex.Message, "Erreur");
                }

                chargerEmployes();
            }
        }

        private void employesBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            GestionClubsGolf.Data.Employes employeChoisi = (GestionClubsGolf.Data.Employes)employesBindingSource.Current;

            if (employeChoisi == null)
            {
                return;
            }

            tbSexe.Text = employeChoisi.Sexe.ToString();
            tbAge.Text = employeChoisi.Age.ToString();
            tbTelephone.Text = employeChoisi.Telephone;
            tbCellulaire.Text = employeChoisi.Cellulaire;

            //Adresse 
            tbNoCivique.Text = employeChoisi.NoCivique.ToString();
            tbRue.Text = employeChoisi.Rue;
            tbVille.Text = employeChoisi.Ville;
            tbProvince.Text = employeChoisi.IdProvince;
            tbCodePostal.Text = employeChoisi.CodePostal;

            tbCourriel.Text = employeChoisi.Courriel;
            tbRemarque.Text = employeChoisi.Remarque;
            tbMotDePasse.Text = employeChoisi.MotDePasse;

        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
