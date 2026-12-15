using GestionClubsGolf.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Parties
{
    public partial class frmChoixAbonnementParties : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        private sealed class AbonnementItem
        {
            public string Id { get; set; }
            public string Libelle { get; set; }
        }

        public frmChoixAbonnementParties()
        {
            InitializeComponent();
        }

        private void frmChoixAbonnementParties_Load(object sender, EventArgs e)
        {
            var abonnements = monDataContext.Abonnements
                .OrderBy(ab => ab.Nom)
                .ThenBy(ab => ab.Prenom)
                .ThenBy(ab => ab.Id)
                .Select(ab => new AbonnementItem
                {
                    Id = ab.Id,
                    Libelle = ab.Prenom + " " + ab.Nom + " (" + ab.Id + ")"
                })
                .Distinct()
                .ToList();

            cmbAbonnement.ValueMember = "Id";
            cmbAbonnement.DisplayMember = "Libelle";
            cmbAbonnement.DataSource = abonnements;

            if (cmbAbonnement.Items.Count > 0)
            {
                cmbAbonnement.SelectedIndex = 0;
            }
        }

        private void btnAfficher_Click(object sender, EventArgs e)
        {
            if (!(cmbAbonnement.SelectedItem is AbonnementItem selection) || string.IsNullOrWhiteSpace(selection.Id))
            {
                MessageBox.Show("Veuillez sélectionner un abonnement.");
                return;
            }

            this.Hide();
            using (frmPartiesJoueesAbonnement frmRapport = new frmPartiesJoueesAbonnement(selection.Id))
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