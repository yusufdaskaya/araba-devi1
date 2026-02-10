using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arabaödevi1
{
    enum Marka
    {
        Honda, Mazda, Ford, Mercedes, Renault, Toyota, TofasDogan, Lamborghini, Ferrari, Scania, Volvo
    }

    enum Vites
    {
        Manuel, Otomatik, YariOtomatik
    }

    enum Renk
    {
        Kirmizi, Beyaz, Siyah, Turuncu, Yesil, Mavi, Mor
    }

    internal class Program
    {
       
        static void Main(string[] args)
        {
            Otomobil oto = new Otomobil(
        Marka.TofasDogan,
        Vites.Manuel
        ,
        Renk.Kirmizi,
        1.6,
        4,
        "Slx",
        true,
        false);

            Ticari ticari = new Ticari(
                Marka.TofasDogan,
                Vites.Manuel,
                Renk.Kirmizi,
                2.2,
                1500,
                true,
                3);

            oto.OtomobilBilgiYaz();
            ticari.TicariBilgiYaz();

            Console.ReadLine();
        }
    }
}
