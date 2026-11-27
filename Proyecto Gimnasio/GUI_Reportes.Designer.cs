namespace Proyecto_Gimnasio
{
    partial class GUI_Reportes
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
            this.grpResumen = new System.Windows.Forms.GroupBox();
            this.lblGananciaTotal = new System.Windows.Forms.Label();
            this.lblMesMayorGanancia = new System.Windows.Forms.Label();
            this.lblMesMenorGanancia = new System.Windows.Forms.Label();
            this.lblReporte = new System.Windows.Forms.Label();
            this.cmbReporte = new System.Windows.Forms.ComboBox();
            this.lblDias = new System.Windows.Forms.Label();
            this.numDias = new System.Windows.Forms.NumericUpDown();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.dgvReporte = new System.Windows.Forms.DataGridView();
            this.grpResumen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte)).BeginInit();
            this.SuspendLayout();
            //
            // grpResumen
            //
            this.grpResumen.Controls.Add(this.lblMesMenorGanancia);
            this.grpResumen.Controls.Add(this.lblMesMayorGanancia);
            this.grpResumen.Controls.Add(this.lblGananciaTotal);
            this.grpResumen.Location = new System.Drawing.Point(12, 12);
            this.grpResumen.Name = "grpResumen";
            this.grpResumen.Size = new System.Drawing.Size(760, 56);
            this.grpResumen.TabIndex = 0;
            this.grpResumen.TabStop = false;
            this.grpResumen.Text = "Resumen de facturación";
            //
            // lblGananciaTotal
            //
            this.lblGananciaTotal.AutoSize = true;
            this.lblGananciaTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGananciaTotal.Location = new System.Drawing.Point(12, 24);
            this.lblGananciaTotal.Name = "lblGananciaTotal";
            this.lblGananciaTotal.Size = new System.Drawing.Size(104, 13);
            this.lblGananciaTotal.TabIndex = 0;
            this.lblGananciaTotal.Text = "Ganancia total: -";
            //
            // lblMesMayorGanancia
            //
            this.lblMesMayorGanancia.AutoSize = true;
            this.lblMesMayorGanancia.Location = new System.Drawing.Point(230, 24);
            this.lblMesMayorGanancia.Name = "lblMesMayorGanancia";
            this.lblMesMayorGanancia.Size = new System.Drawing.Size(125, 13);
            this.lblMesMayorGanancia.TabIndex = 1;
            this.lblMesMayorGanancia.Text = "Mes de mayor ganancia: -";
            //
            // lblMesMenorGanancia
            //
            this.lblMesMenorGanancia.AutoSize = true;
            this.lblMesMenorGanancia.Location = new System.Drawing.Point(495, 24);
            this.lblMesMenorGanancia.Name = "lblMesMenorGanancia";
            this.lblMesMenorGanancia.Size = new System.Drawing.Size(126, 13);
            this.lblMesMenorGanancia.TabIndex = 2;
            this.lblMesMenorGanancia.Text = "Mes de menor ganancia: -";
            //
            // lblReporte
            //
            this.lblReporte.AutoSize = true;
            this.lblReporte.Location = new System.Drawing.Point(9, 80);
            this.lblReporte.Name = "lblReporte";
            this.lblReporte.Size = new System.Drawing.Size(45, 13);
            this.lblReporte.TabIndex = 1;
            this.lblReporte.Text = "Reporte";
            //
            // cmbReporte
            //
            this.cmbReporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReporte.FormattingEnabled = true;
            this.cmbReporte.Location = new System.Drawing.Point(12, 96);
            this.cmbReporte.Name = "cmbReporte";
            this.cmbReporte.Size = new System.Drawing.Size(260, 21);
            this.cmbReporte.TabIndex = 2;
            this.cmbReporte.SelectedIndexChanged += new System.EventHandler(this.cmbReporte_SelectedIndexChanged);
            //
            // lblDias
            //
            this.lblDias.AutoSize = true;
            this.lblDias.Location = new System.Drawing.Point(285, 80);
            this.lblDias.Name = "lblDias";
            this.lblDias.Size = new System.Drawing.Size(103, 13);
            this.lblDias.TabIndex = 3;
            this.lblDias.Text = "Vencen en los próximos (días)";
            this.lblDias.Visible = false;
            //
            // numDias
            //
            this.numDias.Location = new System.Drawing.Point(288, 97);
            this.numDias.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.numDias.Name = "numDias";
            this.numDias.Size = new System.Drawing.Size(100, 20);
            this.numDias.TabIndex = 4;
            this.numDias.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            this.numDias.Visible = false;
            //
            // btnGenerar
            //
            this.btnGenerar.Location = new System.Drawing.Point(440, 94);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(97, 25);
            this.btnGenerar.TabIndex = 5;
            this.btnGenerar.Text = "Generar";
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            //
            // lblResultado
            //
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.Location = new System.Drawing.Point(9, 130);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(0, 13);
            this.lblResultado.TabIndex = 6;
            //
            // dgvReporte
            //
            this.dgvReporte.AllowUserToAddRows = false;
            this.dgvReporte.AllowUserToDeleteRows = false;
            this.dgvReporte.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReporte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReporte.Location = new System.Drawing.Point(12, 152);
            this.dgvReporte.Name = "dgvReporte";
            this.dgvReporte.ReadOnly = true;
            this.dgvReporte.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReporte.Size = new System.Drawing.Size(760, 300);
            this.dgvReporte.TabIndex = 7;
            //
            // GUI_Reportes
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(786, 466);
            this.Controls.Add(this.dgvReporte);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.numDias);
            this.Controls.Add(this.lblDias);
            this.Controls.Add(this.cmbReporte);
            this.Controls.Add(this.lblReporte);
            this.Controls.Add(this.grpResumen);
            this.Name = "GUI_Reportes";
            this.Text = "Reportes";
            this.Load += new System.EventHandler(this.GUI_Reportes_Load);
            this.grpResumen.ResumeLayout(false);
            this.grpResumen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpResumen;
        private System.Windows.Forms.Label lblGananciaTotal;
        private System.Windows.Forms.Label lblMesMayorGanancia;
        private System.Windows.Forms.Label lblMesMenorGanancia;
        private System.Windows.Forms.Label lblReporte;
        private System.Windows.Forms.ComboBox cmbReporte;
        private System.Windows.Forms.Label lblDias;
        private System.Windows.Forms.NumericUpDown numDias;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.DataGridView dgvReporte;
    }
}
