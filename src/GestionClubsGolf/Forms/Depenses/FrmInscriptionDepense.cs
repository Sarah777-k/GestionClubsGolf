using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;
using GestionClubsGolf.Data;
using GestionClubsGolf.Forms.Commun;

namespace GestionClubsGolf.Forms.Depenses
{
    public partial class FrmInscriptionDepense : Form
    {
        public FrmInscriptionDepense()
        {
            InitializeComponent();
        }


        private void FrmInscriptionDepense_Load(object sender, EventArgs e)
        {
            DataClasses1DataContext monDataContext = new DataClasses1DataContext();
            int type = Session.employeConnecte.NoTypeEmploye;

            var abonnes = from unAbonne in monDataContext.Abonnements
                          orderby unAbonne.Nom, unAbonne.Prenom
                          select new
                          {
                              unAbonne.Id,
                              AbonneEtId = "("+unAbonne.Id+") " + unAbonne.Prenom + " " +unAbonne.Nom
                          };

            cmbAbonnes.DataSource = abonnes.ToList();
            cmbAbonnes.DisplayMember = "AbonneEtId";
            cmbAbonnes.ValueMember = "Id";

            // gerer l'acces aux types de services
            if (type == 5)
            {
                cmbService.Text = "Magasin Pro Shop";
                cmbService.Enabled = false;
            }
            else if (type == 6)
            {
                cmbService.Text = "Restaurant";
                cmbService.Enabled = false;
            }
            else if (type == 7)
            {
                cmbService.Text = "Leçon de golf";
                cmbService.Enabled = false;
            }
            else
            {
                cmbService.Items.Add("Magasin Pro Shop");
                cmbService.Items.Add("Restaurant");
                cmbService.Items.Add("Leçon de golf");
            }
        }
        string msgObligatoire = "Ce champ est obligatoire.";

        private void cmbAbonnes_Validating(object sender, CancelEventArgs e)
        {

            if (cmbAbonnes.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbAbonnes, msgObligatoire);
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(cmbAbonnes, "");
            }
        }

        private void cmbService_Validating(object sender, CancelEventArgs e)
        {
            string service = cmbService.Text.Trim();

            if (service == "")
            {
                errorProvider1.SetError(cmbService, msgObligatoire);
                e.Cancel = true;
            }
            else if (service.Length > 50)
            {
                errorProvider1.SetError(cmbService, "50 caractères maximum.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(cmbService, "");
            }
        }

        // un abonné qui ne s'est pas réabonné ne peut plus jouer au golf ni faire de dépenses
        // verifie que l'abonné est actif pr cette annee
        private bool AbonnementActif(DataClasses1DataContext leContext, string idAbonnement)
        {
            int anneeCourante = DateTime.Today.Year;

            bool nouvelAbonnement = leContext.Abonnements
                .Count(a =>a.Id == idAbonnement && a.DateAbonnement.Year == anneeCourante) > 0;

            bool renouvellement = leContext.Reabonnements
                .Count(r => r.IdAbonnement == idAbonnement && r.DateRenouvellement.Year == anneeCourante) > 0;

            return nouvelAbonnement || renouvellement;
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (this.ValidateChildren())
            {
                DataClasses1DataContext leContext = new DataClasses1DataContext();
                string idAbonnement = cmbAbonnes.SelectedValue.ToString();

                if (!AbonnementActif(leContext, idAbonnement))
                {
                    MessageBox.Show("Cet abonné n'a pas d'abonnement actif pour l'année " + DateTime.Today.Year + ".",
                                    "Abonnement inactif", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string typeService = cmbService.Text.Trim();
                int noEmploye = Session.employeConnecte.No;

                // chercher le service de cet employe et obtenir null s'il n'existe pas
                Services leService = (from unService in leContext.Services
                                      where unService.TypeService == typeService && unService.NoEmploye == noEmploye
                                      select unService).FirstOrDefault();

                // si le service n'existe pas le creer et le preparer pour l'insertion
                if (leService == null)
                {
                    var tousLesNosServices = from unService in leContext.Services
                                             select unService.No;

                    int noService = tousLesNosServices.Max() + 1;

                    leService = new Services
                    {
                        No = noService,
                        TypeService = typeService,
                        NoEmploye = noEmploye
                    };

                    leContext.Services.InsertOnSubmit(leService);
                }

                // numero de la nouvelle depense
                var tousLesNosDepenses = from uneDepense in leContext.Depenses
                                         select uneDepense.No;

                int noDepense = tousLesNosDepenses.Max() + 1;

                // creer la depense liee au service
                GestionClubsGolf.Data.Depenses nouvelleDepense = new GestionClubsGolf.Data.Depenses
                {
                    No = noDepense,
                    IdAbonnement = idAbonnement,
                    DateDepense = DateTime.Today,
                    Montant = nudMontant.Value,
                    NoService = leService.No,
                    Remarque = tbRemarque.Text.Trim() == "" ? null : tbRemarque.Text.Trim()
                };

                leContext.Depenses.InsertOnSubmit(nouvelleDepense);

                // enregistrer le tout dans une meme transaction
                using (var porteeTransaction = new TransactionScope())
                {
                    try
                    {
                        leContext.SubmitChanges();
                        porteeTransaction.Complete();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Impossible de modifier la base de données");
                        return;
                    }
                }

                // si ca reussit ouvre les infos
                FrmInfoDepense leInfo = new FrmInfoDepense();
                leInfo.noDepense = noDepense;
                leInfo.ShowDialog();

                this.Close();
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
