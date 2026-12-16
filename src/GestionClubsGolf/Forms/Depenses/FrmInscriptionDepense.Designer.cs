namespace GestionClubsGolf.Forms.Depenses
{
    partial class FrmInscriptionDepense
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
            this.cmbAbonnes = new System.Windows.Forms.ComboBox();
            this.lblAbonne = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbService = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbRemarque = new System.Windows.Forms.TextBox();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.nudMontant = new System.Windows.Forms.NumericUpDown();
            this.lblTitre = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.nudMontant)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbAbonnes
            // 
            this.cmbAbonnes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAbonnes.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbAbonnes.FormattingEnabled = true;
            this.cmbAbonnes.Location = new System.Drawing.Point(38, 96);
            this.cmbAbonnes.Name = "cmbAbonnes";
            this.cmbAbonnes.Size = new System.Drawing.Size(245, 21);
            this.cmbAbonnes.TabIndex = 0;
            this.cmbAbonnes.Validating += new System.ComponentModel.CancelEventHandler(this.cmbAbonnes_Validating);
            // 
            // lblAbonne
            // 
            this.lblAbonne.AutoSize = true;
            this.lblAbonne.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAbonne.Location = new System.Drawing.Point(38, 77);
            this.lblAbonne.Name = "lblAbonne";
            this.lblAbonne.Size = new System.Drawing.Size(52, 15);
            this.lblAbonne.TabIndex = 1;
            this.lblAbonne.Text = "Abonné:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label2.Location = new System.Drawing.Point(35, 148);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "Montant:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label3.Location = new System.Drawing.Point(270, 148);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 15);
            this.label3.TabIndex = 5;
            this.label3.Text = "Type de service:";
            // 
            // cmbService
            // 
            this.cmbService.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbService.FormattingEnabled = true;
            this.cmbService.Location = new System.Drawing.Point(273, 170);
            this.cmbService.Name = "cmbService";
            this.cmbService.Size = new System.Drawing.Size(165, 21);
            this.cmbService.TabIndex = 4;
            this.cmbService.Validating += new System.ComponentModel.CancelEventHandler(this.cmbService_Validating);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label4.Location = new System.Drawing.Point(35, 233);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 15);
            this.label4.TabIndex = 7;
            this.label4.Text = "Remarque:";
            // 
            // tbRemarque
            // 
            this.tbRemarque.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.tbRemarque.Location = new System.Drawing.Point(35, 249);
            this.tbRemarque.Name = "tbRemarque";
            this.tbRemarque.Size = new System.Drawing.Size(403, 23);
            this.tbRemarque.TabIndex = 8;
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnAnnuler.Location = new System.Drawing.Point(35, 315);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(124, 30);
            this.btnAnnuler.TabIndex = 9;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnEnregistrer.Location = new System.Drawing.Point(314, 315);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(124, 30);
            this.btnEnregistrer.TabIndex = 10;
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = true;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // nudMontant
            // 
            this.nudMontant.DecimalPlaces = 2;
            this.nudMontant.Location = new System.Drawing.Point(35, 168);
            this.nudMontant.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudMontant.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudMontant.Name = "nudMontant";
            this.nudMontant.Size = new System.Drawing.Size(165, 23);
            this.nudMontant.TabIndex = 11;
            this.nudMontant.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.Black;
            this.lblTitre.Location = new System.Drawing.Point(25, 18);
            this.lblTitre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(164, 25);
            this.lblTitre.TabIndex = 12;
            this.lblTitre.Text = "Nouvelle dépense";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // FrmInscriptionDepense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 390);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.nudMontant);
            this.Controls.Add(this.btnEnregistrer);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.tbRemarque);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbService);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblAbonne);
            this.Controls.Add(this.cmbAbonnes);
            this.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.Name = "FrmInscriptionDepense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Inscription d\'une dépense";
            this.Load += new System.EventHandler(this.FrmInscriptionDepense_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudMontant)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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