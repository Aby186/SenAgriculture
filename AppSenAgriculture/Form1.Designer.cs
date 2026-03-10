namespace AppSenAgriculture
{
    partial class frmConnexion
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            // ✅ Panels pour organisation
            this.pnlMain          = new System.Windows.Forms.Panel();
            this.pnlConnexion     = new System.Windows.Forms.Panel();
            this.lblTitre         = new System.Windows.Forms.Label();
            this.lblSousTitre     = new System.Windows.Forms.Label();
            this.label1           = new System.Windows.Forms.Label();
            this.txtIdentifiant   = new System.Windows.Forms.TextBox();
            this.label2           = new System.Windows.Forms.Label();
            this.txtMotDePasse    = new System.Windows.Forms.TextBox();
            this.pnlBoutons       = new System.Windows.Forms.Panel();
            this.btnSeConnecter   = new System.Windows.Forms.Button();
            this.btnQuitter       = new System.Windows.Forms.Button();

            this.pnlMain.SuspendLayout();
            this.pnlConnexion.SuspendLayout();
            this.pnlBoutons.SuspendLayout();
            this.SuspendLayout();

            // ──────────────────────────────────────────────────────────────
            // pnlMain — Panel principal (fond gris agriculture)
            // ──────────────────────────────────────────────────────────────
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.pnlMain.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location  = new System.Drawing.Point(0, 0);
            this.pnlMain.Name      = "pnlMain";
            this.pnlMain.Size      = new System.Drawing.Size(800, 550);
            this.pnlMain.TabIndex  = 0;
            this.pnlMain.Controls.Add(this.pnlConnexion);

            // ──────────────────────────────────────────────────────────────
            // pnlConnexion — Panel central de connexion (blanc)
            // ✅ Centré avec une belle ombre
            // ──────────────────────────────────────────────────────────────
            this.pnlConnexion.BackColor = System.Drawing.Color.White;
            this.pnlConnexion.Location  = new System.Drawing.Point(200, 80);
            this.pnlConnexion.Name      = "pnlConnexion";
            this.pnlConnexion.Size      = new System.Drawing.Size(400, 400);
            this.pnlConnexion.TabIndex  = 0;
            this.pnlConnexion.Padding   = new System.Windows.Forms.Padding(30);
            this.pnlConnexion.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitre,
                this.lblSousTitre,
                this.label1,
                this.txtIdentifiant,
                this.label2,
                this.txtMotDePasse,
                this.pnlBoutons
            });

            // lblTitre — Titre principal
            this.lblTitre.AutoSize  = false;
            this.lblTitre.Font      = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.lblTitre.Location  = new System.Drawing.Point(0, 20);
            this.lblTitre.Name      = "lblTitre";
            this.lblTitre.Size      = new System.Drawing.Size(400, 40);
            this.lblTitre.TabIndex  = 0;
            this.lblTitre.Text      = "SEN AGRICULTURE";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblSousTitre — Sous-titre
            this.lblSousTitre.AutoSize  = false;
            this.lblSousTitre.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblSousTitre.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblSousTitre.Location  = new System.Drawing.Point(0, 60);
            this.lblSousTitre.Name      = "lblSousTitre";
            this.lblSousTitre.Size      = new System.Drawing.Size(400, 30);
            this.lblSousTitre.TabIndex  = 1;
            this.lblSousTitre.Text      = "Système de Gestion Agricole";
            this.lblSousTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // label1 — Identifiant
            this.label1.AutoSize = true;
            this.label1.Font     = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(30, 120);
            this.label1.Name     = "label1";
            this.label1.TabIndex = 2;
            this.label1.Text     = "Identifiant";

            // txtIdentifiant
            this.txtIdentifiant.Font     = new System.Drawing.Font("Segoe UI", 11F);
            this.txtIdentifiant.Location = new System.Drawing.Point(30, 145);
            this.txtIdentifiant.Name     = "txtIdentifiant";
            this.txtIdentifiant.Size     = new System.Drawing.Size(340, 32);
            this.txtIdentifiant.TabIndex = 1;

            // label2 — Mot de passe
            this.label2.AutoSize = true;
            this.label2.Font     = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(30, 195);
            this.label2.Name     = "label2";
            this.label2.TabIndex = 4;
            this.label2.Text     = "Mot de passe";

            // txtMotDePasse
            this.txtMotDePasse.Font     = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMotDePasse.Location = new System.Drawing.Point(30, 220);
            this.txtMotDePasse.Name     = "txtMotDePasse";
            this.txtMotDePasse.Size     = new System.Drawing.Size(340, 32);
            this.txtMotDePasse.TabIndex = 2;
            this.txtMotDePasse.UseSystemPasswordChar = true;

            // ──────────────────────────────────────────────────────────────
            // pnlBoutons — Panel pour les boutons
            // ──────────────────────────────────────────────────────────────
            this.pnlBoutons.Location = new System.Drawing.Point(30, 280);
            this.pnlBoutons.Name     = "pnlBoutons";
            this.pnlBoutons.Size     = new System.Drawing.Size(340, 50);
            this.pnlBoutons.TabIndex = 6;
            this.pnlBoutons.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnSeConnecter,
                this.btnQuitter
            });

            // btnSeConnecter — Bouton de connexion (vert)
            this.btnSeConnecter.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnSeConnecter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeConnecter.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSeConnecter.ForeColor = System.Drawing.Color.White;
            this.btnSeConnecter.Location  = new System.Drawing.Point(175, 0);
            this.btnSeConnecter.Name      = "btnSeConnecter";
            this.btnSeConnecter.Size      = new System.Drawing.Size(165, 45);
            this.btnSeConnecter.TabIndex  = 3;
            this.btnSeConnecter.Text      = "🔓 &Se connecter";
            this.btnSeConnecter.UseVisualStyleBackColor = false;
            this.btnSeConnecter.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnSeConnecter.FlatAppearance.BorderSize = 0;
            this.btnSeConnecter.Click += new System.EventHandler(this.btnSeConnecter_Click);

            // btnQuitter — Bouton Quitter (gris)
            this.btnQuitter.BackColor = System.Drawing.Color.FromArgb(150, 150, 150);
            this.btnQuitter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitter.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.btnQuitter.ForeColor = System.Drawing.Color.White;
            this.btnQuitter.Location  = new System.Drawing.Point(0, 0);
            this.btnQuitter.Name      = "btnQuitter";
            this.btnQuitter.Size      = new System.Drawing.Size(165, 45);
            this.btnQuitter.TabIndex  = 4;
            this.btnQuitter.Text      = "❌ &Quitter";
            this.btnQuitter.UseVisualStyleBackColor = false;
            this.btnQuitter.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnQuitter.FlatAppearance.BorderSize = 0;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);

            // ──────────────────────────────────────────────────────────────
            // frmConnexion — Formulaire principal
            // ──────────────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(800, 550);
            this.ControlBox          = false;
            this.Font                = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.Name                = "frmConnexion";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "Sen Agriculture :: Connexion";
            this.Load               += new System.EventHandler(this.frmConnexion_Load);

            this.Controls.Add(this.pnlMain);

            this.pnlMain.ResumeLayout(false);
            this.pnlConnexion.ResumeLayout(false);
            this.pnlConnexion.PerformLayout();
            this.pnlBoutons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel      pnlMain;
        private System.Windows.Forms.Panel      pnlConnexion;
        private System.Windows.Forms.Label      lblTitre;
        private System.Windows.Forms.Label      lblSousTitre;
        private System.Windows.Forms.Label      label1;
        private System.Windows.Forms.TextBox    txtIdentifiant;
        private System.Windows.Forms.Label      label2;
        private System.Windows.Forms.TextBox    txtMotDePasse;
        private System.Windows.Forms.Panel      pnlBoutons;
        private System.Windows.Forms.Button     btnSeConnecter;
        private System.Windows.Forms.Button     btnQuitter;
    }
}
