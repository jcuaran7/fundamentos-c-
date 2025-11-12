using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fundamentos_c_.models
{
    class Vino : Bebida, IBebidaAlcoholica, IBebidaDulce
    {
        public int Alcohol { get; set; }
        public int Dulce { get; set; }
        public string Marca { get; set; }


        public void MaxRecomendado()

    {
        if (Alcohol > 15)
        {
            Console.WriteLine("⚠️ Este vino tiene mucho alcohol, máximo 2 copas.");
        }
        else
        {
            Console.WriteLine("✅ La cantidad máxima recomendada de copas de vino son 3.");
        }
    }

    public void MaxRecomendadoDulce()
    {
        if (Dulce > 7)
            Console.WriteLine("🍬 Este vino es muy dulce, cuidado con el azúcar.");
        else
            Console.WriteLine("😋 Dulzura moderada, disfrútalo.");
    }



    public Vino(int Cantidad, string Nombre = "Vino", int alcohol = 12, int dulce = 12) : base(Nombre, Cantidad)
        {
            Alcohol = alcohol;
            Dulce = dulce;


        }

    }


}
