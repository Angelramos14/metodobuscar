using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    internal class Zapatos
    {
        //Metodo buscar
        public static DataTable Buscar(string termino)
        {
            SqlConnection con = Conexion.Conectar();
            string comando = $"SELECT zapatos.Id, zapatos.marca, categorias.nombre " +
                $"FROM zapatos INNER JOIN categorias " +
                $"ON Categorias.id = Zapatos.id_categoria " +
                $"WHERE zapatos.marca LIKE '%{termino}%';";
            SqlDataAdapter ad = new SqlDataAdapter(comando, con);
            DataTable dt = new DataTable();
            ad.Fill(dt);
            return dt;
        }
    }
}
