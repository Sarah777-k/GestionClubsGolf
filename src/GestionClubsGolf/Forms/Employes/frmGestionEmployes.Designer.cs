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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.employesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dgvEmployes = new System.Windows.Forms.DataGridView();
            this.No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Prenom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SalaireHoraire = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NoTypeEmploye = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnRetour = new System.Windows.Forms.Button();
            this.lblTitre = new System.Windows.Forms.Label();
            this.gpInfosEmployes = new System.Windows.Forms.GroupBox();
            this.tbCodePostal = new System.Windows.Forms.MaskedTextBox();
            this.tbCellulaire = new System.Windows.Forms.MaskedTextBox();
            this.tbTelephone = new System.Windows.Forms.MaskedTextBox();
            this.lblCodePostal = new System.Windows.Forms.Label();
            this.lblProvince = new System.Windows.Forms.Label();
            this.tbProvince = new System.Windows.Forms.TextBox();
            this.lblVille = new System.Windows.Forms.Label();
            this.tbVille = new System.Windows.Forms.TextBox();
            this.lblNoCivique = new System.Windows.Forms.Label();
            this.tbNoCivique = new System.Windows.Forms.TextBox();
            this.lblMotDePasse = new System.Windows.Forms.Label();
            this.tbMotDePasse = new System.Windows.Forms.TextBox();
            this.lblRemarque = new System.Windows.Forms.Label();
            this.tbRemarque = new System.Windows.Forms.TextBox();
            this.lblCourriel = new System.Windows.Forms.Label();
            this.tbCourriel = new System.Windows.Forms.TextBox();
            this.lblCellulaire = new System.Windows.Forms.Label();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.lblRue = new System.Windows.Forms.Label();
            this.tbRue = new System.Windows.Forms.TextBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.tbAge = new System.Windows.Forms.TextBox();
            this.lblSexe = new System.Windows.Forms.Label();
            this.tbSexe = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.employesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployes)).BeginInit();
            this.gpInfosEmployes.SuspendLayout();
            this.SuspendLayout();
            // 
            // employesBindingSource
            // 
            this.employesBindingSource.DataSource = typeof(GestionClubsGolf.Data.Employes);
            this.employesBindingSource.CurrentChanged += new System.EventHandler(this.employesBindingSource_CurrentChanged);
            // 
            // dgvEmployes
            // 
            this.dgvEmployes.AllowUserToAddRows = false;
            this.dgvEmployes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmployes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.No,
            this.Nom,
            this.Prenom,
            this.SalaireHoraire,
            this.NoTypeEmploye});
            this.dgvEmployes.Location = new System.Drawing.Point(26, 72);
            this.dgvEmployes.MultiSelect = false;
            this.dgvEmployes.Name = "dgvEmployes";
            this.dgvEmployes.ReadOnly = true;
            this.dgvEmployes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployes.Size = new System.Drawing.Size(673, 161);
            this.dgvEmployes.TabIndex = 1;
            // 
            // No
            // 
            this.No.DataPropertyName = "No";
            this.No.HeaderText = "Numéro";
            this.No.Name = "No";
            this.No.ReadOnly = true;
            // 
            // Nom
            // 
            this.Nom.DataPropertyName = "Nom";
            this.Nom.HeaderText = "Nom";
            this.Nom.Name = "Nom";
            this.Nom.ReadOnly = true;
            // 
            // Prenom
            // 
            this.Prenom.DataPropertyName = "Prenom";
            this.Prenom.HeaderText = "Prénom";
            this.Prenom.Name = "Prenom";
            this.Prenom.ReadOnly = true;
            // 
            // SalaireHoraire
            // 
            this.SalaireHoraire.DataPropertyName = "SalaireHoraire";
            dataGridViewCellStyle2.Format = "C2";
            dataGridViewCellStyle2.NullValue = null;
            this.SalaireHoraire.DefaultCellStyle = dataGridViewCellStyle2;
            this.SalaireHoraire.HeaderText = "Salaire";
            this.SalaireHoraire.Name = "SalaireHoraire";
            this.SalaireHoraire.ReadOnly = true;
            // 
            // NoTypeEmploye
            // 
            this.NoTypeEmploye.DataPropertyName = "NoTypeEmploye";
            this.NoTypeEmploye.HeaderText = "Type d\'employé";
            this.NoTypeEmploye.Name = "NoTypeEmploye";
            this.NoTypeEmploye.ReadOnly = true;
            // 
            // btnModifier
            // 
            this.btnModifier.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifier.Location = new System.Drawing.Point(148, 525);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(95, 25);
            this.btnModifier.TabIndex = 4;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.UseVisualStyleBackColor = true;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAjouter.Location = new System.Drawing.Point(26, 525);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(95, 25);
            this.btnAjouter.TabIndex = 3;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSupprimer.Location = new System.Drawing.Point(269, 525);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(95, 25);
            this.btnSupprimer.TabIndex = 5;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = true;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnRetour
            // 
            this.btnRetour.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRetour.Location = new System.Drawing.Point(544, 525);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(145, 25);
            this.btnRetour.TabIndex = 6;
            this.btnRetour.Text = "Retourner au menu";
            this.btnRetour.UseVisualStyleBackColor = true;
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitre.Location = new System.Drawing.Point(22, 9);
            this.lblTitre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(176, 21);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Gestion des employés";
            // 
            // gpInfosEmployes
            // 
            this.gpInfosEmployes.Controls.Add(this.tbCodePostal);
            this.gpInfosEmployes.Controls.Add(this.tbCellulaire);
            this.gpInfosEmployes.Controls.Add(this.tbTelephone);
            this.gpInfosEmployes.Controls.Add(this.lblCodePostal);
            this.gpInfosEmployes.Controls.Add(this.lblProvince);
            this.gpInfosEmployes.Controls.Add(this.tbProvince);
            this.gpInfosEmployes.Controls.Add(this.lblVille);
            this.gpInfosEmployes.Controls.Add(this.tbVille);
            this.gpInfosEmployes.Controls.Add(this.lblNoCivique);
            this.gpInfosEmployes.Controls.Add(this.tbNoCivique);
            this.gpInfosEmployes.Controls.Add(this.lblMotDePasse);
            this.gpInfosEmployes.Controls.Add(this.tbMotDePasse);
            this.gpInfosEmployes.Controls.Add(this.lblRemarque);
            this.gpInfosEmployes.Controls.Add(this.tbRemarque);
            this.gpInfosEmployes.Controls.Add(this.lblCourriel);
            this.gpInfosEmployes.Controls.Add(this.tbCourriel);
            this.gpInfosEmployes.Controls.Add(this.lblCellulaire);
            this.gpInfosEmployes.Controls.Add(this.lblTelephone);
            this.gpInfosEmployes.Controls.Add(this.lblRue);
            this.gpInfosEmployes.Controls.Add(this.tbRue);
            this.gpInfosEmployes.Controls.Add(this.lblAge);
            this.gpInfosEmployes.Controls.Add(this.tbAge);
            this.gpInfosEmployes.Controls.Add(this.lblSexe);
            this.gpInfosEmployes.Controls.Add(this.tbSexe);
            this.gpInfosEmployes.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpInfosEmployes.Location = new System.Drawing.Point(25, 263);
            this.gpInfosEmployes.Name = "gpInfosEmployes";
            this.gpInfosEmployes.Size = new System.Drawing.Size(674, 250);
            this.gpInfosEmployes.TabIndex = 2;
            this.gpInfosEmployes.TabStop = false;
            this.gpInfosEmployes.Text = "Détails de l\'employé";
            // 
            // tbCodePostal
            // 
            this.tbCodePostal.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCodePostal.Location = new System.Drawing.Point(562, 91);
            this.tbCodePostal.Mask = "L0L 0L0";
            this.tbCodePostal.Name = "tbCodePostal";
            this.tbCodePostal.ReadOnly = true;
            this.tbCodePostal.Size = new System.Drawing.Size(95, 22);
            this.tbCodePostal.TabIndex = 13;
            // 
            // tbCellulaire
            // 
            this.tbCellulaire.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCellulaire.Location = new System.Drawing.Point(500, 147);
            this.tbCellulaire.Mask = "(999) 000-0000";
            this.tbCellulaire.Name = "tbCellulaire";
            this.tbCellulaire.ReadOnly = true;
            this.tbCellulaire.Size = new System.Drawing.Size(116, 22);
            this.tbCellulaire.TabIndex = 19;
            // 
            // tbTelephone
            // 
            this.tbTelephone.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTelephone.Location = new System.Drawing.Point(352, 147);
            this.tbTelephone.Mask = "(999) 000-0000";
            this.tbTelephone.Name = "tbTelephone";
            this.tbTelephone.ReadOnly = true;
            this.tbTelephone.Size = new System.Drawing.Size(116, 22);
            this.tbTelephone.TabIndex = 17;
            // 
            // lblCodePostal
            // 
            this.lblCodePostal.AutoSize = true;
            this.lblCodePostal.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodePostal.Location = new System.Drawing.Point(559, 75);
            this.lblCodePostal.Name = "lblCodePostal";
            this.lblCodePostal.Size = new System.Drawing.Size(75, 13);
            this.lblCodePostal.TabIndex = 12;
            this.lblCodePostal.Text = "Code postal: ";
            // 
            // lblProvince
            // 
            this.lblProvince.AutoSize = true;
            this.lblProvince.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProvince.Location = new System.Drawing.Point(480, 75);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(56, 13);
            this.lblProvince.TabIndex = 10;
            this.lblProvince.Text = "Province: ";
            // 
            // tbProvince
            // 
            this.tbProvince.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbProvince.Location = new System.Drawing.Point(483, 91);
            this.tbProvince.Name = "tbProvince";
            this.tbProvince.ReadOnly = true;
            this.tbProvince.Size = new System.Drawing.Size(63, 22);
            this.tbProvince.TabIndex = 11;
            // 
            // lblVille
            // 
            this.lblVille.AutoSize = true;
            this.lblVille.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVille.Location = new System.Drawing.Point(349, 75);
            this.lblVille.Name = "lblVille";
            this.lblVille.Size = new System.Drawing.Size(32, 13);
            this.lblVille.TabIndex = 8;
            this.lblVille.Text = "Ville:";
            // 
            // tbVille
            // 
            this.tbVille.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbVille.Location = new System.Drawing.Point(352, 91);
            this.tbVille.Name = "tbVille";
            this.tbVille.ReadOnly = true;
            this.tbVille.Size = new System.Drawing.Size(116, 22);
            this.tbVille.TabIndex = 9;
            // 
            // lblNoCivique
            // 
            this.lblNoCivique.AutoSize = true;
            this.lblNoCivique.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoCivique.Location = new System.Drawing.Point(34, 75);
            this.lblNoCivique.Name = "lblNoCivique";
            this.lblNoCivique.Size = new System.Drawing.Size(90, 13);
            this.lblNoCivique.TabIndex = 4;
            this.lblNoCivique.Text = "Numéro civique:";
            // 
            // tbNoCivique
            // 
            this.tbNoCivique.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNoCivique.Location = new System.Drawing.Point(37, 91);
            this.tbNoCivique.Name = "tbNoCivique";
            this.tbNoCivique.ReadOnly = true;
            this.tbNoCivique.Size = new System.Drawing.Size(87, 22);
            this.tbNoCivique.TabIndex = 5;
            // 
            // lblMotDePasse
            // 
            this.lblMotDePasse.AutoSize = true;
            this.lblMotDePasse.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMotDePasse.Location = new System.Drawing.Point(349, 190);
            this.lblMotDePasse.Name = "lblMotDePasse";
            this.lblMotDePasse.Size = new System.Drawing.Size(79, 13);
            this.lblMotDePasse.TabIndex = 22;
            this.lblMotDePasse.Text = "Mot de passe:";
            // 
            // tbMotDePasse
            // 
            this.tbMotDePasse.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbMotDePasse.Location = new System.Drawing.Point(352, 206);
            this.tbMotDePasse.Name = "tbMotDePasse";
            this.tbMotDePasse.ReadOnly = true;
            this.tbMotDePasse.Size = new System.Drawing.Size(184, 22);
            this.tbMotDePasse.TabIndex = 23;
            this.tbMotDePasse.UseSystemPasswordChar = true;
            // 
            // lblRemarque
            // 
            this.lblRemarque.AutoSize = true;
            this.lblRemarque.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemarque.Location = new System.Drawing.Point(34, 190);
            this.lblRemarque.Name = "lblRemarque";
            this.lblRemarque.Size = new System.Drawing.Size(62, 13);
            this.lblRemarque.TabIndex = 20;
            this.lblRemarque.Text = "Remarque:";
            // 
            // tbRemarque
            // 
            this.tbRemarque.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRemarque.Location = new System.Drawing.Point(37, 206);
            this.tbRemarque.Name = "tbRemarque";
            this.tbRemarque.ReadOnly = true;
            this.tbRemarque.Size = new System.Drawing.Size(286, 22);
            this.tbRemarque.TabIndex = 21;
            // 
            // lblCourriel
            // 
            this.lblCourriel.AutoSize = true;
            this.lblCourriel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCourriel.Location = new System.Drawing.Point(34, 131);
            this.lblCourriel.Name = "lblCourriel";
            this.lblCourriel.Size = new System.Drawing.Size(51, 13);
            this.lblCourriel.TabIndex = 14;
            this.lblCourriel.Text = "Courriel:";
            // 
            // tbCourriel
            // 
            this.tbCourriel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCourriel.Location = new System.Drawing.Point(37, 147);
            this.tbCourriel.Name = "tbCourriel";
            this.tbCourriel.ReadOnly = true;
            this.tbCourriel.Size = new System.Drawing.Size(286, 22);
            this.tbCourriel.TabIndex = 15;
            // 
            // lblCellulaire
            // 
            this.lblCellulaire.AutoSize = true;
            this.lblCellulaire.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCellulaire.Location = new System.Drawing.Point(497, 131);
            this.lblCellulaire.Name = "lblCellulaire";
            this.lblCellulaire.Size = new System.Drawing.Size(58, 13);
            this.lblCellulaire.TabIndex = 18;
            this.lblCellulaire.Text = "Cellulaire:";
            // 
            // lblTelephone
            // 
            this.lblTelephone.AutoSize = true;
            this.lblTelephone.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelephone.Location = new System.Drawing.Point(349, 131);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(64, 13);
            this.lblTelephone.TabIndex = 16;
            this.lblTelephone.Text = "Téléphone:";
            // 
            // lblRue
            // 
            this.lblRue.AutoSize = true;
            this.lblRue.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRue.Location = new System.Drawing.Point(151, 75);
            this.lblRue.Name = "lblRue";
            this.lblRue.Size = new System.Drawing.Size(30, 13);
            this.lblRue.TabIndex = 6;
            this.lblRue.Text = "Rue:";
            // 
            // tbRue
            // 
            this.tbRue.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRue.Location = new System.Drawing.Point(154, 91);
            this.tbRue.Name = "tbRue";
            this.tbRue.ReadOnly = true;
            this.tbRue.Size = new System.Drawing.Size(169, 22);
            this.tbRue.TabIndex = 7;
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAge.Location = new System.Drawing.Point(34, 22);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(30, 13);
            this.lblAge.TabIndex = 0;
            this.lblAge.Text = "Age:";
            // 
            // tbAge
            // 
            this.tbAge.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbAge.Location = new System.Drawing.Point(37, 38);
            this.tbAge.Name = "tbAge";
            this.tbAge.ReadOnly = true;
            this.tbAge.Size = new System.Drawing.Size(58, 22);
            this.tbAge.TabIndex = 1;
            // 
            // lblSexe
            // 
            this.lblSexe.AutoSize = true;
            this.lblSexe.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSexe.Location = new System.Drawing.Point(151, 22);
            this.lblSexe.Name = "lblSexe";
            this.lblSexe.Size = new System.Drawing.Size(33, 13);
            this.lblSexe.TabIndex = 2;
            this.lblSexe.Text = "Sexe:";
            // 
            // tbSexe
            // 
            this.tbSexe.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSexe.Location = new System.Drawing.Point(154, 38);
            this.tbSexe.Name = "tbSexe";
            this.tbSexe.ReadOnly = true;
            this.tbSexe.Size = new System.Drawing.Size(64, 22);
            this.tbSexe.TabIndex = 3;
            // 
            // frmGestionEmployes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(723, 562);
            this.Controls.Add(this.gpInfosEmployes);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.btnRetour);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.dgvEmployes);
            this.Name = "frmGestionEmployes";
            this.Text = "Gestion des employés";
            this.Load += new System.EventHandler(this.frmGestionEmployes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.employesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployes)).EndInit();
            this.gpInfosEmployes.ResumeLayout(false);
            this.gpInfosEmployes.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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