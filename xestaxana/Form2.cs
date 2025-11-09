using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xestaxana
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        Random rnd = new Random();
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnAxtar_Click(object sender, EventArgs e)
        {
            var xeste = Form1.xesteListesi.FirstOrDefault(x =>
               x.AdSoyad == txtAdSoyad.Text && x.Telefon == txtTelefon.Text);

           
                if (xeste != null)
                {
                    lblStatus.ForeColor = System.Drawing.Color.Blue;
                    lblStatus.Text = "Xeste Tapildi! Rezerv vaxti hazirlanir...";
                    MessageBox.Show("Xeste Tapildi!", "Melumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblTarix.Text = xeste.QeydTarix;

                    int gunSay = rnd.Next(1, 11);
                    int saat = rnd.Next(9, 18);
                    DateTime rezervTarix = DateTime.Now.AddDays(gunSay).Date.AddHours(saat);
                    lblRezerv.Text = rezervTarix.ToString("dd.MM.yyyy HH:mm");

                    MessageBox.Show("Xesteye uygunu gorus vaxti teyin olundu :\n" + lblRezerv.Text,
                        "Rezerv Vaxti", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    lblStatus.Text = "Xəstə tapılmadı!";
                    MessageBox.Show("Bu melumatlara uygun xeste tapilmadi!", "Xeta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
   

        private void btnYaddaSaxla_Click(object sender, EventArgs e)
        {
            if (lblRezerv.Text == "")
            {
                MessageBox.Show("Zehmet olmasa evvel xesteni axtarin!", "Xeta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lblStatus.ForeColor = System.Drawing.Color.Green;
            lblStatus.Text = "Gorus " + lblRezerv.Text + " tarixinde teyin olundu.";
            MessageBox.Show("Gorus " + lblRezerv.Text + " tarixinde ugurla yadda saxlanildi!",
                "Melumat", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form1 frm1 = new Form1();
            frm1.Show();
            this.Hide();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            Form1 frm1 = new Form1();
            frm1.Show();
            this.Hide();
            MessageBox.Show("Qeydiyyat sehifesine geri donuldu.", "Melumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            lblTarix.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            lblRezerv.Text = "";
        }
    }
}
