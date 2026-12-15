using GestionClubsGolf.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Parties
{
    public partial class frmChoixAnneeParties : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        public frmChoixAnneeParties()
        {
            InitializeComponent();
        }

        private void frmChoixAnneeParties_Load(object sender, EventArgs e)
        {
            var annees = monDataContext.PartieJouees
                .Select(pj => pj.DatePartie.Year)
                .Distinct()
                .OrderByDescending(a => a)
                .ToList();

            cmbAnnee.DataSource = annees;

            if (cmbAnnee.Items.Count > 0)
            {
                cmbAnnee.SelectedIndex = 0;
            }
            else
            {
                btnAfficher.Enabled = false;
            }
        }

        private void btnAfficher_Click(object sender, EventArgs e)
        {
            if (cmbAnnee.SelectedItem == null || !(cmbAnnee.SelectedItem is int annee))
            {
                MessageBox.Show("Veuillez sélectionner une année.");
                return;
            }

            this.Hide();
            // Changement ici : on ouvre frmPartiesJoueesAnnee(annee) et non frmChoixAnneeParties(annee)
            using (frmPartiesJoueesAnnee frmRapport = new frmPartiesJoueesAnnee(annee))
            {
                frmRapport.ShowDialog();
            }

            if (!this.IsDisposed)
            {
                this.Show();
            }
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}