namespace AlbergoLibrary;

public class Prenotazione
{
    public Cliente Cliente { get; set; }
    public Camera CameraPrenotata { get; set; }
    public DateTime DataPrenotazione { get; set; }
    public int NumeroPrenotazione { get; set; }
    public int Anno { get; set; }
    public DateTime PeriodoDal { get; set; }
    public DateTime PeriodoAl { get; set; }
    public float Caparra { get; set; }
    public float TariffaApplicata { get; set; }
    public Trattamento Trattamento { get; set; }
    public List<Servizio> Servizi { get; set; } = new List<Servizio>();

    public override string ToString()
    {
        string tipoTrattamento;
        switch (Trattamento)
        {
            case Trattamento.MezzaPensione: tipoTrattamento = "Mezza Pensione"; break;
            case Trattamento.PensioneCompleta: tipoTrattamento = "Pensione Completa"; break;
            case Trattamento.ConPrimaColazione: tipoTrattamento = "Pernottamento con Prima Colazione"; break;
            default: tipoTrattamento = "ERRORE"; break;
        }

        return $"Cliente: {Cliente}\n" +
               $"Camera Prenotata: {CameraPrenotata}\n" +
               $"Data Prenotazione:{DataPrenotazione:d} Num.Presentazione:{NumeroPrenotazione} Anno:{Anno} Dal:{PeriodoDal:d} Al:{PeriodoAl:d}\n" +
               $"Caparra:{Caparra:0.00}€ Tariffa:{TariffaApplicata:0.00}€ Trattamento:{tipoTrattamento}";
    }

    public void CalcolaTariffaPrenotazione()
    {
        float tariffaApplicata = 0;
        switch (Trattamento)
        {
            case Trattamento.MezzaPensione: tariffaApplicata += (float)20.5; break;
            case Trattamento.PensioneCompleta: tariffaApplicata += (float)40.78; break;
            case Trattamento.ConPrimaColazione: tariffaApplicata += (float)22.5; break;
        }

        switch (CameraPrenotata.TipoCamera)
        {
            case TipoCamera.Singola: tariffaApplicata += (float)15.6; break;
            case TipoCamera.Doppia: tariffaApplicata += (float)16.9; break;
        }

        TariffaApplicata = tariffaApplicata;
    }
}

public enum Trattamento
{
    MezzaPensione,
    PensioneCompleta,
    ConPrimaColazione
}