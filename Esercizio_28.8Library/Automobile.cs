namespace Esercizio_28._8Library
{
    public class Automobile : Veicolo
    {
        public int NumeroPosti { get; set; }

        public Automobile(string targa, string modello, decimal tariffaGiornaliera, int numeroPosti)
            : base(targa, modello, tariffaGiornaliera)
        {
            NumeroPosti = numeroPosti;
            Noleggi = new List<Noleggio>();
        }

        public override string ToString()
        {
            return "Automobile; " + base.ToString() + $"; {NumeroPosti}";
        }
    }
}
