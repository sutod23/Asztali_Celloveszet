using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace celloveszetCLI_13A
{
    public class Cellovo
    {
        public string Nev { get; private set; }
        public int elsoLoves { get; private set; }
        public int masodikLoves { get; private set; }
        public int harmadikLoves { get; private set; }
        public int negyedikLoves { get; private set; }

        public Cellovo(string sor)
        {
            string[] temp=sor.Split(';');
            Nev=temp[0];
            elsoLoves=int.Parse(temp[1]);
            masodikLoves=int.Parse(temp[2]);
            harmadikLoves=int.Parse(temp[3]);
            negyedikLoves=int.Parse(temp[4]);
        }

        public double Atlag()
        {
            List<int> lovesek = new List<int>();

            lovesek.Add(elsoLoves);
            lovesek.Add(masodikLoves);
            lovesek.Add(harmadikLoves);
            lovesek.Add(negyedikLoves);

            return lovesek.Average();
        }

        public int Osszes()
        {
            List<int> lovesek = new List<int>();

            lovesek.Add(elsoLoves);
            lovesek.Add(masodikLoves);
            lovesek.Add(harmadikLoves);
            lovesek.Add(negyedikLoves);

            return lovesek.Sum();
        }
        public int Legnagyobb()
        {
            List<int> lovesek=new List<int>();

            lovesek.Add(elsoLoves);
            lovesek.Add(masodikLoves);
            lovesek.Add(harmadikLoves);
            lovesek.Add(negyedikLoves);

            return lovesek.Max();
        }
    }
}
