using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionClubsGolf.Data;

namespace GestionClubsGolf.Forms.Employes
{
    public partial class frmGestionEmployes : Form
    {
        public frmGestionEmployes()
        {
            InitializeComponent();
        }

        DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        private void frmGestionEmployes_Load(object sender, EventArgs e)
        {
            employesBindingSource.DataSource = from unEmploye in monDataContext.Employes
                                               orderby unEmploye.No
                                               select unEmploye;
        }
    }
}
