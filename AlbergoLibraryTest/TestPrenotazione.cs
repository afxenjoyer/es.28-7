using AlbergoLibrary;

namespace AlbergoLibraryTest
{
    [TestClass]
    public class TestPrenotazione
    {
        [TestMethod]
        public void TestCalcolaTariffaPrenotazione()
        {
            Cliente cliente = new Cliente()
            {
                CodiceFiscale = "testCodice",
                Nome = "Tizio",
                Cognome = "Caio",
                Citta = "Modena",
                Provincia = "PZ",
                Email = "testEmail",
                NumeroTelefono = 123456,
                NumeroCellulare = 098765
            };

            Camera camera = new Camera()
            {
                NumeroCamera = 11,
                Descrizione = "testCamera",
                TipoCamera = TipoCamera.Singola
            };

            Prenotazione prenotazione = new Prenotazione()
            {
                Cliente = cliente,
                CameraPrenotata = camera,
                DataPrenotazione = new DateTime(2025, 6, 23),
                NumeroPrenotazione = 13,
                Anno = 2025,
                PeriodoDal = new DateTime(2025, 6, 23),
                PeriodoAl = new DateTime(2025, 6, 27),
                Caparra = (float)20.9,
                Trattamento = Trattamento.MezzaPensione
            };
            prenotazione.CalcolaTariffaPrenotazione();

            Assert.AreEqual((float)36.1, prenotazione.TariffaApplicata);
        }
    }
}