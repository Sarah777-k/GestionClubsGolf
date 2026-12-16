namespace GestionClubsGolf.Forms.Depenses
{
    partial class frmStatistiquesDepensesAnneeAbonnement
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

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitre = new System.Windows.Forms.Label();
            this.grpFiltres = new System.Windows.Forms.GroupBox();
            this.lblAnnee = new System.Windows.Forms.Label();
            this.cboAnnee = new System.Windows.Forms.ComboBox();
            this.chkFiltrerAbonnement = new System.Windows.Forms.CheckBox();
            this.cboAbonnement = new System.Windows.Forms.ComboBox();
            this.grpResultats = new System.Windows.Forms.GroupBox();
            this.dgvStatistiques = new System.Windows.Forms.DataGridView();
            this.lblSousTotaux = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.pnlBas = new System.Windows.Forms.Panel();
            this.btnRetour = new System.Windows.Forms.Button();
            this.grpFiltres.SuspendLayout();
            this.grpResultats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatistiques)).BeginInit();
            this.pnlBas.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitre.Location = new System.Drawing.Point(18, 13);
            this.lblTitre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(366, 25);
            this.lblTitre.TabIndex = 3;
            this.lblTitre.Text = "Dépenses par année et par abonnement";
            // 
            // grpFiltres
            // 
            this.grpFiltres.BackColor = System.Drawing.Color.White;
            this.grpFiltres.Controls.Add(this.lblAnnee);
            this.grpFiltres.Controls.Add(this.cboAnnee);
            this.grpFiltres.Controls.Add(this.chkFiltrerAbonnement);
            this.grpFiltres.Controls.Add(this.cboAbonnement);
            this.grpFiltres.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFiltres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.grpFiltres.Location = new System.Drawing.Point(18, 44);
            this.grpFiltres.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpFiltres.Name = "grpFiltres";
            this.grpFiltres.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpFiltres.Size = new System.Drawing.Size(564, 75);
            this.grpFiltres.TabIndex = 1;
            this.grpFiltres.TabStop = false;
            this.grpFiltres.Text = "Filtres";
            // 
            // lblAnnee
            // 
            this.lblAnnee.AutoSize = true;
            this.lblAnnee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnnee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblAnnee.Location = new System.Drawing.Point(15, 23);
            this.lblAnnee.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAnnee.Name = "lblAnnee";
            this.lblAnnee.Size = new System.Drawing.Size(41, 15);
            this.lblAnnee.TabIndex = 0;
            this.lblAnnee.Text = "Année";
            // 
            // cboAnnee
            // 
            this.cboAnnee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.cboAnnee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAnnee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboAnnee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.cboAnnee.Location = new System.Drawing.Point(15, 39);
            this.cboAnnee.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboAnnee.Name = "cboAnnee";
            this.cboAnnee.Size = new System.Drawing.Size(136, 23);
            this.cboAnnee.TabIndex = 1;
            this.cboAnnee.SelectedIndexChanged += new System.EventHandler(this.cboAnnee_SelectedIndexChanged);
            // 
            // chkFiltrerAbonnement
            // 
            this.chkFiltrerAbonnement.AutoSize = true;
            this.chkFiltrerAbonnement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkFiltrerAbonnement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.chkFiltrerAbonnement.Location = new System.Drawing.Point(177, 23);
            this.chkFiltrerAbonnement.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkFiltrerAbonnement.Name = "chkFiltrerAbonnement";
            this.chkFiltrerAbonnement.Size = new System.Drawing.Size(147, 19);
            this.chkFiltrerAbonnement.TabIndex = 2;
            this.chkFiltrerAbonnement.Text = "Filtrer par abonnement";
            this.chkFiltrerAbonnement.CheckedChanged += new System.EventHandler(this.chkFiltrerAbonnement_CheckedChanged);
            // 
            // cboAbonnement
            // 
            this.cboAbonnement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.cboAbonnement.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAbonnement.Enabled = false;
            this.cboAbonnement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboAbonnement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.cboAbonnement.Location = new System.Drawing.Point(177, 39);
            this.cboAbonnement.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboAbonnement.Name = "cboAbonnement";
            this.cboAbonnement.Size = new System.Drawing.Size(370, 23);
            this.cboAbonnement.TabIndex = 3;
            this.cboAbonnement.SelectedIndexChanged += new System.EventHandler(this.cboAbonnement_SelectedIndexChanged);
            // 
            // grpResultats
            // 
            this.grpResultats.BackColor = System.Drawing.Color.White;
            this.grpResultats.Controls.Add(this.dgvStatistiques);
            this.grpResultats.Controls.Add(this.lblSousTotaux);
            this.grpResultats.Controls.Add(this.lblTotal);
            this.grpResultats.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpResultats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.grpResultats.Location = new System.Drawing.Point(18, 130);
            this.grpResultats.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpResultats.Name = "grpResultats";
            this.grpResultats.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpResultats.Size = new System.Drawing.Size(564, 289);
            this.grpResultats.TabIndex = 2;
            this.grpResultats.TabStop = false;
            this.grpResultats.Text = "Répartition, sous-totaux et total";
            // 
            // dgvStatistiques
            // 
            this.dgvStatistiques.AllowUserToAddRows = false;
            this.dgvStatistiques.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvStatistiques.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvStatistiques.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStatistiques.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvStatistiques.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvStatistiques.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvStatistiques.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvStatistiques.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvStatistiques.EnableHeadersVisualStyles = false;
            this.dgvStatistiques.Location = new System.Drawing.Point(12, 23);
            this.dgvStatistiques.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvStatistiques.Name = "dgvStatistiques";
            this.dgvStatistiques.ReadOnly = true;
            this.dgvStatistiques.RowHeadersWidth = 45;
            this.dgvStatistiques.RowTemplate.Height = 26;
            this.dgvStatistiques.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStatistiques.Size = new System.Drawing.Size(540, 211);
            this.dgvStatistiques.TabIndex = 0;
            // 
            // lblSousTotaux
            // 
            this.lblSousTotaux.AutoSize = true;
            this.lblSousTotaux.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSousTotaux.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblSousTotaux.Location = new System.Drawing.Point(12, 242);
            this.lblSousTotaux.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSousTotaux.Name = "lblSousTotaux";
            this.lblSousTotaux.Size = new System.Drawing.Size(139, 15);
            this.lblSousTotaux.TabIndex = 1;
            this.lblSousTotaux.Text = "Sous-totaux par année :";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTotal.Location = new System.Drawing.Point(12, 262);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(149, 19);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "Total général : 0,00 $";
            // 
            // pnlBas
            // 
            this.pnlBas.BackColor = System.Drawing.Color.White;
            this.pnlBas.Controls.Add(this.btnRetour);
            this.pnlBas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBas.Location = new System.Drawing.Point(0, 429);
            this.pnlBas.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlBas.Name = "pnlBas";
            this.pnlBas.Size = new System.Drawing.Size(600, 52);
            this.pnlBas.TabIndex = 0;
            // 
            // btnRetour
            // 
            this.btnRetour.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnRetour.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetour.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRetour.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnRetour.Location = new System.Drawing.Point(477, 10);
            this.btnRetour.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(105, 31);
            this.btnRetour.TabIndex = 0;
            this.btnRetour.Text = "Retour au menu";
            this.btnRetour.UseVisualStyleBackColor = false;
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);
            // 
            // frmStatistiquesDepensesAnneeAbonnement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(600, 481);
            this.Controls.Add(this.pnlBas);
            this.Controls.Add(this.grpResultats);
            this.Controls.Add(this.grpFiltres);
            this.Controls.Add(this.lblTitre);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmStatistiquesDepensesAnneeAbonnement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Dépenses par année et par abonnement";
            this.Load += new System.EventHandler(this.frmStatistiquesDepensesAnneeAbonnement_Load);
            this.grpFiltres.ResumeLayout(false);
            this.grpFiltres.PerformLayout();
            this.grpResultats.ResumeLayout(false);
            this.grpResultats.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatistiques)).EndInit();
            this.pnlBas.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.GroupBox grpFiltres;
        private System.Windows.Forms.Label lblAnnee;
        private System.Windows.Forms.ComboBox cboAnnee;
        private System.Windows.Forms.CheckBox chkFiltrerAbonnement;
        private System.Windows.Forms.ComboBox cboAbonnement;
        private System.Windows.Forms.GroupBox grpResultats;
        private System.Windows.Forms.DataGridView dgvStatistiques;
        private System.Windows.Forms.Label lblSousTotaux;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel pnlBas;
        private System.Windows.Forms.Button btnRetour;
    }
}