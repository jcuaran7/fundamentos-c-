using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fundamentos_c_.models
{
    class Futbol :Balones
    {
        public Futbol(string deporte,string marca, int cantidad) : base( deporte, marca, cantidad)
        {
        }
    }
}
