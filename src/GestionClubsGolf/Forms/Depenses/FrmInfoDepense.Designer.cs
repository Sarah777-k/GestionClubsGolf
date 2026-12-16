namespace GestionClubsGolf.Forms.Depenses
{
    partial class FrmInfoDepense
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
            System.Drawing.Color couleurChamp = System.Drawing.Color.FromArgb(248, 250, 252);

            this.pnlEntete = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.pnlBas = new System.Windows.Forms.Panel();
            this.btnFermer = new System.Windows.Forms.Button();
            this.pnlContenu = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbAbonne = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbDate = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbMontant = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbService = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbEmploye = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tbTotal = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tbReste = new System.Windows.Forms.TextBox();
            this.pnlEntete.SuspendLayout();
            this.pnlBas.SuspendLayout();
            this.pnlContenu.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlEntete
            // 
            this.pnlEntete.BackColor = couleurMarine;
            this.pnlEntete.Controls.Add(this.lblTitre);
            this.pnlEntete.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEntete.Location = new System.Drawing.Point(0, 0);
            this.pnlEntete.Name = "pnlEntete";
            this.pnlEntete.Size = new System.Drawing.Size(416, 56);
            this.pnlEntete.TabIndex = 0;
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Location = new System.Drawing.Point(24, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(236, 25);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Information sur la dépense";
            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = couleurVertGolf;
            this.pnlAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccent.Location = new System.Drawing.Point(0, 56);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(416, 4);
            this.pnlAccent.TabIndex = 1;
            // 
            // pnlBas
            // 
            this.pnlBas.BackColor = System.Drawing.Color.White;
            this.pnlBas.Controls.Add(this.btnFermer);
            this.pnlBas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBas.Location = new System.Drawing.Point(0, 454);
            this.pnlBas.Name = "pnlBas";
            this.pnlBas.Size = new System.Drawing.Size(416, 58);
            this.pnlBas.TabIndex = 2;
            // 
            // btnFermer
            // 
            this.btnFermer.BackColor = couleurVertGolf;
            this.btnFermer.FlatAppearance.BorderSize = 0;
            this.btnFermer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFermer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFermer.ForeColor = System.Drawing.Color.White;
            this.btnFermer.Location = new System.Drawing.Point(272, 11);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(120, 36);
            this.btnFermer.TabIndex = 0;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = false;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // pnlContenu
            // 
            this.pnlContenu.BackColor = couleurFond;
            this.pnlContenu.Controls.Add(this.groupBox2);
            this.pnlContenu.Controls.Add(this.groupBox1);
            this.pnlContenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenu.Location = new System.Drawing.Point(0, 60);
            this.pnlContenu.Name = "pnlContenu";
            this.pnlContenu.Size = new System.Drawing.Size(416, 394);
            this.pnlContenu.TabIndex = 3;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.tbAbonne);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.tbDate);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.tbMontant);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.tbService);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.tbEmploye);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = couleurMarine;
            this.groupBox1.Location = new System.Drawing.Point(16, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(384, 252);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Détails de la dépense";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label1.ForeColor = couleurTexte;
            this.label1.Location = new System.Drawing.Point(18, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Abonné principal:";
            // 
            // tbAbonne
            // 
            this.tbAbonne.BackColor = couleurChamp;
            this.tbAbonne.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbAbonne.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbAbonne.Location = new System.Drawing.Point(140, 31);
            this.tbAbonne.Name = "tbAbonne";
            this.tbAbonne.ReadOnly = true;
            this.tbAbonne.Size = new System.Drawing.Size(226, 23);
            this.tbAbonne.TabIndex = 1;
            this.tbAbonne.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label2.ForeColor = couleurTexte;
            this.label2.Location = new System.Drawing.Point(18, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Date de la dépense:";
            // 
            // tbDate
            // 
            this.tbDate.BackColor = couleurChamp;
            this.tbDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbDate.Location = new System.Drawing.Point(140, 75);
            this.tbDate.Name = "tbDate";
            this.tbDate.ReadOnly = true;
            this.tbDate.Size = new System.Drawing.Size(226, 23);
            this.tbDate.TabIndex = 3;
            this.tbDate.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label3.ForeColor = couleurTexte;
            this.label3.Location = new System.Drawing.Point(18, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Montant:";
            // 
            // tbMontant
            // 
            this.tbMontant.BackColor = couleurChamp;
            this.tbMontant.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbMontant.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbMontant.Location = new System.Drawing.Point(140, 119);
            this.tbMontant.Name = "tbMontant";
            this.tbMontant.ReadOnly = true;
            this.tbMontant.Size = new System.Drawing.Size(226, 23);
            this.tbMontant.TabIndex = 5;
            this.tbMontant.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label4.ForeColor = couleurTexte;
            this.label4.Location = new System.Drawing.Point(18, 166);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 15);
            this.label4.TabIndex = 6;
            this.label4.Text = "Type de service:";
            // 
            // tbService
            // 
            this.tbService.BackColor = couleurChamp;
            this.tbService.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbService.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbService.Location = new System.Drawing.Point(140, 163);
            this.tbService.Name = "tbService";
            this.tbService.ReadOnly = true;
            this.tbService.Size = new System.Drawing.Size(226, 23);
            this.tbService.TabIndex = 7;
            this.tbService.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label5.ForeColor = couleurTexte;
            this.label5.Location = new System.Drawing.Point(18, 210);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 15);
            this.label5.TabIndex = 8;
            this.label5.Text = "Employé:";
            // 
            // tbEmploye
            // 
            this.tbEmploye.BackColor = couleurChamp;
            this.tbEmploye.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbEmploye.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbEmploye.Location = new System.Drawing.Point(140, 207);
            this.tbEmploye.Name = "tbEmploye";
            this.tbEmploye.ReadOnly = true;
            this.tbEmploye.Size = new System.Drawing.Size(226, 23);
            this.tbEmploye.TabIndex = 9;
            this.tbEmploye.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.White;
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.tbTotal);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.tbReste);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.groupBox2.ForeColor = couleurMarine;
            this.groupBox2.Location = new System.Drawing.Point(16, 274);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(384, 108);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Cumul de l\'année";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label6.ForeColor = couleurTexte;
            this.label6.Location = new System.Drawing.Point(18, 34);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 15);
            this.label6.TabIndex = 0;
            this.label6.Text = "Total:";
            // 
            // tbTotal
            // 
            this.tbTotal.BackColor = couleurChamp;
            this.tbTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbTotal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbTotal.Location = new System.Drawing.Point(140, 31);
            this.tbTotal.Name = "tbTotal";
            this.tbTotal.ReadOnly = true;
            this.tbTotal.Size = new System.Drawing.Size(226, 23);
            this.tbTotal.TabIndex = 1;
            this.tbTotal.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label7.ForeColor = couleurTexte;
            this.label7.Location = new System.Drawing.Point(18, 70);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 15);
            this.label7.TabIndex = 2;
            this.label7.Text = "Reste: ";
            // 
            // tbReste
            // 
            this.tbReste.BackColor = couleurChamp;
            this.tbReste.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbReste.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbReste.Location = new System.Drawing.Point(140, 67);
            this.tbReste.Name = "tbReste";
            this.tbReste.ReadOnly = true;
            this.tbReste.Size = new System.Drawing.Size(226, 23);
            this.tbReste.TabIndex = 3;
            this.tbReste.TabStop = false;
            // 
            // FrmInfoDepense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = couleurFond;
            this.ClientSize = new System.Drawing.Size(416, 512);
            this.Controls.Add(this.pnlContenu);
            this.Controls.Add(this.pnlBas);
            this.Controls.Add(this.pnlAccent);
            this.Controls.Add(this.pnlEntete);
            this.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmInfoDepense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Information sur la dépense";
            this.Load += new System.EventHandler(this.FrmInfoDepense_Load);
            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            this.pnlBas.ResumeLayout(false);
            this.pnlContenu.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.Panel pnlBas;
        private System.Windows.Forms.Panel pnlContenu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbAbonne;
        private System.Windows.Forms.TextBox tbDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbMontant;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbService;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbEmploye;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbTotal;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tbReste;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}