
using System.Data.SqlClient;

namespace ParqueoApp.Logica
{
    public class Conexion
    {
        private string cadena = "Server=.\\SQLEXPRESS;Database=Parqueo;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=30;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}
