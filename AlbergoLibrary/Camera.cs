namespace AlbergoLibrary;

public class Camera
{
    public int NumeroCamera { get; set; }
    public string Descrizione { get; set; }
    public TipoCamera TipoCamera { get; set; }

    public override string ToString()
    {
        if (TipoCamera == TipoCamera.Singola)
        {
            return $"Numero Camera:{NumeroCamera} Descrizione:{Descrizione} Tipo Camera:Singola";
        }
        return $"Numero Camera:{NumeroCamera} Descrizione:{Descrizione} Tipo Camera:Doppia";
    }
}

public enum TipoCamera
{
    Singola,
    Doppia
}