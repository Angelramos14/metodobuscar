using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    internal class Conexion
    {
        private static string servidor = "LAB03-DS-EQ07\\SQLEXPRESS";
        private static string dbdata = "ZapatosDB20250443";

        public static SqlConnection Conectar()
        {
            string cadena = $"Data Source={servidor};Initial Catalog={dbdata};Integrated Security=true;";

            SqlConnection conexion = new SqlConnection(cadena);
            conexion.Open();
            return conexion;

        }
    }
}
