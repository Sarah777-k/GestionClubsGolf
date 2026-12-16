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
    public partial class frmDepensesEmployes : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        private readonly int? _noEmploye;

        public frmDepensesEmployes()
        {
            InitializeComponent();
        }

        public frmDepensesEmployes(int noEmploye) : this()
        {
            _noEmploye = noEmploye;
            MettreAJourTitreEmploye();
        }

        private void MettreAJourTitreEmploye()
        {
            if (!_noEmploye.HasValue)
            {
                return;
            }

            var employe = monDataContext.Employes
                .Where(emp => emp.No == _noEmploye.Value)
                .Select(emp => new { emp.Prenom, emp.Nom })
                .FirstOrDefault();

            if (employe != null)
            {
                lblTitre.Text = $"Rapport des dépenses - {employe.Prenom} {employe.Nom}";
            }
        }

        private void depensesBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void frmDepensesEmployes_Load_1(object sender, EventArgs e)
        {
            MettreAJourTitreEmploye();

            var requete =
                from d in monDataContext.Depenses
                join s in monDataContext.Services on d.NoService equals s.No
                join emp in monDataContext.Employes on s.NoEmploye equals emp.No
                join ab in monDataContext.Abonnements on d.IdAbonnement equals ab.Id
                where !_noEmploye.HasValue || emp.No == _noEmploye.Value
                orderby emp.Nom, emp.Prenom, d.DateDepense
                select new
                {
                    IdAbonnement = d.DateDepense,
                    DateDepense = emp.Prenom + " " + emp.Nom,
                    NoService = s.TypeService,
                    Montant = d.Montant,
                    colAbonne = ab.Prenom + " " + ab.Nom,
                };

            depensesBindingSource.DataSource = requete.Distinct().ToList();
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}