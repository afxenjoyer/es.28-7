using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AlbergoLibrary;

namespace AlbergoGUI
{
    public partial class AggiungiPrenotazione : Form
    {
        public List<Prenotazione> Albergo { get; set; }
        public AggiungiPrenotazione(List<Prenotazione> albergo)
        {
            InitializeComponent();
            Albergo = albergo;
        }

        private void AggiungiPrenotazione_Load(object sender, EventArgs e)
        {
            nudNumTelefonoCliente.Controls[0].Visible = false;
            nudNumCellulareCliente.Controls[0].Visible = false;

            cmbTipoCamera.DataSource = Enum.GetNames(typeof(TipoCamera));
            cmbTrattamento.DataSource = Enum.GetNames(typeof(Trattamento));
        }

        private void btnAggiungiPrenotazione_Click(object sender, EventArgs e)
        {
            var cliente = new Cliente()
            {
                CodiceFiscale = txtCodiceFiscale.Text,
                Nome = txtNomeCliente.Text,
                Cognome = txtCognomeCliente.Text,
                Citta = txtCittaCliente.Text,
                Provincia = txtProvinciaCliente.Text,
                Email = txtEmailCliente.Text,
                NumeroTelefono = (Int64)nudNumTelefonoCliente.Value,
                NumeroCellulare = (Int64)nudNumCellulareCliente.Value,
            };

            var camera = new Camera()
            {
                NumeroCamera = (int)nudNumCamera.Value,
                Descrizione = txtDescrizioneCamera.Text,
                TipoCamera =  cmbTipoCamera.SelectedIndex == 0 ? TipoCamera.Singola : TipoCamera.Doppia
            };

            if (!float.TryParse(txtCaparra.Text, out float caparra))
            {
                MessageBox.Show("Il valore della caparra non è un numero",
                    "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            int numPrenotazione = 1;
            foreach (var prenotazione in Albergo)
            {
                if (prenotazione.Anno == dtpDataPrenotazione.Value.Year)
                {
                    numPrenotazione++;
                }
            }

            Trattamento trattamentoPrenotazione = Trattamento.MezzaPensione;
            switch (cmbTrattamento.SelectedIndex)
            {
                // MezzaPensione
                case 0: trattamentoPrenotazione = Trattamento.MezzaPensione; break;
                // PensioneCompleta
                case 1: trattamentoPrenotazione = Trattamento.PensioneCompleta; break;
                // ConPrimaColazione
                case 2: trattamentoPrenotazione = Trattamento.ConPrimaColazione; break;    
            }

            var prenotazioneDaAggiungere = new Prenotazione()
            {
                Cliente = cliente,
                CameraPrenotata = camera,
                DataPrenotazione = dtpDataPrenotazione.Value,
                NumeroPrenotazione = numPrenotazione,
                Anno = dtpDataPrenotazione.Value.Year,
                PeriodoDal = dtpPeriodoDal.Value,
                PeriodoAl = dtpPeriodoAl.Value,
                Caparra = caparra,
                Trattamento = trattamentoPrenotazione
            };

            prenotazioneDaAggiungere.CalcolaTariffaPrenotazione();
            Albergo.Add(prenotazioneDaAggiungere);

            MessageBox.Show("La prenotazione è stata aggiunta",
                "Informazione", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
