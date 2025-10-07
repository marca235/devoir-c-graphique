using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Devoir
{
    public partial class Form2 : Form
    {

        public void ChargerModule(UserControl module)
        {
            splitContainer1.Panel1.Controls.Clear();
            module.Dock = DockStyle.Fill;
            splitContainer1.Panel1.Controls.Add(module);
        }

        public Form2()
        {
            InitializeComponent();

            this.MinimumSize = new Size(950, 600); // largeur = 800px, hauteur = 600px minimum

            // Configuration du SplitContainer
            splitContainer1.Orientation = Orientation.Vertical;  // panels côte à côte
            splitContainer1.FixedPanel = FixedPanel.Panel1;       // Panel1 reste fixe
            splitContainer1.SplitterDistance = 200;              // largeur fixe

        }


        private void OuvrirModule(UserControl module)
        {
            splitContainer1.Panel2.Controls.Clear(); // Efface l’ancien contenu
            module.Dock = DockStyle.Fill;  // Prend tout l’espace disponible
            splitContainer1.Panel2.Controls.Add(module);
            
        }
        

        private void LoadModule(UserControl uc)
        {
            this.splitContainer1.Panel2.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(uc);
            uc.BringToFront();
        }

        private void btn_clients_Click(object sender, EventArgs e)
        {
            OuvrirModule(new Clients());
            LoadModule(new Clients());

            


        }

        //private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        //{

        //}

        //private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        //{

        //}

        private void btn_articles_Click(object sender, EventArgs e)
        {
            OuvrirModule(new Articles());
            LoadModule(new Articles());

           
        }

        private void btn_commandes_Click(object sender, EventArgs e)
        {
            OuvrirModule(new Commandes());
            LoadModule(new Commandes());

            
        }

        

        public void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
