using Sõidukite_liidese_rakendamine;

class Program
{
    static void Main(string[] args)
    {
        List<ISõiduk> sõidukid = new List<ISõiduk>();

        Console.Write("Mitu sõidukit soovid lisada: ");
        int arv = int.Parse(Console.ReadLine());

        for (int i = 0; i < arv; i++)
        {
            Console.WriteLine("1 - Auto");
            Console.WriteLine("2 - Jalgratas");
            Console.WriteLine("3 - Buss");
            Console.Write("Valik: ");

            int valik = int.Parse(Console.ReadLine());

            if (valik == 1)
            {
                Console.Write("Sisesta kütusekulu l/100km: ");
                double kulu = double.Parse(Console.ReadLine());

                Console.Write("Sisesta teepikkus meetrites: ");
                double tee = double.Parse(Console.ReadLine());

                sõidukid.Add(new Auto(kulu, tee));
            }
            else if (valik == 2)
            {
                Console.Write("Sisesta teepikkus meetrites: ");
                double tee = double.Parse(Console.ReadLine());

                sõidukid.Add(new Jalgratas(tee));
            }
            else if (valik == 3)
            {
                Console.Write("Sisesta kütusekulu l/100km: ");
                double kulu = double.Parse(Console.ReadLine());

                Console.Write("Sisesta teepikkus meetrites: ");
                double tee = double.Parse(Console.ReadLine());

                Console.Write("Sisesta reisijate arv: ");
                int reisijad = int.Parse(Console.ReadLine());

                sõidukid.Add(new Buss(kulu, tee, reisijad));
            }
        }

        Console.WriteLine();
        Console.WriteLine("Tulemused:");
        foreach (ISõiduk sõiduk in sõidukid)
        {
            Console.WriteLine("Kulu: " + sõiduk.ArvutaKulu());
            Console.WriteLine("Vahemaa: " + sõiduk.ArvutaVahemaa() + " km");
            Console.WriteLine();
        }

        string path = @"..\..\..\tulemused.txt";

        StreamWriter sw = new StreamWriter(path);

        foreach (ISõiduk sõiduk in sõidukid)
        {
            sw.WriteLine(sõiduk.ToString());
            sw.WriteLine();
        }

        sw.Close();
    }
}
