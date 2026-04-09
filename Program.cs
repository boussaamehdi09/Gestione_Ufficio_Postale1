namespace Gestione_Ufficio_Postale
{
    internal class Program
    {
        static void AccettazioneCliente(List<string> listaSpedizioni, List<string> listaFinanziaria, List<string> listaSPID)
        {
            bool chiusura = false;
            Console.WriteLine("in che servizio devi andare");
            Console.WriteLine("1) Coda Spedizioni (Per pacchi e raccomandate)");
            Console.WriteLine("2) Coda Finanziaria (Per bollettini, prelievi, pensioni)");
            Console.WriteLine("3) Coda SPID (Per identità digitale)");
            int sceltaServizio = 0;
            if (chiusura == false)
            {
                if (sceltaServizio == 1)
                {
                    Console.Write("dimmi il tuo nome : ");
                    string nome = Console.ReadLine();

                    Console.Write("dimmi la tua età : ");
                    int eta = Convert.ToInt32(Console.ReadLine());
                    if (eta >= 65)
                    {
                        listaSpedizioni.Add(nome);
                    }
                    else
                    {
                        listaSpedizioni.Insert(listaSpedizioni.Count / 2, nome);
                    }
                }
                if (sceltaServizio == 2)
                {
                    Console.Write("dimmi il tuo nome : ");
                    string nome = Console.ReadLine();

                    Console.Write("dimmi la tua eta : ");
                    int eta = Convert.ToInt32(Console.ReadLine());
                    if (eta >= 65)
                    {
                        listaFinanziaria.Add(nome);
                    }
                    else
                    {
                        listaFinanziaria.Insert(listaFinanziaria.Count / 2, nome);
                    }
                }
                if (sceltaServizio == 3)
                {
                    Console.Write("dimmi il tuo nome : ");
                    string nome = Console.ReadLine();

                    Console.Write("dimmi la tua eta : ");
                    int eta = Convert.ToInt32(Console.ReadLine());
                    if (eta >= 18)
                    {
                        Console.WriteLine("si puoi entrare perchè hai almeno 18 anni");
                        if (eta >= 65)
                        {
                            listaSPID.Add(nome);
                        }
                        else
                        {
                            listaSPID.Insert(listaSPID.Count / 2, nome);
                        }
                    }
                    else
                    {
                        Console.WriteLine("il cliente non puo entrare perchè è ancora minorenne");
                        chiusura = true;
                    }

                }
            }
        }
        static void ServiCliente(List<string> listaSpedizioni, List<string> listaFinanziaria, List<string> listaSPID, ref int spedizione, ref int spid, ref int finanziaria)
        {
            Console.WriteLine("in che servizio devi andare");
            Console.WriteLine("1) Coda Spedizioni (Per pacchi e raccomandate)");
            Console.WriteLine("2) Coda Finanziaria (Per bollettini, prelievi, pensioni)");
            Console.WriteLine("3) Coda SPID (Per identità digitale)");
            int sceltaServizio = 0;
            if (sceltaServizio == 1)
            {
                if (listaSpedizioni[0] == "")
                {
                    Console.WriteLine("la lista è vuota");

                }
                else
                {
                    listaSpedizioni.RemoveAt(0);
                    spedizione++;
                }
            }
            if (sceltaServizio == 2)
            {
                if (listaFinanziaria[0] == "")
                {
                    Console.WriteLine("la lista è vuota");

                }
                else
                {
                    listaFinanziaria.RemoveAt(0);
                    finanziaria++;
                }
            }
            if (sceltaServizio == 3)
            {
                if (listaSPID[0] == "")
                {
                    Console.WriteLine("la lista è vuota");

                }
                else
                {
                    listaSPID.RemoveAt(0);
                    spid++;
                }
            }
        }
        static void GestioneErroreBiglietto(List<string> listaSpedizioni, List<string> listaFinanziaria, List<string> listaSPID)
        {
            Console.WriteLine("dimmi il tuo nome");
            string nome = Console.ReadLine();
            if (listaSPID.Contains(nome))
            {
                Console.WriteLine("in che servizio devi andare");
                Console.WriteLine("1) Coda Spedizioni (Per pacchi e raccomandate)");
                Console.WriteLine("2) Coda Finanziaria (Per bollettini, prelievi, pensioni)");
                Console.WriteLine("3) Coda SPID (Per identità digitale)");
                int sceltaServizio = 0;
                if (sceltaServizio == 1)
                {
                    Console.WriteLine("sei stato messo in coda Spedizioni");
                    listaSpedizioni.Add(nome);
                }
                if (sceltaServizio == 2)
                {
                    Console.WriteLine("sei stato messo in coda Finanziaria");
                    listaFinanziaria.Add(nome);
                }
            }
            else if (listaFinanziaria.Contains(nome))
            {
                Console.WriteLine("in che servizio devi andare");
                Console.WriteLine("1) Coda Spedizioni (Per pacchi e raccomandate)");
                Console.WriteLine("2) Coda Finanziaria (Per bollettini, prelievi, pensioni)");
                Console.WriteLine("3) Coda SPID (Per identità digitale)");
                int sceltaServizio = 0;
                if (sceltaServizio == 1)
                {
                    Console.WriteLine("sei stato messo in coda Spedizioni");
                    listaSpedizioni.Add(nome);
                }
                if (sceltaServizio == 3)
                {
                    Console.WriteLine("sei stato messo in coda SPID");
                    listaSPID.Add(nome);
                }
            }
            else if (listaSpedizioni.Contains(nome))
            {
                Console.WriteLine("in che servizio devi andare");
                Console.WriteLine("1) Coda Spedizioni (Per pacchi e raccomandate)");
                Console.WriteLine("2) Coda Finanziaria (Per bollettini, prelievi, pensioni)");
                Console.WriteLine("3) Coda SPID (Per identità digitale)");
                int sceltaServizio = 0;
                if (sceltaServizio == 3)
                {
                    Console.WriteLine("sei stato messo in coda SPID");
                    listaSPID.Add(nome);
                }
                if (sceltaServizio == 2)
                {
                    Console.WriteLine("sei stato messo in coda Finanziaria");
                    listaFinanziaria.Add(nome);
                }
            }
            else
            {
                Console.WriteLine("non sei presente in nessuna lista");
            }
        }
        static void PanoramicaUfficio(List<string> listaSpedizioni, List<string> listaFinanziaria, List<string> listaSPID, int spedizione = 0, int spid = 0, int finanziaria = 0)
        {
            int totSpedizioni = listaSpedizioni.Count;
            int totFinanziaria = listaFinanziaria.Count;
            int totSPID = listaSPID.Count;
            Console.WriteLine("persone in fila spedizioni : " + totSpedizioni);
            Console.WriteLine("persone in fila finanziaia : " + totFinanziaria);
            Console.WriteLine("persone in fila SPID : " + totSPID);

            foreach (string nome in listaSpedizioni)
            {
                Console.WriteLine("fila spedizioni " + nome);
            }
            foreach (string nome in listaFinanziaria)
            {
                Console.WriteLine("fila finanziaria " + nome);
            }
            foreach (string nome in listaSPID)
            {
                Console.WriteLine("fila SPID " + nome);
            }
            Console.WriteLine("in fila spedizioni ci sono " + listaSpedizioni);
            Console.WriteLine("in fila SPID ci sono " + spid);
            Console.WriteLine("in fila finanziaria ci sono " + listaFinanziaria);
        }
        static void ChiusuraAnticipataSportelloSPID(List<string> listaSpedizioni, List<string> listaFinanziaria, List<string> listaSPID)
        {
            for (int i = 0; i < listaSPID.Count; i++)
            {
                listaFinanziaria.Add(listaSPID[i]);
                listaSPID.RemoveAt(0);
            }
        }
        static void PuliziaSistema(List<string> listaSpedizioni, List<string> listaFinanziaria, List<string> listaSPID)
        {
            char[] alfabeto = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
        }
        static void ChiusuraUfficio(List<string> listaSpedizioni, List<string> listaFinanziaria, List<string> listaSPID)
        {
            for (int i = 0; i < listaSPID.Count; i++)
            {
                listaSPID.RemoveAt(0);
            }
            for (int i = 0; i < listaSpedizioni.Count; i++)
            {
                listaSpedizioni.RemoveAt(0);
            }
            for (int i = 0; i < listaFinanziaria.Count; i++)
            {
                listaFinanziaria.RemoveAt(0);
            }

        }
        static void Main(string[] args)
        {
            List<string> listaSpedizioni = new List<string>();
            List<string> listaFinanziaria = new List<string>();
            List<string> listaSPID = new List<string>();
            bool menu = true;
            int spedizione = 0, spid = 0, finanziaria = 0;
            while (menu)
            {
                Console.WriteLine("scelta funzione");
                Console.WriteLine("1) Accettazione Cliente ");
                Console.WriteLine("2) Servi Cliente");
                Console.WriteLine("3) Gestione Errore Biglietto");
                Console.WriteLine("4) Panoramica Ufficio");
                Console.WriteLine("5) Chiusura Anticipata Sportello SPID");
                Console.WriteLine("6) Pulizia Sistema");
                Console.WriteLine("7) Chiusura Ufficio ");
                int sceltaFunzione = 0;
                if (sceltaFunzione == 1)
                {
                    AccettazioneCliente(listaSpedizioni, listaFinanziaria, listaSPID);
                }
                else if (sceltaFunzione == 2)
                {
                    ServiCliente(listaSpedizioni, listaFinanziaria, listaSPID,ref spedizione,ref spid,ref finanziaria);
                }
                else if (sceltaFunzione == 3)
                {
                    GestioneErroreBiglietto(listaSpedizioni, listaFinanziaria, listaSPID);
                }
                else if (sceltaFunzione == 4)
                {
                    PanoramicaUfficio(listaSpedizioni, listaFinanziaria, listaSPID, spedizione, spid, finanziaria);
                }
                else if (sceltaFunzione == 5)
                {
                    ChiusuraAnticipataSportelloSPID(listaSpedizioni, listaFinanziaria, listaSPID);
                }
                else if (sceltaFunzione == 6)
                {

                }
                else if (sceltaFunzione == 7)
                {
                    ChiusuraUfficio(listaSpedizioni, listaFinanziaria, listaSPID);
                }
                else
                {
                    Console.WriteLine("hai sbagliato");
                }

            }
        }
    }
}
