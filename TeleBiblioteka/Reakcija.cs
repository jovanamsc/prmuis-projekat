using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeleBiblioteka
{
    [Serializable]
    public class Reakcija
    {
        public int IspitanikID { get; set; }
        public DateTime VremePritiska { get; set; }
        public DateTime VremePrikaza { get; set; }
        public char Simbol { get; set; }
        public bool Tacno { get; set; }
    }

}
