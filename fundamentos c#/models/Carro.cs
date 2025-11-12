using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fundamentos_c_.models
{
    internal class Carro : Vehiculo
    {
        public Carro(string marca, int motor, string color, int year) : base(marca, motor, color, year)
        {

        }
    }
}
