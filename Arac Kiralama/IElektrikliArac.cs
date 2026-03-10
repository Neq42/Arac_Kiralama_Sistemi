using System;
using System.Collections.Generic;
using System.Text;

namespace Arac_Kiralama
{
    public interface IElektrikliArac
    {
        public double BataryaKapasitesi { get; set; }
        public double MaksimumMenzil { get; set; }


        public void bataryaDurumunuGoster();

        public double sarjSuresiHesapla();

    }

}