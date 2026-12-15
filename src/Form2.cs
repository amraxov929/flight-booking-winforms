namespace FlightBooking
{
    public partial class Form2 : Form
    {
        private static readonly string[] Koltuklar = { "1A", "1B", "2A", "2B", "3A", "3B" };

        private readonly int yolcuSayisi;
        private readonly int biletFiyati;
        private readonly string tarih;
        private readonly string nereden;
        private readonly string nereye;

        public Form2(int yolcuSayisi, int biletFiyati, string tarih, string nereden, string nereye)
        {
            InitializeComponent();
            this.yolcuSayisi = yolcuSayisi;
            this.biletFiyati = biletFiyati;
            this.tarih = tarih;
            this.nereden = nereden;
            this.nereye = nereye;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            bool ikiYolcu = yolcuSayisi >= 2;
            comboBox2.Visible = ikiYolcu;
            label2.Visible = ikiYolcu;

            comboBox1.Items.AddRange(Koltuklar);
            comboBox2.Items.AddRange(Koltuklar);

            radioButton2.Checked = true;
            FiyatiGuncelle();
        }

        private void FiyatiGuncelle()
        {
            int toplam = FiyatHesaplayici.Hesapla(yolcuSayisi, biletFiyati, radioButton1.Checked,
                                                  checkBox2.Checked, checkBox3.Checked,
                                                  checkBox4.Checked, checkBox5.Checked);
            textBox1.Text = toplam.ToString();
        }

        // Koltuk seçimi açılıp kapanınca koltuk listelerini etkinleştir veya temizle.
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool secim = checkBox1.Checked;
            comboBox1.Enabled = secim;
            comboBox2.Enabled = secim && yolcuSayisi >= 2;
            if (!secim)
            {
                comboBox1.SelectedIndex = -1;
                comboBox2.SelectedIndex = -1;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e) => FiyatiGuncelle();
        private void checkBox3_CheckedChanged(object sender, EventArgs e) => FiyatiGuncelle();
        private void checkBox4_CheckedChanged(object sender, EventArgs e) => FiyatiGuncelle();
        private void checkBox5_CheckedChanged(object sender, EventArgs e) => FiyatiGuncelle();
        private void radioButton1_CheckedChanged(object sender, EventArgs e) => FiyatiGuncelle();

        private void button1_Click_1(object sender, EventArgs e)
        {
            var koltuklar = new List<string>();
            if (checkBox1.Checked)
            {
                if (comboBox1.SelectedItem is not string koltuk1 ||
                    (yolcuSayisi >= 2 && comboBox2.SelectedItem is not string))
                {
                    MessageBox.Show("Lütfen her yolcu için bir koltuk seçin.");
                    return;
                }
                koltuklar.Add(koltuk1);
                if (yolcuSayisi >= 2)
                {
                    string koltuk2 = (string)comboBox2.SelectedItem!;
                    if (koltuk2 == koltuk1)
                    {
                        MessageBox.Show("İki yolcu aynı koltuğu seçemez.");
                        return;
                    }
                    koltuklar.Add(koltuk2);
                }
            }

            string sinif = radioButton1.Checked ? radioButton1.Text : radioButton2.Text;

            var eklemeler = new List<string>();
            if (checkBox1.Checked) eklemeler.Add(checkBox1.Text);
            if (checkBox2.Checked) eklemeler.Add($"{checkBox2.Text} (+{FiyatHesaplayici.EkstraBagaj})");
            if (checkBox3.Checked) eklemeler.Add($"{checkBox3.Text} (+{FiyatHesaplayici.Yemek})");
            if (checkBox4.Checked) eklemeler.Add($"{checkBox4.Text} (+{FiyatHesaplayici.EsnekDegisim})");
            if (checkBox5.Checked) eklemeler.Add($"{checkBox5.Text} (+{FiyatHesaplayici.EsnekIptal})");

            string metin =
                $"Yolculuk: {nereden} - {nereye}\n" +
                $"Tarih: {tarih}\n" +
                $"Yolcu sayısı: {yolcuSayisi}\n" +
                $"Koltuk: {(koltuklar.Count > 0 ? string.Join(", ", koltuklar) : "Otomatik atanacak")}\n" +
                $"Bilet sınıfı: {sinif}\n" +
                $"Eklemeler: {(eklemeler.Count > 0 ? "\n- " + string.Join("\n- ", eklemeler) : "Yok")}\n" +
                $"Toplam fiyat: {textBox1.Text} TL";

            MessageBox.Show(metin, "Bilet özeti");
        }
    }
}
