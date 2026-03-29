using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NASACLI
{
    public class Kuldetes
    {
        public string Nev { get;private set; }
        public int Ev { get;private set; }
        public string Celpont { get;private set; }
        public int Legenyseg { get;private set; }
        public bool Sikeres { get;private set; }
        public string Leiras { get;private set; }
        public double Koltseg { get;private set; }
        public double HasznosTeher { get;private set; }

        public Kuldetes(string sor)
        {
            string[]temp = sor.Split(';');
            Nev = temp[0];
            Ev = int.Parse(temp[1]);
            Celpont = temp[2];
            Legenyseg = int.Parse(temp[3]);
            Sikeres = temp[4] == "Igen" ? true : false;
            Leiras = temp[5];
            Koltseg = double.Parse(temp[6]);
            HasznosTeher = double.Parse(temp[7]);
        }

        public string KockazatiSzint()
        {
            // Koltseg értéke milliárd dollárban van a bemenet szerint,
            // ezért összehasonlítjuk 1-gyel (1 milliárd).
            bool costHigh = Koltseg > 1; // több mint 1 milliárd
            bool payloadHeavy = HasznosTeher > 10000; // több mint 10 000 kg (10 tonna)

            if (costHigh && payloadHeavy)
            {
                return "Magas";
            }

            if (costHigh ^ payloadHeavy) // pontosan az egyik teljesül
            {
                return "Közepes";
            }

            return "Alacsony";
        }
    }
}
