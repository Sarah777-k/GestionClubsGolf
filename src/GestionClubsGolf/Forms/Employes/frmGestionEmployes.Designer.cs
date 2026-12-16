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

            System.Drawing.Color couleurFond = System.Drawing.Color.FromArgb(244, 247, 250);
            System.Drawing.Color couleurMarine = System.Drawing.Color.FromArgb(24, 42, 58);
            System.Drawing.Color couleurVertGolf = System.Drawing.Color.FromArgb(31, 111, 67);
            System.Drawing.Color couleurTexte = System.Drawing.Color.FromArgb(40, 52, 64);
            System.Drawing.Color couleurBordure = System.Drawing.Color.FromArgb(190, 200, 210);
            System.Drawing.Color couleurChamp = System.Drawing.Color.FromArgb(248, 250, 252);
            System.Drawing.Color couleurSelection = System.Drawing.Color.FromArgb(214, 235, 222);
            System.Drawing.Color couleurDanger = System.Drawing.Color.FromArgb(176, 42, 55);

            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle salaireStyle = new System.Windows.Forms.DataGridViewCellStyle();

            // Instanciation de tous les contrôles en premier
            this.pnlEntete = new System.Windows.Forms.Panel();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlBas = new System.Windows.Forms.Panel();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnRetour = new System.Windows.Forms.Button();
            this.pnlContenu = new System.Windows.Forms.Panel();
            this.pnlGrilleCarte = new System.Windows.Forms.Panel();
            this.lblSectionListe = new System.Windows.Forms.Label();
            this.employesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dgvEmployes = new System.Windows.Forms.DataGridView();
            this.No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Prenom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SalaireHoraire = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NoTypeEmploye = new System.Windows.Forms.DataGridViewTextBoxColumn();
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

            ((System.ComponentModel.ISupportInitialize)(this.employesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployes)).BeginInit();
            this.pnlEntete.SuspendLayout();
            this.pnlBas.SuspendLayout();
            this.pnlContenu.SuspendLayout();
            this.pnlGrilleCarte.SuspendLayout();
            this.gpInfosEmployes.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlEntete
            // 
            this.pnlEntete.BackColor = couleurMarine;
            this.pnlEntete.Controls.Add(this.lblTitre);
            this.pnlEntete.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEntete.Location = new System.Drawing.Point(0, 0);
            this.pnlEntete.Name = "pnlEntete";
            this.pnlEntete.Size = new System.Drawing.Size(760, 56);
            this.pnlEntete.TabIndex = 0;

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Location = new System.Drawing.Point(24, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(210, 23);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Gestion des employés";

            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = couleurVertGolf;
            this.pnlAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccent.Location = new System.Drawing.Point(0, 56);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(760, 4);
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
            this.pnlBas.Location = new System.Drawing.Point(0, 582);
            this.pnlBas.Name = "pnlBas";
            this.pnlBas.Size = new System.Drawing.Size(760, 58);
            this.pnlBas.TabIndex = 2;

            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = couleurVertGolf;
            this.btnAjouter.FlatAppearance.BorderSize = 0;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAjouter.ForeColor = System.Drawing.Color.White;
            this.btnAjouter.Location = new System.Drawing.Point(24, 11);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(112, 36);
            this.btnAjouter.TabIndex = 0;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);

            // 
            // btnModifier
            // 
            this.btnModifier.BackColor = couleurMarine;
            this.btnModifier.FlatAppearance.BorderSize = 0;
            this.btnModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifier.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnModifier.ForeColor = System.Drawing.Color.White;
            this.btnModifier.Location = new System.Drawing.Point(146, 11);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(112, 36);
            this.btnModifier.TabIndex = 1;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.UseVisualStyleBackColor = false;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);

            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BackColor = System.Drawing.Color.White;
            this.btnSupprimer.FlatAppearance.BorderColor = couleurDanger;
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSupprimer.ForeColor = couleurDanger;
            this.btnSupprimer.Location = new System.Drawing.Point(268, 11);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(112, 36);
            this.btnSupprimer.TabIndex = 2;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);

            // 
            // btnRetour
            // 
            this.btnRetour.BackColor = couleurChamp;
            this.btnRetour.FlatAppearance.BorderColor = couleurBordure;
            this.btnRetour.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetour.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnRetour.ForeColor = couleurTexte;
            this.btnRetour.Location = new System.Drawing.Point(566, 11);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(170, 36);
            this.btnRetour.TabIndex = 3;
            this.btnRetour.Text = "Retourner au menu";
            this.btnRetour.UseVisualStyleBackColor = false;
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);

            // 
            // pnlContenu
            // 
            this.pnlContenu.BackColor = couleurFond;
            this.pnlContenu.Controls.Add(this.gpInfosEmployes);
            this.pnlContenu.Controls.Add(this.pnlGrilleCarte);
            this.pnlContenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenu.Location = new System.Drawing.Point(0, 60);
            this.pnlContenu.Name = "pnlContenu";
            this.pnlContenu.Size = new System.Drawing.Size(760, 522);
            this.pnlContenu.TabIndex = 3;

            // 
            // pnlGrilleCarte
            // 
            this.pnlGrilleCarte.BackColor = System.Drawing.Color.White;
            this.pnlGrilleCarte.Controls.Add(this.lblSectionListe);
            this.pnlGrilleCarte.Controls.Add(this.dgvEmployes);
            this.pnlGrilleCarte.Location = new System.Drawing.Point(24, 14);
            this.pnlGrilleCarte.Name = "pnlGrilleCarte";
            this.pnlGrilleCarte.Size = new System.Drawing.Size(712, 224);
            this.pnlGrilleCarte.TabIndex = 0;

            // 
            // lblSectionListe
            // 
            this.lblSectionListe.AutoSize = true;
            this.lblSectionListe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSectionListe.ForeColor = couleurMarine;
            this.lblSectionListe.Location = new System.Drawing.Point(16, 12);
            this.lblSectionListe.Name = "lblSectionListe";
            this.lblSectionListe.Size = new System.Drawing.Size(134, 17);
            this.lblSectionListe.TabIndex = 0;
            this.lblSectionListe.Text = "Liste des employés";

            // 
            // employesBindingSource
            // 
            this.employesBindingSource.DataSource = typeof(GestionClubsGolf.Data.Employes);
            this.employesBindingSource.CurrentChanged += new System.EventHandler(this.employesBindingSource_CurrentChanged);

            // 
            // dgvEmployes
            // 
            this.dgvEmployes.AllowUserToAddRows = false;
            this.dgvEmployes.AllowUserToDeleteRows = false;
            altRowStyle.BackColor = couleurChamp;
            this.dgvEmployes.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvEmployes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployes.BackgroundColor = System.Drawing.Color.White;
            this.dgvEmployes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvEmployes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = couleurMarine;
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.SelectionBackColor = couleurMarine;
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvEmployes.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvEmployes.ColumnHeadersHeight = 30;
            this.dgvEmployes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvEmployes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.No,
                this.Nom,
                this.Prenom,
                this.SalaireHoraire,
                this.NoTypeEmploye
            });
            rowStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            rowStyle.ForeColor = couleurTexte;
            rowStyle.SelectionBackColor = couleurSelection;
            rowStyle.SelectionForeColor = couleurMarine;
            this.dgvEmployes.DefaultCellStyle = rowStyle;
            this.dgvEmployes.EnableHeadersVisualStyles = false;
            this.dgvEmployes.GridColor = couleurBordure;
            this.dgvEmployes.Location = new System.Drawing.Point(16, 36);
            this.dgvEmployes.MultiSelect = false;
            this.dgvEmployes.Name = "dgvEmployes";
            this.dgvEmployes.ReadOnly = true;
            this.dgvEmployes.RowHeadersVisible = false;
            this.dgvEmployes.RowTemplate.Height = 26;
            this.dgvEmployes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployes.Size = new System.Drawing.Size(680, 172);
            this.dgvEmployes.TabIndex = 1;

            // 
            // No
            // 
            this.No.DataPropertyName = "No";
            this.No.FillWeight = 70F;
            this.No.HeaderText = "Numéro";
            this.No.Name = "No";
            this.No.ReadOnly = true;

            // 
            // Nom
            // 
            this.Nom.DataPropertyName = "Nom";
            this.Nom.FillWeight = 115F;
            this.Nom.HeaderText = "Nom";
            this.Nom.Name = "Nom";
            this.Nom.ReadOnly = true;

            // 
            // Prenom
            // 
            this.Prenom.DataPropertyName = "Prenom";
            this.Prenom.FillWeight = 115F;
            this.Prenom.HeaderText = "Prénom";
            this.Prenom.Name = "Prenom";
            this.Prenom.ReadOnly = true;

            // 
            // SalaireHoraire
            // 
            this.SalaireHoraire.DataPropertyName = "SalaireHoraire";
            salaireStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            salaireStyle.Format = "C2";
            salaireStyle.NullValue = null;
            this.SalaireHoraire.DefaultCellStyle = salaireStyle;
            this.SalaireHoraire.FillWeight = 95F;
            this.SalaireHoraire.HeaderText = "Salaire";
            this.SalaireHoraire.Name = "SalaireHoraire";
            this.SalaireHoraire.ReadOnly = true;

            // 
            // NoTypeEmploye
            // 
            this.NoTypeEmploye.DataPropertyName = "NoTypeEmploye";
            this.NoTypeEmploye.FillWeight = 105F;
            this.NoTypeEmploye.HeaderText = "Type d'employé";
            this.NoTypeEmploye.Name = "NoTypeEmploye";
            this.NoTypeEmploye.ReadOnly = true;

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
            this.gpInfosEmployes.ForeColor = couleurMarine;
            this.gpInfosEmployes.Location = new System.Drawing.Point(24, 248);
            this.gpInfosEmployes.Name = "gpInfosEmployes";
            this.gpInfosEmployes.Size = new System.Drawing.Size(712, 258);
            this.gpInfosEmployes.TabIndex = 1;
            this.gpInfosEmployes.TabStop = false;
            this.gpInfosEmployes.Text = "Détails de l'employé";

            // Ligne 1 : Âge, Sexe, No civique, Rue
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAge.ForeColor = couleurTexte;
            this.lblAge.Location = new System.Drawing.Point(18, 28);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(29, 13);
            this.lblAge.TabIndex = 0;
            this.lblAge.Text = "Age:";

            this.tbAge.BackColor = couleurChamp;
            this.tbAge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbAge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbAge.Location = new System.Drawing.Point(18, 46);
            this.tbAge.Name = "tbAge";
            this.tbAge.ReadOnly = true;
            this.tbAge.Size = new System.Drawing.Size(80, 23);
            this.tbAge.TabIndex = 1;

            this.lblSexe.AutoSize = true;
            this.lblSexe.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSexe.ForeColor = couleurTexte;
            this.lblSexe.Location = new System.Drawing.Point(114, 28);
            this.lblSexe.Name = "lblSexe";
            this.lblSexe.Size = new System.Drawing.Size(33, 13);
            this.lblSexe.TabIndex = 2;
            this.lblSexe.Text = "Sexe:";

            this.tbSexe.BackColor = couleurChamp;
            this.tbSexe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbSexe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbSexe.Location = new System.Drawing.Point(114, 46);
            this.tbSexe.Name = "tbSexe";
            this.tbSexe.ReadOnly = true;
            this.tbSexe.Size = new System.Drawing.Size(80, 23);
            this.tbSexe.TabIndex = 3;

            this.lblNoCivique.AutoSize = true;
            this.lblNoCivique.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNoCivique.ForeColor = couleurTexte;
            this.lblNoCivique.Location = new System.Drawing.Point(210, 28);
            this.lblNoCivique.Name = "lblNoCivique";
            this.lblNoCivique.Size = new System.Drawing.Size(92, 13);
            this.lblNoCivique.TabIndex = 4;
            this.lblNoCivique.Text = "Numéro civique:";

            this.tbNoCivique.BackColor = couleurChamp;
            this.tbNoCivique.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbNoCivique.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbNoCivique.Location = new System.Drawing.Point(210, 46);
            this.tbNoCivique.Name = "tbNoCivique";
            this.tbNoCivique.ReadOnly = true;
            this.tbNoCivique.Size = new System.Drawing.Size(116, 23);
            this.tbNoCivique.TabIndex = 5;

            this.lblRue.AutoSize = true;
            this.lblRue.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRue.ForeColor = couleurTexte;
            this.lblRue.Location = new System.Drawing.Point(342, 28);
            this.lblRue.Name = "lblRue";
            this.lblRue.Size = new System.Drawing.Size(29, 13);
            this.lblRue.TabIndex = 6;
            this.lblRue.Text = "Rue:";

            this.tbRue.BackColor = couleurChamp;
            this.tbRue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbRue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbRue.Location = new System.Drawing.Point(342, 46);
            this.tbRue.Name = "tbRue";
            this.tbRue.ReadOnly = true;
            this.tbRue.Size = new System.Drawing.Size(352, 23);
            this.tbRue.TabIndex = 7;

            // Ligne 2 : Ville, Province, Code postal
            this.lblVille.AutoSize = true;
            this.lblVille.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblVille.ForeColor = couleurTexte;
            this.lblVille.Location = new System.Drawing.Point(18, 82);
            this.lblVille.Name = "lblVille";
            this.lblVille.Size = new System.Drawing.Size(31, 13);
            this.lblVille.TabIndex = 8;
            this.lblVille.Text = "Ville:";

            this.tbVille.BackColor = couleurChamp;
            this.tbVille.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbVille.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbVille.Location = new System.Drawing.Point(18, 100);
            this.tbVille.Name = "tbVille";
            this.tbVille.ReadOnly = true;
            this.tbVille.Size = new System.Drawing.Size(308, 23);
            this.tbVille.TabIndex = 9;

            this.lblProvince.AutoSize = true;
            this.lblProvince.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblProvince.ForeColor = couleurTexte;
            this.lblProvince.Location = new System.Drawing.Point(342, 82);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(56, 13);
            this.lblProvince.TabIndex = 10;
            this.lblProvince.Text = "Province: ";

            this.tbProvince.BackColor = couleurChamp;
            this.tbProvince.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbProvince.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbProvince.Location = new System.Drawing.Point(342, 100);
            this.tbProvince.Name = "tbProvince";
            this.tbProvince.ReadOnly = true;
            this.tbProvince.Size = new System.Drawing.Size(176, 23);
            this.tbProvince.TabIndex = 11;

            this.lblCodePostal.AutoSize = true;
            this.lblCodePostal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCodePostal.ForeColor = couleurTexte;
            this.lblCodePostal.Location = new System.Drawing.Point(534, 82);
            this.lblCodePostal.Name = "lblCodePostal";
            this.lblCodePostal.Size = new System.Drawing.Size(73, 13);
            this.lblCodePostal.TabIndex = 12;
            this.lblCodePostal.Text = "Code postal: ";

            this.tbCodePostal.BackColor = couleurChamp;
            this.tbCodePostal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbCodePostal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbCodePostal.Location = new System.Drawing.Point(534, 100);
            this.tbCodePostal.Mask = "L0L 0L0";
            this.tbCodePostal.Name = "tbCodePostal";
            this.tbCodePostal.ReadOnly = true;
            this.tbCodePostal.Size = new System.Drawing.Size(160, 23);
            this.tbCodePostal.TabIndex = 13;

            // Ligne 3 : Courriel, Téléphone, Cellulaire
            this.lblCourriel.AutoSize = true;
            this.lblCourriel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCourriel.ForeColor = couleurTexte;
            this.lblCourriel.Location = new System.Drawing.Point(18, 136);
            this.lblCourriel.Name = "lblCourriel";
            this.lblCourriel.Size = new System.Drawing.Size(50, 13);
            this.lblCourriel.TabIndex = 14;
            this.lblCourriel.Text = "Courriel:";

            this.tbCourriel.BackColor = couleurChamp;
            this.tbCourriel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbCourriel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbCourriel.Location = new System.Drawing.Point(18, 154);
            this.tbCourriel.Name = "tbCourriel";
            this.tbCourriel.ReadOnly = true;
            this.tbCourriel.Size = new System.Drawing.Size(308, 23);
            this.tbCourriel.TabIndex = 15;

            this.lblTelephone.AutoSize = true;
            this.lblTelephone.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTelephone.ForeColor = couleurTexte;
            this.lblTelephone.Location = new System.Drawing.Point(342, 136);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(62, 13);
            this.lblTelephone.TabIndex = 16;
            this.lblTelephone.Text = "Téléphone:";

            this.tbTelephone.BackColor = couleurChamp;
            this.tbTelephone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbTelephone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbTelephone.Location = new System.Drawing.Point(342, 154);
            this.tbTelephone.Mask = "(999) 000-0000";
            this.tbTelephone.Name = "tbTelephone";
            this.tbTelephone.ReadOnly = true;
            this.tbTelephone.Size = new System.Drawing.Size(176, 23);
            this.tbTelephone.TabIndex = 17;

            this.lblCellulaire.AutoSize = true;
            this.lblCellulaire.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCellulaire.ForeColor = couleurTexte;
            this.lblCellulaire.Location = new System.Drawing.Point(534, 136);
            this.lblCellulaire.Name = "lblCellulaire";
            this.lblCellulaire.Size = new System.Drawing.Size(56, 13);
            this.lblCellulaire.TabIndex = 18;
            this.lblCellulaire.Text = "Cellulaire:";

            this.tbCellulaire.BackColor = couleurChamp;
            this.tbCellulaire.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbCellulaire.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbCellulaire.Location = new System.Drawing.Point(534, 154);
            this.tbCellulaire.Mask = "(999) 000-0000";
            this.tbCellulaire.Name = "tbCellulaire";
            this.tbCellulaire.ReadOnly = true;
            this.tbCellulaire.Size = new System.Drawing.Size(160, 23);
            this.tbCellulaire.TabIndex = 19;

            // Ligne 4 : Remarque, Mot de passe
            this.lblRemarque.AutoSize = true;
            this.lblRemarque.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRemarque.ForeColor = couleurTexte;
            this.lblRemarque.Location = new System.Drawing.Point(18, 190);
            this.lblRemarque.Name = "lblRemarque";
            this.lblRemarque.Size = new System.Drawing.Size(61, 13);
            this.lblRemarque.TabIndex = 20;
            this.lblRemarque.Text = "Remarque:";

            this.tbRemarque.BackColor = couleurChamp;
            this.tbRemarque.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbRemarque.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbRemarque.Location = new System.Drawing.Point(18, 208);
            this.tbRemarque.Name = "tbRemarque";
            this.tbRemarque.ReadOnly = true;
            this.tbRemarque.Size = new System.Drawing.Size(426, 23);
            this.tbRemarque.TabIndex = 21;

            this.lblMotDePasse.AutoSize = true;
            this.lblMotDePasse.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMotDePasse.ForeColor = couleurTexte;
            this.lblMotDePasse.Location = new System.Drawing.Point(460, 190);
            this.lblMotDePasse.Name = "lblMotDePasse";
            this.lblMotDePasse.Size = new System.Drawing.Size(77, 13);
            this.lblMotDePasse.TabIndex = 22;
            this.lblMotDePasse.Text = "Mot de passe:";

            this.tbMotDePasse.BackColor = couleurChamp;
            this.tbMotDePasse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbMotDePasse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbMotDePasse.Location = new System.Drawing.Point(460, 208);
            this.tbMotDePasse.Name = "tbMotDePasse";
            this.tbMotDePasse.ReadOnly = true;
            this.tbMotDePasse.Size = new System.Drawing.Size(234, 23);
            this.tbMotDePasse.TabIndex = 23;
            this.tbMotDePasse.UseSystemPasswordChar = true;

            // 
            // frmGestionEmployes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = couleurFond;
            this.ClientSize = new System.Drawing.Size(760, 640);
            this.Controls.Add(this.pnlContenu);
            this.Controls.Add(this.pnlBas);
            this.Controls.Add(this.pnlAccent);
            this.Controls.Add(this.pnlEntete);
            this.Name = "frmGestionEmployes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion des employés";
            this.Load += new System.EventHandler(this.frmGestionEmployes_Load);

            ((System.ComponentModel.ISupportInitialize)(this.employesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployes)).EndInit();
            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            this.pnlBas.ResumeLayout(false);
            this.pnlContenu.ResumeLayout(false);
            this.pnlGrilleCarte.ResumeLayout(false);
            this.pnlGrilleCarte.PerformLayout();
            this.gpInfosEmployes.ResumeLayout(false);
            this.gpInfosEmployes.PerformLayout();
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