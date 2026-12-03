using GestionClubsGolf.Data;
using GestionClubsGolf.Forms.Commun;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Depenses
{
    public partial class frmDepensesAbonnement : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        private readonly string _idAbonnement;

        public frmDepensesAbonnement()
        {
            InitializeComponent();
        }

        public frmDepensesAbonnement(string idAbonnement) : this()
        {
            _idAbonnement = idAbonnement;
            MettreAJourTitreAbonnement();
        }

        private void MettreAJourTitreAbonnement()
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
                lblTitre.Text = $"Rapport des dépenses - {abonnement.Prenom} {abonnement.Nom} ({abonnement.Id})";
            }
        }

        private void frmDepensesAbonnement_Load(object sender, EventArgs e)
        {
            MettreAJourTitreAbonnement();

            var requete =
                from d in monDataContext.Depenses
                join ab in monDataContext.Abonnements on d.IdAbonnement equals ab.Id
                join s in monDataContext.Services on d.NoService equals s.No
                join emp in monDataContext.Employes on s.NoEmploye equals emp.No
                where string.IsNullOrEmpty(_idAbonnement) || ab.Id == _idAbonnement
                orderby ab.Nom, ab.Prenom, d.DateDepense
                select new
                {
                    AbonnePrincipal = ab.Prenom + " " + ab.Nom,
                    Montant = d.Montant,
                    DateDepense = d.DateDepense,
                    Services = s.TypeService,
                    No = emp.Prenom + " " + emp.Nom
                };

            depensesBindingSource.DataSource = requete.Distinct().ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}