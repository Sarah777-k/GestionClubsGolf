namespace GestionClubsGolf.Forms.Employes
{
    partial class frmGestionEmployes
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlEntete = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.pnlBas = new System.Windows.Forms.Panel();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnRetour = new System.Windows.Forms.Button();
            this.pnlContenu = new System.Windows.Forms.Panel();
            this.gpInfosEmployes = new System.Windows.Forms.GroupBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.tbAge = new System.Windows.Forms.TextBox();
            this.lblSexe = new System.Windows.Forms.Label();
            this.tbSexe = new System.Windows.Forms.TextBox();
            this.lblNoCivique = new System.Windows.Forms.Label();
            this.tbNoCivique = new System.Windows.Forms.TextBox();
            this.lblRue = new System.Windows.Forms.Label();
            this.tbRue = new System.Windows.Forms.TextBox();
            this.lblVille = new System.Windows.Forms.Label();
            this.tbVille = new System.Windows.Forms.TextBox();
            this.lblProvince = new System.Windows.Forms.Label();
            this.tbProvince = new System.Windows.Forms.TextBox();
            this.lblCodePostal = new System.Windows.Forms.Label();
            this.tbCodePostal = new System.Windows.Forms.MaskedTextBox();
            this.lblCourriel = new System.Windows.Forms.Label();
            this.tbCourriel = new System.Windows.Forms.TextBox();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.tbTelephone = new System.Windows.Forms.MaskedTextBox();
            this.lblCellulaire = new System.Windows.Forms.Label();
            this.tbCellulaire = new System.Windows.Forms.MaskedTextBox();
            this.lblRemarque = new System.Windows.Forms.Label();
            this.tbRemarque = new System.Windows.Forms.TextBox();
            this.lblMotDePasse = new System.Windows.Forms.Label();
            this.tbMotDePasse = new System.Windows.Forms.TextBox();
            this.pnlGrilleCarte = new System.Windows.Forms.Panel();
            this.lblSectionListe = new System.Windows.Forms.Label();
            this.dgvEmployes = new System.Windows.Forms.DataGridView();
            this.No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Prenom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SalaireHoraire = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NoTypeEmploye = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.employesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pnlEntete.SuspendLayout();
            this.pnlBas.SuspendLayout();
            this.pnlContenu.SuspendLayout();
            this.gpInfosEmployes.SuspendLayout();
            this.pnlGrilleCarte.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.employesBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlEntete
            // 
            this.pnlEntete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.pnlEntete.Controls.Add(this.lblTitre);
            this.pnlEntete.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEntete.Location = new System.Drawing.Point(0, 0);
            this.pnlEntete.Margin = new System.Windows.Forms.Padding(2);
            this.pnlEntete.Name = "pnlEntete";
            this.pnlEntete.Size = new System.Drawing.Size(570, 46);
            this.pnlEntete.TabIndex = 0;
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Location = new System.Drawing.Point(18, 12);
            this.lblTitre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(197, 25);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Gestion des employés";
            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(67)))));
            this.pnlAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccent.Location = new System.Drawing.Point(0, 46);
            this.pnlAccent.Margin = new System.Windows.Forms.Padding(2);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(570, 3);
            this.pnlAccent.TabIndex = 1;
            // 
            // pnlBas
            // 
            this.pnlBas.BackColor = System.Drawing.Color.White;
            this.pnlBas.Controls.Add(this.btnAjouter);
            this.pnlBas.Controls.Add(this.btnModifier);
            this.pnlBas.Controls.Add(this.btnSupprimer);
            this.pnlBas.Controls.Add(this.btnRetour);
            this.pnlBas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBas.Location = new System.Drawing.Point(0, 473);
            this.pnlBas.Margin = new System.Windows.Forms.Padding(2);
            this.pnlBas.Name = "pnlBas";
            this.pnlBas.Size = new System.Drawing.Size(570, 47);
            this.pnlBas.TabIndex = 2;
            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(67)))));
            this.btnAjouter.FlatAppearance.BorderSize = 0;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAjouter.ForeColor = System.Drawing.Color.White;
            this.btnAjouter.Location = new System.Drawing.Point(18, 9);
            this.btnAjouter.Margin = new System.Windows.Forms.Padding(2);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(84, 29);
            this.btnAjouter.TabIndex = 0;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.btnModifier.FlatAppearance.BorderSize = 0;
            this.btnModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifier.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnModifier.ForeColor = System.Drawing.Color.White;
            this.btnModifier.Location = new System.Drawing.Point(110, 9);
            this.btnModifier.Margin = new System.Windows.Forms.Padding(2);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(84, 29);
            this.btnModifier.TabIndex = 1;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.UseVisualStyleBackColor = false;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BackColor = System.Drawing.Color.White;
            this.btnSupprimer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(42)))), ((int)(((byte)(55)))));
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSupprimer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(42)))), ((int)(((byte)(55)))));
            this.btnSupprimer.Location = new System.Drawing.Point(201, 9);
            this.btnSupprimer.Margin = new System.Windows.Forms.Padding(2);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(84, 29);
            this.btnSupprimer.TabIndex = 2;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnRetour
            // 
            this.btnRetour.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnRetour.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnRetour.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetour.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnRetour.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.btnRetour.Location = new System.Drawing.Point(393, 9);
            this.btnRetour.Margin = new System.Windows.Forms.Padding(2);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(159, 29);
            this.btnRetour.TabIndex = 3;
            this.btnRetour.Text = "Retourner au menu";
            this.btnRetour.UseVisualStyleBackColor = false;
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);
            // 
            // pnlContenu
            // 
            this.pnlContenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlContenu.Controls.Add(this.gpInfosEmployes);
            this.pnlContenu.Controls.Add(this.pnlGrilleCarte);
            this.pnlContenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenu.Location = new System.Drawing.Point(0, 49);
            this.pnlContenu.Margin = new System.Windows.Forms.Padding(2);
            this.pnlContenu.Name = "pnlContenu";
            this.pnlContenu.Size = new System.Drawing.Size(570, 424);
            this.pnlContenu.TabIndex = 3;
            // 
            // gpInfosEmployes
            // 
            this.gpInfosEmployes.BackColor = System.Drawing.Color.White;
            this.gpInfosEmployes.Controls.Add(this.lblAge);
            this.gpInfosEmployes.Controls.Add(this.tbAge);
            this.gpInfosEmployes.Controls.Add(this.lblSexe);
            this.gpInfosEmployes.Controls.Add(this.tbSexe);
            this.gpInfosEmployes.Controls.Add(this.lblNoCivique);
            this.gpInfosEmployes.Controls.Add(this.tbNoCivique);
            this.gpInfosEmployes.Controls.Add(this.lblRue);
            this.gpInfosEmployes.Controls.Add(this.tbRue);
            this.gpInfosEmployes.Controls.Add(this.lblVille);
            this.gpInfosEmployes.Controls.Add(this.tbVille);
            this.gpInfosEmployes.Controls.Add(this.lblProvince);
            this.gpInfosEmployes.Controls.Add(this.tbProvince);
            this.gpInfosEmployes.Controls.Add(this.lblCodePostal);
            this.gpInfosEmployes.Controls.Add(this.tbCodePostal);
            this.gpInfosEmployes.Controls.Add(this.lblCourriel);
            this.gpInfosEmployes.Controls.Add(this.tbCourriel);
            this.gpInfosEmployes.Controls.Add(this.lblTelephone);
            this.gpInfosEmployes.Controls.Add(this.tbTelephone);
            this.gpInfosEmployes.Controls.Add(this.lblCellulaire);
            this.gpInfosEmployes.Controls.Add(this.tbCellulaire);
            this.gpInfosEmployes.Controls.Add(this.lblRemarque);
            this.gpInfosEmployes.Controls.Add(this.tbRemarque);
            this.gpInfosEmployes.Controls.Add(this.lblMotDePasse);
            this.gpInfosEmployes.Controls.Add(this.tbMotDePasse);
            this.gpInfosEmployes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.gpInfosEmployes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.gpInfosEmployes.Location = new System.Drawing.Point(18, 202);
            this.gpInfosEmployes.Margin = new System.Windows.Forms.Padding(2);
            this.gpInfosEmployes.Name = "gpInfosEmployes";
            this.gpInfosEmployes.Padding = new System.Windows.Forms.Padding(2);
            this.gpInfosEmployes.Size = new System.Drawing.Size(534, 210);
            this.gpInfosEmployes.TabIndex = 1;
            this.gpInfosEmployes.TabStop = false;
            this.gpInfosEmployes.Text = "Détails de l\'employé";
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblAge.Location = new System.Drawing.Point(14, 23);
            this.lblAge.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(31, 15);
            this.lblAge.TabIndex = 0;
            this.lblAge.Text = "Age:";
            // 
            // tbAge
            // 
            this.tbAge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbAge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbAge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbAge.Location = new System.Drawing.Point(14, 37);
            this.tbAge.Margin = new System.Windows.Forms.Padding(2);
            this.tbAge.Name = "tbAge";
            this.tbAge.ReadOnly = true;
            this.tbAge.Size = new System.Drawing.Size(60, 23);
            this.tbAge.TabIndex = 1;
            // 
            // lblSexe
            // 
            this.lblSexe.AutoSize = true;
            this.lblSexe.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSexe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblSexe.Location = new System.Drawing.Point(86, 23);
            this.lblSexe.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSexe.Name = "lblSexe";
            this.lblSexe.Size = new System.Drawing.Size(34, 15);
            this.lblSexe.TabIndex = 2;
            this.lblSexe.Text = "Sexe:";
            // 
            // tbSexe
            // 
            this.tbSexe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbSexe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbSexe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbSexe.Location = new System.Drawing.Point(86, 37);
            this.tbSexe.Margin = new System.Windows.Forms.Padding(2);
            this.tbSexe.Name = "tbSexe";
            this.tbSexe.ReadOnly = true;
            this.tbSexe.Size = new System.Drawing.Size(60, 23);
            this.tbSexe.TabIndex = 3;
            // 
            // lblNoCivique
            // 
            this.lblNoCivique.AutoSize = true;
            this.lblNoCivique.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNoCivique.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblNoCivique.Location = new System.Drawing.Point(158, 23);
            this.lblNoCivique.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNoCivique.Name = "lblNoCivique";
            this.lblNoCivique.Size = new System.Drawing.Size(95, 15);
            this.lblNoCivique.TabIndex = 4;
            this.lblNoCivique.Text = "Numéro civique:";
            // 
            // tbNoCivique
            // 
            this.tbNoCivique.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbNoCivique.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbNoCivique.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbNoCivique.Location = new System.Drawing.Point(158, 37);
            this.tbNoCivique.Margin = new System.Windows.Forms.Padding(2);
            this.tbNoCivique.Name = "tbNoCivique";
            this.tbNoCivique.ReadOnly = true;
            this.tbNoCivique.Size = new System.Drawing.Size(88, 23);
            this.tbNoCivique.TabIndex = 5;
            // 
            // lblRue
            // 
            this.lblRue.AutoSize = true;
            this.lblRue.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblRue.Location = new System.Drawing.Point(256, 23);
            this.lblRue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRue.Name = "lblRue";
            this.lblRue.Size = new System.Drawing.Size(30, 15);
            this.lblRue.TabIndex = 6;
            this.lblRue.Text = "Rue:";
            // 
            // tbRue
            // 
            this.tbRue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbRue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbRue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbRue.Location = new System.Drawing.Point(256, 37);
            this.tbRue.Margin = new System.Windows.Forms.Padding(2);
            this.tbRue.Name = "tbRue";
            this.tbRue.ReadOnly = true;
            this.tbRue.Size = new System.Drawing.Size(264, 23);
            this.tbRue.TabIndex = 7;
            // 
            // lblVille
            // 
            this.lblVille.AutoSize = true;
            this.lblVille.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblVille.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblVille.Location = new System.Drawing.Point(14, 67);
            this.lblVille.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVille.Name = "lblVille";
            this.lblVille.Size = new System.Drawing.Size(32, 15);
            this.lblVille.TabIndex = 8;
            this.lblVille.Text = "Ville:";
            // 
            // tbVille
            // 
            this.tbVille.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbVille.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbVille.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbVille.Location = new System.Drawing.Point(14, 81);
            this.tbVille.Margin = new System.Windows.Forms.Padding(2);
            this.tbVille.Name = "tbVille";
            this.tbVille.ReadOnly = true;
            this.tbVille.Size = new System.Drawing.Size(232, 23);
            this.tbVille.TabIndex = 9;
            // 
            // lblProvince
            // 
            this.lblProvince.AutoSize = true;
            this.lblProvince.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblProvince.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblProvince.Location = new System.Drawing.Point(256, 67);
            this.lblProvince.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(59, 15);
            this.lblProvince.TabIndex = 10;
            this.lblProvince.Text = "Province: ";
            // 
            // tbProvince
            // 
            this.tbProvince.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbProvince.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbProvince.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbProvince.Location = new System.Drawing.Point(256, 81);
            this.tbProvince.Margin = new System.Windows.Forms.Padding(2);
            this.tbProvince.Name = "tbProvince";
            this.tbProvince.ReadOnly = true;
            this.tbProvince.Size = new System.Drawing.Size(132, 23);
            this.tbProvince.TabIndex = 11;
            // 
            // lblCodePostal
            // 
            this.lblCodePostal.AutoSize = true;
            this.lblCodePostal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCodePostal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblCodePostal.Location = new System.Drawing.Point(400, 67);
            this.lblCodePostal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCodePostal.Name = "lblCodePostal";
            this.lblCodePostal.Size = new System.Drawing.Size(76, 15);
            this.lblCodePostal.TabIndex = 12;
            this.lblCodePostal.Text = "Code postal: ";
            // 
            // tbCodePostal
            // 
            this.tbCodePostal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbCodePostal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbCodePostal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbCodePostal.Location = new System.Drawing.Point(400, 81);
            this.tbCodePostal.Margin = new System.Windows.Forms.Padding(2);
            this.tbCodePostal.Mask = "L0L 0L0";
            this.tbCodePostal.Name = "tbCodePostal";
            this.tbCodePostal.ReadOnly = true;
            this.tbCodePostal.Size = new System.Drawing.Size(120, 23);
            this.tbCodePostal.TabIndex = 13;
            // 
            // lblCourriel
            // 
            this.lblCourriel.AutoSize = true;
            this.lblCourriel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCourriel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblCourriel.Location = new System.Drawing.Point(14, 110);
            this.lblCourriel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCourriel.Name = "lblCourriel";
            this.lblCourriel.Size = new System.Drawing.Size(52, 15);
            this.lblCourriel.TabIndex = 14;
            this.lblCourriel.Text = "Courriel:";
            // 
            // tbCourriel
            // 
            this.tbCourriel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbCourriel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbCourriel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbCourriel.Location = new System.Drawing.Point(14, 125);
            this.tbCourriel.Margin = new System.Windows.Forms.Padding(2);
            this.tbCourriel.Name = "tbCourriel";
            this.tbCourriel.ReadOnly = true;
            this.tbCourriel.Size = new System.Drawing.Size(232, 23);
            this.tbCourriel.TabIndex = 15;
            // 
            // lblTelephone
            // 
            this.lblTelephone.AutoSize = true;
            this.lblTelephone.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTelephone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblTelephone.Location = new System.Drawing.Point(256, 110);
            this.lblTelephone.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(64, 15);
            this.lblTelephone.TabIndex = 16;
            this.lblTelephone.Text = "Téléphone:";
            // 
            // tbTelephone
            // 
            this.tbTelephone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbTelephone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbTelephone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbTelephone.Location = new System.Drawing.Point(256, 125);
            this.tbTelephone.Margin = new System.Windows.Forms.Padding(2);
            this.tbTelephone.Mask = "(999) 000-0000";
            this.tbTelephone.Name = "tbTelephone";
            this.tbTelephone.ReadOnly = true;
            this.tbTelephone.Size = new System.Drawing.Size(132, 23);
            this.tbTelephone.TabIndex = 17;
            // 
            // lblCellulaire
            // 
            this.lblCellulaire.AutoSize = true;
            this.lblCellulaire.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCellulaire.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblCellulaire.Location = new System.Drawing.Point(400, 110);
            this.lblCellulaire.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCellulaire.Name = "lblCellulaire";
            this.lblCellulaire.Size = new System.Drawing.Size(59, 15);
            this.lblCellulaire.TabIndex = 18;
            this.lblCellulaire.Text = "Cellulaire:";
            // 
            // tbCellulaire
            // 
            this.tbCellulaire.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbCellulaire.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbCellulaire.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbCellulaire.Location = new System.Drawing.Point(400, 125);
            this.tbCellulaire.Margin = new System.Windows.Forms.Padding(2);
            this.tbCellulaire.Mask = "(999) 000-0000";
            this.tbCellulaire.Name = "tbCellulaire";
            this.tbCellulaire.ReadOnly = true;
            this.tbCellulaire.Size = new System.Drawing.Size(120, 23);
            this.tbCellulaire.TabIndex = 19;
            // 
            // lblRemarque
            // 
            this.lblRemarque.AutoSize = true;
            this.lblRemarque.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRemarque.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblRemarque.Location = new System.Drawing.Point(14, 154);
            this.lblRemarque.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRemarque.Name = "lblRemarque";
            this.lblRemarque.Size = new System.Drawing.Size(64, 15);
            this.lblRemarque.TabIndex = 20;
            this.lblRemarque.Text = "Remarque:";
            // 
            // tbRemarque
            // 
            this.tbRemarque.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbRemarque.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbRemarque.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbRemarque.Location = new System.Drawing.Point(14, 169);
            this.tbRemarque.Margin = new System.Windows.Forms.Padding(2);
            this.tbRemarque.Name = "tbRemarque";
            this.tbRemarque.ReadOnly = true;
            this.tbRemarque.Size = new System.Drawing.Size(320, 23);
            this.tbRemarque.TabIndex = 21;
            // 
            // lblMotDePasse
            // 
            this.lblMotDePasse.AutoSize = true;
            this.lblMotDePasse.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMotDePasse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblMotDePasse.Location = new System.Drawing.Point(345, 154);
            this.lblMotDePasse.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMotDePasse.Name = "lblMotDePasse";
            this.lblMotDePasse.Size = new System.Drawing.Size(80, 15);
            this.lblMotDePasse.TabIndex = 22;
            this.lblMotDePasse.Text = "Mot de passe:";
            // 
            // tbMotDePasse
            // 
            this.tbMotDePasse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbMotDePasse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbMotDePasse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbMotDePasse.Location = new System.Drawing.Point(345, 169);
            this.tbMotDePasse.Margin = new System.Windows.Forms.Padding(2);
            this.tbMotDePasse.Name = "tbMotDePasse";
            this.tbMotDePasse.ReadOnly = true;
            this.tbMotDePasse.Size = new System.Drawing.Size(176, 23);
            this.tbMotDePasse.TabIndex = 23;
            this.tbMotDePasse.UseSystemPasswordChar = true;
            // 
            // pnlGrilleCarte
            // 
            this.pnlGrilleCarte.BackColor = System.Drawing.Color.White;
            this.pnlGrilleCarte.Controls.Add(this.lblSectionListe);
            this.pnlGrilleCarte.Controls.Add(this.dgvEmployes);
            this.pnlGrilleCarte.Location = new System.Drawing.Point(18, 11);
            this.pnlGrilleCarte.Margin = new System.Windows.Forms.Padding(2);
            this.pnlGrilleCarte.Name = "pnlGrilleCarte";
            this.pnlGrilleCarte.Size = new System.Drawing.Size(534, 182);
            this.pnlGrilleCarte.TabIndex = 0;
            // 
            // lblSectionListe
            // 
            this.lblSectionListe.AutoSize = true;
            this.lblSectionListe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSectionListe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.lblSectionListe.Location = new System.Drawing.Point(12, 10);
            this.lblSectionListe.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSectionListe.Name = "lblSectionListe";
            this.lblSectionListe.Size = new System.Drawing.Size(125, 17);
            this.lblSectionListe.TabIndex = 0;
            this.lblSectionListe.Text = "Liste des employés";
            // 
            // dgvEmployes
            // 
            this.dgvEmployes.AllowUserToAddRows = false;
            this.dgvEmployes.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvEmployes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvEmployes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployes.BackgroundColor = System.Drawing.Color.White;
            this.dgvEmployes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dgvEmployes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvEmployes.ColumnHeadersHeight = 30;
            this.dgvEmployes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvEmployes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.No,
            this.Nom,
            this.Prenom,
            this.SalaireHoraire,
            this.NoTypeEmploye});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(235)))), ((int)(((byte)(222)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvEmployes.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvEmployes.EnableHeadersVisualStyles = false;
            this.dgvEmployes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.dgvEmployes.Location = new System.Drawing.Point(12, 29);
            this.dgvEmployes.Margin = new System.Windows.Forms.Padding(2);
            this.dgvEmployes.MultiSelect = false;
            this.dgvEmployes.Name = "dgvEmployes";
            this.dgvEmployes.ReadOnly = true;
            this.dgvEmployes.RowHeadersVisible = false;
            this.dgvEmployes.RowTemplate.Height = 26;
            this.dgvEmployes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployes.Size = new System.Drawing.Size(510, 140);
            this.dgvEmployes.TabIndex = 1;
            // 
            // No
            // 
            this.No.DataPropertyName = "No";
            this.No.FillWeight = 76.77166F;
            this.No.HeaderText = "Numéro";
            this.No.Name = "No";
            this.No.ReadOnly = true;
            // 
            // Nom
            // 
            this.Nom.DataPropertyName = "Nom";
            this.Nom.FillWeight = 60.74613F;
            this.Nom.HeaderText = "Nom";
            this.Nom.Name = "Nom";
            this.Nom.ReadOnly = true;
            // 
            // Prenom
            // 
            this.Prenom.DataPropertyName = "Prenom";
            this.Prenom.FillWeight = 93.69175F;
            this.Prenom.HeaderText = "Prénom";
            this.Prenom.Name = "Prenom";
            this.Prenom.ReadOnly = true;
            // 
            // SalaireHoraire
            // 
            this.SalaireHoraire.DataPropertyName = "SalaireHoraire";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "C2";
            dataGridViewCellStyle3.NullValue = null;
            this.SalaireHoraire.DefaultCellStyle = dataGridViewCellStyle3;
            this.SalaireHoraire.FillWeight = 94.60755F;
            this.SalaireHoraire.HeaderText = "Salaire";
            this.SalaireHoraire.Name = "SalaireHoraire";
            this.SalaireHoraire.ReadOnly = true;
            // 
            // NoTypeEmploye
            // 
            this.NoTypeEmploye.DataPropertyName = "NoTypeEmploye";
            this.NoTypeEmploye.FillWeight = 174.1829F;
            this.NoTypeEmploye.HeaderText = "Type d\'employé";
            this.NoTypeEmploye.Name = "NoTypeEmploye";
            this.NoTypeEmploye.ReadOnly = true;
            // 
            // employesBindingSource
            // 
            this.employesBindingSource.DataSource = typeof(GestionClubsGolf.Data.Employes);
            this.employesBindingSource.CurrentChanged += new System.EventHandler(this.employesBindingSource_CurrentChanged);
            // 
            // frmGestionEmployes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(570, 520);
            this.Controls.Add(this.pnlContenu);
            this.Controls.Add(this.pnlBas);
            this.Controls.Add(this.pnlAccent);
            this.Controls.Add(this.pnlEntete);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmGestionEmployes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion des employés";
            this.Load += new System.EventHandler(this.frmGestionEmployes_Load);
            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            this.pnlBas.ResumeLayout(false);
            this.pnlContenu.ResumeLayout(false);
            this.gpInfosEmployes.ResumeLayout(false);
            this.gpInfosEmployes.PerformLayout();
            this.pnlGrilleCarte.ResumeLayout(false);
            this.pnlGrilleCarte.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.employesBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.Panel pnlBas;
        private System.Windows.Forms.Panel pnlContenu;
        private System.Windows.Forms.Panel pnlGrilleCarte;
        private System.Windows.Forms.Label lblSectionListe;
        private System.Windows.Forms.BindingSource employesBindingSource;
        private System.Windows.Forms.DataGridView dgvEmployes;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnRetour;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.GroupBox gpInfosEmployes;
        private System.Windows.Forms.Label lblCourriel;
        private System.Windows.Forms.TextBox tbCourriel;
        private System.Windows.Forms.Label lblCellulaire;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.Label lblRue;
        private System.Windows.Forms.TextBox tbRue;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.TextBox tbAge;
        private System.Windows.Forms.Label lblSexe;
        private System.Windows.Forms.TextBox tbSexe;
        private System.Windows.Forms.Label lblRemarque;
        private System.Windows.Forms.TextBox tbRemarque;
        private System.Windows.Forms.Label lblMotDePasse;
        private System.Windows.Forms.TextBox tbMotDePasse;
        private System.Windows.Forms.Label lblNoCivique;
        private System.Windows.Forms.TextBox tbNoCivique;
        private System.Windows.Forms.Label lblVille;
        private System.Windows.Forms.TextBox tbVille;
        private System.Windows.Forms.Label lblCodePostal;
        private System.Windows.Forms.Label lblProvince;
        private System.Windows.Forms.TextBox tbProvince;
        private System.Windows.Forms.MaskedTextBox tbTelephone;
        private System.Windows.Forms.MaskedTextBox tbCodePostal;
        private System.Windows.Forms.MaskedTextBox tbCellulaire;
        private System.Windows.Forms.DataGridViewTextBoxColumn No;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nom;
        private System.Windows.Forms.DataGridViewTextBoxColumn Prenom;
        private System.Windows.Forms.DataGridViewTextBoxColumn SalaireHoraire;
        private System.Windows.Forms.DataGridViewTextBoxColumn NoTypeEmploye;
    }
}