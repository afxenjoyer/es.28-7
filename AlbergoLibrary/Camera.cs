namespace AlbergoLibrary;

public class Camera
{
    public int NumeroCamera { get; set; }
    public string Descrizione { get; set; }
    public TipoCamera TipoCamera { get; set; }

    public override string ToString()
    {
        return $"Numero Camera:{NumeroCamera} Descrizione:{Descrizione} Tipo Camera:{TipoCamera}";
    }
}

public enum TipoCamera
{
    Singola,
    Doppia
}