using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eKreta.Models
{
    public class Felhasznalo
    {
        public Felhasznalo()
        {
        }

        public Felhasznalo( string felhasznalonev, string teljesnev, string jelszo, int szerepkör)
        {
            Felhasznalonev = felhasznalonev;
            Teljesnev = teljesnev;
            Jelszo = jelszo;
            Szerepkör = szerepkör;
        }

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Felhasznalonev { get; set; }
        public string Teljesnev { get; set; }
        public string Jelszo {  get; set; }
        public int Szerepkör {  get; set; }
    }
}
