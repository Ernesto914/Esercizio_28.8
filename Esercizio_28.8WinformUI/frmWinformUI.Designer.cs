namespace Esercizio_28._8WinformUI
{
    partial class fmrWinformUI
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitolo = new Label();
            lstElenco = new ListBox();
            btnMenuAggiunta = new Button();
            cmbSelezioneMenu = new ComboBox();
            btnElimina = new Button();
            lstDettagliSelezione = new ListBox();
            lstElencoNoleggi = new ListBox();
            btnMenuModificaSelezionato = new Button();
            btnMenuAggiuntaNoleggio = new Button();
            btnEliminaNoleggio = new Button();
            btnMenuModificaNoleggioSelezionato = new Button();
            btnSalvaCSV = new Button();
            btnCaricaCSV = new Button();
            pnlTitolo = new Panel();
            lblDettagliVeicolo = new Label();
            lblTarga = new Label();
            txtModello = new TextBox();
            txtTarga = new TextBox();
            lblModello = new Label();
            pnlDettagliVeicolo = new Panel();
            pnlDettagliNoleggio = new Panel();
            txtId = new TextBox();
            txtCosto = new TextBox();
            lblCosto = new Label();
            lblId = new Label();
            lblCaratteristicaVeicolo = new Label();
            lblTipoVeicolo = new Label();
            txtCaratteristicaVeicolo = new TextBox();
            cmbTipoVeicolo = new ComboBox();
            pnlCategoria = new Panel();
            lblTariffaGiornaliera = new Label();
            txtTariffaGiornaliera = new TextBox();
            btnAggiungi = new Button();
            btnAnnulla = new Button();
            lblCategoria = new Label();
            btnModifica = new Button();
            lblDettagliNoleggio = new Label();
            lblTempoNoleggio = new Label();
            lblGiorniNoleggio = new Label();
            lblDataDiInizio = new Label();
            txtGiorniNoleggio = new TextBox();
            dtpDataDiInizio = new DateTimePicker();
            pnlTempoNoleggio = new Panel();
            lblClienteAggiuntaNoleggio = new Label();
            cmbClienteAggiuntaNoleggio = new ComboBox();
            lblDatiCliente = new Label();
            lblNome = new Label();
            lblCognome = new Label();
            lblCodiceFiscale = new Label();
            txtNome = new TextBox();
            txtCognome = new TextBox();
            txtCodiceFiscale = new TextBox();
            pnlDatiCliente = new Panel();
            pnlTitolo.SuspendLayout();
            pnlDettagliVeicolo.SuspendLayout();
            pnlDettagliNoleggio.SuspendLayout();
            pnlCategoria.SuspendLayout();
            pnlTempoNoleggio.SuspendLayout();
            pnlDatiCliente.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitolo
            // 
            lblTitolo.AutoSize = true;
            lblTitolo.BackColor = SystemColors.InactiveCaption;
            lblTitolo.Font = new Font("Cambria", 25.25F, FontStyle.Bold | FontStyle.Italic);
            lblTitolo.Location = new Point(16, 11);
            lblTitolo.Name = "lblTitolo";
            lblTitolo.Size = new Size(97, 40);
            lblTitolo.TabIndex = 0;
            lblTitolo.Text = "titolo";
            // 
            // lstElenco
            // 
            lstElenco.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lstElenco.FormattingEnabled = true;
            lstElenco.Location = new Point(12, 136);
            lstElenco.Name = "lstElenco";
            lstElenco.Size = new Size(295, 289);
            lstElenco.TabIndex = 1;
            lstElenco.SelectedIndexChanged += lstElenco_SelectedIndexChanged;
            // 
            // btnMenuAggiunta
            // 
            btnMenuAggiunta.BackgroundImage = Properties.Resources.AddButton;
            btnMenuAggiunta.BackgroundImageLayout = ImageLayout.Stretch;
            btnMenuAggiunta.Location = new Point(12, 99);
            btnMenuAggiunta.Name = "btnMenuAggiunta";
            btnMenuAggiunta.Size = new Size(37, 33);
            btnMenuAggiunta.TabIndex = 2;
            btnMenuAggiunta.UseVisualStyleBackColor = true;
            btnMenuAggiunta.Click += btnMenuAggiunta_Click;
            // 
            // cmbSelezioneMenu
            // 
            cmbSelezioneMenu.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSelezioneMenu.FormattingEnabled = true;
            cmbSelezioneMenu.Location = new Point(12, 71);
            cmbSelezioneMenu.Name = "cmbSelezioneMenu";
            cmbSelezioneMenu.Size = new Size(121, 23);
            cmbSelezioneMenu.TabIndex = 3;
            cmbSelezioneMenu.SelectedIndexChanged += cmbSelezioneMenu_SelectedIndexChanged;
            // 
            // btnElimina
            // 
            btnElimina.BackgroundImage = Properties.Resources.DeleteButton;
            btnElimina.BackgroundImageLayout = ImageLayout.Stretch;
            btnElimina.Location = new Point(55, 99);
            btnElimina.Name = "btnElimina";
            btnElimina.Size = new Size(37, 33);
            btnElimina.TabIndex = 4;
            btnElimina.UseVisualStyleBackColor = true;
            btnElimina.Click += btnElimina_Click;
            // 
            // lstDettagliSelezione
            // 
            lstDettagliSelezione.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lstDettagliSelezione.Enabled = false;
            lstDettagliSelezione.FormattingEnabled = true;
            lstDettagliSelezione.Location = new Point(313, 136);
            lstDettagliSelezione.Name = "lstDettagliSelezione";
            lstDettagliSelezione.Size = new Size(207, 49);
            lstDettagliSelezione.TabIndex = 5;
            // 
            // lstElencoNoleggi
            // 
            lstElencoNoleggi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstElencoNoleggi.FormattingEnabled = true;
            lstElencoNoleggi.Location = new Point(313, 232);
            lstElencoNoleggi.Name = "lstElencoNoleggi";
            lstElencoNoleggi.Size = new Size(207, 154);
            lstElencoNoleggi.TabIndex = 6;
            // 
            // btnMenuModificaSelezionato
            // 
            btnMenuModificaSelezionato.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnMenuModificaSelezionato.Location = new Point(365, 191);
            btnMenuModificaSelezionato.Name = "btnMenuModificaSelezionato";
            btnMenuModificaSelezionato.Size = new Size(101, 33);
            btnMenuModificaSelezionato.TabIndex = 7;
            btnMenuModificaSelezionato.Text = "MODIFICA";
            btnMenuModificaSelezionato.UseVisualStyleBackColor = true;
            btnMenuModificaSelezionato.Click += btnMenuModificaSelezionato_Click;
            // 
            // btnMenuAggiuntaNoleggio
            // 
            btnMenuAggiuntaNoleggio.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnMenuAggiuntaNoleggio.BackgroundImage = Properties.Resources.AddButton;
            btnMenuAggiuntaNoleggio.BackgroundImageLayout = ImageLayout.Stretch;
            btnMenuAggiuntaNoleggio.Location = new Point(313, 392);
            btnMenuAggiuntaNoleggio.Name = "btnMenuAggiuntaNoleggio";
            btnMenuAggiuntaNoleggio.Size = new Size(37, 33);
            btnMenuAggiuntaNoleggio.TabIndex = 8;
            btnMenuAggiuntaNoleggio.UseVisualStyleBackColor = true;
            btnMenuAggiuntaNoleggio.Click += btnMenuAggiuntaNoleggio_Click;
            // 
            // btnEliminaNoleggio
            // 
            btnEliminaNoleggio.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEliminaNoleggio.BackgroundImage = Properties.Resources.DeleteButton;
            btnEliminaNoleggio.BackgroundImageLayout = ImageLayout.Stretch;
            btnEliminaNoleggio.Location = new Point(356, 392);
            btnEliminaNoleggio.Name = "btnEliminaNoleggio";
            btnEliminaNoleggio.Size = new Size(37, 33);
            btnEliminaNoleggio.TabIndex = 9;
            btnEliminaNoleggio.UseVisualStyleBackColor = true;
            btnEliminaNoleggio.Click += btnEliminaNoleggio_Click;
            // 
            // btnMenuModificaNoleggioSelezionato
            // 
            btnMenuModificaNoleggioSelezionato.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnMenuModificaNoleggioSelezionato.Location = new Point(419, 392);
            btnMenuModificaNoleggioSelezionato.Name = "btnMenuModificaNoleggioSelezionato";
            btnMenuModificaNoleggioSelezionato.Size = new Size(101, 33);
            btnMenuModificaNoleggioSelezionato.TabIndex = 10;
            btnMenuModificaNoleggioSelezionato.Text = "MODIFICA";
            btnMenuModificaNoleggioSelezionato.UseVisualStyleBackColor = true;
            btnMenuModificaNoleggioSelezionato.Click += btnMenuModificaNoleggioSelezionato_Click;
            // 
            // btnSalvaCSV
            // 
            btnSalvaCSV.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSalvaCSV.Location = new Point(12, 429);
            btnSalvaCSV.Name = "btnSalvaCSV";
            btnSalvaCSV.Size = new Size(80, 30);
            btnSalvaCSV.TabIndex = 11;
            btnSalvaCSV.Text = "SALVA";
            btnSalvaCSV.UseVisualStyleBackColor = true;
            btnSalvaCSV.Click += btnSalvaCSV_Click;
            // 
            // btnCaricaCSV
            // 
            btnCaricaCSV.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCaricaCSV.Location = new Point(98, 429);
            btnCaricaCSV.Name = "btnCaricaCSV";
            btnCaricaCSV.Size = new Size(80, 30);
            btnCaricaCSV.TabIndex = 12;
            btnCaricaCSV.Text = "CARICA";
            btnCaricaCSV.UseVisualStyleBackColor = true;
            btnCaricaCSV.Click += btnCaricaCSV_Click;
            // 
            // pnlTitolo
            // 
            pnlTitolo.BackColor = SystemColors.InactiveCaption;
            pnlTitolo.Controls.Add(lblTitolo);
            pnlTitolo.Location = new Point(-4, -2);
            pnlTitolo.Name = "pnlTitolo";
            pnlTitolo.Size = new Size(543, 67);
            pnlTitolo.TabIndex = 13;
            // 
            // lblDettagliVeicolo
            // 
            lblDettagliVeicolo.AutoSize = true;
            lblDettagliVeicolo.Location = new Point(12, 95);
            lblDettagliVeicolo.Name = "lblDettagliVeicolo";
            lblDettagliVeicolo.Size = new Size(89, 15);
            lblDettagliVeicolo.TabIndex = 15;
            lblDettagliVeicolo.Text = "Dettagli Veicolo";
            lblDettagliVeicolo.Visible = false;
            // 
            // lblTarga
            // 
            lblTarga.AutoSize = true;
            lblTarga.Location = new Point(0, 15);
            lblTarga.Name = "lblTarga";
            lblTarga.Size = new Size(44, 15);
            lblTarga.TabIndex = 0;
            lblTarga.Text = "TARGA";
            lblTarga.Visible = false;
            // 
            // txtModello
            // 
            txtModello.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtModello.Location = new Point(74, 41);
            txtModello.Name = "txtModello";
            txtModello.Size = new Size(151, 23);
            txtModello.TabIndex = 1;
            txtModello.Visible = false;
            // 
            // txtTarga
            // 
            txtTarga.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTarga.Location = new Point(74, 12);
            txtTarga.Name = "txtTarga";
            txtTarga.Size = new Size(151, 23);
            txtTarga.TabIndex = 2;
            txtTarga.Visible = false;
            // 
            // lblModello
            // 
            lblModello.AutoSize = true;
            lblModello.Location = new Point(3, 41);
            lblModello.Name = "lblModello";
            lblModello.Size = new Size(62, 15);
            lblModello.TabIndex = 3;
            lblModello.Text = "MODELLO";
            lblModello.Visible = false;
            // 
            // pnlDettagliVeicolo
            // 
            pnlDettagliVeicolo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDettagliVeicolo.BorderStyle = BorderStyle.FixedSingle;
            pnlDettagliVeicolo.Controls.Add(lblTarga);
            pnlDettagliVeicolo.Controls.Add(txtModello);
            pnlDettagliVeicolo.Controls.Add(lblModello);
            pnlDettagliVeicolo.Controls.Add(txtTarga);
            pnlDettagliVeicolo.Location = new Point(12, 113);
            pnlDettagliVeicolo.Name = "pnlDettagliVeicolo";
            pnlDettagliVeicolo.Size = new Size(238, 74);
            pnlDettagliVeicolo.TabIndex = 16;
            pnlDettagliVeicolo.Visible = false;
            // 
            // pnlDettagliNoleggio
            // 
            pnlDettagliNoleggio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDettagliNoleggio.BorderStyle = BorderStyle.FixedSingle;
            pnlDettagliNoleggio.Controls.Add(txtId);
            pnlDettagliNoleggio.Controls.Add(txtCosto);
            pnlDettagliNoleggio.Controls.Add(lblCosto);
            pnlDettagliNoleggio.Controls.Add(lblId);
            pnlDettagliNoleggio.Location = new Point(16, 113);
            pnlDettagliNoleggio.Name = "pnlDettagliNoleggio";
            pnlDettagliNoleggio.Size = new Size(173, 74);
            pnlDettagliNoleggio.TabIndex = 36;
            pnlDettagliNoleggio.Visible = false;
            // 
            // txtId
            // 
            txtId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtId.Location = new Point(50, 10);
            txtId.Name = "txtId";
            txtId.Size = new Size(112, 23);
            txtId.TabIndex = 32;
            txtId.Visible = false;
            // 
            // txtCosto
            // 
            txtCosto.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCosto.Location = new Point(50, 39);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(112, 23);
            txtCosto.TabIndex = 33;
            txtCosto.Visible = false;
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Location = new Point(3, 42);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(45, 15);
            lblCosto.TabIndex = 34;
            lblCosto.Text = "COSTO";
            lblCosto.Visible = false;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(3, 13);
            lblId.Name = "lblId";
            lblId.Size = new Size(18, 15);
            lblId.TabIndex = 35;
            lblId.Text = "ID";
            lblId.Visible = false;
            // 
            // lblCaratteristicaVeicolo
            // 
            lblCaratteristicaVeicolo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCaratteristicaVeicolo.AutoSize = true;
            lblCaratteristicaVeicolo.Location = new Point(0, 15);
            lblCaratteristicaVeicolo.Name = "lblCaratteristicaVeicolo";
            lblCaratteristicaVeicolo.Size = new Size(74, 15);
            lblCaratteristicaVeicolo.TabIndex = 17;
            lblCaratteristicaVeicolo.Text = "Scegli Tipo...";
            lblCaratteristicaVeicolo.Visible = false;
            // 
            // lblTipoVeicolo
            // 
            lblTipoVeicolo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTipoVeicolo.AutoSize = true;
            lblTipoVeicolo.Location = new Point(0, 41);
            lblTipoVeicolo.Name = "lblTipoVeicolo";
            lblTipoVeicolo.Size = new Size(84, 15);
            lblTipoVeicolo.TabIndex = 18;
            lblTipoVeicolo.Text = "TIPO VEICOLO";
            lblTipoVeicolo.Visible = false;
            // 
            // txtCaratteristicaVeicolo
            // 
            txtCaratteristicaVeicolo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtCaratteristicaVeicolo.Enabled = false;
            txtCaratteristicaVeicolo.Location = new Point(108, 12);
            txtCaratteristicaVeicolo.Name = "txtCaratteristicaVeicolo";
            txtCaratteristicaVeicolo.Size = new Size(144, 23);
            txtCaratteristicaVeicolo.TabIndex = 19;
            txtCaratteristicaVeicolo.Visible = false;
            // 
            // cmbTipoVeicolo
            // 
            cmbTipoVeicolo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbTipoVeicolo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoVeicolo.FormattingEnabled = true;
            cmbTipoVeicolo.Location = new Point(108, 41);
            cmbTipoVeicolo.Name = "cmbTipoVeicolo";
            cmbTipoVeicolo.Size = new Size(144, 23);
            cmbTipoVeicolo.TabIndex = 20;
            cmbTipoVeicolo.Visible = false;
            cmbTipoVeicolo.SelectedIndexChanged += cmbTipoVeicolo_SelectedIndexChanged;
            // 
            // pnlCategoria
            // 
            pnlCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlCategoria.BorderStyle = BorderStyle.FixedSingle;
            pnlCategoria.Controls.Add(txtCaratteristicaVeicolo);
            pnlCategoria.Controls.Add(cmbTipoVeicolo);
            pnlCategoria.Controls.Add(lblCaratteristicaVeicolo);
            pnlCategoria.Controls.Add(lblTipoVeicolo);
            pnlCategoria.Location = new Point(256, 113);
            pnlCategoria.Name = "pnlCategoria";
            pnlCategoria.Size = new Size(265, 74);
            pnlCategoria.TabIndex = 21;
            pnlCategoria.Visible = false;
            // 
            // lblTariffaGiornaliera
            // 
            lblTariffaGiornaliera.AutoSize = true;
            lblTariffaGiornaliera.Location = new Point(12, 193);
            lblTariffaGiornaliera.Name = "lblTariffaGiornaliera";
            lblTariffaGiornaliera.Size = new Size(127, 15);
            lblTariffaGiornaliera.TabIndex = 22;
            lblTariffaGiornaliera.Text = "TARIFFA GIORNALIERA";
            lblTariffaGiornaliera.Visible = false;
            // 
            // txtTariffaGiornaliera
            // 
            txtTariffaGiornaliera.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTariffaGiornaliera.Location = new Point(156, 190);
            txtTariffaGiornaliera.Name = "txtTariffaGiornaliera";
            txtTariffaGiornaliera.Size = new Size(365, 23);
            txtTariffaGiornaliera.TabIndex = 23;
            txtTariffaGiornaliera.Visible = false;
            // 
            // btnAggiungi
            // 
            btnAggiungi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAggiungi.Location = new Point(269, 219);
            btnAggiungi.Name = "btnAggiungi";
            btnAggiungi.Size = new Size(124, 31);
            btnAggiungi.TabIndex = 24;
            btnAggiungi.Text = "AGGIUNGI";
            btnAggiungi.UseVisualStyleBackColor = true;
            btnAggiungi.Visible = false;
            btnAggiungi.Click += btnAggiungi_Click;
            // 
            // btnAnnulla
            // 
            btnAnnulla.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAnnulla.Location = new Point(397, 219);
            btnAnnulla.Name = "btnAnnulla";
            btnAnnulla.Size = new Size(123, 31);
            btnAnnulla.TabIndex = 25;
            btnAnnulla.Text = "ANNULLA";
            btnAnnulla.UseVisualStyleBackColor = true;
            btnAnnulla.Visible = false;
            btnAnnulla.Click += btnAnnulla_Click;
            // 
            // lblCategoria
            // 
            lblCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(256, 95);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(58, 15);
            lblCategoria.TabIndex = 26;
            lblCategoria.Text = "Categoria";
            lblCategoria.Visible = false;
            // 
            // btnModifica
            // 
            btnModifica.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnModifica.Location = new Point(271, 219);
            btnModifica.Name = "btnModifica";
            btnModifica.Size = new Size(122, 31);
            btnModifica.TabIndex = 27;
            btnModifica.Text = "MODIFICA";
            btnModifica.UseVisualStyleBackColor = true;
            btnModifica.Visible = false;
            btnModifica.Click += btnModifica_Click;
            // 
            // lblDettagliNoleggio
            // 
            lblDettagliNoleggio.AutoSize = true;
            lblDettagliNoleggio.Location = new Point(12, 95);
            lblDettagliNoleggio.Name = "lblDettagliNoleggio";
            lblDettagliNoleggio.Size = new Size(100, 15);
            lblDettagliNoleggio.TabIndex = 28;
            lblDettagliNoleggio.Text = "Dettagli Noleggio";
            lblDettagliNoleggio.Visible = false;
            // 
            // lblTempoNoleggio
            // 
            lblTempoNoleggio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTempoNoleggio.AutoSize = true;
            lblTempoNoleggio.Location = new Point(195, 95);
            lblTempoNoleggio.Name = "lblTempoNoleggio";
            lblTempoNoleggio.Size = new Size(96, 15);
            lblTempoNoleggio.TabIndex = 29;
            lblTempoNoleggio.Text = "Tempo Noleggio";
            lblTempoNoleggio.Visible = false;
            // 
            // lblGiorniNoleggio
            // 
            lblGiorniNoleggio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblGiorniNoleggio.AutoSize = true;
            lblGiorniNoleggio.Location = new Point(4, 16);
            lblGiorniNoleggio.Name = "lblGiorniNoleggio";
            lblGiorniNoleggio.Size = new Size(107, 15);
            lblGiorniNoleggio.TabIndex = 30;
            lblGiorniNoleggio.Text = "GIORNI NOLEGGIO";
            lblGiorniNoleggio.Visible = false;
            // 
            // lblDataDiInizio
            // 
            lblDataDiInizio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDataDiInizio.AutoSize = true;
            lblDataDiInizio.Location = new Point(4, 45);
            lblDataDiInizio.Name = "lblDataDiInizio";
            lblDataDiInizio.Size = new Size(87, 15);
            lblDataDiInizio.TabIndex = 31;
            lblDataDiInizio.Text = "DATA DI INIZIO";
            lblDataDiInizio.Visible = false;
            // 
            // txtGiorniNoleggio
            // 
            txtGiorniNoleggio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtGiorniNoleggio.Location = new Point(118, 12);
            txtGiorniNoleggio.Name = "txtGiorniNoleggio";
            txtGiorniNoleggio.Size = new Size(200, 23);
            txtGiorniNoleggio.TabIndex = 32;
            txtGiorniNoleggio.Visible = false;
            // 
            // dtpDataDiInizio
            // 
            dtpDataDiInizio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpDataDiInizio.Location = new Point(118, 42);
            dtpDataDiInizio.Name = "dtpDataDiInizio";
            dtpDataDiInizio.Size = new Size(200, 23);
            dtpDataDiInizio.TabIndex = 33;
            dtpDataDiInizio.Visible = false;
            // 
            // pnlTempoNoleggio
            // 
            pnlTempoNoleggio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlTempoNoleggio.BorderStyle = BorderStyle.FixedSingle;
            pnlTempoNoleggio.Controls.Add(lblDataDiInizio);
            pnlTempoNoleggio.Controls.Add(dtpDataDiInizio);
            pnlTempoNoleggio.Controls.Add(lblGiorniNoleggio);
            pnlTempoNoleggio.Controls.Add(txtGiorniNoleggio);
            pnlTempoNoleggio.Location = new Point(195, 113);
            pnlTempoNoleggio.Name = "pnlTempoNoleggio";
            pnlTempoNoleggio.Size = new Size(326, 74);
            pnlTempoNoleggio.TabIndex = 34;
            pnlTempoNoleggio.Visible = false;
            // 
            // lblClienteAggiuntaNoleggio
            // 
            lblClienteAggiuntaNoleggio.AutoSize = true;
            lblClienteAggiuntaNoleggio.Location = new Point(12, 193);
            lblClienteAggiuntaNoleggio.Name = "lblClienteAggiuntaNoleggio";
            lblClienteAggiuntaNoleggio.Size = new Size(52, 15);
            lblClienteAggiuntaNoleggio.TabIndex = 36;
            lblClienteAggiuntaNoleggio.Text = "CLIENTE";
            lblClienteAggiuntaNoleggio.Visible = false;
            // 
            // cmbClienteAggiuntaNoleggio
            // 
            cmbClienteAggiuntaNoleggio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbClienteAggiuntaNoleggio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClienteAggiuntaNoleggio.FormattingEnabled = true;
            cmbClienteAggiuntaNoleggio.Location = new Point(70, 190);
            cmbClienteAggiuntaNoleggio.Name = "cmbClienteAggiuntaNoleggio";
            cmbClienteAggiuntaNoleggio.Size = new Size(451, 23);
            cmbClienteAggiuntaNoleggio.TabIndex = 37;
            cmbClienteAggiuntaNoleggio.Visible = false;
            // 
            // lblDatiCliente
            // 
            lblDatiCliente.AutoSize = true;
            lblDatiCliente.Location = new Point(10, 81);
            lblDatiCliente.Name = "lblDatiCliente";
            lblDatiCliente.Size = new Size(68, 15);
            lblDatiCliente.TabIndex = 38;
            lblDatiCliente.Text = "Dati Cliente";
            lblDatiCliente.Visible = false;
            // 
            // lblNome
            // 
            lblNome.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lblNome.AutoSize = true;
            lblNome.Location = new Point(9, 19);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(42, 15);
            lblNome.TabIndex = 39;
            lblNome.Text = "NOME";
            lblNome.Visible = false;
            // 
            // lblCognome
            // 
            lblCognome.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lblCognome.AutoSize = true;
            lblCognome.Location = new Point(11, 48);
            lblCognome.Name = "lblCognome";
            lblCognome.Size = new Size(67, 15);
            lblCognome.TabIndex = 40;
            lblCognome.Text = "COGNOME";
            lblCognome.Visible = false;
            // 
            // lblCodiceFiscale
            // 
            lblCodiceFiscale.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lblCodiceFiscale.AutoSize = true;
            lblCodiceFiscale.Location = new Point(9, 77);
            lblCodiceFiscale.Name = "lblCodiceFiscale";
            lblCodiceFiscale.Size = new Size(95, 15);
            lblCodiceFiscale.TabIndex = 41;
            lblCodiceFiscale.Text = "CODICE FISCALE";
            lblCodiceFiscale.Visible = false;
            // 
            // txtNome
            // 
            txtNome.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtNome.Location = new Point(110, 16);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(393, 23);
            txtNome.TabIndex = 42;
            txtNome.Visible = false;
            // 
            // txtCognome
            // 
            txtCognome.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtCognome.Location = new Point(110, 45);
            txtCognome.Name = "txtCognome";
            txtCognome.Size = new Size(393, 23);
            txtCognome.TabIndex = 43;
            txtCognome.Visible = false;
            // 
            // txtCodiceFiscale
            // 
            txtCodiceFiscale.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtCodiceFiscale.Location = new Point(110, 74);
            txtCodiceFiscale.Name = "txtCodiceFiscale";
            txtCodiceFiscale.Size = new Size(393, 23);
            txtCodiceFiscale.TabIndex = 44;
            txtCodiceFiscale.Visible = false;
            // 
            // pnlDatiCliente
            // 
            pnlDatiCliente.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDatiCliente.BorderStyle = BorderStyle.FixedSingle;
            pnlDatiCliente.Controls.Add(txtNome);
            pnlDatiCliente.Controls.Add(txtCognome);
            pnlDatiCliente.Controls.Add(txtCodiceFiscale);
            pnlDatiCliente.Controls.Add(lblNome);
            pnlDatiCliente.Controls.Add(lblCognome);
            pnlDatiCliente.Controls.Add(lblCodiceFiscale);
            pnlDatiCliente.Location = new Point(10, 100);
            pnlDatiCliente.Name = "pnlDatiCliente";
            pnlDatiCliente.Size = new Size(511, 113);
            pnlDatiCliente.TabIndex = 45;
            pnlDatiCliente.Visible = false;
            // 
            // fmrWinformUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(532, 469);
            Controls.Add(pnlDatiCliente);
            Controls.Add(lblDatiCliente);
            Controls.Add(pnlDettagliNoleggio);
            Controls.Add(cmbClienteAggiuntaNoleggio);
            Controls.Add(lblClienteAggiuntaNoleggio);
            Controls.Add(pnlTempoNoleggio);
            Controls.Add(lblTempoNoleggio);
            Controls.Add(lblDettagliNoleggio);
            Controls.Add(btnModifica);
            Controls.Add(lblCategoria);
            Controls.Add(btnAnnulla);
            Controls.Add(btnAggiungi);
            Controls.Add(txtTariffaGiornaliera);
            Controls.Add(lblTariffaGiornaliera);
            Controls.Add(pnlCategoria);
            Controls.Add(pnlDettagliVeicolo);
            Controls.Add(lblDettagliVeicolo);
            Controls.Add(btnCaricaCSV);
            Controls.Add(btnSalvaCSV);
            Controls.Add(btnMenuModificaNoleggioSelezionato);
            Controls.Add(btnEliminaNoleggio);
            Controls.Add(btnMenuAggiuntaNoleggio);
            Controls.Add(btnMenuModificaSelezionato);
            Controls.Add(lstElencoNoleggi);
            Controls.Add(lstDettagliSelezione);
            Controls.Add(btnElimina);
            Controls.Add(cmbSelezioneMenu);
            Controls.Add(btnMenuAggiunta);
            Controls.Add(lstElenco);
            Controls.Add(pnlTitolo);
            Name = "fmrWinformUI";
            Text = "Gestore Corsi";
            Load += fmrWinformUI_Load;
            SizeChanged += fmrWinformUI_SizeChanged;
            pnlTitolo.ResumeLayout(false);
            pnlTitolo.PerformLayout();
            pnlDettagliVeicolo.ResumeLayout(false);
            pnlDettagliVeicolo.PerformLayout();
            pnlDettagliNoleggio.ResumeLayout(false);
            pnlDettagliNoleggio.PerformLayout();
            pnlCategoria.ResumeLayout(false);
            pnlCategoria.PerformLayout();
            pnlTempoNoleggio.ResumeLayout(false);
            pnlTempoNoleggio.PerformLayout();
            pnlDatiCliente.ResumeLayout(false);
            pnlDatiCliente.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitolo;
        private ListBox lstElenco;
        private Button btnMenuAggiunta;
        private ComboBox cmbSelezioneMenu;
        private Button btnElimina;
        private ListBox lstDettagliSelezione;
        private ListBox lstElencoNoleggi;
        private Button btnMenuModificaSelezionato;
        private Button btnMenuAggiuntaNoleggio;
        private Button btnEliminaNoleggio;
        private Button btnMenuModificaNoleggioSelezionato;
        private Button btnSalvaCSV;
        private Button btnCaricaCSV;
        private Panel pnlTitolo;
        private Label lblDettagliVeicolo;
        private Label lblTarga;
        private TextBox txtModello;
        private TextBox txtTarga;
        private Label lblModello;
        private Panel pnlDettagliVeicolo;
        private Label lblCaratteristicaVeicolo;
        private Label lblTipoVeicolo;
        private TextBox txtCaratteristicaVeicolo;
        private ComboBox cmbTipoVeicolo;
        private Panel pnlCategoria;
        private Label lblTariffaGiornaliera;
        private TextBox txtTariffaGiornaliera;
        private Button btnAggiungi;
        private Button btnAnnulla;
        private Label lblCategoria;
        private Button btnModifica;
        private Label lblDettagliNoleggio;
        private Label lblTempoNoleggio;
        private Panel pnlDettagliNoleggio;
        private TextBox txtId;
        private TextBox txtCosto;
        private Label lblCosto;
        private Label lblId;
        private Label lblGiorniNoleggio;
        private Label lblDataDiInizio;
        private TextBox txtGiorniNoleggio;
        private DateTimePicker dtpDataDiInizio;
        private Panel pnlTempoNoleggio;
        private Label lblClienteAggiuntaNoleggio;
        private ComboBox cmbClienteAggiuntaNoleggio;
        private Label lblDatiCliente;
        private Label lblNome;
        private Label lblCognome;
        private Label lblCodiceFiscale;
        private TextBox txtNome;
        private TextBox txtCognome;
        private TextBox txtCodiceFiscale;
        private Panel pnlDatiCliente;
    }
}
