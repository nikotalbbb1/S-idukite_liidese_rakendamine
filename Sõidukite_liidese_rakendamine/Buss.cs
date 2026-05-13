using System;
using System.Collections.Generic;
using System.Text;

namespace Sõidukite_liidese_rakendamine
{
    public class Buss : ISõiduk
    {
        public double Kütus { get; set; }
        public int Reisijate_arv { get; set; }
        public double TeePikkus { get; set; }
        public Buss(double kütus, double teePikkus, int reisijate_arv)
        {
            Kütus = kütus;
            TeePikkus = teePikkus;
            Reisijate_arv = reisijate_arv;
        }

        public double ArvutaVahemaa()
        {
            double vahemaa = TeePikkus / 1000;
            return vahemaa;
        }
        public double ArvutaKulu()
        {
            double arvuta = Kütus * (TeePikkus / 1000) / 100;
            return arvuta;
        }
        public override string ToString()
        {
            return $"Buss | Kütuse kulu: {ArvutaKulu()} | Vahemaa: {ArvutaVahemaa()} km";
        }
    }
}
