namespace ParqueoApp
{
    partial class FrmRegistros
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
            lblVehiculo = new Label();
            lblEspacio = new Label();
            lblBuscar = new Label();
            lblMonto = new Label();
            cboVehiculo = new ComboBox();
            cboEspacio = new ComboBox();
            btnRegistrarEntrada = new Button();
            btnRegistrarSalida = new Button();
            txrBuscar = new TextBox();
            dgvRegistros = new DataGridView();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvRegistros).BeginInit();
            SuspendLayout();
            // 
            // lblVehiculo
            // 
            lblVehiculo.AutoSize = true;
            lblVehiculo.Location = new Point(104, 70);
            lblVehiculo.Name = "lblVehiculo";
            lblVehiculo.Size = new Size(52, 15);
            lblVehiculo.TabIndex = 0;
            lblVehiculo.Text = "Vehiculo";
            // 
            // lblEspacio
            // 
            lblEspacio.AutoSize = true;
            lblEspacio.Location = new Point(104, 107);
            lblEspacio.Name = "lblEspacio";
            lblEspacio.Size = new Size(47, 15);
            lblEspacio.TabIndex = 1;
            lblEspacio.Text = "Espacio";
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(104, 151);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(42, 15);
            lblBuscar.TabIndex = 2;
            lblBuscar.Text = "Buscar";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(104, 196);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(98, 15);
            lblMonto.TabIndex = 3;
            lblMonto.Text = "Total cobrado: ₡0";
            // 
            // cboVehiculo
            // 
            cboVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVehiculo.FormattingEnabled = true;
            cboVehiculo.Location = new Point(178, 70);
            cboVehiculo.Name = "cboVehiculo";
            cboVehiculo.Size = new Size(121, 23);
            cboVehiculo.TabIndex = 4;
            cboVehiculo.SelectionChangeCommitted += cboVehiculo_SelectionChangeCommitted;
            // 
            // cboEspacio
            // 
            cboEspacio.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEspacio.FormattingEnabled = true;
            cboEspacio.Location = new Point(178, 99);
            cboEspacio.Name = "cboEspacio";
            cboEspacio.Size = new Size(121, 23);
            cboEspacio.TabIndex = 5;
            // 
            // btnRegistrarEntrada
            // 
            btnRegistrarEntrada.Location = new Point(96, 260);
            btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            btnRegistrarEntrada.Size = new Size(106, 41);
            btnRegistrarEntrada.TabIndex = 6;
            btnRegistrarEntrada.Text = "Registrar entrada";
            btnRegistrarEntrada.UseVisualStyleBackColor = true;
            btnRegistrarEntrada.Click += btnRegistrarEntrada_Click;
            // 
            // btnRegistrarSalida
            // 
            btnRegistrarSalida.Location = new Point(230, 260);
            btnRegistrarSalida.Name = "btnRegistrarSalida";
            btnRegistrarSalida.Size = new Size(106, 41);
            btnRegistrarSalida.TabIndex = 7;
            btnRegistrarSalida.Text = "Registrar salida";
            btnRegistrarSalida.UseVisualStyleBackColor = true;
            btnRegistrarSalida.Click += btnRegistrarSalida_Click;
            // 
            // txrBuscar
            // 
            txrBuscar.Location = new Point(178, 143);
            txrBuscar.Name = "txrBuscar";
            txrBuscar.Size = new Size(120, 23);
            txrBuscar.TabIndex = 8;
            txrBuscar.TextChanged += txrBuscar_TextChanged;
            // 
            // dgvRegistros
            // 
            dgvRegistros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRegistros.Location = new Point(342, 69);
            dgvRegistros.MultiSelect = false;
            dgvRegistros.Name = "dgvRegistros";
            dgvRegistros.ReadOnly = true;
            dgvRegistros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRegistros.Size = new Size(446, 232);
            dgvRegistros.TabIndex = 9;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Location = new Point(79, 37);
            panel1.Name = "panel1";
            panel1.Size = new Size(718, 279);
            panel1.TabIndex = 10;
            // 
            // FrmRegistros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvRegistros);
            Controls.Add(txrBuscar);
            Controls.Add(btnRegistrarSalida);
            Controls.Add(btnRegistrarEntrada);
            Controls.Add(cboEspacio);
            Controls.Add(cboVehiculo);
            Controls.Add(lblMonto);
            Controls.Add(lblBuscar);
            Controls.Add(lblEspacio);
            Controls.Add(lblVehiculo);
            Controls.Add(panel1);
            Name = "FrmRegistros";
            Text = "FrmRegistros";
            Load += FrmRegistros_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRegistros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVehiculo;
        private Label lblEspacio;
        private Label lblBuscar;
        private Label lblMonto;
        private ComboBox cboVehiculo;
        private ComboBox cboEspacio;
        private Button btnRegistrarEntrada;
        private Button btnRegistrarSalida;
        private TextBox txrBuscar;
        private DataGridView dgvRegistros;
        private Panel panel1;
    }
}