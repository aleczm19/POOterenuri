namespace POOterenuri
{
    public abstract class Teren
    {
        public string Id { get; }
        public string Program { get; }

        protected Teren(string id, string program)
        {
            Id = id;
            Program = program;
        }

        public abstract string GetTip();

        public override string ToString()
        {
            return $"{Id};{GetTip()};{Program}";
        }
    }
    public class TerenTenis : Teren
    {
        public TerenTenis(string id, string program) : base(id, program)
        {

        }

        public override string GetTip()
        {
            return "TerenTenis";
        }
    }

    public class TerenFotbal : Teren
    {
        public TerenFotbal(string id, string program) : base(id, program)
        {

        }
        public override string GetTip()
        {
            return "TerenFotbal";
        }
    }
}