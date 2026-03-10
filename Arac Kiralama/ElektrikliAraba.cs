using System;
using System.Collections.Generic;
using System.Text;

namespace Arac_Kiralama
{
    class ElektrikliAraba : Araba, IElektrikliArac
    {
        public double BataryaKapasitesi { get; set; }
        public double MaksimumMenzil { get; set; }
        public ElektrikliAraba(string Marka, string Model, int Yil, string Plaka, double GunlukKiraBedeli, double bataryaKapasitesi, double maksimumMenzil)
            : base(Marka, Model, Yil, Plaka, GunlukKiraBedeli, 4, "otomatik")
        {
            this.BataryaKapasitesi = bataryaKapasitesi;
            this.MaksimumMenzil = maksimumMenzil;
        }

        public void bataryaDurumunuGoster()
        {
            Console.WriteLine($"Batarya: {BataryaKapasitesi} kWh  \nMax Menzil: {MaksimumMenzil} km");
        }
        public double sarjSuresiHesapla()
        {
            return BataryaKapasitesi / 10.0;
        }
        public override void AracBilgileriniGoster()
        {
            base.AracBilgileriniGoster();
            bataryaDurumunuGoster();
            Console.WriteLine($"Tahmini Şarj Süresi: {sarjSuresiHesapla()} saat");
        }

        public override string AracTipiGetir()
        {
            return "Elektrikli Araba\n";
        }
    }
}
