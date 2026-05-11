using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eKreta.Models
{
    public class Osztaly
    {
        public Osztaly() { }

        public Osztaly(string osztalynev, int teremid)
        {
            Osztalynev = osztalynev;
            Teremid = teremid;
        }

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Osztalynev { get; set; }
        public int Teremid { get; set; }
    }
}
