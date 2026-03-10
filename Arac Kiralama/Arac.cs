using System;
using System.Collections.Generic;
using System.Text;

namespace Arac_Kiralama
{

    abstract class Arac
    {
        public string Marka { get; set; }
        public string Model { get; set; }
        public int Yil { get; set; }
        public string Plaka { get; set; }
        public double GunlukKiraBedeli { get; set; }
        public int GunSayisi { get; set; }

        public Arac(string Marka, string Model, int Yil, string Plaka, double GunlukKiraBedeli)
        {
            this.Marka = Marka;
            this.Model = Model;
            this.Yil = Yil;
            this.Plaka = Plaka;
            this.GunlukKiraBedeli = GunlukKiraBedeli;
        }

        public abstract double KiraUcretiHesapla(int GunSayisi);
        public abstract void AracBilgileriniGoster();
        public abstract string AracTipiGetir();
        public virtual void GenelBilgi()
        {
            Console.WriteLine($"\nAracın Markası:{Marka} \nAracın Modeli:{Model} \nAracın yaşı:{2026 - Yil}  \nPlaka: {Plaka}  \nGünlük Kira: {GunlukKiraBedeli}");
        }
    }
}


