using System;

namespace TeleBiblioteka
{
    [Serializable]
    public class Ispitanik
    {
        public int ID { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public int Starost { get; set; }
    }

}
