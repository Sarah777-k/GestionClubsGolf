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
            this.nudNo = new System.Windows.Forms.NumericUpDown();
            this.tbMdp = new System.Windows.Forms.TextBox();
            this.lblNoUtil = new System.Windows.Forms.Label();
            this.lblMdp = new System.Windows.Forms.Label();
            this.lblConnexion = new System.Windows.Forms.Label();
            this.btnConnexion = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudNo)).BeginInit();
            this.SuspendLayout();
            // 
            // nudNo
            // 
            this.nudNo.Location = new System.Drawing.Point(196, 92);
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
            this.nudNo.Size = new System.Drawing.Size(137, 20);
            this.nudNo.TabIndex = 0;
            this.nudNo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // tbMdp
            // 
            this.tbMdp.Location = new System.Drawing.Point(196, 138);
            this.tbMdp.Name = "tbMdp";
            this.tbMdp.PasswordChar = '*';
            this.tbMdp.Size = new System.Drawing.Size(137, 20);
            this.tbMdp.TabIndex = 1;
            // 
            // lblNoUtil
            // 
            this.lblNoUtil.AutoSize = true;
            this.lblNoUtil.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblNoUtil.Location = new System.Drawing.Point(31, 90);
            this.lblNoUtil.Name = "lblNoUtil";
            this.lblNoUtil.Size = new System.Drawing.Size(159, 17);
            this.lblNoUtil.TabIndex = 2;
            this.lblNoUtil.Text = "Numéro d\'utilisateur:";
            // 
            // lblMdp
            // 
            this.lblMdp.AutoSize = true;
            this.lblMdp.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblMdp.Location = new System.Drawing.Point(31, 138);
            this.lblMdp.Name = "lblMdp";
            this.lblMdp.Size = new System.Drawing.Size(115, 17);
            this.lblMdp.TabIndex = 3;
            this.lblMdp.Text = "Mot de passe: ";
            // 
            // lblConnexion
            // 
            this.lblConnexion.AutoSize = true;
            this.lblConnexion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConnexion.Location = new System.Drawing.Point(137, 21);
            this.lblConnexion.Name = "lblConnexion";
            this.lblConnexion.Size = new System.Drawing.Size(112, 24);
            this.lblConnexion.TabIndex = 4;
            this.lblConnexion.Text = "Connexion";
            // 
            // btnConnexion
            // 
            this.btnConnexion.Location = new System.Drawing.Point(196, 189);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Size = new System.Drawing.Size(129, 23);
            this.btnConnexion.TabIndex = 5;
            this.btnConnexion.Text = "Se connecter";
            this.btnConnexion.UseVisualStyleBackColor = true;
            this.btnConnexion.Click += new System.EventHandler(this.btnConnexion_Click);
            // 
            // btnQuitter
            // 
            this.btnQuitter.Location = new System.Drawing.Point(34, 189);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(129, 23);
            this.btnQuitter.TabIndex = 6;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // frmConnexion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 224);
            this.Controls.Add(this.btnQuitter);
            this.Controls.Add(this.btnConnexion);
            this.Controls.Add(this.lblConnexion);
            this.Controls.Add(this.lblMdp);
            this.Controls.Add(this.lblNoUtil);
            this.Controls.Add(this.tbMdp);
            this.Controls.Add(this.nudNo);
            this.Name = "frmConnexion";
            this.Text = "Connexion";
            this.Load += new System.EventHandler(this.frmConnexion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudNo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudNo;
        private System.Windows.Forms.TextBox tbMdp;
        private System.Windows.Forms.Label lblNoUtil;
        private System.Windows.Forms.Label lblMdp;
        private System.Windows.Forms.Label lblConnexion;
        private System.Windows.Forms.Button btnConnexion;
        private System.Windows.Forms.Button btnQuitter;
    }
}