using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RadioButtonGruplari
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboBox1.Items.AddRange(new string[] { "1-1.5", "1.5-2", "2-2.5", "2.5-3", "3-3.5", "3.5-4" });
            comboBox1.SelectedIndex = 2;
        }

        private string SeciliRadio(GroupBox grup)
        {
            foreach (Control k in grup.Controls)
                if (k is RadioButton && ((RadioButton)k).Checked)
                    return k.Text;
            return "-";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "Bölüm: " + SeciliRadio(groupBox1) + "   Sınıf: " + SeciliRadio(groupBox2) +
                          "   Cinsiyet: " + SeciliRadio(groupBox3) + "   Not ortalaması: " + comboBox1.Text;
        }
    }
}
