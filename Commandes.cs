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
    public partial class Commandes : UserControl
    {
        public void ClearField()
        {
            rt_produit.Clear();
            rt_quant.Clear();
            rt_px.Clear();
            cb_paiment.SelectedIndex = 1;
        }
        public Commandes()
        {
            InitializeComponent();
            listView3.View = View.Details;
            listView3.Columns.Add("ID", 50);
            listView3.Columns.Add("Produit", 100);
            listView3.Columns.Add("Quantité", 70);
            listView3.Columns.Add("Prix", 50);
            listView3.Columns.Add("Mode de paiment", 100);

        }
        int compteur = 1;

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btn_comander_Click(object sender, EventArgs e)
        {
            if (rt_produit.Text == "" || rt_quant.Text == "" || rt_px.Text == "" || cb_paiment.Text == "")
            {
                MessageBox.Show("Veuillez remplir tous les champs");
                return;
            }

            String nom = rt_produit.Text;
            int quantite = int.Parse(rt_quant.Text);
            int prix = int.Parse(rt_px.Text);
            String categorie = cb_paiment.Text;


            string[] row = { "" + compteur, nom, quantite.ToString(), prix.ToString(),categorie };


            listView3.Items.Add(new ListViewItem(row));
            compteur++;

            MessageBox.Show("La commande est reussi avec succès !");
            ClearField();
            


        }

        private void listView3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView3.SelectedItems.Count > 0)
            {
                ListViewItem item = listView3.SelectedItems[0];

                rt_produit.Text = item.SubItems[1].Text;
                rt_quant.Text = item.SubItems[2].Text;
                rt_px.Text = item.SubItems[3].Text;
                cb_paiment.Text = item.SubItems[4].Text;

                btn3_modifier.Enabled = true;
                btn3_supprimer.Enabled = true;
            }
            else
            {

                btn3_modifier.Enabled = false;
                btn3_supprimer.Enabled = false;
            }
        }

        private void btn3_modifier_Click(object sender, EventArgs e)
        {
            if (listView3.SelectedItems.Count > 0)
            {
                ListViewItem item = listView3.SelectedItems[0];


                item.SubItems[1].Text = rt_produit.Text;
                item.SubItems[2].Text = rt_quant.Text;
                item.SubItems[3].Text = rt_px.Text;
                item.SubItems[4].Text = cb_paiment.Text;


                MessageBox.Show("La commande est modifié avec succès !");
                btn3_modifier.Enabled = true;
                btn3_supprimer.Enabled = true;

            }
            else
            {
                MessageBox.Show("Veuillez sélectionner la commande à modifier.");
                btn3_modifier.Enabled = false;
                btn3_supprimer.Enabled = false;

            }
            ClearField();
        }

        private void btn3_supprimer_Click(object sender, EventArgs e)
        {
            if (listView3.SelectedItems.Count > 0)
            {
                DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cette commande ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    listView3.Items.Remove(listView3.SelectedItems[0]);
                    MessageBox.Show("La commande est supprimé avec succès!");
                }
                btn3_modifier.Enabled = true;
                btn3_supprimer.Enabled = true;
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner la commande à supprimer.");
                btn3_modifier.Enabled = false;
                btn3_supprimer.Enabled = false;
            }

            ClearField();
        }

        private void rt_quant_TextChanged(object sender, KeyPressEventArgs e)
        {

           
        }

        private void rt_quant_TextChanged(object sender, EventArgs e)
        {

        }

        private void rt_quant_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Vérifie si le caractère n'est pas un chiffre et pas une touche de contrôle (ex: Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Empêche la saisie
                MessageBox.Show("Veuillez entrer uniquement des chiffres.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void rt_px_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Vérifie si le caractère n'est pas un chiffre et pas une touche de contrôle (ex: Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Empêche la saisie
                MessageBox.Show("Veuillez entrer uniquement des chiffres.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
