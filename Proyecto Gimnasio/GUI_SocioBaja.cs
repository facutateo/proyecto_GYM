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
    public partial class GUI_SocioBaja : Form
    {
        public GUI_SocioBaja()
        {
            InitializeComponent();
        }
        BLL.Socio gestorSocio = new BLL.Socio();
        private void button1_Click(object sender, EventArgs e)
        {
            int fa = gestorSocio.BajaSocio(txtDni.Text);
            if(fa == 0) { MessageBox.Show("Hubo un error al dar de baja el socio", "Error del sistema.", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Error); return; }
            MessageBox.Show("La operación se completó exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
