namespace xestaxana
{
    public partial class Form1 : Form
    {

        public static List<Xeste> xesteListesi = new List<Xeste>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 4;
            dataGridView1.Columns[0].Name = "Ad Soyad";
            dataGridView1.Columns[1].Name = "Yas";
            dataGridView1.Columns[2].Name = "Telefon";
            dataGridView1.Columns[3].Name = "Qeydiyyat Tarixi";
        }

        public class Xeste
        {
            public string AdSoyad { get; set; }
            public string Yas { get; set; }
            public string Telefon { get; set; }
            public string QeydTarix { get; set; }
        }
        public static string qeydAdSoyad = "";
        public static string qeydTelefon = "";
        public static string qeydTarix = "";
        private void label1_Click(object sender, EventArgs e)
        {


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            if (txtAdSoyad.Text == "" || txtTelefon.Text == "" || txtYas.Text == "")
            {
                MessageBox.Show("Zehmet olmasa butun xanalari doldurun!", "Xeta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Xeste yeni = new Xeste()
            {
                AdSoyad = txtAdSoyad.Text,
                Yas = txtYas.Text,
                Telefon = txtTelefon.Text,
                QeydTarix = DateTime.Now.ToString("dd.MM.yyyy HH:mm")
            };

            xesteListesi.Add(yeni);
            dataGridView1.Rows.Add(yeni.AdSoyad, yeni.Yas, yeni.Telefon, yeni.QeydTarix);
            lblStatus.Text = "Xeste qeydiyyata alindi!";
            MessageBox.Show("Xeste ugurla qeydiyyata alindi!", "Melumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtYas.Clear();
        }

        private void btnGorus_Click(object sender, EventArgs e)
        {
            Form2 frm2 = new Form2();
            frm2.Show();
            this.Hide();
            MessageBox.Show("Gorus sehifesine kecid edildi .", "Melumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

