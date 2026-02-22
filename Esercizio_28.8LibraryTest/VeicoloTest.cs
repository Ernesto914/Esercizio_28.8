using Esercizio_28._8Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizio_28._8LibraryTest
{
    [TestClass]
    public sealed class TestVeicolo
    {
        [TestMethod]
        public void GetDettagliNoleggioTestRight()
        {
            var clienteTest = new Cliente("Jane", "Doe", "DOOJNA90A41Z404X");

            var veicoloTest = new Veicolo("R3I30", "FIAT", 15);

            var noleggioTest = new Noleggio(30, DateTime.Now, TimeSpan.MaxValue, clienteTest);

            veicoloTest.AggiungiNoleggio(noleggioTest);
            string confrontoStringheTest = $"{veicoloTest.Targa}; {noleggioTest.ToString()}";

            Assert.AreEqual(veicoloTest.GetDettagliNoleggio(noleggioTest.Id), confrontoStringheTest);
        }

        [TestMethod]
        public void GetDettagliNoleggioTestErr()
        {
            var clienteTest = new Cliente("Jane", "Doe", "DOOJNA90A41Z404X");

            var veicoloTest = new Veicolo("R3I30", "FIAT", 15);

            var noleggioTest = new Noleggio(30, DateTime.Now, TimeSpan.MaxValue, clienteTest);

            veicoloTest.AggiungiNoleggio(noleggioTest);

            try
            {
                veicoloTest.GetDettagliNoleggio(12);
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Errore: Id non presente in lista.", ex.Message);
            }
        }

        [TestMethod]
        public void GetDettagliNoleggiVeicoloTestRight()
        {
            var clienteTest1 = new Cliente("Jane", "Doe", "DOEJNA90A41Z404X");
            var clienteTest2 = new Cliente("John", "Doe", "DOEJHN80A01Z404Q");

            var veicoloTest = new Veicolo("R3I30", "FIAT", 15);

            var noleggioTest1 = new Noleggio(30, DateTime.Now, new TimeSpan(2), clienteTest1);
            var noleggioTest2 = new Noleggio(00, new DateTime(2001, 03, 30), new TimeSpan(2), clienteTest2);

            veicoloTest.AggiungiNoleggio(noleggioTest1);
            veicoloTest.AggiungiNoleggio(noleggioTest2);

            var sb = new StringBuilder();
            sb.Append($"{veicoloTest.Targa}; {noleggioTest1.ToString()}");
            sb.Append($"{veicoloTest.Targa}; {noleggioTest2.ToString()}");

            Assert.AreEqual(veicoloTest.GetDettagliNoleggiVeicolo(), sb.ToString());
        }

        [TestMethod]
        public void AggiungiNoleggioTestErr()
        {
            var clienteTest1 = new Cliente("Jane", "Doe", "DOEJNA90A41Z404X");
            var clienteTest2 = new Cliente("John", "Doe", "DOEJHN80A01Z404Q");

            var veicoloTest = new Veicolo("R3I30", "FIAT", 15);

            var noleggioTest1 = new Noleggio(30, new DateTime(2001, 03, 28), new TimeSpan(2), clienteTest1);
            var noleggioTest2 = new Noleggio(00, new DateTime(2001, 03, 30), new TimeSpan(2), clienteTest2);

            veicoloTest.AggiungiNoleggio(noleggioTest1);

            try
            {
                veicoloTest.AggiungiNoleggio(noleggioTest2);
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Errore: veicolo occupato in quei giorni.", ex.Message);
            }
        }
    }
}
