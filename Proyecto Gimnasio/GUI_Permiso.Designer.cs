namespace Proyecto_Gimnasio
{
    partial class GUI_Permiso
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
            this.tvPermisos = new System.Windows.Forms.TreeView();
            this.grpFamilia = new System.Windows.Forms.GroupBox();
            this.lblNombreFamilia = new System.Windows.Forms.Label();
            this.txtNombreFamilia = new System.Windows.Forms.TextBox();
            this.btnAgregarFamilia = new System.Windows.Forms.Button();
            this.grpAsignar = new System.Windows.Forms.GroupBox();
            this.lblFamilia = new System.Windows.Forms.Label();
            this.cmbFamilia = new System.Windows.Forms.ComboBox();
            this.btnEliminarFamilia = new System.Windows.Forms.Button();
            this.lblPermiso = new System.Windows.Forms.Label();
            this.cmbPermiso = new System.Windows.Forms.ComboBox();
            this.btnAsignar = new System.Windows.Forms.Button();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.grpFamilia.SuspendLayout();
            this.grpAsignar.SuspendLayout();
            this.SuspendLayout();
            //
            // tvPermisos
            //
            this.tvPermisos.HideSelection = false;
            this.tvPermisos.Location = new System.Drawing.Point(12, 12);
            this.tvPermisos.Name = "tvPermisos";
            this.tvPermisos.Size = new System.Drawing.Size(300, 386);
            this.tvPermisos.TabIndex = 0;
            this.tvPermisos.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvPermisos_AfterSelect);
            //
            // grpFamilia
            //
            this.grpFamilia.Controls.Add(this.btnAgregarFamilia);
            this.grpFamilia.Controls.Add(this.txtNombreFamilia);
            this.grpFamilia.Controls.Add(this.lblNombreFamilia);
            this.grpFamilia.Location = new System.Drawing.Point(328, 12);
            this.grpFamilia.Name = "grpFamilia";
            this.grpFamilia.Size = new System.Drawing.Size(260, 100);
            this.grpFamilia.TabIndex = 1;
            this.grpFamilia.TabStop = false;
            this.grpFamilia.Text = "Nueva familia (rol)";
            //
            // lblNombreFamilia
            //
            this.lblNombreFamilia.AutoSize = true;
            this.lblNombreFamilia.Location = new System.Drawing.Point(9, 22);
            this.lblNombreFamilia.Name = "lblNombreFamilia";
            this.lblNombreFamilia.Size = new System.Drawing.Size(44, 13);
            this.lblNombreFamilia.TabIndex = 0;
            this.lblNombreFamilia.Text = "Nombre";
            //
            // txtNombreFamilia
            //
            this.txtNombreFamilia.Location = new System.Drawing.Point(12, 38);
            this.txtNombreFamilia.MaxLength = 50;
            this.txtNombreFamilia.Name = "txtNombreFamilia";
            this.txtNombreFamilia.Size = new System.Drawing.Size(236, 20);
            this.txtNombreFamilia.TabIndex = 1;
            //
            // btnAgregarFamilia
            //
            this.btnAgregarFamilia.Location = new System.Drawing.Point(12, 66);
            this.btnAgregarFamilia.Name = "btnAgregarFamilia";
            this.btnAgregarFamilia.Size = new System.Drawing.Size(115, 25);
            this.btnAgregarFamilia.TabIndex = 2;
            this.btnAgregarFamilia.Text = "Agregar familia";
            this.btnAgregarFamilia.UseVisualStyleBackColor = true;
            this.btnAgregarFamilia.Click += new System.EventHandler(this.btnAgregarFamilia_Click);
            //
            // grpAsignar
            //
            this.grpAsignar.Controls.Add(this.btnQuitar);
            this.grpAsignar.Controls.Add(this.btnAsignar);
            this.grpAsignar.Controls.Add(this.cmbPermiso);
            this.grpAsignar.Controls.Add(this.lblPermiso);
            this.grpAsignar.Controls.Add(this.btnEliminarFamilia);
            this.grpAsignar.Controls.Add(this.cmbFamilia);
            this.grpAsignar.Controls.Add(this.lblFamilia);
            this.grpAsignar.Location = new System.Drawing.Point(328, 122);
            this.grpAsignar.Name = "grpAsignar";
            this.grpAsignar.Size = new System.Drawing.Size(260, 210);
            this.grpAsignar.TabIndex = 2;
            this.grpAsignar.TabStop = false;
            this.grpAsignar.Text = "Permisos de la familia";
            //
            // lblFamilia
            //
            this.lblFamilia.AutoSize = true;
            this.lblFamilia.Location = new System.Drawing.Point(9, 22);
            this.lblFamilia.Name = "lblFamilia";
            this.lblFamilia.Size = new System.Drawing.Size(39, 13);
            this.lblFamilia.TabIndex = 0;
            this.lblFamilia.Text = "Familia";
            //
            // cmbFamilia
            //
            this.cmbFamilia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFamilia.FormattingEnabled = true;
            this.cmbFamilia.Location = new System.Drawing.Point(12, 38);
            this.cmbFamilia.Name = "cmbFamilia";
            this.cmbFamilia.Size = new System.Drawing.Size(236, 21);
            this.cmbFamilia.TabIndex = 1;
            //
            // btnEliminarFamilia
            //
            this.btnEliminarFamilia.Location = new System.Drawing.Point(12, 66);
            this.btnEliminarFamilia.Name = "btnEliminarFamilia";
            this.btnEliminarFamilia.Size = new System.Drawing.Size(115, 25);
            this.btnEliminarFamilia.TabIndex = 2;
            this.btnEliminarFamilia.Text = "Eliminar familia";
            this.btnEliminarFamilia.UseVisualStyleBackColor = true;
            this.btnEliminarFamilia.Click += new System.EventHandler(this.btnEliminarFamilia_Click);
            //
            // lblPermiso
            //
            this.lblPermiso.AutoSize = true;
            this.lblPermiso.Location = new System.Drawing.Point(9, 104);
            this.lblPermiso.Name = "lblPermiso";
            this.lblPermiso.Size = new System.Drawing.Size(155, 13);
            this.lblPermiso.TabIndex = 3;
            this.lblPermiso.Text = "Permiso a agregar a la familia";
            //
            // cmbPermiso
            //
            this.cmbPermiso.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPermiso.FormattingEnabled = true;
            this.cmbPermiso.Location = new System.Drawing.Point(12, 120);
            this.cmbPermiso.Name = "cmbPermiso";
            this.cmbPermiso.Size = new System.Drawing.Size(236, 21);
            this.cmbPermiso.TabIndex = 4;
            //
            // btnAsignar
            //
            this.btnAsignar.Location = new System.Drawing.Point(12, 148);
            this.btnAsignar.Name = "btnAsignar";
            this.btnAsignar.Size = new System.Drawing.Size(115, 25);
            this.btnAsignar.TabIndex = 5;
            this.btnAsignar.Text = "Agregar a la familia";
            this.btnAsignar.UseVisualStyleBackColor = true;
            this.btnAsignar.Click += new System.EventHandler(this.btnAsignar_Click);
            //
            // btnQuitar
            //
            this.btnQuitar.Location = new System.Drawing.Point(133, 148);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(115, 25);
            this.btnQuitar.TabIndex = 6;
            this.btnQuitar.Text = "Quitar seleccionado";
            this.btnQuitar.UseVisualStyleBackColor = true;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
            //
            // GUI_Permiso
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(602, 412);
            this.Controls.Add(this.grpAsignar);
            this.Controls.Add(this.grpFamilia);
            this.Controls.Add(this.tvPermisos);
            this.Name = "GUI_Permiso";
            this.Text = "Roles y permisos";
            this.Load += new System.EventHandler(this.GUI_Permiso_Load);
            this.grpFamilia.ResumeLayout(false);
            this.grpFamilia.PerformLayout();
            this.grpAsignar.ResumeLayout(false);
            this.grpAsignar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView tvPermisos;
        private System.Windows.Forms.GroupBox grpFamilia;
        private System.Windows.Forms.Label lblNombreFamilia;
        private System.Windows.Forms.TextBox txtNombreFamilia;
        private System.Windows.Forms.Button btnAgregarFamilia;
        private System.Windows.Forms.GroupBox grpAsignar;
        private System.Windows.Forms.Label lblFamilia;
        private System.Windows.Forms.ComboBox cmbFamilia;
        private System.Windows.Forms.Button btnEliminarFamilia;
        private System.Windows.Forms.Label lblPermiso;
        private System.Windows.Forms.ComboBox cmbPermiso;
        private System.Windows.Forms.Button btnAsignar;
        private System.Windows.Forms.Button btnQuitar;
    }
}
