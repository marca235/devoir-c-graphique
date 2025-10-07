namespace Devoir
{
    partial class Clients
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Clients));
            this.panel1 = new System.Windows.Forms.Panel();
            this.cb_sexe = new System.Windows.Forms.ComboBox();
            this.rt_tel = new System.Windows.Forms.RichTextBox();
            this.rt_prenom = new System.Windows.Forms.RichTextBox();
            this.rt_email = new System.Windows.Forms.RichTextBox();
            this.rt_nom = new System.Windows.Forms.RichTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_ajout_cl = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.listView1 = new System.Windows.Forms.ListView();
            this.btn_modif_cl = new System.Windows.Forms.Button();
            this.btn_supp_cl = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cb_sexe);
            this.panel1.Controls.Add(this.rt_tel);
            this.panel1.Controls.Add(this.rt_prenom);
            this.panel1.Controls.Add(this.rt_email);
            this.panel1.Controls.Add(this.rt_nom);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(40, 92);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(385, 434);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // cb_sexe
            // 
            this.cb_sexe.FormattingEnabled = true;
            this.cb_sexe.Items.AddRange(new object[] {
            "Masculin",
            "Feminin"});
            this.cb_sexe.Location = new System.Drawing.Point(45, 374);
            this.cb_sexe.Name = "cb_sexe";
            this.cb_sexe.Size = new System.Drawing.Size(307, 28);
            this.cb_sexe.TabIndex = 3;
            // 
            // rt_tel
            // 
            this.rt_tel.Location = new System.Drawing.Point(45, 296);
            this.rt_tel.MaxLength = 8;
            this.rt_tel.Name = "rt_tel";
            this.rt_tel.Size = new System.Drawing.Size(307, 36);
            this.rt_tel.TabIndex = 4;
            this.rt_tel.Text = "";
            this.rt_tel.TextChanged += new System.EventHandler(this.rt_tel_TextChanged);
            this.rt_tel.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.rt_tel_KeyPress);
            // 
            // rt_prenom
            // 
            this.rt_prenom.Location = new System.Drawing.Point(45, 126);
            this.rt_prenom.Name = "rt_prenom";
            this.rt_prenom.Size = new System.Drawing.Size(307, 39);
            this.rt_prenom.TabIndex = 6;
            this.rt_prenom.Text = "";
            // 
            // rt_email
            // 
            this.rt_email.Location = new System.Drawing.Point(46, 212);
            this.rt_email.Name = "rt_email";
            this.rt_email.Size = new System.Drawing.Size(307, 39);
            this.rt_email.TabIndex = 3;
            this.rt_email.Text = "";
            // 
            // rt_nom
            // 
            this.rt_nom.Location = new System.Drawing.Point(45, 46);
            this.rt_nom.Name = "rt_nom";
            this.rt_nom.Size = new System.Drawing.Size(307, 34);
            this.rt_nom.TabIndex = 5;
            this.rt_nom.Text = "";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(44, 346);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 25);
            this.label6.TabIndex = 3;
            this.label6.Text = "Sexe";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(41, 268);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(115, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "Telephone";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(41, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 25);
            this.label3.TabIndex = 1;
            this.label3.Text = "Prenom";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(41, 184);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Email";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(47, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Nom";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(95, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(287, 26);
            this.label1.TabIndex = 1;
            this.label1.Text = "Enregistrement d\'un client";
            // 
            // btn_ajout_cl
            // 
            this.btn_ajout_cl.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_ajout_cl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ajout_cl.ForeColor = System.Drawing.Color.Green;
            this.btn_ajout_cl.Image = ((System.Drawing.Image)(resources.GetObject("btn_ajout_cl.Image")));
            this.btn_ajout_cl.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_ajout_cl.Location = new System.Drawing.Point(100, 554);
            this.btn_ajout_cl.Name = "btn_ajout_cl";
            this.btn_ajout_cl.Size = new System.Drawing.Size(239, 58);
            this.btn_ajout_cl.TabIndex = 2;
            this.btn_ajout_cl.Text = "Ajouter";
            this.btn_ajout_cl.UseVisualStyleBackColor = false;
            this.btn_ajout_cl.Click += new System.EventHandler(this.btn_ajout_cl_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label7.Location = new System.Drawing.Point(805, 46);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(180, 26);
            this.label7.TabIndex = 3;
            this.label7.Text = "Liste des Clients";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // listView1
            // 
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(551, 92);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(696, 434);
            this.listView1.TabIndex = 4;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // btn_modif_cl
            // 
            this.btn_modif_cl.BackColor = System.Drawing.Color.Silver;
            this.btn_modif_cl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_modif_cl.ForeColor = System.Drawing.Color.Yellow;
            this.btn_modif_cl.Image = ((System.Drawing.Image)(resources.GetObject("btn_modif_cl.Image")));
            this.btn_modif_cl.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_modif_cl.Location = new System.Drawing.Point(551, 554);
            this.btn_modif_cl.Name = "btn_modif_cl";
            this.btn_modif_cl.Size = new System.Drawing.Size(292, 58);
            this.btn_modif_cl.TabIndex = 5;
            this.btn_modif_cl.Text = "Modifier";
            this.btn_modif_cl.UseVisualStyleBackColor = false;
            this.btn_modif_cl.Click += new System.EventHandler(this.btn_modif_cl_Click);
            // 
            // btn_supp_cl
            // 
            this.btn_supp_cl.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_supp_cl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_supp_cl.ForeColor = System.Drawing.Color.Red;
            this.btn_supp_cl.Image = ((System.Drawing.Image)(resources.GetObject("btn_supp_cl.Image")));
            this.btn_supp_cl.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_supp_cl.Location = new System.Drawing.Point(983, 554);
            this.btn_supp_cl.Name = "btn_supp_cl";
            this.btn_supp_cl.Size = new System.Drawing.Size(264, 58);
            this.btn_supp_cl.TabIndex = 6;
            this.btn_supp_cl.Text = "Supprimer";
            this.btn_supp_cl.UseVisualStyleBackColor = false;
            this.btn_supp_cl.Click += new System.EventHandler(this.btn_supp_cl_Click);
            // 
            // Clients
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btn_supp_cl);
            this.Controls.Add(this.btn_modif_cl);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btn_ajout_cl);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "Clients";
            this.Size = new System.Drawing.Size(1501, 783);
            this.Load += new System.EventHandler(this.Clients_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RichTextBox rt_tel;
        private System.Windows.Forms.RichTextBox rt_prenom;
        private System.Windows.Forms.RichTextBox rt_email;
        private System.Windows.Forms.RichTextBox rt_nom;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_ajout_cl;
        private System.Windows.Forms.ComboBox cb_sexe;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Button btn_modif_cl;
        private System.Windows.Forms.Button btn_supp_cl;
    }
}
