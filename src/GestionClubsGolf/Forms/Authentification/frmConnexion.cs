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
using GestionClubsGolf.Forms.Commun;

namespace GestionClubsGolf.Forms.Authentification
{
    public partial class frmConnexion : Form
    {
        public frmConnexion()
        {
            InitializeComponent();
        }
        private bool _mdpVisible = false;

        private void btnAfficherMdp_Click(object sender, EventArgs e)
        {
            _mdpVisible = !_mdpVisible;
            tbMdp.PasswordChar = _mdpVisible ? '\0' : '*';
            btnAfficherMdp.Text = _mdpVisible ? "🙈" : "👁";
        }

        private void frmConnexion_Load(object sender, EventArgs e)
        {

        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            DataClasses1DataContext monDataContext = new DataClasses1DataContext();

            int noEmploye = Convert.ToInt32(nudNo.Value);
            string message = "L'utilisateur ou le mot de passe est incorrect.";

            if (!validerMdp(tbMdp.Text))
            {
                MessageBox.Show(message, "Erreur");
                return;
            }

            try
            {
                var employe = (from unEmploye in monDataContext.Employes
                               where unEmploye.No == noEmploye 
                               select unEmploye).First();

                if (employe.MotDePasse == tbMdp.Text)
                {
                    Session.employeConnecte = employe;
                    frmMenu leMenu = new frmMenu();
                    this.Hide();
                    leMenu.ShowDialog();
                    Session.employeConnecte = null;
                    nudNo.Value = 1;
                    tbMdp.Clear();
                    this.Show();
                }
                else
                {
                    MessageBox.Show(message, "Erreur");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(message,"Erreur" + ex.Message);
            }
        }

        private bool validerMdp(string mot_de_passe)
        {
            bool lettre = false;
            bool chiffre = false;
            bool autre = false;

            if (mot_de_passe.Length < 8) return false;

            foreach (char c in mot_de_passe)
            {
                if (char.IsLetter(c)) lettre = true;
                else if (char.IsDigit(c)) chiffre = true;
                else autre = true;
            }

            return lettre && chiffre && autre;
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
