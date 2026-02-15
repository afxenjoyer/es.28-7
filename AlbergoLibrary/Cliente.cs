namespace AlbergoLibrary
{
    public class Cliente
    {
        public string CodiceFiscale { get; set; }
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string Citta { get; set; }
        public string Provincia { get; set; }
        public string Email { get; set; }
        public Int64 NumeroTelefono { get; set; }
        public Int64 NumeroCellulare { get; set; }

        public override string ToString()
        {
            return $"Codice Fiscale:{CodiceFiscale} Nome:{Nome} Cognome:{Cognome} Email:{Email} Num.Telefono:{NumeroTelefono} Num.Cellulare:{NumeroCellulare}";
        }
    }
}
