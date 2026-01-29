using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace capadato
{
    public class Conexion
    {
        private static string cadena = "Data Source=DEVELOPER;Initial Catalog=LoginDB;Integrated Security=True";

        public static SqlConnection obtenerconexion()
            { 
              return new SqlConnection(cadena);
            }

        internal static SqlConnection ObtenerConexion()
        {
            throw new NotImplementedException();
        }
    }
}
