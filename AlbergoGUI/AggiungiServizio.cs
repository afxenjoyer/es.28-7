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
    public partial class frmAggiungiServizio : Form
    {
        public Servizio ServizioDaAggiungere;
        public frmAggiungiServizio()
        {
            InitializeComponent();
        }

        private void btnAggiungiServizio_Click(object sender, EventArgs e)
        {
            ServizioDaAggiungere = new Servizio()
            {
                Descrizione = txtDescrizione.Text,
                Quantità = (int)nudQuantita.Value,
                Data = dtpDataServizio.Value,
            };

            if (radUnita.Checked)
            {
                ServizioDaAggiungere.EComprensivoDiUnita = true;
            }
            else if (radGiornaliero.Checked)
            {
                ServizioDaAggiungere.EComprensivoDiUnita = false;
            }
            else
            {
                MessageBox.Show("Bisogna indicare un Metodo di Pagamento",
                    "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!float.TryParse(txtPrezzo.Text, out float prezzo))
            {
                MessageBox.Show("Il prezzo inserito non è un numero",
                    "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ServizioDaAggiungere.Prezzo = prezzo;
            this.Close();
        }
    }
}
