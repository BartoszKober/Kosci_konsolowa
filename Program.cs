using System;

namespace GraWKosci
{
    public class Kosc
    {
        public static int LiczbaInstancji = 0;
        public string[] NazwyPlikow = { "kosc0.png", "kosc1.png", "kosc2.png", "kosc3.png", "kosc4.png", "kosc5.png", "kosc6.png" };
        public int Oczka;
        public int IdObrazka;
        public bool Dostepna;

        private static Random los = new Random();

        public Kosc(int wartosc)
        {
            if (wartosc < 1 || wartosc > 6)
            {
                wartosc = 0;
            }
            Oczka = wartosc;
            IdObrazka = wartosc;
            Dostepna = true;
            LiczbaInstancji++;
        }

        public Kosc()
        {
            int wylosowana = los.Next(1, 7);
            Oczka = wylosowana;
            IdObrazka = wylosowana;
            Dostepna = true;
            LiczbaInstancji++;
        }

        public void Rzuc()
        {
            if (Dostepna)
            {
                int wylosowana = los.Next(1, 7);
                Oczka = wylosowana;
                IdObrazka = wylosowana;
            }
        }

        public void Zablokuj()
        {
            Dostepna = false;
        }

        public string OczkaSlownie()
        {
            switch (Oczka)
            {
                case 1:
                    return "jeden";
                case 2:
                    return "dwa";
                case 3:
                    return "trzy";
                case 4:
                    return "cztery";
                case 5:
                    return "piec";
                case 6:
                    return "szesc";
                default:
                    return "zero";
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Podaj poczatkowa liczbe oczek dla pierwszej kosci: ");
            int wartoscZKlasy = int.Parse(Console.ReadLine());

            Kosc kosc1 = new Kosc(wartoscZKlasy);
            Console.WriteLine("Liczba instancji: " + Kosc.LiczbaInstancji);
            Console.WriteLine("Wyrzucono: " + kosc1.Oczka + " (" + kosc1.OczkaSlownie() + ")");
            Console.WriteLine("Plik: " + kosc1.NazwyPlikow[kosc1.IdObrazka]);
            Console.WriteLine();

            Kosc kosc2 = new Kosc();
            Console.WriteLine("Liczba instancji: " + Kosc.LiczbaInstancji);
            Console.WriteLine("Wyrzucono: " + kosc2.Oczka + " (" + kosc2.OczkaSlownie() + ")");
            Console.WriteLine("Plik: " + kosc2.NazwyPlikow[kosc2.IdObrazka]);
        }
    }
}