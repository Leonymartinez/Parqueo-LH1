namespace ParqueoApp
{
    partial class FrmEspacios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNumero = new Label();
            txtNumero = new TextBox();
            lblTipo = new Label();
            cboTipoVehiculo = new ComboBox();
            btnGuardar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            dgvEspacios = new DataGridView();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvEspacios).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(3, 34);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(113, 15);
            lblNumero.TabIndex = 0;
            lblNumero.Text = "Numero del espacio";
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(134, 54);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(100, 23);
            txtNumero.TabIndex = 1;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(3, 73);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(95, 15);
            lblTipo.TabIndex = 2;
            lblTipo.Text = "Tipo de vehiculo";
            // 
            // cboTipoVehiculo
            // 
            cboTipoVehiculo.FormattingEnabled = true;
            cboTipoVehiculo.Location = new Point(122, 73);
            cboTipoVehiculo.Name = "cboTipoVehiculo";
            cboTipoVehiculo.Size = new Size(121, 23);
            cboTipoVehiculo.TabIndex = 3;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(32, 217);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(113, 217);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(75, 23);
            btnModificar.TabIndex = 5;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(194, 217);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(275, 217);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // dgvEspacios
            // 
            dgvEspacios.AllowUserToAddRows = false;
            dgvEspacios.AllowUserToDeleteRows = false;
            dgvEspacios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEspacios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEspacios.Location = new Point(391, 43);
            dgvEspacios.MultiSelect = false;
            dgvEspacios.Name = "dgvEspacios";
            dgvEspacios.ReadOnly = true;
            dgvEspacios.RowHeadersVisible = false;
            dgvEspacios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEspacios.Size = new Size(397, 217);
            dgvEspacios.TabIndex = 8;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.AppWorkspace;
            panel1.Controls.Add(btnLimpiar);
            panel1.Controls.Add(cboTipoVehiculo);
            panel1.Controls.Add(btnGuardar);
            panel1.Controls.Add(lblTipo);
            panel1.Controls.Add(btnModificar);
            panel1.Controls.Add(btnEliminar);
            panel1.Controls.Add(lblNumero);
            panel1.Location = new Point(12, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(787, 255);
            panel1.TabIndex = 9;
            // 
            // FrmEspacios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvEspacios);
            Controls.Add(txtNumero);
            Controls.Add(panel1);
            Name = "FrmEspacios";
            Text = "FrmEspacios";
            Load += FrmEspacios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEspacios).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNumero;
        private TextBox txtNumero;
        private Label lblTipo;
        private ComboBox cboTipoVehiculo;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private DataGridView dgvEspacios;
        private Panel panel1;
    }
}