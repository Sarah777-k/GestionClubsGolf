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
            this.tbCodePostal = new System.Windows.Forms.MaskedTextBox();
            this.tbCellulaire = new System.Windows.Forms.MaskedTextBox();
            this.tbTelephone = new System.Windows.Forms.MaskedTextBox();
            this.nudAge = new System.Windows.Forms.NumericUpDown();
            this.cmbProvinces = new System.Windows.Forms.ComboBox();
            this.cmbSexe = new System.Windows.Forms.ComboBox();
            this.lblSexe = new System.Windows.Forms.Label();
            this.lblVille = new System.Windows.Forms.Label();
            this.tbVille = new System.Windows.Forms.TextBox();
            this.cmbTypesEmploye = new System.Windows.Forms.ComboBox();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.lblTypeEmploye = new System.Windows.Forms.Label();
            this.nudSalaire = new System.Windows.Forms.NumericUpDown();
            this.lblTitre = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblSalaireHoraire = new System.Windows.Forms.Label();
            this.lblRemarque = new System.Windows.Forms.Label();
            this.tbRemarque = new System.Windows.Forms.TextBox();
            this.lblMotDePasse = new System.Windows.Forms.Label();
            this.tbMotDePasse = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblNumero = new System.Windows.Forms.Label();
            this.tbNo = new System.Windows.Forms.TextBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.tbPrenom = new System.Windows.Forms.TextBox();
            this.lblNoCivique = new System.Windows.Forms.Label();
            this.lblPrenom = new System.Windows.Forms.Label();
            this.tbNoCivique = new System.Windows.Forms.TextBox();
            this.tbNom = new System.Windows.Forms.TextBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblCourriel = new System.Windows.Forms.Label();
            this.lblRue = new System.Windows.Forms.Label();
            this.tbRue = new System.Windows.Forms.TextBox();
            this.tbCourriel = new System.Windows.Forms.TextBox();
            this.lblProvince = new System.Windows.Forms.Label();
            this.lblCellulaire = new System.Windows.Forms.Label();
            this.lblCodePostal = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalaire)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // tbCodePostal
            // 
            this.tbCodePostal.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCodePostal.Location = new System.Drawing.Point(662, 148);
            this.tbCodePostal.Mask = ">L0L 0L0";
            this.tbCodePostal.Name = "tbCodePostal";
            this.tbCodePostal.Size = new System.Drawing.Size(77, 22);
            this.tbCodePostal.TabIndex = 17;
            this.tbCodePostal.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.tbCodePostal.Validating += new System.ComponentModel.CancelEventHandler(this.tbCodePostal_Validating);
            // 
            // tbCellulaire
            // 
            this.tbCellulaire.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCellulaire.Location = new System.Drawing.Point(522, 209);
            this.tbCellulaire.Mask = "(999) 000-0000";
            this.tbCellulaire.Name = "tbCellulaire";
            this.tbCellulaire.Size = new System.Drawing.Size(129, 22);
            this.tbCellulaire.TabIndex = 23;
            this.tbCellulaire.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.tbCellulaire.Validating += new System.ComponentModel.CancelEventHandler(this.tbCellulaire_Validating);
            // 
            // tbTelephone
            // 
            this.tbTelephone.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTelephone.Location = new System.Drawing.Point(384, 210);
            this.tbTelephone.Mask = "(000) 000-0000";
            this.tbTelephone.Name = "tbTelephone";
            this.tbTelephone.Size = new System.Drawing.Size(129, 22);
            this.tbTelephone.TabIndex = 21;
            this.tbTelephone.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.tbTelephone.Validating += new System.ComponentModel.CancelEventHandler(this.tbTelephone_Validating);
            // 
            // nudAge
            // 
            this.nudAge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudAge.Location = new System.Drawing.Point(384, 82);
            this.nudAge.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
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
            this.nudAge.Size = new System.Drawing.Size(59, 23);
            this.nudAge.TabIndex = 5;
            this.nudAge.Value = new decimal(new int[] {
            16,
            0,
            0,
            0});
            // 
            // cmbProvinces
            // 
            this.cmbProvinces.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProvinces.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbProvinces.FormattingEnabled = true;
            this.cmbProvinces.Location = new System.Drawing.Point(522, 147);
            this.cmbProvinces.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbProvinces.Name = "cmbProvinces";
            this.cmbProvinces.Size = new System.Drawing.Size(129, 23);
            this.cmbProvinces.TabIndex = 15;
            // 
            // cmbSexe
            // 
            this.cmbSexe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSexe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSexe.FormattingEnabled = true;
            this.cmbSexe.Items.AddRange(new object[] {
            "H",
            "F"});
            this.cmbSexe.Location = new System.Drawing.Point(492, 82);
            this.cmbSexe.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbSexe.Name = "cmbSexe";
            this.cmbSexe.Size = new System.Drawing.Size(75, 23);
            this.cmbSexe.TabIndex = 7;
            this.cmbSexe.Validating += new System.ComponentModel.CancelEventHandler(this.cmbSexe_Validating);
            // 
            // lblSexe
            // 
            this.lblSexe.AutoSize = true;
            this.lblSexe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSexe.Location = new System.Drawing.Point(496, 64);
            this.lblSexe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSexe.Name = "lblSexe";
            this.lblSexe.Size = new System.Drawing.Size(34, 15);
            this.lblSexe.TabIndex = 6;
            this.lblSexe.Text = "Sexe:";
            // 
            // lblVille
            // 
            this.lblVille.AutoSize = true;
            this.lblVille.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVille.Location = new System.Drawing.Point(382, 128);
            this.lblVille.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVille.Name = "lblVille";
            this.lblVille.Size = new System.Drawing.Size(32, 15);
            this.lblVille.TabIndex = 12;
            this.lblVille.Text = "Ville:";
            // 
            // tbVille
            // 
            this.tbVille.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbVille.Location = new System.Drawing.Point(385, 147);
            this.tbVille.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tbVille.Name = "tbVille";
            this.tbVille.Size = new System.Drawing.Size(128, 23);
            this.tbVille.TabIndex = 13;
            this.tbVille.Validating += new System.ComponentModel.CancelEventHandler(this.tbVille_Validating);
            // 
            // cmbTypesEmploye
            // 
            this.cmbTypesEmploye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTypesEmploye.Enabled = false;
            this.cmbTypesEmploye.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTypesEmploye.FormattingEnabled = true;
            this.cmbTypesEmploye.Location = new System.Drawing.Point(20, 37);
            this.cmbTypesEmploye.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbTypesEmploye.Name = "cmbTypesEmploye";
            this.cmbTypesEmploye.Size = new System.Drawing.Size(162, 23);
            this.cmbTypesEmploye.TabIndex = 1;
            // 
            // lblTelephone
            // 
            this.lblTelephone.AutoSize = true;
            this.lblTelephone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelephone.Location = new System.Drawing.Point(382, 191);
            this.lblTelephone.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(64, 15);
            this.lblTelephone.TabIndex = 20;
            this.lblTelephone.Text = "Téléphone:";
            // 
            // lblTypeEmploye
            // 
            this.lblTypeEmploye.AutoSize = true;
            this.lblTypeEmploye.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTypeEmploye.Location = new System.Drawing.Point(19, 18);
            this.lblTypeEmploye.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTypeEmploye.Name = "lblTypeEmploye";
            this.lblTypeEmploye.Size = new System.Drawing.Size(93, 15);
            this.lblTypeEmploye.TabIndex = 0;
            this.lblTypeEmploye.Text = "Type d\'employé:";
            // 
            // nudSalaire
            // 
            this.nudSalaire.DecimalPlaces = 2;
            this.nudSalaire.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudSalaire.Location = new System.Drawing.Point(192, 37);
            this.nudSalaire.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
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
            this.nudSalaire.Size = new System.Drawing.Size(140, 23);
            this.nudSalaire.TabIndex = 3;
            this.nudSalaire.Value = new decimal(new int[] {
            17,
            0,
            0,
            0});
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitre.Location = new System.Drawing.Point(13, 20);
            this.lblTitre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(284, 21);
            this.lblTitre.TabIndex = 5;
            this.lblTitre.Text = "Modification d\'un employé existant";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblTypeEmploye);
            this.groupBox2.Controls.Add(this.cmbTypesEmploye);
            this.groupBox2.Controls.Add(this.nudSalaire);
            this.groupBox2.Controls.Add(this.lblSalaireHoraire);
            this.groupBox2.Controls.Add(this.lblRemarque);
            this.groupBox2.Controls.Add(this.tbRemarque);
            this.groupBox2.Controls.Add(this.lblMotDePasse);
            this.groupBox2.Controls.Add(this.tbMotDePasse);
            this.groupBox2.Location = new System.Drawing.Point(17, 328);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox2.Size = new System.Drawing.Size(757, 185);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            // 
            // lblSalaireHoraire
            // 
            this.lblSalaireHoraire.AutoSize = true;
            this.lblSalaireHoraire.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalaireHoraire.Location = new System.Drawing.Point(189, 19);
            this.lblSalaireHoraire.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSalaireHoraire.Name = "lblSalaireHoraire";
            this.lblSalaireHoraire.Size = new System.Drawing.Size(84, 15);
            this.lblSalaireHoraire.TabIndex = 2;
            this.lblSalaireHoraire.Text = "Salaire horaire:";
            // 
            // lblRemarque
            // 
            this.lblRemarque.AutoSize = true;
            this.lblRemarque.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemarque.Location = new System.Drawing.Point(19, 135);
            this.lblRemarque.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRemarque.Name = "lblRemarque";
            this.lblRemarque.Size = new System.Drawing.Size(64, 15);
            this.lblRemarque.TabIndex = 6;
            this.lblRemarque.Text = "Remarque:";
            // 
            // tbRemarque
            // 
            this.tbRemarque.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRemarque.Location = new System.Drawing.Point(22, 153);
            this.tbRemarque.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tbRemarque.Name = "tbRemarque";
            this.tbRemarque.Size = new System.Drawing.Size(431, 23);
            this.tbRemarque.TabIndex = 7;
            // 
            // lblMotDePasse
            // 
            this.lblMotDePasse.AutoSize = true;
            this.lblMotDePasse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMotDePasse.Location = new System.Drawing.Point(16, 80);
            this.lblMotDePasse.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMotDePasse.Name = "lblMotDePasse";
            this.lblMotDePasse.Size = new System.Drawing.Size(80, 15);
            this.lblMotDePasse.TabIndex = 4;
            this.lblMotDePasse.Text = "Mot de passe:";
            // 
            // tbMotDePasse
            // 
            this.tbMotDePasse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbMotDePasse.Location = new System.Drawing.Point(20, 98);
            this.tbMotDePasse.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tbMotDePasse.Name = "tbMotDePasse";
            this.tbMotDePasse.Size = new System.Drawing.Size(162, 23);
            this.tbMotDePasse.TabIndex = 5;
            this.tbMotDePasse.Validating += new System.ComponentModel.CancelEventHandler(this.tbMotDePasse_Validating);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblNumero);
            this.groupBox1.Controls.Add(this.tbNo);
            this.groupBox1.Controls.Add(this.tbCodePostal);
            this.groupBox1.Controls.Add(this.tbCellulaire);
            this.groupBox1.Controls.Add(this.tbTelephone);
            this.groupBox1.Controls.Add(this.lblNom);
            this.groupBox1.Controls.Add(this.tbPrenom);
            this.groupBox1.Controls.Add(this.nudAge);
            this.groupBox1.Controls.Add(this.lblNoCivique);
            this.groupBox1.Controls.Add(this.cmbProvinces);
            this.groupBox1.Controls.Add(this.cmbSexe);
            this.groupBox1.Controls.Add(this.lblPrenom);
            this.groupBox1.Controls.Add(this.tbNoCivique);
            this.groupBox1.Controls.Add(this.lblSexe);
            this.groupBox1.Controls.Add(this.tbNom);
            this.groupBox1.Controls.Add(this.lblVille);
            this.groupBox1.Controls.Add(this.tbVille);
            this.groupBox1.Controls.Add(this.lblAge);
            this.groupBox1.Controls.Add(this.lblCourriel);
            this.groupBox1.Controls.Add(this.lblRue);
            this.groupBox1.Controls.Add(this.tbRue);
            this.groupBox1.Controls.Add(this.tbCourriel);
            this.groupBox1.Controls.Add(this.lblProvince);
            this.groupBox1.Controls.Add(this.lblCellulaire);
            this.groupBox1.Controls.Add(this.lblTelephone);
            this.groupBox1.Controls.Add(this.lblCodePostal);
            this.groupBox1.Location = new System.Drawing.Point(17, 56);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox1.Size = new System.Drawing.Size(757, 251);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            // 
            // lblNumero
            // 
            this.lblNumero.AutoSize = true;
            this.lblNumero.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumero.Location = new System.Drawing.Point(16, 16);
            this.lblNumero.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(54, 15);
            this.lblNumero.TabIndex = 24;
            this.lblNumero.Text = "Numéro:";
            // 
            // tbNo
            // 
            this.tbNo.Enabled = false;
            this.tbNo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNo.Location = new System.Drawing.Point(18, 34);
            this.tbNo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tbNo.Name = "tbNo";
            this.tbNo.Size = new System.Drawing.Size(116, 23);
            this.tbNo.TabIndex = 25;
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNom.Location = new System.Drawing.Point(16, 64);
            this.lblNom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(37, 15);
            this.lblNom.TabIndex = 0;
            this.lblNom.Text = "Nom:";
            // 
            // tbPrenom
            // 
            this.tbPrenom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPrenom.Location = new System.Drawing.Point(155, 81);
            this.tbPrenom.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tbPrenom.Name = "tbPrenom";
            this.tbPrenom.Size = new System.Drawing.Size(153, 23);
            this.tbPrenom.TabIndex = 3;
            this.tbPrenom.Validating += new System.ComponentModel.CancelEventHandler(this.tbPrenom_Validating);
            // 
            // lblNoCivique
            // 
            this.lblNoCivique.AutoSize = true;
            this.lblNoCivique.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoCivique.Location = new System.Drawing.Point(19, 128);
            this.lblNoCivique.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNoCivique.Name = "lblNoCivique";
            this.lblNoCivique.Size = new System.Drawing.Size(95, 15);
            this.lblNoCivique.TabIndex = 8;
            this.lblNoCivique.Text = "Numéro civique:";
            // 
            // lblPrenom
            // 
            this.lblPrenom.AutoSize = true;
            this.lblPrenom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrenom.Location = new System.Drawing.Point(152, 64);
            this.lblPrenom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.Size = new System.Drawing.Size(52, 15);
            this.lblPrenom.TabIndex = 2;
            this.lblPrenom.Text = "Prénom:";
            // 
            // tbNoCivique
            // 
            this.tbNoCivique.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNoCivique.Location = new System.Drawing.Point(18, 146);
            this.tbNoCivique.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tbNoCivique.Name = "tbNoCivique";
            this.tbNoCivique.Size = new System.Drawing.Size(116, 23);
            this.tbNoCivique.TabIndex = 9;
            this.tbNoCivique.Validating += new System.ComponentModel.CancelEventHandler(this.tbNoCivique_Validating);
            // 
            // tbNom
            // 
            this.tbNom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNom.Location = new System.Drawing.Point(18, 82);
            this.tbNom.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tbNom.Name = "tbNom";
            this.tbNom.Size = new System.Drawing.Size(116, 23);
            this.tbNom.TabIndex = 1;
            this.tbNom.Validating += new System.ComponentModel.CancelEventHandler(this.tbNom_Validating);
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAge.Location = new System.Drawing.Point(382, 64);
            this.lblAge.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(31, 15);
            this.lblAge.TabIndex = 4;
            this.lblAge.Text = "Âge:";
            // 
            // lblCourriel
            // 
            this.lblCourriel.AutoSize = true;
            this.lblCourriel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCourriel.Location = new System.Drawing.Point(19, 191);
            this.lblCourriel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCourriel.Name = "lblCourriel";
            this.lblCourriel.Size = new System.Drawing.Size(52, 15);
            this.lblCourriel.TabIndex = 18;
            this.lblCourriel.Text = "Courriel:";
            // 
            // lblRue
            // 
            this.lblRue.AutoSize = true;
            this.lblRue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRue.Location = new System.Drawing.Point(152, 128);
            this.lblRue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRue.Name = "lblRue";
            this.lblRue.Size = new System.Drawing.Size(30, 15);
            this.lblRue.TabIndex = 10;
            this.lblRue.Text = "Rue:";
            // 
            // tbRue
            // 
            this.tbRue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRue.Location = new System.Drawing.Point(155, 147);
            this.tbRue.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tbRue.Name = "tbRue";
            this.tbRue.Size = new System.Drawing.Size(200, 23);
            this.tbRue.TabIndex = 11;
            this.tbRue.Validating += new System.ComponentModel.CancelEventHandler(this.tbRue_Validating);
            // 
            // tbCourriel
            // 
            this.tbCourriel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCourriel.Location = new System.Drawing.Point(18, 209);
            this.tbCourriel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tbCourriel.Name = "tbCourriel";
            this.tbCourriel.Size = new System.Drawing.Size(271, 23);
            this.tbCourriel.TabIndex = 19;
            this.tbCourriel.Validating += new System.ComponentModel.CancelEventHandler(this.tbCourriel_Validating);
            // 
            // lblProvince
            // 
            this.lblProvince.AutoSize = true;
            this.lblProvince.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProvince.Location = new System.Drawing.Point(521, 128);
            this.lblProvince.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(56, 15);
            this.lblProvince.TabIndex = 14;
            this.lblProvince.Text = "Province:";
            // 
            // lblCellulaire
            // 
            this.lblCellulaire.AutoSize = true;
            this.lblCellulaire.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCellulaire.Location = new System.Drawing.Point(521, 191);
            this.lblCellulaire.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCellulaire.Name = "lblCellulaire";
            this.lblCellulaire.Size = new System.Drawing.Size(59, 15);
            this.lblCellulaire.TabIndex = 22;
            this.lblCellulaire.Text = "Cellulaire:";
            // 
            // lblCodePostal
            // 
            this.lblCodePostal.AutoSize = true;
            this.lblCodePostal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodePostal.Location = new System.Drawing.Point(659, 130);
            this.lblCodePostal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCodePostal.Name = "lblCodePostal";
            this.lblCodePostal.Size = new System.Drawing.Size(73, 15);
            this.lblCodePostal.TabIndex = 16;
            this.lblCodePostal.Text = "Code postal:";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.CausesValidation = false;
            this.btnAnnuler.Location = new System.Drawing.Point(654, 519);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(95, 25);
            this.btnAnnuler.TabIndex = 9;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.Location = new System.Drawing.Point(529, 519);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(95, 25);
            this.btnEnregistrer.TabIndex = 8;
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = true;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // frmModifierEmploye
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(788, 549);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnEnregistrer);
            this.Name = "frmModifierEmploye";
            this.Text = "Modifier un employé";
            this.Load += new System.EventHandler(this.frmModifierEmploye_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalaire)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.TextBox tbNo;
    }
}