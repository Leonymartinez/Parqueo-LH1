
using System;
using System.Data;
using System.Windows.Forms;
using ParqueoApp.Logica;
using ParqueoApp.Modelos;

namespace ParqueoApp
{
    public partial class FrmRegistros : Form
    {
        RegistroLogica logica = new RegistroLogica();

        public FrmRegistros()
        {
            InitializeComponent();
        }

        private void FrmRegistros_Load(object sender, EventArgs e)
        {
            try
            {
                CargarVehiculos();
                CargarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo conectar con la base de datos.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CargarVehiculos()
        {
            cboVehiculo.DataSource = logica.ListarVehiculosFuera();
            cboVehiculo.DisplayMember = "Descripcion";
            cboVehiculo.ValueMember = "IdVehiculo";
            cboVehiculo.SelectedIndex = -1;

            cboEspacio.DataSource = null;
        }

        private void CargarTabla()
        {
            dgvRegistros.DataSource = logica.Listar(txrBuscar.Text);

            if (dgvRegistros.Columns.Contains("IdRegistro"))
            {
                dgvRegistros.Columns["IdRegistro"].Visible = false;
            }

            if (dgvRegistros.Columns.Contains("IdEspacio"))
            {
                dgvRegistros.Columns["IdEspacio"].Visible = false;
            }
        }

        private void cboVehiculo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (cboVehiculo.SelectedItem is not DataRowView fila)
                {
                    return;
                }

                string tipo = Convert.ToString(fila["Tipo"]) ?? "";

                if (string.IsNullOrWhiteSpace(tipo))
                {
                    return;
                }

                DataTable espacios = logica.ListarEspaciosDisponibles(tipo);

                cboEspacio.DataSource = espacios;
                cboEspacio.DisplayMember = "Numero";
                cboEspacio.ValueMember = "IdEspacio";

                if (espacios.Rows.Count == 0)
                {
                    cboEspacio.SelectedIndex = -1;

                    MessageBox.Show(
                        "No hay espacios disponibles para ese tipo de vehículo.",
                        "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    cboEspacio.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los espacios: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            if (cboVehiculo.SelectedIndex == -1 ||
                cboEspacio.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Seleccione un vehículo y un espacio disponible.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                int idVehiculo = Convert.ToInt32(cboVehiculo.SelectedValue);
                int idEspacio = Convert.ToInt32(cboEspacio.SelectedValue);

                logica.RegistrarEntrada(
                    idVehiculo,
                    idEspacio,
                    DateTime.Now);

                MessageBox.Show(
                    "Entrada registrada correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarVehiculos();
                CargarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo registrar la entrada: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarSalida_Click(object sender, EventArgs e)
        {
            DataGridViewRow? fila = dgvRegistros.CurrentRow;

            if (fila == null || fila.IsNewRow)
            {
                MessageBox.Show(
                    "Seleccione un registro de la tabla.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            object? valorSalida = fila.Cells["HoraSalida"].Value;

            if (valorSalida != null && valorSalida != DBNull.Value)
            {
                MessageBox.Show(
                    "Ese vehículo ya salió del parqueo.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                int idRegistro = Convert.ToInt32(
                    fila.Cells["IdRegistro"].Value);

                int idEspacio = Convert.ToInt32(
                    fila.Cells["IdEspacio"].Value);

                string tipo = Convert.ToString(
                    fila.Cells["Tipo"].Value) ?? "";

                DateTime horaEntrada = Convert.ToDateTime(
                    fila.Cells["HoraEntrada"].Value);

                DateTime horaSalida = DateTime.Now;

                TimeSpan permanencia = horaSalida - horaEntrada;

                int horas = (int)Math.Ceiling(
                    permanencia.TotalHours);

                if (horas < 1)
                {
                    horas = 1;
                }

                Vehiculo vehiculo;

                if (tipo == "Carro")
                {
                    vehiculo = new Carro();
                }
                else if (tipo == "Moto")
                {
                    vehiculo = new Moto();
                }
                else
                {
                    MessageBox.Show(
                        "Tipo de vehículo no reconocido.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                decimal monto = vehiculo.CalcularPago(horas);

                logica.RegistrarSalida(
                    idRegistro,
                    idEspacio,
                    horaSalida,
                    monto);

                lblMonto.Text = "Total cobrado: ₡" + monto.ToString("N0");

                MessageBox.Show(
                    "Salida registrada.\n" +
                    "Horas cobradas: " + horas + "\n" +
                    "Total a pagar: ₡" + monto.ToString("N0"),
                    "Cobro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarVehiculos();
                CargarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo registrar la salida: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void txrBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                CargarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al buscar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
