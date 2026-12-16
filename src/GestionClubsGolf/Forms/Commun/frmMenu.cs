using GestionClubsGolf.Forms.Abonnements;
using GestionClubsGolf.Forms.Depenses;
using GestionClubsGolf.Forms.Employes;
using GestionClubsGolf.Forms.Parties;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Commun
{
    public partial class frmMenu : Form
    {
        private static readonly Color VertGolf = Color.FromArgb(31, 111, 67);
        private static readonly Color BoutonActifFond = Color.FromArgb(244, 247, 250);
        private static readonly Color BoutonActifTexte = Color.FromArgb(40, 52, 64);
        private static readonly Color BoutonActifBordure = Color.FromArgb(190, 200, 210);

        private static readonly Color BoutonGriseFond = Color.FromArgb(228, 232, 238);
        private static readonly Color BoutonGriseTexte = Color.FromArgb(135, 145, 158);
        private static readonly Color BoutonGriseBordure = Color.FromArgb(205, 212, 220);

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

        private void ConfigurerAccesBouton(Button btn, bool aAcces)
        {
            if (btn == null)
            {
                return;
            }

            btn.Enabled = aAcces;
            btn.FlatStyle = FlatStyle.Flat;

            if (aAcces)
            {
                if (btn == btnAbonnement)
                {
                    btn.BackColor = VertGolf;
                    btn.ForeColor = Color.White;
                    btn.Font = new Font(btn.Font, FontStyle.Bold);
                    btn.FlatAppearance.BorderSize = 0;
                }
                else
                {
                    btn.BackColor = BoutonActifFond;
                    btn.ForeColor = BoutonActifTexte;
                    btn.Font = new Font(btn.Font, FontStyle.Regular);
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = BoutonActifBordure;
                }
            }
            else
            {
                // Grisage plus prononcé et lisible pour les boutons non autorisés
                btn.BackColor = BoutonGriseFond;
                btn.ForeColor = BoutonGriseTexte;
                btn.Font = new Font(btn.Font, FontStyle.Regular);
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = BoutonGriseBordure;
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
            // Griser et styliser les boutons du menu selon le type d'utilisateur
            lblConnecteEnTantQue.Text = "Connecté en tant que " + Session.employeConnecte.Prenom + " " + Session.employeConnecte.Nom;

            int type = Session.employeConnecte.NoTypeEmploye;

            // Administration
            ConfigurerAccesBouton(btnGestionEmployes, type == 1 || type == 2);
            ConfigurerAccesBouton(btnPrixDepensesObligatoires, type == 1 || type == 2 || type == 3);

            // Abonnés
            bool accesAbonnes = (type == 1 || type == 3 || type == 4);
            ConfigurerAccesBouton(btnAbonnement, accesAbonnes);
            ConfigurerAccesBouton(btnReabonnement, accesAbonnes);
            ConfigurerAccesBouton(btnMajAbonnes, accesAbonnes);

            // Activités
            ConfigurerAccesBouton(btnPartiesJouees, type == 1 || type == 3 || type == 4);
            ConfigurerAccesBouton(btnInscriptionDepense, type != 4);

            // Rapports
            bool peutVoirRapports = (type == 1 || type == 2 || type == 3);
            ConfigurerAccesBouton(btnRapportDepensesEmploye, peutVoirRapports);
            ConfigurerAccesBouton(btnRapportDepensesAbonnement, peutVoirRapports);
            ConfigurerAccesBouton(btnRapportDepensesAnnee, peutVoirRapports);
            ConfigurerAccesBouton(btnRapportPartiesJoueesTerrain, peutVoirRapports);
            ConfigurerAccesBouton(btnRapportPartiesJoueesAbonnement, peutVoirRapports);
            ConfigurerAccesBouton(btnRapportPartiesJoueesAnnee, peutVoirRapports);

            // Statistiques
            ConfigurerAccesBouton(btnStats, type == 1 || type == 2 || type == 3);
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
            using (FrmInscriptionDepense leInscriptionDepense = new FrmInscriptionDepense())
            {
                this.Hide();
                leInscriptionDepense.ShowDialog();
                this.Show();
            }
        }

        private void btnRapportPartiesJoueesTerrain_Click(object sender, EventArgs e)
        {
            using (frmChoixTerrain leChoixTerrain = new frmChoixTerrain())
            {
                this.Hide();
                leChoixTerrain.ShowDialog();
                this.Show();
            }
        }

        private void btnRapportPartiesJoueesAbonnement_Click(object sender, EventArgs e)
        {
            using (frmChoixAbonnementParties leChoixAbonnementParties = new frmChoixAbonnementParties())
            {
                this.Hide();
                leChoixAbonnementParties.ShowDialog();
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
            using (frmMenuStatistiques leMenuStatistiques = new frmMenuStatistiques())
            {
                this.Hide();
                leMenuStatistiques.ShowDialog();
                this.Show();
            }
        }

        private void btnPartiesJouees_Click(object sender, EventArgs e)
        {
            using (FrmInscriptionPartieGolf leInscriptionPartieGolf = new FrmInscriptionPartieGolf())
            {
                this.Hide();
                leInscriptionPartieGolf.ShowDialog();
                this.Show();
            }
        }
    }
}