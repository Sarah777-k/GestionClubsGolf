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
        }

        private void depensesBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void frmDepensesEmployes_Load_1(object sender, EventArgs e)
        {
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
                };

            depensesBindingSource.DataSource = requete.ToList();
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (frmChoixEmploye frmChoix = new frmChoixEmploye())
            {
                frmChoix.ShowDialog();
            }
            this.Close();
        }
    }
}