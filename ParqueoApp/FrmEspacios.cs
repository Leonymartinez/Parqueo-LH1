
using System;
using System.Data;
using System.Windows.Forms;
using ParqueoApp.Logica;

namespace ParqueoApp
{
    public partial class FrmEspacios : Form
    {
        private EspacioLogica logica = new EspacioLogica();
        private int? idEspacioSeleccionado = null;

        public FrmEspacios()
        {
            InitializeComponent();

            Load += FrmEspacios_Load;
            btnGuardar.Click += btnGuardar_Click;
            btnModificar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            dgvEspacios.CellClick += dgvEspacios_CellClick;
        }

        private void FrmEspacios_Load(object? sender, EventArgs e)
        {
            try
            {
                cboTipoVehiculo.Items.Clear();
                cboTipoVehiculo.Items.Add("Carro");
                cboTipoVehiculo.Items.Add("Moto");
                cboTipoVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;
                cboTipoVehiculo.SelectedIndex = -1;

                CargarTabla();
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

        private void CargarTabla()
        {
            dgvEspacios.DataSource = logica.Listar();

            if (dgvEspacios.Columns.Contains("IdEspacio"))
            {
                dgvEspacios.Columns["IdEspacio"].Visible = false;
            }
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            string numero = txtNumero.Text.Trim();

            if (string.IsNullOrWhiteSpace(numero) ||
                cboTipoVehiculo.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Complete el número y el tipo de vehículo.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string tipo = cboTipoVehiculo.SelectedItem?.ToString() ?? "";

                logica.Guardar(numero, tipo);

                MessageBox.Show(
                    "Espacio registrado correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarTabla();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo guardar el espacio: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object? sender, EventArgs e)
        {
            if (idEspacioSeleccionado == null)
            {
                MessageBox.Show(
                    "Seleccione un espacio de la tabla.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string numero = txtNumero.Text.Trim();

            if (string.IsNullOrWhiteSpace(numero) ||
                cboTipoVehiculo.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Complete el número y el tipo de vehículo.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string tipo = cboTipoVehiculo.SelectedItem?.ToString() ?? "";

                logica.Editar(idEspacioSeleccionado.Value, numero, tipo);

                MessageBox.Show(
                    "Espacio actualizado correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarTabla();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo editar el espacio: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (idEspacioSeleccionado == null)
            {
                MessageBox.Show(
                    "Seleccione un espacio de la tabla.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar este espacio?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                logica.Eliminar(idEspacioSeleccionado.Value);

                MessageBox.Show(
                    "Espacio eliminado correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarTabla();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo eliminar el espacio: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvEspacios_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvEspacios.Rows[e.RowIndex];

            if (fila.Cells["IdEspacio"].Value == null ||
                fila.Cells["IdEspacio"].Value == DBNull.Value)
                return;

            idEspacioSeleccionado = Convert.ToInt32(
                fila.Cells["IdEspacio"].Value);

            txtNumero.Text = Convert.ToString(
                fila.Cells["Numero"].Value) ?? "";

            string tipo = Convert.ToString(
                fila.Cells["TipoVehiculo"].Value) ?? "";

            cboTipoVehiculo.SelectedItem = tipo;
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            idEspacioSeleccionado = null;
            txtNumero.Clear();
            cboTipoVehiculo.SelectedIndex = -1;
            dgvEspacios.ClearSelection();
            txtNumero.Focus();
        }
    }
}
