using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class CDPersonas
    {
        public bool ValidarUsuario(string Usuario, string Clave)
        {
            bool existe = false;

            using (SqlConnection cn = Conexion.obtenerConexion())
            {
                string sql = "SELECT COUNT(*) FROM Usuario WHERE Usuario=@u AND Clave=@c";
                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue("@U", Usuario);
                cmd.Parameters.AddWithValue("@C", Clave);

                cn.Open();
                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                    existe = true;
            }

            return existe;
        }
    }
}
