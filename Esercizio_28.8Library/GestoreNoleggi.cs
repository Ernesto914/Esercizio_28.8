using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizio_28._8Library
{
    public class GestoreNoleggi
    {
        public List<Veicolo> Veicoli;
        public List<Cliente> Clienti;

        public GestoreNoleggi()
        {
            Veicoli = new List<Veicolo>();
            Clienti = new List<Cliente>();
        }

        public string GetElencoNoleggiFromTarga(string targaAuto)
        {

            var sb = new StringBuilder();

            foreach (var veicolo in Veicoli)
            {
                if (veicolo.Targa == targaAuto)
                {
                    return sb.Append(veicolo.GetDettagliNoleggiVeicolo()).ToString();
                }
            }

            throw new Exception("Errore: targa non presente in lista.");
        }

        public string GetElencoNoleggiFromCodiceFiscale(string codiceFiscale)
        {
            var sb = new StringBuilder();

            foreach (var veicolo in Veicoli)
            {
                foreach (var noleggio in veicolo.Noleggi)
                {
                    if (noleggio.Cliente.CodiceFiscale == codiceFiscale)
                        sb.Append($"{veicolo.Targa}; " + noleggio.ToString());
                }
            }

            if (string.IsNullOrEmpty(sb.ToString()))
                throw new ArgumentException("Errore: codice fiscale non presente in lista.");

            return sb.ToString();
        }

        public float TotaleInEuroNoleggiFromTarga(string targa)
        {
            float somma = 0;

            foreach (var veicolo in Veicoli)
            {
                if (veicolo.Targa == targa)
                {
                    foreach (var noleggio in veicolo.Noleggi)
                        somma += (float)noleggio.Costo;
                }
            }

            if (somma == 0)
                throw new Exception("Errore: Targa non presente in lista.");

            return somma;
        }

        public float TotaleInEuroNoleggiFromCodiceFiscale(string codiceFiscale)
        {
            float somma = 0;

            foreach (var veicolo in Veicoli)
            {
                foreach (var noleggio in veicolo.Noleggi)
                {
                    if (noleggio.Cliente.CodiceFiscale == codiceFiscale)
                        somma += noleggio.Costo;
                }
            }

            if (somma == 0)
                throw new Exception("Errore: Codice fiscale non presente in lista.");

            return somma;
        }

        public List<float> TotaleInEuroPerTipologia()
        {
            var listaPrezziPerTipo = new List<float>();
            float sommaPrezzoFurgone = 0;
            float sommaPrezzoAutomobili = 0;

            foreach (var veicolo in Veicoli)
            {
                if (veicolo is Furgone)
                {
                    foreach (var noleggio in veicolo.Noleggi)
                    {

                        sommaPrezzoFurgone += noleggio.Costo;
                    }
                }
                if (veicolo is Automobile)
                {
                    foreach (var noleggio in veicolo.Noleggi)
                    {
                        sommaPrezzoAutomobili += noleggio.Costo;
                    }
                }
            }

            listaPrezziPerTipo.Add(sommaPrezzoFurgone);
            listaPrezziPerTipo.Add(sommaPrezzoAutomobili);

            return listaPrezziPerTipo;
        }
    }
}
