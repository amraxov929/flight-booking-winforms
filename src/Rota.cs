namespace FlightBooking
{
    /// <summary>Bir uçuş rotası: kalkış, varış ve kişi başı bilet fiyatı.</summary>
    public record Rota(string Nereden, string Nereye, int Fiyat)
    {
        /// <summary>
        /// "Nereden,Nereye,Fiyat" biçimindeki satırları okur.
        /// Boş, eksik alanlı veya fiyatı geçersiz satırlar atlanır.
        /// </summary>
        public static List<Rota> Oku(IEnumerable<string> satirlar)
        {
            var rotalar = new List<Rota>();
            foreach (string satir in satirlar)
            {
                string[] parcalar = satir.Split(',');
                if (parcalar.Length < 3)
                    continue;

                string nereden = parcalar[0].Trim();
                string nereye = parcalar[1].Trim();
                if (nereden.Length == 0 || nereye.Length == 0)
                    continue;
                if (!int.TryParse(parcalar[2].Trim(), out int fiyat) || fiyat <= 0)
                    continue;

                rotalar.Add(new Rota(nereden, nereye, fiyat));
            }
            return rotalar;
        }
    }
}
