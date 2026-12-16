namespace GestionClubsGolf.Forms.Depenses
{
    partial class FrmInscriptionDepense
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Drawing.Color couleurFond = System.Drawing.Color.FromArgb(244, 247, 250);
            System.Drawing.Color couleurMarine = System.Drawing.Color.FromArgb(24, 42, 58);
            System.Drawing.Color couleurVertGolf = System.Drawing.Color.FromArgb(31, 111, 67);
            System.Drawing.Color couleurTexte = System.Drawing.Color.FromArgb(40, 52, 64);
            System.Drawing.Color couleurBordure = System.Drawing.Color.FromArgb(190, 200, 210);
            System.Drawing.Color couleurChamp = System.Drawing.Color.FromArgb(248, 250, 252);

            this.components = new System.ComponentModel.Container();
            this.pnlEntete = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.pnlBas = new System.Windows.Forms.Panel();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.pnlContenu = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblAbonne = new System.Windows.Forms.Label();
            this.cmbAbonnes = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.nudMontant = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbService = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbRemarque = new System.Windows.Forms.TextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.nudMontant)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.pnlEntete.SuspendLayout();
            this.pnlBas.SuspendLayout();
            this.pnlContenu.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlEntete
            // 
            this.pnlEntete.BackColor = couleurMarine;
            this.pnlEntete.Controls.Add(this.lblTitre);
            this.pnlEntete.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEntete.Location = new System.Drawing.Point(0, 0);
            this.pnlEntete.Name = "pnlEntete";
            this.pnlEntete.Size = new System.Drawing.Size(484, 56);
            this.pnlEntete.TabIndex = 0;
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Location = new System.Drawing.Point(24, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(164, 25);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Nouvelle dépense";
            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = couleurVertGolf;
            this.pnlAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccent.Location = new System.Drawing.Point(0, 56);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(484, 4);
            this.pnlAccent.TabIndex = 1;
            // 
            // pnlBas
            // 
            this.pnlBas.BackColor = System.Drawing.Color.White;
            this.pnlBas.Controls.Add(this.btnAnnuler);
            this.pnlBas.Controls.Add(this.btnEnregistrer);
            this.pnlBas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBas.Location = new System.Drawing.Point(0, 293);
            this.pnlBas.Name = "pnlBas";
            this.pnlBas.Size = new System.Drawing.Size(484, 58);
            this.pnlBas.TabIndex = 2;
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.BackColor = couleurChamp;
            this.btnAnnuler.CausesValidation = false;
            this.btnAnnuler.FlatAppearance.BorderColor = couleurBordure;
            this.btnAnnuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnnuler.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnAnnuler.ForeColor = couleurTexte;
            this.btnAnnuler.Location = new System.Drawing.Point(214, 11);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(116, 36);
            this.btnAnnuler.TabIndex = 0;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = false;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.BackColor = couleurVertGolf;
            this.btnEnregistrer.FlatAppearance.BorderSize = 0;
            this.btnEnregistrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnregistrer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEnregistrer.ForeColor = System.Drawing.Color.White;
            this.btnEnregistrer.Location = new System.Drawing.Point(340, 11);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(120, 36);
            this.btnEnregistrer.TabIndex = 1;
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = false;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // pnlContenu
            // 
            this.pnlContenu.BackColor = couleurFond;
            this.pnlContenu.Controls.Add(this.groupBox1);
            this.pnlContenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenu.Location = new System.Drawing.Point(0, 60);
            this.pnlContenu.Name = "pnlContenu";
            this.pnlContenu.Size = new System.Drawing.Size(484, 233);
            this.pnlContenu.TabIndex = 3;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.lblAbonne);
            this.groupBox1.Controls.Add(this.cmbAbonnes);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.nudMontant);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.cmbService);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.tbRemarque);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = couleurMarine;
            this.groupBox1.Location = new System.Drawing.Point(16, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(452, 209);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Informations de la dépense";
            // 
            // lblAbonne
            // 
            this.lblAbonne.AutoSize = true;
            this.lblAbonne.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAbonne.ForeColor = couleurTexte;
            this.lblAbonne.Location = new System.Drawing.Point(18, 28);
            this.lblAbonne.Name = "lblAbonne";
            this.lblAbonne.Size = new System.Drawing.Size(52, 15);
            this.lblAbonne.TabIndex = 0;
            this.lblAbonne.Text = "Abonné:";
            // 
            // cmbAbonnes
            // 
            this.cmbAbonnes.BackColor = couleurChamp;
            this.cmbAbonnes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAbonnes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbAbonnes.FormattingEnabled = true;
            this.cmbAbonnes.Location = new System.Drawing.Point(18, 46);
            this.cmbAbonnes.Name = "cmbAbonnes";
            this.cmbAbonnes.Size = new System.Drawing.Size(416, 23);
            this.cmbAbonnes.TabIndex = 1;
            this.cmbAbonnes.Validating += new System.ComponentModel.CancelEventHandler(this.cmbAbonnes_Validating);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label2.ForeColor = couleurTexte;
            this.label2.Location = new System.Drawing.Point(18, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Montant:";
            // 
            // nudMontant
            // 
            this.nudMontant.BackColor = couleurChamp;
            this.nudMontant.DecimalPlaces = 2;
            this.nudMontant.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudMontant.Location = new System.Drawing.Point(18, 106);
            this.nudMontant.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudMontant.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.nudMontant.Name = "nudMontant";
            this.nudMontant.Size = new System.Drawing.Size(190, 23);
            this.nudMontant.TabIndex = 3;
            this.nudMontant.Value = new decimal(new int[] { 1, 0, 0, 131072 });
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label3.ForeColor = couleurTexte;
            this.label3.Location = new System.Drawing.Point(238, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Type de service:";
            // 
            // cmbService
            // 
            this.cmbService.BackColor = couleurChamp;
            this.cmbService.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbService.FormattingEnabled = true;
            this.cmbService.Location = new System.Drawing.Point(238, 106);
            this.cmbService.Name = "cmbService";
            this.cmbService.Size = new System.Drawing.Size(196, 23);
            this.cmbService.TabIndex = 5;
            this.cmbService.Validating += new System.ComponentModel.CancelEventHandler(this.cmbService_Validating);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label4.ForeColor = couleurTexte;
            this.label4.Location = new System.Drawing.Point(18, 148);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 15);
            this.label4.TabIndex = 6;
            this.label4.Text = "Remarque:";
            // 
            // tbRemarque
            // 
            this.tbRemarque.BackColor = couleurChamp;
            this.tbRemarque.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbRemarque.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbRemarque.Location = new System.Drawing.Point(18, 166);
            this.tbRemarque.Name = "tbRemarque";
            this.tbRemarque.Size = new System.Drawing.Size(416, 23);
            this.tbRemarque.TabIndex = 7;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // FrmInscriptionDepense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = couleurFond;
            this.ClientSize = new System.Drawing.Size(484, 351);
            this.Controls.Add(this.pnlContenu);
            this.Controls.Add(this.pnlBas);
            this.Controls.Add(this.pnlAccent);
            this.Controls.Add(this.pnlEntete);
            this.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmInscriptionDepense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Inscription d\'une dépense";
            this.Load += new System.EventHandler(this.FrmInscriptionDepense_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudMontant)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            this.pnlBas.ResumeLayout(false);
            this.pnlContenu.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.Panel pnlBas;
        private System.Windows.Forms.Panel pnlContenu;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbAbonnes;
        private System.Windows.Forms.Label lblAbonne;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbService;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbRemarque;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.NumericUpDown nudMontant;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}