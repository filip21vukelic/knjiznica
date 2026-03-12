using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_Teretana
{
    internal class Korisnik
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string BrojIskaznice { get; set; }

        public Korisnik(string ime, string prezime, string Broj_Iskaznice)
        {
            Ime = ime;
            Prezime = prezime;
            BrojIskaznice = Broj_Iskaznice;
        }
    }
}
