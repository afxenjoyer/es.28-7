namespace AlbergoLibrary;

public class Servizio
{
    public string Descrizione { get; set; }
    public int Quantità { get; set; }
    public DateTime Data { get; set; }
    public bool EComprensivoDiUnita { get; set; }
    public float Prezzo { get; set; }

    public override string ToString()
    {
        if (EComprensivoDiUnita)
            return $"Descrizione:{Descrizione} Quantità:{Quantità} Data:{Data:d} Prezzo per Unità:{Prezzo:0.00}€";
        
        return $"Descrizione:{Descrizione} Quantità:{Quantità} Data:{Data:d} Prezzo al Giorno:{Prezzo:0.00}€";
    }
}