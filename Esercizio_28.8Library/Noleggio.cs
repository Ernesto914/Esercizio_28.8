using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizio_28._8Library
{
    public class Noleggio
    {
        public int Id { get; set; }
        public DateTime DataInizio { get; set; }
        public TimeSpan GiorniDiNoleggio { get; set; }
        public float Costo { get; set; }
        public Cliente Cliente { get; set; }

        public Noleggio(int id, float costo, DateTime dataInizio, TimeSpan giorniDiNoleggio, Cliente cliente)
        {
            Id = id;
            Costo = costo;
            DataInizio = dataInizio;
            GiorniDiNoleggio = giorniDiNoleggio;
            Cliente = cliente;
        }

        public override string ToString()
        {
            return $"{Cliente.CodiceFiscale}; {Id}; {DataInizio:g}; {GiorniDiNoleggio}; {Costo}";
        }
    }
}
