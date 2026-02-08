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

        private void frmMenuPrincipale_Load(object sender, EventArgs e)
        {
            lstMenuPrincipale.DataSource = Albergo;
        }

        private void btnAggiungiPrenotazione_Click(object sender, EventArgs e)
        {
            var dialogAggiungi = new AggiungiPrenotazione();
            dialogAggiungi.ShowDialog();
        }

        private void btnCercaPrenotazione_Click(object sender, EventArgs e)
        {
            if (Albergo.Count == 0)
            {
                MessageBox.Show("Non ci sono prenotazioni da cercare",
                    "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var dialogCerca = new CercaPrenotazione();
            dialogCerca.ShowDialog();
        }
    }
}
