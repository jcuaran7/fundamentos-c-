using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fundamentos_c_.models
{
     class VInoBD
    {
        string connectionString = "Server=tcp:jeferson-sqlserver.database.windows.net,1433;Initial Catalog=FundamentosCSharp;User ID=adminUser;Password=jmcn.2202;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

        public List<Vino>Get()
        {
            List<Vino> vinos = new List<Vino>();
            string query = "select nombre, alcohol, dulce, cantidad " + "from vino";


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int Cantidad = reader.GetInt32(3);
                    string Nombre = reader.GetString(0);
                    Vino vino = new Vino(Cantidad, Nombre);
                    vino.Alcohol = reader.GetInt32(2);
                    vino.Marca = reader.GetString(1);
                    vinos.Add(vino);
                }
                reader.Close();
                connection.Close();
            }
            return vinos;
        }


    }
}
