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
            AppliquerStyleBoutons();
        }

        private void AppliquerStyleBoutons()
        {
            Color hoverSecondaire = Color.FromArgb(226, 236, 245); // Bleu/gris clair au survol
            Color hoverVertGolf = Color.FromArgb(24, 90, 54);      // Vert golf plus foncé au survol
            Color hoverQuitter = Color.FromArgb(40, 68, 94);       // Bleu marine un peu plus clair au survol

            foreach (Control section in this.Controls)
            {
                if (section is GroupBox || section == this)
                {
                    foreach (Control ctrl in section.Controls)
                    {
                        if (ctrl is Button btn)
                        {
                            btn.FlatStyle = FlatStyle.Flat;

                            if (btn == btnAbonnement)
                            {
                                btn.FlatAppearance.MouseOverBackColor = hoverVertGolf;
                            }
                            else if (btn == btnQuitter)
                            {
                                btn.FlatAppearance.MouseOverBackColor = hoverQuitter;
                            }
                            else
                            {
                                btn.FlatAppearance.MouseOverBackColor = hoverSecondaire;
                            }
                        }
                    }
                }
            }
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
            bool peutVoirRapports = (type == 1 || type == 2 || type == 3);
            btnRapportDepensesEmploye.Enabled = peutVoirRapports;
            btnRapportDepensesAbonnement.Enabled = peutVoirRapports;
            btnRapportDepensesAnnee.Enabled = peutVoirRapports;
            btnRapportPartiesJoueesTerrain.Enabled = peutVoirRapports;
            btnRapportPartiesJoueesAbonnement.Enabled = peutVoirRapports;
            btnRapportPartiesJoueesAnnee.Enabled = peutVoirRapports;

            // Statistiques
            btnStats.Enabled = (type == 1 || type == 2 || type == 3);
        }

        private void btnGestionEmployes_Click(object sender, EventArgs e)
        {
            using (frmGestionEmployes leGestionEmployes = new frmGestionEmployes())
            {
                this.Hide();
                leGestionEmployes.ShowDialog();
                this.Show();
            }
        }

        private void btnRapportDepensesEmploye_Click(object sender, EventArgs e)
        {
            using (frmChoixEmploye leRapport = new frmChoixEmploye())
            {
                this.Hide();
                leRapport.ShowDialog();
                this.Show();
            }
        }

        private void btnRapportDepensesAnnee_Click(object sender, EventArgs e)
        {
            using (frmChoixAnnee leRapport = new frmChoixAnnee())
            {
                this.Hide();
                leRapport.ShowDialog();
                this.Show();
            }
        }

        private void btnRapportDepensesAbonnement_Click(object sender, EventArgs e)
        {
            using (frmChoixAbonnement leRapport = new frmChoixAbonnement())
            {
                this.Hide();
                leRapport.ShowDialog();
                this.Show();
            }
        }

        private void btnAbonnement_Click(object sender, EventArgs e)
        {
            using (frmAjouterAbonnement leAbonnement = new frmAjouterAbonnement())
            {
                this.Hide();
                leAbonnement.ShowDialog();
                this.Show();
            }
        }

        private void btnReabonnement_Click(object sender, EventArgs e)
        {
            using (frmReabonnement leReabonnement = new frmReabonnement())
            {
                this.Hide();
                leReabonnement.ShowDialog();
                this.Show();
            }
        }

        private void btnMajAbonnes_Click(object sender, EventArgs e)
        {
            using (frmGestionAbonnes leMajAbonnes = new frmGestionAbonnes())
            {
                this.Hide();
                leMajAbonnes.ShowDialog();
                this.Show();
            }
        }

        private void btnReabonnement_Click_1(object sender, EventArgs e)
        {
            using (frmReabonnement leReabonnement = new frmReabonnement())
            {
                this.Hide();
                leReabonnement.ShowDialog();
                this.Show();
            }
        }

        private void btnMajAbonnes_Click_1(object sender, EventArgs e)
        {
            using (frmGestionAbonnes leMajAbonnement = new frmGestionAbonnes())
            {
                this.Hide();
                leMajAbonnement.ShowDialog();
                this.Show();
            }
        }

        private void btnPrixDepensesObligatoires_Click(object sender, EventArgs e)
        {
            using (frmModificationPrixAbonnements lePrixDepensesObligatoires = new frmModificationPrixAbonnements())
            {
                this.Hide();
                lePrixDepensesObligatoires.ShowDialog();
                this.Show();
            }
        }

        private void btnInscriptionDepense_Click(object sender, EventArgs e)
        {
            using (FrmInscriptionPartieGolf leInscriptionPartieGolf = new FrmInscriptionPartieGolf())
            {
                this.Hide();
                leInscriptionPartieGolf.ShowDialog();
                this.Show();
            }
        }

        private void btnRapportPartiesJoueesTerrain_Click(object sender, EventArgs e)
        {
            using (frmChoixTerrain leRapport = new frmChoixTerrain())
            {
                 this.Hide();
                 leRapport.ShowDialog();
                 this.Show();
            }
        }

        private void btnRapportPartiesJoueesAbonnement_Click(object sender, EventArgs e)
        {
            using (frmChoixAbonnementParties leRapport = new frmChoixAbonnementParties())
            {
                this.Hide();
                leRapport.ShowDialog();
                this.Show();
            }
        }

        private void btnRapportPartiesJoueesAnnee_Click(object sender, EventArgs e)
        {
            using (frmChoixAnneeParties leRapport = new frmChoixAnneeParties())
            {
                this.Hide();
                leRapport.ShowDialog();
                this.Show();
            }
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            using (frmMenuStatistiques leRapport = new frmMenuStatistiques())
            {
                this.Hide();
                leRapport.ShowDialog();
                this.Show();
            }
        }
    }
}