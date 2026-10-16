namespace Proyecto_Gimnasio
{
    partial class GUI_Inicial
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.socioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarSocioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.darDeBajaSocioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modificarSocioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verListaDeSociosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.actividadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarActividadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip2
            // 
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.socioToolStripMenuItem,
            this.actividadToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(899, 24);
            this.menuStrip2.TabIndex = 1;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // socioToolStripMenuItem
            // 
            this.socioToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarSocioToolStripMenuItem,
            this.darDeBajaSocioToolStripMenuItem,
            this.modificarSocioToolStripMenuItem,
            this.verListaDeSociosToolStripMenuItem});
            this.socioToolStripMenuItem.Name = "socioToolStripMenuItem";
            this.socioToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.socioToolStripMenuItem.Text = "Socio";
            // 
            // agregarSocioToolStripMenuItem
            // 
            this.agregarSocioToolStripMenuItem.Name = "agregarSocioToolStripMenuItem";
            this.agregarSocioToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.agregarSocioToolStripMenuItem.Text = "Agregar socio";
            this.agregarSocioToolStripMenuItem.Click += new System.EventHandler(this.agregarSocioToolStripMenuItem_Click);
            // 
            // darDeBajaSocioToolStripMenuItem
            // 
            this.darDeBajaSocioToolStripMenuItem.Name = "darDeBajaSocioToolStripMenuItem";
            this.darDeBajaSocioToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.darDeBajaSocioToolStripMenuItem.Text = "Dar de baja socio";
            this.darDeBajaSocioToolStripMenuItem.Click += new System.EventHandler(this.darDeBajaSocioToolStripMenuItem_Click);
            // 
            // modificarSocioToolStripMenuItem
            // 
            this.modificarSocioToolStripMenuItem.Name = "modificarSocioToolStripMenuItem";
            this.modificarSocioToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.modificarSocioToolStripMenuItem.Text = "Modificar socio";
            this.modificarSocioToolStripMenuItem.Click += new System.EventHandler(this.modificarSocioToolStripMenuItem_Click);
            // 
            // verListaDeSociosToolStripMenuItem
            // 
            this.verListaDeSociosToolStripMenuItem.Name = "verListaDeSociosToolStripMenuItem";
            this.verListaDeSociosToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.verListaDeSociosToolStripMenuItem.Text = "Ver lista de socios";
            this.verListaDeSociosToolStripMenuItem.Click += new System.EventHandler(this.verListaDeSociosToolStripMenuItem_Click);
            // 
            // actividadToolStripMenuItem
            // 
            this.actividadToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarActividadToolStripMenuItem});
            this.actividadToolStripMenuItem.Name = "actividadToolStripMenuItem";
            this.actividadToolStripMenuItem.Size = new System.Drawing.Size(69, 20);
            this.actividadToolStripMenuItem.Text = "Actividad";
            // 
            // agregarActividadToolStripMenuItem
            // 
            this.agregarActividadToolStripMenuItem.Name = "agregarActividadToolStripMenuItem";
            this.agregarActividadToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.agregarActividadToolStripMenuItem.Text = "Agregar actividad";
            this.agregarActividadToolStripMenuItem.Click += new System.EventHandler(this.agregarActividadToolStripMenuItem_Click);
            // 
            // GUI_Inicial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(899, 493);
            this.Controls.Add(this.menuStrip2);
            this.IsMdiContainer = true;
            this.Name = "GUI_Inicial";
            this.Text = "AdminGYM";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem socioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarSocioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem darDeBajaSocioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modificarSocioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verListaDeSociosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem actividadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarActividadToolStripMenuItem;
    }
}

