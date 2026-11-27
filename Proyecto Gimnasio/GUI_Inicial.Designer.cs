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
            this.suscripcionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionarSuscripcionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.facturasYPagosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.actividadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionarActividadesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.horariosYCronogramaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inscripcionesAClasesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.planToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionarPlanesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionarServiciosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionarBeneficiosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verReportesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.seguridadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionarUsuariosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rolesYPermisosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sesionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cerrarSesionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblSesion = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip2.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip2
            //
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.socioToolStripMenuItem,
            this.suscripcionToolStripMenuItem,
            this.actividadToolStripMenuItem,
            this.planToolStripMenuItem,
            this.reportesToolStripMenuItem,
            this.seguridadToolStripMenuItem,
            this.sesionToolStripMenuItem});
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
            // suscripcionToolStripMenuItem
            //
            this.suscripcionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.gestionarSuscripcionesToolStripMenuItem,
            this.facturasYPagosToolStripMenuItem});
            this.suscripcionToolStripMenuItem.Name = "suscripcionToolStripMenuItem";
            this.suscripcionToolStripMenuItem.Size = new System.Drawing.Size(80, 20);
            this.suscripcionToolStripMenuItem.Text = "Suscripción";
            //
            // gestionarSuscripcionesToolStripMenuItem
            //
            this.gestionarSuscripcionesToolStripMenuItem.Name = "gestionarSuscripcionesToolStripMenuItem";
            this.gestionarSuscripcionesToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.gestionarSuscripcionesToolStripMenuItem.Text = "Gestionar suscripciones";
            this.gestionarSuscripcionesToolStripMenuItem.Click += new System.EventHandler(this.gestionarSuscripcionesToolStripMenuItem_Click);
            //
            // facturasYPagosToolStripMenuItem
            //
            this.facturasYPagosToolStripMenuItem.Name = "facturasYPagosToolStripMenuItem";
            this.facturasYPagosToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.facturasYPagosToolStripMenuItem.Text = "Facturas y pagos";
            this.facturasYPagosToolStripMenuItem.Click += new System.EventHandler(this.facturasYPagosToolStripMenuItem_Click);
            //
            // actividadToolStripMenuItem
            //
            this.actividadToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.gestionarActividadesToolStripMenuItem,
            this.horariosYCronogramaToolStripMenuItem,
            this.inscripcionesAClasesToolStripMenuItem});
            this.actividadToolStripMenuItem.Name = "actividadToolStripMenuItem";
            this.actividadToolStripMenuItem.Size = new System.Drawing.Size(69, 20);
            this.actividadToolStripMenuItem.Text = "Actividad";
            //
            // gestionarActividadesToolStripMenuItem
            //
            this.gestionarActividadesToolStripMenuItem.Name = "gestionarActividadesToolStripMenuItem";
            this.gestionarActividadesToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.gestionarActividadesToolStripMenuItem.Text = "Gestionar actividades";
            this.gestionarActividadesToolStripMenuItem.Click += new System.EventHandler(this.gestionarActividadesToolStripMenuItem_Click);
            //
            // horariosYCronogramaToolStripMenuItem
            //
            this.horariosYCronogramaToolStripMenuItem.Name = "horariosYCronogramaToolStripMenuItem";
            this.horariosYCronogramaToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.horariosYCronogramaToolStripMenuItem.Text = "Horarios y cronograma";
            this.horariosYCronogramaToolStripMenuItem.Click += new System.EventHandler(this.horariosYCronogramaToolStripMenuItem_Click);
            //
            // inscripcionesAClasesToolStripMenuItem
            //
            this.inscripcionesAClasesToolStripMenuItem.Name = "inscripcionesAClasesToolStripMenuItem";
            this.inscripcionesAClasesToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.inscripcionesAClasesToolStripMenuItem.Text = "Inscripciones a clases";
            this.inscripcionesAClasesToolStripMenuItem.Click += new System.EventHandler(this.inscripcionesAClasesToolStripMenuItem_Click);
            //
            // planToolStripMenuItem
            //
            this.planToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.gestionarPlanesToolStripMenuItem,
            this.gestionarServiciosToolStripMenuItem,
            this.gestionarBeneficiosToolStripMenuItem});
            this.planToolStripMenuItem.Name = "planToolStripMenuItem";
            this.planToolStripMenuItem.Size = new System.Drawing.Size(42, 20);
            this.planToolStripMenuItem.Text = "Plan";
            //
            // gestionarPlanesToolStripMenuItem
            //
            this.gestionarPlanesToolStripMenuItem.Name = "gestionarPlanesToolStripMenuItem";
            this.gestionarPlanesToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.gestionarPlanesToolStripMenuItem.Text = "Gestionar planes";
            this.gestionarPlanesToolStripMenuItem.Click += new System.EventHandler(this.gestionarPlanesToolStripMenuItem_Click);
            //
            // gestionarServiciosToolStripMenuItem
            //
            this.gestionarServiciosToolStripMenuItem.Name = "gestionarServiciosToolStripMenuItem";
            this.gestionarServiciosToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.gestionarServiciosToolStripMenuItem.Text = "Gestionar servicios";
            this.gestionarServiciosToolStripMenuItem.Click += new System.EventHandler(this.gestionarServiciosToolStripMenuItem_Click);
            //
            // gestionarBeneficiosToolStripMenuItem
            //
            this.gestionarBeneficiosToolStripMenuItem.Name = "gestionarBeneficiosToolStripMenuItem";
            this.gestionarBeneficiosToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.gestionarBeneficiosToolStripMenuItem.Text = "Gestionar beneficios";
            this.gestionarBeneficiosToolStripMenuItem.Click += new System.EventHandler(this.gestionarBeneficiosToolStripMenuItem_Click);
            //
            // reportesToolStripMenuItem
            //
            this.reportesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.verReportesToolStripMenuItem});
            this.reportesToolStripMenuItem.Name = "reportesToolStripMenuItem";
            this.reportesToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.reportesToolStripMenuItem.Text = "Reportes";
            //
            // verReportesToolStripMenuItem
            //
            this.verReportesToolStripMenuItem.Name = "verReportesToolStripMenuItem";
            this.verReportesToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.verReportesToolStripMenuItem.Text = "Ver reportes";
            this.verReportesToolStripMenuItem.Click += new System.EventHandler(this.verReportesToolStripMenuItem_Click);
            //
            // seguridadToolStripMenuItem
            //
            this.seguridadToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.gestionarUsuariosToolStripMenuItem,
            this.rolesYPermisosToolStripMenuItem});
            this.seguridadToolStripMenuItem.Name = "seguridadToolStripMenuItem";
            this.seguridadToolStripMenuItem.Size = new System.Drawing.Size(72, 20);
            this.seguridadToolStripMenuItem.Text = "Seguridad";
            //
            // gestionarUsuariosToolStripMenuItem
            //
            this.gestionarUsuariosToolStripMenuItem.Name = "gestionarUsuariosToolStripMenuItem";
            this.gestionarUsuariosToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.gestionarUsuariosToolStripMenuItem.Text = "Gestionar usuarios";
            this.gestionarUsuariosToolStripMenuItem.Click += new System.EventHandler(this.gestionarUsuariosToolStripMenuItem_Click);
            //
            // rolesYPermisosToolStripMenuItem
            //
            this.rolesYPermisosToolStripMenuItem.Name = "rolesYPermisosToolStripMenuItem";
            this.rolesYPermisosToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.rolesYPermisosToolStripMenuItem.Text = "Roles y permisos";
            this.rolesYPermisosToolStripMenuItem.Click += new System.EventHandler(this.rolesYPermisosToolStripMenuItem_Click);
            //
            // sesionToolStripMenuItem
            //
            this.sesionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cerrarSesionToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.sesionToolStripMenuItem.Name = "sesionToolStripMenuItem";
            this.sesionToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.sesionToolStripMenuItem.Text = "Sesión";
            //
            // cerrarSesionToolStripMenuItem
            //
            this.cerrarSesionToolStripMenuItem.Name = "cerrarSesionToolStripMenuItem";
            this.cerrarSesionToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.cerrarSesionToolStripMenuItem.Text = "Cerrar sesión";
            this.cerrarSesionToolStripMenuItem.Click += new System.EventHandler(this.cerrarSesionToolStripMenuItem_Click);
            //
            // salirToolStripMenuItem
            //
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            //
            // statusStrip1
            //
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblSesion});
            this.statusStrip1.Location = new System.Drawing.Point(0, 471);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(899, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            //
            // lblSesion
            //
            this.lblSesion.Name = "lblSesion";
            this.lblSesion.Size = new System.Drawing.Size(0, 17);
            //
            // GUI_Inicial
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(899, 493);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip2);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip2;
            this.Name = "GUI_Inicial";
            this.Text = "AdminGYM";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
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
        private System.Windows.Forms.ToolStripMenuItem suscripcionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionarSuscripcionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem facturasYPagosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem actividadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionarActividadesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem horariosYCronogramaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inscripcionesAClasesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem planToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionarPlanesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionarServiciosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionarBeneficiosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verReportesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem seguridadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionarUsuariosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rolesYPermisosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sesionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cerrarSesionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblSesion;
    }
}
