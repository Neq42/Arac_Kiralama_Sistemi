namespace Arac_Kiralama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Arac> kiralikAraclar = new List<Arac>();

            Araba standartAraba = new Araba("Fiat", "Egea", 2023, "34 KAS 037", 1200, 4, "Manuel");

            ElektrikliAraba elektrikli = new ElektrikliAraba("Tesla", "Model Y", 2024, "34 TAM 37", 2500, 75, 500);

            Motosiklet motor = new Motosiklet("Honda", "CBR750", 2023, "34 ONU 37", 900, 755, true);

            kiralikAraclar.Add(standartAraba);
            kiralikAraclar.Add(elektrikli);
            kiralikAraclar.Add(motor);

            
            Console.WriteLine("ARAÇ KİRALAMA SİSTEMİ - 7 GÜNLÜK TEKLİF \n");

            int kiralamaSuresi = 7;

            foreach (Arac arac in kiralikAraclar)
            {
                Console.WriteLine($"ARAÇ TİPİ: {arac.AracTipiGetir()}");

                arac.AracBilgileriniGoster();

                double ucret = arac.KiraUcretiHesapla(kiralamaSuresi);

                Console.WriteLine($"{kiralamaSuresi} Günlük Toplam Kira Bedeli: {ucret:N2}\n");
               
            }

            Console.WriteLine("\nİşlem tamamlandı. Çıkmak için bir tuşa basın...");
        }


    }
}
