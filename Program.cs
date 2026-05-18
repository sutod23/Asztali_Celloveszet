


using System.Xml.Schema;

namespace celloveszetCLI_13A
{
    public class Program
    {
        public static List<Cellovo> cellovok=new List<Cellovo>();
        static void Main(string[] args)
        {
            Feladat5();
            Feladat9();
            Feladat10();
            Feladat11();
        }

        private static void Feladat11()
        {
            int mini = 0;
            for (int i = 1; i < cellovok.Count; i++)
            {
                if (cellovok[i].Atlag() < cellovok[mini].Atlag())
                {
                    mini = i;
                }
            }
            Console.WriteLine("10. feladat: A leggyengébb találatot lövő eredmeényei:");
            Console.WriteLine($"{cellovok[mini].Nev} {(int) cellovok[mini].Atlag()} ");
        }

        private static void Feladat10()
        {
            int maxi = 0;
            for (int i = 1; i < cellovok.Count; i++)
            {
                if (cellovok[i].Osszes() > cellovok[maxi].Osszes())
                {
                    maxi = i;
                }
            }
            Console.WriteLine("10. feladat: A legnagyobb találat elérő eredmeényei:");
            Console.WriteLine($"{cellovok[maxi].Nev} {cellovok[maxi].elsoLoves} {cellovok[maxi].masodikLoves} {cellovok[maxi].harmadikLoves} {cellovok[maxi].negyedikLoves}");
        }

        private static void Feladat9()
        {
            Console.WriteLine("9. feladat");
            foreach (var item in cellovok)
            {
                Console.WriteLine($"{item.Nev} {item.Legnagyobb()} {legnagyobb(item.elsoLoves, item.masodikLoves, item.harmadikLoves, item.negyedikLoves)}");
            }
        }

        public static int legnagyobb(int elso, int masodik, int harmadik, int negyedik)
        {
            List<int> lovesek=new List<int>();

            lovesek.Add(elso);
            lovesek.Add(masodik);
            lovesek.Add(harmadik);
            lovesek.Add(negyedik);

            return lovesek.Max();
        }

        public static void Feladat5()
        {
            StreamReader sr = new StreamReader("lovesek.csv");
            while (!sr.EndOfStream)
            {
                cellovok.Add(new Cellovo(sr.ReadLine()));
            }
            sr.Close();
        }
    }
}
