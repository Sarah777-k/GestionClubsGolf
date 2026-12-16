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
    public partial class frmDepensesAnnees : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        private readonly int? _annee;

        public frmDepensesAnnees()
        {
            InitializeComponent();
        }

        public frmDepensesAnnees(int annee) : this()
        {
            _annee = annee;
            lblTitre.Text = $"Rapport des dépenses - {annee}";
        }

        private void frmDepensesAnnees_Load(object sender, EventArgs e)
        {
            if (_annee.HasValue)
            {
                lblTitre.Text = $"Rapport des dépenses - {_annee.Value}";
            }

            var requete =
                from d in monDataContext.Depenses
                join ab in monDataContext.Abonnements on d.IdAbonnement equals ab.Id
                join s in monDataContext.Services on d.NoService equals s.No
                join emp in monDataContext.Employes on s.NoEmploye equals emp.No
                where !_annee.HasValue || d.DateDepense.Year == _annee.Value
                orderby d.DateDepense.Year, ab.Nom, ab.Prenom, d.DateDepense
                select new
                {
                    Annee = d.DateDepense.Year,
                    Remarque = ab.Prenom + " " + ab.Nom,
                    Montant = d.Montant,
                    DateDepense = d.DateDepense,
                    Services = s.TypeService,
                    No = emp.Prenom + " " + emp.Nom,
                    Abonne = ab.Prenom + " " + ab.Nom
                };

            depensesBindingSource.DataSource = requete.Distinct().ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}