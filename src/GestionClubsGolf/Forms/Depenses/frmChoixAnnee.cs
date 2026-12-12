using GestionClubsGolf.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Depenses
{
    public partial class frmChoixAnnee : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        public frmChoixAnnee()
        {
            InitializeComponent();
            this.Load += frmChoixAnnee_Load;
        }

        private void frmChoixAnnee_Load(object sender, EventArgs e)
        {
            var annees = monDataContext.Depenses
                .Select(d => d.DateDepense.Year)
                .Distinct()
                .OrderByDescending(a => a)
                .ToList();

            cmbAnnee.DataSource = annees;

            if (cmbAnnee.Items.Count > 0)
            {
                cmbAnnee.SelectedIndex = 0;
            }
        }

        private void btnAfficher_Click(object sender, EventArgs e)
        {
            if (cmbAnnee.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner une année.");
                return;
            }

            int anneeChoisie = Convert.ToInt32(cmbAnnee.SelectedItem);

            this.Hide();
            using (frmDepensesAnnees frmRapport = new frmDepensesAnnees(anneeChoisie))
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