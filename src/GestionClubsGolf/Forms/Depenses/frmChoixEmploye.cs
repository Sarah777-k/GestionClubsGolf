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

namespace GestionClubsGolf.Forms.Depenses
{
    public partial class frmChoixEmploye : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        public frmChoixEmploye()
        {
            InitializeComponent();
        }

        private void frmChoixEmploye_Load(object sender, EventArgs e)
        {
            var employes = monDataContext.Employes
                .OrderBy(emp => emp.Nom)
                .ThenBy(emp => emp.Prenom)
                .Select(emp => new
                {
                    emp.No,
                    NomComplet = emp.Prenom + " " + emp.Nom
                })
                .Distinct()
                .ToList();

            cmbEmploye.DisplayMember = "NomComplet";
            cmbEmploye.ValueMember = "No";
            cmbEmploye.DataSource = employes;

            if (cmbEmploye.Items.Count > 0)
            {
                cmbEmploye.SelectedIndex = 0;
            }
        }

        private void cmbEmploye_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void btnAfficher_Click(object sender, EventArgs e)
        {
            if (cmbEmploye.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un employé.");
                return;
            }

            int noEmploye = Convert.ToInt32(cmbEmploye.SelectedValue);

            this.Hide();
            using (frmDepensesEmployes frmRapport = new frmDepensesEmployes(noEmploye))
            {
                frmRapport.ShowDialog();
            }

            if (!this.IsDisposed)
            {
                this.Show();
            }
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}