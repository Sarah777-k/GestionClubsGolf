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
        DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        public frmDepensesAbonnement()
        {
            InitializeComponent();
        }

        private void frmDepensesAbonnement_Load(object sender, EventArgs e)
        {
            depensesBindingSource.DataSource =
             from d in monDataContext.Depenses
             join s in monDataContext.Services on d.NoService equals s.No
             join emp in monDataContext.Employes on s.NoEmploye equals emp.No
             select new
             {
                 No = emp.Prenom + " " + emp.Nom,
                 DateDepense = d.DateDepense,
                 Services = s.TypeService,
                 Montant = d.Montant,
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
