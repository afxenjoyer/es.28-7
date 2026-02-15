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
    public partial class CercaPrenotazione : Form
    {
        public List<Prenotazione> Albergo;
        public CercaPrenotazione(List<Prenotazione> albergo)
        {
            InitializeComponent();
            Albergo = albergo;
        }

        private void radNumAnno_Click(object sender, EventArgs e)
        {
            dtpDataPrenotazione.Hide();
            dtpDataPrenotazione.Location = new Point(297, 12);

            txtInput1.Clear();
            txtInput1.Show();
            txtInput1.PlaceholderText = "Numero Prenotazione";

            txtInput2.Clear();
            txtInput2.Show();
            txtInput2.PlaceholderText = "Anno Prenotazione";
        }

        private void radNomeCognome_Click(object sender, EventArgs e)
        {
            dtpDataPrenotazione.Hide();
            dtpDataPrenotazione.Location = new Point(297, 12);

            txtInput1.Clear();
            txtInput1.Show();
            txtInput1.PlaceholderText = "Nome Cliente";

            txtInput2.Clear();
            txtInput2.Show();
            txtInput2.PlaceholderText = "Cognome Cliente";
        }

        private void radDataPrenotazione_CheckedChanged(object sender, EventArgs e)
        {
            txtInput1.Hide();
            txtInput2.Hide();

            dtpDataPrenotazione.Location = txtInput1.Location;
            dtpDataPrenotazione.Show();
        }

        private void btnCerca_Click(object sender, EventArgs e)
        {
            if (radNumAnno.Checked)
            {
                int cercaNumero = 0;
                if (!int.TryParse(txtInput1.Text, out cercaNumero))
                {
                    MessageBox.Show("Il Numero Prenotazione inserito non è un numero",
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int cercaAnno = 0;
                if (!int.TryParse(txtInput2.Text, out cercaAnno))
                {
                    MessageBox.Show("L'anno inserito non è un numero",
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                List<Prenotazione> prenotazioniTrovate = new List<Prenotazione>();
                foreach (var prenotazione in Albergo)
                {
                    if (prenotazione.Anno == cercaAnno)
                    {
                        if (prenotazione.NumeroPrenotazione == cercaNumero)
                        {
                            prenotazioniTrovate.Add(prenotazione);
                        }
                    }
                }

                if (prenotazioniTrovate.Count == 0)
                {
                    MessageBox.Show("Non è stata trovata nessuna prenotazione",
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var dialogTrovato = new frmPrenotazioniTrovate(prenotazioniTrovate);
                dialogTrovato.ShowDialog();
            }
            else if (radNomeCognome.Checked)
            {
                string cercaNome = txtInput1.Text.ToUpper();
                string cercaCognome = txtInput2.Text.ToUpper();

                List<Prenotazione> prenotazioniTrovate = new List<Prenotazione>();
                foreach (var prenotazione in Albergo)
                {
                    if (prenotazione.Cliente.Nome.ToUpper() == cercaNome &&
                        prenotazione.Cliente.Cognome.ToUpper() == cercaCognome)
                    {
                        prenotazioniTrovate.Add(prenotazione);
                    }
                }

                if (prenotazioniTrovate.Count == 0)
                {
                    MessageBox.Show("Non è stata trovata nessuna prenotazione",
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var dialogTrovato = new frmPrenotazioniTrovate(prenotazioniTrovate);
                dialogTrovato.ShowDialog();
            }
            else if (radDataPrenotazione.Checked)
            {
                DateTime cercaData = dtpDataPrenotazione.Value;

                List<Prenotazione> prenotazioniTrovate = new List<Prenotazione>();
                foreach (var prenotazione in Albergo)
                {
                    if (prenotazione.DataPrenotazione.Date == cercaData.Date)
                    {
                        prenotazioniTrovate.Add(prenotazione);
                    }
                }

                if (prenotazioniTrovate.Count == 0)
                {
                    MessageBox.Show("Non è stata trovata nessuna prenotazione",
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var dialogTrovato = new frmPrenotazioniTrovate(prenotazioniTrovate);
                dialogTrovato.ShowDialog();
            }
            else
            {
                MessageBox.Show("Errore sconosciuto", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
