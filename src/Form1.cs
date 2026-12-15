namespace FlightBooking
{
    public partial class Form1 : Form
    {
        private const string VarsayilanDosya = "routes.txt";
        private List<Rota> rotalar = new List<Rota>();

        public Form1()
        {
            InitializeComponent();
            monthCalendar1.MinDate = DateTime.Today;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string? dosyaYolu = null;
            string varsayilan = Path.Combine(AppContext.BaseDirectory, VarsayilanDosya);

            if (File.Exists(varsayilan))
            {
                dosyaYolu = varsayilan;
            }
            else
            {
                using var openFileDialog = new OpenFileDialog
                {
                    Title = "Rota dosyasını seçin",
                    Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*"
                };
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                    dosyaYolu = openFileDialog.FileName;
            }

            if (dosyaYolu != null)
                rotalar = Rota.Oku(File.ReadAllLines(dosyaYolu));

            if (rotalar.Count == 0)
            {
                MessageBox.Show("Geçerli bir rota bulunamadı. Her satır \"Nereden,Nereye,Fiyat\" biçiminde olmalı.",
                                "Rota dosyası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            comboBox1.Items.Clear();
            foreach (string sehir in rotalar.Select(r => r.Nereden).Distinct())
                comboBox1.Items.Add(sehir);
        }

        // Kalkış şehri değişince yalnızca o şehirden uçulabilen varış noktalarını göster.
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            if (comboBox1.SelectedItem is not string nereden)
                return;

            foreach (Rota rota in rotalar.Where(r => r.Nereden == nereden))
                comboBox2.Items.Add(rota.Nereye);
            if (comboBox2.Items.Count == 1)
                comboBox2.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is not string nereden || comboBox2.SelectedItem is not string nereye)
            {
                MessageBox.Show("Lütfen Nereden ve Nereye kısımlarını doldurun.");
                return;
            }

            int yolcuSayisi = (int)numericUpDown1.Value;
            if (yolcuSayisi == 0)
            {
                MessageBox.Show("Lütfen yolcu sayısını seçiniz.");
                return;
            }

            Rota rota = rotalar.First(r => r.Nereden == nereden && r.Nereye == nereye);
            string tarih = monthCalendar1.SelectionStart.ToString("dd.MM.yyyy");

            var bilet = new Form2(yolcuSayisi, rota.Fiyat, tarih, nereden, nereye);
            bilet.Show();
        }
    }
}
