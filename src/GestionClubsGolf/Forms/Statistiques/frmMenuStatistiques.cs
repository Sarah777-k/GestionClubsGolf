using GestionClubsGolf.Forms.Abonnements;
using GestionClubsGolf.Forms.Depenses;
using GestionClubsGolf.Forms.Parties;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Commun
{
    public partial class frmMenuStatistiques : Form
    {
        public frmMenuStatistiques()
        {
            InitializeComponent();
            AppliquerStyleBoutons();
        }

        private void AppliquerStyleBoutons()
        {
            Color hoverVertGolf = Color.FromArgb(24, 90, 54);
            Color hoverSecondaire = Color.FromArgb(226, 236, 245);
            Color hoverQuitter = Color.FromArgb(40, 68, 94);

            foreach (Control section in this.Controls)
            {
                if (section is GroupBox || section == this || section == pnlBas)
                {
                    foreach (Control ctrl in section.Controls)
                    {
                        if (ctrl is Button btn)
                        {
                            btn.FlatStyle = FlatStyle.Flat;
                            btn.FlatAppearance.BorderSize = 1;

                            if (btn == btnAbonnementsAnneeType ||
                                btn == btnPartiesAnneeTerrain ||
                                btn == btnDepensesAnneeAbonnement)
                            {
                                btn.FlatAppearance.BorderColor = Color.FromArgb(31, 111, 67);
                                btn.FlatAppearance.MouseOverBackColor = hoverVertGolf;
                            }
                            else if (btn == btnRetour)
                            {
                                btn.FlatAppearance.BorderColor = Color.FromArgb(24, 42, 58);
                                btn.FlatAppearance.MouseOverBackColor = hoverQuitter;
                            }
                            else
                            {
                                btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
                                btn.FlatAppearance.MouseOverBackColor = hoverSecondaire;
                            }
                        }
                    }
                }
            }
        }

        private void OuvrirFormulaire(Form formulaire)
        {
            if (formulaire == null)
            {
                return;
            }

            this.Hide();
            using (formulaire)
            {
                formulaire.ShowDialog();
            }

            if (!this.IsDisposed)
            {
                this.Show();
            }
        }

        private void btnAbonnementsAnneeType_Click(object sender, EventArgs e)
        {
            OuvrirFormulaire(new frmStatistiquesAbonnements());
        }

        private void btnAbonnementsMoisType_Click(object sender, EventArgs e)
        {
            OuvrirFormulaire(new frmStatistiquesAbonnementsMoisCourant());
        }

        private void btnPartiesAnneeTerrain_Click(object sender, EventArgs e)
        {
            OuvrirFormulaire(new frmStatistiquesPartiesAnneeTerrain());
        }

        private void btnPartiesMoisTerrain_Click(object sender, EventArgs e)
        {
            OuvrirFormulaire(new frmStatistiquesPartiesMoisCourant());
        }

        private void btnDepensesAnneeAbonnement_Click(object sender, EventArgs e)
        {
            OuvrirFormulaire(new frmStatistiquesDepensesAnneeAbonnement());
        }

        private void btnDepensesMoisAbonnement_Click(object sender, EventArgs e)
        {
            OuvrirFormulaire(new frmStatistiquesDepensesMoisCourant());
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}