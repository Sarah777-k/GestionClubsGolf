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
            System.Drawing.Color couleurFond = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            System.Drawing.Color couleurFoncee = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            System.Drawing.Color couleurTexte = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            System.Drawing.Color couleurVertGolf = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(67)))));
            System.Drawing.Color couleurBordure = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));

            this.nudNo = new System.Windows.Forms.NumericUpDown();
            this.tbMdp = new System.Windows.Forms.TextBox();
            this.btnAfficherMdp = new System.Windows.Forms.Button();
            this.lblNoUtil = new System.Windows.Forms.Label();
            this.lblMdp = new System.Windows.Forms.Label();
            this.lblConnexion = new System.Windows.Forms.Label();
            this.btnConnexion = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudNo)).BeginInit();
            this.SuspendLayout();
            // 
            // lblConnexion
            // 
            this.lblConnexion.AutoSize = true;
            this.lblConnexion.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConnexion.ForeColor = couleurFoncee;
            this.lblConnexion.Location = new System.Drawing.Point(28, 22);
            this.lblConnexion.Name = "lblConnexion";
            this.lblConnexion.Size = new System.Drawing.Size(111, 25);
            this.lblConnexion.TabIndex = 0;
            this.lblConnexion.Text = "Connexion";
            // 
            // lblNoUtil
            // 
            this.lblNoUtil.AutoSize = true;
            this.lblNoUtil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoUtil.ForeColor = couleurTexte;
            this.lblNoUtil.Location = new System.Drawing.Point(28, 68);
            this.lblNoUtil.Name = "lblNoUtil";
            this.lblNoUtil.Size = new System.Drawing.Size(154, 17);
            this.lblNoUtil.TabIndex = 1;
            this.lblNoUtil.Text = "Numéro d'utilisateur :";
            // 
            // nudNo
            // 
            this.nudNo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudNo.Location = new System.Drawing.Point(198, 65);
            this.nudNo.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nudNo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudNo.Name = "nudNo";
            this.nudNo.Size = new System.Drawing.Size(214, 25);
            this.nudNo.TabIndex = 2;
            this.nudNo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblMdp
            // 
            this.lblMdp.AutoSize = true;
            this.lblMdp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMdp.ForeColor = couleurTexte;
            this.lblMdp.Location = new System.Drawing.Point(28, 112);
            this.lblMdp.Name = "lblMdp";
            this.lblMdp.Size = new System.Drawing.Size(110, 17);
            this.lblMdp.TabIndex = 3;
            this.lblMdp.Text = "Mot de passe :";
            // 
            // tbMdp
            // 
            this.tbMdp.BackColor = System.Drawing.Color.White;
            this.tbMdp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbMdp.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbMdp.Location = new System.Drawing.Point(198, 109);
            this.tbMdp.Name = "tbMdp";
            this.tbMdp.PasswordChar = '*';
            this.tbMdp.Size = new System.Drawing.Size(172, 25);
            this.tbMdp.TabIndex = 4;
            // 
            // btnAfficherMdp
            // 
            this.btnAfficherMdp.BackColor = System.Drawing.Color.White;
            this.btnAfficherMdp.FlatAppearance.BorderColor = couleurBordure;
            this.btnAfficherMdp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAfficherMdp.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAfficherMdp.ForeColor = couleurTexte;
            this.btnAfficherMdp.Location = new System.Drawing.Point(374, 109);
            this.btnAfficherMdp.Name = "btnAfficherMdp";
            this.btnAfficherMdp.Size = new System.Drawing.Size(38, 25);
            this.btnAfficherMdp.TabIndex = 5;
            this.btnAfficherMdp.TabStop = false;
            this.btnAfficherMdp.Text = "👁";
            this.btnAfficherMdp.UseVisualStyleBackColor = false;
            this.btnAfficherMdp.Click += new System.EventHandler(this.btnAfficherMdp_Click);
            // 
            // btnQuitter
            // 
            this.btnQuitter.BackColor = System.Drawing.Color.White;
            this.btnQuitter.FlatAppearance.BorderColor = couleurBordure;
            this.btnQuitter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitter.ForeColor = couleurTexte;
            this.btnQuitter.Location = new System.Drawing.Point(28, 160);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(184, 34);
            this.btnQuitter.TabIndex = 7;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = false;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // btnConnexion
            // 
            this.btnConnexion.BackColor = couleurVertGolf;
            this.btnConnexion.FlatAppearance.BorderSize = 0;
            this.btnConnexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnexion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConnexion.ForeColor = System.Drawing.Color.White;
            this.btnConnexion.Location = new System.Drawing.Point(228, 160);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Size = new System.Drawing.Size(184, 34);
            this.btnConnexion.TabIndex = 6;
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
            this.ClientSize = new System.Drawing.Size(440, 216);
            this.Controls.Add(this.btnAfficherMdp);
            this.Controls.Add(this.btnQuitter);
            this.Controls.Add(this.btnConnexion);
            this.Controls.Add(this.tbMdp);
            this.Controls.Add(this.lblMdp);
            this.Controls.Add(this.nudNo);
            this.Controls.Add(this.lblNoUtil);
            this.Controls.Add(this.lblConnexion);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmConnexion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Connexion";
            this.Load += new System.EventHandler(this.frmConnexion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudNo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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