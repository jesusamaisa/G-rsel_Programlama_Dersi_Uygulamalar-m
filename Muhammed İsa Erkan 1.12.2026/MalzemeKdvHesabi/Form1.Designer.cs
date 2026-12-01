namespace MalzemeKdvHesabi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.Txt_malzemeadi = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Txt_birimfiyati = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Txt_adet = new System.Windows.Forms.TextBox();
            this.checkBox_KDV = new System.Windows.Forms.CheckBox();
            this.checkBox_bayii = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.Txt_aratoplam = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.Txt_tutar = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.TabIndex = 0;
            this.label1.Text = "Malzeme Adı";
            // 
            // Txt_malzemeadi
            // 
            this.Txt_malzemeadi.Location = new System.Drawing.Point(120, 15);
            this.Txt_malzemeadi.Name = "Txt_malzemeadi";
            this.Txt_malzemeadi.Size = new System.Drawing.Size(240, 23);
            this.Txt_malzemeadi.TabIndex = 1;
            this.Txt_malzemeadi.Text = "Laptop";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 52);
            this.label2.Name = "label2";
            this.label2.TabIndex = 2;
            this.label2.Text = "Birim Fiyatı";
            // 
            // Txt_birimfiyati
            // 
            this.Txt_birimfiyati.Location = new System.Drawing.Point(120, 49);
            this.Txt_birimfiyati.Name = "Txt_birimfiyati";
            this.Txt_birimfiyati.Size = new System.Drawing.Size(240, 23);
            this.Txt_birimfiyati.TabIndex = 3;
            this.Txt_birimfiyati.Text = "1000";
            this.Txt_birimfiyati.TextChanged += new System.EventHandler(this.islem_yap);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 86);
            this.label3.Name = "label3";
            this.label3.TabIndex = 4;
            this.label3.Text = "Adet";
            // 
            // Txt_adet
            // 
            this.Txt_adet.Location = new System.Drawing.Point(120, 83);
            this.Txt_adet.Name = "Txt_adet";
            this.Txt_adet.Size = new System.Drawing.Size(240, 23);
            this.Txt_adet.TabIndex = 5;
            this.Txt_adet.Text = "3";
            this.Txt_adet.TextChanged += new System.EventHandler(this.islem_yap);
            // 
            // checkBox_KDV
            // 
            this.checkBox_KDV.AutoSize = true;
            this.checkBox_KDV.Location = new System.Drawing.Point(120, 118);
            this.checkBox_KDV.Name = "checkBox_KDV";
            this.checkBox_KDV.TabIndex = 6;
            this.checkBox_KDV.Text = "%18 KDV";
            this.checkBox_KDV.CheckedChanged += new System.EventHandler(this.ekle_indir);
            // 
            // checkBox_bayii
            // 
            this.checkBox_bayii.AutoSize = true;
            this.checkBox_bayii.Location = new System.Drawing.Point(220, 118);
            this.checkBox_bayii.Name = "checkBox_bayii";
            this.checkBox_bayii.TabIndex = 7;
            this.checkBox_bayii.Text = "%25 Bayii indirimi";
            this.checkBox_bayii.CheckedChanged += new System.EventHandler(this.ekle_indir);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 158);
            this.label4.Name = "label4";
            this.label4.TabIndex = 8;
            this.label4.Text = "Ara Toplam";
            // 
            // Txt_aratoplam
            // 
            this.Txt_aratoplam.Location = new System.Drawing.Point(120, 155);
            this.Txt_aratoplam.Name = "Txt_aratoplam";
            this.Txt_aratoplam.ReadOnly = true;
            this.Txt_aratoplam.Size = new System.Drawing.Size(240, 23);
            this.Txt_aratoplam.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 192);
            this.label5.Name = "label5";
            this.label5.TabIndex = 10;
            this.label5.Text = "Tutar";
            // 
            // Txt_tutar
            // 
            this.Txt_tutar.Location = new System.Drawing.Point(120, 189);
            this.Txt_tutar.Name = "Txt_tutar";
            this.Txt_tutar.ReadOnly = true;
            this.Txt_tutar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Txt_tutar.Size = new System.Drawing.Size(240, 23);
            this.Txt_tutar.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ClientSize = new System.Drawing.Size(380, 250);
            this.Controls.Add(this.Txt_tutar);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Txt_aratoplam);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.checkBox_bayii);
            this.Controls.Add(this.checkBox_KDV);
            this.Controls.Add(this.Txt_adet);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Txt_birimfiyati);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Txt_malzemeadi);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Muhammed İsa Erkan 221001019";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Txt_malzemeadi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Txt_birimfiyati;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Txt_adet;
        private System.Windows.Forms.CheckBox checkBox_KDV;
        private System.Windows.Forms.CheckBox checkBox_bayii;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox Txt_aratoplam;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox Txt_tutar;
    }
}
