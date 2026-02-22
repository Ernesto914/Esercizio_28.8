using Esercizio_28._8Library;

namespace Esercizio_28._8LibraryTest
{
    [TestClass]
    public sealed class TestGestoreNoleggi
    {
        [TestMethod]
        public void GetElencoNoleggiFromTargaTestRight()
        {
            var gestoreNoleggiTest = new GestoreNoleggi();

            var clienteTest = new Cliente("Jane", "Doe", "DOOJNA90A41Z404X");

            var veicoloTest = new Veicolo("R3I30", "FIAT", 15);

            var noleggioTest = new Noleggio(30, DateTime.Now, TimeSpan.MaxValue, clienteTest);

            veicoloTest.AggiungiNoleggio(noleggioTest);
            string confrontoStringheTest = veicoloTest.GetDettagliNoleggiVeicolo();

            gestoreNoleggiTest.Veicoli.Add(veicoloTest);

            Assert.AreEqual(gestoreNoleggiTest.GetElencoNoleggiFromTarga(veicoloTest.Targa), confrontoStringheTest);
        }

        [TestMethod]
        public void GetElencoNoleggiFromTargaTestErr()
        {
            var gestoreNoleggiTest = new GestoreNoleggi();

            var clienteTest = new Cliente("Jane", "Doe", "DOOJNA90A41Z404X");

            var veicoloTest = new Veicolo("R3I30", "FIAT", 15);

            var noleggioTest = new Noleggio(30, DateTime.Now, TimeSpan.MaxValue, clienteTest);

            veicoloTest.AggiungiNoleggio(noleggioTest);

            gestoreNoleggiTest.Veicoli.Add(veicoloTest);

            try
            {
                gestoreNoleggiTest.GetElencoNoleggiFromTarga("ABC123");
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Errore: targa non presente in lista.", ex.Message);
            }
        }

        [TestMethod]
        public void GetElencoNoleggiFromCodiceFiscaleTestRight()
        {
            var gestoreNoleggiTest = new GestoreNoleggi();

            var clienteTest1 = new Cliente("Jane", "Doe", "DOEJNA90A41Z404X");
            var clienteTest2 = new Cliente("John", "Doe", "DOEJHN80A01Z404Q");

            var veicoloTest = new Veicolo("R3I30", "FIAT", 15);

            var noleggioTest1 = new Noleggio(30, DateTime.Now, new TimeSpan(2), clienteTest1);
            var noleggioTest2 = new Noleggio(00, new DateTime(2001, 03, 30), new TimeSpan(2), clienteTest2);

            veicoloTest.AggiungiNoleggio(noleggioTest1);
            veicoloTest.AggiungiNoleggio(noleggioTest2);

            gestoreNoleggiTest.Veicoli.Add(veicoloTest);

            Assert.AreEqual(gestoreNoleggiTest.GetElencoNoleggiFromCodiceFiscale(clienteTest1.CodiceFiscale), veicoloTest.GetDettagliNoleggio(30));
        }

        [TestMethod]
        public void GetElencoNoleggiFromCodiceFiscaleTestErr()
        {
            var gestoreNoleggiTest = new GestoreNoleggi();

            var clienteTest1 = new Cliente("Jane", "Doe", "DOEJNA90A41Z404X");

            var veicoloTest = new Veicolo("R3I30", "FIAT", 15);

            var noleggioTest1 = new Noleggio(30, DateTime.Now, new TimeSpan(2), clienteTest1);

            veicoloTest.AggiungiNoleggio(noleggioTest1);

            gestoreNoleggiTest.Veicoli.Add(veicoloTest);
            try
            {
                gestoreNoleggiTest.GetElencoNoleggiFromCodiceFiscale("ABC123");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("Errore: codice fiscale non presente in lista.", ex.Message);
            }
        }

        [TestMethod]
        public void TotaleInEuroNoleggiFromTargaRight()
        {
            float sommaTest = 0;

            var gestoreNoleggiTest = new GestoreNoleggi();

            var clienteTest1 = new Cliente("Jane", "Doe", "DOEJNA90A41Z404X");
            var clienteTest2 = new Cliente("John", "Doe", "DOEJHN80A01Z404Q");

            var veicoloTest1 = new Veicolo("R3I30", "FIAT", 15);
            var veicoloTest2 = new Veicolo("ABC123", "TAIF", 51);

            var noleggioTest1 = new Noleggio(30, DateTime.Now, new TimeSpan(2), clienteTest1);
            var noleggioTest2 = new Noleggio(00, new DateTime(2001, 03, 30), new TimeSpan(2), clienteTest2);
            var noleggioTest3 = new Noleggio(01, new DateTime(2002, 03, 30), new TimeSpan(3), clienteTest1);

            veicoloTest1.AggiungiNoleggio(noleggioTest1);
            veicoloTest1.AggiungiNoleggio(noleggioTest2);
            veicoloTest2.AggiungiNoleggio(noleggioTest3);

            sommaTest = noleggioTest1.Costo + noleggioTest2.Costo;

            gestoreNoleggiTest.Veicoli.Add(veicoloTest1);
            gestoreNoleggiTest.Veicoli.Add(veicoloTest2);

            Assert.AreEqual(gestoreNoleggiTest.TotaleInEuroNoleggiFromTarga(veicoloTest1.Targa), sommaTest);
        }

        [TestMethod]
        public void TotaleInEuroNoleggiFromTargaErr()
        {
            float sommaTest = 0;

            var gestoreNoleggiTest = new GestoreNoleggi();

            var clienteTest1 = new Cliente("Jane", "Doe", "DOEJNA90A41Z404X");
            var clienteTest2 = new Cliente("John", "Doe", "DOEJHN80A01Z404Q");

            var veicoloTest1 = new Veicolo("R3I30", "FIAT", 15);

            var noleggioTest1 = new Noleggio(30, DateTime.Now, new TimeSpan(2), clienteTest1);
            var noleggioTest2 = new Noleggio(00, new DateTime(2001, 03, 30), new TimeSpan(2), clienteTest2);

            veicoloTest1.AggiungiNoleggio(noleggioTest1);
            veicoloTest1.AggiungiNoleggio(noleggioTest2);

            sommaTest = noleggioTest1.Costo + noleggioTest2.Costo;

            gestoreNoleggiTest.Veicoli.Add(veicoloTest1);

            try
            {
                gestoreNoleggiTest.TotaleInEuroNoleggiFromTarga("ABC123");
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Errore: Targa non presente in lista.", ex.Message);
            }
        }

        [TestMethod]
        public void TotaleInEuroNoleggiFromCodiceFiscaleRight()
        {
            float sommaTest = 0;

            var gestoreNoleggiTest = new GestoreNoleggi();

            var clienteTest1 = new Cliente("Jane", "Doe", "DOEJNA90A41Z404X");
            var clienteTest2 = new Cliente("John", "Doe", "DOEJHN80A01Z404Q");

            var veicoloTest1 = new Veicolo("R3I30", "FIAT", 15);
            var veicoloTest2 = new Veicolo("ABC123", "TAIF", 51);

            var noleggioTest1 = new Noleggio(30, DateTime.Now, new TimeSpan(2), clienteTest1);
            var noleggioTest2 = new Noleggio(00, new DateTime(2001, 03, 30), new TimeSpan(2), clienteTest2);
            var noleggioTest3 = new Noleggio(01, new DateTime(2002, 03, 30), new TimeSpan(3), clienteTest1);

            veicoloTest1.AggiungiNoleggio(noleggioTest1);
            veicoloTest1.AggiungiNoleggio(noleggioTest2);
            veicoloTest2.AggiungiNoleggio(noleggioTest3);

            sommaTest = noleggioTest1.Costo + noleggioTest3.Costo;

            gestoreNoleggiTest.Veicoli.Add(veicoloTest1);
            gestoreNoleggiTest.Veicoli.Add(veicoloTest2);

            Assert.AreEqual(gestoreNoleggiTest.TotaleInEuroNoleggiFromCodiceFiscale(clienteTest1.CodiceFiscale), sommaTest);
        }

        [TestMethod]
        public void TotaleInEuroNoleggiFromCodiceFiscaleErr()
        {
            float sommaTest = 0;

            var gestoreNoleggiTest = new GestoreNoleggi();

            var clienteTest1 = new Cliente("Jane", "Doe", "DOEJNA90A41Z404X");

            var veicoloTest1 = new Veicolo("R3I30", "FIAT", 15);
            var veicoloTest2 = new Veicolo("ABC123", "TAIF", 51);

            var noleggioTest1 = new Noleggio(30, DateTime.Now, new TimeSpan(2), clienteTest1);
            var noleggioTest3 = new Noleggio(01, new DateTime(2002, 03, 30), new TimeSpan(3), clienteTest1);

            veicoloTest1.AggiungiNoleggio(noleggioTest1);
            veicoloTest2.AggiungiNoleggio(noleggioTest3);

            sommaTest = noleggioTest1.Costo + noleggioTest3.Costo;

            gestoreNoleggiTest.Veicoli.Add(veicoloTest1);
            gestoreNoleggiTest.Veicoli.Add(veicoloTest2);

            try
            {
                gestoreNoleggiTest.TotaleInEuroNoleggiFromCodiceFiscale("ABC123");
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Errore: Codice fiscale non presente in lista.", ex.Message);
            }
        }

        [TestMethod]
        public void TotaleInEuroPerTipologiaRight()
        {
            float sommaEuroFurgoneTest = 0;
            float sommaEuroAutomobileTest = 0;
            var listaSommePerTipoTest = new List<float>();

            var gestoreNoleggiTest = new GestoreNoleggi();

            var clienteTest1 = new Cliente("Jane", "Doe", "DOEJNA90A41Z404X");
            var clienteTest2 = new Cliente("John", "Doe", "DOEJHN80A01Z404Q");

            var veicoloTest1 = new Automobile("R3I30", "FIAT", 15, 2);
            var veicoloTest2 = new Furgone("ABC123", "TAIF", 51, 3);

            var noleggioTest1 = new Noleggio(30, DateTime.Now, new TimeSpan(2), clienteTest1);
            var noleggioTest2 = new Noleggio(00, new DateTime(2001, 03, 30), new TimeSpan(2), clienteTest2);
            var noleggioTest3 = new Noleggio(01, new DateTime(2002, 03, 30), new TimeSpan(3), clienteTest1);

            veicoloTest1.AggiungiNoleggio(noleggioTest1);
            veicoloTest1.AggiungiNoleggio(noleggioTest2);
            veicoloTest2.AggiungiNoleggio(noleggioTest3);

            sommaEuroAutomobileTest = noleggioTest1.Costo + noleggioTest2.Costo;
            sommaEuroFurgoneTest = noleggioTest3.Costo;

            listaSommePerTipoTest.Add(sommaEuroFurgoneTest);
            listaSommePerTipoTest.Add(sommaEuroAutomobileTest);

            gestoreNoleggiTest.Veicoli.Add(veicoloTest1);
            gestoreNoleggiTest.Veicoli.Add(veicoloTest2);

            CollectionAssert.AreEqual(gestoreNoleggiTest.TotaleInEuroPerTipologia(), listaSommePerTipoTest);
        }
    }
}
