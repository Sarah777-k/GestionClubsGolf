namespace GestionClubsGolf.Forms.Abonnements
{
    partial class frmReabonnement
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

            // Instanciation de tous les contrôles en premier
            this.pnlEntete = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.pnlBtn = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnMenu = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.pnlContenu = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cboAbonnement = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRemarque = new System.Windows.Forms.TextBox();
            this.errMessage = new System.Windows.Forms.ErrorProvider(this.components);

            ((System.ComponentModel.ISupportInitialize)(this.errMessage)).BeginInit();
            this.pnlEntete.SuspendLayout();
            this.pnlBtn.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.pnlContenu.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlEntete
            // 
            this.pnlEntete.BackColor = couleurMarine;
            this.pnlEntete.Controls.Add(this.label1);
            this.pnlEntete.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEntete.Location = new System.Drawing.Point(0, 0);
            this.pnlEntete.Name = "pnlEntete";
            this.pnlEntete.Size = new System.Drawing.Size(680, 56);
            this.pnlEntete.TabIndex = 0;

            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(24, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(256, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Renouveller un abonnement";

            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = couleurVertGolf;
            this.pnlAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccent.Location = new System.Drawing.Point(0, 56);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(680, 4);
            this.pnlAccent.TabIndex = 1;

            // 
            // pnlBtn
            // 
            this.pnlBtn.BackColor = System.Drawing.Color.White;
            this.pnlBtn.Controls.Add(this.groupBox2);
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Location = new System.Drawing.Point(0, 382);
            this.pnlBtn.Name = "pnlBtn";
            this.pnlBtn.Size = new System.Drawing.Size(680, 72);
            this.pnlBtn.TabIndex = 2;

            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.White;
            this.groupBox2.Controls.Add(this.btnMenu);
            this.groupBox2.Controls.Add(this.btnEnregistrer);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.groupBox2.ForeColor = couleurMarine;
            this.groupBox2.Location = new System.Drawing.Point(24, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(632, 58);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;

            this.btnMenu.BackColor = couleurChamp;
            this.btnMenu.CausesValidation = false;
            this.btnMenu.FlatAppearance.BorderColor = couleurBordure;
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnMenu.ForeColor = couleurTexte;
            this.btnMenu.Location = new System.Drawing.Point(16, 14);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(150, 36);
            this.btnMenu.TabIndex = 0;
            this.btnMenu.Text = "Retour au menu";
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);

            this.btnEnregistrer.BackColor = couleurVertGolf;
            this.btnEnregistrer.FlatAppearance.BorderSize = 0;
            this.btnEnregistrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnregistrer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEnregistrer.ForeColor = System.Drawing.Color.White;
            this.btnEnregistrer.Location = new System.Drawing.Point(476, 14);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(140, 36);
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
            this.pnlContenu.Size = new System.Drawing.Size(680, 322);
            this.pnlContenu.TabIndex = 3;

            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cboAbonnement);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtRemarque);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = couleurMarine;
            this.groupBox1.Location = new System.Drawing.Point(24, 18);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(632, 286);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Informations de renouvellement";

            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = couleurVertGolf;
            this.label4.Location = new System.Drawing.Point(18, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(222, 15);
            this.label4.TabIndex = 0;
            this.label4.Text = "Date de renouvellement : aujourd'hui";

            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label2.ForeColor = couleurTexte;
            this.label2.Location = new System.Drawing.Point(18, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(193, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Liste des abonnements à renouveller";

            this.cboAbonnement.BackColor = couleurChamp;
            this.cboAbonnement.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAbonnement.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboAbonnement.FormattingEnabled = true;
            this.cboAbonnement.ItemHeight = 15;
            this.cboAbonnement.Location = new System.Drawing.Point(18, 82);
            this.cboAbonnement.MaxDropDownItems = 10;
            this.cboAbonnement.Name = "cboAbonnement";
            this.cboAbonnement.Size = new System.Drawing.Size(596, 23);
            this.cboAbonnement.TabIndex = 2;

            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label3.ForeColor = couleurTexte;
            this.label3.Location = new System.Drawing.Point(18, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(134, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Remarque (facultative)";

            this.txtRemarque.BackColor = couleurChamp;
            this.txtRemarque.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemarque.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRemarque.Location = new System.Drawing.Point(18, 144);
            this.txtRemarque.MinimumSize = new System.Drawing.Size(2, 23);
            this.txtRemarque.Name = "txtRemarque";
            this.txtRemarque.Size = new System.Drawing.Size(596, 23);
            this.txtRemarque.TabIndex = 4;

            // 
            // errMessage
            // 
            this.errMessage.ContainerControl = this;

            // 
            // frmReabonnement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = couleurFond;
            this.ClientSize = new System.Drawing.Size(680, 454);
            this.Controls.Add(this.pnlContenu);
            this.Controls.Add(this.pnlBtn);
            this.Controls.Add(this.pnlAccent);
            this.Controls.Add(this.pnlEntete);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReabonnement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion de Réabonnement";
            this.Load += new System.EventHandler(this.frmReabonnement_Load);

            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            this.pnlBtn.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.pnlContenu.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errMessage)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.Panel pnlContenu;
        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.ComboBox cboAbonnement;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtRemarque;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ErrorProvider errMessage;
    }
}