using System;
using System.Collections.Generic;
using System.Text;

namespace Arac_Kiralama
{
    class Motosiklet : Arac
    {
        public double motorHacmi { get; set; }
        public bool yanCantaVarMi { get; set; }

        public Motosiklet(string Marka, string Model, int Yil, string Plaka, double GunlukKiraBedeli, double MotorHacmi, bool _yanCantaVarMi)
            : base(Marka, Model, Yil, Plaka, GunlukKiraBedeli)
        {
            this.motorHacmi = MotorHacmi;
            this.yanCantaVarMi = _yanCantaVarMi;
        }
        public override void AracBilgileriniGoster()
        {
            GenelBilgi();
            string cantaDurumu = yanCantaVarMi ? "Var" : "Yok";
            Console.WriteLine($"Motor Hacmi: {motorHacmi}cc  \nYan Çanta: {cantaDurumu}");
        }

        public override string AracTipiGetir()
        {
            return "Motosiklet";
        }

        public override double KiraUcretiHesapla(int GunSayisi)
        {
            double toplam = GunlukKiraBedeli * GunSayisi;
            if (yanCantaVarMi)
            {
                toplam += (50 * GunSayisi);
            }
            return toplam;
        }
    }
}
