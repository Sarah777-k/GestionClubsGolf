namespace GestionClubsGolf.Forms.Commun
{
    partial class frmMenuStatistiques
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
            this.pnlEntete = new System.Windows.Forms.Panel();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.grpAbonnements = new System.Windows.Forms.GroupBox();
            this.btnAbonnementsAnneeType = new System.Windows.Forms.Button();
            this.btnAbonnementsMoisType = new System.Windows.Forms.Button();
            this.grpParties = new System.Windows.Forms.GroupBox();
            this.btnPartiesAnneeTerrain = new System.Windows.Forms.Button();
            this.btnPartiesMoisTerrain = new System.Windows.Forms.Button();
            this.grpDepenses = new System.Windows.Forms.GroupBox();
            this.btnDepensesAnneeAbonnement = new System.Windows.Forms.Button();
            this.btnDepensesMoisAbonnement = new System.Windows.Forms.Button();
            this.pnlBas = new System.Windows.Forms.Panel();
            this.btnRetour = new System.Windows.Forms.Button();
            this.pnlEntete.SuspendLayout();
            this.grpAbonnements.SuspendLayout();
            this.grpParties.SuspendLayout();
            this.grpDepenses.SuspendLayout();
            this.pnlBas.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlEntete
            // 
            this.pnlEntete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.pnlEntete.Controls.Add(this.lblSousTitre);
            this.pnlEntete.Controls.Add(this.lblTitre);
            this.pnlEntete.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEntete.Location = new System.Drawing.Point(0, 0);
            this.pnlEntete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlEntete.Name = "pnlEntete";
            this.pnlEntete.Size = new System.Drawing.Size(585, 55);
            this.pnlEntete.TabIndex = 5;
            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSousTitre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSousTitre.Location = new System.Drawing.Point(20, 34);
            this.lblSousTitre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(378, 15);
            this.lblSousTitre.TabIndex = 0;
            this.lblSousTitre.Text = "Accès réservé à l\'administrateur, la direction ou un propriétaire de club";
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Location = new System.Drawing.Point(18, 10);
            this.lblTitre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(219, 28);
            this.lblTitre.TabIndex = 1;
            this.lblTitre.Text = "Menu des statistiques";
            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(67)))));
            this.pnlAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccent.Location = new System.Drawing.Point(0, 55);
            this.pnlAccent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(585, 3);
            this.pnlAccent.TabIndex = 4;
            // 
            // grpAbonnements
            // 
            this.grpAbonnements.BackColor = System.Drawing.Color.White;
            this.grpAbonnements.Controls.Add(this.btnAbonnementsAnneeType);
            this.grpAbonnements.Controls.Add(this.btnAbonnementsMoisType);
            this.grpAbonnements.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpAbonnements.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(67)))));
            this.grpAbonnements.Location = new System.Drawing.Point(18, 72);
            this.grpAbonnements.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpAbonnements.Name = "grpAbonnements";
            this.grpAbonnements.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpAbonnements.Size = new System.Drawing.Size(549, 93);
            this.grpAbonnements.TabIndex = 1;
            this.grpAbonnements.TabStop = false;
            this.grpAbonnements.Text = "Abonnements";
            // 
            // btnAbonnementsAnneeType
            // 
            this.btnAbonnementsAnneeType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(67)))));
            this.btnAbonnementsAnneeType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbonnementsAnneeType.ForeColor = System.Drawing.Color.White;
            this.btnAbonnementsAnneeType.Location = new System.Drawing.Point(15, 28);
            this.btnAbonnementsAnneeType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAbonnementsAnneeType.Name = "btnAbonnementsAnneeType";
            this.btnAbonnementsAnneeType.Size = new System.Drawing.Size(252, 46);
            this.btnAbonnementsAnneeType.TabIndex = 0;
            this.btnAbonnementsAnneeType.Text = "Abonnements par année et par type";
            this.btnAbonnementsAnneeType.UseVisualStyleBackColor = false;
            this.btnAbonnementsAnneeType.Click += new System.EventHandler(this.btnAbonnementsAnneeType_Click);
            // 
            // btnAbonnementsMoisType
            // 
            this.btnAbonnementsMoisType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnAbonnementsMoisType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbonnementsMoisType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.btnAbonnementsMoisType.Location = new System.Drawing.Point(282, 28);
            this.btnAbonnementsMoisType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAbonnementsMoisType.Name = "btnAbonnementsMoisType";
            this.btnAbonnementsMoisType.Size = new System.Drawing.Size(252, 46);
            this.btnAbonnementsMoisType.TabIndex = 1;
            this.btnAbonnementsMoisType.Text = "Abonnements par mois (année courante) et par type";
            this.btnAbonnementsMoisType.UseVisualStyleBackColor = false;
            this.btnAbonnementsMoisType.Click += new System.EventHandler(this.btnAbonnementsMoisType_Click);
            // 
            // grpParties
            // 
            this.grpParties.BackColor = System.Drawing.Color.White;
            this.grpParties.Controls.Add(this.btnPartiesAnneeTerrain);
            this.grpParties.Controls.Add(this.btnPartiesMoisTerrain);
            this.grpParties.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpParties.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(67)))));
            this.grpParties.Location = new System.Drawing.Point(18, 176);
            this.grpParties.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpParties.Name = "grpParties";
            this.grpParties.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpParties.Size = new System.Drawing.Size(549, 93);
            this.grpParties.TabIndex = 2;
            this.grpParties.TabStop = false;
            this.grpParties.Text = "Parties jouées";
            // 
            // btnPartiesAnneeTerrain
            // 
            this.btnPartiesAnneeTerrain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(67)))));
            this.btnPartiesAnneeTerrain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPartiesAnneeTerrain.ForeColor = System.Drawing.Color.White;
            this.btnPartiesAnneeTerrain.Location = new System.Drawing.Point(15, 28);
            this.btnPartiesAnneeTerrain.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnPartiesAnneeTerrain.Name = "btnPartiesAnneeTerrain";
            this.btnPartiesAnneeTerrain.Size = new System.Drawing.Size(252, 46);
            this.btnPartiesAnneeTerrain.TabIndex = 0;
            this.btnPartiesAnneeTerrain.Text = "Parties jouées par année et par terrain";
            this.btnPartiesAnneeTerrain.UseVisualStyleBackColor = false;
            this.btnPartiesAnneeTerrain.Click += new System.EventHandler(this.btnPartiesAnneeTerrain_Click);
            // 
            // btnPartiesMoisTerrain
            // 
            this.btnPartiesMoisTerrain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnPartiesMoisTerrain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPartiesMoisTerrain.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.btnPartiesMoisTerrain.Location = new System.Drawing.Point(282, 28);
            this.btnPartiesMoisTerrain.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnPartiesMoisTerrain.Name = "btnPartiesMoisTerrain";
            this.btnPartiesMoisTerrain.Size = new System.Drawing.Size(252, 46);
            this.btnPartiesMoisTerrain.TabIndex = 1;
            this.btnPartiesMoisTerrain.Text = "Parties jouées par mois (année courante) et par terrain";
            this.btnPartiesMoisTerrain.UseVisualStyleBackColor = false;
            this.btnPartiesMoisTerrain.Click += new System.EventHandler(this.btnPartiesMoisTerrain_Click);
            // 
            // grpDepenses
            // 
            this.grpDepenses.BackColor = System.Drawing.Color.White;
            this.grpDepenses.Controls.Add(this.btnDepensesAnneeAbonnement);
            this.grpDepenses.Controls.Add(this.btnDepensesMoisAbonnement);
            this.grpDepenses.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDepenses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(67)))));
            this.grpDepenses.Location = new System.Drawing.Point(18, 280);
            this.grpDepenses.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpDepenses.Name = "grpDepenses";
            this.grpDepenses.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpDepenses.Size = new System.Drawing.Size(549, 93);
            this.grpDepenses.TabIndex = 3;
            this.grpDepenses.TabStop = false;
            this.grpDepenses.Text = "Dépenses";
            // 
            // btnDepensesAnneeAbonnement
            // 
            this.btnDepensesAnneeAbonnement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(67)))));
            this.btnDepensesAnneeAbonnement.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDepensesAnneeAbonnement.ForeColor = System.Drawing.Color.White;
            this.btnDepensesAnneeAbonnement.Location = new System.Drawing.Point(15, 28);
            this.btnDepensesAnneeAbonnement.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDepensesAnneeAbonnement.Name = "btnDepensesAnneeAbonnement";
            this.btnDepensesAnneeAbonnement.Size = new System.Drawing.Size(252, 46);
            this.btnDepensesAnneeAbonnement.TabIndex = 0;
            this.btnDepensesAnneeAbonnement.Text = "Dépenses par année et par abonnement";
            this.btnDepensesAnneeAbonnement.UseVisualStyleBackColor = false;
            this.btnDepensesAnneeAbonnement.Click += new System.EventHandler(this.btnDepensesAnneeAbonnement_Click);
            // 
            // btnDepensesMoisAbonnement
            // 
            this.btnDepensesMoisAbonnement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnDepensesMoisAbonnement.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDepensesMoisAbonnement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.btnDepensesMoisAbonnement.Location = new System.Drawing.Point(282, 28);
            this.btnDepensesMoisAbonnement.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDepensesMoisAbonnement.Name = "btnDepensesMoisAbonnement";
            this.btnDepensesMoisAbonnement.Size = new System.Drawing.Size(252, 46);
            this.btnDepensesMoisAbonnement.TabIndex = 1;
            this.btnDepensesMoisAbonnement.Text = "Dépenses par mois (année courante) et par abonnement";
            this.btnDepensesMoisAbonnement.UseVisualStyleBackColor = false;
            this.btnDepensesMoisAbonnement.Click += new System.EventHandler(this.btnDepensesMoisAbonnement_Click);
            // 
            // pnlBas
            // 
            this.pnlBas.BackColor = System.Drawing.Color.White;
            this.pnlBas.Controls.Add(this.btnRetour);
            this.pnlBas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBas.Location = new System.Drawing.Point(0, 387);
            this.pnlBas.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlBas.Name = "pnlBas";
            this.pnlBas.Size = new System.Drawing.Size(585, 52);
            this.pnlBas.TabIndex = 0;
            // 
            // btnRetour
            // 
            this.btnRetour.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.btnRetour.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRetour.ForeColor = System.Drawing.Color.White;
            this.btnRetour.Location = new System.Drawing.Point(462, 11);
            this.btnRetour.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(105, 31);
            this.btnRetour.TabIndex = 0;
            this.btnRetour.Text = "Menu";
            this.btnRetour.UseVisualStyleBackColor = false;
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);
            // 
            // frmMenuStatistiques
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(585, 439);
            this.Controls.Add(this.pnlBas);
            this.Controls.Add(this.grpDepenses);
            this.Controls.Add(this.grpParties);
            this.Controls.Add(this.grpAbonnements);
            this.Controls.Add(this.pnlAccent);
            this.Controls.Add(this.pnlEntete);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmMenuStatistiques";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu des statistiques";
            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            this.grpAbonnements.ResumeLayout(false);
            this.grpParties.ResumeLayout(false);
            this.grpDepenses.ResumeLayout(false);
            this.pnlBas.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.GroupBox grpAbonnements;
        private System.Windows.Forms.Button btnAbonnementsAnneeType;
        private System.Windows.Forms.Button btnAbonnementsMoisType;
        private System.Windows.Forms.GroupBox grpParties;
        private System.Windows.Forms.Button btnPartiesAnneeTerrain;
        private System.Windows.Forms.Button btnPartiesMoisTerrain;
        private System.Windows.Forms.GroupBox grpDepenses;
        private System.Windows.Forms.Button btnDepensesAnneeAbonnement;
        private System.Windows.Forms.Button btnDepensesMoisAbonnement;
        private System.Windows.Forms.Panel pnlBas;
        private System.Windows.Forms.Button btnRetour;
    }
}