using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agenda
{
    public class Conexion
    {
        private static string CadenaConexion = "Data Source=DAR1KSON\\MSSQLSERVER2;Initial Catalog=AgendaElectronica;User ID=sa;Password=123456";
        public static SqlConnection ObtenerCadena()
        {
            return new SqlConnection(CadenaConexion);
        }
    }
}
