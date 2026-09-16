using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Gimnasio
{
    public partial class GUI_SocioListar : Form
    {
        public GUI_SocioListar()
        {
            InitializeComponent();
        }
        BLL.Socio gestorSocio = new BLL.Socio();
        private void GUI_SocioListar_Load(object sender, EventArgs e)
        {
            dgvSocio.DataSource = null;
            dgvSocio.DataSource = gestorSocio.ListarSocio();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            dgvSocio.DataSource = null;
            dgvSocio.DataSource = gestorSocio.ListarSocio();
        }
    }
}
