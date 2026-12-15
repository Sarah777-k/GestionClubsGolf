using GestionClubsGolf.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Parties
{
    public partial class frmPartiesJoueesAnnee : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        private readonly int? _annee;

        public frmPartiesJoueesAnnee()
        {
            InitializeComponent();
        }

        public frmPartiesJoueesAnnee(int annee) : this()
        {
            _annee = annee;
            MettreAJourTitre();
        }

        private void MettreAJourTitre()
        {
            if (_annee.HasValue)
            {
                lblTitre.Text = $"Parties jouées - Année {_annee.Value}";
            }
        }

        private void frmPartiesJoueesAnnee_Load(object sender, EventArgs e)
        {
            MettreAJourTitre();

            var requete =
                from pj in monDataContext.PartieJouees
                join ab in monDataContext.Abonnements on pj.IdAbonnement equals ab.Id
                join t in monDataContext.Terrains on pj.NoTerrain equals t.No
                where !_annee.HasValue || pj.DatePartie.Year == _annee.Value
                orderby pj.DatePartie, ab.Nom, ab.Prenom, t.Nom
                select new
                {
                    DatePartie = pj.DatePartie,
                    NomTerrain = t.Nom,
                    Abonne = ab.Prenom + " " + ab.Nom,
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