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
    public partial class frmGestionAbonnes : Form
    {
        private DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        public frmGestionAbonnes()
        {
            InitializeComponent();
        }

        private void frmGestionAbonnes_Load(object sender, EventArgs e)
        {
            // charger les types d'abonnement
            typesAbonnementBindingSource.DataSource =   monDataContext.TypesAbonnement.ToList();
            // charger les abonnes avec linq to sql
            var listeAbonnes = monDataContext.Abonnements.ToList();
            // lier les donnees au bindingsource
            abonnementsBindingSource.DataSource = listeAbonnes;

            // afficher les abonnes dans la grille
            dgvAbonnes.AutoGenerateColumns = false;
            dgvAbonnes.DataSource = abonnementsBindingSource;
            // charger les provinces
            cboProvince.DisplayMember = "Nom";
            cboProvince.ValueMember = "Id";
            cboProvince.DataSource = monDataContext.Provinces.ToList();
            cboProvince.DropDownStyle = ComboBoxStyle.DropDownList;

            // configurer les champs masques
            mtbCodePostal.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            mtbTelephone.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            mtbCellulaire.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;

            // relier les champs a l'abonne selectionne
            // adresse
            txtRue.DataBindings.Add("Text",
                abonnementsBindingSource, "Rue", true,
                DataSourceUpdateMode.OnValidation);

            txtVille.DataBindings.Add("Text",
                abonnementsBindingSource, "Ville", true,
                DataSourceUpdateMode.OnValidation);

            cboProvince.DataBindings.Add("SelectedValue",
                abonnementsBindingSource, "IdProvince", true,
                DataSourceUpdateMode.OnValidation);

            mtbCodePostal.DataBindings.Add("Text",
                abonnementsBindingSource, "CodePostal", true,
                DataSourceUpdateMode.OnValidation);

            // contact
            mtbTelephone.DataBindings.Add("Text",
                abonnementsBindingSource, "Telephone", true,
                DataSourceUpdateMode.OnValidation);

            mtbCellulaire.DataBindings.Add("Text",
                abonnementsBindingSource, "Cellulaire", true,
                DataSourceUpdateMode.OnValidation);

            txtCourriel.DataBindings.Add("Text",
                abonnementsBindingSource, "Courriel", true,
                DataSourceUpdateMode.OnValidation);

            txtRemarque.DataBindings.Add("Text",
                abonnementsBindingSource, "Remarque", true,
                DataSourceUpdateMode.OnValidation);

            
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {

        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {

        }

        private void btnMenu_Click(object sender, EventArgs e)
        {

        }
    }
}
