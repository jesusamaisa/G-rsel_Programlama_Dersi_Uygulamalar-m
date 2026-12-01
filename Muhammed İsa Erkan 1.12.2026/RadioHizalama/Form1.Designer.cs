namespace RadioHizalama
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.radioButton_sola = new System.Windows.Forms.RadioButton();
            this.radioButton_ortaya = new System.Windows.Forms.RadioButton();
            this.radioButton_saga = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(12, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(300, 23);
            this.textBox1.TabIndex = 0;
            this.textBox1.Text = "Muhammed İsa Erkan 221001019";
            // 
            // radioButton_sola
            // 
            this.radioButton_sola.AutoSize = true;
            this.radioButton_sola.Location = new System.Drawing.Point(12, 50);
            this.radioButton_sola.Name = "radioButton_sola";
            this.radioButton_sola.Checked = true;
            this.radioButton_sola.TabIndex = 1;
            this.radioButton_sola.Text = "Sola";
            this.radioButton_sola.CheckedChanged += new System.EventHandler(this.radioButton_sola_CheckedChanged);
            // 
            // radioButton_ortaya
            // 
            this.radioButton_ortaya.AutoSize = true;
            this.radioButton_ortaya.Location = new System.Drawing.Point(12, 80);
            this.radioButton_ortaya.Name = "radioButton_ortaya";
            this.radioButton_ortaya.TabIndex = 2;
            this.radioButton_ortaya.Text = "Ortaya";
            this.radioButton_ortaya.CheckedChanged += new System.EventHandler(this.radioButton_ortaya_CheckedChanged);
            // 
            // radioButton_saga
            // 
            this.radioButton_saga.AutoSize = true;
            this.radioButton_saga.Location = new System.Drawing.Point(12, 110);
            this.radioButton_saga.Name = "radioButton_saga";
            this.radioButton_saga.TabIndex = 3;
            this.radioButton_saga.Text = "Sağa";
            this.radioButton_saga.CheckedChanged += new System.EventHandler(this.radioButton_saga_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ClientSize = new System.Drawing.Size(330, 150);
            this.Controls.Add(this.radioButton_saga);
            this.Controls.Add(this.radioButton_ortaya);
            this.Controls.Add(this.radioButton_sola);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "Muhammed İsa Erkan 221001019";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.RadioButton radioButton_sola;
        private System.Windows.Forms.RadioButton radioButton_ortaya;
        private System.Windows.Forms.RadioButton radioButton_saga;
    }
}
