namespace ParqueoApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            frmClientes formulario = new frmClientes();
            formulario.ShowDialog();
        }

        private void btnVehiculos_Click(object sender, EventArgs e)
        {
            frmVehiculos formulario = new frmVehiculos();
            formulario.ShowDialog();
        }
    }
}
