using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionClubsGolf.Forms.Abonnements;
using GestionClubsGolf.Forms.Depenses;
using GestionClubsGolf.Forms.Employes;
using GestionClubsGolf.Forms.Parties;

namespace GestionClubsGolf.Forms.Commun
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            // griser les boutons du menu selon le type d'utilisateur

            lblConnecteEnTantQue.Text = "Connecté en tant que " + Session.employeConnecte.Prenom + " " + Session.employeConnecte.Nom;

            int type = Session.employeConnecte.NoTypeEmploye;

            // Administration
            btnGestionEmployes.Enabled = (type == 1 || type == 2);
            btnPrixDepensesObligatoires.Enabled = (type == 1 || type == 2 || type == 3);

            // Abonnés
            btnAbonnement.Enabled = (type == 1 || type == 3 || type == 4);
            btnReabonnement.Enabled = (type == 1 || type == 3 || type == 4);
            btnMajAbonnes.Enabled = (type == 1 || type == 3 || type == 4);

            // Activités
            btnPartiesJouees.Enabled = (type == 1 || type == 3 || type == 4);
            btnInscriptionDepense.Enabled = (type != 4);

            // Rapports
            btnRapportDepensesEmploye.Enabled = (type == 1 || type == 2 || type == 3);
            btnRapportDepensesAbonnement.Enabled = (type == 1 || type == 2 || type == 3);
            btnRapportDepensesAnnee.Enabled = (type == 1 || type == 2 || type == 3);

            // Statistiques
            btnStats.Enabled = (type == 1 || type == 2 || type == 3);
        }

        private void btnGestionEmployes_Click(object sender, EventArgs e)
        {
            frmGestionEmployes leGestionEmployes = new frmGestionEmployes();
            this.Hide();
            leGestionEmployes.ShowDialog();
            this.Show();
        }

        private void btnRapportDepensesEmploye_Click(object sender, EventArgs e)
        {
            frmChoixEmploye leRapport = new frmChoixEmploye();
            this.Hide();
            leRapport.ShowDialog();
            this.Show();
        }

        private void btnRapportDepensesAnnee_Click(object sender, EventArgs e)
        {
            frmChoixAnnee leRapport = new frmChoixAnnee();
            this.Hide();
            leRapport.ShowDialog();
            this.Show();
        }

        private void btnRapportDepensesAbonnement_Click(object sender, EventArgs e)
        {
            frmChoixAbonnement leRapport = new frmChoixAbonnement();
            this.Hide();
            leRapport.ShowDialog();
            this.Show();
        }

        private void btnAbonnement_Click(object sender, EventArgs e)
        {
            frmAjouterAbonnement leAbonnement = new frmAjouterAbonnement();
            this.Hide();
            leAbonnement.ShowDialog();
            this.Show();
        }

        private void btnReabonnement_Click(object sender, EventArgs e)
        {
            frmReabonnement leReabonnement = new frmReabonnement();
            this.Hide();
            leReabonnement.ShowDialog();
            this.Show();

        }

        private void btnMajAbonnes_Click(object sender, EventArgs e)
        {
            frmGestionAbonnes leMajAbonnes = new frmGestionAbonnes();
            this.Hide();
            leMajAbonnes.ShowDialog();
            this.Show();
        }

        private void btnReabonnement_Click_1(object sender, EventArgs e)
        {
            frmReabonnement leReabonnement = new frmReabonnement();
            this.Hide();
            leReabonnement.ShowDialog();
            this.Show();

        }

        private void btnMajAbonnes_Click_1(object sender, EventArgs e)
        {
            frmGestionAbonnes leMajAbonnement = new frmGestionAbonnes();
            this.Hide();
            leMajAbonnement.ShowDialog();
            this.Show();
        }

        private void btnPrixDepensesObligatoires_Click(object sender, EventArgs e)
        {
            frmModificationPrixAbonnements lePrixDepensesObligatoires = new frmModificationPrixAbonnements();
            this.Hide();
            lePrixDepensesObligatoires.ShowDialog();
            this.Show();
        }

        private void btnInscriptionDepense_Click(object sender, EventArgs e)
        {
            FrmInscriptionPartieGolf leInscriptionPartieGolf = new FrmInscriptionPartieGolf();
            this.Hide();
            leInscriptionPartieGolf.ShowDialog();
            this.Show();
        }
    }
}
