namespace NASACLI
{
    public class Program
    {
        public static List<Kuldetes> kuldetesek = new List<Kuldetes>();
        static void Main(string[] args)
        {
            Beolvasas();
            Kiir();
            Feladat4();
            Feladat5();
        }

        private static void Feladat5()
        {
            Console.WriteLine("5. feladat: Magas kockázatú küldetések:");
            foreach (var k in kuldetesek)
            {
                if (k.KockazatiSzint() == "Magas")
                {
                    Console.WriteLine($"{k.Nev} {k.Ev} {k.Celpont} Költség: {k.Koltseg} mrd$, Hasznos teher: {k.HasznosTeher} kg");
                }
            }
        }

        private static void Feladat4()
        {
            bool vane = false;
            do
            {
                Console.WriteLine("4. feladat: Kérem a küldetés nevének egy részletét: ");
                string bekert = Console.ReadLine() ?? "";

                vane = kuldetesek.Any(x => x.Sikeres && x.Nev.ToLower().Contains(bekert.ToLower()));
                if (vane)
                {
                    Kuldetes keresett = kuldetesek
                        .Where(x => x.Sikeres && x.Nev.ToLower().Contains(bekert.ToLower()))
                        .Last();
                    Console.WriteLine($"A keresett küldetés: {keresett.Nev} {keresett.Ev} {keresett.Celpont} {(keresett.Sikeres ? "sikeres" : "sikertelen")}");
                }
            }
            while (!vane);
        }

        private static void Kiir()
        {
            int darab = kuldetesek.Count;
            Console.WriteLine($"3. feladat: NASA küldetések száma: {darab} db");
        }

        private static void Beolvasas()
        {
            StreamReader sr = new StreamReader("NASAmissions.txt");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                
                Kuldetes kuldetes = new Kuldetes(sr.ReadLine());
                kuldetesek.Add(kuldetes);

            }
        }
    }
}
