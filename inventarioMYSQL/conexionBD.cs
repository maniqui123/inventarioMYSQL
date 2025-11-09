using MySql.Data.MySqlClient;

namespace inventarioMYSQL.Clases
{
    public class ConexionBD
    {
        private static string cadenaConexion =
            "Server=localhost;Port=3306;Database=inventario;Uid=root;Pwd=270805;";

        public static MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(cadenaConexion);
        }
    }
}