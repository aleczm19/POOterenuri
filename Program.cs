using System;
using System.Linq;

namespace POOterenuri
{
    class Program
    {
        static SistemGestiune sistem = new SistemGestiune();
        static User utilizatorLogat = null;

        static void Main(string[] args)
        {
            sistem.ConfigurareReguli(new ReguliRezervare(
                new TimeSpan(8, 0, 0),
                new TimeSpan(22, 0, 0),
                60));
            sistem.IncarcaDate();

            if (sistem.Utilizatori.Count == 0)
            {
                sistem.Utilizatori.Add(new Admin("admin", "admin"));
                sistem.SalveazaTot();
            }

            while (true)
            {
                if (utilizatorLogat == null)
                {
                    MeniuLogin();
                }
                else
                {
                    if (utilizatorLogat is Admin)
                        MeniuAdmin();
                    else
                        MeniuClient();
                }
            }
        }

        static void MeniuLogin()
        {
            Console.Clear();
            Console.WriteLine("1. Autentificare");
            Console.WriteLine("2. Inregistrare Client");
            Console.WriteLine("3. Iesire");
            Console.Write("Optiune: ");
            string opt = Console.ReadLine();

            if (opt == "3") Environment.Exit(0);

            Console.Write("User: ");
            string user = Console.ReadLine();
            Console.Write("Parola: ");
            string pass = Console.ReadLine();

            if (opt == "1")
            {
                User u = sistem.Utilizatori.FirstOrDefault(x => x.Username == user && x.Autentificare(pass));
                if (u != null) utilizatorLogat = u;
                else
                {
                    Console.WriteLine("Date gresite!");
                    Console.ReadKey();
                }
            }
            else if (opt == "2")
            {
                sistem.Utilizatori.Add(new Client(user, pass));
                sistem.SalveazaTot();
                Console.WriteLine("Cont creat!");
                Console.ReadKey();
            }
        }

        static void MeniuClient()
        {
            Console.Clear();
            Console.WriteLine($"Client: {utilizatorLogat.Username}");
            Console.WriteLine("1. Lista Terenuri");
            Console.WriteLine("2. Adauga Rezervare");
            Console.WriteLine("3. Istoric");
            Console.WriteLine("4. Anuleaza Rezervare");
            Console.WriteLine("5. Delogare");
            Console.Write("Optiune: ");

            string opt = Console.ReadLine();

            if (opt == "1")
            {
                foreach (var t in sistem.Terenuri)
                    Console.WriteLine($"{t.Id} - {t.GetTip()} - {t.Program}");
                Console.ReadKey();
            }
            else if (opt == "2")
            {
                FluxRezervare();
            }
            else if (opt == "3")
            {
                foreach (var r in sistem.Rezervari)
                {
                    if (r.Client.Username == utilizatorLogat.Username)
                        Console.WriteLine($"{r.Teren.Id} | {r.Data.ToShortDateString()} | {r.IntervalOrar}");
                }
                Console.ReadKey();
            }
            else if (opt == "4")
            {
                Console.Write("ID Teren: ");
                string idTeren = Console.ReadLine();
                DateTime data = CitesteData();

                bool rezultat = sistem.AnuleazaRezervareAdmin(utilizatorLogat.Username, idTeren, data);

                if (rezultat) Console.WriteLine("Rezervare anulata!");
                else Console.WriteLine("Nu s-a gasit rezervarea!");

                Console.ReadKey();
            }
            else if (opt == "5")
            {
                utilizatorLogat = null;
            }
        }

        static void FluxRezervare()
        {
            Console.WriteLine("Lista Terenuri:");
            foreach (var t in sistem.Terenuri) Console.WriteLine(t.Id);

            Console.Write("ID Teren: ");
            string id = Console.ReadLine();
            var teren = sistem.Terenuri.FirstOrDefault(t => t.Id == id);

            if (teren == null)
            {
                Console.WriteLine("Teren invalid!");
                Console.ReadKey();
                return;
            }

            DateTime data = CitesteData();
            int ora = CitesteNumar();
            TimeSpan start = new TimeSpan(ora, 0, 0);

            bool success = sistem.AdaugaRezervare((Client)utilizatorLogat, teren, data, start);

            if (success) Console.WriteLine("Rezervare reusita!");
            else Console.WriteLine("Teren ocupat sau ora invalida!");

            Console.ReadKey();
        }

        static void MeniuAdmin()
        {
            Console.Clear();
            Console.WriteLine("ADMINISTRATOR");
            Console.WriteLine("1. Adauga Teren");
            Console.WriteLine("2. Sterge Teren");
            Console.WriteLine("3. Vezi Toate Rezervarile");
            Console.WriteLine("4. Delogare");
            Console.Write("Optiune: ");

            string opt = Console.ReadLine();

            if (opt == "1")
            {
                Console.Write("ID: ");
                string id = Console.ReadLine();
                Console.Write("Tip (1=Fotbal, 2=Tenis): ");
                string tip = Console.ReadLine();
                Teren t = (tip == "1") ?
                    new TerenFotbal(id, "08-22") : (Teren)new TerenTenis(id, "08-22");
                sistem.AdaugaTeren(t);
            }
            else if (opt == "2")
            {
                Console.Write("ID de sters: ");
                sistem.StergeTeren(Console.ReadLine());
            }
            else if (opt == "3")
            {
                foreach (var r in sistem.Rezervari)
                {
                    Console.WriteLine($"{r.Client.Username} | {r.Teren.Id} | {r.Data.ToShortDateString()} | {r.IntervalOrar}");
                }
                Console.ReadKey();
            }
            else if (opt == "4")
            {
                utilizatorLogat = null;
            }
        }

        static int CitesteNumar()
        {
            int nr;
            while (true)
            {
                Console.Write("Ora inceput (intreg): ");
                if (int.TryParse(Console.ReadLine(), out nr)) return nr;
            }
        }

        static DateTime CitesteData()
        {
            DateTime dt;
            while (true)
            {
                Console.Write("Data (zz/ll/aaaa): ");
                if (DateTime.TryParse(Console.ReadLine(), out dt)) return dt;
            }
        }
    }
}