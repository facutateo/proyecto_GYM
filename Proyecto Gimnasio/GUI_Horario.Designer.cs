namespace Proyecto_Gimnasio
{
    partial class GUI_Horario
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
            this.dgvHorario = new System.Windows.Forms.DataGridView();
            this.lblDiaSemana = new System.Windows.Forms.Label();
            this.cmbDiaSemana = new System.Windows.Forms.ComboBox();
            this.lblHoraInicio = new System.Windows.Forms.Label();
            this.dtpHoraInicio = new System.Windows.Forms.DateTimePicker();
            this.lblCupoMaximo = new System.Windows.Forms.Label();
            this.numCupoMaximo = new System.Windows.Forms.NumericUpDown();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.grpActividades = new System.Windows.Forms.GroupBox();
            this.lstActividades = new System.Windows.Forms.ListBox();
            this.cmbActividad = new System.Windows.Forms.ComboBox();
            this.btnAsignarActividad = new System.Windows.Forms.Button();
            this.btnQuitarActividad = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHorario)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCupoMaximo)).BeginInit();
            this.grpActividades.SuspendLayout();
            this.SuspendLayout();
            //
            // dgvHorario
            //
            this.dgvHorario.AllowUserToAddRows = false;
            this.dgvHorario.AllowUserToDeleteRows = false;
            this.dgvHorario.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHorario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHorario.Location = new System.Drawing.Point(12, 12);
            this.dgvHorario.MultiSelect = false;
            this.dgvHorario.Name = "dgvHorario";
            this.dgvHorario.ReadOnly = true;
            this.dgvHorario.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHorario.Size = new System.Drawing.Size(400, 386);
            this.dgvHorario.TabIndex = 0;
            this.dgvHorario.SelectionChanged += new System.EventHandler(this.dgvHorario_SelectionChanged);
            //
            // lblDiaSemana
            //
            this.lblDiaSemana.AutoSize = true;
            this.lblDiaSemana.Location = new System.Drawing.Point(427, 12);
            this.lblDiaSemana.Name = "lblDiaSemana";
            this.lblDiaSemana.Size = new System.Drawing.Size(25, 13);
            this.lblDiaSemana.TabIndex = 1;
            this.lblDiaSemana.Text = "Día";
            //
            // cmbDiaSemana
            //
            this.cmbDiaSemana.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiaSemana.FormattingEnabled = true;
            this.cmbDiaSemana.Location = new System.Drawing.Point(430, 28);
            this.cmbDiaSemana.Name = "cmbDiaSemana";
            this.cmbDiaSemana.Size = new System.Drawing.Size(200, 21);
            this.cmbDiaSemana.TabIndex = 2;
            //
            // lblHoraInicio
            //
            this.lblHoraInicio.AutoSize = true;
            this.lblHoraInicio.Location = new System.Drawing.Point(427, 56);
            this.lblHoraInicio.Name = "lblHoraInicio";
            this.lblHoraInicio.Size = new System.Drawing.Size(76, 13);
            this.lblHoraInicio.TabIndex = 3;
            this.lblHoraInicio.Text = "Hora de inicio";
            //
            // dtpHoraInicio
            //
            this.dtpHoraInicio.CustomFormat = "HH:mm";
            this.dtpHoraInicio.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHoraInicio.Location = new System.Drawing.Point(430, 72);
            this.dtpHoraInicio.Name = "dtpHoraInicio";
            this.dtpHoraInicio.ShowUpDown = true;
            this.dtpHoraInicio.Size = new System.Drawing.Size(200, 20);
            this.dtpHoraInicio.TabIndex = 4;
            //
            // lblCupoMaximo
            //
            this.lblCupoMaximo.AutoSize = true;
            this.lblCupoMaximo.Location = new System.Drawing.Point(427, 100);
            this.lblCupoMaximo.Name = "lblCupoMaximo";
            this.lblCupoMaximo.Size = new System.Drawing.Size(71, 13);
            this.lblCupoMaximo.TabIndex = 5;
            this.lblCupoMaximo.Text = "Cupo máximo";
            //
            // numCupoMaximo
            //
            this.numCupoMaximo.Location = new System.Drawing.Point(430, 116);
            this.numCupoMaximo.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numCupoMaximo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCupoMaximo.Name = "numCupoMaximo";
            this.numCupoMaximo.Size = new System.Drawing.Size(200, 20);
            this.numCupoMaximo.TabIndex = 6;
            this.numCupoMaximo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // btnAgregar
            //
            this.btnAgregar.Location = new System.Drawing.Point(430, 150);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(97, 25);
            this.btnAgregar.TabIndex = 7;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            //
            // btnModificar
            //
            this.btnModificar.Location = new System.Drawing.Point(533, 150);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(97, 25);
            this.btnModificar.TabIndex = 8;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            //
            // btnEliminar
            //
            this.btnEliminar.Location = new System.Drawing.Point(430, 181);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(97, 25);
            this.btnEliminar.TabIndex = 9;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            //
            // btnLimpiar
            //
            this.btnLimpiar.Location = new System.Drawing.Point(533, 181);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(97, 25);
            this.btnLimpiar.TabIndex = 10;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            //
            // grpActividades
            //
            this.grpActividades.Controls.Add(this.btnQuitarActividad);
            this.grpActividades.Controls.Add(this.btnAsignarActividad);
            this.grpActividades.Controls.Add(this.cmbActividad);
            this.grpActividades.Controls.Add(this.lstActividades);
            this.grpActividades.Location = new System.Drawing.Point(430, 216);
            this.grpActividades.Name = "grpActividades";
            this.grpActividades.Size = new System.Drawing.Size(200, 182);
            this.grpActividades.TabIndex = 11;
            this.grpActividades.TabStop = false;
            this.grpActividades.Text = "Actividades en este horario";
            //
            // lstActividades
            //
            this.lstActividades.FormattingEnabled = true;
            this.lstActividades.Location = new System.Drawing.Point(8, 19);
            this.lstActividades.Name = "lstActividades";
            this.lstActividades.Size = new System.Drawing.Size(184, 82);
            this.lstActividades.TabIndex = 0;
            //
            // cmbActividad
            //
            this.cmbActividad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbActividad.FormattingEnabled = true;
            this.cmbActividad.Location = new System.Drawing.Point(8, 115);
            this.cmbActividad.Name = "cmbActividad";
            this.cmbActividad.Size = new System.Drawing.Size(184, 21);
            this.cmbActividad.TabIndex = 1;
            //
            // btnAsignarActividad
            //
            this.btnAsignarActividad.Location = new System.Drawing.Point(8, 146);
            this.btnAsignarActividad.Name = "btnAsignarActividad";
            this.btnAsignarActividad.Size = new System.Drawing.Size(89, 25);
            this.btnAsignarActividad.TabIndex = 2;
            this.btnAsignarActividad.Text = "Asignar";
            this.btnAsignarActividad.UseVisualStyleBackColor = true;
            this.btnAsignarActividad.Click += new System.EventHandler(this.btnAsignarActividad_Click);
            //
            // btnQuitarActividad
            //
            this.btnQuitarActividad.Location = new System.Drawing.Point(103, 146);
            this.btnQuitarActividad.Name = "btnQuitarActividad";
            this.btnQuitarActividad.Size = new System.Drawing.Size(89, 25);
            this.btnQuitarActividad.TabIndex = 3;
            this.btnQuitarActividad.Text = "Quitar";
            this.btnQuitarActividad.UseVisualStyleBackColor = true;
            this.btnQuitarActividad.Click += new System.EventHandler(this.btnQuitarActividad_Click);
            //
            // GUI_Horario
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(646, 412);
            this.Controls.Add(this.grpActividades);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.numCupoMaximo);
            this.Controls.Add(this.lblCupoMaximo);
            this.Controls.Add(this.dtpHoraInicio);
            this.Controls.Add(this.lblHoraInicio);
            this.Controls.Add(this.cmbDiaSemana);
            this.Controls.Add(this.lblDiaSemana);
            this.Controls.Add(this.dgvHorario);
            this.Name = "GUI_Horario";
            this.Text = "Horarios y cronograma";
            this.Load += new System.EventHandler(this.GUI_Horario_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHorario)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCupoMaximo)).EndInit();
            this.grpActividades.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvHorario;
        private System.Windows.Forms.Label lblDiaSemana;
        private System.Windows.Forms.ComboBox cmbDiaSemana;
        private System.Windows.Forms.Label lblHoraInicio;
        private System.Windows.Forms.DateTimePicker dtpHoraInicio;
        private System.Windows.Forms.Label lblCupoMaximo;
        private System.Windows.Forms.NumericUpDown numCupoMaximo;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.GroupBox grpActividades;
        private System.Windows.Forms.ListBox lstActividades;
        private System.Windows.Forms.ComboBox cmbActividad;
        private System.Windows.Forms.Button btnAsignarActividad;
        private System.Windows.Forms.Button btnQuitarActividad;
    }
}
