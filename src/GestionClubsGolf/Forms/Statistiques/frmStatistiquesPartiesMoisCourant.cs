using GestionClubsGolf.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Parties
{
    public partial class frmStatistiquesPartiesMoisCourant : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        private readonly CultureInfo _cultureFr = new CultureInfo("fr-CA");

        private sealed class TerrainItem
        {
            public int No { get; set; }
            public string Nom { get; set; }
        }

        private sealed class LigneStatPartieMois
        {
            public int MoisNum { get; set; }
            public string Mois { get; set; }
            public string Terrain { get; set; }
            public int NombreParties { get; set; }
            public bool EstSousTotal { get; set; }
        }

        public frmStatistiquesPartiesMoisCourant()
        {
            InitializeComponent();
        }

        private void frmStatistiquesPartiesMoisCourant_Load(object sender, EventArgs e)
        {
            int anneeCourante = DateTime.Today.Year;
            lblTitre.Text = $"Parties jouées par mois ({anneeCourante}) et par terrain";
            ChargerTerrains();
            ChargerStatistiques();
        }

        private void ChargerTerrains()
        {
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

        private string NomMois(int mois)
        {
            if (mois < 1 || mois > 12)
            {
                return mois.ToString();
            }

            string nom = _cultureFr.DateTimeFormat.GetMonthName(mois);
            return char.ToUpper(nom[0], _cultureFr) + nom.Substring(1);
        }

        private void ChargerStatistiques()
        {
            int anneeCourante = DateTime.Today.Year;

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

            var groupesParMois = donneesBrutes
                .Where(x => x.DatePartie != default(DateTime))
                .Where(x => x.DatePartie.Year == anneeCourante)
                .Where(x => !terrainSelectionne.HasValue || (x.NoTerrain.HasValue && x.NoTerrain.Value == terrainSelectionne.Value))
                .GroupBy(x => new
                {
                    Mois = x.DatePartie.Month,
                    Terrain = string.IsNullOrWhiteSpace(x.NomTerrain) ? "Non spécifié" : x.NomTerrain
                })
                .Select(g => new
                {
                    Mois = g.Key.Mois,
                    Terrain = g.Key.Terrain,
                    NombreParties = g.Count()
                })
                .OrderBy(x => x.Mois)
                .ThenBy(x => x.Terrain)
                .GroupBy(x => x.Mois)
                .OrderBy(g => g.Key);

            var lignes = new List<LigneStatPartieMois>();
            int totalGeneral = 0;
            var resumeSousTotaux = new List<string>();

            foreach (var groupeMois in groupesParMois)
            {
                int sousTotalMois = 0;
                string libelleMois = NomMois(groupeMois.Key);

                foreach (var item in groupeMois)
                {
                    lignes.Add(new LigneStatPartieMois
                    {
                        MoisNum = groupeMois.Key,
                        Mois = libelleMois,
                        Terrain = item.Terrain,
                        NombreParties = item.NombreParties,
                        EstSousTotal = false
                    });
                    sousTotalMois += item.NombreParties;
                }

                lignes.Add(new LigneStatPartieMois
                {
                    MoisNum = groupeMois.Key,
                    Mois = libelleMois,
                    Terrain = $"Sous-total ({libelleMois})",
                    NombreParties = sousTotalMois,
                    EstSousTotal = true
                });

                resumeSousTotaux.Add($"{libelleMois} : {sousTotalMois}");
                totalGeneral += sousTotalMois;
            }

            dgvStatistiques.DataSource = lignes;

            if (dgvStatistiques.Columns["MoisNum"] != null)
            {
                dgvStatistiques.Columns["MoisNum"].Visible = false;
            }
            if (dgvStatistiques.Columns["EstSousTotal"] != null)
            {
                dgvStatistiques.Columns["EstSousTotal"].Visible = false;
            }

            foreach (DataGridViewRow row in dgvStatistiques.Rows)
            {
                if (row.DataBoundItem is LigneStatPartieMois ligne && ligne.EstSousTotal)
                {
                    row.DefaultCellStyle.Font = new System.Drawing.Font(dgvStatistiques.Font, System.Drawing.FontStyle.Bold);
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
                }
            }

            lblSousTotaux.Text = resumeSousTotaux.Count > 0
                ? "Sous-totaux par mois : " + string.Join("  |  ", resumeSousTotaux)
                : $"Sous-totaux par mois : aucune partie en {anneeCourante}";

            lblTotal.Text = $"Total général ({anneeCourante}) : {totalGeneral}";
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