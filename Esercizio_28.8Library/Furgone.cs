using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizio_28._8Library
{
    public class Furgone : Veicolo
    {
        public double CapacitaDiCarico { get; set; }

        public Furgone(string targa, string modello, decimal tariffaGiornaliera, double capacitaDiCarico)
            : base(targa, modello, tariffaGiornaliera)
        {
            CapacitaDiCarico = capacitaDiCarico;
            Noleggi = new List<Noleggio>();
        }

        public override string ToString()
        {
            return "Furgone; " + base.ToString() + $"; {CapacitaDiCarico}";
        }
    }
}
