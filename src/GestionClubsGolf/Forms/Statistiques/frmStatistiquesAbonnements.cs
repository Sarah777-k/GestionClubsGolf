using GestionClubsGolf.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Abonnements
{
    public partial class frmStatistiquesAbonnements : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        private sealed class LigneStatAbonnement
        {
            public string Annee { get; set; }
            public string TypeAbonnement { get; set; }
            public int NombreAbonnes { get; set; }
            public bool EstSousTotal { get; set; }
        }

        public frmStatistiquesAbonnements()
        {
            InitializeComponent();
        }

        private void frmStatistiquesAbonnements_Load(object sender, EventArgs e)
        {
            ChargerFiltres();
            ChargerStatistiques();
        }

        private void ChargerFiltres()
        {
            var annees = monDataContext.Abonnements
                .Select(ab => ab.DateAbonnement.Year)
                .Distinct()
                .OrderByDescending(a => a)
                .Cast<object>()
                .ToList();
            annees.Insert(0, "Toutes");
            cboAnnee.DataSource = annees;

            var types = monDataContext.TypesAbonnement
                .OrderBy(ta => ta.Description)
                .Select(ta => new { ta.No, ta.Description })
                .ToList();
            cboTypeAbonnement.DisplayMember = "Description";
            cboTypeAbonnement.ValueMember = "No";
            cboTypeAbonnement.DataSource = types;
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

            int? typeSelectionne = null;
            if (chkFiltrerType.Checked && cboTypeAbonnement.SelectedValue != null)
            {
                if (int.TryParse(cboTypeAbonnement.SelectedValue.ToString(), out int typeVal))
                {
                    typeSelectionne = typeVal;
                }
            }

            // 1. Récupération simple des données brutes depuis la base
            var donneesBrutes = (
                from ab in monDataContext.Abonnements
                join ta in monDataContext.TypesAbonnement on ab.NoTypeAbonnement equals ta.No
                select new
                {
                    ab.DateAbonnement,
                    NoType = (int?)ta.No,
                    TypeDescription = ta.Description
                }
            ).ToList();

            // 2. Filtrage et regroupement en mémoire en toute sécurité
            var groupesParAnnee = donneesBrutes
                .Where(x => x.DateAbonnement != default(DateTime))
                .Where(x => !anneeSelectionnee.HasValue || x.DateAbonnement.Year == anneeSelectionnee.Value)
                .Where(x => !typeSelectionne.HasValue || (x.NoType.HasValue && x.NoType.Value == typeSelectionne.Value))
                .GroupBy(x => new
                {
                    Annee = x.DateAbonnement.Year,
                    TypeAbonnement = string.IsNullOrWhiteSpace(x.TypeDescription) ? "Non spécifié" : x.TypeDescription
                })
                .Select(g => new
                {
                    Annee = g.Key.Annee,
                    TypeAbonnement = g.Key.TypeAbonnement,
                    NombreAbonnes = g.Count()
                })
                .OrderByDescending(x => x.Annee)
                .ThenBy(x => x.TypeAbonnement)
                .GroupBy(x => x.Annee)
                .OrderByDescending(g => g.Key);

            var lignesAffichage = new List<LigneStatAbonnement>();
            int totalGeneral = 0;
            var resumeSousTotaux = new List<string>();

            foreach (var groupeAnnee in groupesParAnnee)
            {
                int sousTotalAnnee = 0;

                foreach (var item in groupeAnnee)
                {
                    lignesAffichage.Add(new LigneStatAbonnement
                    {
                        Annee = item.Annee.ToString(),
                        TypeAbonnement = item.TypeAbonnement,
                        NombreAbonnes = item.NombreAbonnes,
                        EstSousTotal = false
                    });
                    sousTotalAnnee += item.NombreAbonnes;
                }

                lignesAffichage.Add(new LigneStatAbonnement
                {
                    Annee = groupeAnnee.Key.ToString(),
                    TypeAbonnement = $"Sous-total ({groupeAnnee.Key})",
                    NombreAbonnes = sousTotalAnnee,
                    EstSousTotal = true
                });

                resumeSousTotaux.Add($"{groupeAnnee.Key} : {sousTotalAnnee}");
                totalGeneral += sousTotalAnnee;
            }

            dgvStatistiques.DataSource = lignesAffichage;

            if (dgvStatistiques.Columns["EstSousTotal"] != null)
            {
                dgvStatistiques.Columns["EstSousTotal"].Visible = false;
            }

            foreach (DataGridViewRow row in dgvStatistiques.Rows)
            {
                if (row.DataBoundItem is LigneStatAbonnement ligne && ligne.EstSousTotal)
                {
                    row.DefaultCellStyle.Font = new System.Drawing.Font(dgvStatistiques.Font, System.Drawing.FontStyle.Bold);
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
                }
            }

            lblSousTotaux.Text = resumeSousTotaux.Count > 0
                ? "Sous-totaux par année : " + string.Join("  |  ", resumeSousTotaux)
                : "Sous-totaux par année : aucun";

            lblTotal.Text = $"Total général : {totalGeneral}";
        }

        private void cboAnnee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated)
            {
                ChargerStatistiques();
            }
        }

        private void cboTypeAbonnement_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated && chkFiltrerType.Checked)
            {
                ChargerStatistiques();
            }
        }

        private void chkFiltrerType_CheckedChanged(object sender, EventArgs e)
        {
            cboTypeAbonnement.Enabled = chkFiltrerType.Checked;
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