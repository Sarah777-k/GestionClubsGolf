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
            this.lblConnecteEnTantQue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConnecteEnTantQue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.lblConnecteEnTantQue.Location = new System.Drawing.Point(24, 18);
            this.lblConnecteEnTantQue.Name = "lblConnecteEnTantQue";
            this.lblConnecteEnTantQue.Size = new System.Drawing.Size(230, 28);
            this.lblConnecteEnTantQue.TabIndex = 0;
            this.lblConnecteEnTantQue.Text = "Connecté en tant que...";
            // 
            // gbAbonnes
            // 
            this.gbAbonnes.BackColor = System.Drawing.Color.White;
            this.gbAbonnes.Controls.Add(this.btnMajAbonnes);
            this.gbAbonnes.Controls.Add(this.btnReabonnement);
            this.gbAbonnes.Controls.Add(this.btnAbonnement);
            this.gbAbonnes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbAbonnes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.gbAbonnes.Location = new System.Drawing.Point(24, 52);
            this.gbAbonnes.Name = "gbAbonnes";
            this.gbAbonnes.Size = new System.Drawing.Size(432, 114);
            this.gbAbonnes.TabIndex = 1;
            this.gbAbonnes.TabStop = false;
            this.gbAbonnes.Text = "Abonnés";
            // 
            // btnMajAbonnes
            // 
            this.btnMajAbonnes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnMajAbonnes.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnMajAbonnes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMajAbonnes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMajAbonnes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.btnMajAbonnes.Location = new System.Drawing.Point(18, 68);
            this.btnMajAbonnes.Name = "btnMajAbonnes";
            this.btnMajAbonnes.Size = new System.Drawing.Size(396, 32);
            this.btnMajAbonnes.TabIndex = 2;
            this.btnMajAbonnes.Text = "Mise à jour des abonnés";
            this.btnMajAbonnes.UseVisualStyleBackColor = false;
            this.btnMajAbonnes.Click += new System.EventHandler(this.btnMajAbonnes_Click_1);
            // 
            // btnReabonnement
            // 
            this.btnReabonnement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnReabonnement.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnReabonnement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReabonnement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReabonnement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.btnReabonnement.Location = new System.Drawing.Point(224, 28);
            this.btnReabonnement.Name = "btnReabonnement";
            this.btnReabonnement.Size = new System.Drawing.Size(190, 32);
            this.btnReabonnement.TabIndex = 1;
            this.btnReabonnement.Text = "Réabonnement";
            this.btnReabonnement.UseVisualStyleBackColor = false;
            this.btnReabonnement.Click += new System.EventHandler(this.btnReabonnement_Click_1);
            // 
            // btnAbonnement
            // 
            this.btnAbonnement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(67)))));
            this.btnAbonnement.FlatAppearance.BorderSize = 0;
            this.btnAbonnement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbonnement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbonnement.ForeColor = System.Drawing.Color.White;
            this.btnAbonnement.Location = new System.Drawing.Point(18, 28);
            this.btnAbonnement.Name = "btnAbonnement";
            this.btnAbonnement.Size = new System.Drawing.Size(190, 32);
            this.btnAbonnement.TabIndex = 0;
            this.btnAbonnement.Text = "Abonnement";
            this.btnAbonnement.UseVisualStyleBackColor = false;
            this.btnAbonnement.Click += new System.EventHandler(this.btnAbonnement_Click);
            // 
            // gbActivites
            // 
            this.gbActivites.BackColor = System.Drawing.Color.White;
            this.gbActivites.Controls.Add(this.btnInscriptionDepense);
            this.gbActivites.Controls.Add(this.btnPartiesJouees);
            this.gbActivites.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbActivites.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.gbActivites.Location = new System.Drawing.Point(24, 178);
            this.gbActivites.Name = "gbActivites";
            this.gbActivites.Size = new System.Drawing.Size(432, 80);
            this.gbActivites.TabIndex = 2;
            this.gbActivites.TabStop = false;
            this.gbActivites.Text = "Activités";
            // 
            // btnInscriptionDepense
            // 
            this.btnInscriptionDepense.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnInscriptionDepense.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnInscriptionDepense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInscriptionDepense.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInscriptionDepense.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.btnInscriptionDepense.Location = new System.Drawing.Point(224, 30);
            this.btnInscriptionDepense.Name = "btnInscriptionDepense";
            this.btnInscriptionDepense.Size = new System.Drawing.Size(190, 32);
            this.btnInscriptionDepense.TabIndex = 1;
            this.btnInscriptionDepense.Text = "Inscription dépense";
            this.btnInscriptionDepense.UseVisualStyleBackColor = false;
            this.btnInscriptionDepense.Click += new System.EventHandler(this.btnInscriptionDepense_Click);
            // 
            // btnPartiesJouees
            // 
            this.btnPartiesJouees.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnPartiesJouees.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnPartiesJouees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPartiesJouees.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPartiesJouees.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.btnPartiesJouees.Location = new System.Drawing.Point(18, 30);
            this.btnPartiesJouees.Name = "btnPartiesJouees";
            this.btnPartiesJouees.Size = new System.Drawing.Size(190, 32);
            this.btnPartiesJouees.TabIndex = 0;
            this.btnPartiesJouees.Text = "Parties jouées";
            this.btnPartiesJouees.UseVisualStyleBackColor = false;
            // 
            // gbAdmin
            // 
            this.gbAdmin.BackColor = System.Drawing.Color.White;
            this.gbAdmin.Controls.Add(this.btnPrixDepensesObligatoires);
            this.gbAdmin.Controls.Add(this.btnGestionEmployes);
            this.gbAdmin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbAdmin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.gbAdmin.Location = new System.Drawing.Point(24, 270);
            this.gbAdmin.Name = "gbAdmin";
            this.gbAdmin.Size = new System.Drawing.Size(432, 80);
            this.gbAdmin.TabIndex = 3;
            this.gbAdmin.TabStop = false;
            this.gbAdmin.Text = "Administration";
            // 
            // btnPrixDepensesObligatoires
            // 
            this.btnPrixDepensesObligatoires.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnPrixDepensesObligatoires.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnPrixDepensesObligatoires.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrixDepensesObligatoires.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrixDepensesObligatoires.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.btnPrixDepensesObligatoires.Location = new System.Drawing.Point(224, 30);
            this.btnPrixDepensesObligatoires.Name = "btnPrixDepensesObligatoires";
            this.btnPrixDepensesObligatoires.Size = new System.Drawing.Size(190, 32);
            this.btnPrixDepensesObligatoires.TabIndex = 1;
            this.btnPrixDepensesObligatoires.Text = "Prix et dépenses obligatoires";
            this.btnPrixDepensesObligatoires.UseVisualStyleBackColor = false;
            this.btnPrixDepensesObligatoires.Click += new System.EventHandler(this.btnPrixDepensesObligatoires_Click);
            // 
            // btnGestionEmployes
            // 
            this.btnGestionEmployes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnGestionEmployes.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnGestionEmployes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGestionEmployes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGestionEmployes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.btnGestionEmployes.Location = new System.Drawing.Point(18, 30);
            this.btnGestionEmployes.Name = "btnGestionEmployes";
            this.btnGestionEmployes.Size = new System.Drawing.Size(190, 32);
            this.btnGestionEmployes.TabIndex = 0;
            this.btnGestionEmployes.Text = "Gestion des employés";
            this.btnGestionEmployes.UseVisualStyleBackColor = false;
            this.btnGestionEmployes.Click += new System.EventHandler(this.btnGestionEmployes_Click);
            // 
            // gbRapports
            // 
            this.gbRapports.BackColor = System.Drawing.Color.White;
            this.gbRapports.Controls.Add(this.btnRapportDepensesAnnee);
            this.gbRapports.Controls.Add(this.btnRapportDepensesAbonnement);
            this.gbRapports.Controls.Add(this.btnRapportDepensesEmploye);
            this.gbRapports.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbRapports.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.gbRapports.Location = new System.Drawing.Point(24, 362);
            this.gbRapports.Name = "gbRapports";
            this.gbRapports.Size = new System.Drawing.Size(432, 114);
            this.gbRapports.TabIndex = 4;
            this.gbRapports.TabStop = false;
            this.gbRapports.Text = "Rapports";
            // 
            // btnRapportDepensesAnnee
            // 
            this.btnRapportDepensesAnnee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnRapportDepensesAnnee.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnRapportDepensesAnnee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapportDepensesAnnee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRapportDepensesAnnee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.btnRapportDepensesAnnee.Location = new System.Drawing.Point(224, 28);
            this.btnRapportDepensesAnnee.Name = "btnRapportDepensesAnnee";
            this.btnRapportDepensesAnnee.Size = new System.Drawing.Size(190, 32);
            this.btnRapportDepensesAnnee.TabIndex = 1;
            this.btnRapportDepensesAnnee.Text = "Dépenses année";
            this.btnRapportDepensesAnnee.UseVisualStyleBackColor = false;
            this.btnRapportDepensesAnnee.Click += new System.EventHandler(this.btnRapportDepensesAnnee_Click);
            // 
            // btnRapportDepensesAbonnement
            // 
            this.btnRapportDepensesAbonnement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnRapportDepensesAbonnement.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnRapportDepensesAbonnement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapportDepensesAbonnement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRapportDepensesAbonnement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.btnRapportDepensesAbonnement.Location = new System.Drawing.Point(18, 68);
            this.btnRapportDepensesAbonnement.Name = "btnRapportDepensesAbonnement";
            this.btnRapportDepensesAbonnement.Size = new System.Drawing.Size(396, 32);
            this.btnRapportDepensesAbonnement.TabIndex = 2;
            this.btnRapportDepensesAbonnement.Text = "Dépenses abonnements";
            this.btnRapportDepensesAbonnement.UseVisualStyleBackColor = false;
            this.btnRapportDepensesAbonnement.Click += new System.EventHandler(this.btnRapportDepensesAbonnement_Click);
            // 
            // btnRapportDepensesEmploye
            // 
            this.btnRapportDepensesEmploye.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnRapportDepensesEmploye.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnRapportDepensesEmploye.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapportDepensesEmploye.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRapportDepensesEmploye.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.btnRapportDepensesEmploye.Location = new System.Drawing.Point(18, 28);
            this.btnRapportDepensesEmploye.Name = "btnRapportDepensesEmploye";
            this.btnRapportDepensesEmploye.Size = new System.Drawing.Size(190, 32);
            this.btnRapportDepensesEmploye.TabIndex = 0;
            this.btnRapportDepensesEmploye.Text = "Dépenses employés";
            this.btnRapportDepensesEmploye.UseVisualStyleBackColor = false;
            this.btnRapportDepensesEmploye.Click += new System.EventHandler(this.btnRapportDepensesEmploye_Click);
            // 
            // btnQuitter
            // 
            this.btnQuitter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.btnQuitter.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnQuitter.FlatAppearance.BorderSize = 0;
            this.btnQuitter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitter.ForeColor = System.Drawing.Color.White;
            this.btnQuitter.Location = new System.Drawing.Point(248, 580);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(208, 34);
            this.btnQuitter.TabIndex = 7;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = false;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // btnDeconnexion
            // 
            this.btnDeconnexion.BackColor = System.Drawing.Color.White;
            this.btnDeconnexion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnDeconnexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeconnexion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeconnexion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.btnDeconnexion.Location = new System.Drawing.Point(24, 580);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(208, 34);
            this.btnDeconnexion.TabIndex = 6;
            this.btnDeconnexion.Text = "Se déconnecter";
            this.btnDeconnexion.UseVisualStyleBackColor = false;
            this.btnDeconnexion.Click += new System.EventHandler(this.btnDeconnexion_Click);
            // 
            // gpStats
            // 
            this.gpStats.BackColor = System.Drawing.Color.White;
            this.gpStats.Controls.Add(this.btnStats);
            this.gpStats.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpStats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.gpStats.Location = new System.Drawing.Point(24, 488);
            this.gpStats.Name = "gpStats";
            this.gpStats.Size = new System.Drawing.Size(432, 76);
            this.gpStats.TabIndex = 5;
            this.gpStats.TabStop = false;
            this.gpStats.Text = "Statistiques";
            // 
            // btnStats
            // 
            this.btnStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnStats.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStats.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.btnStats.Location = new System.Drawing.Point(18, 28);
            this.btnStats.Name = "btnStats";
            this.btnStats.Size = new System.Drawing.Size(396, 32);
            this.btnStats.TabIndex = 0;
            this.btnStats.Text = "Statistiques";
            this.btnStats.UseVisualStyleBackColor = false;
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.CancelButton = this.btnQuitter;
            this.ClientSize = new System.Drawing.Size(480, 630);
            this.Controls.Add(this.btnQuitter);
            this.Controls.Add(this.btnDeconnexion);
            this.Controls.Add(this.gpStats);
            this.Controls.Add(this.gbRapports);
            this.Controls.Add(this.gbAdmin);
            this.Controls.Add(this.gbActivites);
            this.Controls.Add(this.gbAbonnes);
            this.Controls.Add(this.lblConnecteEnTantQue);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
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