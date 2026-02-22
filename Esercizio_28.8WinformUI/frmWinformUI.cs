using Esercizio_28._8Library;
using System.IO;
using System.Drawing.Text;
using System.Runtime.InteropServices.ObjectiveC;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Text;
using System.Reflection.Metadata.Ecma335;

namespace Esercizio_28._8WinformUI
{
    public partial class fmrWinformUI : Form
    {
        public fmrWinformUI()
        {
            InitializeComponent();
        }

        private GestoreNoleggi gestoreNoleggi;
        private Veicolo veicoloModifica;
        private Noleggio noleggioModifica;
        private Cliente clienteModifica;

        private void fmrWinformUI_Load(object sender, EventArgs e)
        {
            gestoreNoleggi = new GestoreNoleggi();

            lblTitolo.Text = "GESTORE NOLEGGI";
            lblTitolo.Left = this.Width / 2 - lblTitolo.Width / 2;

            cmbSelezioneMenu.Items.Add("Veicoli");
            cmbSelezioneMenu.Items.Add("Clienti");
            cmbSelezioneMenu.SelectedIndex = 0;
            cmbSelezioneMenu.Left = this.ClientSize.Width / 2 - cmbSelezioneMenu.Width / 2;

            cmbTipoVeicolo.Items.Add("Automobile");
            cmbTipoVeicolo.Items.Add("Furgone");
        }

        private void fmrWinformUI_SizeChanged(object sender, EventArgs e)
        {
            pnlTitolo.Width = this.Width;
            lblTitolo.Left = this.Width / 2 - lblTitolo.Width / 2;
            cmbSelezioneMenu.Left = this.Width / 2 - cmbSelezioneMenu.Width / 2;
        }

        private void cmbSelezioneMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstElenco.Items.Clear();
            lstDettagliSelezione.Items.Clear();
            lstElencoNoleggi.Items.Clear();

            if (cmbSelezioneMenu.SelectedIndex == 0)
            {
                lstElencoNoleggi.Enabled = true;
                btnMenuAggiuntaNoleggio.Enabled = true;
                btnEliminaNoleggio.Enabled = true;
                btnMenuModificaNoleggioSelezionato.Enabled = true;

                if (gestoreNoleggi.Veicoli.Count > 0)
                {
                    foreach (var veicolo in gestoreNoleggi.Veicoli)
                    {
                        lstElenco.Items.Add(veicolo.Targa);
                    }
                    cmbClienteAggiuntaNoleggio.Enabled = true;
                }
            }

            else
            {
                lstElencoNoleggi.Enabled = false;
                btnMenuAggiuntaNoleggio.Enabled = false;
                btnEliminaNoleggio.Enabled = false;
                btnMenuModificaNoleggioSelezionato.Enabled = false;

                if (gestoreNoleggi.Clienti.Count > 0)
                {
                    foreach (var cliente in gestoreNoleggi.Clienti)
                    {
                        lstElenco.Items.Add(cliente.CodiceFiscale);
                    }
                    cmbClienteAggiuntaNoleggio.Enabled = false;
                }
            }

            lstElenco.SelectedIndex = -1;
        }

        private void btnMenuAggiunta_Click(object sender, EventArgs e)
        {
            if (cmbSelezioneMenu.SelectedIndex == 0)
            {
                VaiMenuAggiungiVeicolo();
            }
            else
            {
                VaiMenuAggiungiCliente();
            }
        }

        private void btnElimina_Click(object sender, EventArgs e)
        {
            string tipo = (cmbSelezioneMenu.SelectedIndex == 0) ? "veicolo" : "cliente";

            if (lstElenco.Items.Count == 0)
            {
                MessageBox.Show($"Nessun {tipo} presente in lista", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lstElenco.SelectedIndex == -1)
            {
                MessageBox.Show($"Nessun {tipo} selezionato", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (tipo == "veicolo")
            {
                string targaVeicoloDaEliminare = lstElenco.SelectedItem.ToString();
                Veicolo veicoloDaEliminare = null;

                foreach (var veicolo in gestoreNoleggi.Veicoli)
                {
                    if (veicolo.Targa == targaVeicoloDaEliminare)
                    {
                        veicoloDaEliminare = veicolo;
                        veicolo.Noleggi.Clear();
                    }
                }

                lstElenco.Items.RemoveAt(lstElenco.SelectedIndex);
                gestoreNoleggi.Veicoli.Remove(veicoloDaEliminare);
                tipo = null;
            }
            else
            {
                string codiceFiscaleVeicoloDaEliminare = lstElenco.SelectedItem.ToString();
                Cliente clienteDaEliminare = null;

                foreach (var cliente in gestoreNoleggi.Clienti)
                {
                    if (cliente.CodiceFiscale == codiceFiscaleVeicoloDaEliminare)
                        clienteDaEliminare = cliente;
                }

                foreach (var veicolo in gestoreNoleggi.Veicoli)
                {
                    for (int i = 0; i < veicolo.Noleggi.Count; i++)
                    {
                        if (veicolo.Noleggi[i].Cliente.CodiceFiscale == clienteDaEliminare.CodiceFiscale)
                            veicolo.Noleggi.Remove(veicolo.Noleggi[i]);
                    }
                }

                gestoreNoleggi.Clienti.Remove(clienteDaEliminare);
                cmbClienteAggiuntaNoleggio.Items.RemoveAt(lstElenco.SelectedIndex);
                lstElenco.Items.RemoveAt(lstElenco.SelectedIndex);
                tipo = null;
                clienteDaEliminare = null;
            }
        }

        private void lstElenco_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstDettagliSelezione.Items.Clear();
            lstElencoNoleggi.Items.Clear();

            if (lstElenco.SelectedIndex > -1)
            {
                if (cmbSelezioneMenu.SelectedIndex == 0)
                {
                    string targaVeicoloDaTrovare = lstElenco.SelectedItem.ToString();

                    foreach (var veicolo in gestoreNoleggi.Veicoli)
                    {
                        if (veicolo.Targa == targaVeicoloDaTrovare)
                        {
                            lstDettagliSelezione.Items.Add(veicolo.ToString());

                            if (veicolo.Noleggi.Count > 0)
                            {
                                foreach (var noleggio in veicolo.Noleggi)
                                    lstElencoNoleggi.Items.Add(noleggio.ToString());
                            }
                            break;
                        }
                    }
                }
                else
                {
                    string codiceFiscaleVeicoloDaTrovare = lstElenco.SelectedItem.ToString();

                    foreach (var cliente in gestoreNoleggi.Clienti)
                    {
                        if (cliente.CodiceFiscale == codiceFiscaleVeicoloDaTrovare)
                            lstDettagliSelezione.Items.Add(cliente.ToString());
                    }

                    foreach (var veicolo in gestoreNoleggi.Veicoli)
                    {
                        if (veicolo.Noleggi.Count > 0)
                        {
                            foreach (var noleggio in veicolo.Noleggi)
                            {
                                if (noleggio.Cliente.CodiceFiscale == codiceFiscaleVeicoloDaTrovare)
                                    lstElencoNoleggi.Items.Add(noleggio.ToString());
                            }
                        }
                    }
                }
            }
        }

        private void btnMenuModificaSelezionato_Click(object sender, EventArgs e)
        {
            string tipo = (cmbSelezioneMenu.SelectedIndex == 0) ? "veicolo" : "cliente";

            if (lstElenco.Items.Count == 0)
            {
                MessageBox.Show($"Nessun {tipo} presente in lista", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lstElenco.SelectedIndex == -1)
            {
                MessageBox.Show($"Nessun {tipo} selezionato", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (tipo == "veicolo")
            {
                VaiMenuModificaVeicolo();

                List<string> datiVeicoloDaModificare = lstDettagliSelezione.Items[0].ToString().Split(';').ToList<string>();

                if (datiVeicoloDaModificare[0] == "Automobile")
                    cmbTipoVeicolo.SelectedIndex = 0;
                else
                    cmbTipoVeicolo.SelectedIndex = 1;

                txtTarga.Text = datiVeicoloDaModificare[1];
                txtModello.Text = datiVeicoloDaModificare[2];
                txtTariffaGiornaliera.Text = datiVeicoloDaModificare[3];
                txtCaratteristicaVeicolo.Text = datiVeicoloDaModificare[4];

                foreach (var veicolo in gestoreNoleggi.Veicoli)
                {
                    if (veicolo.Targa == txtTarga.Text)
                        veicoloModifica = veicolo;
                }
            }
            else
            {
                VaiMenuModificaCliente();

                List<string> datiClienteDaModificare = lstDettagliSelezione.Items[0].ToString().Split(';').ToList<string>();

                txtNome.Text = datiClienteDaModificare[0];
                txtCognome.Text = datiClienteDaModificare[1];
                txtCodiceFiscale.Text = datiClienteDaModificare[2];

                foreach (var cliente in gestoreNoleggi.Clienti)
                {
                    if (cliente.CodiceFiscale == txtCodiceFiscale.Text)
                        clienteModifica = cliente;
                }
            }
        }

        private void btnMenuAggiuntaNoleggio_Click(object sender, EventArgs e)
        {

            string tipo = (cmbSelezioneMenu.SelectedIndex == 0) ? "veicolo" : "cliente";

            if (gestoreNoleggi.Veicoli.Count == 0)
            {
                MessageBox.Show($"Aggiungere un veicolo per aggiungere un noleggio", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (gestoreNoleggi.Clienti.Count == 0)
            {
                MessageBox.Show($"Aggiungere un cliente per aggiungere un noleggio", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lstElenco.SelectedIndex == -1)
            {
                MessageBox.Show($"Selzionare un veicolo per aggiungere un noleggio", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            VaiMenuAggiungiNoleggio();
        }

        private void btnEliminaNoleggio_Click(object sender, EventArgs e)
        {
            string tipo = (cmbSelezioneMenu.SelectedIndex == 0) ? "veicolo" : "cliente";

            if (lstElenco.SelectedIndex == -1)
            {
                MessageBox.Show($"Nessun {tipo} selezionato", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lstElencoNoleggi.Items.Count == 0)
            {
                MessageBox.Show($"Nessun noleggio nel {tipo} selezionato", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lstElencoNoleggi.SelectedIndex == -1)
            {
                MessageBox.Show($"Nessun noleggio selezionato", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (tipo == "veicolo")
            {
                string targaVeicoloConNoleggio = lstElenco.SelectedItem.ToString();

                foreach (var veicolo in gestoreNoleggi.Veicoli)
                {
                    if (veicolo.Targa == targaVeicoloConNoleggio)
                        veicolo.Noleggi.RemoveAt(lstElencoNoleggi.SelectedIndex);
                }

                targaVeicoloConNoleggio = null;
            }
            else
            {
                bool noleggioTrovato = true;

                string codiceFiscaleClienteSelezionato = lstElenco.SelectedItem.ToString();

                Veicolo veicoloConNoleggio = null;
                int pos = 0;

                List<string> datiNoleggioDaEliminare = lstElencoNoleggi.SelectedItem.ToString().Split(';').ToList<string>();
                int idNoleggioDaEliminare = int.Parse(datiNoleggioDaEliminare[1]);

                foreach (var veicolo in gestoreNoleggi.Veicoli)
                {
                    for (int i = 0; i < veicolo.Noleggi.Count; i++)
                    {
                        if (veicolo.Noleggi[i].Id == idNoleggioDaEliminare
                            && veicolo.Noleggi[i].Cliente.CodiceFiscale == codiceFiscaleClienteSelezionato)
                        {
                            veicolo.Noleggi[i] = null;
                            veicoloConNoleggio = veicolo;
                            pos = i;
                            noleggioTrovato = true;
                            break;
                        }
                    }

                    if (noleggioTrovato)
                        break;
                }

                datiNoleggioDaEliminare = null;
                veicoloConNoleggio.Noleggi.RemoveAt(pos);
            }

            tipo = null;
            lstElencoNoleggi.Items.RemoveAt(lstElencoNoleggi.SelectedIndex);
        }

        private void btnMenuModificaNoleggioSelezionato_Click(object sender, EventArgs e)
        {

            string tipo = (cmbSelezioneMenu.SelectedIndex == 0) ? "veicolo" : "cliente";

            if (lstElenco.Items.Count == 0)
            {
                MessageBox.Show($"Nessun {tipo} presente in lista", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lstElenco.SelectedIndex == -1)
            {
                MessageBox.Show($"Nessun {tipo} selezionato", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lstElencoNoleggi.SelectedIndex == -1)
            {
                MessageBox.Show($"Nessun noleggio selezionato", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            VaiMenuModificaNoleggio();

            List<string> datiNoleggioDaModificare = lstElencoNoleggi.Items[0].ToString().Split(';').ToList<string>();

            int pos = 0;

            for (int i = 0; i < gestoreNoleggi.Clienti.Count; i++)
            {
                if (gestoreNoleggi.Clienti[i].CodiceFiscale == datiNoleggioDaModificare[0])
                {
                    pos = i;
                    break;
                }
            }

            cmbClienteAggiuntaNoleggio.SelectedIndex = pos;
            txtId.Text = datiNoleggioDaModificare[1];
            dtpDataDiInizio.Text = datiNoleggioDaModificare[2];
            txtGiorniNoleggio.Text = datiNoleggioDaModificare[3];
            txtCosto.Text = datiNoleggioDaModificare[4];

            foreach (var veicolo in gestoreNoleggi.Veicoli)
            {
                if (veicolo.Noleggi.Count > 0)
                {
                    foreach (var noleggio in veicolo.Noleggi)
                    {
                        if (noleggio.Id == int.Parse(txtId.Text)
                            && noleggio.Cliente.CodiceFiscale == gestoreNoleggi.Clienti[pos].CodiceFiscale)
                            noleggioModifica = noleggio;
                    }
                }
            }
        }

        private void btnSalvaCSV_Click(object sender, EventArgs e)
        {
            string tipo = (cmbSelezioneMenu.SelectedIndex == 0) ? "veicoli" : "clienti";

            if(lstElenco.Items.Count == 0)
            {
                MessageBox.Show($"Impossibile salvare: lista vuota", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var elencoSalva = new List<string>();
            string percorsoDownload = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            string nomeFile = $"{tipo}.csv";
            string percorsoCompleto = Path.Combine(percorsoDownload, nomeFile);

            if (tipo == "veicoli")
            {
                foreach (var veicolo in gestoreNoleggi.Veicoli)
                    elencoSalva.Add(veicolo.ToString());
            }
            else
            {
                foreach (var cliente in gestoreNoleggi.Clienti)
                    elencoSalva.Add(cliente.ToString());
            }

            if (!File.Exists(percorsoCompleto))
            {
                File.WriteAllLines(percorsoCompleto, elencoSalva);
                return;
            }

            File.WriteAllLines(percorsoCompleto, elencoSalva);
        }

        private void btnCaricaCSV_Click(object sender, EventArgs e)
        {
            string tipo = (cmbSelezioneMenu.SelectedIndex == 0) ? "veicoli" : "clienti";

            var elencoCarica = new List<string>();
            string percorsoDownload = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            string nomeFile = $"{tipo}.csv";
            string percorsoCompleto = Path.Combine(percorsoDownload, nomeFile);

            int righeFile = File.ReadLines(percorsoCompleto).Count() - 1;

            if (!File.Exists(percorsoCompleto))
            {
                MessageBox.Show($"Impossibile caricare: file non esistente", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (tipo == "veicoli")
            {
                gestoreNoleggi.Veicoli = null;
                var righeDati = File.ReadLines(percorsoCompleto);
                string targa = "";
                string modello = "";
                decimal tariffaGiornaliera = 0;
                int numeroPosti = 0;
                double capacitaDiCarico = 0;

                foreach (string riga in righeDati)
                {
                    if (string.IsNullOrWhiteSpace(riga)) continue;

                    string[] parti = riga.Split(';');

                    targa = parti[1];
                    modello = parti[2];
                    tariffaGiornaliera = decimal.Parse(parti[3]);

                    if (parti[0] == "Automobile") 
                    {
                        numeroPosti = int.Parse(parti[4]);
                        gestoreNoleggi.Veicoli.Add(new Automobile(targa, modello, tariffaGiornaliera, numeroPosti));
                    }
                    else 
                    {
                        capacitaDiCarico = double.Parse(parti[4]);
                        gestoreNoleggi.Veicoli.Add(new Furgone(targa, modello, tariffaGiornaliera, capacitaDiCarico));
                    }
                    
                    elencoCarica.Add(targa);
                }

                lstElenco.Items.AddRange(elencoCarica);
            }
            else
            {
                gestoreNoleggi.Clienti = null;
                var righeDati = File.ReadLines(percorsoCompleto);
                string nome = "";
                string cognome = "";
                string codiceFiscale = "";

                foreach (string riga in righeDati)
                {
                    if (string.IsNullOrWhiteSpace(riga)) continue;

                    string[] parti = riga.Split(';');

                    nome = parti[0];
                    cognome = parti[1];
                    codiceFiscale = parti[2];

                    gestoreNoleggi.Clienti.Add(new Cliente(nome, cognome, codiceFiscale));

                    elencoCarica.Add(codiceFiscale);
                }

                lstElenco.Items.AddRange(elencoCarica);
            }
        }

        private void cmbTipoVeicolo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipoVeicolo.SelectedItem == "Automobile")
                lblCaratteristicaVeicolo.Text = "NUMERO POSTI";

            if (cmbTipoVeicolo.SelectedItem == "Furgone")
                lblCaratteristicaVeicolo.Text = "CAPACITA CARICO";

            txtCaratteristicaVeicolo.Enabled = true;
        }

        private void btnAggiungi_Click(object sender, EventArgs e)
        {
            switch (lblTitolo.Text)
            {
                case "AGGIUNGI VEICOLO":
                    Veicolo veicoloAggiunto = null;

                    int numeroPosti = 0;
                    double capacitaDiCarico = 0;
                    decimal tariffaGiornaliera;

                    if (string.IsNullOrEmpty(txtTarga.Text) || string.IsNullOrEmpty(txtModello.Text)
                        || string.IsNullOrEmpty(txtTariffaGiornaliera.Text))
                    {
                        MessageBox.Show("Dati inseriti non validi", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!txtCaratteristicaVeicolo.Enabled)
                    {
                        MessageBox.Show("Tipo di veicolo non selezionato", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (cmbTipoVeicolo.SelectedItem == "Automobile" && !int.TryParse(txtCaratteristicaVeicolo.Text, out numeroPosti))
                    {
                        MessageBox.Show("Numero di posti non valido", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (cmbTipoVeicolo.SelectedItem == "Furgone" && !double.TryParse(txtCaratteristicaVeicolo.Text, out capacitaDiCarico))
                    {
                        MessageBox.Show("Capacita' di carico non valida", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!decimal.TryParse(txtTariffaGiornaliera.Text, out tariffaGiornaliera))
                    {
                        MessageBox.Show("Tariffa giornaliera non valida", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (gestoreNoleggi.Veicoli.Count > 0)
                    {
                        foreach (var veicolo in gestoreNoleggi.Veicoli)
                        {
                            if (veicolo.Targa == txtTarga.Text)
                            {
                                MessageBox.Show("Veicolo gia' presente in elenco", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                    }

                    if (cmbTipoVeicolo.SelectedItem == "Automobile")
                    {
                        veicoloAggiunto = new Automobile(txtTarga.Text, txtModello.Text, tariffaGiornaliera, numeroPosti);
                    }

                    if (cmbTipoVeicolo.SelectedItem == "Furgone")
                    {
                        veicoloAggiunto = new Furgone(txtTarga.Text, txtModello.Text, tariffaGiornaliera, capacitaDiCarico);
                    }

                    gestoreNoleggi.Veicoli.Add(veicoloAggiunto);
                    lstElenco.Items.Add(veicoloAggiunto.Targa);

                    VaiMenuPrincipaleDaAggiungiVeicolo();

                    break;

                case "AGGIUNGI CLIENTE":

                    string nome;
                    string cognome;
                    string codiceFiscale;

                    if (string.IsNullOrEmpty(txtNome.Text))
                    {
                        MessageBox.Show("Nome non valido", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (string.IsNullOrEmpty(txtCognome.Text))
                    {
                        MessageBox.Show("Cognome non valido", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (string.IsNullOrEmpty(txtCodiceFiscale.Text))
                    {
                        MessageBox.Show("Codice fiscale non valido", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    nome = txtNome.Text;
                    cognome = txtCognome.Text;
                    codiceFiscale = txtCodiceFiscale.Text;



                    foreach (var cliente in gestoreNoleggi.Clienti)
                    {
                        if (cliente.CodiceFiscale == codiceFiscale)
                        {
                            MessageBox.Show("Cliente gia' presente in lista", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    var clienteAggiunto = new Cliente(nome, cognome, codiceFiscale);

                    gestoreNoleggi.Clienti.Add(clienteAggiunto);
                    lstElenco.Items.Add(clienteAggiunto.CodiceFiscale);

                    cmbClienteAggiuntaNoleggio.Items.Add(clienteAggiunto);

                    VaiMenuPrincipaleDaAggiungiCliente();

                    break;
                case "AGGIUNGI NOLEGGIO":

                    Noleggio noleggioAggiunto = null;
                    Cliente clienteDelNoleggio = null;

                    int id;
                    float costo;
                    TimeSpan giorniNoleggio;

                    if (string.IsNullOrEmpty(txtId.Text) || !int.TryParse(txtId.Text, out id))
                    {
                        MessageBox.Show("Id non valido", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (string.IsNullOrEmpty(txtCosto.Text) || !float.TryParse((txtCosto.Text), out costo))
                    {
                        MessageBox.Show("Costo non valido", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (string.IsNullOrEmpty(txtGiorniNoleggio.Text) || !TimeSpan.TryParse(txtGiorniNoleggio.Text, out giorniNoleggio))
                    {
                        MessageBox.Show("Giorni di noleggio non validi", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (cmbClienteAggiuntaNoleggio.SelectedIndex == -1)
                    {
                        MessageBox.Show("Selezionare un cliente", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    clienteDelNoleggio = Cliente.Parse(cmbClienteAggiuntaNoleggio.SelectedItem.ToString());

                    noleggioAggiunto = new Noleggio(id, costo, DateTime.Parse(dtpDataDiInizio.Text), giorniNoleggio, clienteDelNoleggio);

                    foreach (var noleggio in gestoreNoleggi.Veicoli[lstElenco.SelectedIndex].Noleggi)
                    {
                        if (noleggio.Id == noleggioAggiunto.Id
                            && noleggio.Cliente.CodiceFiscale == noleggio.Cliente.CodiceFiscale)
                        {
                            MessageBox.Show("Noleggio gia' presente nella lista del veicolo", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    gestoreNoleggi.Veicoli[lstElenco.SelectedIndex].Noleggi.Add(noleggioAggiunto);
                    lstElenco.SelectedIndex = -1;
                    clienteDelNoleggio = null;


                    VaiMenuPrincipaleDaAggiungiNoleggio();
                    break;
            }
        }

        private void btnAnnulla_Click(object sender, EventArgs e)
        {
            switch (lblTitolo.Text)
            {
                case "AGGIUNGI VEICOLO":
                    VaiMenuPrincipaleDaAggiungiVeicolo();
                    break;

                case "AGGIUNGI CLIENTE":
                    VaiMenuPrincipaleDaAggiungiCliente();
                    break;

                case "AGGIUNGI NOLEGGIO":
                    VaiMenuPrincipaleDaAggiungiNoleggio();
                    break;
                case "MODIFICA VEICOLO":
                    VaiMenuPrincipaleDaModificaVeicolo();
                    break;
                case "MODIFICA CLIENTE":
                    VaiMenuPrincipaleDaModificaCliente();
                    break;
                case "MODIFICA NOLEGGIO":
                    VaiMenuPrincipaleDaModificaNoleggio();
                    break;
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            switch (lblTitolo.Text)
            {
                case "MODIFICA VEICOLO":
                    Veicolo veicoloAggiunto = null;

                    int numeroPosti = 0;
                    double capacitaDiCarico = 0;
                    decimal tariffaGiornaliera;

                    if (string.IsNullOrEmpty(txtTarga.Text) || string.IsNullOrEmpty(txtModello.Text)
                        || string.IsNullOrEmpty(txtTariffaGiornaliera.Text))
                    {
                        MessageBox.Show("Dati inseriti non validi", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (cmbTipoVeicolo.SelectedItem == "Automobile" && !int.TryParse(txtCaratteristicaVeicolo.Text, out numeroPosti))
                    {
                        MessageBox.Show("Numero di posti non valido", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (cmbTipoVeicolo.SelectedItem == "Furgone" && !double.TryParse(txtCaratteristicaVeicolo.Text, out capacitaDiCarico))
                    {
                        MessageBox.Show("Capacita' di carico non valida", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!decimal.TryParse(txtTariffaGiornaliera.Text, out tariffaGiornaliera))
                    {
                        MessageBox.Show("Tariffa giornaliera non valida", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int indexVeicoloDaModificare = 0;

                    foreach (var veicolo in gestoreNoleggi.Veicoli)
                    {
                        if (veicolo == veicoloModifica)
                        {
                            indexVeicoloDaModificare = gestoreNoleggi.Veicoli.IndexOf(veicolo);
                            break;
                        }
                    }

                    lstElenco.Items[indexVeicoloDaModificare] = txtTarga.Text;
                    gestoreNoleggi.Veicoli[indexVeicoloDaModificare] = null;

                    if (cmbTipoVeicolo.SelectedItem == "Automobile")
                        gestoreNoleggi.Veicoli[indexVeicoloDaModificare] = new Automobile(txtTarga.Text, txtModello.Text, tariffaGiornaliera, numeroPosti);

                    else
                        gestoreNoleggi.Veicoli[indexVeicoloDaModificare] = new Furgone(txtTarga.Text, txtModello.Text, tariffaGiornaliera, capacitaDiCarico);

                    VaiMenuPrincipaleDaModificaVeicolo();
                    break;
                case "MODIFICA CLIENTE":

                    string nomeModificato;
                    string cognomeModificato;
                    string codiceFiscaleModificato;

                    if (string.IsNullOrEmpty(txtNome.Text))
                    {
                        MessageBox.Show("Nome non valido", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (string.IsNullOrEmpty(txtCognome.Text))
                    {
                        MessageBox.Show("Cognome non valido", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (string.IsNullOrEmpty(txtCodiceFiscale.Text))
                    {
                        MessageBox.Show("Codice fiscale non valido", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    nomeModificato = txtNome.Text;
                    cognomeModificato = txtCognome.Text;
                    codiceFiscaleModificato = txtCodiceFiscale.Text;

                    int indexClienteDaModificare = 0;

                    foreach (var cliente in gestoreNoleggi.Clienti)
                    {
                        if (cliente == clienteModifica)
                            indexClienteDaModificare = gestoreNoleggi.Clienti.IndexOf(cliente);
                    }

                    gestoreNoleggi.Clienti[indexClienteDaModificare] = null;
                    gestoreNoleggi.Clienti[indexClienteDaModificare] = new Cliente(nomeModificato, cognomeModificato, codiceFiscaleModificato);
                    lstElenco.Items[indexClienteDaModificare] = gestoreNoleggi.Clienti[indexClienteDaModificare].CodiceFiscale;

                    VaiMenuPrincipaleDaModificaCliente();

                    break;
                case "MODIFICA NOLEGGIO":

                    int idModificato;
                    float costoModificato;
                    TimeSpan giorniNoleggioModificato;
                    Cliente clienteDelNoleggioModificato;

                    if (string.IsNullOrEmpty(txtId.Text) || !int.TryParse(txtId.Text, out idModificato))
                    {
                        MessageBox.Show("Id non valido", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (string.IsNullOrEmpty(txtCosto.Text) || !float.TryParse((txtCosto.Text), out costoModificato))
                    {
                        MessageBox.Show("Costo non valido", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (string.IsNullOrEmpty(txtGiorniNoleggio.Text) || !TimeSpan.TryParse(txtGiorniNoleggio.Text, out giorniNoleggioModificato))
                    {
                        MessageBox.Show("Giorni di noleggio non validi", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (cmbClienteAggiuntaNoleggio.SelectedIndex == -1)
                    {
                        MessageBox.Show("Selezionare un cliente", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int indexNoleggioDaModificare = 0;
                    int posVeicolo = 0;

                    foreach (var veicolo in gestoreNoleggi.Veicoli)
                    {
                        if (veicolo.Noleggi.Count > 0)
                        {
                            foreach (var noleggio in veicolo.Noleggi)
                            {
                                if (noleggio == noleggioModifica)
                                {
                                    posVeicolo = gestoreNoleggi.Veicoli.IndexOf(veicolo);
                                    indexNoleggioDaModificare = veicolo.Noleggi.IndexOf(noleggio);
                                    break;
                                }
                            }
                        }
                    }

                    clienteDelNoleggioModificato = Cliente.Parse(cmbClienteAggiuntaNoleggio.SelectedItem.ToString());

                    gestoreNoleggi.Veicoli[posVeicolo].Noleggi[indexNoleggioDaModificare] = null;
                    gestoreNoleggi.Veicoli[posVeicolo].Noleggi[indexNoleggioDaModificare] = new Noleggio(idModificato, costoModificato, DateTime.Parse(dtpDataDiInizio.Text), giorniNoleggioModificato, clienteDelNoleggioModificato);

                    VaiMenuPrincipaleDaModificaNoleggio();

                    break;
            }
        }

        private void VaiMenuAggiungiVeicolo()
        {
            lblDettagliVeicolo.Visible = !lblDettagliVeicolo.Visible;
            lblCategoria.Visible = !lblCategoria.Visible;
            lblTarga.Visible = !lblTarga.Visible;
            lblModello.Visible = !lblModello.Visible;
            lblCaratteristicaVeicolo.Visible = !lblCaratteristicaVeicolo.Visible;
            lblTipoVeicolo.Visible = !lblTipoVeicolo.Visible;
            lblTariffaGiornaliera.Visible = !lblTariffaGiornaliera.Visible;

            pnlDettagliVeicolo.Visible = !pnlDettagliVeicolo.Visible;
            pnlCategoria.Visible = !pnlCategoria.Visible;

            txtTarga.Visible = !txtTarga.Visible;
            txtModello.Visible = !txtModello.Visible;
            txtCaratteristicaVeicolo.Text = "";
            txtCaratteristicaVeicolo.Enabled = false;
            txtCaratteristicaVeicolo.Visible = !txtCaratteristicaVeicolo.Visible;
            txtTariffaGiornaliera.Visible = !txtTariffaGiornaliera.Visible;

            cmbTipoVeicolo.SelectedIndex = -1;
            cmbTipoVeicolo.Visible = !cmbTipoVeicolo.Visible;

            btnAggiungi.Visible = !btnAggiungi.Visible;
            btnAnnulla.Visible = !btnAnnulla.Visible;


            lblTitolo.Text = "AGGIUNGI VEICOLO";

            cmbSelezioneMenu.Visible = !cmbSelezioneMenu.Visible;

            btnMenuAggiunta.Visible = !btnMenuAggiunta.Visible;
            btnElimina.Visible = !btnElimina.Visible;
            btnMenuModificaSelezionato.Visible = !btnMenuModificaSelezionato.Visible;
            btnMenuAggiuntaNoleggio.Visible = !btnMenuAggiuntaNoleggio.Visible;
            btnEliminaNoleggio.Visible = !btnEliminaNoleggio.Visible;
            btnMenuModificaNoleggioSelezionato.Visible = !btnMenuModificaNoleggioSelezionato.Visible;
            btnSalvaCSV.Visible = !btnSalvaCSV.Visible;
            btnCaricaCSV.Visible = !btnCaricaCSV.Visible;

            lstElenco.Visible = !lstElenco.Visible;
            lstDettagliSelezione.Visible = !lstDettagliSelezione.Visible;
            lstElencoNoleggi.Visible = !lstElencoNoleggi.Visible;

            txtTarga.Focus();
        }

        private void VaiMenuAggiungiCliente()
        {
            lblDatiCliente.Visible = !lblDatiCliente.Visible;
            lblNome.Visible = !lblNome.Visible;
            lblCognome.Visible = !lblCognome.Visible;
            lblCodiceFiscale.Visible = !lblCodiceFiscale.Visible;

            txtNome.Visible = true;
            txtCognome.Visible = true;
            txtCodiceFiscale.Visible = true;
            pnlDatiCliente.Visible = true;

            btnAggiungi.Visible = !btnAggiungi.Visible;
            btnAnnulla.Visible = !btnAnnulla.Visible;

            lblTitolo.Text = "AGGIUNGI CLIENTE";

            cmbSelezioneMenu.Visible = !cmbSelezioneMenu.Visible;

            btnMenuAggiunta.Visible = !btnMenuAggiunta.Visible;
            btnElimina.Visible = !btnElimina.Visible;
            btnMenuModificaSelezionato.Visible = !btnMenuModificaSelezionato.Visible;
            btnMenuAggiuntaNoleggio.Visible = !btnMenuAggiuntaNoleggio.Visible;
            btnEliminaNoleggio.Visible = !btnEliminaNoleggio.Visible;
            btnMenuModificaNoleggioSelezionato.Visible = !btnMenuModificaNoleggioSelezionato.Visible;
            btnSalvaCSV.Visible = !btnSalvaCSV.Visible;
            btnCaricaCSV.Visible = !btnCaricaCSV.Visible;

            lstElenco.Visible = !lstElenco.Visible;
            lstDettagliSelezione.Visible = !lstDettagliSelezione.Visible;
            lstElencoNoleggi.Visible = !lstElencoNoleggi.Visible;

            txtNome.Focus();
        }

        private void VaiMenuAggiungiNoleggio()
        {
            lblDettagliNoleggio.Visible = !lblDettagliNoleggio.Visible;
            lblTempoNoleggio.Visible = !lblTempoNoleggio.Visible;
            lblId.Visible = true;
            lblCosto.Visible = true;
            lblGiorniNoleggio.Visible = !lblGiorniNoleggio.Visible;
            lblDataDiInizio.Visible = !lblDataDiInizio.Visible;
            lblClienteAggiuntaNoleggio.Visible = !lblClienteAggiuntaNoleggio.Visible;

            pnlDettagliNoleggio.Visible = true;
            pnlTempoNoleggio.Visible = !pnlTempoNoleggio.Visible;

            txtId.Visible = true;
            txtCosto.Visible = true;
            txtGiorniNoleggio.Visible = true;

            cmbClienteAggiuntaNoleggio.SelectedIndex = -1;
            cmbClienteAggiuntaNoleggio.Visible = !cmbClienteAggiuntaNoleggio.Visible;


            dtpDataDiInizio.Text = DateTime.Now.ToString();
            dtpDataDiInizio.Visible = true;

            btnAggiungi.Visible = !btnAggiungi.Visible;
            btnAnnulla.Visible = !btnAnnulla.Visible;

            lblTitolo.Text = "AGGIUNGI NOLEGGIO";

            cmbSelezioneMenu.Visible = !cmbSelezioneMenu.Visible;

            btnMenuAggiunta.Visible = !btnMenuAggiunta.Visible;
            btnElimina.Visible = !btnElimina.Visible;
            btnMenuModificaSelezionato.Visible = !btnMenuModificaSelezionato.Visible;
            btnMenuAggiuntaNoleggio.Visible = !btnMenuAggiuntaNoleggio.Visible;
            btnEliminaNoleggio.Visible = !btnEliminaNoleggio.Visible;
            btnMenuModificaNoleggioSelezionato.Visible = !btnMenuModificaNoleggioSelezionato.Visible;
            btnSalvaCSV.Visible = !btnSalvaCSV.Visible;
            btnCaricaCSV.Visible = !btnCaricaCSV.Visible;

            lstElenco.Visible = !lstElenco.Visible;
            lstDettagliSelezione.Visible = !lstDettagliSelezione.Visible;
            lstElencoNoleggi.Visible = !lstElencoNoleggi.Visible;

            txtId.Focus();
        }

        private void VaiMenuModificaVeicolo()
        {
            lblDettagliVeicolo.Visible = !lblDettagliVeicolo.Visible;
            lblCategoria.Visible = !lblCategoria.Visible;
            lblTarga.Visible = !lblTarga.Visible;
            lblModello.Visible = !lblModello.Visible;
            lblCaratteristicaVeicolo.Visible = !lblCaratteristicaVeicolo.Visible;
            lblTipoVeicolo.Visible = !lblTipoVeicolo.Visible;
            lblTariffaGiornaliera.Visible = !lblTariffaGiornaliera.Visible;

            pnlDettagliVeicolo.Visible = !pnlDettagliVeicolo.Visible;
            pnlCategoria.Visible = !pnlCategoria.Visible;

            txtTarga.Visible = !txtTarga.Visible;
            txtModello.Visible = !txtModello.Visible;
            txtCaratteristicaVeicolo.Text = "";
            txtCaratteristicaVeicolo.Enabled = true;
            txtCaratteristicaVeicolo.Visible = !txtCaratteristicaVeicolo.Visible;
            txtTariffaGiornaliera.Visible = !txtTariffaGiornaliera.Visible;

            cmbTipoVeicolo.Visible = !cmbTipoVeicolo.Visible;

            btnModifica.Visible = !btnAggiungi.Visible;
            btnAnnulla.Visible = !btnAnnulla.Visible;


            lblTitolo.Text = "MODIFICA VEICOLO";

            cmbSelezioneMenu.Visible = !cmbSelezioneMenu.Visible;

            btnMenuAggiunta.Visible = !btnMenuAggiunta.Visible;
            btnElimina.Visible = !btnElimina.Visible;
            btnMenuModificaSelezionato.Visible = !btnMenuModificaSelezionato.Visible;
            btnMenuAggiuntaNoleggio.Visible = !btnMenuAggiuntaNoleggio.Visible;
            btnEliminaNoleggio.Visible = !btnEliminaNoleggio.Visible;
            btnMenuModificaNoleggioSelezionato.Visible = !btnMenuModificaNoleggioSelezionato.Visible;
            btnSalvaCSV.Visible = !btnSalvaCSV.Visible;
            btnCaricaCSV.Visible = !btnCaricaCSV.Visible;

            lstElenco.Visible = !lstElenco.Visible;
            lstDettagliSelezione.Visible = !lstDettagliSelezione.Visible;
            lstElencoNoleggi.Visible = !lstElencoNoleggi.Visible;

            txtTarga.Focus();
        }

        private void VaiMenuModificaCliente()
        {
            lblDatiCliente.Visible = !lblDatiCliente.Visible;
            lblNome.Visible = !lblNome.Visible;
            lblCognome.Visible = !lblCognome.Visible;
            lblCodiceFiscale.Visible = !lblCodiceFiscale.Visible;

            txtNome.Visible = true;
            txtCognome.Visible = true;
            txtCodiceFiscale.Visible = true;
            pnlDatiCliente.Visible = true;

            btnModifica.Visible = !btnModifica.Visible;
            btnAnnulla.Visible = !btnAnnulla.Visible;

            lblTitolo.Text = "MODIFICA CLIENTE";

            cmbSelezioneMenu.Visible = !cmbSelezioneMenu.Visible;

            btnMenuAggiunta.Visible = !btnMenuAggiunta.Visible;
            btnElimina.Visible = !btnElimina.Visible;
            btnMenuModificaSelezionato.Visible = !btnMenuModificaSelezionato.Visible;
            btnMenuAggiuntaNoleggio.Visible = !btnMenuAggiuntaNoleggio.Visible;
            btnEliminaNoleggio.Visible = !btnEliminaNoleggio.Visible;
            btnMenuModificaNoleggioSelezionato.Visible = !btnMenuModificaNoleggioSelezionato.Visible;
            btnSalvaCSV.Visible = !btnSalvaCSV.Visible;
            btnCaricaCSV.Visible = !btnCaricaCSV.Visible;

            lstElenco.Visible = !lstElenco.Visible;
            lstDettagliSelezione.Visible = !lstDettagliSelezione.Visible;
            lstElencoNoleggi.Visible = !lstElencoNoleggi.Visible;

            txtNome.Focus();
        }

        private void VaiMenuModificaNoleggio()
        {
            lblDettagliNoleggio.Visible = !lblDettagliNoleggio.Visible;
            lblTempoNoleggio.Visible = !lblTempoNoleggio.Visible;
            lblId.Visible = true;
            lblCosto.Visible = true;
            lblGiorniNoleggio.Visible = !lblGiorniNoleggio.Visible;
            lblDataDiInizio.Visible = !lblDataDiInizio.Visible;
            lblClienteAggiuntaNoleggio.Visible = !lblClienteAggiuntaNoleggio.Visible;

            pnlDettagliNoleggio.Visible = true;
            pnlTempoNoleggio.Visible = !pnlTempoNoleggio.Visible;

            txtId.Visible = true;
            txtCosto.Visible = true;
            txtGiorniNoleggio.Visible = true;

            cmbClienteAggiuntaNoleggio.SelectedIndex = -1;
            cmbClienteAggiuntaNoleggio.Visible = !cmbClienteAggiuntaNoleggio.Visible;


            dtpDataDiInizio.Text = DateTime.Now.ToString();
            dtpDataDiInizio.Visible = true;

            btnModifica.Visible = !btnModifica.Visible;
            btnAnnulla.Visible = !btnAnnulla.Visible;


            lblTitolo.Text = "MODIFICA NOLEGGIO";

            cmbSelezioneMenu.Visible = !cmbSelezioneMenu.Visible;

            btnMenuAggiunta.Visible = !btnMenuAggiunta.Visible;
            btnElimina.Visible = !btnElimina.Visible;
            btnMenuModificaSelezionato.Visible = !btnMenuModificaSelezionato.Visible;
            btnMenuAggiuntaNoleggio.Visible = !btnMenuAggiuntaNoleggio.Visible;
            btnEliminaNoleggio.Visible = !btnEliminaNoleggio.Visible;
            btnMenuModificaNoleggioSelezionato.Visible = !btnMenuModificaNoleggioSelezionato.Visible;
            btnSalvaCSV.Visible = !btnSalvaCSV.Visible;
            btnCaricaCSV.Visible = !btnCaricaCSV.Visible;

            lstElenco.Visible = !lstElenco.Visible;
            lstDettagliSelezione.Visible = !lstDettagliSelezione.Visible;
            lstElencoNoleggi.Visible = !lstElencoNoleggi.Visible;

            txtId.Focus();
        }

        private void VaiMenuPrincipaleDaAggiungiVeicolo()
        {
            lblDettagliVeicolo.Visible = !lblDettagliVeicolo.Visible;
            lblCategoria.Visible = !lblCategoria.Visible;
            lblTarga.Visible = !lblTarga.Visible;
            lblModello.Visible = !lblModello.Visible;
            lblCaratteristicaVeicolo.Visible = !lblCaratteristicaVeicolo.Visible;
            lblTipoVeicolo.Visible = !lblTipoVeicolo.Visible;
            lblTariffaGiornaliera.Visible = !lblTariffaGiornaliera.Visible;

            pnlDettagliVeicolo.Visible = !pnlDettagliVeicolo.Visible;
            pnlCategoria.Visible = !pnlCategoria.Visible;

            txtTarga.Text = "";
            txtTarga.Visible = false;
            txtModello.Text = "";
            txtModello.Visible = false;
            txtCaratteristicaVeicolo.Text = "";
            txtCaratteristicaVeicolo.Enabled = false;
            txtCaratteristicaVeicolo.Visible = false;
            txtTariffaGiornaliera.Text = "";
            txtTariffaGiornaliera.Visible = false;

            cmbTipoVeicolo.SelectedIndex = -1;
            cmbTipoVeicolo.Visible = false;

            btnAggiungi.Visible = !btnAggiungi.Visible;
            btnAnnulla.Visible = !btnAnnulla.Visible;


            lblTitolo.Text = "GESTORE NOLEGGI";

            cmbSelezioneMenu.Visible = !cmbSelezioneMenu.Visible;

            btnMenuAggiunta.Visible = !btnMenuAggiunta.Visible;
            btnElimina.Visible = !btnElimina.Visible;
            btnMenuModificaSelezionato.Visible = !btnMenuModificaSelezionato.Visible;
            btnMenuAggiuntaNoleggio.Visible = !btnMenuAggiuntaNoleggio.Visible;
            btnEliminaNoleggio.Visible = !btnEliminaNoleggio.Visible;
            btnMenuModificaNoleggioSelezionato.Visible = !btnMenuModificaNoleggioSelezionato.Visible;
            btnSalvaCSV.Visible = !btnSalvaCSV.Visible;
            btnCaricaCSV.Visible = !btnCaricaCSV.Visible;

            lstElenco.Visible = !lstElenco.Visible;
            lstDettagliSelezione.Visible = !lstDettagliSelezione.Visible;
            lstElencoNoleggi.Visible = !lstElencoNoleggi.Visible;
        }

        private void VaiMenuPrincipaleDaModificaVeicolo()
        {
            lblDettagliVeicolo.Visible = !lblDettagliVeicolo.Visible;
            lblCategoria.Visible = !lblCategoria.Visible;
            lblTarga.Visible = !lblTarga.Visible;
            lblModello.Visible = !lblModello.Visible;
            lblCaratteristicaVeicolo.Visible = !lblCaratteristicaVeicolo.Visible;
            lblTipoVeicolo.Visible = !lblTipoVeicolo.Visible;
            lblTariffaGiornaliera.Visible = !lblTariffaGiornaliera.Visible;

            pnlDettagliVeicolo.Visible = !pnlDettagliVeicolo.Visible;
            pnlCategoria.Visible = !pnlCategoria.Visible;

            txtTarga.Text = "";
            txtTarga.Visible = false;
            txtModello.Text = "";
            txtModello.Visible = false;
            txtCaratteristicaVeicolo.Text = "";
            txtCaratteristicaVeicolo.Enabled = false;
            txtCaratteristicaVeicolo.Visible = false;
            txtTariffaGiornaliera.Text = "";
            txtTariffaGiornaliera.Visible = false;

            cmbTipoVeicolo.SelectedIndex = -1;
            cmbTipoVeicolo.Visible = false;

            btnModifica.Visible = !btnModifica.Visible;
            btnAnnulla.Visible = !btnAnnulla.Visible;


            lblTitolo.Text = "GESTORE NOLEGGI";

            cmbSelezioneMenu.Visible = !cmbSelezioneMenu.Visible;

            btnMenuAggiunta.Visible = !btnMenuAggiunta.Visible;
            btnElimina.Visible = !btnElimina.Visible;
            btnMenuModificaSelezionato.Visible = !btnMenuModificaSelezionato.Visible;
            btnMenuAggiuntaNoleggio.Visible = !btnMenuAggiuntaNoleggio.Visible;
            btnEliminaNoleggio.Visible = !btnEliminaNoleggio.Visible;
            btnMenuModificaNoleggioSelezionato.Visible = !btnMenuModificaNoleggioSelezionato.Visible;
            btnSalvaCSV.Visible = !btnSalvaCSV.Visible;
            btnCaricaCSV.Visible = !btnCaricaCSV.Visible;

            lstElenco.Visible = !lstElenco.Visible;
            lstDettagliSelezione.Visible = !lstDettagliSelezione.Visible;
            lstElencoNoleggi.Visible = !lstElencoNoleggi.Visible;

            lstElenco.SelectedIndex = -1;
        }

        private void VaiMenuPrincipaleDaAggiungiNoleggio()
        {
            lblDettagliNoleggio.Visible = !lblDettagliNoleggio.Visible;
            lblTempoNoleggio.Visible = !lblTempoNoleggio.Visible;
            lblId.Visible = false;
            lblCosto.Visible = false;
            lblGiorniNoleggio.Visible = !lblGiorniNoleggio.Visible;
            lblDataDiInizio.Visible = !lblDataDiInizio.Visible;
            lblClienteAggiuntaNoleggio.Visible = !lblClienteAggiuntaNoleggio.Visible;

            pnlDettagliNoleggio.Visible = false;
            pnlTempoNoleggio.Visible = !pnlTempoNoleggio.Visible;

            txtId.Visible = false;
            txtCosto.Visible = false;
            txtGiorniNoleggio.Visible = !txtGiorniNoleggio.Visible;

            cmbClienteAggiuntaNoleggio.SelectedIndex = -1;
            cmbClienteAggiuntaNoleggio.Visible = !cmbClienteAggiuntaNoleggio.Visible;

            dtpDataDiInizio.Text = DateTime.Now.ToString();
            dtpDataDiInizio.Visible = !dtpDataDiInizio.Visible;

            btnAggiungi.Visible = !btnAggiungi.Visible;
            btnAnnulla.Visible = !btnAnnulla.Visible;


            lblTitolo.Text = "GESTORE NOLEGGI";

            cmbSelezioneMenu.Visible = !cmbSelezioneMenu.Visible;

            btnMenuAggiunta.Visible = !btnMenuAggiunta.Visible;
            btnElimina.Visible = !btnElimina.Visible;
            btnMenuModificaSelezionato.Visible = !btnMenuModificaSelezionato.Visible;
            btnMenuAggiuntaNoleggio.Visible = !btnMenuAggiuntaNoleggio.Visible;
            btnEliminaNoleggio.Visible = !btnEliminaNoleggio.Visible;
            btnMenuModificaNoleggioSelezionato.Visible = !btnMenuModificaNoleggioSelezionato.Visible;
            btnSalvaCSV.Visible = !btnSalvaCSV.Visible;
            btnCaricaCSV.Visible = !btnCaricaCSV.Visible;

            lstElenco.Visible = !lstElenco.Visible;
            lstDettagliSelezione.Visible = !lstDettagliSelezione.Visible;
            lstElencoNoleggi.Visible = !lstElencoNoleggi.Visible;
        }

        private void VaiMenuPrincipaleDaModificaNoleggio()
        {
            lblDettagliNoleggio.Visible = !lblDettagliNoleggio.Visible;
            lblTempoNoleggio.Visible = !lblTempoNoleggio.Visible;
            lblId.Visible = false;
            lblCosto.Visible = false;
            lblGiorniNoleggio.Visible = !lblGiorniNoleggio.Visible;
            lblDataDiInizio.Visible = !lblDataDiInizio.Visible;
            lblClienteAggiuntaNoleggio.Visible = !lblClienteAggiuntaNoleggio.Visible;

            pnlDettagliNoleggio.Visible = false;
            pnlTempoNoleggio.Visible = !pnlTempoNoleggio.Visible;

            txtId.Visible = false;
            txtCosto.Visible = false;
            txtGiorniNoleggio.Visible = !txtGiorniNoleggio.Visible;

            cmbClienteAggiuntaNoleggio.SelectedIndex = -1;
            cmbClienteAggiuntaNoleggio.Visible = !cmbClienteAggiuntaNoleggio.Visible;

            dtpDataDiInizio.Text = DateTime.Now.ToString();
            dtpDataDiInizio.Visible = !dtpDataDiInizio.Visible;

            btnModifica.Visible = !btnModifica.Visible;
            btnAnnulla.Visible = !btnAnnulla.Visible;


            lblTitolo.Text = "GESTORE NOLEGGI";

            cmbSelezioneMenu.Visible = !cmbSelezioneMenu.Visible;

            btnMenuAggiunta.Visible = !btnMenuAggiunta.Visible;
            btnElimina.Visible = !btnElimina.Visible;
            btnMenuModificaSelezionato.Visible = !btnMenuModificaSelezionato.Visible;
            btnMenuAggiuntaNoleggio.Visible = !btnMenuAggiuntaNoleggio.Visible;
            btnEliminaNoleggio.Visible = !btnEliminaNoleggio.Visible;
            btnMenuModificaNoleggioSelezionato.Visible = !btnMenuModificaNoleggioSelezionato.Visible;
            btnSalvaCSV.Visible = !btnSalvaCSV.Visible;
            btnCaricaCSV.Visible = !btnCaricaCSV.Visible;

            lstElenco.Visible = !lstElenco.Visible;
            lstDettagliSelezione.Visible = !lstDettagliSelezione.Visible;
            lstElencoNoleggi.Visible = !lstElencoNoleggi.Visible;

            lstElenco.SelectedIndex = -1;
        }

        public void VaiMenuPrincipaleDaAggiungiCliente()
        {
            lblDatiCliente.Visible = !lblDatiCliente.Visible;
            lblNome.Visible = !lblNome.Visible;
            lblCognome.Visible = !lblCognome.Visible;
            lblCodiceFiscale.Visible = !lblCodiceFiscale.Visible;

            txtNome.Text = "";
            txtCognome.Text = "";
            txtCodiceFiscale.Text = "";
            txtNome.Visible = false;
            txtCognome.Visible = false;
            txtCodiceFiscale.Visible = false;
            pnlDatiCliente.Visible = false;

            btnAggiungi.Visible = !btnAggiungi.Visible;
            btnAnnulla.Visible = !btnAnnulla.Visible;

            lblTitolo.Text = "GESTORE CORSI";

            cmbSelezioneMenu.Visible = !cmbSelezioneMenu.Visible;

            btnMenuAggiunta.Visible = !btnMenuAggiunta.Visible;
            btnElimina.Visible = !btnElimina.Visible;
            btnMenuModificaSelezionato.Visible = !btnMenuModificaSelezionato.Visible;
            btnMenuAggiuntaNoleggio.Visible = !btnMenuAggiuntaNoleggio.Visible;
            btnEliminaNoleggio.Visible = !btnEliminaNoleggio.Visible;
            btnMenuModificaNoleggioSelezionato.Visible = !btnMenuModificaNoleggioSelezionato.Visible;
            btnSalvaCSV.Visible = !btnSalvaCSV.Visible;
            btnCaricaCSV.Visible = !btnCaricaCSV.Visible;

            lstElenco.Visible = !lstElenco.Visible;
            lstDettagliSelezione.Visible = !lstDettagliSelezione.Visible;
            lstElencoNoleggi.Visible = !lstElencoNoleggi.Visible;
        }

        private void VaiMenuPrincipaleDaModificaCliente()
        {
            lblDatiCliente.Visible = !lblDatiCliente.Visible;
            lblNome.Visible = !lblNome.Visible;
            lblCognome.Visible = !lblCognome.Visible;
            lblCodiceFiscale.Visible = !lblCodiceFiscale.Visible;

            txtNome.Visible = false;
            txtCognome.Visible = false;
            txtCodiceFiscale.Visible = false;
            pnlDatiCliente.Visible = false;

            btnModifica.Visible = !btnModifica.Visible;
            btnAnnulla.Visible = !btnAnnulla.Visible;

            lblTitolo.Text = "GESTORE NOLEGGI";

            cmbSelezioneMenu.Visible = !cmbSelezioneMenu.Visible;

            btnMenuAggiunta.Visible = !btnMenuAggiunta.Visible;
            btnElimina.Visible = !btnElimina.Visible;
            btnMenuModificaSelezionato.Visible = !btnMenuModificaSelezionato.Visible;
            btnMenuAggiuntaNoleggio.Visible = !btnMenuAggiuntaNoleggio.Visible;
            btnEliminaNoleggio.Visible = !btnEliminaNoleggio.Visible;
            btnMenuModificaNoleggioSelezionato.Visible = !btnMenuModificaNoleggioSelezionato.Visible;
            btnSalvaCSV.Visible = !btnSalvaCSV.Visible;
            btnCaricaCSV.Visible = !btnCaricaCSV.Visible;

            lstElenco.Visible = !lstElenco.Visible;
            lstDettagliSelezione.Visible = !lstDettagliSelezione.Visible;
            lstElencoNoleggi.Visible = !lstElencoNoleggi.Visible;

            lstElenco.SelectedIndex = -1;
        }
    }
}