namespace GestionClubsGolf.Forms.Commun
{
    partial class frmMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblConnecteEnTantQue = new System.Windows.Forms.Label();
            this.gbAbonnes = new System.Windows.Forms.GroupBox();
            this.btnMajAbonnes = new System.Windows.Forms.Button();
            this.btnReabonnement = new System.Windows.Forms.Button();
            this.btnAbonnement = new System.Windows.Forms.Button();
            this.gbActivites = new System.Windows.Forms.GroupBox();
            this.btnInscriptionDepense = new System.Windows.Forms.Button();
            this.btnPartiesJouees = new System.Windows.Forms.Button();
            this.gbAdmin = new System.Windows.Forms.GroupBox();
            this.btnPrixDepensesObligatoires = new System.Windows.Forms.Button();
            this.btnGestionEmployes = new System.Windows.Forms.Button();
            this.gbRapports = new System.Windows.Forms.GroupBox();
            this.btnRapportDepensesAnnee = new System.Windows.Forms.Button();
            this.btnRapportDepensesAbonnement = new System.Windows.Forms.Button();
            this.btnRapportDepensesEmploye = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.btnDeconnexion = new System.Windows.Forms.Button();
            this.gpStats = new System.Windows.Forms.GroupBox();
            this.btnStats = new System.Windows.Forms.Button();
            this.gbAbonnes.SuspendLayout();
            this.gbActivites.SuspendLayout();
            this.gbAdmin.SuspendLayout();
            this.gbRapports.SuspendLayout();
            this.gpStats.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblConnecteEnTantQue
            // 
            this.lblConnecteEnTantQue.AutoSize = true;
            this.lblConnecteEnTantQue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblConnecteEnTantQue.Location = new System.Drawing.Point(43, 23);
            this.lblConnecteEnTantQue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConnecteEnTantQue.Name = "lblConnecteEnTantQue";
            this.lblConnecteEnTantQue.Size = new System.Drawing.Size(230, 28);
            this.lblConnecteEnTantQue.TabIndex = 0;
            this.lblConnecteEnTantQue.Text = "Connecté en tant que...";
            // 
            // gbAbonnes
            // 
            this.gbAbonnes.Controls.Add(this.btnMajAbonnes);
            this.gbAbonnes.Controls.Add(this.btnReabonnement);
            this.gbAbonnes.Controls.Add(this.btnAbonnement);
            this.gbAbonnes.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbAbonnes.Location = new System.Drawing.Point(48, 82);
            this.gbAbonnes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbAbonnes.Name = "gbAbonnes";
            this.gbAbonnes.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbAbonnes.Size = new System.Drawing.Size(491, 98);
            this.gbAbonnes.TabIndex = 1;
            this.gbAbonnes.TabStop = false;
            this.gbAbonnes.Text = "Abonnés";
            // 
            // btnMajAbonnes
            // 
            this.btnMajAbonnes.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMajAbonnes.Location = new System.Drawing.Point(137, 62);
            this.btnMajAbonnes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnMajAbonnes.Name = "btnMajAbonnes";
            this.btnMajAbonnes.Size = new System.Drawing.Size(216, 28);
            this.btnMajAbonnes.TabIndex = 2;
            this.btnMajAbonnes.Text = "Mise à jour des abonnés";
            this.btnMajAbonnes.UseVisualStyleBackColor = true;
            // 
            // btnReabonnement
            // 
            this.btnReabonnement.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReabonnement.Location = new System.Drawing.Point(263, 26);
            this.btnReabonnement.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnReabonnement.Name = "btnReabonnement";
            this.btnReabonnement.Size = new System.Drawing.Size(183, 28);
            this.btnReabonnement.TabIndex = 1;
            this.btnReabonnement.Text = "Réabonnement";
            this.btnReabonnement.UseVisualStyleBackColor = true;
            this.btnReabonnement.Click += new System.EventHandler(this.btnReabonnement_Click);
            // 
            // btnAbonnement
            // 
            this.btnAbonnement.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbonnement.Location = new System.Drawing.Point(39, 26);
            this.btnAbonnement.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAbonnement.Name = "btnAbonnement";
            this.btnAbonnement.Size = new System.Drawing.Size(183, 28);
            this.btnAbonnement.TabIndex = 0;
            this.btnAbonnement.Text = "Abonnement";
            this.btnAbonnement.UseVisualStyleBackColor = true;
            this.btnAbonnement.Click += new System.EventHandler(this.btnAbonnement_Click);
            // 
            // gbActivites
            // 
            this.gbActivites.Controls.Add(this.btnInscriptionDepense);
            this.gbActivites.Controls.Add(this.btnPartiesJouees);
            this.gbActivites.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbActivites.Location = new System.Drawing.Point(48, 201);
            this.gbActivites.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbActivites.Name = "gbActivites";
            this.gbActivites.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbActivites.Size = new System.Drawing.Size(491, 98);
            this.gbActivites.TabIndex = 2;
            this.gbActivites.TabStop = false;
            this.gbActivites.Text = "Activités";
            // 
            // btnInscriptionDepense
            // 
            this.btnInscriptionDepense.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInscriptionDepense.Location = new System.Drawing.Point(263, 41);
            this.btnInscriptionDepense.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnInscriptionDepense.Name = "btnInscriptionDepense";
            this.btnInscriptionDepense.Size = new System.Drawing.Size(183, 28);
            this.btnInscriptionDepense.TabIndex = 2;
            this.btnInscriptionDepense.Text = "Inscription dépense";
            this.btnInscriptionDepense.UseVisualStyleBackColor = true;
            // 
            // btnPartiesJouees
            // 
            this.btnPartiesJouees.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPartiesJouees.Location = new System.Drawing.Point(39, 41);
            this.btnPartiesJouees.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPartiesJouees.Name = "btnPartiesJouees";
            this.btnPartiesJouees.Size = new System.Drawing.Size(183, 28);
            this.btnPartiesJouees.TabIndex = 1;
            this.btnPartiesJouees.Text = "Parties jouées";
            this.btnPartiesJouees.UseVisualStyleBackColor = true;
            // 
            // gbAdmin
            // 
            this.gbAdmin.Controls.Add(this.btnPrixDepensesObligatoires);
            this.gbAdmin.Controls.Add(this.btnGestionEmployes);
            this.gbAdmin.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbAdmin.Location = new System.Drawing.Point(48, 326);
            this.gbAdmin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbAdmin.Name = "gbAdmin";
            this.gbAdmin.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbAdmin.Size = new System.Drawing.Size(491, 98);
            this.gbAdmin.TabIndex = 3;
            this.gbAdmin.TabStop = false;
            this.gbAdmin.Text = "Administration";
            // 
            // btnPrixDepensesObligatoires
            // 
            this.btnPrixDepensesObligatoires.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrixDepensesObligatoires.Location = new System.Drawing.Point(263, 42);
            this.btnPrixDepensesObligatoires.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPrixDepensesObligatoires.Name = "btnPrixDepensesObligatoires";
            this.btnPrixDepensesObligatoires.Size = new System.Drawing.Size(183, 28);
            this.btnPrixDepensesObligatoires.TabIndex = 3;
            this.btnPrixDepensesObligatoires.Text = "Prix et dépenses obligatoires";
            this.btnPrixDepensesObligatoires.UseVisualStyleBackColor = true;
            // 
            // btnGestionEmployes
            // 
            this.btnGestionEmployes.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGestionEmployes.Location = new System.Drawing.Point(39, 42);
            this.btnGestionEmployes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGestionEmployes.Name = "btnGestionEmployes";
            this.btnGestionEmployes.Size = new System.Drawing.Size(183, 28);
            this.btnGestionEmployes.TabIndex = 2;
            this.btnGestionEmployes.Text = "Gestion des employés";
            this.btnGestionEmployes.UseVisualStyleBackColor = true;
            this.btnGestionEmployes.Click += new System.EventHandler(this.btnGestionEmployes_Click);
            // 
            // gbRapports
            // 
            this.gbRapports.Controls.Add(this.btnRapportDepensesAnnee);
            this.gbRapports.Controls.Add(this.btnRapportDepensesAbonnement);
            this.gbRapports.Controls.Add(this.btnRapportDepensesEmploye);
            this.gbRapports.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbRapports.Location = new System.Drawing.Point(48, 455);
            this.gbRapports.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbRapports.Name = "gbRapports";
            this.gbRapports.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbRapports.Size = new System.Drawing.Size(491, 98);
            this.gbRapports.TabIndex = 4;
            this.gbRapports.TabStop = false;
            this.gbRapports.Text = "Rapports";
            // 
            // btnRapportDepensesAnnee
            // 
            this.btnRapportDepensesAnnee.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRapportDepensesAnnee.Location = new System.Drawing.Point(263, 26);
            this.btnRapportDepensesAnnee.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRapportDepensesAnnee.Name = "btnRapportDepensesAnnee";
            this.btnRapportDepensesAnnee.Size = new System.Drawing.Size(183, 28);
            this.btnRapportDepensesAnnee.TabIndex = 5;
            this.btnRapportDepensesAnnee.Text = "Dépenses année";
            this.btnRapportDepensesAnnee.UseVisualStyleBackColor = true;
            this.btnRapportDepensesAnnee.Click += new System.EventHandler(this.btnRapportDepensesAnnee_Click);
            // 
            // btnRapportDepensesAbonnement
            // 
            this.btnRapportDepensesAbonnement.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRapportDepensesAbonnement.Location = new System.Drawing.Point(105, 63);
            this.btnRapportDepensesAbonnement.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRapportDepensesAbonnement.Name = "btnRapportDepensesAbonnement";
            this.btnRapportDepensesAbonnement.Size = new System.Drawing.Size(283, 28);
            this.btnRapportDepensesAbonnement.TabIndex = 4;
            this.btnRapportDepensesAbonnement.Text = "Dépenses abonnements";
            this.btnRapportDepensesAbonnement.UseVisualStyleBackColor = true;
            this.btnRapportDepensesAbonnement.Click += new System.EventHandler(this.btnRapportDepensesAbonnement_Click);
            // 
            // btnRapportDepensesEmploye
            // 
            this.btnRapportDepensesEmploye.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRapportDepensesEmploye.Location = new System.Drawing.Point(39, 27);
            this.btnRapportDepensesEmploye.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRapportDepensesEmploye.Name = "btnRapportDepensesEmploye";
            this.btnRapportDepensesEmploye.Size = new System.Drawing.Size(183, 28);
            this.btnRapportDepensesEmploye.TabIndex = 3;
            this.btnRapportDepensesEmploye.Text = "Dépenses employés";
            this.btnRapportDepensesEmploye.UseVisualStyleBackColor = true;
            this.btnRapportDepensesEmploye.Click += new System.EventHandler(this.btnRapportDepensesEmploye_Click);
            // 
            // btnQuitter
            // 
            this.btnQuitter.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitter.Location = new System.Drawing.Point(392, 731);
            this.btnQuitter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(183, 28);
            this.btnQuitter.TabIndex = 5;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // btnDeconnexion
            // 
            this.btnDeconnexion.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeconnexion.Location = new System.Drawing.Point(169, 731);
            this.btnDeconnexion.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(183, 28);
            this.btnDeconnexion.TabIndex = 6;
            this.btnDeconnexion.Text = "Se déconnecter";
            this.btnDeconnexion.UseVisualStyleBackColor = true;
            this.btnDeconnexion.Click += new System.EventHandler(this.btnDeconnexion_Click);
            // 
            // gpStats
            // 
            this.gpStats.Controls.Add(this.btnStats);
            this.gpStats.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpStats.Location = new System.Drawing.Point(48, 576);
            this.gpStats.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpStats.Name = "gpStats";
            this.gpStats.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpStats.Size = new System.Drawing.Size(491, 98);
            this.gpStats.TabIndex = 7;
            this.gpStats.TabStop = false;
            this.gpStats.Text = "Statistiques";
            // 
            // btnStats
            // 
            this.btnStats.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStats.Location = new System.Drawing.Point(157, 39);
            this.btnStats.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnStats.Name = "btnStats";
            this.btnStats.Size = new System.Drawing.Size(183, 28);
            this.btnStats.TabIndex = 4;
            this.btnStats.Text = "Statistiques";
            this.btnStats.UseVisualStyleBackColor = true;
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(587, 779);
            this.Controls.Add(this.gpStats);
            this.Controls.Add(this.btnDeconnexion);
            this.Controls.Add(this.btnQuitter);
            this.Controls.Add(this.gbActivites);
            this.Controls.Add(this.gbRapports);
            this.Controls.Add(this.gbAdmin);
            this.Controls.Add(this.gbAbonnes);
            this.Controls.Add(this.lblConnecteEnTantQue);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmMenu";
            this.Text = "Menu";
            this.Load += new System.EventHandler(this.frmMenu_Load);
            this.gbAbonnes.ResumeLayout(false);
            this.gbActivites.ResumeLayout(false);
            this.gbAdmin.ResumeLayout(false);
            this.gbRapports.ResumeLayout(false);
            this.gpStats.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblConnecteEnTantQue;
        private System.Windows.Forms.GroupBox gbAbonnes;
        private System.Windows.Forms.GroupBox gbActivites;
        private System.Windows.Forms.GroupBox gbAdmin;
        private System.Windows.Forms.GroupBox gbRapports;
        private System.Windows.Forms.Button btnAbonnement;
        private System.Windows.Forms.Button btnReabonnement;
        private System.Windows.Forms.Button btnMajAbonnes;
        private System.Windows.Forms.Button btnPartiesJouees;
        private System.Windows.Forms.Button btnInscriptionDepense;
        private System.Windows.Forms.Button btnGestionEmployes;
        private System.Windows.Forms.Button btnPrixDepensesObligatoires;
        private System.Windows.Forms.Button btnRapportDepensesAbonnement;
        private System.Windows.Forms.Button btnRapportDepensesEmploye;
        private System.Windows.Forms.Button btnQuitter;
        private System.Windows.Forms.Button btnDeconnexion;
        private System.Windows.Forms.GroupBox gpStats;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Button btnRapportDepensesAnnee;
    }
}