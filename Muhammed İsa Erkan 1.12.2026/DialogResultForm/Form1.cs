using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace DialogResultForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form2 kayit_formu = new Form2();
            DialogResult c;
            kayit_formu.Text = "Kayıt ekranı";
            c = kayit_formu.ShowDialog();
            if (c == DialogResult.Yes)
            {
                System.IO.TextWriter dosya = System.IO.File.CreateText("kayit.dat");
                dosya.Write(textBox1.Text);
                dosya.Close();
            }
            else if (c == DialogResult.No)
            {
            }
            else if (c == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }
    }
}
