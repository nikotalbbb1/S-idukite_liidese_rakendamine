using System;
using System.Collections.Generic;
using System.Text;

namespace Sõidukite_liidese_rakendamine
{
    public class Jalgratas : ISõiduk
    {
        public double TeePikkus { get; set; }
        public Jalgratas(double teePikkus)
        {
            TeePikkus = teePikkus;
        }

        public double ArvutaKulu()
        {
            double Kulu = 0;
            return Kulu;
        }
        public double ArvutaVahemaa()
        {
            double vahemaa = TeePikkus / 1000;
            return vahemaa;
        }
        public override string ToString()
        {
            return $"Jalgratas | Kulu: ei kuluta kütust | Vahemaa: {ArvutaVahemaa()} km";
        }


    }
}
