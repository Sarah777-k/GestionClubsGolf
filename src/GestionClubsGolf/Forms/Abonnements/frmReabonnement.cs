using GestionClubsGolf.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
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
            cboAbonnement.SelectedIndex = -1;
            chargerAbonnementsAdmissibles();
        }
        private void chargerAbonnementsAdmissibles()
        {
            using (var contexte = new DataClasses1DataContext())
            {
                // recuperer les abonnements avec linq to sql
                var abonnements = contexte.Abonnements
                    .Select(a => new
                    {
                        a.Id,
                        a.Nom,
                        a.Prenom,
                        a.DateAbonnement
                    })
                    .ToList();

                // recuperer les dates de renouvellement avec linq to sql
                var renouvellements = contexte.Reabonnements
                    .Select(r => new
                    {
                        r.IdAbonnement,
                        r.DateRenouvellement
                    })
                    .ToList();

                // filtrer les abonnements admissibles
                var admissibles = abonnements
                    .Where(a =>
                    {
                        var dates = renouvellements
                            .Where(r => r.IdAbonnement == a.Id)
                            .Select(r => r.DateRenouvellement)
                            .ToList();

                        // derniere date connue ou date de l'abonnement initial
                        DateTime derniereDate = dates.Count > 0
                            ? dates.Max()
                            : a.DateAbonnement;

                        bool unAnEcoule = DateTime.Today >=
                            derniereDate.Date.AddYears(1);

                        bool dejaRenouveleCetteAnnee = dates.Any(d =>
                            d.Year == DateTime.Today.Year);

                        return unAnEcoule && !dejaRenouveleCetteAnnee;
                    })
                    .OrderBy(a => a.Nom)
                    .ThenBy(a => a.Prenom)
                    .Select(a => new
                    {
                        a.Id,
                        Affichage = a.Id + " - " +
                            a.Prenom.Trim() + " " + a.Nom.Trim()
                    })
                    .ToList();

                cboAbonnement.DataSource = admissibles;
                cboAbonnement.DisplayMember = "Affichage";
                cboAbonnement.ValueMember = "Id";
                cboAbonnement.SelectedIndex = -1;

                if (admissibles.Count == 0)
                {
                    btnEnregistrer.Enabled = false;
                    MessageBox.Show("Aucun abonnement ne peut etre renouvele aujourd'hui.");
                    this.Close();
                }
                else
                {
                    btnEnregistrer.Enabled = true;
                }
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            errMessage.Clear();

            // verifier qu'un abonnement est selectionne
            if (cboAbonnement.SelectedIndex == -1 ||
                cboAbonnement.SelectedValue == null)
            {
                errMessage.SetError(cboAbonnement,
                    "Selectionnez un abonnement a renouveler.");
                return;
            }
            EnregistrerReabonnement();
        }

        private void EnregistrerReabonnement()
        {
            if (cboAbonnement.SelectedValue == null)
            {
                MessageBox.Show("Sélectionnez un abonnement.");
                return;
            }

            string idAbonnement = cboAbonnement.SelectedValue.ToString();
            DateTime dateDuJour = DateTime.Today;

            try
            {
                //Gestion de la transaction pour éviter les conflits d'accès simultanés:
                //*employe A renouvelle un abonnement, employe B tente de renouveler le meme abonnement en meme temps*
                //la transaction de B ne doit pas enregistrer un deuxieme renouvellement non admissible
                //elle peut être refusee par la revérification ou échouer sur un conflit SQL
                //dans les deux cas, on affiche un message et on actualise la liste
                // commencer la transaction
                using (var porteeTransaction = new TransactionScope(
                    TransactionScopeOption.Required,
                    new TransactionOptions
                    {
                        IsolationLevel = System.Transactions.IsolationLevel.Serializable //aide à protéger la vérification et l'insertion contre les opérations simultanée
                    }))
                {
                    using (var contexte = new DataClasses1DataContext())
                    {
                        // verifier que l'abonnement existe
                        var abonnement = contexte.Abonnements
                            .SingleOrDefault(a => a.Id == idAbonnement);
                        if (abonnement == null)
                        {
                            throw new InvalidOperationException(
                                "Cet abonnement n'existe plus.");
                        }
                        // recuperer la derniere date de renouvellement
                        DateTime? derniereDate = contexte.Reabonnements
                            .Where(r => r.IdAbonnement == idAbonnement)
                            .Select(r => (DateTime?)r.DateRenouvellement)
                            .Max();

                        // prendre la date d'abonnement si aucun renouvellement
                        DateTime dateReference = derniereDate ??
                            abonnement.DateAbonnement;

                        // verifier si un an est ecoule
                        if (dateDuJour < dateReference.Date.AddYears(1))
                        {
                            throw new InvalidOperationException(
                                "Cet abonnement ne peut pas encore être renouvelé.");
                        }

                        // creer le reabonnement
                        Reabonnements reabonnement = new Reabonnements
                        {
                            IdAbonnement = idAbonnement,
                            DateRenouvellement = dateDuJour,
                            Remarque = string.IsNullOrWhiteSpace(txtRemarque.Text)
                                ? null
                                : txtRemarque.Text.Trim()
                        };

                        // preparer l'insertion
                        contexte.Reabonnements.InsertOnSubmit(reabonnement);

                        // enregistrer avec linq to sql
                        contexte.SubmitChanges();
                    }
                    // confirmer la transaction
                    porteeTransaction.Complete();
                }

                MessageBox.Show(
                    "Le réabonnement a été enregistré avec succès.",
                    "Confirmation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Réabonnement refusé");
                chargerAbonnementsAdmissibles();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 1205)
                {
                    MessageBox.Show(
                        "Un conflit d'accès est survenu. Veuillez réessayer.");
                }
                else if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "Ce réabonnement existe déjà.");
                }
                else
                {
                    MessageBox.Show("Erreur SQL : " + ex.Message);
                }

                chargerAbonnementsAdmissibles();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de l'enregistrement : " + ex.Message);
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
