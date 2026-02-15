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
    public partial class frmPrenotazioniTrovate : Form
    {
        public List<Prenotazione> PrenotazioniTrovate;
        public frmPrenotazioniTrovate(List<Prenotazione> prenotazioniTrovate)
        {
            InitializeComponent();
            PrenotazioniTrovate = prenotazioniTrovate;
        }

        private void frmPrenotazioniTrovate_Load(object sender, EventArgs e)
        {
            lstPrenotazioni.DataSource = PrenotazioniTrovate;
        }

        private void lstPrenotazioni_DoubleClick(object sender, EventArgs e)
        {
            if (lstPrenotazioni.SelectedIndex == -1)
                return;

            var dialogInfo = new frmInfoPrenotazione((Prenotazione)lstPrenotazioni.Items[lstPrenotazioni.SelectedIndex]);
            dialogInfo.ShowDialog();
        }
    }
}
