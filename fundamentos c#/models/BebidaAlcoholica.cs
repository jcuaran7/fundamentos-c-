using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fundamentos_c_.models
{
    interface IBebidaAlcoholica
    {
         int Alcohol { get; set; }
         void MaxRecomendado();
    }
}
