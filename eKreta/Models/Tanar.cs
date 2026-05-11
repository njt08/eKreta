using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eKreta.Models
{
    public class Tanar
    {
        public Tanar()
        {

        }

        public Tanar( string veznev, string utonev, int osztalyid, bool kedvese)
        {
            Veznev = veznev;
            Utonev = utonev;
            Osztalyid = osztalyid;
            Kedvese = kedvese;
        }

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Veznev {  get; set; }
        public string Utonev { get; set; }
        public int Osztalyid { get; set; }
        public bool Kedvese { get; set; }

    }
}
