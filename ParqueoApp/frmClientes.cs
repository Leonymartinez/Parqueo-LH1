using System;
using System.Data;
using System.Windows.Forms;
using ParqueoApp.Logica;
using ParqueoApp.Modelos;

namespace ParqueoApp
{
    public partial class frmClientes : Form
    {
        ClienteLogica logica = new ClienteLogica();
        int idSeleccionado = 0;

        public frmClientes()
        {
            InitializeComponent();
        }

        private void frmClientes_Load(object sender, EventArgs e)
        {
            CargarTabla();
        }

        private void CargarTabla()
        {
            try
            {
                dgvClientes.DataSource = logica.Listar(txtBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar con la base de datos.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private bool Validar()
        {
            bool correcto = true;
            errorProvider1.Clear();

            if (txtCedula.Text.Trim() == "")
            {
                errorProvider1.SetError(txtCedula, "La cédula es obligatoria");
                correcto = false;
            }
            if (txtNombre.Text.Trim() == "")
            {
                errorProvider1.SetError(txtNombre, "El nombre es obligatorio");
                correcto = false;
            }

            long numero;
            if (txtTelefono.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTelefono, "El teléfono es obligatorio");
                correcto = false;
            }
            else if (!long.TryParse(txtTelefono.Text.Replace("-", ""), out numero))
            {
                errorProvider1.SetError(txtTelefono, "El teléfono solo debe contener números");
                correcto = false;
            }
            return correcto;
        }

        private void Limpiar()
        {
            txtCedula.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            idSeleccionado = 0;
            errorProvider1.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;
            try
            {
                if (logica.ExisteCedula(txtCedula.Text.Trim()))
                {
                    MessageBox.Show("Ya existe un cliente con esa cédula.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Cliente cliente = new Cliente();
                cliente.Cedula = txtCedula.Text.Trim();
                cliente.Nombre = txtNombre.Text.Trim();
                cliente.Telefono = txtTelefono.Text.Trim();
                logica.Guardar(cliente);
                MessageBox.Show("Cliente guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Seleccione un cliente de la tabla.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Validar()) return;
            try
            {
                Cliente cliente = new Cliente();
                cliente.IdCliente = idSeleccionado;
                cliente.Cedula = txtCedula.Text.Trim();
                cliente.Nombre = txtNombre.Text.Trim();
                cliente.Telefono = txtTelefono.Text.Trim();
                logica.Modificar(cliente);
                MessageBox.Show("Cliente modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Seleccione un cliente de la tabla.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult respuesta = MessageBox.Show("¿Desea eliminar este cliente?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.No) return;
            try
            {
                logica.Eliminar(idSeleccionado);
                MessageBox.Show("Cliente eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                CargarTabla();
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede eliminar: el cliente tiene vehículos asociados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarTabla();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["IdCliente"].Value);
            txtCedula.Text = fila.Cells["Cedula"].Value.ToString();
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
        }
    }
}