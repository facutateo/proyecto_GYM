using BE;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Gimnasio
{
    public partial class GUI_Inicial : Form
    {

        BLL.Socio gestorSocio = new BLL.Socio();
        BLL.Sesion sesion = BLL.Sesion.Instancia;

        // Lo lee Program para saber si tiene que volver a mostrar el login
        public bool CerroSesion { get; private set; }

        public GUI_Inicial()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            lblSesion.Text = $"Usuario: {sesion.Usuario.NombreUsuario}   |   Rol: {sesion.Usuario.Rol.Nombre}";
            AplicarPermisos();
        }

        // Muestra solo las opciones del menú para las que el rol del usuario tiene la patente
        private void AplicarPermisos()
        {
            // Se usan variables porque el getter de Visible de un ítem de submenú
            // devuelve false mientras el desplegable está cerrado
            bool socios = sesion.TienePermiso(Patentes.GestionSocios);
            bool suscripciones = sesion.TienePermiso(Patentes.GestionSuscripciones);
            bool facturas = sesion.TienePermiso(Patentes.GestionFacturas);
            bool actividades = sesion.TienePermiso(Patentes.GestionActividades);
            bool inscripciones = sesion.TienePermiso(Patentes.GestionInscripciones);
            bool planes = sesion.TienePermiso(Patentes.GestionPlanes);
            bool servicios = sesion.TienePermiso(Patentes.GestionServicios);
            bool beneficios = sesion.TienePermiso(Patentes.GestionBeneficios);

            socioToolStripMenuItem.Visible = socios;

            gestionarSuscripcionesToolStripMenuItem.Visible = suscripciones;
            facturasYPagosToolStripMenuItem.Visible = facturas;
            suscripcionToolStripMenuItem.Visible = suscripciones || facturas;

            gestionarActividadesToolStripMenuItem.Visible = actividades;
            horariosYCronogramaToolStripMenuItem.Visible = actividades;
            inscripcionesAClasesToolStripMenuItem.Visible = inscripciones;
            actividadToolStripMenuItem.Visible = actividades || inscripciones;

            gestionarPlanesToolStripMenuItem.Visible = planes;
            gestionarServiciosToolStripMenuItem.Visible = servicios;
            gestionarBeneficiosToolStripMenuItem.Visible = beneficios;
            planToolStripMenuItem.Visible = planes || servicios || beneficios;

            reportesToolStripMenuItem.Visible = sesion.TienePermiso(Patentes.VerReportes);

            seguridadToolStripMenuItem.Visible = sesion.TienePermiso(Patentes.GestionUsuarios);
        }

        private void AbrirFormulario(Form formulario)
        {
            formulario.MdiParent = this;
            formulario.Show();
        }

        private void agregarSocioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GUI_SocioAlta socioAlta = new GUI_SocioAlta();
            socioAlta.MdiParent = this;
            socioAlta.Show();
        }

        private void darDeBajaSocioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GUI_SocioBaja socioBaja = new GUI_SocioBaja();
            socioBaja.MdiParent = this;
            socioBaja.Show();
        }

        private void modificarSocioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GUI_SocioModificar socioModificar = new GUI_SocioModificar();
            socioModificar.MdiParent = this;
            socioModificar.Show();
        }
        private void verListaDeSociosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GUI_SocioListar socioListar = new GUI_SocioListar();
            socioListar.MdiParent = this;
            socioListar.Show();
        }

        private void gestionarSuscripcionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new GUI_Suscripcion());
        }

        private void facturasYPagosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new GUI_Factura());
        }

        private void gestionarActividadesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new GUI_Actividad());
        }

        private void horariosYCronogramaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new GUI_Horario());
        }

        private void inscripcionesAClasesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new GUI_Inscripcion());
        }

        private void gestionarPlanesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new GUI_Plan());
        }

        private void gestionarServiciosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new GUI_Servicio());
        }

        private void gestionarBeneficiosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new GUI_Beneficio());
        }

        private void verReportesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new GUI_Reportes());
        }

        private void gestionarUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new GUI_Usuario());
        }

        private void rolesYPermisosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new GUI_Permiso());
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea cerrar la sesión?", "Cerrar sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                sesion.CerrarSesion();
                CerroSesion = true;
                this.Close();
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
