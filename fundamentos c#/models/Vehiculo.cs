using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fundamentos_c_.models
{
    class Vehiculo
    {
        public string Marca { get; set; }
        public int Motor { get; set; }
        public string Color { get; set; }
        public int Year { get; set; }

        // Constructor

        public Vehiculo( string marca, int motor, string color, int year)
        {
            Marca = marca;
            Motor = motor;
            Color = color;
            Year = year;
        }

    }


}
