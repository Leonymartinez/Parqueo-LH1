using System.Data;
using Microsoft.Data.SqlClient;
using ParqueoApp.Modelos;

namespace ParqueoApp.Logica
{
    public class ClienteLogica
    {
        private Conexion conexion = new Conexion();

        public DataTable Listar(string texto)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string sql = "SELECT IdCliente, Cedula, Nombre, Telefono FROM Cliente WHERE Cedula LIKE @texto OR Nombre LIKE @texto";
                SqlDataAdapter adaptador = new SqlDataAdapter(sql, con);
                adaptador.SelectCommand.Parameters.AddWithValue("@texto", "%" + texto + "%");
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        public bool ExisteCedula(string cedula)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Cliente WHERE Cedula = @cedula", con);
                cmd.Parameters.AddWithValue("@cedula", cedula);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void Guardar(Cliente cliente)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                string sql = "INSERT INTO Cliente (Cedula, Nombre, Telefono) VALUES (@cedula, @nombre, @telefono)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@cedula", cliente.Cedula);
                cmd.Parameters.AddWithValue("@nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@telefono", cliente.Telefono);
                cmd.ExecuteNonQuery();
            }
        }

        public void Modificar(Cliente cliente)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                string sql = "UPDATE Cliente SET Cedula = @cedula, Nombre = @nombre, Telefono = @telefono WHERE IdCliente = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@cedula", cliente.Cedula);
                cmd.Parameters.AddWithValue("@nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@telefono", cliente.Telefono);
                cmd.Parameters.AddWithValue("@id", cliente.IdCliente);
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idCliente)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Cliente WHERE IdCliente = @id", con);
                cmd.Parameters.AddWithValue("@id", idCliente);
                cmd.ExecuteNonQuery();
            }
        }
    }
}