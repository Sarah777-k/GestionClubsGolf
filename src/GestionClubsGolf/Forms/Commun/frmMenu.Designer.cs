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
            System.Drawing.Color fondApp = System.Drawing.Color.FromArgb(244, 247, 250);
            System.Drawing.Color marineFonce = System.Drawing.Color.FromArgb(24, 42, 58);
            System.Drawing.Color vertGolf = System.Drawing.Color.FromArgb(31, 111, 67);
            System.Drawing.Color texteBouton = System.Drawing.Color.FromArgb(40, 52, 64);
            System.Drawing.Color bordureDouce = System.Drawing.Color.FromArgb(190, 200, 210);

            this.pnlEntete = new System.Windows.Forms.Panel();
            this.lblConnecteEnTantQue = new System.Windows.Forms.Label();
            this.pnlAccent = new System.Windows.Forms.Panel();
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
            this.btnRapportPartiesJoueesAnnee = new System.Windows.Forms.Button();
            this.btnRapportPartiesJoueesAbonnement = new System.Windows.Forms.Button();
            this.btnRapportPartiesJoueesTerrain = new System.Windows.Forms.Button();
            this.btnRapportDepensesAnnee = new System.Windows.Forms.Button();
            this.btnRapportDepensesAbonnement = new System.Windows.Forms.Button();
            this.btnRapportDepensesEmploye = new System.Windows.Forms.Button();
            this.gpStats = new System.Windows.Forms.GroupBox();
            this.btnStats = new System.Windows.Forms.Button();
            this.btnDeconnexion = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();

            this.pnlEntete.SuspendLayout();
            this.gbAbonnes.SuspendLayout();
            this.gbActivites.SuspendLayout();
            this.gbAdmin.SuspendLayout();
            this.gbRapports.SuspendLayout();
            this.gpStats.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlEntete
            // 
            this.pnlEntete.BackColor = marineFonce;
            this.pnlEntete.Controls.Add(this.lblConnecteEnTantQue);
            this.pnlEntete.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEntete.Location = new System.Drawing.Point(0, 0);
            this.pnlEntete.Margin = new System.Windows.Forms.Padding(2);
            this.pnlEntete.Name = "pnlEntete";
            this.pnlEntete.Size = new System.Drawing.Size(465, 52);
            this.pnlEntete.TabIndex = 0;

            // 
            // lblConnecteEnTantQue
            // 
            this.lblConnecteEnTantQue.AutoSize = true;
            this.lblConnecteEnTantQue.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConnecteEnTantQue.ForeColor = System.Drawing.Color.White;
            this.lblConnecteEnTantQue.Location = new System.Drawing.Point(21, 16);
            this.lblConnecteEnTantQue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblConnecteEnTantQue.Name = "lblConnecteEnTantQue";
            this.lblConnecteEnTantQue.Size = new System.Drawing.Size(196, 23);
            this.lblConnecteEnTantQue.TabIndex = 0;
            this.lblConnecteEnTantQue.Text = "Connecté en tant que...";

            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = vertGolf;
            this.pnlAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccent.Location = new System.Drawing.Point(0, 52);
            this.pnlAccent.Margin = new System.Windows.Forms.Padding(2);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(465, 4);
            this.pnlAccent.TabIndex = 1;

            // 
            // gbAbonnes
            // 
            this.gbAbonnes.BackColor = System.Drawing.Color.White;
            this.gbAbonnes.Controls.Add(this.btnMajAbonnes);
            this.gbAbonnes.Controls.Add(this.btnReabonnement);
            this.gbAbonnes.Controls.Add(this.btnAbonnement);
            this.gbAbonnes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbAbonnes.ForeColor = marineFonce;
            this.gbAbonnes.Location = new System.Drawing.Point(21, 72);
            this.gbAbonnes.Margin = new System.Windows.Forms.Padding(2);
            this.gbAbonnes.Name = "gbAbonnes";
            this.gbAbonnes.Padding = new System.Windows.Forms.Padding(2);
            this.gbAbonnes.Size = new System.Drawing.Size(423, 109);
            this.gbAbonnes.TabIndex = 2;
            this.gbAbonnes.TabStop = false;
            this.gbAbonnes.Text = "Abonnés";

            // 
            // btnMajAbonnes
            // 
            this.btnMajAbonnes.BackColor = fondApp;
            this.btnMajAbonnes.FlatAppearance.BorderColor = bordureDouce;
            this.btnMajAbonnes.FlatAppearance.BorderSize = 1;
            this.btnMajAbonnes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMajAbonnes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMajAbonnes.ForeColor = texteBouton;
            this.btnMajAbonnes.Location = new System.Drawing.Point(16, 65);
            this.btnMajAbonnes.Margin = new System.Windows.Forms.Padding(2);
            this.btnMajAbonnes.Name = "btnMajAbonnes";
            this.btnMajAbonnes.Size = new System.Drawing.Size(390, 31);
            this.btnMajAbonnes.TabIndex = 2;
            this.btnMajAbonnes.Text = "Mise à jour des abonnés";
            this.btnMajAbonnes.UseVisualStyleBackColor = false;
            this.btnMajAbonnes.Click += new System.EventHandler(this.btnMajAbonnes_Click);

            // 
            // btnReabonnement
            // 
            this.btnReabonnement.BackColor = fondApp;
            this.btnReabonnement.FlatAppearance.BorderColor = bordureDouce;
            this.btnReabonnement.FlatAppearance.BorderSize = 1;
            this.btnReabonnement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReabonnement.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReabonnement.ForeColor = texteBouton;
            this.btnReabonnement.Location = new System.Drawing.Point(219, 26);
            this.btnReabonnement.Margin = new System.Windows.Forms.Padding(2);
            this.btnReabonnement.Name = "btnReabonnement";
            this.btnReabonnement.Size = new System.Drawing.Size(188, 31);
            this.btnReabonnement.TabIndex = 1;
            this.btnReabonnement.Text = "Réabonnement";
            this.btnReabonnement.UseVisualStyleBackColor = false;
            this.btnReabonnement.Click += new System.EventHandler(this.btnReabonnement_Click);

            // 
            // btnAbonnement
            // 
            this.btnAbonnement.BackColor = vertGolf;
            this.btnAbonnement.FlatAppearance.BorderSize = 0;
            this.btnAbonnement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbonnement.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbonnement.ForeColor = System.Drawing.Color.White;
            this.btnAbonnement.Location = new System.Drawing.Point(16, 26);
            this.btnAbonnement.Margin = new System.Windows.Forms.Padding(2);
            this.btnAbonnement.Name = "btnAbonnement";
            this.btnAbonnement.Size = new System.Drawing.Size(188, 31);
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
            this.gbActivites.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbActivites.ForeColor = marineFonce;
            this.gbActivites.Location = new System.Drawing.Point(21, 192);
            this.gbActivites.Margin = new System.Windows.Forms.Padding(2);
            this.gbActivites.Name = "gbActivites";
            this.gbActivites.Padding = new System.Windows.Forms.Padding(2);
            this.gbActivites.Size = new System.Drawing.Size(423, 75);
            this.gbActivites.TabIndex = 3;
            this.gbActivites.TabStop = false;
            this.gbActivites.Text = "Activités";

            // 
            // btnInscriptionDepense
            // 
            this.btnInscriptionDepense.BackColor = fondApp;
            this.btnInscriptionDepense.FlatAppearance.BorderColor = bordureDouce;
            this.btnInscriptionDepense.FlatAppearance.BorderSize = 1;
            this.btnInscriptionDepense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInscriptionDepense.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInscriptionDepense.ForeColor = texteBouton;
            this.btnInscriptionDepense.Location = new System.Drawing.Point(219, 28);
            this.btnInscriptionDepense.Margin = new System.Windows.Forms.Padding(2);
            this.btnInscriptionDepense.Name = "btnInscriptionDepense";
            this.btnInscriptionDepense.Size = new System.Drawing.Size(188, 31);
            this.btnInscriptionDepense.TabIndex = 1;
            this.btnInscriptionDepense.Text = "Inscription dépense";
            this.btnInscriptionDepense.UseVisualStyleBackColor = false;
            this.btnInscriptionDepense.Click += new System.EventHandler(this.btnInscriptionDepense_Click);

            // 
            // btnPartiesJouees
            // 
            this.btnPartiesJouees.BackColor = fondApp;
            this.btnPartiesJouees.FlatAppearance.BorderColor = bordureDouce;
            this.btnPartiesJouees.FlatAppearance.BorderSize = 1;
            this.btnPartiesJouees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPartiesJouees.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPartiesJouees.ForeColor = texteBouton;
            this.btnPartiesJouees.Location = new System.Drawing.Point(16, 28);
            this.btnPartiesJouees.Margin = new System.Windows.Forms.Padding(2);
            this.btnPartiesJouees.Name = "btnPartiesJouees";
            this.btnPartiesJouees.Size = new System.Drawing.Size(188, 31);
            this.btnPartiesJouees.TabIndex = 0;
            this.btnPartiesJouees.Text = "Parties jouées";
            this.btnPartiesJouees.UseVisualStyleBackColor = false;

            // 
            // gbAdmin
            // 
            this.gbAdmin.BackColor = System.Drawing.Color.White;
            this.gbAdmin.Controls.Add(this.btnPrixDepensesObligatoires);
            this.gbAdmin.Controls.Add(this.btnGestionEmployes);
            this.gbAdmin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbAdmin.ForeColor = marineFonce;
            this.gbAdmin.Location = new System.Drawing.Point(21, 278);
            this.gbAdmin.Margin = new System.Windows.Forms.Padding(2);
            this.gbAdmin.Name = "gbAdmin";
            this.gbAdmin.Padding = new System.Windows.Forms.Padding(2);
            this.gbAdmin.Size = new System.Drawing.Size(423, 75);
            this.gbAdmin.TabIndex = 4;
            this.gbAdmin.TabStop = false;
            this.gbAdmin.Text = "Administration";

            // 
            // btnPrixDepensesObligatoires
            // 
            this.btnPrixDepensesObligatoires.BackColor = fondApp;
            this.btnPrixDepensesObligatoires.FlatAppearance.BorderColor = bordureDouce;
            this.btnPrixDepensesObligatoires.FlatAppearance.BorderSize = 1;
            this.btnPrixDepensesObligatoires.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrixDepensesObligatoires.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrixDepensesObligatoires.ForeColor = texteBouton;
            this.btnPrixDepensesObligatoires.Location = new System.Drawing.Point(219, 28);
            this.btnPrixDepensesObligatoires.Margin = new System.Windows.Forms.Padding(2);
            this.btnPrixDepensesObligatoires.Name = "btnPrixDepensesObligatoires";
            this.btnPrixDepensesObligatoires.Size = new System.Drawing.Size(188, 31);
            this.btnPrixDepensesObligatoires.TabIndex = 1;
            this.btnPrixDepensesObligatoires.Text = "Prix et dépenses obligatoires";
            this.btnPrixDepensesObligatoires.UseVisualStyleBackColor = false;
            this.btnPrixDepensesObligatoires.Click += new System.EventHandler(this.btnPrixDepensesObligatoires_Click);

            // 
            // btnGestionEmployes
            // 
            this.btnGestionEmployes.BackColor = fondApp;
            this.btnGestionEmployes.FlatAppearance.BorderColor = bordureDouce;
            this.btnGestionEmployes.FlatAppearance.BorderSize = 1;
            this.btnGestionEmployes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGestionEmployes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGestionEmployes.ForeColor = texteBouton;
            this.btnGestionEmployes.Location = new System.Drawing.Point(16, 28);
            this.btnGestionEmployes.Margin = new System.Windows.Forms.Padding(2);
            this.btnGestionEmployes.Name = "btnGestionEmployes";
            this.btnGestionEmployes.Size = new System.Drawing.Size(188, 31);
            this.btnGestionEmployes.TabIndex = 0;
            this.btnGestionEmployes.Text = "Gestion des employés";
            this.btnGestionEmployes.UseVisualStyleBackColor = false;
            this.btnGestionEmployes.Click += new System.EventHandler(this.btnGestionEmployes_Click);

            // 
            // gbRapports
            // 
            this.gbRapports.BackColor = System.Drawing.Color.White;
            this.gbRapports.Controls.Add(this.btnRapportPartiesJoueesAnnee);
            this.gbRapports.Controls.Add(this.btnRapportPartiesJoueesAbonnement);
            this.gbRapports.Controls.Add(this.btnRapportPartiesJoueesTerrain);
            this.gbRapports.Controls.Add(this.btnRapportDepensesAnnee);
            this.gbRapports.Controls.Add(this.btnRapportDepensesAbonnement);
            this.gbRapports.Controls.Add(this.btnRapportDepensesEmploye);
            this.gbRapports.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbRapports.ForeColor = marineFonce;
            this.gbRapports.Location = new System.Drawing.Point(21, 364);
            this.gbRapports.Margin = new System.Windows.Forms.Padding(2);
            this.gbRapports.Name = "gbRapports";
            this.gbRapports.Padding = new System.Windows.Forms.Padding(2);
            this.gbRapports.Size = new System.Drawing.Size(423, 148);
            this.gbRapports.TabIndex = 5;
            this.gbRapports.TabStop = false;
            this.gbRapports.Text = "Rapports";

            // 
            // btnRapportPartiesJoueesAnnee
            // 
            this.btnRapportPartiesJoueesAnnee.BackColor = fondApp;
            this.btnRapportPartiesJoueesAnnee.FlatAppearance.BorderColor = bordureDouce;
            this.btnRapportPartiesJoueesAnnee.FlatAppearance.BorderSize = 1;
            this.btnRapportPartiesJoueesAnnee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapportPartiesJoueesAnnee.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRapportPartiesJoueesAnnee.ForeColor = texteBouton;
            this.btnRapportPartiesJoueesAnnee.Location = new System.Drawing.Point(219, 101);
            this.btnRapportPartiesJoueesAnnee.Margin = new System.Windows.Forms.Padding(2);
            this.btnRapportPartiesJoueesAnnee.Name = "btnRapportPartiesJoueesAnnee";
            this.btnRapportPartiesJoueesAnnee.Size = new System.Drawing.Size(188, 31);
            this.btnRapportPartiesJoueesAnnee.TabIndex = 5;
            this.btnRapportPartiesJoueesAnnee.Text = "Parties jouées année";
            this.btnRapportPartiesJoueesAnnee.UseVisualStyleBackColor = false;
            this.btnRapportPartiesJoueesAnnee.Click += new System.EventHandler(this.btnRapportPartiesJoueesAnnee_Click);

            // 
            // btnRapportPartiesJoueesAbonnement
            // 
            this.btnRapportPartiesJoueesAbonnement.BackColor = fondApp;
            this.btnRapportPartiesJoueesAbonnement.FlatAppearance.BorderColor = bordureDouce;
            this.btnRapportPartiesJoueesAbonnement.FlatAppearance.BorderSize = 1;
            this.btnRapportPartiesJoueesAbonnement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapportPartiesJoueesAbonnement.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRapportPartiesJoueesAbonnement.ForeColor = texteBouton;
            this.btnRapportPartiesJoueesAbonnement.Location = new System.Drawing.Point(16, 101);
            this.btnRapportPartiesJoueesAbonnement.Margin = new System.Windows.Forms.Padding(2);
            this.btnRapportPartiesJoueesAbonnement.Name = "btnRapportPartiesJoueesAbonnement";
            this.btnRapportPartiesJoueesAbonnement.Size = new System.Drawing.Size(188, 31);
            this.btnRapportPartiesJoueesAbonnement.TabIndex = 4;
            this.btnRapportPartiesJoueesAbonnement.Text = "Parties jouées abonnements";
            this.btnRapportPartiesJoueesAbonnement.UseVisualStyleBackColor = false;
            this.btnRapportPartiesJoueesAbonnement.Click += new System.EventHandler(this.btnRapportPartiesJoueesAbonnement_Click);

            // 
            // btnRapportPartiesJoueesTerrain
            // 
            this.btnRapportPartiesJoueesTerrain.BackColor = fondApp;
            this.btnRapportPartiesJoueesTerrain.FlatAppearance.BorderColor = bordureDouce;
            this.btnRapportPartiesJoueesTerrain.FlatAppearance.BorderSize = 1;
            this.btnRapportPartiesJoueesTerrain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapportPartiesJoueesTerrain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRapportPartiesJoueesTerrain.ForeColor = texteBouton;
            this.btnRapportPartiesJoueesTerrain.Location = new System.Drawing.Point(219, 63);
            this.btnRapportPartiesJoueesTerrain.Margin = new System.Windows.Forms.Padding(2);
            this.btnRapportPartiesJoueesTerrain.Name = "btnRapportPartiesJoueesTerrain";
            this.btnRapportPartiesJoueesTerrain.Size = new System.Drawing.Size(188, 31);
            this.btnRapportPartiesJoueesTerrain.TabIndex = 3;
            this.btnRapportPartiesJoueesTerrain.Text = "Parties jouées terrain";
            this.btnRapportPartiesJoueesTerrain.UseVisualStyleBackColor = false;
            this.btnRapportPartiesJoueesTerrain.Click += new System.EventHandler(this.btnRapportPartiesJoueesTerrain_Click);

            // 
            // btnRapportDepensesAnnee
            // 
            this.btnRapportDepensesAnnee.BackColor = fondApp;
            this.btnRapportDepensesAnnee.FlatAppearance.BorderColor = bordureDouce;
            this.btnRapportDepensesAnnee.FlatAppearance.BorderSize = 1;
            this.btnRapportDepensesAnnee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapportDepensesAnnee.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRapportDepensesAnnee.ForeColor = texteBouton;
            this.btnRapportDepensesAnnee.Location = new System.Drawing.Point(219, 26);
            this.btnRapportDepensesAnnee.Margin = new System.Windows.Forms.Padding(2);
            this.btnRapportDepensesAnnee.Name = "btnRapportDepensesAnnee";
            this.btnRapportDepensesAnnee.Size = new System.Drawing.Size(188, 31);
            this.btnRapportDepensesAnnee.TabIndex = 1;
            this.btnRapportDepensesAnnee.Text = "Dépenses année";
            this.btnRapportDepensesAnnee.UseVisualStyleBackColor = false;
            this.btnRapportDepensesAnnee.Click += new System.EventHandler(this.btnRapportDepensesAnnee_Click);

            // 
            // btnRapportDepensesAbonnement
            // 
            this.btnRapportDepensesAbonnement.BackColor = fondApp;
            this.btnRapportDepensesAbonnement.FlatAppearance.BorderColor = bordureDouce;
            this.btnRapportDepensesAbonnement.FlatAppearance.BorderSize = 1;
            this.btnRapportDepensesAbonnement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapportDepensesAbonnement.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRapportDepensesAbonnement.ForeColor = texteBouton;
            this.btnRapportDepensesAbonnement.Location = new System.Drawing.Point(16, 63);
            this.btnRapportDepensesAbonnement.Margin = new System.Windows.Forms.Padding(2);
            this.btnRapportDepensesAbonnement.Name = "btnRapportDepensesAbonnement";
            this.btnRapportDepensesAbonnement.Size = new System.Drawing.Size(188, 31);
            this.btnRapportDepensesAbonnement.TabIndex = 2;
            this.btnRapportDepensesAbonnement.Text = "Dépenses abonnements";
            this.btnRapportDepensesAbonnement.UseVisualStyleBackColor = false;
            this.btnRapportDepensesAbonnement.Click += new System.EventHandler(this.btnRapportDepensesAbonnement_Click);

            // 
            // btnRapportDepensesEmploye
            // 
            this.btnRapportDepensesEmploye.BackColor = fondApp;
            this.btnRapportDepensesEmploye.FlatAppearance.BorderColor = bordureDouce;
            this.btnRapportDepensesEmploye.FlatAppearance.BorderSize = 1;
            this.btnRapportDepensesEmploye.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapportDepensesEmploye.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRapportDepensesEmploye.ForeColor = texteBouton;
            this.btnRapportDepensesEmploye.Location = new System.Drawing.Point(16, 26);
            this.btnRapportDepensesEmploye.Margin = new System.Windows.Forms.Padding(2);
            this.btnRapportDepensesEmploye.Name = "btnRapportDepensesEmploye";
            this.btnRapportDepensesEmploye.Size = new System.Drawing.Size(188, 31);
            this.btnRapportDepensesEmploye.TabIndex = 0;
            this.btnRapportDepensesEmploye.Text = "Dépenses employés";
            this.btnRapportDepensesEmploye.UseVisualStyleBackColor = false;
            this.btnRapportDepensesEmploye.Click += new System.EventHandler(this.btnRapportDepensesEmploye_Click);

            // 
            // gpStats
            // 
            this.gpStats.BackColor = System.Drawing.Color.White;
            this.gpStats.Controls.Add(this.btnStats);
            this.gpStats.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpStats.ForeColor = marineFonce;
            this.gpStats.Location = new System.Drawing.Point(21, 523);
            this.gpStats.Margin = new System.Windows.Forms.Padding(2);
            this.gpStats.Name = "gpStats";
            this.gpStats.Padding = new System.Windows.Forms.Padding(2);
            this.gpStats.Size = new System.Drawing.Size(423, 75);
            this.gpStats.TabIndex = 6;
            this.gpStats.TabStop = false;
            this.gpStats.Text = "Statistiques";

            // 
            // btnStats
            // 
            this.btnStats.BackColor = fondApp;
            this.btnStats.FlatAppearance.BorderColor = bordureDouce;
            this.btnStats.FlatAppearance.BorderSize = 1;
            this.btnStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStats.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStats.ForeColor = texteBouton;
            this.btnStats.Location = new System.Drawing.Point(16, 28);
            this.btnStats.Margin = new System.Windows.Forms.Padding(2);
            this.btnStats.Name = "btnStats";
            this.btnStats.Size = new System.Drawing.Size(390, 31);
            this.btnStats.TabIndex = 0;
            this.btnStats.Text = "Statistiques";
            this.btnStats.UseVisualStyleBackColor = false;
            this.btnStats.Click += new System.EventHandler(this.btnStats_Click);

            // 
            // btnDeconnexion
            // 
            this.btnDeconnexion.BackColor = System.Drawing.Color.White;
            this.btnDeconnexion.FlatAppearance.BorderColor = bordureDouce;
            this.btnDeconnexion.FlatAppearance.BorderSize = 1;
            this.btnDeconnexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeconnexion.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeconnexion.ForeColor = texteBouton;
            this.btnDeconnexion.Location = new System.Drawing.Point(21, 611);
            this.btnDeconnexion.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(204, 32);
            this.btnDeconnexion.TabIndex = 7;
            this.btnDeconnexion.Text = "Se déconnecter";
            this.btnDeconnexion.UseVisualStyleBackColor = false;
            this.btnDeconnexion.Click += new System.EventHandler(this.btnDeconnexion_Click);

            // 
            // btnQuitter
            // 
            this.btnQuitter.BackColor = marineFonce;
            this.btnQuitter.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnQuitter.FlatAppearance.BorderSize = 0;
            this.btnQuitter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitter.ForeColor = System.Drawing.Color.White;
            this.btnQuitter.Location = new System.Drawing.Point(240, 611);
            this.btnQuitter.Margin = new System.Windows.Forms.Padding(2);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(204, 32);
            this.btnQuitter.TabIndex = 8;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = false;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);

            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = fondApp;
            this.CancelButton = this.btnQuitter;
            this.ClientSize = new System.Drawing.Size(465, 658);
            this.Controls.Add(this.btnQuitter);
            this.Controls.Add(this.btnDeconnexion);
            this.Controls.Add(this.gpStats);
            this.Controls.Add(this.gbRapports);
            this.Controls.Add(this.gbAdmin);
            this.Controls.Add(this.gbActivites);
            this.Controls.Add(this.gbAbonnes);
            this.Controls.Add(this.pnlAccent);
            this.Controls.Add(this.pnlEntete);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu";
            this.Load += new System.EventHandler(this.frmMenu_Load);

            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            this.gbAbonnes.ResumeLayout(false);
            this.gbActivites.ResumeLayout(false);
            this.gbAdmin.ResumeLayout(false);
            this.gbRapports.ResumeLayout(false);
            this.gpStats.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Label lblConnecteEnTantQue;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.GroupBox gbAbonnes;
        private System.Windows.Forms.Button btnMajAbonnes;
        private System.Windows.Forms.Button btnReabonnement;
        private System.Windows.Forms.Button btnAbonnement;
        private System.Windows.Forms.GroupBox gbActivites;
        private System.Windows.Forms.Button btnInscriptionDepense;
        private System.Windows.Forms.Button btnPartiesJouees;
        private System.Windows.Forms.GroupBox gbAdmin;
        private System.Windows.Forms.Button btnPrixDepensesObligatoires;
        private System.Windows.Forms.Button btnGestionEmployes;
        private System.Windows.Forms.GroupBox gbRapports;
        private System.Windows.Forms.Button btnRapportPartiesJoueesAnnee;
        private System.Windows.Forms.Button btnRapportPartiesJoueesAbonnement;
        private System.Windows.Forms.Button btnRapportPartiesJoueesTerrain;
        private System.Windows.Forms.Button btnRapportDepensesAnnee;
        private System.Windows.Forms.Button btnRapportDepensesAbonnement;
        private System.Windows.Forms.Button btnRapportDepensesEmploye;
        private System.Windows.Forms.GroupBox gpStats;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Button btnDeconnexion;
        private System.Windows.Forms.Button btnQuitter;
    }
}