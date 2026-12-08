
using System;
using System.Data;
using System.Data.SqlClient;

namespace ParqueoApp.Logica
{
    public class EspacioLogica
    {
        private Conexion conexion = new Conexion();

        public DataTable Listar()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string sql = "SELECT IdEspacio, Numero, TipoVehiculo, Estado " +
                             "FROM Espacio ORDER BY Numero";

                SqlDataAdapter adaptador = new SqlDataAdapter(sql, con);
                adaptador.Fill(tabla);
            }

            return tabla;
        }

        public void Guardar(string numero, string tipo)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();

                string verificar = "SELECT COUNT(*) FROM Espacio WHERE Numero = @numero";

                SqlCommand cmdVerificar = new SqlCommand(verificar, con);
                cmdVerificar.Parameters.AddWithValue("@numero", numero);

                int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (existe > 0)
                {
                    throw new Exception("Ese número de espacio ya está registrado.");
                }

                string sql = "INSERT INTO Espacio (Numero, TipoVehiculo, Estado) " +
                             "VALUES (@numero, @tipo, 'Disponible')";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@numero", numero);
                cmd.Parameters.AddWithValue("@tipo", tipo);

                cmd.ExecuteNonQuery();
            }
        }

        public void Editar(int id, string numero, string tipo)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();

                string verificar = "SELECT COUNT(*) FROM Espacio " +
                                   "WHERE Numero = @numero AND IdEspacio <> @id";

                SqlCommand cmdVerificar = new SqlCommand(verificar, con);
                cmdVerificar.Parameters.AddWithValue("@numero", numero);
                cmdVerificar.Parameters.AddWithValue("@id", id);

                int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (existe > 0)
                {
                    throw new Exception("Ese número ya pertenece a otro espacio.");
                }

                string sql = "UPDATE Espacio SET Numero = @numero, " +
                             "TipoVehiculo = @tipo " +
                             "WHERE IdEspacio = @id AND Estado = 'Disponible'";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@numero", numero);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@id", id);

                if (cmd.ExecuteNonQuery() == 0)
                {
                    throw new Exception("No se pudo editar. Compruebe que el espacio esté disponible.");
                }
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();

                string sql = "DELETE FROM Espacio " +
                             "WHERE IdEspacio = @id " +
                             "AND Estado = 'Disponible' " +
                             "AND NOT EXISTS (SELECT 1 FROM Registro WHERE IdEspacio = @id)";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);

                if (cmd.ExecuteNonQuery() == 0)
                {
                    throw new Exception("No se puede eliminar. El espacio está ocupado o tiene registros asociados.");
                }
            }
        }
    }
}
