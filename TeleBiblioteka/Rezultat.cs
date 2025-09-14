using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeleBiblioteka
{
    [Serializable]
    public class Rezultat
    {
        public Ispitanik Ucesnik { get; set; }
        public List<Reakcija> Reakcije { get; set; } = new(); // lista dogadjaja
    }

}

