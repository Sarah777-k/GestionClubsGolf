using GestionClubsGolf.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace GestionClubsGolf.Forms.Depenses
{
    public partial class frmStatistiquesDepensesMoisCourant : Form
    {
        private readonly DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        private readonly CultureInfo _cultureFr = new CultureInfo("fr-CA");

        private sealed class AbonnementItem
        {
            public string Id { get; set; }
            public string Libelle { get; set; }
        }

        private sealed class LigneStatDepenseMois
        {
            public int MoisNum { get; set; }
            public string Mois { get; set; }
            public string Abonnement { get; set; }
            public int NombreDepenses { get; set; }
            public decimal TotalDepenses { get; set; }
            public bool EstSousTotal { get; set; }
        }

        public frmStatistiquesDepensesMoisCourant()
        {
            InitializeComponent();
        }

        private void frmStatistiquesDepensesMoisCourant_Load(object sender, EventArgs e)
        {
            int anneeCourante = DateTime.Today.Year;
            lblTitre.Text = $"Dépenses par mois ({anneeCourante}) et par abonnement";
            ChargerAbonnements();
            ChargerStatistiques();
        }

        private void ChargerAbonnements()
        {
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

            var groupesParMois = donneesBrutes
                .Where(x => x.DateDepense != default(DateTime))
                .Where(x => x.DateDepense.Year == anneeCourante)
                .Where(x => string.IsNullOrEmpty(abonnementSelectionne) || x.Id == abonnementSelectionne)
                .GroupBy(x => new
                {
                    Mois = x.DateDepense.Month,
                    IdAbonnement = x.Id,
                    Libelle = x.Libelle
                })
                .Select(g => new
                {
                    Mois = g.Key.Mois,
                    Abonnement = g.Key.Libelle,
                    NombreDepenses = g.Count(),
                    TotalDepenses = g.Sum(x => x.Montant)
                })
                .OrderBy(x => x.Mois)
                .ThenBy(x => x.Abonnement)
                .GroupBy(x => x.Mois)
                .OrderBy(g => g.Key);

            var lignes = new List<LigneStatDepenseMois>();
            decimal totalGeneral = 0m;
            var resumeSousTotaux = new List<string>();

            foreach (var groupeMois in groupesParMois)
            {
                decimal sousTotalMois = 0m;
                string libelleMois = NomMois(groupeMois.Key);

                foreach (var item in groupeMois)
                {
                    lignes.Add(new LigneStatDepenseMois
                    {
                        MoisNum = groupeMois.Key,
                        Mois = libelleMois,
                        Abonnement = item.Abonnement,
                        NombreDepenses = item.NombreDepenses,
                        TotalDepenses = item.TotalDepenses,
                        EstSousTotal = false
                    });
                    sousTotalMois += item.TotalDepenses;
                }

                lignes.Add(new LigneStatDepenseMois
                {
                    MoisNum = groupeMois.Key,
                    Mois = libelleMois,
                    Abonnement = $"Sous-total ({libelleMois})",
                    NombreDepenses = groupeMois.Sum(x => x.NombreDepenses),
                    TotalDepenses = sousTotalMois,
                    EstSousTotal = true
                });

                resumeSousTotaux.Add($"{libelleMois} : {sousTotalMois:C2}");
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
            if (dgvStatistiques.Columns["TotalDepenses"] != null)
            {
                dgvStatistiques.Columns["TotalDepenses"].DefaultCellStyle.Format = "C2";
            }

            foreach (DataGridViewRow row in dgvStatistiques.Rows)
            {
                if (row.DataBoundItem is LigneStatDepenseMois ligne && ligne.EstSousTotal)
                {
                    row.DefaultCellStyle.Font = new System.Drawing.Font(dgvStatistiques.Font, System.Drawing.FontStyle.Bold);
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
                }
            }

            lblSousTotaux.Text = resumeSousTotaux.Count > 0
                ? "Sous-totaux par mois : " + string.Join("  |  ", resumeSousTotaux)
                : $"Sous-totaux par mois : aucune dépense en {anneeCourante}";

            lblTotal.Text = $"Total général ({anneeCourante}) : {totalGeneral:C2}";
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