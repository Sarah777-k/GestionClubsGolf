namespace GestionClubsGolf.Forms.Authentification
{
    partial class frmConnexion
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
            System.Drawing.Color couleurFond = System.Drawing.Color.FromArgb(244, 247, 250);
            System.Drawing.Color couleurFoncee = System.Drawing.Color.FromArgb(24, 42, 58);
            System.Drawing.Color couleurTexte = System.Drawing.Color.FromArgb(40, 52, 64);
            System.Drawing.Color couleurVertGolf = System.Drawing.Color.FromArgb(31, 111, 67);
            System.Drawing.Color couleurBordure = System.Drawing.Color.FromArgb(190, 200, 210);
            System.Drawing.Color couleurChamp = System.Drawing.Color.FromArgb(248, 250, 252);

            // Instanciation de tous les contrôles en premier
            this.pnlEntete = new System.Windows.Forms.Panel();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.lblConnexion = new System.Windows.Forms.Label();
            this.pnlCarte = new System.Windows.Forms.Panel();
            this.nudNo = new System.Windows.Forms.NumericUpDown();
            this.tbMdp = new System.Windows.Forms.TextBox();
            this.btnAfficherMdp = new System.Windows.Forms.Button();
            this.lblNoUtil = new System.Windows.Forms.Label();
            this.lblMdp = new System.Windows.Forms.Label();
            this.pnlBas = new System.Windows.Forms.Panel();
            this.btnConnexion = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.nudNo)).BeginInit();
            this.pnlEntete.SuspendLayout();
            this.pnlCarte.SuspendLayout();
            this.pnlBas.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlEntete
            // 
            this.pnlEntete.BackColor = couleurFoncee;
            this.pnlEntete.Controls.Add(this.lblConnexion);
            this.pnlEntete.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEntete.Location = new System.Drawing.Point(0, 0);
            this.pnlEntete.Name = "pnlEntete";
            this.pnlEntete.Size = new System.Drawing.Size(440, 52);
            this.pnlEntete.TabIndex = 0;

            // 
            // lblConnexion
            // 
            this.lblConnexion.AutoSize = true;
            this.lblConnexion.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblConnexion.ForeColor = System.Drawing.Color.White;
            this.lblConnexion.Location = new System.Drawing.Point(24, 14);
            this.lblConnexion.Name = "lblConnexion";
            this.lblConnexion.Size = new System.Drawing.Size(104, 23);
            this.lblConnexion.TabIndex = 0;
            this.lblConnexion.Text = "Connexion";

            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = couleurVertGolf;
            this.pnlAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccent.Location = new System.Drawing.Point(0, 52);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(440, 4);
            this.pnlAccent.TabIndex = 1;

            // 
            // pnlCarte
            // 
            this.pnlCarte.BackColor = System.Drawing.Color.White;
            this.pnlCarte.Controls.Add(this.lblNoUtil);
            this.pnlCarte.Controls.Add(this.nudNo);
            this.pnlCarte.Controls.Add(this.lblMdp);
            this.pnlCarte.Controls.Add(this.tbMdp);
            this.pnlCarte.Controls.Add(this.btnAfficherMdp);
            this.pnlCarte.Location = new System.Drawing.Point(20, 70);
            this.pnlCarte.Name = "pnlCarte";
            this.pnlCarte.Size = new System.Drawing.Size(400, 114);
            this.pnlCarte.TabIndex = 2;

            // 
            // lblNoUtil
            // 
            this.lblNoUtil.AutoSize = true;
            this.lblNoUtil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNoUtil.ForeColor = couleurTexte;
            this.lblNoUtil.Location = new System.Drawing.Point(16, 22);
            this.lblNoUtil.Name = "lblNoUtil";
            this.lblNoUtil.Size = new System.Drawing.Size(145, 15);
            this.lblNoUtil.TabIndex = 0;
            this.lblNoUtil.Text = "Numéro d'utilisateur :";

            // 
            // nudNo
            // 
            this.nudNo.BackColor = couleurChamp;
            this.nudNo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudNo.Location = new System.Drawing.Point(172, 18);
            this.nudNo.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            this.nudNo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudNo.Name = "nudNo";
            this.nudNo.Size = new System.Drawing.Size(212, 24);
            this.nudNo.TabIndex = 1;
            this.nudNo.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // 
            // lblMdp
            // 
            this.lblMdp.AutoSize = true;
            this.lblMdp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMdp.ForeColor = couleurTexte;
            this.lblMdp.Location = new System.Drawing.Point(16, 66);
            this.lblMdp.Name = "lblMdp";
            this.lblMdp.Size = new System.Drawing.Size(102, 15);
            this.lblMdp.TabIndex = 2;
            this.lblMdp.Text = "Mot de passe :";

            // 
            // tbMdp
            // 
            this.tbMdp.BackColor = couleurChamp;
            this.tbMdp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbMdp.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tbMdp.Location = new System.Drawing.Point(172, 62);
            this.tbMdp.Name = "tbMdp";
            this.tbMdp.PasswordChar = '*';
            this.tbMdp.Size = new System.Drawing.Size(172, 24);
            this.tbMdp.TabIndex = 3;

            // 
            // btnAfficherMdp
            // 
            this.btnAfficherMdp.BackColor = couleurChamp;
            this.btnAfficherMdp.FlatAppearance.BorderColor = couleurBordure;
            this.btnAfficherMdp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAfficherMdp.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAfficherMdp.ForeColor = couleurTexte;
            this.btnAfficherMdp.Location = new System.Drawing.Point(348, 62);
            this.btnAfficherMdp.Name = "btnAfficherMdp";
            this.btnAfficherMdp.Size = new System.Drawing.Size(36, 24);
            this.btnAfficherMdp.TabIndex = 4;
            this.btnAfficherMdp.TabStop = false;
            this.btnAfficherMdp.Text = "👁";
            this.btnAfficherMdp.UseVisualStyleBackColor = false;
            this.btnAfficherMdp.Click += new System.EventHandler(this.btnAfficherMdp_Click);

            // 
            // pnlBas
            // 
            this.pnlBas.BackColor = System.Drawing.Color.White;
            this.pnlBas.Controls.Add(this.btnQuitter);
            this.pnlBas.Controls.Add(this.btnConnexion);
            this.pnlBas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBas.Location = new System.Drawing.Point(0, 198);
            this.pnlBas.Name = "pnlBas";
            this.pnlBas.Size = new System.Drawing.Size(440, 54);
            this.pnlBas.TabIndex = 3;

            // 
            // btnQuitter
            // 
            this.btnQuitter.BackColor = couleurChamp;
            this.btnQuitter.FlatAppearance.BorderColor = couleurBordure;
            this.btnQuitter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuitter.ForeColor = couleurTexte;
            this.btnQuitter.Location = new System.Drawing.Point(20, 10);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(192, 34);
            this.btnQuitter.TabIndex = 1;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = false;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);

            // 
            // btnConnexion
            // 
            this.btnConnexion.BackColor = couleurVertGolf;
            this.btnConnexion.FlatAppearance.BorderSize = 0;
            this.btnConnexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnexion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnConnexion.ForeColor = System.Drawing.Color.White;
            this.btnConnexion.Location = new System.Drawing.Point(228, 10);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Size = new System.Drawing.Size(192, 34);
            this.btnConnexion.TabIndex = 0;
            this.btnConnexion.Text = "Se connecter";
            this.btnConnexion.UseVisualStyleBackColor = false;
            this.btnConnexion.Click += new System.EventHandler(this.btnConnexion_Click);

            // 
            // frmConnexion
            // 
            this.AcceptButton = this.btnConnexion;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = couleurFond;
            this.CancelButton = this.btnQuitter;
            this.ClientSize = new System.Drawing.Size(440, 252);
            this.Controls.Add(this.pnlCarte);
            this.Controls.Add(this.pnlBas);
            this.Controls.Add(this.pnlAccent);
            this.Controls.Add(this.pnlEntete);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmConnexion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Connexion";
            this.Load += new System.EventHandler(this.frmConnexion_Load);

            ((System.ComponentModel.ISupportInitialize)(this.nudNo)).EndInit();
            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            this.pnlCarte.ResumeLayout(false);
            this.pnlCarte.PerformLayout();
            this.pnlBas.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.Panel pnlCarte;
        private System.Windows.Forms.Panel pnlBas;
        private System.Windows.Forms.NumericUpDown nudNo;
        private System.Windows.Forms.TextBox tbMdp;
        private System.Windows.Forms.Button btnAfficherMdp;
        private System.Windows.Forms.Label lblNoUtil;
        private System.Windows.Forms.Label lblMdp;
        private System.Windows.Forms.Label lblConnexion;
        private System.Windows.Forms.Button btnConnexion;
        private System.Windows.Forms.Button btnQuitter;
    }
}