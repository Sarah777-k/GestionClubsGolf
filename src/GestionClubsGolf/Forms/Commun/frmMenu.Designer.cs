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
            this.gbConsultation = new System.Windows.Forms.GroupBox();
            this.btnStatistiques = new System.Windows.Forms.Button();
            this.btnRapports = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.btnDeconnexion = new System.Windows.Forms.Button();
            this.gbAbonnes.SuspendLayout();
            this.gbActivites.SuspendLayout();
            this.gbAdmin.SuspendLayout();
            this.gbConsultation.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblConnecteEnTantQue
            // 
            this.lblConnecteEnTantQue.AutoSize = true;
            this.lblConnecteEnTantQue.Location = new System.Drawing.Point(298, 29);
            this.lblConnecteEnTantQue.Name = "lblConnecteEnTantQue";
            this.lblConnecteEnTantQue.Size = new System.Drawing.Size(119, 13);
            this.lblConnecteEnTantQue.TabIndex = 0;
            this.lblConnecteEnTantQue.Text = "Connecté en tant que...";
            // 
            // gbAbonnes
            // 
            this.gbAbonnes.Controls.Add(this.btnMajAbonnes);
            this.gbAbonnes.Controls.Add(this.btnReabonnement);
            this.gbAbonnes.Controls.Add(this.btnAbonnement);
            this.gbAbonnes.Location = new System.Drawing.Point(36, 90);
            this.gbAbonnes.Name = "gbAbonnes";
            this.gbAbonnes.Size = new System.Drawing.Size(294, 113);
            this.gbAbonnes.TabIndex = 1;
            this.gbAbonnes.TabStop = false;
            this.gbAbonnes.Text = "Abonnés";
            // 
            // btnMajAbonnes
            // 
            this.btnMajAbonnes.Location = new System.Drawing.Point(82, 84);
            this.btnMajAbonnes.Name = "btnMajAbonnes";
            this.btnMajAbonnes.Size = new System.Drawing.Size(137, 23);
            this.btnMajAbonnes.TabIndex = 2;
            this.btnMajAbonnes.Text = "Mise à jour des abonnés";
            this.btnMajAbonnes.UseVisualStyleBackColor = true;
            // 
            // btnReabonnement
            // 
            this.btnReabonnement.Location = new System.Drawing.Point(82, 55);
            this.btnReabonnement.Name = "btnReabonnement";
            this.btnReabonnement.Size = new System.Drawing.Size(137, 23);
            this.btnReabonnement.TabIndex = 1;
            this.btnReabonnement.Text = "Réabonnement";
            this.btnReabonnement.UseVisualStyleBackColor = true;
            // 
            // btnAbonnement
            // 
            this.btnAbonnement.Location = new System.Drawing.Point(82, 26);
            this.btnAbonnement.Name = "btnAbonnement";
            this.btnAbonnement.Size = new System.Drawing.Size(137, 23);
            this.btnAbonnement.TabIndex = 0;
            this.btnAbonnement.Text = "Abonnement";
            this.btnAbonnement.UseVisualStyleBackColor = true;
            // 
            // gbActivites
            // 
            this.gbActivites.Controls.Add(this.btnInscriptionDepense);
            this.gbActivites.Controls.Add(this.btnPartiesJouees);
            this.gbActivites.Location = new System.Drawing.Point(413, 90);
            this.gbActivites.Name = "gbActivites";
            this.gbActivites.Size = new System.Drawing.Size(294, 113);
            this.gbActivites.TabIndex = 2;
            this.gbActivites.TabStop = false;
            this.gbActivites.Text = "Activités";
            // 
            // btnInscriptionDepense
            // 
            this.btnInscriptionDepense.Location = new System.Drawing.Point(80, 67);
            this.btnInscriptionDepense.Name = "btnInscriptionDepense";
            this.btnInscriptionDepense.Size = new System.Drawing.Size(137, 23);
            this.btnInscriptionDepense.TabIndex = 2;
            this.btnInscriptionDepense.Text = "Inscription dépense";
            this.btnInscriptionDepense.UseVisualStyleBackColor = true;
            // 
            // btnPartiesJouees
            // 
            this.btnPartiesJouees.Location = new System.Drawing.Point(80, 38);
            this.btnPartiesJouees.Name = "btnPartiesJouees";
            this.btnPartiesJouees.Size = new System.Drawing.Size(137, 23);
            this.btnPartiesJouees.TabIndex = 1;
            this.btnPartiesJouees.Text = "Parties jouées";
            this.btnPartiesJouees.UseVisualStyleBackColor = true;
            // 
            // gbAdmin
            // 
            this.gbAdmin.Controls.Add(this.btnPrixDepensesObligatoires);
            this.gbAdmin.Controls.Add(this.btnGestionEmployes);
            this.gbAdmin.Location = new System.Drawing.Point(36, 249);
            this.gbAdmin.Name = "gbAdmin";
            this.gbAdmin.Size = new System.Drawing.Size(294, 113);
            this.gbAdmin.TabIndex = 3;
            this.gbAdmin.TabStop = false;
            this.gbAdmin.Text = "Administration";
            // 
            // btnPrixDepensesObligatoires
            // 
            this.btnPrixDepensesObligatoires.Location = new System.Drawing.Point(82, 63);
            this.btnPrixDepensesObligatoires.Name = "btnPrixDepensesObligatoires";
            this.btnPrixDepensesObligatoires.Size = new System.Drawing.Size(137, 23);
            this.btnPrixDepensesObligatoires.TabIndex = 3;
            this.btnPrixDepensesObligatoires.Text = "Prix et dépenses obligatoires";
            this.btnPrixDepensesObligatoires.UseVisualStyleBackColor = true;
            // 
            // btnGestionEmployes
            // 
            this.btnGestionEmployes.Location = new System.Drawing.Point(82, 34);
            this.btnGestionEmployes.Name = "btnGestionEmployes";
            this.btnGestionEmployes.Size = new System.Drawing.Size(137, 23);
            this.btnGestionEmployes.TabIndex = 2;
            this.btnGestionEmployes.Text = "Gestion des employés";
            this.btnGestionEmployes.UseVisualStyleBackColor = true;
            this.btnGestionEmployes.Click += new System.EventHandler(this.btnGestionEmployes_Click);
            // 
            // gbConsultation
            // 
            this.gbConsultation.Controls.Add(this.btnStatistiques);
            this.gbConsultation.Controls.Add(this.btnRapports);
            this.gbConsultation.Location = new System.Drawing.Point(413, 249);
            this.gbConsultation.Name = "gbConsultation";
            this.gbConsultation.Size = new System.Drawing.Size(294, 113);
            this.gbConsultation.TabIndex = 4;
            this.gbConsultation.TabStop = false;
            this.gbConsultation.Text = "Consultation";
            // 
            // btnStatistiques
            // 
            this.btnStatistiques.Location = new System.Drawing.Point(80, 63);
            this.btnStatistiques.Name = "btnStatistiques";
            this.btnStatistiques.Size = new System.Drawing.Size(137, 23);
            this.btnStatistiques.TabIndex = 4;
            this.btnStatistiques.Text = "Statistiques";
            this.btnStatistiques.UseVisualStyleBackColor = true;
            // 
            // btnRapports
            // 
            this.btnRapports.Location = new System.Drawing.Point(80, 34);
            this.btnRapports.Name = "btnRapports";
            this.btnRapports.Size = new System.Drawing.Size(137, 23);
            this.btnRapports.TabIndex = 3;
            this.btnRapports.Text = "Rapports";
            this.btnRapports.UseVisualStyleBackColor = true;
            // 
            // btnQuitter
            // 
            this.btnQuitter.Location = new System.Drawing.Point(570, 400);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(137, 23);
            this.btnQuitter.TabIndex = 5;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // btnDeconnexion
            // 
            this.btnDeconnexion.Location = new System.Drawing.Point(403, 400);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(137, 23);
            this.btnDeconnexion.TabIndex = 6;
            this.btnDeconnexion.Text = "Se déconnecter";
            this.btnDeconnexion.UseVisualStyleBackColor = true;
            this.btnDeconnexion.Click += new System.EventHandler(this.btnDeconnexion_Click);
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(759, 435);
            this.Controls.Add(this.btnDeconnexion);
            this.Controls.Add(this.btnQuitter);
            this.Controls.Add(this.gbActivites);
            this.Controls.Add(this.gbConsultation);
            this.Controls.Add(this.gbAdmin);
            this.Controls.Add(this.gbAbonnes);
            this.Controls.Add(this.lblConnecteEnTantQue);
            this.Name = "frmMenu";
            this.Text = "Menu";
            this.Load += new System.EventHandler(this.frmMenu_Load);
            this.gbAbonnes.ResumeLayout(false);
            this.gbActivites.ResumeLayout(false);
            this.gbAdmin.ResumeLayout(false);
            this.gbConsultation.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblConnecteEnTantQue;
        private System.Windows.Forms.GroupBox gbAbonnes;
        private System.Windows.Forms.GroupBox gbActivites;
        private System.Windows.Forms.GroupBox gbAdmin;
        private System.Windows.Forms.GroupBox gbConsultation;
        private System.Windows.Forms.Button btnAbonnement;
        private System.Windows.Forms.Button btnReabonnement;
        private System.Windows.Forms.Button btnMajAbonnes;
        private System.Windows.Forms.Button btnPartiesJouees;
        private System.Windows.Forms.Button btnInscriptionDepense;
        private System.Windows.Forms.Button btnGestionEmployes;
        private System.Windows.Forms.Button btnPrixDepensesObligatoires;
        private System.Windows.Forms.Button btnStatistiques;
        private System.Windows.Forms.Button btnRapports;
        private System.Windows.Forms.Button btnQuitter;
        private System.Windows.Forms.Button btnDeconnexion;
    }
}