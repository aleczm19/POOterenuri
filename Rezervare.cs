namespace POOterenuri
{
    public class Rezervare
    {
        public Client Client { get; }
        public Teren Teren { get; }
        public DateTime Data { get; }
        public string IntervalOrar { get; }

        public Rezervare(Client client, Teren teren, DateTime data, string intervalOrar)
        {
            Client = client;
            Teren = teren;
            Data = data;
            IntervalOrar = intervalOrar;
        }

        public override string ToString()
        {
            return $"{Client.Username};{Teren.Id};{Data.ToShortDateString()};{IntervalOrar}";
        }
    }
   
    
        public class ReguliRezervare
        {
            public TimeSpan OraDeschidere { get; }
            public TimeSpan OraInchidere { get; }
            public int DurataMinute { get; }

            public ReguliRezervare(TimeSpan deschidere, TimeSpan inchidere, int durata)
            {
                OraDeschidere = deschidere;
                OraInchidere = inchidere;
                DurataMinute = durata;
            }
        }
    
}