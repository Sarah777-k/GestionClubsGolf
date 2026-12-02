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
        DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        public frmDepensesAnnees()
        {
            InitializeComponent();
        }

        private void frmDepensesAnnees_Load(object sender, EventArgs e)
        {
            depensesBindingSource.DataSource =
                from d in monDataContext.Depenses
                join ab in monDataContext.Abonnements on d.IdAbonnement equals ab.Id
                join s in monDataContext.Services on d.NoService equals s.No
                join emp in monDataContext.Employes on s.NoEmploye equals emp.No
                orderby d.DateDepense.Year, d.DateDepense
                select new
                {
                    Annee = d.DateDepense.Year,
                    Remarque = ab.Prenom + " " + ab.Nom,
                    Montant = d.Montant,
                    DateDepense = d.DateDepense,
                    Services = s.TypeService,
                    no = emp.Prenom + " " + emp.Nom
                };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmMenu menuPrincipal = new frmMenu();
            menuPrincipal.Show();
            this.Close();
        }
    }
}
