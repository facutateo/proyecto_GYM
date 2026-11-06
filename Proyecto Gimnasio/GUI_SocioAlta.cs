using BE;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;

namespace Proyecto_Gimnasio
{
    public partial class GUI_SocioAlta : Form
    {
        public GUI_SocioAlta()
        {
            InitializeComponent();
        }
        BLL.Socio gestorSocio = new BLL.Socio();
        private void button1_Click(object sender, EventArgs e)
        {
            int fa = 0;
            BE.Socio nuevo = new BE.Socio();
            nuevo.Nombre = txtNombre.Text;
            nuevo.Apellido = txtApellido.Text;
            nuevo.Genero = cmbGenero.Text;
            nuevo.Edad = (int)numEdad.Value;
            nuevo.DNI = mtxtDni.Text;
            nuevo.Celular = mtxtCelular.Text;
            nuevo.FechaAlta = DateTime.Today;
            nuevo.Estado = true;
            try
            {
                nuevo.Mail = new MailAddress(txtMail.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("El mail ingresado no es valido.", "Error del sistema", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Error);
                return;
            }
            fa = gestorSocio.AltaSocio(nuevo);
            if (fa == 0) { MessageBox.Show("Hubo un error al agregar el socio", "Error del sistema.", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Error); return; }
            MessageBox.Show("La operación se completó exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
