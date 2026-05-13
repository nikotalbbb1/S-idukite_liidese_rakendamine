using System;
using System.Collections.Generic;
using System.Text;

namespace Sõidukite_liidese_rakendamine
{
    public class Auto : ISõiduk
    {
        public double Kütus { get; set; }
        public double TeePikkus { get; set; }

        public Auto(double kütus, double teePikkus)
        {
            Kütus = kütus;
            TeePikkus = teePikkus;
        }

        public double ArvutaKulu()
        {
            double arvuta = Kütus * (TeePikkus / 1000) / 100;
            return arvuta;
        }
        public double ArvutaVahemaa()
        {
            double vahemaa = TeePikkus / 1000;
            return vahemaa;
        }
        public override string ToString()
        {
            return $"Auto | Kütuse kulu: {ArvutaKulu()} | Vahemaa: {ArvutaVahemaa()} km";
        }


    }
}
