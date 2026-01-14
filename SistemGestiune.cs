using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace POOterenuri
{
    public class SistemGestiune
    {
        public List<User> Utilizatori { get; } = new();
        public List<Teren> Terenuri { get; } = new();
        public List<Rezervare> Rezervari { get; } = new();

        public ReguliRezervare Reguli { get; private set; }

        private string fUsers = "users.txt";
        private string fTerenuri = "terenuri.txt";
        private string fRezervari = "rezervari.txt";

        public void ConfigurareReguli(ReguliRezervare reguli)
        {
            Reguli = reguli;
        }

        public void IncarcaDate()
        {
            try
            {
                if (File.Exists(fUsers))
                    foreach (var l in File.ReadAllLines(fUsers))
                    {
                        var d = l.Split(';');
                        if (d[0] == "Administrator")
                            Utilizatori.Add(new Admin(d[1], d[2]));
                        else Utilizatori.Add(new Client(d[1], d[2]));
                    }

                if (File.Exists(fTerenuri))
                    foreach (var l in File.ReadAllLines(fTerenuri))
                    {
                        var d = l.Split(';');
                        if (d[1] == "TerenTenis")
                            Terenuri.Add(new TerenTenis(d[0], d[2]));
                        else Terenuri.Add(new TerenFotbal(d[0], d[2]));
                    }

                if (File.Exists(fRezervari))
                    foreach (var l in File.ReadAllLines(fRezervari))
                    {
                        var d = l.Split(';');
                        var client = Utilizatori.OfType<Client>().FirstOrDefault(c => c.Username == d[0]);
                        var teren = Terenuri.FirstOrDefault(t => t.Id == d[1]);
                        if (client != null && teren != null)
                            Rezervari.Add(new Rezervare(client, teren, DateTime.Parse(d[2]), d[3]));
                    }
            }
            catch { Console.WriteLine("Eroare incarcare fisiere"); }
        }

        public void SalveazaTot()
        {
            File.WriteAllLines(fUsers, Utilizatori.Select(u => u.GetDatePentruFisier()));
            File.WriteAllLines(fTerenuri, Terenuri.Select(t => t.ToString()));
            File.WriteAllLines(fRezervari, Rezervari.Select(r => r.ToString()));
        }

        public bool EsteLiber(Teren teren, DateTime data, TimeSpan start, TimeSpan end)
        {
            foreach (var r in Rezervari)
            {
                if (r.Teren.Id != teren.Id || r.Data.Date != data.Date)
                    continue;

                var s = TimeSpan.Parse(r.IntervalOrar.Split('-')[0]);
                var e = TimeSpan.Parse(r.IntervalOrar.Split('-')[1]);

                if (start < e && s < end)
                    return false;
            }
            return true;
        }

        public bool AdaugaRezervare(Client client, Teren teren, DateTime data, TimeSpan start)
        {
            var end = start.Add(TimeSpan.FromMinutes(Reguli.DurataMinute));

            if (!EsteLiber(teren, data, start, end))
                return false;

            Rezervari.Add(new Rezervare(client, teren, data, $"{start}-{end}"));
            SalveazaTot();
            return true;
        }

        public void AdaugaTeren(Teren t)
        {
            Terenuri.Add(t);
            SalveazaTot();
        }

        public void StergeTeren(string id)
        {
            Terenuri.RemoveAll(t => t.Id == id);
            Rezervari.RemoveAll(r => r.Teren.Id == id);
            SalveazaTot();
        }

        public bool AnuleazaRezervareAdmin(string user, string idTeren, DateTime data)
        {
            var r = Rezervari.FirstOrDefault(x =>
                x.Client.Username == user &&
                x.Teren.Id == idTeren &&
                x.Data.Date == data.Date);

            if (r == null) return false;
            Rezervari.Remove(r);
            SalveazaTot();
            return true;
        }
    }
}