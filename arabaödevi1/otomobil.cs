using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace arabaödevi1
{
    internal class Otomobil
    {
        public Marka marka;
        public Vites vites;
        public Renk renk;
        protected double MotorHacmi;
        public int KapiSayisi;
        public string Model;
        public bool Ceker4;
        public bool ParkSensoru;

        public Otomobil(Marka marka, Vites vites, Renk renk, double motorHacmi,
            int kapiSayisi, string model, bool ceker4, bool parkSensoru)
        {
            this.marka = marka;
            this.vites = vites;
            this.renk = renk;
            MotorHacmi = motorHacmi;
            KapiSayisi = kapiSayisi;
            Model = model;
            Ceker4 = ceker4;
            ParkSensoru = parkSensoru;
        }

        public void OtomobilBilgiYaz()
        {
            Console.WriteLine("Marka: " + marka);
            Console.WriteLine("Vites: " + vites);
            Console.WriteLine("Renk: " + renk);
            Console.WriteLine("Motor: " + MotorHacmi);
            Console.WriteLine("Kapı: " + KapiSayisi);
            Console.WriteLine("Model: " + Model);
            Console.WriteLine("4x4: " + Ceker4);
            Console.WriteLine("Park Sensör: " + ParkSensoru);
        }
    }
}
