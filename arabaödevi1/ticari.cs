using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace arabaödevi1
{
    internal class Ticari
    {
        public Marka marka;
        public Vites vites;
        public Renk renk;
        protected double MotorHacmi;
        public double TasimaKapasitesi;
        public bool Ceker4;
        public int YolcuKapasitesi;

        public Ticari(Marka marka, Vites vites, Renk renk, double motorHacmi,
            double tasimaKapasitesi, bool ceker4, int yolcuKapasitesi)
        {
            this.marka = marka;
            this.vites = vites;
            this.renk = renk;
            MotorHacmi = motorHacmi;
            TasimaKapasitesi = tasimaKapasitesi;
            Ceker4 = ceker4;
            YolcuKapasitesi = yolcuKapasitesi;
        }

        public void TicariBilgiYaz()
        {
            Console.WriteLine("Marka: " + marka);
            Console.WriteLine("Vites: " + vites);
            Console.WriteLine("Renk: " + renk);
            Console.WriteLine("Motor: " + MotorHacmi);
            Console.WriteLine("Taşıma: " + TasimaKapasitesi);
            Console.WriteLine("4x4: " + Ceker4);
            Console.WriteLine("Yolcu: " + YolcuKapasitesi);
        }
    }
}
