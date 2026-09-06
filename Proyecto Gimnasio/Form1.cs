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
    public partial class Form1 : Form
    {

        BLL.Socio gestorSocio = new BLL.Socio();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAltaSocio_Click(object sender, EventArgs e)
        {
            int fa = 0;
            BE.Socio socio = new BE.Socio();

            socio.IDSocio = int.Parse(txtID.Text);
            socio.Nombre = txtNombre.Text;
            socio.Apellido = txtApellido.Text;
            socio.Genero = txtGenero.Text;
            socio.Edad = int.Parse(txtEdad.Text);
            socio.DNI = txtDNI.Text;
            socio.Celular = txtCelular.Text;
            socio.FechaAlta = DateTime.Parse(txtFechaAlta.Text); 
            socio.Estado = cmbEstado.Text; 
            try
            {
                socio.Mail = new MailAddress(txtMail.Text);
            }
            catch (FormatException)
            {

                MessageBox.Show("El mail ingresado no es valido");
                return;
            }
            

            fa = gestorSocio.AltaSocio(socio);
            if (fa == 1)
            {
                MessageBox.Show("Agregado correctamente");
            }
            else
            {
                MessageBox.Show("Ocurrio un error");
            }
        }

        private void btnBajaSocio_Click(object sender, EventArgs e)
        {
            int fa = 0;
            BE.Socio socio = new BE.Socio();
            socio.IDSocio = int.Parse(txtID.Text);
            fa = gestorSocio.BajaSocio(socio);
            if (fa == 1)
            {
                MessageBox.Show("Se ha dado de baja al socio");
            } else
            {
                MessageBox.Show("Ocurrio un error");
            }
        }
    }
}
