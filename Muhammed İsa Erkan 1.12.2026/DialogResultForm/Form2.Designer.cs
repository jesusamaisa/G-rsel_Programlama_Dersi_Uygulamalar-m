namespace DialogResultForm
{
    partial class Form2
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Btn_evet = new System.Windows.Forms.Button();
            this.Btn_hayir = new System.Windows.Forms.Button();
            this.Btn_iptal = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(12, 15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.Size = new System.Drawing.Size(48, 48);
            this.pictureBox1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(70, 15);
            this.label1.Name = "label1";
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.Size = new System.Drawing.Size(270, 45);
            this.label1.TabIndex = 1;
            this.label1.Text = "Çıkmadan önce yapılanları kaydetmek istiyor musunuz?";
            // 
            // Btn_evet
            // 
            this.Btn_evet.Location = new System.Drawing.Point(70, 85);
            this.Btn_evet.Name = "Btn_evet";
            this.Btn_evet.DialogResult = System.Windows.Forms.DialogResult.Yes;
            this.Btn_evet.Size = new System.Drawing.Size(85, 32);
            this.Btn_evet.TabIndex = 2;
            this.Btn_evet.Text = "Evet";
            this.Btn_evet.UseVisualStyleBackColor = true;
            // 
            // Btn_hayir
            // 
            this.Btn_hayir.Location = new System.Drawing.Point(162, 85);
            this.Btn_hayir.Name = "Btn_hayir";
            this.Btn_hayir.DialogResult = System.Windows.Forms.DialogResult.No;
            this.Btn_hayir.Size = new System.Drawing.Size(85, 32);
            this.Btn_hayir.TabIndex = 3;
            this.Btn_hayir.Text = "Hayır";
            this.Btn_hayir.UseVisualStyleBackColor = true;
            // 
            // Btn_iptal
            // 
            this.Btn_iptal.Location = new System.Drawing.Point(254, 85);
            this.Btn_iptal.Name = "Btn_iptal";
            this.Btn_iptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Btn_iptal.Size = new System.Drawing.Size(85, 32);
            this.Btn_iptal.TabIndex = 4;
            this.Btn_iptal.Text = "İptal";
            this.Btn_iptal.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ClientSize = new System.Drawing.Size(360, 150);
            this.Controls.Add(this.Btn_iptal);
            this.Controls.Add(this.Btn_hayir);
            this.Controls.Add(this.Btn_evet);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form2";
            this.ControlBox = false;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.AcceptButton = this.Btn_evet;
            this.CancelButton = this.Btn_iptal;
            this.Text = "Kayıt";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Btn_evet;
        private System.Windows.Forms.Button Btn_hayir;
        private System.Windows.Forms.Button Btn_iptal;
    }
}
