namespace Devoir
{
    partial class Commandes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Commandes));
            this.panel1 = new System.Windows.Forms.Panel();
            this.cb_paiment = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.rt_px = new System.Windows.Forms.RichTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.rt_quant = new System.Windows.Forms.RichTextBox();
            this.rt_produit = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_comander = new System.Windows.Forms.Button();
            this.listView3 = new System.Windows.Forms.ListView();
            this.label6 = new System.Windows.Forms.Label();
            this.btn3_modifier = new System.Windows.Forms.Button();
            this.btn3_supprimer = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cb_paiment);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.rt_px);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.rt_quant);
            this.panel1.Controls.Add(this.rt_produit);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(64, 95);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(390, 452);
            this.panel1.TabIndex = 0;
            // 
            // cb_paiment
            // 
            this.cb_paiment.FormattingEnabled = true;
            this.cb_paiment.Items.AddRange(new object[] {
            "MonCash",
            "Natcash",
            "Zelle",
            "Cash App"});
            this.cb_paiment.Location = new System.Drawing.Point(43, 322);
            this.cb_paiment.Name = "cb_paiment";
            this.cb_paiment.Size = new System.Drawing.Size(290, 28);
            this.cb_paiment.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(39, 299);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(132, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Mode de paiment";
            // 
            // rt_px
            // 
            this.rt_px.Location = new System.Drawing.Point(43, 229);
            this.rt_px.Name = "rt_px";
            this.rt_px.Size = new System.Drawing.Size(290, 41);
            this.rt_px.TabIndex = 2;
            this.rt_px.Text = "";
            this.rt_px.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.rt_px_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(39, 206);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 20);
            this.label4.TabIndex = 2;
            this.label4.Text = "Prix";
            // 
            // rt_quant
            // 
            this.rt_quant.Location = new System.Drawing.Point(43, 149);
            this.rt_quant.Name = "rt_quant";
            this.rt_quant.Size = new System.Drawing.Size(290, 40);
            this.rt_quant.TabIndex = 2;
            this.rt_quant.Text = "";
            this.rt_quant.TextChanged += new System.EventHandler(this.rt_quant_TextChanged);
            this.rt_quant.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.rt_quant_KeyPress);
            // 
            // rt_produit
            // 
            this.rt_produit.Location = new System.Drawing.Point(43, 70);
            this.rt_produit.Name = "rt_produit";
            this.rt_produit.Size = new System.Drawing.Size(290, 42);
            this.rt_produit.TabIndex = 2;
            this.rt_produit.Text = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(39, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Quantite";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(39, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Produit";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(81, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(340, 26);
            this.label1.TabIndex = 1;
            this.label1.Text = "Enregistrement d\'un commande";
            // 
            // btn_comander
            // 
            this.btn_comander.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_comander.ForeColor = System.Drawing.Color.Green;
            this.btn_comander.Image = ((System.Drawing.Image)(resources.GetObject("btn_comander.Image")));
            this.btn_comander.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_comander.Location = new System.Drawing.Point(107, 567);
            this.btn_comander.Name = "btn_comander";
            this.btn_comander.Size = new System.Drawing.Size(244, 51);
            this.btn_comander.TabIndex = 2;
            this.btn_comander.Text = "Commander";
            this.btn_comander.UseVisualStyleBackColor = true;
            this.btn_comander.Click += new System.EventHandler(this.btn_comander_Click);
            // 
            // listView3
            // 
            this.listView3.HideSelection = false;
            this.listView3.Location = new System.Drawing.Point(577, 95);
            this.listView3.Name = "listView3";
            this.listView3.Size = new System.Drawing.Size(725, 452);
            this.listView3.TabIndex = 3;
            this.listView3.UseCompatibleStateImageBehavior = false;
            this.listView3.SelectedIndexChanged += new System.EventHandler(this.listView3_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label6.Location = new System.Drawing.Point(819, 56);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(227, 26);
            this.label6.TabIndex = 4;
            this.label6.Text = "Liste des commandes";
            // 
            // btn3_modifier
            // 
            this.btn3_modifier.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn3_modifier.ForeColor = System.Drawing.Color.Orange;
            this.btn3_modifier.Image = ((System.Drawing.Image)(resources.GetObject("btn3_modifier.Image")));
            this.btn3_modifier.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn3_modifier.Location = new System.Drawing.Point(577, 567);
            this.btn3_modifier.Name = "btn3_modifier";
            this.btn3_modifier.Size = new System.Drawing.Size(259, 51);
            this.btn3_modifier.TabIndex = 5;
            this.btn3_modifier.Text = "Modifier";
            this.btn3_modifier.UseVisualStyleBackColor = true;
            this.btn3_modifier.Click += new System.EventHandler(this.btn3_modifier_Click);
            // 
            // btn3_supprimer
            // 
            this.btn3_supprimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn3_supprimer.ForeColor = System.Drawing.Color.Red;
            this.btn3_supprimer.Image = ((System.Drawing.Image)(resources.GetObject("btn3_supprimer.Image")));
            this.btn3_supprimer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn3_supprimer.Location = new System.Drawing.Point(1070, 567);
            this.btn3_supprimer.Name = "btn3_supprimer";
            this.btn3_supprimer.Size = new System.Drawing.Size(232, 51);
            this.btn3_supprimer.TabIndex = 6;
            this.btn3_supprimer.Text = "Supprimer";
            this.btn3_supprimer.UseVisualStyleBackColor = true;
            this.btn3_supprimer.Click += new System.EventHandler(this.btn3_supprimer_Click);
            // 
            // Commandes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btn3_supprimer);
            this.Controls.Add(this.btn3_modifier);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.listView3);
            this.Controls.Add(this.btn_comander);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "Commandes";
            this.Size = new System.Drawing.Size(1478, 813);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RichTextBox rt_px;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RichTextBox rt_quant;
        private System.Windows.Forms.RichTextBox rt_produit;
        private System.Windows.Forms.ComboBox cb_paiment;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btn_comander;
        private System.Windows.Forms.ListView listView3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btn3_modifier;
        private System.Windows.Forms.Button btn3_supprimer;
    }
}
