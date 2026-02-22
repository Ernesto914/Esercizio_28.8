using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizio_28._8Library
{
    public class Cliente
    {
        public string CodiceFiscale { get; set; }
        public string Nome { get; set; }
        public string Cognome { get; set; }

        public Cliente(string nome, string cognome, string codiceFiscale)
        {
            Nome = nome;
            Cognome = cognome;
            CodiceFiscale = codiceFiscale;
        }

        public override string ToString()
        {
            return $"{Nome}; {Cognome}; {CodiceFiscale}";
        }

        public static Cliente Parse(string riga)
        {
            string[] parti = riga.Split(';');

            string nome = parti[0].Trim();
            string cognome = parti[1].Trim();
            string codiceFiscale = parti[2].Trim();

            return new Cliente(nome, cognome, codiceFiscale);
        }
    }
}
