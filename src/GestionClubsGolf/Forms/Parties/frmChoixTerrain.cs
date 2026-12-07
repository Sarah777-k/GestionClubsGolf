using GestionClubsGolf.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Parties
{
    public partial class frmChoixTerrain : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        private sealed class TerrainItem
        {
            public int No { get; set; }
            public string Libelle { get; set; }
        }

        public frmChoixTerrain()
        {
            InitializeComponent();
        }

        private void frmChoixTerrain_Load(object sender, EventArgs e)
        {
            var terrains = monDataContext.Terrains
                .OrderBy(t => t.Nom)
                .ThenBy(t => t.No)
                .Select(t => new TerrainItem
                {
                    No = t.No,
                    Libelle = t.Nom
                })
                .Distinct()
                .ToList();

            cmbTerrain.ValueMember = "No";
            cmbTerrain.DisplayMember = "Libelle";
            cmbTerrain.DataSource = terrains;

            if (cmbTerrain.Items.Count > 0)
            {
                cmbTerrain.SelectedIndex = 0;
            }
        }

        private void btnAfficher_Click(object sender, EventArgs e)
        {
            if (!(cmbTerrain.SelectedItem is TerrainItem selection))
            {
                MessageBox.Show("Veuillez sélectionner un terrain.");
                return;
            }

            this.Hide();
            using (frmPartiesJoueesTerrain frmRapport = new frmPartiesJoueesTerrain(selection.No))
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