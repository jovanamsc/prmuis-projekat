using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeleBiblioteka
{
    [Serializable]
    public class Stimulus
    {
        public char Simbol { get; set; }  // 'X' ili 'O'
        public DateTime VremePrikaza { get; set; }
    }

}

