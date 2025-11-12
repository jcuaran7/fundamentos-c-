using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fundamentos_c_.models
{
    class Balones
    {
        //Atributos
        public string Deporte { get; set; }
        public string Marca { get; set; }
        public int Cantidad { get; set; }

        // Constructor
        public Balones(string deporte, string marca, int cantidad)
        {
            Marca = marca;
            Deporte = deporte;
            Cantidad = cantidad;
        }
    }
}
