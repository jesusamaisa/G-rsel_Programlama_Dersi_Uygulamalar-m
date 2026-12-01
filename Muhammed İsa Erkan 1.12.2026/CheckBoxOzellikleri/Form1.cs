using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CheckBoxOzellikleri
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dugme_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            cb.BackColor = cb.Checked ? Color.LightGreen : SystemColors.Control;
        }

        private void checkBox3_CheckStateChanged(object sender, EventArgs e)
        {
            label1.Text = "CheckState: " + checkBox3.CheckState.ToString() + "   Checked: " + checkBox3.Checked;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            checkBox4.Checked = !checkBox4.Checked;
        }
    }
}
