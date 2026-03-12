using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_Teretana
{
    internal class Knjige
    {
        public string Autor { get; set; }
        public string NazivKnjige { get; set; }
        
        public string Količina { get; set; }

        public Knjige(string autor, string Naziv_Knjige, string količina)
        {
            Autor = autor;
            NazivKnjige = Naziv_Knjige;
            Količina = količina;
        }
    }
}
