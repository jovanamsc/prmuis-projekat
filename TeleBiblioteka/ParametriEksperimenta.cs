using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeleBiblioteka
{
    [Serializable]
    public class ParametriEksperimenta
    {
        public int TrajanjeSekundi { get; set; }
        public int BrojStimula { get; set; }
        public string PozicijaSimbola { get; set; } // npr. "levo", "sredina", "desno"
    }

}
