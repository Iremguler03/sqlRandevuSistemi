using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace randevuSistemi
{
    public partial class Musteri : Form
    {
        private int key;

        public Musteri()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void Musteri_Load(object sender, EventArgs e)
        {
            /* Musteriler ms=new Musteriler();
              string query = "select *from Musteriler";
              DataSet ds=ms.showMusteri(query);
              MusteriDGV.DataSource=ds.Tables[0];
             */ //bu kısımda eklelen musterileri gosteriyor
        }

        public void button1_Click(object sender, EventArgs e)
        {
            string query = "insert into Musteriler values('" + MAdTextBox.Text + "','" + MSoyadTextBox.Text + "','" + MCinsiyetComboBox.Text + "','" + MTelefonNumarasiTextBox.Text + "','" + MMailTextBox.Text + "')";
            Musteriler Ms = new Musteriler();
            try
            {
                Ms.musteriEkle(query);
                MessageBox.Show("Musteri basariyla eklendi");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        

        private void button3_Click(object sender, EventArgs e)
        {
            Musteriler ms = new Musteriler();
            if (string.IsNullOrEmpty(MAdTextBox.Text) || string.IsNullOrEmpty(MSoyadTextBox.Text))
            {
                MessageBox.Show("Lütfen silinecek müşteriyi seçiniz.");
            }
            else
            {
                try
                {
                    string query = "DELETE FROM Musteriler WHERE musteri_adı='" + MAdTextBox.Text + "' AND musteri_soyadi='" + MSoyadTextBox.Text + "'";
                    ms.MusteriSil(query);
                    MessageBox.Show("Müşteri silindi");

                    MAdTextBox.Clear();
                    MSoyadTextBox.Clear();
                    MCinsiyetComboBox.SelectedIndex = -1;
                    MTelefonNumarasiTextBox.Clear();
                    MMailTextBox.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            Musteriler ms = new Musteriler();
            if (string.IsNullOrEmpty(MAdTextBox.Text) || string.IsNullOrEmpty(MSoyadTextBox.Text))
            {
                MessageBox.Show("Lütfen silinecek müşteriyi seçiniz.");
            }
            else
            {
                try
                {
                    string query = "UPDATE  Musteriler set musteri_adı='" + MAdTextBox.Text + "'musteri_soyadi='"+MSoyadTextBox+"', where musteri_id=" + key+"";
                    ms.MusteriSil(query);
                    MessageBox.Show("Müşteri silindi");

                    MAdTextBox.Clear();
                    MSoyadTextBox.Clear();
                    MCinsiyetComboBox.SelectedIndex = -1;
                    MTelefonNumarasiTextBox.Clear();
                    MMailTextBox.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
