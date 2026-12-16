using GestionClubsGolf.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Depenses
{
    public partial class frmStatistiquesDepensesAnneeAbonnement : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        private sealed class AbonnementItem
        {
            public string Id { get; set; }
            public string Libelle { get; set; }
        }

        private sealed class LigneStatDepenseAnnee
        {
            public string Annee { get; set; }
            public string Abonnement { get; set; }
            public int NombreDepenses { get; set; }
            public decimal TotalDepenses { get; set; }
            public bool EstSousTotal { get; set; }
        }

        public frmStatistiquesDepensesAnneeAbonnement()
        {
            InitializeComponent();
        }

        private void frmStatistiquesDepensesAnneeAbonnement_Load(object sender, EventArgs e)
        {
            ChargerFiltres();
            ChargerStatistiques();
        }

        private void ChargerFiltres()
        {
            var annees = monDataContext.Depenses
                .Select(d => d.DateDepense.Year)
                .Distinct()
                .OrderByDescending(a => a)
                .Cast<object>()
                .ToList();
            annees.Insert(0, "Toutes");
            cboAnnee.DataSource = annees;

            var abonnements = monDataContext.Abonnements
                .OrderBy(ab => ab.Nom)
                .ThenBy(ab => ab.Prenom)
                .ThenBy(ab => ab.Id)
                .Select(ab => new AbonnementItem
                {
                    Id = ab.Id,
                    Libelle = ab.Prenom + " " + ab.Nom + " (" + ab.Id + ")"
                })
                .Distinct()
                .ToList();

            cboAbonnement.ValueMember = "Id";
            cboAbonnement.DisplayMember = "Libelle";
            cboAbonnement.DataSource = abonnements;
        }

        private void ChargerStatistiques()
        {
            int? anneeSelectionnee = null;
            if (cboAnnee.SelectedItem != null && cboAnnee.SelectedItem.ToString() != "Toutes")
            {
                if (int.TryParse(cboAnnee.SelectedItem.ToString(), out int anneeVal))
                {
                    anneeSelectionnee = anneeVal;
                }
            }

            string abonnementSelectionne = null;
            if (chkFiltrerAbonnement.Checked && cboAbonnement.SelectedItem is AbonnementItem aboItem)
            {
                abonnementSelectionne = aboItem.Id;
            }

            var donneesBrutes = (
                from d in monDataContext.Depenses
                join ab in monDataContext.Abonnements on d.IdAbonnement equals ab.Id
                select new
                {
                    d.DateDepense,
                    ab.Id,
                    Libelle = ab.Prenom + " " + ab.Nom + " (" + ab.Id + ")",
                    d.Montant
                }
            ).ToList();

            var groupesParAnnee = donneesBrutes
                .Where(x => x.DateDepense != default(DateTime))
                .Where(x => !anneeSelectionnee.HasValue || x.DateDepense.Year == anneeSelectionnee.Value)
                .Where(x => string.IsNullOrEmpty(abonnementSelectionne) || x.Id == abonnementSelectionne)
                .GroupBy(x => new
                {
                    Annee = x.DateDepense.Year,
                    IdAbonnement = x.Id,
                    Libelle = x.Libelle
                })
                .Select(g => new
                {
                    Annee = g.Key.Annee,
                    Abonnement = g.Key.Libelle,
                    NombreDepenses = g.Count(),
                    TotalDepenses = g.Sum(x => x.Montant)
                })
                .OrderByDescending(x => x.Annee)
                .ThenBy(x => x.Abonnement)
                .GroupBy(x => x.Annee)
                .OrderByDescending(g => g.Key);

            var lignes = new List<LigneStatDepenseAnnee>();
            decimal totalGeneral = 0m;
            var resumeSousTotaux = new List<string>();

            foreach (var groupeAnnee in groupesParAnnee)
            {
                decimal sousTotalAnnee = 0m;

                foreach (var item in groupeAnnee)
                {
                    lignes.Add(new LigneStatDepenseAnnee
                    {
                        Annee = item.Annee.ToString(),
                        Abonnement = item.Abonnement,
                        NombreDepenses = item.NombreDepenses,
                        TotalDepenses = item.TotalDepenses,
                        EstSousTotal = false
                    });
                    sousTotalAnnee += item.TotalDepenses;
                }

                lignes.Add(new LigneStatDepenseAnnee
                {
                    Annee = groupeAnnee.Key.ToString(),
                    Abonnement = $"Sous-total ({groupeAnnee.Key})",
                    NombreDepenses = groupeAnnee.Sum(x => x.NombreDepenses),
                    TotalDepenses = sousTotalAnnee,
                    EstSousTotal = true
                });

                resumeSousTotaux.Add($"{groupeAnnee.Key} : {sousTotalAnnee:C2}");
                totalGeneral += sousTotalAnnee;
            }

            dgvStatistiques.DataSource = lignes;

            if (dgvStatistiques.Columns["EstSousTotal"] != null)
            {
                dgvStatistiques.Columns["EstSousTotal"].Visible = false;
            }
            if (dgvStatistiques.Columns["TotalDepenses"] != null)
            {
                dgvStatistiques.Columns["TotalDepenses"].DefaultCellStyle.Format = "C2";
            }

            foreach (DataGridViewRow row in dgvStatistiques.Rows)
            {
                if (row.DataBoundItem is LigneStatDepenseAnnee ligne && ligne.EstSousTotal)
                {
                    row.DefaultCellStyle.Font = new System.Drawing.Font(dgvStatistiques.Font, System.Drawing.FontStyle.Bold);
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
                }
            }

            lblSousTotaux.Text = resumeSousTotaux.Count > 0
                ? "Sous-totaux par année : " + string.Join("  |  ", resumeSousTotaux)
                : "Sous-totaux par année : aucune";

            lblTotal.Text = $"Total général : {totalGeneral:C2}";
        }

        private void cboAnnee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated)
            {
                ChargerStatistiques();
            }
        }

        private void cboAbonnement_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated && chkFiltrerAbonnement.Checked)
            {
                ChargerStatistiques();
            }
        }

        private void chkFiltrerAbonnement_CheckedChanged(object sender, EventArgs e)
        {
            cboAbonnement.Enabled = chkFiltrerAbonnement.Checked;
            if (IsHandleCreated)
            {
                ChargerStatistiques();
            }
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}