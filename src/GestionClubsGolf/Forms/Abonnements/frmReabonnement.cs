using GestionClubsGolf.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Abonnements
{
    public partial class frmReabonnement : Form
    {
        DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        public frmReabonnement()
        {
            InitializeComponent();
        }
        private void frmReabonnement_Load(object sender, EventArgs e)
        {
            // charger les id d'abonnement et son nom dsans la combobox
            cboAbonnement.DataSource = monDataContext.Abonnements.ToList();
            cboAbonnement.DisplayMember = "Id";
            cboAbonnement.ValueMember = "Id";

            cboAbonnement.SelectedIndex = -1;
        }
    }
}
