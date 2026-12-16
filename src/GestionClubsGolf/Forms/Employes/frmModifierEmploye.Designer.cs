namespace GestionClubsGolf.Forms.Employes
{
    partial class frmModifierEmploye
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
            this.pnlEntete = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.pnlBas = new System.Windows.Forms.Panel();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.pnlContenu = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblTypeEmploye = new System.Windows.Forms.Label();
            this.cmbTypesEmploye = new System.Windows.Forms.ComboBox();
            this.lblSalaireHoraire = new System.Windows.Forms.Label();
            this.nudSalaire = new System.Windows.Forms.NumericUpDown();
            this.lblMotDePasse = new System.Windows.Forms.Label();
            this.tbMotDePasse = new System.Windows.Forms.TextBox();
            this.lblRemarque = new System.Windows.Forms.Label();
            this.tbRemarque = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblNumero = new System.Windows.Forms.Label();
            this.tbNo = new System.Windows.Forms.TextBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.tbNom = new System.Windows.Forms.TextBox();
            this.lblPrenom = new System.Windows.Forms.Label();
            this.tbPrenom = new System.Windows.Forms.TextBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.nudAge = new System.Windows.Forms.NumericUpDown();
            this.lblSexe = new System.Windows.Forms.Label();
            this.cmbSexe = new System.Windows.Forms.ComboBox();
            this.lblNoCivique = new System.Windows.Forms.Label();
            this.tbNoCivique = new System.Windows.Forms.TextBox();
            this.lblRue = new System.Windows.Forms.Label();
            this.tbRue = new System.Windows.Forms.TextBox();
            this.lblVille = new System.Windows.Forms.Label();
            this.tbVille = new System.Windows.Forms.TextBox();
            this.lblProvince = new System.Windows.Forms.Label();
            this.cmbProvinces = new System.Windows.Forms.ComboBox();
            this.lblCodePostal = new System.Windows.Forms.Label();
            this.tbCodePostal = new System.Windows.Forms.MaskedTextBox();
            this.lblCourriel = new System.Windows.Forms.Label();
            this.tbCourriel = new System.Windows.Forms.TextBox();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.tbTelephone = new System.Windows.Forms.MaskedTextBox();
            this.lblCellulaire = new System.Windows.Forms.Label();
            this.tbCellulaire = new System.Windows.Forms.MaskedTextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlEntete.SuspendLayout();
            this.pnlBas.SuspendLayout();
            this.pnlContenu.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalaire)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlEntete
            // 
            this.pnlEntete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.pnlEntete.Controls.Add(this.lblTitre);
            this.pnlEntete.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEntete.Location = new System.Drawing.Point(0, 0);
            this.pnlEntete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlEntete.Name = "pnlEntete";
            this.pnlEntete.Size = new System.Drawing.Size(591, 46);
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
            this.lblTitre.Size = new System.Drawing.Size(315, 25);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Modification d\'un employé existant";
            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(67)))));
            this.pnlAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccent.Location = new System.Drawing.Point(0, 46);
            this.pnlAccent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(591, 3);
            this.pnlAccent.TabIndex = 1;
            // 
            // pnlBas
            // 
            this.pnlBas.BackColor = System.Drawing.Color.White;
            this.pnlBas.Controls.Add(this.btnAnnuler);
            this.pnlBas.Controls.Add(this.btnEnregistrer);
            this.pnlBas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBas.Location = new System.Drawing.Point(0, 457);
            this.pnlBas.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlBas.Name = "pnlBas";
            this.pnlBas.Size = new System.Drawing.Size(591, 47);
            this.pnlBas.TabIndex = 2;
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnAnnuler.CausesValidation = false;
            this.btnAnnuler.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnAnnuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnnuler.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnAnnuler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.btnAnnuler.Location = new System.Drawing.Point(388, 9);
            this.btnAnnuler.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(87, 29);
            this.btnAnnuler.TabIndex = 0;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = false;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(67)))));
            this.btnEnregistrer.FlatAppearance.BorderSize = 0;
            this.btnEnregistrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnregistrer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEnregistrer.ForeColor = System.Drawing.Color.White;
            this.btnEnregistrer.Location = new System.Drawing.Point(483, 9);
            this.btnEnregistrer.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(90, 29);
            this.btnEnregistrer.TabIndex = 1;
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = false;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // pnlContenu
            // 
            this.pnlContenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlContenu.Controls.Add(this.groupBox2);
            this.pnlContenu.Controls.Add(this.groupBox1);
            this.pnlContenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenu.Location = new System.Drawing.Point(0, 49);
            this.pnlContenu.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlContenu.Name = "pnlContenu";
            this.pnlContenu.Size = new System.Drawing.Size(591, 408);
            this.pnlContenu.TabIndex = 3;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.White;
            this.groupBox2.Controls.Add(this.lblTypeEmploye);
            this.groupBox2.Controls.Add(this.cmbTypesEmploye);
            this.groupBox2.Controls.Add(this.lblSalaireHoraire);
            this.groupBox2.Controls.Add(this.nudSalaire);
            this.groupBox2.Controls.Add(this.lblMotDePasse);
            this.groupBox2.Controls.Add(this.tbMotDePasse);
            this.groupBox2.Controls.Add(this.lblRemarque);
            this.groupBox2.Controls.Add(this.tbRemarque);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.groupBox2.Location = new System.Drawing.Point(18, 234);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Size = new System.Drawing.Size(555, 161);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Informations d\'emploi et accès";
            // 
            // lblTypeEmploye
            // 
            this.lblTypeEmploye.AutoSize = true;
            this.lblTypeEmploye.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTypeEmploye.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblTypeEmploye.Location = new System.Drawing.Point(14, 23);
            this.lblTypeEmploye.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTypeEmploye.Name = "lblTypeEmploye";
            this.lblTypeEmploye.Size = new System.Drawing.Size(93, 15);
            this.lblTypeEmploye.TabIndex = 0;
            this.lblTypeEmploye.Text = "Type d\'employé:";
            // 
            // cmbTypesEmploye
            // 
            this.cmbTypesEmploye.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.cmbTypesEmploye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTypesEmploye.Enabled = false;
            this.cmbTypesEmploye.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbTypesEmploye.FormattingEnabled = true;
            this.cmbTypesEmploye.Location = new System.Drawing.Point(14, 37);
            this.cmbTypesEmploye.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbTypesEmploye.Name = "cmbTypesEmploye";
            this.cmbTypesEmploye.Size = new System.Drawing.Size(162, 23);
            this.cmbTypesEmploye.TabIndex = 1;
            // 
            // lblSalaireHoraire
            // 
            this.lblSalaireHoraire.AutoSize = true;
            this.lblSalaireHoraire.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSalaireHoraire.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblSalaireHoraire.Location = new System.Drawing.Point(186, 23);
            this.lblSalaireHoraire.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSalaireHoraire.Name = "lblSalaireHoraire";
            this.lblSalaireHoraire.Size = new System.Drawing.Size(84, 15);
            this.lblSalaireHoraire.TabIndex = 2;
            this.lblSalaireHoraire.Text = "Salaire horaire:";
            // 
            // nudSalaire
            // 
            this.nudSalaire.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.nudSalaire.DecimalPlaces = 2;
            this.nudSalaire.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudSalaire.Location = new System.Drawing.Point(186, 37);
            this.nudSalaire.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudSalaire.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nudSalaire.Minimum = new decimal(new int[] {
            17,
            0,
            0,
            0});
            this.nudSalaire.Name = "nudSalaire";
            this.nudSalaire.Size = new System.Drawing.Size(120, 23);
            this.nudSalaire.TabIndex = 3;
            this.nudSalaire.Value = new decimal(new int[] {
            17,
            0,
            0,
            0});
            // 
            // lblMotDePasse
            // 
            this.lblMotDePasse.AutoSize = true;
            this.lblMotDePasse.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMotDePasse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblMotDePasse.Location = new System.Drawing.Point(318, 23);
            this.lblMotDePasse.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMotDePasse.Name = "lblMotDePasse";
            this.lblMotDePasse.Size = new System.Drawing.Size(80, 15);
            this.lblMotDePasse.TabIndex = 4;
            this.lblMotDePasse.Text = "Mot de passe:";
            // 
            // tbMotDePasse
            // 
            this.tbMotDePasse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbMotDePasse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbMotDePasse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbMotDePasse.Location = new System.Drawing.Point(318, 37);
            this.tbMotDePasse.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbMotDePasse.Name = "tbMotDePasse";
            this.tbMotDePasse.Size = new System.Drawing.Size(224, 23);
            this.tbMotDePasse.TabIndex = 5;
            this.tbMotDePasse.Validating += new System.ComponentModel.CancelEventHandler(this.tbMotDePasse_Validating);
            // 
            // lblRemarque
            // 
            this.lblRemarque.AutoSize = true;
            this.lblRemarque.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRemarque.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblRemarque.Location = new System.Drawing.Point(14, 70);
            this.lblRemarque.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRemarque.Name = "lblRemarque";
            this.lblRemarque.Size = new System.Drawing.Size(64, 15);
            this.lblRemarque.TabIndex = 6;
            this.lblRemarque.Text = "Remarque:";
            // 
            // tbRemarque
            // 
            this.tbRemarque.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbRemarque.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbRemarque.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbRemarque.Location = new System.Drawing.Point(14, 84);
            this.tbRemarque.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbRemarque.Name = "tbRemarque";
            this.tbRemarque.Size = new System.Drawing.Size(528, 23);
            this.tbRemarque.TabIndex = 7;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.lblNumero);
            this.groupBox1.Controls.Add(this.tbNo);
            this.groupBox1.Controls.Add(this.lblNom);
            this.groupBox1.Controls.Add(this.tbNom);
            this.groupBox1.Controls.Add(this.lblPrenom);
            this.groupBox1.Controls.Add(this.tbPrenom);
            this.groupBox1.Controls.Add(this.lblAge);
            this.groupBox1.Controls.Add(this.nudAge);
            this.groupBox1.Controls.Add(this.lblSexe);
            this.groupBox1.Controls.Add(this.cmbSexe);
            this.groupBox1.Controls.Add(this.lblNoCivique);
            this.groupBox1.Controls.Add(this.tbNoCivique);
            this.groupBox1.Controls.Add(this.lblRue);
            this.groupBox1.Controls.Add(this.tbRue);
            this.groupBox1.Controls.Add(this.lblVille);
            this.groupBox1.Controls.Add(this.tbVille);
            this.groupBox1.Controls.Add(this.lblProvince);
            this.groupBox1.Controls.Add(this.cmbProvinces);
            this.groupBox1.Controls.Add(this.lblCodePostal);
            this.groupBox1.Controls.Add(this.tbCodePostal);
            this.groupBox1.Controls.Add(this.lblCourriel);
            this.groupBox1.Controls.Add(this.tbCourriel);
            this.groupBox1.Controls.Add(this.lblTelephone);
            this.groupBox1.Controls.Add(this.tbTelephone);
            this.groupBox1.Controls.Add(this.lblCellulaire);
            this.groupBox1.Controls.Add(this.tbCellulaire);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.groupBox1.Location = new System.Drawing.Point(18, 11);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(555, 214);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Informations personnelles et coordonnées";
            // 
            // lblNumero
            // 
            this.lblNumero.AutoSize = true;
            this.lblNumero.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNumero.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblNumero.Location = new System.Drawing.Point(14, 23);
            this.lblNumero.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(54, 15);
            this.lblNumero.TabIndex = 0;
            this.lblNumero.Text = "Numéro:";
            // 
            // tbNo
            // 
            this.tbNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.tbNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbNo.Enabled = false;
            this.tbNo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tbNo.Location = new System.Drawing.Point(14, 37);
            this.tbNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbNo.Name = "tbNo";
            this.tbNo.Size = new System.Drawing.Size(88, 23);
            this.tbNo.TabIndex = 1;
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblNom.Location = new System.Drawing.Point(110, 23);
            this.lblNom.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(37, 15);
            this.lblNom.TabIndex = 2;
            this.lblNom.Text = "Nom:";
            // 
            // tbNom
            // 
            this.tbNom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbNom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbNom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbNom.Location = new System.Drawing.Point(110, 37);
            this.tbNom.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbNom.Name = "tbNom";
            this.tbNom.Size = new System.Drawing.Size(118, 23);
            this.tbNom.TabIndex = 3;
            this.tbNom.Validating += new System.ComponentModel.CancelEventHandler(this.tbNom_Validating);
            // 
            // lblPrenom
            // 
            this.lblPrenom.AutoSize = true;
            this.lblPrenom.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPrenom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblPrenom.Location = new System.Drawing.Point(236, 23);
            this.lblPrenom.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.Size = new System.Drawing.Size(52, 15);
            this.lblPrenom.TabIndex = 4;
            this.lblPrenom.Text = "Prénom:";
            // 
            // tbPrenom
            // 
            this.tbPrenom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbPrenom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbPrenom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbPrenom.Location = new System.Drawing.Point(236, 37);
            this.tbPrenom.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbPrenom.Name = "tbPrenom";
            this.tbPrenom.Size = new System.Drawing.Size(130, 23);
            this.tbPrenom.TabIndex = 5;
            this.tbPrenom.Validating += new System.ComponentModel.CancelEventHandler(this.tbPrenom_Validating);
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblAge.Location = new System.Drawing.Point(374, 23);
            this.lblAge.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(31, 15);
            this.lblAge.TabIndex = 6;
            this.lblAge.Text = "Âge:";
            // 
            // nudAge
            // 
            this.nudAge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.nudAge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudAge.Location = new System.Drawing.Point(374, 37);
            this.nudAge.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudAge.Maximum = new decimal(new int[] {
            65,
            0,
            0,
            0});
            this.nudAge.Minimum = new decimal(new int[] {
            16,
            0,
            0,
            0});
            this.nudAge.Name = "nudAge";
            this.nudAge.Size = new System.Drawing.Size(72, 23);
            this.nudAge.TabIndex = 7;
            this.nudAge.Value = new decimal(new int[] {
            16,
            0,
            0,
            0});
            // 
            // lblSexe
            // 
            this.lblSexe.AutoSize = true;
            this.lblSexe.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSexe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblSexe.Location = new System.Drawing.Point(454, 23);
            this.lblSexe.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSexe.Name = "lblSexe";
            this.lblSexe.Size = new System.Drawing.Size(34, 15);
            this.lblSexe.TabIndex = 8;
            this.lblSexe.Text = "Sexe:";
            // 
            // cmbSexe
            // 
            this.cmbSexe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.cmbSexe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSexe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbSexe.FormattingEnabled = true;
            this.cmbSexe.Items.AddRange(new object[] {
            "H",
            "F"});
            this.cmbSexe.Location = new System.Drawing.Point(454, 37);
            this.cmbSexe.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbSexe.Name = "cmbSexe";
            this.cmbSexe.Size = new System.Drawing.Size(88, 23);
            this.cmbSexe.TabIndex = 9;
            this.cmbSexe.Validating += new System.ComponentModel.CancelEventHandler(this.cmbSexe_Validating);
            // 
            // lblNoCivique
            // 
            this.lblNoCivique.AutoSize = true;
            this.lblNoCivique.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNoCivique.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblNoCivique.Location = new System.Drawing.Point(14, 70);
            this.lblNoCivique.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNoCivique.Name = "lblNoCivique";
            this.lblNoCivique.Size = new System.Drawing.Size(95, 15);
            this.lblNoCivique.TabIndex = 10;
            this.lblNoCivique.Text = "Numéro civique:";
            // 
            // tbNoCivique
            // 
            this.tbNoCivique.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbNoCivique.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbNoCivique.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbNoCivique.Location = new System.Drawing.Point(14, 84);
            this.tbNoCivique.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbNoCivique.Name = "tbNoCivique";
            this.tbNoCivique.Size = new System.Drawing.Size(88, 23);
            this.tbNoCivique.TabIndex = 11;
            this.tbNoCivique.Validating += new System.ComponentModel.CancelEventHandler(this.tbNoCivique_Validating);
            // 
            // lblRue
            // 
            this.lblRue.AutoSize = true;
            this.lblRue.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblRue.Location = new System.Drawing.Point(110, 70);
            this.lblRue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRue.Name = "lblRue";
            this.lblRue.Size = new System.Drawing.Size(30, 15);
            this.lblRue.TabIndex = 12;
            this.lblRue.Text = "Rue:";
            // 
            // tbRue
            // 
            this.tbRue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbRue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbRue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbRue.Location = new System.Drawing.Point(110, 84);
            this.tbRue.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbRue.Name = "tbRue";
            this.tbRue.Size = new System.Drawing.Size(160, 23);
            this.tbRue.TabIndex = 13;
            this.tbRue.Validating += new System.ComponentModel.CancelEventHandler(this.tbRue_Validating);
            // 
            // lblVille
            // 
            this.lblVille.AutoSize = true;
            this.lblVille.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblVille.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblVille.Location = new System.Drawing.Point(278, 70);
            this.lblVille.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVille.Name = "lblVille";
            this.lblVille.Size = new System.Drawing.Size(32, 15);
            this.lblVille.TabIndex = 14;
            this.lblVille.Text = "Ville:";
            // 
            // tbVille
            // 
            this.tbVille.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbVille.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbVille.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbVille.Location = new System.Drawing.Point(278, 84);
            this.tbVille.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbVille.Name = "tbVille";
            this.tbVille.Size = new System.Drawing.Size(94, 23);
            this.tbVille.TabIndex = 15;
            this.tbVille.Validating += new System.ComponentModel.CancelEventHandler(this.tbVille_Validating);
            // 
            // lblProvince
            // 
            this.lblProvince.AutoSize = true;
            this.lblProvince.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblProvince.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblProvince.Location = new System.Drawing.Point(380, 70);
            this.lblProvince.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(56, 15);
            this.lblProvince.TabIndex = 16;
            this.lblProvince.Text = "Province:";
            // 
            // cmbProvinces
            // 
            this.cmbProvinces.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.cmbProvinces.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProvinces.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbProvinces.FormattingEnabled = true;
            this.cmbProvinces.Location = new System.Drawing.Point(380, 84);
            this.cmbProvinces.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbProvinces.Name = "cmbProvinces";
            this.cmbProvinces.Size = new System.Drawing.Size(84, 23);
            this.cmbProvinces.TabIndex = 17;
            // 
            // lblCodePostal
            // 
            this.lblCodePostal.AutoSize = true;
            this.lblCodePostal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCodePostal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblCodePostal.Location = new System.Drawing.Point(471, 70);
            this.lblCodePostal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCodePostal.Name = "lblCodePostal";
            this.lblCodePostal.Size = new System.Drawing.Size(73, 15);
            this.lblCodePostal.TabIndex = 18;
            this.lblCodePostal.Text = "Code postal:";
            // 
            // tbCodePostal
            // 
            this.tbCodePostal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbCodePostal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbCodePostal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbCodePostal.Location = new System.Drawing.Point(471, 84);
            this.tbCodePostal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbCodePostal.Mask = ">L0L 0L0";
            this.tbCodePostal.Name = "tbCodePostal";
            this.tbCodePostal.Size = new System.Drawing.Size(71, 23);
            this.tbCodePostal.TabIndex = 19;
            this.tbCodePostal.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.tbCodePostal.Validating += new System.ComponentModel.CancelEventHandler(this.tbCodePostal_Validating);
            // 
            // lblCourriel
            // 
            this.lblCourriel.AutoSize = true;
            this.lblCourriel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCourriel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblCourriel.Location = new System.Drawing.Point(14, 117);
            this.lblCourriel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCourriel.Name = "lblCourriel";
            this.lblCourriel.Size = new System.Drawing.Size(52, 15);
            this.lblCourriel.TabIndex = 20;
            this.lblCourriel.Text = "Courriel:";
            // 
            // tbCourriel
            // 
            this.tbCourriel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbCourriel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbCourriel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbCourriel.Location = new System.Drawing.Point(14, 132);
            this.tbCourriel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbCourriel.Name = "tbCourriel";
            this.tbCourriel.Size = new System.Drawing.Size(256, 23);
            this.tbCourriel.TabIndex = 21;
            this.tbCourriel.Validating += new System.ComponentModel.CancelEventHandler(this.tbCourriel_Validating);
            // 
            // lblTelephone
            // 
            this.lblTelephone.AutoSize = true;
            this.lblTelephone.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTelephone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblTelephone.Location = new System.Drawing.Point(278, 117);
            this.lblTelephone.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(64, 15);
            this.lblTelephone.TabIndex = 22;
            this.lblTelephone.Text = "Téléphone:";
            // 
            // tbTelephone
            // 
            this.tbTelephone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbTelephone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbTelephone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbTelephone.Location = new System.Drawing.Point(278, 132);
            this.tbTelephone.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbTelephone.Mask = "(000) 000-0000";
            this.tbTelephone.Name = "tbTelephone";
            this.tbTelephone.Size = new System.Drawing.Size(128, 23);
            this.tbTelephone.TabIndex = 23;
            this.tbTelephone.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.tbTelephone.Validating += new System.ComponentModel.CancelEventHandler(this.tbTelephone_Validating);
            // 
            // lblCellulaire
            // 
            this.lblCellulaire.AutoSize = true;
            this.lblCellulaire.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCellulaire.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.lblCellulaire.Location = new System.Drawing.Point(414, 117);
            this.lblCellulaire.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCellulaire.Name = "lblCellulaire";
            this.lblCellulaire.Size = new System.Drawing.Size(59, 15);
            this.lblCellulaire.TabIndex = 24;
            this.lblCellulaire.Text = "Cellulaire:";
            // 
            // tbCellulaire
            // 
            this.tbCellulaire.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tbCellulaire.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbCellulaire.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbCellulaire.Location = new System.Drawing.Point(414, 132);
            this.tbCellulaire.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbCellulaire.Mask = "(999) 000-0000";
            this.tbCellulaire.Name = "tbCellulaire";
            this.tbCellulaire.Size = new System.Drawing.Size(128, 23);
            this.tbCellulaire.TabIndex = 25;
            this.tbCellulaire.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.tbCellulaire.Validating += new System.ComponentModel.CancelEventHandler(this.tbCellulaire_Validating);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmModifierEmploye
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(591, 504);
            this.Controls.Add(this.pnlContenu);
            this.Controls.Add(this.pnlBas);
            this.Controls.Add(this.pnlAccent);
            this.Controls.Add(this.pnlEntete);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.Name = "frmModifierEmploye";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modification d\'un employé existant";
            this.Load += new System.EventHandler(this.frmModifierEmploye_Load);
            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            this.pnlBas.ResumeLayout(false);
            this.pnlContenu.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalaire)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.Panel pnlBas;
        private System.Windows.Forms.Panel pnlContenu;
        private System.Windows.Forms.MaskedTextBox tbCodePostal;
        private System.Windows.Forms.MaskedTextBox tbCellulaire;
        private System.Windows.Forms.MaskedTextBox tbTelephone;
        private System.Windows.Forms.NumericUpDown nudAge;
        private System.Windows.Forms.ComboBox cmbProvinces;
        private System.Windows.Forms.ComboBox cmbSexe;
        private System.Windows.Forms.Label lblSexe;
        private System.Windows.Forms.Label lblVille;
        private System.Windows.Forms.TextBox tbVille;
        private System.Windows.Forms.ComboBox cmbTypesEmploye;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.Label lblTypeEmploye;
        private System.Windows.Forms.NumericUpDown nudSalaire;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblSalaireHoraire;
        private System.Windows.Forms.Label lblRemarque;
        private System.Windows.Forms.TextBox tbRemarque;
        private System.Windows.Forms.Label lblMotDePasse;
        private System.Windows.Forms.TextBox tbMotDePasse;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.TextBox tbNo;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox tbPrenom;
        private System.Windows.Forms.Label lblNoCivique;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.TextBox tbNoCivique;
        private System.Windows.Forms.TextBox tbNom;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblCourriel;
        private System.Windows.Forms.Label lblRue;
        private System.Windows.Forms.TextBox tbRue;
        private System.Windows.Forms.TextBox tbCourriel;
        private System.Windows.Forms.Label lblProvince;
        private System.Windows.Forms.Label lblCellulaire;
        private System.Windows.Forms.Label lblCodePostal;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnEnregistrer;
    }
}