namespace FlightBooking
{
    /// <summary>
    /// Bilet toplamını her seferinde seçimlerden baştan hesaplar.
    /// Sınıf çarpanı yalnızca bilet ücretine uygulanır, ekstralar sabit ücrettir.
    /// </summary>
    public static class FiyatHesaplayici
    {
        public const int EkstraBagaj = 800;
        public const int Yemek = 500;
        public const int EsnekDegisim = 1000;
        public const int EsnekIptal = 1000;
        public const int BusinessCarpani = 2;

        public static int Hesapla(int yolcuSayisi, int biletFiyati, bool business,
                                  bool bagaj, bool yemek, bool esnekDegisim, bool esnekIptal)
        {
            int toplam = yolcuSayisi * biletFiyati;
            if (business)
                toplam *= BusinessCarpani;
            if (bagaj)
                toplam += EkstraBagaj;
            if (yemek)
                toplam += Yemek;
            if (esnekDegisim)
                toplam += EsnekDegisim;
            if (esnekIptal)
                toplam += EsnekIptal;
            return toplam;
        }
    }
}
