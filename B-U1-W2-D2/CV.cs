using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace B_U1_W2_D2
{
    public class CV
    {
        public InformazioniPersonali? _informazioniPersonali;
        public Studi? _studi;
        public Impiego? _impiego;


        private static string Tastiera(string msg)
        {
            Console.WriteLine(msg);
            return Console.ReadLine();
        }


        private static List<CV> Clienti { get; } = new List<CV>();
        public static void CreaCv()
        {

            var nuovoCV = new CV();
            nuovoCV._informazioniPersonali = new InformazioniPersonali(
                Tastiera("Inserisci il nome"),
                Tastiera("Inserisci il cognome"),
                Tastiera("Inserisci il numero di telefono"),
                Tastiera("Inserisci l'email")
            );

            nuovoCV._studi = new Studi(
                Tastiera("Inserisci la qualifica"),
                Tastiera("Inserisci l'istituto"),
                Tastiera("Inserisci il tipo di corso (es. Laurea, Diploma...)"),
                Tastiera("Dal (anno)"),
                Tastiera("Al (anno)")
            );

            var esperienza = new Esperienza(
                Tastiera("Inserisci il nome dell'azienda"),
                Tastiera("Inserisci il titolo del lavoro"),
                Tastiera("Dal (anno)"),
                Tastiera("Al (anno)"),
                Tastiera("Inserisci la descrizione del lavoro"),
                Tastiera("Inserisci i compiti principali")
            );

            nuovoCV._impiego = new Impiego();


            Clienti.Add(nuovoCV);


        }
        public static void ListaCV()
        {

        }
        public void Menu()
        {
            int Scelta = int.Parse(Tastiera("""
1.Carica CV
2.Lista CV
3.Esci
"""));


            switch (Scelta)
            {
                case 1:
                    CreaCv();
                    Menu();
                    break;
                case 2:

                    break;
                case 3:
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Questa funzione non è presente");
                    Menu();
                    break;

            }
        }








    }
}
