using GestionClubsGolf.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Parties
{
    public partial class frmPartiesJoueesAbonnement : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        private readonly string _idAbonnement;

        public frmPartiesJoueesAbonnement()
        {
            InitializeComponent();
        }

        public frmPartiesJoueesAbonnement(string idAbonnement) : this()
        {
            _idAbonnement = idAbonnement;
            MettreAJourTitre();
        }

        private void MettreAJourTitre()
        {
            if (string.IsNullOrWhiteSpace(_idAbonnement))
            {
                return;
            }

            var abonnement = monDataContext.Abonnements
                .Where(ab => ab.Id == _idAbonnement)
                .Select(ab => new { ab.Id, ab.Prenom, ab.Nom })
                .FirstOrDefault();

            if (abonnement != null)
            {
                lblTitre.Text = $"Parties jouées - {abonnement.Prenom} {abonnement.Nom} ({abonnement.Id})";
            }
        }

        private void frmPartiesJoueesAbonnement_Load(object sender, EventArgs e)
        {
            MettreAJourTitre();

            var requete =
                from pj in monDataContext.PartieJouees
                join ab in monDataContext.Abonnements on pj.IdAbonnement equals ab.Id
                join t in monDataContext.Terrains on pj.NoTerrain equals t.No
                where string.IsNullOrEmpty(_idAbonnement) || ab.Id == _idAbonnement
                orderby ab.Nom, ab.Prenom, pj.DatePartie, t.Nom
                select new
                {
                    DatePartie = pj.DatePartie,
                    NomTerrain = t.Nom,
                    Pointage = pj.Pointage
                };

            partiesBindingSource.DataSource = requete.ToList();
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}