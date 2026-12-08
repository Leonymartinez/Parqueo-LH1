using System.Data;
using System.Data.SqlClient;

namespace ParqueoApp.Logica
{
    public class VehiculoLogica
    {
        private Conexion conexion = new Conexion();

        public DataTable Listar(string texto)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string sql = "SELECT v.IdVehiculo, v.Placa, v.Tipo, v.Marca, v.Color, v.IdCliente, c.Nombre AS Cliente " +
                             "FROM Vehiculo v INNER JOIN Cliente c ON v.IdCliente = c.IdCliente " +
                             "WHERE v.Placa LIKE @texto";
                SqlDataAdapter adaptador = new SqlDataAdapter(sql, con);
                adaptador.SelectCommand.Parameters.AddWithValue("@texto", "%" + texto + "%");
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        public bool ExistePlaca(string placa)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Vehiculo WHERE Placa = @placa", con);
                cmd.Parameters.AddWithValue("@placa", placa);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void Guardar(string placa, string tipo, string marca, string color, int idCliente)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                string sql = "INSERT INTO Vehiculo (Placa, Tipo, Marca, Color, IdCliente) VALUES (@placa, @tipo, @marca, @color, @idCliente)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@placa", placa);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@marca", marca);
                cmd.Parameters.AddWithValue("@color", color);
                cmd.Parameters.AddWithValue("@idCliente", idCliente);
                cmd.ExecuteNonQuery();
            }
        }

        public void Modificar(int idVehiculo, string placa, string tipo, string marca, string color, int idCliente)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                string sql = "UPDATE Vehiculo SET Placa = @placa, Tipo = @tipo, Marca = @marca, Color = @color, IdCliente = @idCliente WHERE IdVehiculo = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@placa", placa);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@marca", marca);
                cmd.Parameters.AddWithValue("@color", color);
                cmd.Parameters.AddWithValue("@idCliente", idCliente);
                cmd.Parameters.AddWithValue("@id", idVehiculo);
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idVehiculo)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Vehiculo WHERE IdVehiculo = @id", con);
                cmd.Parameters.AddWithValue("@id", idVehiculo);
                cmd.ExecuteNonQuery();
            }
        }
    }
}