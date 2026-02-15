using AlbergoLibrary;

namespace AlbergoGUI
{
    public partial class frmMenuPrincipale : Form
    {
        public List<Prenotazione> Albergo = new List<Prenotazione>();
        public frmMenuPrincipale()
        {
            InitializeComponent();
        }

        private void btnAggiungiPrenotazione_Click(object sender, EventArgs e)
        {
            var dialogAggiungi = new AggiungiPrenotazione(Albergo);
            dialogAggiungi.ShowDialog();
        }

        private void btnCercaPrenotazione_Click(object sender, EventArgs e)
        {
            if (Albergo.Count == 0)
            {
                MessageBox.Show("Non ci sono prenotazioni da cercare",
                    "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // return;
            }

            var dialogCerca = new CercaPrenotazione(Albergo);
            dialogCerca.ShowDialog();
        }
    }
}
