using System;
using System.Collections.Generic;
using System.Text;

namespace Arac_Kiralama
{
    class Araba : Arac
    {
        public int KapiSayisi { get; set; }
        public string VitesTipi { get; set; }
        public Araba(string Marka, string Model, int Yil, string Plaka, double GunlukKiraBedeli, int kapiSayisi, string vitesTipi)
          : base(Marka, Model, Yil, Plaka, GunlukKiraBedeli)
        {
            KapiSayisi = kapiSayisi;
            VitesTipi = vitesTipi;
        }
        public override double KiraUcretiHesapla(int GunSayisi)
        {
            return GunlukKiraBedeli * (GunSayisi * 1.10);
        }

        public override void AracBilgileriniGoster()
        {
            GenelBilgi();
            Console.WriteLine($"Aracın Vites tipi:{VitesTipi} \nAracın Kapı Sayısı:{KapiSayisi}");
        }

        public override string AracTipiGetir()
        {
            return "Sedan Araba\n";
        }



    }
}
