using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace B_U1_W2_D2
{
    public class InformazioniPersonali
    {
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public InformazioniPersonali(string nome, string cognome, string telefono, string email)
        {
            Nome = nome;
            Cognome = cognome;
            Telefono = telefono;
            Email = email;
        }
    }
}
