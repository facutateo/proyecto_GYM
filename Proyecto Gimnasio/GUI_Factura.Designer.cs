namespace Proyecto_Gimnasio
{
    partial class GUI_Factura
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
            this.lblDni = new System.Windows.Forms.Label();
            this.txtDni = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.lblSocio = new System.Windows.Forms.Label();
            this.lblSuscripciones = new System.Windows.Forms.Label();
            this.dgvSuscripcion = new System.Windows.Forms.DataGridView();
            this.lblFacturas = new System.Windows.Forms.Label();
            this.dgvFactura = new System.Windows.Forms.DataGridView();
            this.lblFechaPago = new System.Windows.Forms.Label();
            this.dtpFechaPago = new System.Windows.Forms.DateTimePicker();
            this.lblMonto = new System.Windows.Forms.Label();
            this.numMonto = new System.Windows.Forms.NumericUpDown();
            this.btnRegistrarPago = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblTotalPagado = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuscripcion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFactura)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMonto)).BeginInit();
            this.SuspendLayout();
            //
            // lblDni
            //
            this.lblDni.AutoSize = true;
            this.lblDni.Location = new System.Drawing.Point(9, 12);
            this.lblDni.Name = "lblDni";
            this.lblDni.Size = new System.Drawing.Size(77, 13);
            this.lblDni.TabIndex = 0;
            this.lblDni.Text = "DNI del socio";
            //
            // txtDni
            //
            this.txtDni.Location = new System.Drawing.Point(12, 28);
            this.txtDni.Name = "txtDni";
            this.txtDni.Size = new System.Drawing.Size(150, 20);
            this.txtDni.TabIndex = 1;
            //
            // btnBuscar
            //
            this.btnBuscar.Location = new System.Drawing.Point(168, 26);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 23);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            //
            // lblSocio
            //
            this.lblSocio.AutoSize = true;
            this.lblSocio.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSocio.Location = new System.Drawing.Point(258, 31);
            this.lblSocio.Name = "lblSocio";
            this.lblSocio.Size = new System.Drawing.Size(55, 13);
            this.lblSocio.TabIndex = 3;
            this.lblSocio.Text = "Socio: -";
            //
            // lblSuscripciones
            //
            this.lblSuscripciones.AutoSize = true;
            this.lblSuscripciones.Location = new System.Drawing.Point(9, 60);
            this.lblSuscripciones.Name = "lblSuscripciones";
            this.lblSuscripciones.Size = new System.Drawing.Size(132, 13);
            this.lblSuscripciones.TabIndex = 4;
            this.lblSuscripciones.Text = "Suscripciones del socio";
            //
            // dgvSuscripcion
            //
            this.dgvSuscripcion.AllowUserToAddRows = false;
            this.dgvSuscripcion.AllowUserToDeleteRows = false;
            this.dgvSuscripcion.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuscripcion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSuscripcion.Location = new System.Drawing.Point(12, 76);
            this.dgvSuscripcion.MultiSelect = false;
            this.dgvSuscripcion.Name = "dgvSuscripcion";
            this.dgvSuscripcion.ReadOnly = true;
            this.dgvSuscripcion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuscripcion.Size = new System.Drawing.Size(490, 150);
            this.dgvSuscripcion.TabIndex = 5;
            this.dgvSuscripcion.SelectionChanged += new System.EventHandler(this.dgvSuscripcion_SelectionChanged);
            //
            // lblFacturas
            //
            this.lblFacturas.AutoSize = true;
            this.lblFacturas.Location = new System.Drawing.Point(9, 236);
            this.lblFacturas.Name = "lblFacturas";
            this.lblFacturas.Size = new System.Drawing.Size(198, 13);
            this.lblFacturas.TabIndex = 6;
            this.lblFacturas.Text = "Pagos de la suscripción seleccionada";
            //
            // dgvFactura
            //
            this.dgvFactura.AllowUserToAddRows = false;
            this.dgvFactura.AllowUserToDeleteRows = false;
            this.dgvFactura.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFactura.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFactura.Location = new System.Drawing.Point(12, 252);
            this.dgvFactura.MultiSelect = false;
            this.dgvFactura.Name = "dgvFactura";
            this.dgvFactura.ReadOnly = true;
            this.dgvFactura.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFactura.Size = new System.Drawing.Size(490, 150);
            this.dgvFactura.TabIndex = 7;
            this.dgvFactura.SelectionChanged += new System.EventHandler(this.dgvFactura_SelectionChanged);
            //
            // lblFechaPago
            //
            this.lblFechaPago.AutoSize = true;
            this.lblFechaPago.Location = new System.Drawing.Point(517, 76);
            this.lblFechaPago.Name = "lblFechaPago";
            this.lblFechaPago.Size = new System.Drawing.Size(80, 13);
            this.lblFechaPago.TabIndex = 8;
            this.lblFechaPago.Text = "Fecha de pago";
            //
            // dtpFechaPago
            //
            this.dtpFechaPago.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaPago.Location = new System.Drawing.Point(520, 92);
            this.dtpFechaPago.Name = "dtpFechaPago";
            this.dtpFechaPago.Size = new System.Drawing.Size(200, 20);
            this.dtpFechaPago.TabIndex = 9;
            //
            // lblMonto
            //
            this.lblMonto.AutoSize = true;
            this.lblMonto.Location = new System.Drawing.Point(517, 120);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(48, 13);
            this.lblMonto.TabIndex = 10;
            this.lblMonto.Text = "Monto $";
            //
            // numMonto
            //
            this.numMonto.DecimalPlaces = 2;
            this.numMonto.Location = new System.Drawing.Point(520, 136);
            this.numMonto.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numMonto.Name = "numMonto";
            this.numMonto.Size = new System.Drawing.Size(200, 20);
            this.numMonto.TabIndex = 11;
            this.numMonto.ThousandsSeparator = true;
            //
            // btnRegistrarPago
            //
            this.btnRegistrarPago.Location = new System.Drawing.Point(520, 170);
            this.btnRegistrarPago.Name = "btnRegistrarPago";
            this.btnRegistrarPago.Size = new System.Drawing.Size(97, 25);
            this.btnRegistrarPago.TabIndex = 12;
            this.btnRegistrarPago.Text = "Registrar pago";
            this.btnRegistrarPago.UseVisualStyleBackColor = true;
            this.btnRegistrarPago.Click += new System.EventHandler(this.btnRegistrarPago_Click);
            //
            // btnModificar
            //
            this.btnModificar.Location = new System.Drawing.Point(623, 170);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(97, 25);
            this.btnModificar.TabIndex = 13;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            //
            // btnEliminar
            //
            this.btnEliminar.Location = new System.Drawing.Point(520, 201);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(97, 25);
            this.btnEliminar.TabIndex = 14;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            //
            // btnLimpiar
            //
            this.btnLimpiar.Location = new System.Drawing.Point(623, 201);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(97, 25);
            this.btnLimpiar.TabIndex = 15;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            //
            // lblTotalPagado
            //
            this.lblTotalPagado.AutoSize = true;
            this.lblTotalPagado.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPagado.Location = new System.Drawing.Point(517, 252);
            this.lblTotalPagado.Name = "lblTotalPagado";
            this.lblTotalPagado.Size = new System.Drawing.Size(98, 13);
            this.lblTotalPagado.TabIndex = 16;
            this.lblTotalPagado.Text = "Total pagado: -";
            //
            // GUI_Factura
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(736, 416);
            this.Controls.Add(this.lblTotalPagado);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnRegistrarPago);
            this.Controls.Add(this.numMonto);
            this.Controls.Add(this.lblMonto);
            this.Controls.Add(this.dtpFechaPago);
            this.Controls.Add(this.lblFechaPago);
            this.Controls.Add(this.dgvFactura);
            this.Controls.Add(this.lblFacturas);
            this.Controls.Add(this.dgvSuscripcion);
            this.Controls.Add(this.lblSuscripciones);
            this.Controls.Add(this.lblSocio);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.txtDni);
            this.Controls.Add(this.lblDni);
            this.Name = "GUI_Factura";
            this.Text = "Facturas y pagos";
            this.Load += new System.EventHandler(this.GUI_Factura_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuscripcion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFactura)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMonto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.TextBox txtDni;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lblSocio;
        private System.Windows.Forms.Label lblSuscripciones;
        private System.Windows.Forms.DataGridView dgvSuscripcion;
        private System.Windows.Forms.Label lblFacturas;
        private System.Windows.Forms.DataGridView dgvFactura;
        private System.Windows.Forms.Label lblFechaPago;
        private System.Windows.Forms.DateTimePicker dtpFechaPago;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.NumericUpDown numMonto;
        private System.Windows.Forms.Button btnRegistrarPago;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblTotalPagado;
    }
}
