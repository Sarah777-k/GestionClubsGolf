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
        DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        public frmDepensesEmployes()
        {
            InitializeComponent();
        }



        private void depensesBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void frmDepensesEmployes_Load_1(object sender, EventArgs e)
        {
            depensesBindingSource.DataSource =
             from d in monDataContext.Depenses
             join s in monDataContext.Services on d.NoService equals s.No
             join emp in monDataContext.Employes on s.NoEmploye equals emp.No
             join ab in monDataContext.Abonnements on d.IdAbonnement equals ab.Id
             orderby emp.Nom, emp.Prenom, d.DateDepense
             select new
             {
                 No = d.No,
                 IdAbonnement = d.DateDepense,
                 DateDepense = emp.Prenom + " " + emp.Nom,
                 NoService = s.TypeService,
                 Montant = d.Montant,
                 Abonnements = d.IdAbonnement,
                 Remarque = d.Remarque
             };
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            frmMenu menuPrincipal = new frmMenu();
            menuPrincipal.Show();
            this.Close();
        }
    }
}
