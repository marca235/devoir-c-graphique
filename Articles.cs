using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Devoir
{
    public partial class Articles : UserControl
    {
        public void ClearField()
        {
            rt_nom.Clear();
            rt_prix.Clear();
            rt_quantite.Clear();
            rt_couleur.Clear();
            cb_categorie.SelectedIndex = 1;
        }
        public Articles()
        {
            InitializeComponent();
            listView2.View = View.Details;
            listView2.Columns.Add("ID", 50);
            listView2.Columns.Add("Nom", 50);
            listView2.Columns.Add("Prix", 100);
            listView2.Columns.Add("Quantité", 100);
            listView2.Columns.Add("Couleur", 150);
            listView2.Columns.Add("Catégorie", 100);
        }




        int compteur = 1;

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_ajouter1_Click(object sender, EventArgs e)
        {
            if (rt_nom.Text == "" || rt_prix.Text == "" || rt_quantite.Text == "" || rt_couleur.Text == "" || cb_categorie.Text == "")
            {
                MessageBox.Show("Veuillez remplir tous les champs");
                return;
            }

            String nom = rt_nom.Text;
            String prix = rt_prix.Text;
            int qt = int.Parse(rt_quantite.Text);
            String couleur = rt_couleur.Text;
            String categorie = cb_categorie.Text;


            string[] row = { "" + compteur, nom, prix, qt.ToString(), couleur, categorie };


            listView2.Items.Add(new ListViewItem(row));
            compteur++;

            MessageBox.Show("L'article est ajouté avec succès !");
            ClearField();
        }

        private void listView2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView2.SelectedItems.Count > 0)
            {
                ListViewItem item = listView2.SelectedItems[0];

                rt_nom.Text = item.SubItems[1].Text;
                rt_prix.Text = item.SubItems[2].Text;
                rt_quantite.Text = item.SubItems[3].Text;
                rt_couleur.Text = item.SubItems[4].Text;
                cb_categorie.Text = item.SubItems[5].Text;

                btn_modfier2.Enabled = true;
                btn_supprimer2.Enabled = true;
            }
            else
            {

                btn_modfier2.Enabled = false;
                btn_supprimer2.Enabled = false;
            }
        }

        private void btn_modfier2_Click(object sender, EventArgs e)
        {
            if (listView2.SelectedItems.Count > 0)
            {
                ListViewItem item = listView2.SelectedItems[0];


                item.SubItems[1].Text = rt_nom.Text;
                item.SubItems[2].Text = rt_prix.Text;
                item.SubItems[3].Text = rt_quantite.Text;
                item.SubItems[4].Text = rt_couleur.Text;
                item.SubItems[5].Text = cb_categorie.Text;


                MessageBox.Show("L'article est modifié avec succès !");
                btn_modfier2.Enabled = true;
                btn_supprimer2.Enabled = true;

            }
            else
            {
                MessageBox.Show("Veuillez sélectionner l'article à modifier.");
                btn_modfier2.Enabled = false;
                btn_supprimer2.Enabled = false;

            }
            ClearField();
        }

        private void btn_supprimer2_Click(object sender, EventArgs e)
        {
            if (listView2.SelectedItems.Count > 0)
            {
                DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cet article ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    listView2.Items.Remove(listView2.SelectedItems[0]);
                    MessageBox.Show("L'article est supprimé avec succès!");
                }
                btn_modfier2.Enabled = true;
                btn_supprimer2.Enabled = true;
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner l'article à supprimer.");
                btn_modfier2.Enabled = false;
                btn_supprimer2.Enabled = false;
            }

            ClearField();
        }

        private void rt_prix_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Vérifie si le caractère n'est pas un chiffre et pas une touche de contrôle (ex: Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Empêche la saisie
                MessageBox.Show("Veuillez entrer uniquement des chiffres.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void rt_quantite_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Vérifie si le caractère n'est pas un chiffre et pas une touche de contrôle (ex: Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Empêche la saisie
                MessageBox.Show("Veuillez entrer uniquement des chiffres.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        public void btnHamburger_Click(object sender, EventArgs e)
        {
            Form2 form = (Form2)Application.OpenForms["Form2"];
            if (form != null)
            {
                form.ChargerModule(new Clients()); // ou Articles(), Commandes(), etc.
            }




        }
    }
}
