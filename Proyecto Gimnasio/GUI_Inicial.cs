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

        public GUI_Inicial()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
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

        private void agregarActividadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Acá podés abrir el formulario correspondiente, por ejemplo:
            // GUI_ActividadAlta frm = new GUI_ActividadAlta();
            // frm.ShowDialog();
        }
    }
}
