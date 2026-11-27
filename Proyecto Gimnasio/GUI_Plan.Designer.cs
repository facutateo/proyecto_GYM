namespace Proyecto_Gimnasio
{
    partial class GUI_Plan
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
            this.dgvPlan = new System.Windows.Forms.DataGridView();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblPrecioBase = new System.Windows.Forms.Label();
            this.numPrecioBase = new System.Windows.Forms.NumericUpDown();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.grpServicios = new System.Windows.Forms.GroupBox();
            this.lstServicios = new System.Windows.Forms.ListBox();
            this.cmbServicio = new System.Windows.Forms.ComboBox();
            this.btnAsignarServicio = new System.Windows.Forms.Button();
            this.btnQuitarServicio = new System.Windows.Forms.Button();
            this.grpBeneficios = new System.Windows.Forms.GroupBox();
            this.lstBeneficios = new System.Windows.Forms.ListBox();
            this.cmbBeneficio = new System.Windows.Forms.ComboBox();
            this.btnAsignarBeneficio = new System.Windows.Forms.Button();
            this.btnQuitarBeneficio = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecioBase)).BeginInit();
            this.grpServicios.SuspendLayout();
            this.grpBeneficios.SuspendLayout();
            this.SuspendLayout();
            //
            // dgvPlan
            //
            this.dgvPlan.AllowUserToAddRows = false;
            this.dgvPlan.AllowUserToDeleteRows = false;
            this.dgvPlan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPlan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlan.Location = new System.Drawing.Point(12, 12);
            this.dgvPlan.MultiSelect = false;
            this.dgvPlan.Name = "dgvPlan";
            this.dgvPlan.ReadOnly = true;
            this.dgvPlan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPlan.Size = new System.Drawing.Size(400, 406);
            this.dgvPlan.TabIndex = 0;
            this.dgvPlan.SelectionChanged += new System.EventHandler(this.dgvPlan_SelectionChanged);
            //
            // lblNombre
            //
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(427, 12);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(44, 13);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre";
            //
            // txtNombre
            //
            this.txtNombre.Location = new System.Drawing.Point(430, 28);
            this.txtNombre.MaxLength = 50;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(200, 20);
            this.txtNombre.TabIndex = 2;
            //
            // lblPrecioBase
            //
            this.lblPrecioBase.AutoSize = true;
            this.lblPrecioBase.Location = new System.Drawing.Point(427, 56);
            this.lblPrecioBase.Name = "lblPrecioBase";
            this.lblPrecioBase.Size = new System.Drawing.Size(85, 13);
            this.lblPrecioBase.TabIndex = 3;
            this.lblPrecioBase.Text = "Precio mensual $";
            //
            // numPrecioBase
            //
            this.numPrecioBase.DecimalPlaces = 2;
            this.numPrecioBase.Location = new System.Drawing.Point(430, 72);
            this.numPrecioBase.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.numPrecioBase.Name = "numPrecioBase";
            this.numPrecioBase.Size = new System.Drawing.Size(200, 20);
            this.numPrecioBase.TabIndex = 4;
            this.numPrecioBase.ThousandsSeparator = true;
            //
            // btnAgregar
            //
            this.btnAgregar.Location = new System.Drawing.Point(430, 106);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(97, 25);
            this.btnAgregar.TabIndex = 5;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            //
            // btnModificar
            //
            this.btnModificar.Location = new System.Drawing.Point(533, 106);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(97, 25);
            this.btnModificar.TabIndex = 6;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            //
            // btnEliminar
            //
            this.btnEliminar.Location = new System.Drawing.Point(430, 137);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(97, 25);
            this.btnEliminar.TabIndex = 7;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            //
            // btnLimpiar
            //
            this.btnLimpiar.Location = new System.Drawing.Point(533, 137);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(97, 25);
            this.btnLimpiar.TabIndex = 8;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            //
            // grpServicios
            //
            this.grpServicios.Controls.Add(this.btnQuitarServicio);
            this.grpServicios.Controls.Add(this.btnAsignarServicio);
            this.grpServicios.Controls.Add(this.cmbServicio);
            this.grpServicios.Controls.Add(this.lstServicios);
            this.grpServicios.Location = new System.Drawing.Point(650, 12);
            this.grpServicios.Name = "grpServicios";
            this.grpServicios.Size = new System.Drawing.Size(200, 200);
            this.grpServicios.TabIndex = 9;
            this.grpServicios.TabStop = false;
            this.grpServicios.Text = "Servicios incluidos";
            //
            // lstServicios
            //
            this.lstServicios.FormattingEnabled = true;
            this.lstServicios.Location = new System.Drawing.Point(8, 19);
            this.lstServicios.Name = "lstServicios";
            this.lstServicios.Size = new System.Drawing.Size(184, 95);
            this.lstServicios.TabIndex = 0;
            //
            // cmbServicio
            //
            this.cmbServicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServicio.FormattingEnabled = true;
            this.cmbServicio.Location = new System.Drawing.Point(8, 128);
            this.cmbServicio.Name = "cmbServicio";
            this.cmbServicio.Size = new System.Drawing.Size(184, 21);
            this.cmbServicio.TabIndex = 1;
            //
            // btnAsignarServicio
            //
            this.btnAsignarServicio.Location = new System.Drawing.Point(8, 161);
            this.btnAsignarServicio.Name = "btnAsignarServicio";
            this.btnAsignarServicio.Size = new System.Drawing.Size(89, 25);
            this.btnAsignarServicio.TabIndex = 2;
            this.btnAsignarServicio.Text = "Asignar";
            this.btnAsignarServicio.UseVisualStyleBackColor = true;
            this.btnAsignarServicio.Click += new System.EventHandler(this.btnAsignarServicio_Click);
            //
            // btnQuitarServicio
            //
            this.btnQuitarServicio.Location = new System.Drawing.Point(103, 161);
            this.btnQuitarServicio.Name = "btnQuitarServicio";
            this.btnQuitarServicio.Size = new System.Drawing.Size(89, 25);
            this.btnQuitarServicio.TabIndex = 3;
            this.btnQuitarServicio.Text = "Quitar";
            this.btnQuitarServicio.UseVisualStyleBackColor = true;
            this.btnQuitarServicio.Click += new System.EventHandler(this.btnQuitarServicio_Click);
            //
            // grpBeneficios
            //
            this.grpBeneficios.Controls.Add(this.btnQuitarBeneficio);
            this.grpBeneficios.Controls.Add(this.btnAsignarBeneficio);
            this.grpBeneficios.Controls.Add(this.cmbBeneficio);
            this.grpBeneficios.Controls.Add(this.lstBeneficios);
            this.grpBeneficios.Location = new System.Drawing.Point(650, 218);
            this.grpBeneficios.Name = "grpBeneficios";
            this.grpBeneficios.Size = new System.Drawing.Size(200, 200);
            this.grpBeneficios.TabIndex = 10;
            this.grpBeneficios.TabStop = false;
            this.grpBeneficios.Text = "Beneficios que otorga";
            //
            // lstBeneficios
            //
            this.lstBeneficios.FormattingEnabled = true;
            this.lstBeneficios.Location = new System.Drawing.Point(8, 19);
            this.lstBeneficios.Name = "lstBeneficios";
            this.lstBeneficios.Size = new System.Drawing.Size(184, 95);
            this.lstBeneficios.TabIndex = 0;
            //
            // cmbBeneficio
            //
            this.cmbBeneficio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBeneficio.FormattingEnabled = true;
            this.cmbBeneficio.Location = new System.Drawing.Point(8, 128);
            this.cmbBeneficio.Name = "cmbBeneficio";
            this.cmbBeneficio.Size = new System.Drawing.Size(184, 21);
            this.cmbBeneficio.TabIndex = 1;
            //
            // btnAsignarBeneficio
            //
            this.btnAsignarBeneficio.Location = new System.Drawing.Point(8, 161);
            this.btnAsignarBeneficio.Name = "btnAsignarBeneficio";
            this.btnAsignarBeneficio.Size = new System.Drawing.Size(89, 25);
            this.btnAsignarBeneficio.TabIndex = 2;
            this.btnAsignarBeneficio.Text = "Asignar";
            this.btnAsignarBeneficio.UseVisualStyleBackColor = true;
            this.btnAsignarBeneficio.Click += new System.EventHandler(this.btnAsignarBeneficio_Click);
            //
            // btnQuitarBeneficio
            //
            this.btnQuitarBeneficio.Location = new System.Drawing.Point(103, 161);
            this.btnQuitarBeneficio.Name = "btnQuitarBeneficio";
            this.btnQuitarBeneficio.Size = new System.Drawing.Size(89, 25);
            this.btnQuitarBeneficio.TabIndex = 3;
            this.btnQuitarBeneficio.Text = "Quitar";
            this.btnQuitarBeneficio.UseVisualStyleBackColor = true;
            this.btnQuitarBeneficio.Click += new System.EventHandler(this.btnQuitarBeneficio_Click);
            //
            // GUI_Plan
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(864, 432);
            this.Controls.Add(this.grpBeneficios);
            this.Controls.Add(this.grpServicios);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.numPrecioBase);
            this.Controls.Add(this.lblPrecioBase);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.dgvPlan);
            this.Name = "GUI_Plan";
            this.Text = "Planes";
            this.Load += new System.EventHandler(this.GUI_Plan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecioBase)).EndInit();
            this.grpServicios.ResumeLayout(false);
            this.grpBeneficios.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPlan;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblPrecioBase;
        private System.Windows.Forms.NumericUpDown numPrecioBase;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.GroupBox grpServicios;
        private System.Windows.Forms.ListBox lstServicios;
        private System.Windows.Forms.ComboBox cmbServicio;
        private System.Windows.Forms.Button btnAsignarServicio;
        private System.Windows.Forms.Button btnQuitarServicio;
        private System.Windows.Forms.GroupBox grpBeneficios;
        private System.Windows.Forms.ListBox lstBeneficios;
        private System.Windows.Forms.ComboBox cmbBeneficio;
        private System.Windows.Forms.Button btnAsignarBeneficio;
        private System.Windows.Forms.Button btnQuitarBeneficio;
    }
}
