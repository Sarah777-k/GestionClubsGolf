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
        public frmDepensesAnnees()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmMenu menuPrincipal = new frmMenu();
            menuPrincipal.Show();
            this.Close();
        }
    }
}
