using GestionClubsGolf.Data;
using GestionClubsGolf.Forms.Commun;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Linq;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Abonnements
{
    public partial class frmAjouterAbonnement : Form
    {
        DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        // conserver les enfants avant l'enregistrement
        private DataTable enfantsSaisis = new DataTable();
        private int etapeActuelle = 1;
        private int derniereEtape = 1;
        public frmAjouterAbonnement()
        {
            InitializeComponent();
        }
        //gestion de l'affichage des étapes
        private void AfficherEtape()
        {
            pnlPrincipal.Visible = (etapeActuelle == 1);
            pnlConjoint.Visible = (etapeActuelle == 2);
            pnlEnfants.Visible = (etapeActuelle == 3);

            if (etapeActuelle == 1)
                pnlPrincipal.BringToFront();
            else if (etapeActuelle == 2)
                pnlConjoint.BringToFront();
            else
                pnlEnfants.BringToFront();

            btnPrecedent.Enabled = (etapeActuelle > 1);
            btnPrecedent.Visible = (etapeActuelle > 1);
            btnMenu.Visible =(etapeActuelle == 1);

            btnSuivant.Visible = (etapeActuelle < derniereEtape);
            btnEnregistrer.Visible = (etapeActuelle == derniereEtape);
        }
        private void frmAjouterAbonnement_Load(object sender, EventArgs e)
        {

            // charger les types d'abonnement
            cboTypeAbonnement.DataSource = monDataContext.TypesAbonnement.ToList();
            cboTypeAbonnement.DisplayMember = "Description";
            cboTypeAbonnement.ValueMember = "No";
            // charger les provinces
            cboProvince.DataSource = monDataContext.Provinces.ToList();
            cboProvince.DisplayMember = "Nom";
            cboProvince.ValueMember = "Id";
            //init les selects
            cboProvince.SelectedIndex = -1;
            cboTypeAbonnement.SelectedIndex = -1;

            // initialiser les enfants
            InitialiserGrilleEnfants();
            //charger les etapes du formulaire
            etapeActuelle = 1;
            derniereEtape = 1;
            AfficherEtape();
            // bloquer l'enregistrement sans type choisi
            btnEnregistrer.Enabled = false;
        }

        //comment déterminer la dernière étape selom le type d'abonnement choisi + afficher le nombre d'enfants requis pour les types 4 à 6
        private void cboTypeAbonnement_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboTypeAbonnement.SelectedValue == null)
                return;

            int type = Convert.ToInt32(cboTypeAbonnement.SelectedValue);

            // determiner la derniere etape
            if (type <= 2)
                derniereEtape = 1;
            else if (type == 3)
                derniereEtape = 2;
            else
                derniereEtape = 3;

            // afficher le nombre d'enfants seulement pour le type 6
            nudNombreEnfants.Visible = (type == 6);
            lblNombreEnfants.Visible = (type == 6);

            // vider les enfants si le type d'abonnement change
            enfantsSaisis.Rows.Clear();

            // actualiser le compteur d'enfants
            if (type >= 4)
            {
                lblCompteurEnfants.Text =
                    "Enfants ajoutes : 0 / " + NombreEnfantsRequis();
            }
            else
            {
                lblCompteurEnfants.Text = "";
            }

            // revenir a la premiere etape
            etapeActuelle = 1;

            // autoriser l'enregistrement
            btnEnregistrer.Enabled = true;

            AfficherEtape();
        
        }
        //changer le texte du compteur d'enfants lorsque le nombre d'enfants requis change pour le type 6
        private void nudNombreEnfants_ValueChanged(object sender, EventArgs e)
        {
            lblCompteurEnfants.Text =
                "Enfants ajoutés : " +
                enfantsSaisis.Rows.Count +
                " / " +
                NombreEnfantsRequis();
        }
        private void InitialiserGrilleEnfants()
        {
            // creer les colonnes
            enfantsSaisis.Columns.Add("Nom", typeof(string));
            enfantsSaisis.Columns.Add("Prenom", typeof(string));
            enfantsSaisis.Columns.Add("Sexe", typeof(string));
            enfantsSaisis.Columns.Add("DateNaissance", typeof(DateTime));
            enfantsSaisis.Columns.Add("Remarque", typeof(string));

            // afficher les enfants dans la grille
            dgvEnfants.DataSource = enfantsSaisis;

            dgvEnfants.ReadOnly = true;
            dgvEnfants.AllowUserToAddRows = false;
            dgvEnfants.AllowUserToDeleteRows = false;
            dgvEnfants.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEnfants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvEnfants.Columns["DateNaissance"].DefaultCellStyle.Format = "yyyy-MM-dd";
        }
        private int NombreEnfantsRequis()
        {
            if (cboTypeAbonnement.SelectedIndex < 0)
                return 0;

            int type = Convert.ToInt32(cboTypeAbonnement.SelectedValue);

            if (type == 4)
                return 1;

            if (type == 5)
                return 2;

            if (type == 6)
                return (int)nudNombreEnfants.Value;

            return 0;
        }
        private void btnAjouterEnfant_Click(object sender, EventArgs e)
        {
            int nombreRequis = NombreEnfantsRequis();

            // verifier le nombre maximum
            if (enfantsSaisis.Rows.Count >= nombreRequis)
            {
                MessageBox.Show("Le nombre d'enfants requis est déjà atteint.");
                return;
            }

            // valider les informations de l'enfant
            if (!ValiderEnfant())
                return;

            // ajouter l'enfant temporairement
            enfantsSaisis.Rows.Add(
                txtNomEnfant.Text.Trim(),
                txtPrenomEnfant.Text.Trim(),
                cboSexeEnfant.SelectedItem.ToString(),
                dtpNaissanceEnfant.Value.Date,
                txtRemarqueEnfant.Text.Trim()
            );

            // vider les champs
            txtNomEnfant.Clear();
            txtPrenomEnfant.Clear();
            cboSexeEnfant.SelectedIndex = -1;
            dtpNaissanceEnfant.Value = DateTime.Today;
            txtRemarqueEnfant.Clear();

            // actualiser le compteur
            lblCompteurEnfants.Text =
                "Enfants ajoutés : " + enfantsSaisis.Rows.Count + " / " + nombreRequis;
        }
        private bool ValiderPrincipal()
        {
            bool valide = true;

            errMessage.Clear();

            // verifier le nom
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                errMessage.SetError(txtNom, "Le nom est obligatoire.");
                valide = false;
            }

            // verifier le prenom
            if (string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                errMessage.SetError(txtPrenom, "Le prénom est obligatoire.");
                valide = false;
            }

            // verifier le sexe
            if (cboSexe.SelectedIndex == -1)
            {
                errMessage.SetError(cboSexe, "Sélectionnez le sexe.");
                valide = false;
            }

            // verifier la province
            if (cboProvince.SelectedIndex == -1)
            {
                errMessage.SetError(cboProvince, "Sélectionnez une province.");
                valide = false;
            }

            // verifier le type d'abonnement
            int type = 0;

            if (cboTypeAbonnement.SelectedIndex == -1 ||
                cboTypeAbonnement.SelectedValue == null ||
                !int.TryParse(cboTypeAbonnement.SelectedValue.ToString(), out type))
            {
                errMessage.SetError(cboTypeAbonnement,
                    "Sélectionnez un type d'abonnement.");
                valide = false;
            }

            // verifier le numero civique
            if (nudNoCivique.Value < 1)
            {
                errMessage.SetError(nudNoCivique,
                    "Le numéro civique doit être supérieur à zéro.");
                valide = false;
            }

            // verifier la rue
            if (string.IsNullOrWhiteSpace(txtRue.Text))
            {
                errMessage.SetError(txtRue, "L'adresse est obligatoire.");
                valide = false;
            }

            // verifier la ville
            if (string.IsNullOrWhiteSpace(txtVille.Text))
            {
                errMessage.SetError(txtVille, "La ville est obligatoire.");
                valide = false;
            }

            // verifier le code postal
            if (!mtbCodePostal.MaskCompleted)
            {
                errMessage.SetError(mtbCodePostal,
                    "Le code postal doit contenir 6 caractères.");
                valide = false;
            }

            // verifier le telephone
            if (!mtbTelephone.MaskCompleted)
            {
                errMessage.SetError(mtbTelephone,
                    "Le téléphone doit contenir 10 chiffres.");
                valide = false;
            }

            // verifier le cellulaire seulement s'il est rempli
            if (mtbCellulaire.MaskedTextProvider.AssignedEditPositionCount > 0 &&
                !mtbCellulaire.MaskCompleted)
            {
                errMessage.SetError(mtbCellulaire,
                    "Le cellulaire doit contenir 10 chiffres.");
                valide = false;
            }

            // verifier le courriel
            if (string.IsNullOrWhiteSpace(txtCourriel.Text) ||
                !System.Text.RegularExpressions.Regex.IsMatch(
                    txtCourriel.Text.Trim(),
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errMessage.SetError(txtCourriel,
                    "Entrez une adresse courriel valide.");
                valide = false;
            }

            // verifier la date de naissance
            DateTime naissance = dtpDateNaissance.Value.Date;

            if (naissance > DateTime.Today)
            {
                errMessage.SetError(dtpDateNaissance,
                    "La date de naissance ne peut pas être dans le futur.");
                valide = false;
            }
            else if (type == 2 &&
                     naissance > DateTime.Today.AddYears(-60))
            {
                errMessage.SetError(dtpDateNaissance,
                    "L'abonné doit avoir au moins 60 ans pour l'abonnement Âge d'or.");
                valide = false;
            }
            else if (type != 0 && type != 2 &&
                     naissance > DateTime.Today.AddYears(-18))
            {
                errMessage.SetError(dtpDateNaissance,
                    "L'abonné doit avoir au moins 18 ans.");
                valide = false;
            }

            return valide;
        }
        private bool ValiderConjoint()
        {
            bool valide = true;

            // effacer les anciennes erreurs du conjoint
            errMessage.SetError(txtNomConjoint, "");
            errMessage.SetError(txtPrenomConjoint, "");
            errMessage.SetError(cboSexeConjoint, "");
            errMessage.SetError(dtpNaissanceConjoint, "");

            // verifier le nom
            if (string.IsNullOrWhiteSpace(txtNomConjoint.Text))
            {
                errMessage.SetError(txtNomConjoint, "Le nom est obligatoire.");
                valide = false;
            }

            // verifier le prenom
            if (string.IsNullOrWhiteSpace(txtPrenomConjoint.Text))
            {
                errMessage.SetError(txtPrenomConjoint, "Le prénom est obligatoire.");
                valide = false;
            }

            // verifier le sexe
            if (cboSexeConjoint.SelectedIndex == -1)
            {
                errMessage.SetError(cboSexeConjoint, "Sélectionnez le sexe.");
                valide = false;
            }

            // verifier la date de naissance
            DateTime naissance = dtpNaissanceConjoint.Value.Date;

            if (naissance > DateTime.Today)
            {
                errMessage.SetError(dtpNaissanceConjoint,
                    "La date de naissance ne peut pas être dans le futur.");
                valide = false;
            }
            else if (naissance > DateTime.Today.AddYears(-18))
            {
                errMessage.SetError(dtpNaissanceConjoint,
                    "Le conjoint doit avoir au moins 18 ans.");
                valide = false;
            }

            return valide;
        }
        private bool ValiderEnfant()
        {
            bool valide = true;

            // effacer les anciennes erreurs de l'enfant
            errMessage.SetError(txtNomEnfant, "");
            errMessage.SetError(txtPrenomEnfant, "");
            errMessage.SetError(cboSexeEnfant, "");
            errMessage.SetError(dtpNaissanceEnfant, "");

            // verifier le nom
            if (string.IsNullOrWhiteSpace(txtNomEnfant.Text))
            {
                errMessage.SetError(txtNomEnfant, "Le nom est obligatoire.");
                valide = false;
            }

            // verifier le prenom
            if (string.IsNullOrWhiteSpace(txtPrenomEnfant.Text))
            {
                errMessage.SetError(txtPrenomEnfant, "Le prénom est obligatoire.");
                valide = false;
            }

            // verifier le sexe
            if (cboSexeEnfant.SelectedIndex == -1)
            {
                errMessage.SetError(cboSexeEnfant, "Sélectionnez le sexe.");
                valide = false;
            }

            // verifier la date de naissance
            DateTime naissance = dtpNaissanceEnfant.Value.Date;

            if (naissance > DateTime.Today)
            {
                errMessage.SetError(dtpNaissanceEnfant,
                    "La date de naissance ne peut pas être dans le futur.");
                valide = false;
            }
            else if (naissance > DateTime.Today.AddYears(-1))
            {
                errMessage.SetError(dtpNaissanceEnfant,
                    "L'enfant doit avoir plus de 0 an.");
                valide = false;
            }
            else if (naissance <= DateTime.Today.AddYears(-18))
            {
                errMessage.SetError(dtpNaissanceEnfant,
                    "L'enfant doit avoir moins de 18 ans.");
                valide = false;
            }

            return valide;
        }
        private void GenererIds(out string idAbonnement, out string idConjoint, out List<string> idsEnfants)
        {
            // recuperer les identifiants existants avec linq
            var identifiants = monDataContext.Abonnements
                .Select(a => a.Id)
                .ToList();

            int prochainNumero = 1;

            // trouver le prochain numero
            foreach (string id in identifiants)
            {
                Match resultat = Regex.Match(id, @"(\d+)P$");

                if (!resultat.Success)
                    throw new Exception("Identifiant invalide : " + id);

                int numero = int.Parse(resultat.Groups[1].Value);

                if (numero >= prochainNumero)
                    prochainNumero = numero + 1;
            }

            // generer l'identifiant principal
            string baseId = txtNom.Text.Trim() + prochainNumero;

            idAbonnement = baseId + "P";

            int type = Convert.ToInt32(cboTypeAbonnement.SelectedValue);

            // generer l'identifiant du conjoint
            idConjoint = null;

            if (type >= 3)
            {
                idConjoint = baseId + cboSexeConjoint.Text + "0";
            }

            // generer les identifiants des enfants
            idsEnfants = new List<string>();

            if (type >= 4)
            {
                for (int i = 1; i <= enfantsSaisis.Rows.Count; i++)
                {
                    idsEnfants.Add(baseId + "E" + i);
                }
            }
        }
        private void btnSuivant_Click(object sender, EventArgs e)
        {
            if (etapeActuelle == 1 && !ValiderPrincipal())
                return;

            if (etapeActuelle == 2 && !ValiderConjoint())
                return;

            if (etapeActuelle < derniereEtape)
            {
                etapeActuelle++;
                AfficherEtape();
            }
        }
        private void btnPrecedent_Click(object sender, EventArgs e)
        {
            if (etapeActuelle > 1)
            {
                etapeActuelle--;
                AfficherEtape();
            }
        }
        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            // verifier l'abonne principal
            if (!ValiderPrincipal())
            {
                etapeActuelle = 1;
                AfficherEtape();
                return;
            }

            int type = Convert.ToInt32(cboTypeAbonnement.SelectedValue);

            // verifier le conjoint pour les types 3 a 6
            if (type >= 3 && !ValiderConjoint())
            {
                etapeActuelle = 2;
                AfficherEtape();
                return;
            }
            // les validations sont reussies
            // on pourra enregistrer dans sql server
            // verifier le nombre d'enfants avant l'enregistrement
            if (type >= 4 && enfantsSaisis.Rows.Count != NombreEnfantsRequis())
            {
                MessageBox.Show(
                    "Vous devez ajouter exactement " +
                    NombreEnfantsRequis() + " enfant(s)."
                );

                return;

            }
            EnregistrerAbonnement();
        }
        private void EnregistrerAbonnement()
        {
            string idAbonnement;
            string idConjoint;
            List<string> idsEnfants;

            try
            {
                // commencer une transaction avec isolation serializable
                using (var porteeTransaction = new TransactionScope(
                    TransactionScopeOption.Required,
                    new TransactionOptions
                    {
                        IsolationLevel = System.Transactions.IsolationLevel.Serializable
                    }))
                {

                    // generer le prochain identifiant avec linq
                    GenererIds(out idAbonnement, out idConjoint, out idsEnfants);
                    // creer l'objet abonnements
                    Data.Abonnements abonnement = new Data.Abonnements
                    {
                        Id = idAbonnement,
                        Nom = txtNom.Text.Trim(),
                        Prenom = txtPrenom.Text.Trim(),
                        Sexe = char.Parse(cboSexe.SelectedItem.ToString()),
                        DateNaissance = dtpDateNaissance.Value.Date,
                        NoCivique = (int)nudNoCivique.Value,
                        Rue = txtRue.Text.Trim(),
                        Ville = txtVille.Text.Trim(),
                        IdProvince = (cboProvince.SelectedValue.ToString()), 
                        CodePostal = mtbCodePostal.Text.Trim(),
                        Telephone = mtbTelephone.Text.Trim(),
                        Cellulaire = string.IsNullOrWhiteSpace(mtbCellulaire.Text) ? null : mtbCellulaire.Text.Trim(),
                        Courriel = txtCourriel.Text.Trim(),
                        NoTypeAbonnement = (int)cboTypeAbonnement.SelectedValue,
                        DateAbonnement = DateTime.Today,
                    };
                    // preparer l'ajout de l'abonne principal
                     monDataContext.Abonnements.InsertOnSubmit(abonnement);

                    int type = Convert.ToInt32(cboTypeAbonnement.SelectedValue);

                    // preparer l'ajout du conjoint si necessaire
                    if (type >= 3)
                    {
                        Data.Dependants conjoint = new Data.Dependants
                        {
                            Id = idConjoint,
                            IdAbonnement = idAbonnement,
                            Nom = txtNomConjoint.Text.Trim(),
                            Prenom = txtPrenomConjoint.Text.Trim(),
                            Sexe = char.Parse(cboSexeConjoint.SelectedItem.ToString()),
                            DateNaissance = dtpNaissanceConjoint.Value.Date,
                            Remarque = txtRemarqueConjoint.Text.Trim()
                        };

                        monDataContext.Dependants.InsertOnSubmit(conjoint);
                    }
                        // preparer l'ajout de chaque enfant
                        // ajouter les enfants pour les types 4 a 6
                        if (type >= 4)
                        {
                            for (int i = 0; i < enfantsSaisis.Rows.Count; i++)
                            {
                                DataRow ligne = enfantsSaisis.Rows[i];

                                Data.Dependants enfant = new Data.Dependants
                                {
                                    Id = idsEnfants[i],
                                    IdAbonnement = idAbonnement,
                                    Nom = ligne["Nom"].ToString(),
                                    Prenom = ligne["Prenom"].ToString(),
                                    Sexe = char.Parse(ligne["Sexe"].ToString()),
                                    DateNaissance = (DateTime)ligne["DateNaissance"],
                                    Remarque = ligne["Remarque"].ToString()
                                };

                                monDataContext.Dependants.InsertOnSubmit(enfant);
                            }
                        }
                    // envoyer tous les ajouts a sql server
                    monDataContext.SubmitChanges(
                        ConflictMode.ContinueOnConflict);

                    // confirmer la transaction
                    porteeTransaction.Complete();
                }

                // afficher la reussite apres la transaction
                MessageBox.Show("L'abonnement a été enregistre avec succés.");
                this.Close();

            }
            catch (ChangeConflictException)
            {
                // gerer les conflits linq to sql
                monDataContext = new DataClasses1DataContext();

                MessageBox.Show(
                    "Conflit d'accès concurrentiel. " +
                    "Les données ont ete modifiées par un autre utilisateur.");
            }
            catch (SqlException ex)
            {
                // abandonner les insertions en attente
                monDataContext = new DataClasses1DataContext();

                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "Cet identifiant existe déjà. " +
                        "Veuillez recommencer l'enregistrement.");
                }
                else
                {
                    MessageBox.Show("Erreur SQL : " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                // abandonner les insertions en attente
                monDataContext = new DataClasses1DataContext();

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
