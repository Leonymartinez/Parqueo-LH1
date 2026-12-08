using System;
using System.Data;
using System.Data.SqlClient;

namespace ParqueoApp.Logica
{
    public class RegistroLogica
    {
        private Conexion conexion = new Conexion();

        public DataTable ListarVehiculosFuera()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string sql = "SELECT IdVehiculo, Placa + ' - ' + Marca AS Descripcion, Tipo FROM Vehiculo " +
                             "WHERE IdVehiculo NOT IN (SELECT IdVehiculo FROM Registro WHERE HoraSalida IS NULL)";
                SqlDataAdapter adaptador = new SqlDataAdapter(sql, con);
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        public DataTable ListarEspaciosDisponibles(string tipo)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string sql = "SELECT IdEspacio, Numero FROM Espacio WHERE Estado = 'Disponible' AND TipoVehiculo = @tipo";
                SqlDataAdapter adaptador = new SqlDataAdapter(sql, con);
                adaptador.SelectCommand.Parameters.AddWithValue("@tipo", tipo);
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        public DataTable Listar(string texto)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string sql = "SELECT r.IdRegistro, v.Placa, v.Tipo, e.Numero AS Espacio, r.HoraEntrada, r.HoraSalida, r.MontoPagado, r.IdEspacio " +
                             "FROM Registro r INNER JOIN Vehiculo v ON r.IdVehiculo = v.IdVehiculo " +
                             "INNER JOIN Espacio e ON r.IdEspacio = e.IdEspacio " +
                             "WHERE v.Placa LIKE @texto ORDER BY r.HoraEntrada DESC";
                SqlDataAdapter adaptador = new SqlDataAdapter(sql, con);
                adaptador.SelectCommand.Parameters.AddWithValue("@texto", "%" + texto + "%");
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        public void RegistrarEntrada(int idVehiculo, int idEspacio, DateTime horaEntrada)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Registro (IdVehiculo, IdEspacio, HoraEntrada) VALUES (@vehiculo, @espacio, @hora)", con);
                cmd.Parameters.AddWithValue("@vehiculo", idVehiculo);
                cmd.Parameters.AddWithValue("@espacio", idEspacio);
                cmd.Parameters.AddWithValue("@hora", horaEntrada);
                cmd.ExecuteNonQuery();

                SqlCommand cmdEspacio = new SqlCommand("UPDATE Espacio SET Estado = 'Ocupado' WHERE IdEspacio = @espacio", con);
                cmdEspacio.Parameters.AddWithValue("@espacio", idEspacio);
                cmdEspacio.ExecuteNonQuery();
            }
        }

        public void RegistrarSalida(int idRegistro, int idEspacio, DateTime horaSalida, decimal monto)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Registro SET HoraSalida = @hora, MontoPagado = @monto WHERE IdRegistro = @id", con);
                cmd.Parameters.AddWithValue("@hora", horaSalida);
                cmd.Parameters.AddWithValue("@monto", monto);
                cmd.Parameters.AddWithValue("@id", idRegistro);
                cmd.ExecuteNonQuery();

                SqlCommand cmdEspacio = new SqlCommand("UPDATE Espacio SET Estado = 'Disponible' WHERE IdEspacio = @espacio", con);
                cmdEspacio.Parameters.AddWithValue("@espacio", idEspacio);
                cmdEspacio.ExecuteNonQuery();
            }
        }
    }
}