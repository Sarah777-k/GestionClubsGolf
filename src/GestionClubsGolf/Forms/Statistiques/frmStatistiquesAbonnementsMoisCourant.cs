using GestionClubsGolf.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Abonnements
{
    public partial class frmStatistiquesAbonnementsMoisCourant : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        private readonly CultureInfo _cultureFr = new CultureInfo("fr-CA");

        private sealed class TypeAbonnementItem
        {
            public int No { get; set; }
            public string Description { get; set; }
        }

        private sealed class LigneStatMois
        {
            public int MoisNum { get; set; }
            public string Mois { get; set; }
            public string TypeAbonnement { get; set; }
            public int NombreAbonnes { get; set; }
            public bool EstSousTotal { get; set; }
        }

        public frmStatistiquesAbonnementsMoisCourant()
        {
            InitializeComponent();
        }

        private void frmStatistiquesAbonnementsMoisCourant_Load(object sender, EventArgs e)
        {
            int anneeCourante = DateTime.Today.Year;
            lblTitre.Text = $"Abonnements par mois ({anneeCourante}) et par type d'abonnement";
            ChargerTypes();
            ChargerStatistiques();
        }

        private void ChargerTypes()
        {
            var types = monDataContext.TypesAbonnement
                .OrderBy(ta => ta.Description)
                .Select(ta => new TypeAbonnementItem
                {
                    No = ta.No,
                    Description = ta.Description
                })
                .ToList();

            cboTypeAbonnement.ValueMember = "No";
            cboTypeAbonnement.DisplayMember = "Description";
            cboTypeAbonnement.DataSource = types;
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

            int? typeSelectionne = null;
            if (chkFiltrerType.Checked && cboTypeAbonnement.SelectedItem is TypeAbonnementItem typeItem)
            {
                typeSelectionne = typeItem.No;
            }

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

            var groupesParMois = donneesBrutes
                .Where(x => x.DateAbonnement != default(DateTime))
                .Where(x => x.DateAbonnement.Year == anneeCourante)
                .Where(x => !typeSelectionne.HasValue || (x.NoType.HasValue && x.NoType.Value == typeSelectionne.Value))
                .GroupBy(x => new
                {
                    Mois = x.DateAbonnement.Month,
                    TypeAbonnement = string.IsNullOrWhiteSpace(x.TypeDescription) ? "Non spécifié" : x.TypeDescription
                })
                .Select(g => new
                {
                    Mois = g.Key.Mois,
                    TypeAbonnement = g.Key.TypeAbonnement,
                    NombreAbonnes = g.Count()
                })
                .OrderBy(x => x.Mois)
                .ThenBy(x => x.TypeAbonnement)
                .GroupBy(x => x.Mois)
                .OrderBy(g => g.Key);

            var lignes = new List<LigneStatMois>();
            int totalGeneral = 0;
            var resumeSousTotaux = new List<string>();

            foreach (var groupeMois in groupesParMois)
            {
                int sousTotalMois = 0;
                string libelleMois = NomMois(groupeMois.Key);

                foreach (var item in groupeMois)
                {
                    lignes.Add(new LigneStatMois
                    {
                        MoisNum = groupeMois.Key,
                        Mois = libelleMois,
                        TypeAbonnement = item.TypeAbonnement,
                        NombreAbonnes = item.NombreAbonnes,
                        EstSousTotal = false
                    });
                    sousTotalMois += item.NombreAbonnes;
                }

                lignes.Add(new LigneStatMois
                {
                    MoisNum = groupeMois.Key,
                    Mois = libelleMois,
                    TypeAbonnement = $"Sous-total ({libelleMois})",
                    NombreAbonnes = sousTotalMois,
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
                if (row.DataBoundItem is LigneStatMois ligne && ligne.EstSousTotal)
                {
                    row.DefaultCellStyle.Font = new System.Drawing.Font(dgvStatistiques.Font, System.Drawing.FontStyle.Bold);
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
                }
            }

            lblSousTotaux.Text = resumeSousTotaux.Count > 0
                ? "Sous-totaux par mois : " + string.Join("  |  ", resumeSousTotaux)
                : $"Sous-totaux par mois : aucun abonnement en {anneeCourante}";

            lblTotal.Text = $"Total général ({anneeCourante}) : {totalGeneral}";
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