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
    public partial class frmInfoPrenotazione : Form
    {
        public Prenotazione PrenotazioneSelezionata;
        public frmInfoPrenotazione(Prenotazione prenotazioneSelezionata)
        {
            InitializeComponent();
            PrenotazioneSelezionata = prenotazioneSelezionata;
        }

        private void frmInfoPrenotazione_Load(object sender, EventArgs e)
        {
            lblDatiCliente.Text = PrenotazioneSelezionata.Cliente.ToString();
            lblDatiCamera.Text = PrenotazioneSelezionata.CameraPrenotata.ToString();
            dtpDataPrenotazione.Value = PrenotazioneSelezionata.DataPrenotazione;
            lblDatiNumPrenotazione.Text = PrenotazioneSelezionata.NumeroPrenotazione.ToString();
            dtpCheckIn.Value = PrenotazioneSelezionata.PeriodoDal;
            dtpCheckOut.Value = PrenotazioneSelezionata.PeriodoAl;
            lblDatiCaparra.Text = PrenotazioneSelezionata.Caparra.ToString("0.00") + "€";
            lblDatiTariffaApplicata.Text = PrenotazioneSelezionata.TariffaApplicata.ToString("0.00") + "€";
            lblDatiTrattamento.Text = PrenotazioneSelezionata.Trattamento.ToString();
            lstServizi.DataSource = PrenotazioneSelezionata.Servizi;
        }

        private void btnAggiungiServizio_Click(object sender, EventArgs e)
        {
            var dialogAggiungiServizio = new frmAggiungiServizio();
            dialogAggiungiServizio.ShowDialog();
            PrenotazioneSelezionata.Servizi.Add(dialogAggiungiServizio.ServizioDaAggiungere);

            lstServizi.DataSource = null;
            lstServizi.DataSource = PrenotazioneSelezionata.Servizi;
        }

        private void btnRimuoviServizio_Click(object sender, EventArgs e)
        {
            if (lstServizi.SelectedIndex == -1)
                return;

            PrenotazioneSelezionata.Servizi.RemoveAt(lstServizi.SelectedIndex);

            lstServizi.DataSource = null;
            lstServizi.DataSource = PrenotazioneSelezionata.Servizi;
        }
    }
}
