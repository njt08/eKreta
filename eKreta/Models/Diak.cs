using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eKreta.Models
{
    public class Diak
    {
        public Diak()
        {
        }

        public Diak( string veznev, string utonev, string szuldatum, string anyjaneve, string lakcim)
        {

            Veznev = veznev;
            Utonev = utonev;
            Szuldatum = szuldatum;
            Anyjaneve = anyjaneve;
            Lakcim = lakcim;
        }

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Veznev { get; set; }
        public string Utonev { get; set; }
        public string Szuldatum { get; set; }
        public string Anyjaneve { get; set; }
        public string Lakcim { get; set; }
    }
}
