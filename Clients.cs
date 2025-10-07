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
    public partial class Clients : UserControl
    {
        public void ClearFields()
        {
            rt_nom.Clear();
            rt_prenom.Clear();
            rt_email.Clear();
            rt_tel.Clear();
            cb_sexe.SelectedIndex = 1;
        }
        public Clients()
        {

            InitializeComponent();
            listView1.View = View.Details;
            listView1.Columns.Add("ID", 50);
            listView1.Columns.Add("Nom", 100);
            listView1.Columns.Add("Prénom", 100);
            listView1.Columns.Add("Email", 150);
            listView1.Columns.Add("Téléphone", 100);
            listView1.Columns.Add("Sexe", 100);
        }
        int compteur = 1;

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Clients_Load(object sender, EventArgs e)
        {


        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btn_ajout_cl_Click(object sender, EventArgs e)
        {
            if (rt_nom.Text=="" || rt_prenom.Text=="" || rt_tel.Text=="" || rt_email.Text=="" || cb_sexe.Text=="")
            {
                MessageBox.Show("Veuillez remplir tous les champs");
                return;
            }

            String nom = rt_nom.Text;
            String prenom = rt_prenom.Text;
            String email = rt_email.Text;
            int tel = int.Parse(rt_tel.Text);
            String sexe = cb_sexe.Text;


            string[] row = { "" +compteur, nom, prenom, email, tel.ToString(), sexe };
            
           
            listView1.Items.Add(new ListViewItem(row));
            compteur++;

            MessageBox.Show("Client ajouté avec succès !");
            ClearFields();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem item = listView1.SelectedItems[0];

                rt_nom.Text = item.SubItems[1].Text;
                rt_prenom.Text = item.SubItems[2].Text;
                rt_email.Text = item.SubItems[3].Text;
                rt_tel.Text = item.SubItems[4].Text;
                cb_sexe.Text = item.SubItems[5].Text;

                btn_modif_cl.Enabled = true;
                btn_supp_cl.Enabled = true;
            }
            else
            {

                btn_modif_cl.Enabled = false;
                btn_supp_cl.Enabled = false;
            }
            //ClearFields();
        }

        private void btn_modif_cl_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem item = listView1.SelectedItems[0];


                item.SubItems[1].Text = rt_nom.Text ;
                item.SubItems[2].Text = rt_prenom.Text;
                item.SubItems[3].Text = rt_email.Text;
                item.SubItems[4].Text = rt_tel.Text;
                item.SubItems[5].Text = cb_sexe.Text;


                MessageBox.Show("Client modifié avec succès !");
                btn_modif_cl.Enabled=true;
                btn_supp_cl.Enabled=true;
                
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner le client à modifier.");
                btn_modif_cl.Enabled = false;
                btn_supp_cl.Enabled = false;
                
            }
            ClearFields();
            
        }

        private void btn_supp_cl_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce client ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    listView1.Items.Remove(listView1.SelectedItems[0]);
                    MessageBox.Show("Client supprimé avec succès!");
                }
                btn_modif_cl.Enabled = true;
                btn_supp_cl.Enabled = true;
            }
            else
                {
                    MessageBox.Show("Veuillez sélectionner le client à supprimer.");
                    btn_modif_cl.Enabled = false;
                    btn_supp_cl.Enabled = false;
                }
           
            ClearFields();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rt_tel_TextChanged(object sender, EventArgs e)
        {

        }

        private void rt_tel_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Vérifie si le caractère n'est pas un chiffre et pas une touche de contrôle (ex: Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Empêche la saisie
                MessageBox.Show("Veuillez entrer uniquement des chiffres.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHamburger_Click(object sender, EventArgs e)
        {

        }
    }
}
