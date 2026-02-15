using AlbergoLibrary;

var albergo = new List<Prenotazione>();
int scelta = -1;
while (scelta != 0)
{
    Console.WriteLine("Menù Principale:");
    Console.WriteLine("1|Aggiungi una prenotazione");
    Console.WriteLine("2|Cerca una prenotazione");
    Console.WriteLine("0|Esci dal programma");

    Console.WriteLine("Inserisci la tua scelta:");
    if (!int.TryParse(Console.ReadLine(), out scelta))
    {
        scelta = -1;
    }

    switch (scelta)
    {
        case 1:
            AggiungiPrenotazione();
            break;
        case 2:
            CercaPrenotazione();
            break;
        case 0:
            Console.WriteLine("Arrivederci");
            break;
        default:
            Console.WriteLine("ERRORE: Il comando inserito non è stato riconosciuto");
            break;
    }
}
void AggiungiPrenotazione()
{
    Console.WriteLine("DATI CLIENTE:");

    Console.WriteLine("Inserisci il codice fiscale del cliente");
    string codiceFiscaleCliente = Console.ReadLine();

    Console.WriteLine("Inserisci il nome del cliente");
    string nomeCliente = Console.ReadLine();

    Console.WriteLine("Inserisci il cognome del cliente");
    string cognomeCliente = Console.ReadLine();

    Console.WriteLine("Inserisci la città del cliente");
    string cittaCliente = Console.ReadLine();

    Console.WriteLine("Inserisci la provincia del cliente");
    string provinciaCliente = Console.ReadLine();

    Console.WriteLine("Inserisci l'email del cliente");
    string emailCliente = Console.ReadLine();

    Console.WriteLine("Inserisci il numero di telefono del cliente");
    uint numTelefonoCliente;
    while (!uint.TryParse(Console.ReadLine(), out numTelefonoCliente))
    {
        Console.WriteLine("ERRORE: L'input inserito non è un numero");
    }

    Console.WriteLine("Inserisci il numero di cellulare del cliente");
    uint numCellulareCliente;
    while (!uint.TryParse(Console.ReadLine(), out numCellulareCliente))
    {
        Console.WriteLine("ERRORE: L'input inserito non è un numero");
    }

    var clientePrenotazione = new Cliente()
    {
        CodiceFiscale = codiceFiscaleCliente,
        Nome = nomeCliente,
        Cognome = cognomeCliente,
        Citta = cittaCliente,
        Provincia = provinciaCliente,
        Email = emailCliente,
        NumeroTelefono = numTelefonoCliente,
        NumeroCellulare = numCellulareCliente
    };

    Console.WriteLine("DATI CAMERA:");

    Console.WriteLine("Inserisci il numero della camera");
    int numCamera;
    while (!int.TryParse(Console.ReadLine(), out numCamera))
    {
        Console.WriteLine("ERRORE: L'input inserito non è un numero");
    }

    Console.WriteLine("Inserisci la descrizione della camera");
    string descrizioneCamera = Console.ReadLine();

    Console.WriteLine("Inserisci il tipo della camera");
    Console.WriteLine("1|Camera Singola");
    Console.WriteLine("2|Camera Doppia");
    int sceltaCamera = -1;
    while (sceltaCamera == -1)
    {
        if (!int.TryParse(Console.ReadLine(), out sceltaCamera))
        {
            Console.WriteLine("ERRORE: L'input inserito non corrisponde ad una scelta");
            sceltaCamera = -1;
        }
        else if (sceltaCamera != 1 && sceltaCamera != 2)
        {
            Console.WriteLine("ERRORE: L'input inserito non corrisponde ad una scelta");
            sceltaCamera = -1;
        }
    }

    TipoCamera tipoCamera;
    if (sceltaCamera == 1) 
    { 
        tipoCamera = TipoCamera.Singola;
    }
    else
    {
        tipoCamera = TipoCamera.Doppia;
    }

    var cameraPrenotazione = new Camera()
    {
        NumeroCamera = numCamera,
        Descrizione = descrizioneCamera,
        TipoCamera = tipoCamera
    };

    Console.WriteLine("DATI PRENOTAZIONE");
    Console.WriteLine("Inserisci la data di prenotazione");
    var dataPrenotazione = new DateTime();
    while (!DateTime.TryParse(Console.ReadLine(), out dataPrenotazione))
    {
        Console.WriteLine("ERRORE: L'input inserito non è una data");
    }

    int numPrenotazione = 1;
    foreach (var prenotazione in albergo)
    {
        if (prenotazione.Anno == dataPrenotazione.Year)
        {
            numPrenotazione++;
        }
    }

    //Console.WriteLine("Inserisci il numero della prenotazione");
    //while (!int.TryParse(Console.ReadLine(), out numPrenotazione))
    //{
    //    Console.WriteLine("ERRORE: L'input inserito non è un numero");
    //}

    Console.WriteLine("Inserisci la data di check-in");
    var dataCheckInPrenotazione = new DateTime();
    while (!DateTime.TryParse(Console.ReadLine(), out dataCheckInPrenotazione))
    {
        Console.WriteLine("ERRORE: L'input inserito non è una data");
    }

    Console.WriteLine("Inserisci la data di check-out");
    var dataCheckOutPrenotazione = new DateTime();
    while (!DateTime.TryParse(Console.ReadLine(), out dataCheckOutPrenotazione))
    {
        Console.WriteLine("ERRORE: L'input inserito non è una data");
    }

    Console.WriteLine("Inserisci la caparra confirmatoria");
    float caparraPrenotazione;
    while (!float.TryParse(Console.ReadLine(), out caparraPrenotazione))
    {
        Console.WriteLine("ERRORE: L'input inserito non è un numero");
    }

    Console.WriteLine("Inserisci il trattamento della prenotazione");
    Console.WriteLine("1|Mezza Pensione");
    Console.WriteLine("2|Pensione Completa");
    Console.WriteLine("3|Pernottamento con Prima Colazione");
    int sceltaTrattamento = -1;
    while (sceltaTrattamento == -1)
    {
        if (!int.TryParse(Console.ReadLine(), out sceltaTrattamento))
        {
            Console.WriteLine("ERRORE: L'input inserito non corrisponde ad una scelta");
            sceltaTrattamento = -1;
        }
        else if (sceltaTrattamento != 1 && sceltaTrattamento != 2 && sceltaTrattamento != 3)
        {
            Console.WriteLine("ERRORE: L'input inserito non corrisponde ad una scelta");
            sceltaTrattamento = -1;
        }
    }

    Trattamento trattamentoPrenotazione;
    if (sceltaTrattamento == 1)
    {
        trattamentoPrenotazione = Trattamento.MezzaPensione;
    }
    else if (sceltaTrattamento == 2)
    {
        trattamentoPrenotazione = Trattamento.PensioneCompleta;
    }
    else
    {
        trattamentoPrenotazione = Trattamento.MezzaPensione;
    }

    var prenotazioneDaAggiungere = new Prenotazione()
    {
        Cliente = clientePrenotazione,
        CameraPrenotata = cameraPrenotazione,
        DataPrenotazione = dataPrenotazione,
        NumeroPrenotazione = numPrenotazione,
        Anno = dataPrenotazione.Year,
        PeriodoDal = dataCheckInPrenotazione,
        PeriodoAl = dataCheckOutPrenotazione,
        Caparra = caparraPrenotazione,
        Trattamento = trattamentoPrenotazione,
    };
    prenotazioneDaAggiungere.CalcolaTariffaPrenotazione();

    albergo.Add(prenotazioneDaAggiungere);
    Console.WriteLine("La prenotazione è stata aggiunta\n");
}

void CercaPrenotazione()
{
    if (albergo.Count == 0)
    {
        Console.WriteLine("Non ci sono prenotazioni da cercare");
        return;
    }

    Console.WriteLine("Come vuoi cercare la prenotazione?");
    Console.WriteLine("1|Numero e anno");
    Console.WriteLine("2|Nome/Cognome Cliente");
    Console.WriteLine("3|Data Prenotazione");
    Console.WriteLine("0|Torna al Menù Principale");

    int sceltaRicerca = -1;
    while (sceltaRicerca != 0)
    {
        if (!int.TryParse(Console.ReadLine(), out sceltaRicerca))
        {
            sceltaRicerca = -1;
        }

        switch (sceltaRicerca)
        {
            case 1:
                Console.WriteLine("Inserisci l'anno della prenotazione");
                int cercaAnno = 0;
                if (!int.TryParse(Console.ReadLine(), out cercaAnno))
                {
                    Console.WriteLine("ERRORE: L'input inserito non è un numero");
                }

                Console.WriteLine("Inserisci il numero della prenotazione");
                int cercaNumero = 0;
                if (!int.TryParse(Console.ReadLine(), out cercaNumero))
                {
                    Console.WriteLine("ERRORE: L'input inserito non è un numero");
                }

                Console.WriteLine();
                foreach (var prenotazione in albergo)
                {
                    if (prenotazione.Anno == cercaAnno)
                    {
                        if (prenotazione.NumeroPrenotazione == cercaNumero)
                        {
                            Console.WriteLine(prenotazione + "\n");
                        }
                    }
                }
                return;
            case 2:
                Console.WriteLine("Inserisci il nome del cliente");
                string cercaNome = Console.ReadLine().ToUpper();

                Console.WriteLine("Inserisci il cognome del cliente");
                string cercaCognome = Console.ReadLine().ToUpper();

                Console.WriteLine();
                foreach (var prenotazione in albergo)
                {
                    if (prenotazione.Cliente.Nome.ToUpper() == cercaNome &&
                        prenotazione.Cliente.Cognome.ToUpper() == cercaCognome)
                    {
                        Console.WriteLine(prenotazione);
                    }
                }
                return;
            case 3:
                Console.WriteLine("Inserisci la data di prenotazione");

                DateTime cercaData;
                while (!DateTime.TryParse(Console.ReadLine(), out cercaData))
                {
                    Console.WriteLine("L'input inserito non corrisponde ad una data");
                }

                foreach (var prenotazione in albergo)
                {
                    if (prenotazione.DataPrenotazione == cercaData)
                    {
                        Console.WriteLine(prenotazione);
                    }
                }
                return;
            case 0:
                break;
            default:
                Console.WriteLine("ERRORE: L'input non corrisponde ad una scelta proposta");
                break;
        }
    }
}