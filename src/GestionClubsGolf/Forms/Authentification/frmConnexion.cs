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

namespace GestionClubsGolf.Forms.Authentification
{
    public partial class frmConnexion : Form
    {
        public frmConnexion()
        {
            InitializeComponent();
        }
        DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        private void frmConnexion_Load(object sender, EventArgs e)
        {


        }
    }
}
