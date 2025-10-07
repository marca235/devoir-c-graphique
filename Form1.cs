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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_connect_Click(object sender, EventArgs e)
        {
            // Récupérer les valeurs des champs de texte
            string email = rt_email.Text;
            string password = tb_password.Text;

            //verification si les champs sont vides
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }else if (email == "saintilma2003@gmail.com" && password =="Rolph")


            {    MessageBox.Show("Connexion réussie!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Ouvrir le formulaire principal
                Form2 mainForm = new Form2();
                mainForm.Show();
                // Cacher le formulaire de connexion
                this.Hide(); 
            }
            else
            {
                MessageBox.Show("Email ou mot de passe incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }






            // Vérifier si les champs sont vides

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tb_password_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
