using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizio_28._8Library
{
    public class Veicolo
    {
        public string Targa { get; set; }
        public string Modello { get; set; }
        public decimal TariffaGiornaliera { get; set; }
        public List<Noleggio> Noleggi { get; set; }

        public Veicolo(string targa, string modello, decimal tariffaGiornaliera)
        {
            Targa = targa;
            Modello = modello;
            TariffaGiornaliera = tariffaGiornaliera;
            Noleggi = new List<Noleggio>();
        }

        public override string ToString()
        {
            return $"{Targa}; {Modello}; {TariffaGiornaliera}";
        }

        public string GetDettagliNoleggio(int id)
        {
            var sb = new StringBuilder();

            foreach (var noleggio in Noleggi)
            {
                if (noleggio.Id == id)
                    return sb.Append($"{Targa}; {noleggio.ToString()}").ToString();
            }

            throw new Exception("Errore: Id non presente in lista.");
        }

        public string GetDettagliNoleggiVeicolo()
        {
            var sb = new StringBuilder();

            foreach (var noleggio in Noleggi)
            {
                sb.Append($"{Targa}; {noleggio.ToString()}");
            }

            return sb.ToString();
        }

        public void AggiungiNoleggio(Noleggio noleggioDaAggiungere)
        {
            TimeSpan differenzaGiorniNoleggio;

            foreach (var noleggio in Noleggi)
            {
                differenzaGiorniNoleggio = noleggio.DataInizio.AddDays(noleggio.GiorniDiNoleggio.TotalDays) - noleggioDaAggiungere.DataInizio;

                if (noleggio.DataInizio == noleggioDaAggiungere.DataInizio
                    || differenzaGiorniNoleggio.TotalDays < 1)
                {
                    throw new Exception("Errore: veicolo occupato in quei giorni.");
                }
            }

            noleggioDaAggiungere.Costo = (float)TariffaGiornaliera * (float)noleggioDaAggiungere.GiorniDiNoleggio.TotalDays;

            Noleggi.Add(noleggioDaAggiungere);
        }
    }
}
