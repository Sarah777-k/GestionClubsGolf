namespace GestionClubsGolf.Forms.Depenses
{
    partial class frmStatistiquesDepensesAnneeAbonnement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Drawing.Color fondApp = System.Drawing.Color.FromArgb(241, 245, 249);
            System.Drawing.Color carteBlanche = System.Drawing.Color.White;
            System.Drawing.Color champDoux = System.Drawing.Color.FromArgb(248, 250, 252);
            System.Drawing.Color marineFonce = System.Drawing.Color.FromArgb(15, 23, 42);
            System.Drawing.Color texteDoux = System.Drawing.Color.FromArgb(51, 65, 85);
            System.Drawing.Color vertGolf = System.Drawing.Color.FromArgb(22, 101, 52);
            System.Drawing.Color selectionVert = System.Drawing.Color.FromArgb(220, 252, 231);
            System.Drawing.Color boutonSecondaire = System.Drawing.Color.FromArgb(226, 232, 240);

            this.lblTitre = new System.Windows.Forms.Label();
            this.grpFiltres = new System.Windows.Forms.GroupBox();
            this.lblAnnee = new System.Windows.Forms.Label();
            this.cboAnnee = new System.Windows.Forms.ComboBox();
            this.chkFiltrerAbonnement = new System.Windows.Forms.CheckBox();
            this.cboAbonnement = new System.Windows.Forms.ComboBox();
            this.grpResultats = new System.Windows.Forms.GroupBox();
            this.dgvStatistiques = new System.Windows.Forms.DataGridView();
            this.lblSousTotaux = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.pnlBas = new System.Windows.Forms.Panel();
            this.btnRetour = new System.Windows.Forms.Button();

            this.grpFiltres.SuspendLayout();
            this.grpResultats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatistiques)).BeginInit();
            this.pnlBas.SuspendLayout();
            this.SuspendLayout();

            // lblTitre
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitre.ForeColor = marineFonce;
            this.lblTitre.Location = new System.Drawing.Point(24, 16);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(440, 25);
            this.lblTitre.Text = "Dépenses par année et par abonnement";

            // grpFiltres
            this.grpFiltres.BackColor = carteBlanche;
            this.grpFiltres.Controls.Add(this.lblAnnee);
            this.grpFiltres.Controls.Add(this.cboAnnee);
            this.grpFiltres.Controls.Add(this.chkFiltrerAbonnement);
            this.grpFiltres.Controls.Add(this.cboAbonnement);
            this.grpFiltres.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFiltres.ForeColor = vertGolf;
            this.grpFiltres.Location = new System.Drawing.Point(24, 54);
            this.grpFiltres.Name = "grpFiltres";
            this.grpFiltres.Size = new System.Drawing.Size(752, 92);
            this.grpFiltres.TabIndex = 1;
            this.grpFiltres.TabStop = false;
            this.grpFiltres.Text = "Filtres";

            // lblAnnee
            this.lblAnnee.AutoSize = true;
            this.lblAnnee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnnee.ForeColor = texteDoux;
            this.lblAnnee.Location = new System.Drawing.Point(20, 28);
            this.lblAnnee.Name = "lblAnnee";
            this.lblAnnee.Size = new System.Drawing.Size(50, 16);
            this.lblAnnee.Text = "Année";

            // cboAnnee
            this.cboAnnee.BackColor = champDoux;
            this.cboAnnee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAnnee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboAnnee.ForeColor = texteDoux;
            this.cboAnnee.Location = new System.Drawing.Point(20, 48);
            this.cboAnnee.Name = "cboAnnee";
            this.cboAnnee.Size = new System.Drawing.Size(180, 24);
            this.cboAnnee.SelectedIndexChanged += new System.EventHandler(this.cboAnnee_SelectedIndexChanged);

            // chkFiltrerAbonnement
            this.chkFiltrerAbonnement.AutoSize = true;
            this.chkFiltrerAbonnement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkFiltrerAbonnement.ForeColor = texteDoux;
            this.chkFiltrerAbonnement.Location = new System.Drawing.Point(236, 28);
            this.chkFiltrerAbonnement.Name = "chkFiltrerAbonnement";
            this.chkFiltrerAbonnement.Size = new System.Drawing.Size(175, 20);
            this.chkFiltrerAbonnement.Text = "Filtrer par abonnement";
            this.chkFiltrerAbonnement.CheckedChanged += new System.EventHandler(this.chkFiltrerAbonnement_CheckedChanged);

            // cboAbonnement
            this.cboAbonnement.BackColor = champDoux;
            this.cboAbonnement.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAbonnement.Enabled = false;
            this.cboAbonnement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboAbonnement.ForeColor = texteDoux;
            this.cboAbonnement.Location = new System.Drawing.Point(236, 48);
            this.cboAbonnement.Name = "cboAbonnement";
            this.cboAbonnement.Size = new System.Drawing.Size(492, 24);
            this.cboAbonnement.SelectedIndexChanged += new System.EventHandler(this.cboAbonnement_SelectedIndexChanged);

            // grpResultats
            this.grpResultats.BackColor = carteBlanche;
            this.grpResultats.Controls.Add(this.dgvStatistiques);
            this.grpResultats.Controls.Add(this.lblSousTotaux);
            this.grpResultats.Controls.Add(this.lblTotal);
            this.grpResultats.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpResultats.ForeColor = vertGolf;
            this.grpResultats.Location = new System.Drawing.Point(24, 160);
            this.grpResultats.Name = "grpResultats";
            this.grpResultats.Size = new System.Drawing.Size(752, 356);
            this.grpResultats.TabIndex = 2;
            this.grpResultats.TabStop = false;
            this.grpResultats.Text = "Répartition, sous-totaux et total";

            // dgvStatistiques
            this.dgvStatistiques.AllowUserToAddRows = false;
            this.dgvStatistiques.AllowUserToDeleteRows = false;
            this.dgvStatistiques.AlternatingRowsDefaultCellStyle.BackColor = champDoux;
            this.dgvStatistiques.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStatistiques.BackgroundColor = champDoux;
            this.dgvStatistiques.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStatistiques.ColumnHeadersDefaultCellStyle.BackColor = marineFonce;
            this.dgvStatistiques.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvStatistiques.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvStatistiques.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStatistiques.DefaultCellStyle.BackColor = carteBlanche;
            this.dgvStatistiques.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvStatistiques.DefaultCellStyle.ForeColor = texteDoux;
            this.dgvStatistiques.DefaultCellStyle.SelectionBackColor = selectionVert;
            this.dgvStatistiques.DefaultCellStyle.SelectionForeColor = marineFonce;
            this.dgvStatistiques.EnableHeadersVisualStyles = false;
            this.dgvStatistiques.Location = new System.Drawing.Point(16, 28);
            this.dgvStatistiques.Name = "dgvStatistiques";
            this.dgvStatistiques.ReadOnly = true;
            this.dgvStatistiques.RowHeadersWidth = 45;
            this.dgvStatistiques.RowTemplate.Height = 26;
            this.dgvStatistiques.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStatistiques.Size = new System.Drawing.Size(720, 260);

            // lblSousTotaux
            this.lblSousTotaux.AutoSize = true;
            this.lblSousTotaux.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSousTotaux.ForeColor = vertGolf;
            this.lblSousTotaux.Location = new System.Drawing.Point(16, 298);
            this.lblSousTotaux.Name = "lblSousTotaux";
            this.lblSousTotaux.Size = new System.Drawing.Size(200, 16);
            this.lblSousTotaux.Text = "Sous-totaux par année :";

            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = marineFonce;
            this.lblTotal.Location = new System.Drawing.Point(16, 322);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(180, 20);
            this.lblTotal.Text = "Total général : 0,00 $";

            // pnlBas
            this.pnlBas.BackColor = carteBlanche;
            this.pnlBas.Controls.Add(this.btnRetour);
            this.pnlBas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBas.Location = new System.Drawing.Point(0, 528);
            this.pnlBas.Name = "pnlBas";
            this.pnlBas.Size = new System.Drawing.Size(800, 64);

            // btnRetour
            this.btnRetour.BackColor = boutonSecondaire;
            this.btnRetour.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetour.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRetour.ForeColor = marineFonce;
            this.btnRetour.Location = new System.Drawing.Point(636, 12);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(140, 38);
            this.btnRetour.Text = "Retour au menu";
            this.btnRetour.UseVisualStyleBackColor = false;
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);

            // frmStatistiquesDepensesAnneeAbonnement
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = fondApp;
            this.ClientSize = new System.Drawing.Size(800, 592);
            this.Controls.Add(this.pnlBas);
            this.Controls.Add(this.grpResultats);
            this.Controls.Add(this.grpFiltres);
            this.Controls.Add(this.lblTitre);
            this.Name = "frmStatistiquesDepensesAnneeAbonnement";
            this.Text = "Dépenses par année et par abonnement";
            this.Load += new System.EventHandler(this.frmStatistiquesDepensesAnneeAbonnement_Load);

            this.grpFiltres.ResumeLayout(false);
            this.grpFiltres.PerformLayout();
            this.grpResultats.ResumeLayout(false);
            this.grpResultats.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatistiques)).EndInit();
            this.pnlBas.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.GroupBox grpFiltres;
        private System.Windows.Forms.Label lblAnnee;
        private System.Windows.Forms.ComboBox cboAnnee;
        private System.Windows.Forms.CheckBox chkFiltrerAbonnement;
        private System.Windows.Forms.ComboBox cboAbonnement;
        private System.Windows.Forms.GroupBox grpResultats;
        private System.Windows.Forms.DataGridView dgvStatistiques;
        private System.Windows.Forms.Label lblSousTotaux;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel pnlBas;
        private System.Windows.Forms.Button btnRetour;
    }
}