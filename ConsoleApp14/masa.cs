using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    internal class Masa
    {
        public int Id;
        public bool DoluMu = false;
        public double Hesap = 0;
        public List<Yemek> Siparisler = new List<Yemek>();
    }
}
