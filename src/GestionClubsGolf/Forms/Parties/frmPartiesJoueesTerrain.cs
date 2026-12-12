using GestionClubsGolf.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Parties
{
    public partial class frmPartiesJoueesTerrain : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        private readonly int? _noTerrain;

        public frmPartiesJoueesTerrain()
        {
            InitializeComponent();
        }

        public frmPartiesJoueesTerrain(int noTerrain) : this()
        {
            _noTerrain = noTerrain;
            MettreAJourTitre();
        }

        private void MettreAJourTitre()
        {
            if (!_noTerrain.HasValue)
            {
                return;
            }

            string nomTerrain = monDataContext.Terrains
                .Where(t => t.No == _noTerrain.Value)
                .Select(t => t.Nom)
                .FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(nomTerrain))
            {
                lblTitre.Text = $"Parties jouées - {nomTerrain}";
            }
        }

        private void frmPartiesJoueesTerrain_Load(object sender, EventArgs e)
        {
            MettreAJourTitre();

            var requete =
                from pj in monDataContext.PartieJouees
                join t in monDataContext.Terrains on pj.NoTerrain equals t.No
                join ab in monDataContext.Abonnements on pj.IdAbonnement equals ab.Id
                where !_noTerrain.HasValue || t.No == _noTerrain.Value
                orderby t.Nom, pj.DatePartie, ab.Nom, ab.Prenom
                select new
                {
                    DatePartie = pj.DatePartie,
                    AbonnePrincipal = ab.Prenom + " " + ab.Nom,
                    Pointage = pj.Pointage
                };

            partiesBindingSource.DataSource = requete.Distinct().ToList();
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}