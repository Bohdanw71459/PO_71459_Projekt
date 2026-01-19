using System;
using System.Collections.Generic;
using System.Linq;

namespace SklepInternetowy
{
    // Klasa bazowa Produkt
    abstract class Produkt
    {
        public int Id { get; set; }
        public string Nazwa { get; set; }
        public decimal Cena { get; set; }

        protected Produkt(int id, string nazwa, decimal cena)
        {
            Id = id;
            Nazwa = nazwa;
            Cena = cena;
        }

        public abstract void Wyswietl();
    }

    // Odzież
    class Odziez : Produkt
    {
        public string Rozmiar { get; set; }

        public Odziez(int id, string nazwa, decimal cena, string rozmiar)
            : base(id, nazwa, cena)
        {
            Rozmiar = rozmiar;
        }

        public override void Wyswietl()
        {
            Console.WriteLine($"[Odzież] ID: {Id}, Nazwa: {Nazwa}, Cena: {Cena} zł, Rozmiar: {Rozmiar}");
        }
    }

    // Obuwie
    class Obuwie : Produkt
    {
        public int Numer { get; set; }

        public Obuwie(int id, string nazwa, decimal cena, int numer)
            : base(id, nazwa, cena)
        {
            Numer = numer;
        }

        public override void Wyswietl()
        {
            Console.WriteLine($"[Obuwie] ID: {Id}, Nazwa: {Nazwa}, Cena: {Cena} zł, Numer: {Numer}");
        }
    }

    // Sklep – logika CRUD
    class Sklep
    {
        private List<Produkt> produkty = new List<Produkt>();
        private int nextId = 1;

        public void DodajProdukt(Produkt produkt)
        {
            produkt.Id = nextId++;
            produkty.Add(produkt);
        }

        public void WyswietlProdukty()
        {
            if (!produkty.Any())
            {
                Console.WriteLine("Brak produktów w sklepie.");
                return;
            }

            foreach (var p in produkty)
                p.Wyswietl();
        }

        public Produkt ZnajdzProdukt(int id)
        {
            return produkty.FirstOrDefault(p => p.Id == id);
        }

        public void UsunProdukt(int id)
        {
            var produkt = ZnajdzProdukt(id);
            if (produkt != null)
            {
                produkty.Remove(produkt);
                Console.WriteLine("Produkt usunięty.");
            }
            else
            {
                Console.WriteLine("Nie znaleziono produktu.");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Sklep sklep = new Sklep();
            bool dziala = true;

            while (dziala)
            {
                Console.WriteLine("\n--- SKLEP INTERNETOWY ---");
                Console.WriteLine("1. Dodaj produkt");
                Console.WriteLine("2. Wyświetl produkty");
                Console.WriteLine("3. Edytuj produkt");
                Console.WriteLine("4. Usuń produkt");
                Console.WriteLine("0. Wyjście");
                Console.Write("Wybierz opcję: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        DodajProdukt(sklep);
                        break;
                    case "2":
                        sklep.WyswietlProdukty();
                        break;
                    case "3":
                        EdytujProdukt(sklep);
                        break;
                    case "4":
                        Console.Write("Podaj ID produktu: ");
                        sklep.UsunProdukt(int.Parse(Console.ReadLine()));
                        break;
                    case "0":
                        dziala = false;
                        break;
                }
            }
        }

        static void DodajProdukt(Sklep sklep)
        {
            Console.WriteLine("1. Odzież");
            Console.WriteLine("2. Obuwie");
            Console.Write("Wybierz typ: ");
            string typ = Console.ReadLine();

            Console.Write("Nazwa: ");
            string nazwa = Console.ReadLine();
            Console.Write("Cena: ");
            decimal cena = decimal.Parse(Console.ReadLine());

            if (typ == "1")
            {
                Console.Write("Rozmiar: ");
                string rozmiar = Console.ReadLine();
                sklep.DodajProdukt(new Odziez(0, nazwa, cena, rozmiar));
            }
            else if (typ == "2")
            {
                Console.Write("Numer buta: ");
                int numer = int.Parse(Console.ReadLine());
                sklep.DodajProdukt(new Obuwie(0, nazwa, cena, numer));
            }
        }

        static void EdytujProdukt(Sklep sklep)
        {
            Console.Write("Podaj ID produktu: ");
            int id = int.Parse(Console.ReadLine());
            var produkt = sklep.ZnajdzProdukt(id);

            if (produkt == null)
            {
                Console.WriteLine("Produkt nie istnieje.");
                return;
            }

            Console.Write("Nowa nazwa: ");
            produkt.Nazwa = Console.ReadLine();
            Console.Write("Nowa cena: ");
            produkt.Cena = decimal.Parse(Console.ReadLine());

            if (produkt is Odziez odziez)
            {
                Console.Write("Nowy rozmiar: ");
                odziez.Rozmiar = Console.ReadLine();
            }
            else if (produkt is Obuwie obuwie)
            {
                Console.Write("Nowy numer buta: ");
                obuwie.Numer = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Produkt zaktualizowany.");
        }
    }
}
