using GestionClubsGolf.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Parties
{
    public partial class frmStatistiquesPartiesAnneeTerrain : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();

        private sealed class TerrainItem
        {
            public int No { get; set; }
            public string Nom { get; set; }
        }

        private sealed class LigneStatPartieAnneeTerrain
        {
            public string Annee { get; set; }
            public string Terrain { get; set; }
            public int NombreParties { get; set; }
            public bool EstSousTotal { get; set; }
        }

        public frmStatistiquesPartiesAnneeTerrain()
        {
            InitializeComponent();
        }

        private void frmStatistiquesPartiesAnneeTerrain_Load(object sender, EventArgs e)
        {
            ChargerFiltres();
            ChargerStatistiques();
        }

        private void ChargerFiltres()
        {
            var annees = monDataContext.PartieJouees
                .Select(pj => pj.DatePartie.Year)
                .Distinct()
                .OrderByDescending(a => a)
                .Cast<object>()
                .ToList();
            annees.Insert(0, "Toutes");
            cboAnnee.DataSource = annees;

            var terrains = monDataContext.Terrains
                .OrderBy(t => t.Nom)
                .Select(t => new TerrainItem
                {
                    No = t.No,
                    Nom = t.Nom
                })
                .ToList();

            cboTerrain.ValueMember = "No";
            cboTerrain.DisplayMember = "Nom";
            cboTerrain.DataSource = terrains;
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

            int? terrainSelectionne = null;
            if (chkFiltrerTerrain.Checked && cboTerrain.SelectedItem is TerrainItem terrainItem)
            {
                terrainSelectionne = terrainItem.No;
            }

            var donneesBrutes = (
                from pj in monDataContext.PartieJouees
                join t in monDataContext.Terrains on pj.NoTerrain equals t.No
                select new
                {
                    pj.DatePartie,
                    NoTerrain = (int?)t.No,
                    NomTerrain = t.Nom
                }
            ).ToList();

            var groupesParAnnee = donneesBrutes
                .Where(x => x.DatePartie != default(DateTime))
                .Where(x => !anneeSelectionnee.HasValue || x.DatePartie.Year == anneeSelectionnee.Value)
                .Where(x => !terrainSelectionne.HasValue || (x.NoTerrain.HasValue && x.NoTerrain.Value == terrainSelectionne.Value))
                .GroupBy(x => new
                {
                    Annee = x.DatePartie.Year,
                    Terrain = string.IsNullOrWhiteSpace(x.NomTerrain) ? "Non spécifié" : x.NomTerrain
                })
                .Select(g => new
                {
                    Annee = g.Key.Annee,
                    Terrain = g.Key.Terrain,
                    NombreParties = g.Count()
                })
                .OrderByDescending(x => x.Annee)
                .ThenBy(x => x.Terrain)
                .GroupBy(x => x.Annee)
                .OrderByDescending(g => g.Key);

            var lignes = new List<LigneStatPartieAnneeTerrain>();
            int totalGeneral = 0;
            var resumeSousTotaux = new List<string>();

            foreach (var groupeAnnee in groupesParAnnee)
            {
                int sousTotalAnnee = 0;

                foreach (var item in groupeAnnee)
                {
                    lignes.Add(new LigneStatPartieAnneeTerrain
                    {
                        Annee = item.Annee.ToString(),
                        Terrain = item.Terrain,
                        NombreParties = item.NombreParties,
                        EstSousTotal = false
                    });
                    sousTotalAnnee += item.NombreParties;
                }

                lignes.Add(new LigneStatPartieAnneeTerrain
                {
                    Annee = groupeAnnee.Key.ToString(),
                    Terrain = $"Sous-total ({groupeAnnee.Key})",
                    NombreParties = sousTotalAnnee,
                    EstSousTotal = true
                });

                resumeSousTotaux.Add($"{groupeAnnee.Key} : {sousTotalAnnee}");
                totalGeneral += sousTotalAnnee;
            }

            dgvStatistiques.DataSource = lignes;

            if (dgvStatistiques.Columns["EstSousTotal"] != null)
            {
                dgvStatistiques.Columns["EstSousTotal"].Visible = false;
            }

            foreach (DataGridViewRow row in dgvStatistiques.Rows)
            {
                if (row.DataBoundItem is LigneStatPartieAnneeTerrain ligne && ligne.EstSousTotal)
                {
                    row.DefaultCellStyle.Font = new System.Drawing.Font(dgvStatistiques.Font, System.Drawing.FontStyle.Bold);
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
                }
            }

            lblSousTotaux.Text = resumeSousTotaux.Count > 0
                ? "Sous-totaux par année : " + string.Join("  |  ", resumeSousTotaux)
                : "Sous-totaux par année : aucune";

            lblTotal.Text = $"Total général : {totalGeneral}";
        }

        private void cboAnnee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated)
            {
                ChargerStatistiques();
            }
        }

        private void cboTerrain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated && chkFiltrerTerrain.Checked)
            {
                ChargerStatistiques();
            }
        }

        private void chkFiltrerTerrain_CheckedChanged(object sender, EventArgs e)
        {
            cboTerrain.Enabled = chkFiltrerTerrain.Checked;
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