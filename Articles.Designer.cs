namespace Devoir
{
    partial class Articles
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Articles));
            this.panel1 = new System.Windows.Forms.Panel();
            this.rt_couleur = new System.Windows.Forms.RichTextBox();
            this.cb_categorie = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.rt_quantite = new System.Windows.Forms.RichTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.rt_prix = new System.Windows.Forms.RichTextBox();
            this.rt_nom = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.listView2 = new System.Windows.Forms.ListView();
            this.btn_ajouter1 = new System.Windows.Forms.Button();
            this.btn_modfier2 = new System.Windows.Forms.Button();
            this.btn_supprimer2 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.rt_couleur);
            this.panel1.Controls.Add(this.cb_categorie);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.rt_quantite);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.rt_prix);
            this.panel1.Controls.Add(this.rt_nom);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(56, 68);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(370, 508);
            this.panel1.TabIndex = 0;
            // 
            // rt_couleur
            // 
            this.rt_couleur.Location = new System.Drawing.Point(26, 315);
            this.rt_couleur.Name = "rt_couleur";
            this.rt_couleur.Size = new System.Drawing.Size(320, 49);
            this.rt_couleur.TabIndex = 10;
            this.rt_couleur.Text = "";
            // 
            // cb_categorie
            // 
            this.cb_categorie.FormattingEnabled = true;
            this.cb_categorie.Items.AddRange(new object[] {
            "Cosmetique",
            "Alimentaire",
            "Materiaux de construction"});
            this.cb_categorie.Location = new System.Drawing.Point(26, 412);
            this.cb_categorie.Name = "cb_categorie";
            this.cb_categorie.Size = new System.Drawing.Size(320, 28);
            this.cb_categorie.TabIndex = 2;
            this.cb_categorie.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(30, 289);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(172, 23);
            this.label7.TabIndex = 8;
            this.label7.Text = "Couleur de l\'article";
            // 
            // rt_quantite
            // 
            this.rt_quantite.Location = new System.Drawing.Point(26, 231);
            this.rt_quantite.Name = "rt_quantite";
            this.rt_quantite.Size = new System.Drawing.Size(312, 47);
            this.rt_quantite.TabIndex = 9;
            this.rt_quantite.Text = "";
            this.rt_quantite.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.rt_quantite_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(30, 205);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(180, 23);
            this.label6.TabIndex = 7;
            this.label6.Text = "Quantite de l\'article";
            // 
            // rt_prix
            // 
            this.rt_prix.Location = new System.Drawing.Point(26, 147);
            this.rt_prix.Name = "rt_prix";
            this.rt_prix.Size = new System.Drawing.Size(320, 45);
            this.rt_prix.TabIndex = 2;
            this.rt_prix.Text = "";
            this.rt_prix.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.rt_prix_KeyPress);
            // 
            // rt_nom
            // 
            this.rt_nom.Location = new System.Drawing.Point(26, 65);
            this.rt_nom.Name = "rt_nom";
            this.rt_nom.Size = new System.Drawing.Size(320, 43);
            this.rt_nom.TabIndex = 2;
            this.rt_nom.Text = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(30, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 23);
            this.label3.TabIndex = 3;
            this.label3.Text = "Prix de l\'article";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(30, 385);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(189, 23);
            this.label4.TabIndex = 2;
            this.label4.Text = "Categorie de l\'article";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(30, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nom de l\'article";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(77, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(297, 26);
            this.label1.TabIndex = 1;
            this.label1.Text = "Enregistrement d\'un article";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label5.Location = new System.Drawing.Point(731, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(193, 26);
            this.label5.TabIndex = 2;
            this.label5.Text = "Listes des articles";
            // 
            // listView2
            // 
            this.listView2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.listView2.HideSelection = false;
            this.listView2.Location = new System.Drawing.Point(497, 68);
            this.listView2.Name = "listView2";
            this.listView2.Size = new System.Drawing.Size(693, 508);
            this.listView2.TabIndex = 3;
            this.listView2.UseCompatibleStateImageBehavior = false;
            this.listView2.SelectedIndexChanged += new System.EventHandler(this.listView2_SelectedIndexChanged);
            // 
            // btn_ajouter1
            // 
            this.btn_ajouter1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btn_ajouter1.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ajouter1.ForeColor = System.Drawing.Color.Green;
            this.btn_ajouter1.Image = ((System.Drawing.Image)(resources.GetObject("btn_ajouter1.Image")));
            this.btn_ajouter1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_ajouter1.Location = new System.Drawing.Point(152, 600);
            this.btn_ajouter1.Name = "btn_ajouter1";
            this.btn_ajouter1.Size = new System.Drawing.Size(222, 50);
            this.btn_ajouter1.TabIndex = 4;
            this.btn_ajouter1.Text = "Ajouter";
            this.btn_ajouter1.UseVisualStyleBackColor = false;
            this.btn_ajouter1.Click += new System.EventHandler(this.btn_ajouter1_Click);
            // 
            // btn_modfier2
            // 
            this.btn_modfier2.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btn_modfier2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_modfier2.ForeColor = System.Drawing.Color.Orange;
            this.btn_modfier2.Image = ((System.Drawing.Image)(resources.GetObject("btn_modfier2.Image")));
            this.btn_modfier2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_modfier2.Location = new System.Drawing.Point(497, 600);
            this.btn_modfier2.Name = "btn_modfier2";
            this.btn_modfier2.Size = new System.Drawing.Size(246, 50);
            this.btn_modfier2.TabIndex = 5;
            this.btn_modfier2.Text = "Modifier";
            this.btn_modfier2.UseVisualStyleBackColor = false;
            this.btn_modfier2.Click += new System.EventHandler(this.btn_modfier2_Click);
            // 
            // btn_supprimer2
            // 
            this.btn_supprimer2.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btn_supprimer2.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_supprimer2.ForeColor = System.Drawing.Color.Red;
            this.btn_supprimer2.Image = ((System.Drawing.Image)(resources.GetObject("btn_supprimer2.Image")));
            this.btn_supprimer2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_supprimer2.Location = new System.Drawing.Point(952, 600);
            this.btn_supprimer2.Name = "btn_supprimer2";
            this.btn_supprimer2.Size = new System.Drawing.Size(238, 49);
            this.btn_supprimer2.TabIndex = 6;
            this.btn_supprimer2.Text = "Supprimer";
            this.btn_supprimer2.UseVisualStyleBackColor = false;
            this.btn_supprimer2.Click += new System.EventHandler(this.btn_supprimer2_Click);
            // 
            // Articles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btn_supprimer2);
            this.Controls.Add(this.btn_modfier2);
            this.Controls.Add(this.btn_ajouter1);
            this.Controls.Add(this.listView2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "Articles";
            this.Size = new System.Drawing.Size(1499, 709);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RichTextBox rt_prix;
        private System.Windows.Forms.RichTextBox rt_nom;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cb_categorie;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ListView listView2;
        private System.Windows.Forms.Button btn_ajouter1;
        private System.Windows.Forms.Button btn_modfier2;
        private System.Windows.Forms.Button btn_supprimer2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RichTextBox rt_quantite;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RichTextBox rt_couleur;
    }
}
