namespace POOterenuri
{
    public abstract class User
    {
        public string Username { get; set; }
        protected string Password { get; set; }
        protected User(string username, string password)
        {
            Username = username;
            Password = password;
        }
        public bool Autentificare(string parola)
        {
            return Password == parola;
        }
        public abstract string GetRol();

        public string GetDatePentruFisier()
        {
            return $"{GetRol()};{Username};{Password}";
        }
    }


    public class Admin : User
    {
        public Admin(string username, string password) : base(username, password)
        {
        }

        public override string GetRol()
        {
            return "Administrator";
        }
    }

  
    public class Client : User
    {
        public Client(string username, string password) : base(username, password)
        {
        }

        public override string GetRol()
        {
            return "Client";
        }
    }
}