using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fundamentos_c_.models
{
    public class Cerveza : Bebida, IBebidaAlcoholica, IBebidaDulce
    {
    public int Alcohol { get; set; }
    public int Dulce { get; set; }
    public string Marca { get; set; }


        public void MaxRecomendado()
        {
            Console.WriteLine("La cantidad maxima recomendada de cervezas son 10");
        }

        public void MaxRecomendadoDulce()
        {

        }
    
    public Cerveza() : base(){

    }

    public Cerveza(int Cantidad, string Nombre = "Cerveza") : base(Nombre, Cantidad)
        {
            Alcohol = 5;

    }

    }

    
}
