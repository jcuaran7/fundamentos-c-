using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using fundamentos_c_.models;
using System.Text.Json; 
using System.Text.Json.Serialization;
using System.IO;



namespace fundamentos_c_
{
    class Program
    {
        public static void Main(string[] args)
        {
            /*----------LISTA DE NUMEROS FIJA------------
             
            int[] numeros = new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };

            for (int i = 0; i < numeros.Length; i++)
            {
                Console.WriteLine("iteracion: "+i+"-"+numeros[i]);
            }

            foreach (var numero in numeros)
            {
                Console.WriteLine("numero: "+numero);
            }
            // listas dinamicas de numeros
            Console.WriteLine("******** listas dinamicas ********");
            List<int> lista = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8 };
            lista.Add(9);
            lista.Add(10);

            foreach (var numero in lista)
            {
                Console.WriteLine("numero lista: " + numero);
            }

            */

            /*------------ LISTAS DINAMICAS DE CERVEZAS-------------
            List<Cerveza> cervezas = new List<Cerveza>() { new Cerveza("poker",200)};
            cervezas.Add(new Cerveza("aguila",500));
            Cerveza light = new Cerveza("light",300);
            cervezas.Add(light);

            foreach (var cerveza in cervezas)
            {
                Console.WriteLine("Cerveza: " + cerveza.Nombre + " Cantidad: " + cerveza.Cantidad);
            }
            */


            /* ------- LISTAS DINAMICAS DE BALONES ---------
            List<Futbol>futbol = new List<Futbol>() { new Futbol("futbol","adidas",5) };
            futbol.Add(new Futbol("futbol","nike",10));
            Futbol balonCopa = new Futbol("futbol","puma",15);
            futbol.Add(balonCopa);

            foreach (var balones in futbol)
            {
                Console.WriteLine("Balon de: " + balones.Deporte + " Marca: " + balones.Marca + " Cantidad: " + balones.Cantidad);
            }

            */

            /*------- listas dinamicas de vehiculos----------
            List<Vehiculo> vehiculos= new List<Vehiculo>() { new Carro("ford",1600,"rojo",2020) };
            vehiculos.Add(new Moto("nkd",125,"negra",2018));


            foreach (var vehiculo in vehiculos)
            {
                Console.WriteLine("Vehiculo marca: " + vehiculo.Marca + " Motor: " + vehiculo.Motor + " Color: " + vehiculo.Color + " Año: " + vehiculo.Year);
            }

            List<Moto> motos = new List<Moto>() { new Moto("yamaha",600,"azul",2021) };

            foreach (var moto in motos)
            {
                Console.WriteLine("Moto marca: " + moto.Marca + " Motor: " + moto.Motor + " Color: " + moto.Color + " Año: " + moto.Year);
            }
            */

            /*------- listas dinamicas de vinos----------
            var bebidanueva = new Vino(12, "vino-tinto", 14, 15);
            MostrarRecomendacion(bebidanueva);
            CervezaBD cervezaBD = new CervezaBD();
            /*


            //-------INSERT REGISTRO-------
            /*{
                Cerveza cerveza = new Cerveza(15, "heineken");
                cerveza.Marca = "heineken";
                cerveza.Alcohol = 6;
                cervezaBD.Add(cerveza);
            }*/

            //-------UPDATE REGISTRO------
            /*{
                Cerveza cerveza = new Cerveza(10, "heineken");
                cerveza.Marca = "heineken";
                cerveza.Alcohol = 5;
                cervezaBD.Edit(cerveza, 3);
            }*/

            //------DELETE REGISTRO-----
            //cervezaBD.Delete(3);


            //OBTENER TODAS LAS CERVEZAS
            //var cervezas = cervezaBD.Get(); 
            /*foreach (var cerveza in cervezas)
            {
                Console.WriteLine(cerveza.Nombre);
            }*/


            //------SERIALIZACION--------
            /*Cerveza cerveza = new Cerveza(20, "reds");
            string miJson = JsonSerializer.Serialize(cerveza);
            File.WriteAllText("objeto.txt", miJson);
            */

            /*------DESEREALIZACION-------
            string mijSON = File.ReadAllText("objeto.txt");
            Cerveza cerveza = JsonSerializer.Deserialize<Cerveza>(mijSON);

            // ✅ Ahora imprime para verificar
            Console.WriteLine("Deserializado:");
            Console.WriteLine($"Nombre: {cerveza.Nombre}");
            Console.WriteLine($"Cantidad: {cerveza.Cantidad}");
            Console.WriteLine($"Marca: {cerveza.Marca}");
            Console.WriteLine($"Alcohol: {cerveza.Alcohol}");
            /*



        }

        /*------METODO MOSTRAR RECOMENDACION DE VINO-------
        static void MostrarRecomendacion(Vino bebida)
        {
            bebida.MaxRecomendado();
            bebida.MaxRecomendadoDulce();
        }
        */





    }






}
