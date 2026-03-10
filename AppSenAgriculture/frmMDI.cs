using AppSenAgriculture.Views.Account;
using AppSenAgriculture.Views.Parametre;
using AppSenAgriculture.Helper;
using AppSenAgriculture.Models;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppSenAgriculture
{
    public partial class frmMDI : Form
    {
        public string profil;
        public string identifiantUtilisateur;
        public string emailUtilisateur;
        public string nomCompletUtilisateur;

        public frmMDI()
        {
            InitializeComponent();
            CreerDashboard();
        }

        /// <summary>
        /// Crée le dashboard d'accueil moderne
        /// </summary>
        private void CreerDashboard()
        {
            // Panel principal du dashboard
            Panel pnlDashboard = new Panel
            {
                Name = "pnlDashboard",
                Dock = DockStyle.Fill,
                BackColor = ThemeManager.BackgroundColor,
                Padding = new Padding(40, 60, 40, 40)
            };

            // Titre de bienvenue
            Label lblBienvenue = new Label
            {
                Text = "Bienvenue sur SEN AGRICULTURE",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = ThemeManager.PrimaryColor,
                AutoSize = true,
                Location = new Point(40, 60)
            };

            // Sous-titre
            Label lblSousTitre = new Label
            {
                Text = "Système de Gestion Agricole Moderne",
                Font = new Font("Segoe UI", 14F, FontStyle.Regular),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = true,
                Location = new Point(40, 110)
            };

            pnlDashboard.Controls.Add(lblBienvenue);
            pnlDashboard.Controls.Add(lblSousTitre);

            // Ajouter les cards de statistiques
            CreerStatsCards(pnlDashboard);

            // Ajouter au formulaire AVANT le menu (z-order)
            this.Controls.Add(pnlDashboard);
            pnlDashboard.SendToBack(); // Mettre en arrière-plan
        }

        /// <summary>
        /// Crée les cards de statistiques
        /// </summary>
        private void CreerStatsCards(Panel parent)
        {
            int startY = 180;
            int startX = 60;
            int cardWidth = 280;
            int cardHeight = 160;
            int spacing = 40;

            // Card 1: Produits
            CreerCard(parent, "Produits", GetNombreProduits().ToString(), 
                     ThemeManager.PrimaryColor, startX, startY, cardWidth, cardHeight);

            // Card 2: Catégories
            CreerCard(parent, "Catégories", GetNombreCategories().ToString(), 
                     ThemeManager.AccentColor, startX + cardWidth + spacing, startY, cardWidth, cardHeight);

            // Card 3: Clients
            CreerCard(parent, "Clients", GetNombreClients().ToString(), 
                     ThemeManager.SuccessColor, startX + (cardWidth + spacing) * 2, startY, cardWidth, cardHeight);

            // Message d'info
            Label lblInfo = new Label
            {
                Text = "Utilisez le menu ci-dessus pour accéder aux différentes fonctionnalités",
                Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                ForeColor = Color.FromArgb(120, 120, 120),
                AutoSize = true,
                Location = new Point(startX, startY + cardHeight + 60)
            };
            parent.Controls.Add(lblInfo);
        }

        /// <summary>
        /// Crée une card de statistique
        /// </summary>
        private void CreerCard(Panel parent, string titre, string valeur, Color couleur, int x, int y, int width, int height)
        {
            Panel card = new Panel
            {
                BackColor = Color.White,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Padding = new Padding(25)
            };

            // Barre colorée en haut
            Panel topBar = new Panel
            {
                BackColor = couleur,
                Dock = DockStyle.Top,
                Height = 6
            };

            // Titre
            Label lblTitre = new Label
            {
                Text = titre,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 80),
                AutoSize = true,
                Location = new Point(25, 25)
            };

            // Valeur (nombre)
            Label lblValeur = new Label
            {
                Text = valeur,
                Font = new Font("Segoe UI", 42F, FontStyle.Bold),
                ForeColor = couleur,
                AutoSize = true,
                Location = new Point(25, 65)
            };

            card.Controls.Add(topBar);
            card.Controls.Add(lblTitre);
            card.Controls.Add(lblValeur);

            parent.Controls.Add(card);
        }

        /// <summary>
        /// Récupère le nombre de produits
        /// </summary>
        private int GetNombreProduits()
        {
            try
            {
                using (BdSenAgricultureContext db = new BdSenAgricultureContext())
                {
                    return db.produits.Count();
                }
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Récupère le nombre de catégories
        /// </summary>
        private int GetNombreCategories()
        {
            try
            {
                using (BdSenAgricultureContext db = new BdSenAgricultureContext())
                {
                    return db.categories.Count();
                }
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Récupère le nombre de clients
        /// </summary>
        private int GetNombreClients()
        {
            try
            {
                using (BdSenAgricultureContext db = new BdSenAgricultureContext())
                {
                    return db.clients.Count();
                }
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Ferme tout les formulaires enfants ouverts
        /// </summary>
        private void fermer()
        {
            Form[] charr = this.MdiChildren;

            // Fermer tous les formulaires enfants
            foreach (Form chform in charr)
            {
                chform.Close();
            }

            // Afficher le dashboard quand tous les formulaires sont fermés
            AfficherDashboard();
        }

        /// <summary>
        /// Affiche le dashboard d'accueil
        /// </summary>
        private void AfficherDashboard()
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl.Name == "pnlDashboard")
                {
                    ctrl.Visible = true;
                    ctrl.BringToFront();
                    return;
                }
            }
        }

        /// <summary>
        /// Cache le dashboard quand un formulaire est ouvert
        /// </summary>
        private void CacherDashboard()
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl.Name == "pnlDashboard")
                {
                    ctrl.Visible = false;
                    return;
                }
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void quitterToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// se deconnecter de l application
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void seDeconnecterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmConnexion f= new frmConnexion();
            f.Show();
            this.Close();
        }
        /// <summary>
        /// Quitter l application
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void quitterToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
        /// <summary>
        /// ouvrir le formulaire produit
        /// </summary>
        private void produitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            CacherDashboard();
            frmProduit f = new frmProduit();
            f.MdiParent=this;
           f.Show();
            f.WindowState = FormWindowState.Maximized;
        }
        /// <summary>
        /// ouvrir le formulaire categorie
        /// </summary>
        private void cateorieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            CacherDashboard();
            frmCategorie f=new frmCategorie();
            f.MdiParent=this;
            f.Show();
            f.WindowState = FormWindowState.Maximized;
        }

        private void frmMDI_Load(object sender, EventArgs e)
        {
            Computer myComputer = new Computer();
            this.Width = myComputer.Screen.Bounds.Width;
            this.Height = myComputer.Screen.Bounds.Height;
            this.Location = new Point(0, 0);

            // Appliquer le thème au menu
            ThemeManager.ApplyMDITheme(this, menuStrip2);

            // AFFICHER LE DASHBOARD AU DÉMARRAGE
            AfficherDashboard();

            if(profil=="Admin")
            {
                parametreToolStripMenuItem.Visible = false;
                securiteToolStripMenuItem.Visible = true;

            }else if (profil=="Client")
            {
                parametreToolStripMenuItem.Visible = true;
                securiteToolStripMenuItem.Visible = false;
            }
        }

        private void lToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void securiteToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// ouvrir le formulaire client
        /// </summary>
        private void clientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            CacherDashboard();
            frmClient f = new frmClient();
            f.MdiParent=this;
            f.Show();
            f.WindowState = FormWindowState.Maximized;
        }

        /// <summary>
        /// Ouvrir le formulaire de changement de mot de passe
        /// </summary>
        private void changerMotDePasseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword f = new frmChangePassword(identifiantUtilisateur, emailUtilisateur, nomCompletUtilisateur);
            f.ShowDialog();
        }
    }
}
