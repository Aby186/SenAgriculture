using AppSenAgriculture.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AppSenAgriculture.Models;

namespace AppSenAgriculture.Views.Parametre
{
    public partial class frmCategorie : Form
    {
        public frmCategorie()
        {
            InitializeComponent();
        }
        BdSenAgricultureContext db=new BdSenAgricultureContext();
        private void Effacer()
        {
            txtCode.Text=string.Empty;
            txtLibelle.Text=string.Empty;
            dgCategorie.DataSource = db.categories.ToList();
        }
        
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                Categorie c = new Categorie();
                c.LibelleCategorie = txtCode.Text;
                c.DescriptionCategorie= txtLibelle.Text;
                db.categories.Add(c);
                db.SaveChanges();
                Effacer();
                
            }
            catch (Exception ex) {


        }
    }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            txtCode.Text = dgCategorie.CurrentRow.Cells[1].Value.ToString();
            txtLibelle.Text= dgCategorie.CurrentRow.Cells[2].Value.ToString();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            try
            {
                int? id = int.Parse(dgCategorie.CurrentRow.Cells[0].Value.ToString());
                Categorie c = db.categories.Find(id);
                c.LibelleCategorie = txtCode.Text;
                c.DescriptionCategorie = txtLibelle.Text;
                db.categories.Add(c);
                db.SaveChanges();
                Effacer();
            }
            catch (Exception ex)
            {

            }
            
        }

        private void frmCategorie_Load(object sender, EventArgs e)
        {
            Effacer();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            try
            {
                int? id = int.Parse(dgCategorie.CurrentRow.Cells[0].Value.ToString());
                Categorie c = db.categories.Find(id);
                db.categories.Remove(c);
                db.SaveChanges();
                Effacer();
            }
            catch (Exception ex)
            {

            }
        }
    }
}
