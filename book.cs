using System;
using System.Collections.Generic;
using System.Text;

namespace könyvek
{
    public class book
    {
        public string cím { get; set; }
        public string[] szerzők { get; set; }
        public publisher publisher { get; set; }
        public int oldalszam { get; set; }
        public string[] kategoriak { get; set; }
        public int ar{ get; set; }
        public bool elkeszult { get; set; }

    }
}
