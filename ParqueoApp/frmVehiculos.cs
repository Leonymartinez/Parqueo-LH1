using System;
using System.Data;
using System.Windows.Forms;
using ParqueoApp.Logica;

namespace ParqueoApp
{
    public partial class frmVehiculos : Form
    {
        VehiculoLogica logica = new VehiculoLogica();
        ClienteLogica clienteLogica = new ClienteLogica();
        int idSeleccionado = 0;

        public frmVehiculos()
        {
            InitializeComponent();
        }

        private void frmVehiculos_Load(object sender, EventArgs e)
        {
            try
            {
                cboCliente.DataSource = clienteLogica.Listar("");
                cboCliente.DisplayMember = "Nombre";
                cboCliente.ValueMember = "IdCliente";
                cboCliente.SelectedIndex = -1;
                CargarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar con la base de datos.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarTabla()
        {
            dgvVehiculos.DataSource = logica.Listar(txtBuscar.Text);
            dgvVehiculos.Columns["IdCliente"].Visible = false;
        }

        private bool Validar()
        {
            bool correcto = true;
            errorProvider1.Clear();

            if (txtPlaca.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPlaca, "La placa es obligatoria");
                correcto = false;
            }
            if (cboTipo.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboTipo, "Seleccione el tipo de vehículo");
                correcto = false;
            }
            if (txtMarca.Text.Trim() == "")
            {
                errorProvider1.SetError(txtMarca, "La marca es obligatoria");
                correcto = false;
            }
            if (txtColor.Text.Trim() == "")
            {
                errorProvider1.SetError(txtColor, "El color es obligatorio");
                correcto = false;
            }
            if (cboCliente.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboCliente, "Seleccione el cliente");
                correcto = false;
            }
            return correcto;
        }

        private void Limpiar()
        {
            txtPlaca.Clear();
            txtMarca.Clear();
            txtColor.Clear();
            cboTipo.SelectedIndex = -1;
            cboCliente.SelectedIndex = -1;
            idSeleccionado = 0;
            errorProvider1.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;
            try
            {
                if (logica.ExistePlaca(txtPlaca.Text.Trim()))
                {
                    MessageBox.Show("Ya existe un vehículo con esa placa.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                logica.Guardar(txtPlaca.Text.Trim(), cboTipo.Text, txtMarca.Text.Trim(), txtColor.Text.Trim(), Convert.ToInt32(cboCliente.SelectedValue));
                MessageBox.Show("Vehículo guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                CargarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un vehículo de la tabla.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Validar()) return;
            try
            {
                logica.Modificar(idSeleccionado, txtPlaca.Text.Trim(), cboTipo.Text, txtMarca.Text.Trim(), txtColor.Text.Trim(), Convert.ToInt32(cboCliente.SelectedValue));
                MessageBox.Show("Vehículo modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                CargarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo modificar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un vehículo de la tabla.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult respuesta = MessageBox.Show("¿Desea eliminar este vehículo?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.No) return;
            try
            {
                logica.Eliminar(idSeleccionado);
                MessageBox.Show("Vehículo eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                CargarTabla();
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede eliminar: el vehículo tiene registros de entrada y salida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                CargarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow fila = dgvVehiculos.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["IdVehiculo"].Value);
            txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
            cboTipo.Text = fila.Cells["Tipo"].Value.ToString();
            txtMarca.Text = fila.Cells["Marca"].Value.ToString();
            txtColor.Text = fila.Cells["Color"].Value.ToString();
            cboCliente.SelectedValue = Convert.ToInt32(fila.Cells["IdCliente"].Value);
        }
    }
}