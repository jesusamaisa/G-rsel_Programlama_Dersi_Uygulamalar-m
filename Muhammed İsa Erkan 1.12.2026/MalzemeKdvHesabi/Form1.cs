using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MalzemeKdvHesabi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double birim_fiyat, adet, tutar, ara_toplam;

        private void Form1_Load(object sender, EventArgs e)
        {
            Hesapla();
        }

        private void Hesapla()
        {
            if (!double.TryParse(Txt_birimfiyati.Text, out birim_fiyat) || !double.TryParse(Txt_adet.Text, out adet))
            {
                Txt_tutar.Text = "";
                return;
            }
            ara_toplam = birim_fiyat * adet;
            if ((checkBox_KDV.Checked == true) && (checkBox_bayii.Checked == true))
            {
                tutar = ara_toplam + ara_toplam * 0.18;
                tutar = tutar - tutar * 0.25;
            }
            else if ((checkBox_KDV.Checked == true) && (checkBox_bayii.Checked == false))
                tutar = ara_toplam + ara_toplam * 0.18;
            else if ((checkBox_KDV.Checked == false) && (checkBox_bayii.Checked == true))
                tutar = ara_toplam - ara_toplam * 0.25;
            else
                tutar = ara_toplam;
            Txt_aratoplam.Text = ara_toplam.ToString();
            Txt_tutar.Text = tutar.ToString();
        }

        private void islem_yap(object sender, EventArgs e)
        {
            Hesapla();
        }

        private void ekle_indir(object sender, EventArgs e)
        {
            Hesapla();
        }
    }
}
