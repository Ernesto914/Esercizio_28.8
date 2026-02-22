using Esercizio_28._8Library;
using static System.Net.Mime.MediaTypeNames;



//FATTO CON IA
string tempPath1 = Path.GetTempPath();
string filePath1 = Path.Combine(tempPath1, "veicoli.csv");

string tempPath2 = Path.GetTempPath();
string filePath2 = Path.Combine(tempPath2, "clienti.csv");

string tempPath3 = Path.GetTempPath();
string filePath3 = Path.Combine(tempPath3, "noleggi.csv");

var gestoreNoleggi = new GestoreNoleggi();

int scelta = -1;

while (scelta != 0)
{
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.WriteLine("-----GESTORE NOLEGGI-----".PadLeft((Console.WindowWidth / 2) + 9));
    Console.WriteLine("----Menu Principale----\n".PadLeft((Console.WindowWidth / 2) + 9));
    Console.ResetColor();

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("| 1. Aggiungi un veicolo.");
    Console.WriteLine("| 2. Cancella un veicolo.");
    Console.WriteLine("| 3. Modifica un veicolo.");
    Console.WriteLine("| 4. Elenca i veicoli.");
    Console.WriteLine("| 5. Seleziona un veicolo");
    Console.WriteLine("| 6. Elenca i noleggi da una targa.");
    Console.WriteLine("| 7. Elenca i noleggi da un codice fiscale.");
    Console.WriteLine("| 8. Ricevi il totale dei noleggi di un veicolo.");
    Console.WriteLine("| 9. Ricevi il totale dei noleggi di un cliente.");
    Console.WriteLine("| 10. Salva file CSV.");
    Console.WriteLine("| 11. Carica file CSV");
    Console.WriteLine("| 0. Esci dal programma.\n");
    Console.ResetColor();

    Console.WriteLine("| Inserire scelta");

    while (!int.TryParse(Console.ReadLine(), out scelta))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\nERRORE: SCELTA NON VALIDA. (INSERIRE UN NUMERO)\n");
        Console.ResetColor();
        continue;
    }

    switch (scelta)
    {
        case 0:
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nuscita dal programma...\n");
            Console.ResetColor();

            scelta = 0;

            break;

        case 1:
            int sceltaTipoVeicolo = -1;
            string targa;
            string modello;
            decimal tariffaGiornaliera;

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine("----Aggiungi Veicolo----".PadLeft((Console.WindowWidth / 2) + 9));
            Console.ResetColor();

            while (sceltaTipoVeicolo != 0)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("per tornare al menu principale, scrivere 0\n".PadLeft((Console.WindowWidth / 2) + 18));
                Console.ResetColor();

                Console.WriteLine("| Inserisci tipo di veicolo (1. Furgone - 2. Automobile)");

                if (!int.TryParse(Console.ReadLine(), out sceltaTipoVeicolo))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nERRORE: SCELTA NON VALIDA. (INSERIRE UN NUMERO)\n");
                    Console.ResetColor();
                    continue;
                }

                switch (sceltaTipoVeicolo)
                {
                    case 1:

                        double capacitaDiCarico;

                        Console.WriteLine("- Inserire la targa");
                        targa = Console.ReadLine();

                        Console.WriteLine("- Inserire il modello.");
                        modello = Console.ReadLine();

                        Console.WriteLine("- Inserire la tariffa giornaliera");
                        while (!decimal.TryParse(Console.ReadLine(), out tariffaGiornaliera))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nERRORE: TARIFFA NON VALIDA. RIPROVA");
                            Console.ResetColor();
                        }

                        Console.WriteLine("- Inserire la capacita di carico (in kg)");
                        while (!double.TryParse(Console.ReadLine(), out capacitaDiCarico))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nERRORE: CAPACITA DI CARICO NON VALIDA (INSERIRE UN NUMERO).");
                            Console.ResetColor();
                        }

                        var furgoneNew = new Furgone(targa, modello, tariffaGiornaliera, capacitaDiCarico);

                        gestoreNoleggi.Veicoli.Add(furgoneNew);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n-Inserimento compiuto con successo!-\n");
                        Console.ResetColor();

                        sceltaTipoVeicolo = 0;

                        break;

                    case 2:

                        int numeroDiPosti;

                        Console.WriteLine("- Inserire la targa");
                        targa = Console.ReadLine();

                        Console.WriteLine("- Inserire il modello.");
                        modello = Console.ReadLine();

                        Console.WriteLine("- Inserire la tariffa giornaliera");
                        while (!decimal.TryParse(Console.ReadLine(), out tariffaGiornaliera))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nERRORE: TARIFFA NON VALIDA (INSERIRE UN NUMERO).");
                            Console.ResetColor();
                        }

                        Console.WriteLine("- Inserire il numero di posti");
                        while (!int.TryParse(Console.ReadLine(), out numeroDiPosti))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nERRORE: NUMERO DI POSTI NON VALIDO (INSERIRE UN NUMERO).");
                            Console.ResetColor();
                        }

                        var automobileNew = new Automobile(targa, modello, tariffaGiornaliera, numeroDiPosti);

                        gestoreNoleggi.Veicoli.Add(automobileNew);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n-Inserimento compiuto con successo!-\n");
                        Console.ResetColor();

                        sceltaTipoVeicolo = 0;

                        break;

                    case 0:

                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine("\nritorno al menu principale...\n");
                        Console.ResetColor();

                        sceltaTipoVeicolo = 0;

                        break;

                    default:

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nERRORE: SCELTA NON VALIDA\n");
                        Console.ResetColor();

                        continue;
                }
            }
            break;

        case 2:

            if (gestoreNoleggi.Veicoli.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nERRORE: NESSUN VEICOLO PRESENTE IN LISTA.\n");
                Console.ResetColor();

                continue;
            }

            bool targaTrovata = false;
            string targaVeicoloDaEliminare;

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine("----Cancella Veicolo----".PadLeft((Console.WindowWidth / 2) + 9));
            Console.ResetColor();

            Console.WriteLine("\n| Inserire la targa dell'auto da eliminare");
            targaVeicoloDaEliminare = Console.ReadLine();

            foreach (var veicolo in gestoreNoleggi.Veicoli)
            {
                if (veicolo.Targa == targaVeicoloDaEliminare)
                {
                    gestoreNoleggi.Veicoli.Remove(veicolo);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n-Eliminazione compiuta con successo!-\n");
                    Console.ResetColor();

                    targaTrovata = true;

                    break;
                }
            }

            if (!targaTrovata)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nERRORE: TARGA NON PRESENTE IN LISTA.\n");
                Console.ResetColor();
            }

            break;

        case 3:

            if (gestoreNoleggi.Veicoli.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nERRORE: NESSUN VEICOLO PRESENTE IN LISTA.\n");
                Console.ResetColor();

                continue;
            }

            string targaVeicoloDaModificare;

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine("----Modifica Veicolo----".PadLeft((Console.WindowWidth / 2) + 9));
            Console.ResetColor();

            Console.WriteLine("\n* Inserire la targa dell'auto da modificare");
            targaVeicoloDaModificare = Console.ReadLine();

            bool targaTrovataModifica = false;

            foreach (var veicolo in gestoreNoleggi.Veicoli)
            {
                if (veicolo.Targa == targaVeicoloDaModificare)
                {
                    string targaModificata;
                    string modelloModificato;
                    decimal tariffaGiornalieraModificata;

                    Console.WriteLine("Inserire la targa");
                    targaModificata = Console.ReadLine();

                    Console.WriteLine("Inserire il modello.");
                    modelloModificato = Console.ReadLine();

                    Console.WriteLine("Inserire la tariffa giornaliera");
                    while (!decimal.TryParse(Console.ReadLine(), out tariffaGiornalieraModificata))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nERRORE: TARIFFA NON VALIDA (INSERIRE UN NUMERO).");
                        Console.ResetColor();
                    }

                    veicolo.Targa = targaModificata;
                    veicolo.Modello = modelloModificato;
                    veicolo.TariffaGiornaliera = tariffaGiornalieraModificata;

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n-Modifica compiuta con successo!-\n");
                    Console.ResetColor();

                    targaTrovataModifica = true;

                    break;
                }
            }

            if (!targaTrovataModifica)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nERRORE: TARGA NON PRESENTE IN LISTA.\n");
                Console.ResetColor();
            }

            break;

        case 4:

            if (gestoreNoleggi.Veicoli.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nERRORE: NESSUN VEICOLO PRESENTE IN LISTA.\n");
                Console.ResetColor();

                continue;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine("----Elenco Veicoli----".PadLeft((Console.WindowWidth / 2) + 9));
            Console.ResetColor();

            Console.WriteLine();

            foreach (var veicolo in gestoreNoleggi.Veicoli)
            {
                Console.WriteLine(veicolo.ToString());
            }

            Console.WriteLine();

            break;

        case 5:

            int sceltaSelezioneVeicolo = -1;
            string targaVeicoloSelezionato;

            if (gestoreNoleggi.Veicoli.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nERRORE: NESSUN VEICOLO PRESENTE IN LISTA.\n");
                Console.ResetColor();

                continue;
            }

            Console.WriteLine("\nSeleziona un veicolo dalla targa");
            targaVeicoloSelezionato = Console.ReadLine();

            foreach (var veicolo in gestoreNoleggi.Veicoli)
            {
                if (veicolo.Targa == targaVeicoloSelezionato)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"-----GESTORE {veicolo.Targa}-----".PadLeft((Console.WindowWidth / 2) + 9));
                    Console.WriteLine("----Menu Gestione----\n".PadLeft((Console.WindowWidth / 2) + 9));
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("per tornare al menu principale, scrivere 0\n".PadLeft((Console.WindowWidth / 2) + 18));
                    Console.ResetColor();

                    while (sceltaSelezioneVeicolo != 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("| 1. Aggiungi un noleggio.");
                        Console.WriteLine("| 2. Cancella un noleggio.");
                        Console.WriteLine("| 3. Modifica un noleggio.");
                        Console.WriteLine("| 4. Elenca i noleggi.\n");
                        Console.ResetColor();

                        Console.WriteLine("| Inserire scelta");

                        while (!int.TryParse(Console.ReadLine(), out sceltaSelezioneVeicolo))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nERRORE: SCELTA NON VALIDA. (INSERIRE UN NUMERO)\n");
                            Console.ResetColor();
                            continue;
                        }

                        switch (sceltaSelezioneVeicolo)
                        {
                            case 0:

                                Console.ForegroundColor = ConsoleColor.DarkGray;
                                Console.WriteLine("\nritorno al menu principale...\n");
                                Console.ResetColor();

                                sceltaSelezioneVeicolo = 0;

                                break;

                            case 1:

                                int id;
                                DateTime dataInizio;
                                TimeSpan giorniDiNoleggio;

                                string nomeCliente;
                                string cognomeCliente;
                                string codiceFiscaleCliente;

                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine();
                                Console.WriteLine("----Aggiungi Noleggio----".PadLeft((Console.WindowWidth / 2) + 9));
                                Console.ResetColor();

                                Console.WriteLine("Inserire l'id");
                                while (!int.TryParse(Console.ReadLine(), out id))
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("\nERRORE: ID NON VALIDO.");
                                    Console.ResetColor();
                                }

                                Console.WriteLine("Inserire la data d'inizio.");
                                while (!DateTime.TryParse(Console.ReadLine(), out dataInizio))
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("\nERRORE: DATA D'INIZIO NON VALIDO.");
                                    Console.ResetColor();
                                }

                                Console.WriteLine("Inserire i giorni di noleggio");
                                while (!TimeSpan.TryParse(Console.ReadLine(), out giorniDiNoleggio))
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("\nERRORE: GIORNI DI NOLEGGIO NON VALIDI.");
                                    Console.ResetColor();
                                }

                                Console.WriteLine("\n| Inserire informazioni del cliente\n");
                                Console.WriteLine("Inserire nome del cliente");
                                nomeCliente = Console.ReadLine();
                                Console.WriteLine("Inserire cognome cliente");
                                cognomeCliente = Console.ReadLine();
                                Console.WriteLine("Inserire codice fiscale del cliente");
                                codiceFiscaleCliente = Console.ReadLine();

                                var clienteNew = new Cliente(nomeCliente, cognomeCliente, codiceFiscaleCliente);
                                gestoreNoleggi.Clienti.Add(clienteNew);
                                var noleggioNew = new Noleggio(id, dataInizio, giorniDiNoleggio, clienteNew);

                                try
                                {
                                    veicolo.AggiungiNoleggio(noleggioNew);
                                }
                                catch (Exception ex)
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("\n" + ex.Message + "\n");
                                    Console.ResetColor();
                                    break;
                                }

                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("\n-Aggiunta compiuta con successo!-\n");
                                Console.ResetColor();

                                break;

                            case 2:

                                if (veicolo.Noleggi.Count == 0)
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("\nERRORE: NESSUN NOLEGGIO PRESENTE IN LISTA.\n");
                                    Console.ResetColor();

                                    continue;
                                }

                                int idNoleggioDaEliminare;
                                bool idTrovato = false;

                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine();
                                Console.WriteLine("----Elimina Noleggio----".PadLeft((Console.WindowWidth / 2) + 9));
                                Console.ResetColor();

                                Console.WriteLine("\n| Inserire l'id del noleggio da eliminare");
                                while (!int.TryParse(Console.ReadLine(), out idNoleggioDaEliminare))
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("\nERRORE: ID NON VALIDO.");
                                    Console.ResetColor();
                                }

                                foreach (var noleggio in veicolo.Noleggi)
                                {
                                    if (noleggio.Id == idNoleggioDaEliminare)
                                    {
                                        veicolo.Noleggi.Remove(noleggio);
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        Console.WriteLine("\n-Eliminazione compiuta con successo!-\n");
                                        Console.ResetColor();

                                        idTrovato = true;

                                        break;
                                    }
                                }

                                if (!idTrovato)
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("\nERRORE: ID NON PRESENTE IN LISTA.\n");
                                    Console.ResetColor();
                                }

                                break;

                            case 3:

                                int idDaModificare;


                                string nomeClienteModificato;
                                string cognomeClienteModificato;
                                string codiceFiscaleClienteModificato;

                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine();
                                Console.WriteLine("----Modifica Noleggio----".PadLeft((Console.WindowWidth / 2) + 9));
                                Console.ResetColor();

                                Console.WriteLine("\n| Inserire l'id del noleggio da modificare");
                                while (!int.TryParse(Console.ReadLine(), out idDaModificare))
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("\nERRORE: ID NON VALIDO.");
                                    Console.ResetColor();
                                }

                                bool idTrovatoModifica = false;

                                foreach (var noleggio in veicolo.Noleggi)
                                {
                                    if (noleggio.Id == idDaModificare)
                                    {
                                        int idModificato;
                                        DateTime dataInizioModificato;
                                        TimeSpan giorniDiNoleggioModificato;

                                        Console.WriteLine("Inserire la targa");
                                        while (!int.TryParse(Console.ReadLine(), out idModificato))
                                        {
                                            Console.ForegroundColor = ConsoleColor.Red;
                                            Console.WriteLine("\nERRORE: ID NON VALIDO.");
                                            Console.ResetColor();
                                        }

                                        Console.WriteLine("Inserire la data d'inizio.");
                                        while (!DateTime.TryParse(Console.ReadLine(), out dataInizioModificato))
                                        {
                                            Console.ForegroundColor = ConsoleColor.Red;
                                            Console.WriteLine("\nERRORE: DATA D'INIZIO NON VALIDO.");
                                            Console.ResetColor();
                                        }

                                        Console.WriteLine("Inserire i giorni di noleggio");
                                        while (!TimeSpan.TryParse(Console.ReadLine(), out giorniDiNoleggioModificato))
                                        {
                                            Console.ForegroundColor = ConsoleColor.Red;
                                            Console.WriteLine("\nERRORE: GIORNI DI NOLEGGIO NON VALIDI.");
                                            Console.ResetColor();
                                        }

                                        int sceltaModCliente = -1;

                                        Console.WriteLine("Modificare cliente? (1 = Si, 0 = No)");

                                        while (!int.TryParse(Console.ReadLine(), out sceltaModCliente))
                                        {
                                            Console.ForegroundColor = ConsoleColor.Red;
                                            Console.WriteLine("\nERRORE: SCELTA NON VALIDA.");
                                            Console.ResetColor();
                                        }

                                        if (sceltaModCliente == 1)
                                        {
                                            Console.WriteLine("\n| Inserire informazioni del cliente\n");
                                            Console.WriteLine("Inserire nome del cliente");
                                            nomeClienteModificato = Console.ReadLine();
                                            Console.WriteLine("Inserire cognome cliente");
                                            cognomeClienteModificato = Console.ReadLine();
                                            Console.WriteLine("Inserire codice fiscale del cliente");
                                            codiceFiscaleClienteModificato = Console.ReadLine();

                                            noleggio.Cliente.Nome = nomeClienteModificato;
                                            noleggio.Cliente.Cognome = cognomeClienteModificato;
                                            noleggio.Cliente.CodiceFiscale = codiceFiscaleClienteModificato;
                                        }

                                        noleggio.Id = idModificato;
                                        noleggio.DataInizio = dataInizioModificato;
                                        noleggio.GiorniDiNoleggio = giorniDiNoleggioModificato;

                                        Console.ForegroundColor = ConsoleColor.Green;
                                        Console.WriteLine("\n-Modifica compiuta con successo!-\n");
                                        Console.ResetColor();

                                        idTrovatoModifica = true;

                                        break;
                                    }
                                }

                                if (!idTrovatoModifica)
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("\nERRORE: ID NON PRESENTE IN LISTA.\n");
                                    Console.ResetColor();
                                }

                                break;

                            case 4:

                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine();
                                Console.WriteLine("----Elenco Noleggi----".PadLeft((Console.WindowWidth / 2) + 9));
                                Console.ResetColor();

                                if (veicolo.Noleggi.Count == 0)
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("\nERRORE: NESSUN NOLEGGIO PRESENTE IN LISTA.\n");
                                    Console.ResetColor();

                                    continue;
                                }

                                Console.WriteLine();
                                Console.WriteLine(veicolo.GetDettagliNoleggiVeicolo());
                                Console.WriteLine();

                                break;

                        }
                    }

                    break;
                }
            }

            break;

        case 6:

            if (gestoreNoleggi.Veicoli.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nERRORE: NESSUN VEICOLO PRESENTE IN LISTA.\n");
                Console.ResetColor();

                continue;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine("----Dettagli Noleggi Dalla Targa----".PadLeft((Console.WindowWidth / 2) + 9));
            Console.ResetColor();

            targaTrovata = false;
            string targaVeicoloElencoNoleggi;

            Console.WriteLine("\n| Inserire la targa dell'auto");
            targaVeicoloElencoNoleggi = Console.ReadLine();

            try
            {
                Console.WriteLine($"gestoreNoleggi.GetElencoNoleggiFromTarga(targaVeicoloElencoNoleggi");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n" + ex.Message + "\n");
                Console.ResetColor();
            }

            Console.WriteLine();

            break;

        case 7:

            if (gestoreNoleggi.Veicoli.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nERRORE: NESSUN VEICOLO PRESENTE IN LISTA.\n");
                Console.ResetColor();

                continue;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine("----Dettagli Noleggi Dalla Targa----".PadLeft((Console.WindowWidth / 2) + 9));
            Console.ResetColor();

            string codiceFiscaleClienteElencoNoleggi;

            Console.WriteLine("\n| Inserire il codice fiscale del cliente");
            codiceFiscaleClienteElencoNoleggi = Console.ReadLine();

            try
            {
                Console.WriteLine($"{gestoreNoleggi.GetElencoNoleggiFromCodiceFiscale(codiceFiscaleClienteElencoNoleggi)}");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n" + ex.Message);
                Console.ResetColor();
            }

            Console.WriteLine();

            break;

        case 8:

            if (gestoreNoleggi.Veicoli.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nERRORE: NESSUN VEICOLO PRESENTE IN LISTA.\n");
                Console.ResetColor();

                continue;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine("----Totale Prezzo Noleggio Di Un Veicolo----".PadLeft((Console.WindowWidth / 2) + 9));
            Console.ResetColor();

            string targaVeicoloTotaleNoleggi;

            Console.WriteLine("\n| Inserire la targa del veicolo");
            targaVeicoloTotaleNoleggi = Console.ReadLine();

            try
            {
                Console.WriteLine($"{gestoreNoleggi.TotaleInEuroNoleggiFromTarga(targaVeicoloTotaleNoleggi)}");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n" + ex.Message);
                Console.ResetColor();
            }

            Console.WriteLine();

            break;

        case 9:

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine("----Totale Prezzo Noleggio Di Un Cliente----".PadLeft((Console.WindowWidth / 2) + 9));
            Console.ResetColor();

            if (gestoreNoleggi.Veicoli.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nERRORE: NESSUN VEICOLO PRESENTE IN LISTA.\n");
                Console.ResetColor();

                continue;
            }

            string codiceFiscaleTotaleNoleggi;

            Console.WriteLine("\n| Inserire il codice fiscale del cliente");
            codiceFiscaleTotaleNoleggi = Console.ReadLine();

            try
            {
                Console.WriteLine($"{gestoreNoleggi.TotaleInEuroNoleggiFromCodiceFiscale(codiceFiscaleTotaleNoleggi)}");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n" + ex.Message);
                Console.ResetColor();
            }

            Console.WriteLine();

            break;

        case 10:

            using (StreamWriter sw = new StreamWriter(filePath1))
            {
                foreach (var veicolo in gestoreNoleggi.Veicoli)
                {
                    sw.WriteLine(veicolo.ToString());
                }
            }

            using (StreamWriter sw = new StreamWriter(filePath2))
            {
                foreach (var veicolo in gestoreNoleggi.Veicoli)
                {
                    foreach (var noleggio in veicolo.Noleggi)
                    {
                        sw.WriteLine(veicolo.GetDettagliNoleggiVeicolo());
                    }
                }
            }

            using (StreamWriter sw = new StreamWriter(filePath3))
            {
                foreach (var cliente in gestoreNoleggi.Clienti)
                {
                    sw.WriteLine(cliente.ToString());
                }
            }

            break;

        case 11:

            Console.WriteLine("\nInserisci il percorso completo del file veicoli:");
            string path1 = Console.ReadLine();

            Console.WriteLine("Inserisci il percorso completo del file noleggi:");
            string path2 = Console.ReadLine();

            Console.WriteLine("Inserisci il percorso completo del file clienti:");
            string path3 = Console.ReadLine();

            if (File.Exists(path1) && File.Exists(path2) && File.Exists(path3))
            {
                File.WriteAllText(filePath1, string.Empty);
                File.WriteAllText(filePath2, string.Empty);
                File.WriteAllText(filePath3, string.Empty);

                string contenuto1 = File.ReadAllText(path1);
                File.WriteAllText(filePath1, contenuto1);

                string contenuto2 = File.ReadAllText(path2);
                File.WriteAllText(filePath2, contenuto2);
                Console.WriteLine("\n-File caricato correttamente!-\n");

                string contenuto3 = File.ReadAllText(path3);
                File.WriteAllText(filePath3, contenuto3);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nERRORE: UNO DEI FILE NON ESISTE.\n");
                Console.ResetColor();
            }

            break;

    }
}
