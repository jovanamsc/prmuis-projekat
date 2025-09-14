using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace TeleBiblioteka
{
    [Serializable]
    public class Poruka
    {
        public string Tip { get; set; }      // npr. "PRIJAVA", "STIMULUS", "REAKCIJA", "KRAJ"
        public object Sadrzaj { get; set; }  // JSON sa dodatnim podacima
    }
}