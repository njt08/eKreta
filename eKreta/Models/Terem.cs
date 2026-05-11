using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eKreta.Models
{
    public class Terem
    {
        public Terem()
        {
        }

        public Terem( string teremnev)
        {
            Teremnev = teremnev;
        }
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Teremnev { get; set; }

    }
}
