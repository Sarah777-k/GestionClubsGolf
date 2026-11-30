using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionClubsGolf.Forms.Employes;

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

            //lblConnecteEnTantQue.Text = "Connecté en tant que " + Session.employeConnecte.Prenom + " " + Session.employeConnecte.Nom;

            //int type = Session.employeConnecte.NoTypeEmploye;

            //// Administration
            //btnGestionEmployes.Enabled = (type == 1 || type == 2);
            //btnPrixDepensesObligatoires.Enabled = (type == 1 || type == 2 || type == 3);

            //// Abonnés
            //btnAbonnement.Enabled = (type == 1 || type == 3 || type == 4);
            //btnReabonnement.Enabled = (type == 1 || type == 3 || type == 4);
            //btnMajAbonnes.Enabled = (type == 1 || type == 3 || type == 4);

            //// Activités
            //btnPartiesJouees.Enabled = (type == 1 || type == 3 || type == 4);
            //btnInscriptionDepense.Enabled = (type != 4);

            //// Consultation
            //btnRapports.Enabled = (type == 1 || type == 2 || type == 3);
            //btnStatistiques.Enabled = (type == 1 || type == 2 || type == 3);
        }

        private void btnGestionEmployes_Click(object sender, EventArgs e)
        {
            frmGestionEmployes leGestionEmployes = new frmGestionEmployes();
            this.Hide();
            leGestionEmployes.ShowDialog();
            this.Show();
        }
    }
}
