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
    public partial class GUI_SocioModificar : Form
    {
        public GUI_SocioModificar()
        {
            InitializeComponent();
        }
        BLL.Socio GestorSocio = new BLL.Socio();
        BE.Socio datos;
        string dnitraer;
        private void btnTraer_Click(object sender, EventArgs e)
        {
            if (GestorSocio.ExisteDNI(txtDniTraer.Text))
            {
                TraerDatos();
                txtNombre.Text = datos.Nombre;
                txtApellido.Text = datos.Apellido;
                cmbGenero.Text = datos.Genero;
                numEdad.Value = (decimal)datos.Edad;
                mtxtDni.Text = datos.DNI;
                mtxtCelular.Text = datos.Celular;
                txtMail.Text = datos.Mail.ToString();
                return;
            }
            MessageBox.Show("No existe ese DNI en la base de datos", "Error del sistema.", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
        }

        public void TraerDatos()
        {
            dnitraer = txtDniTraer.Text;
            datos = GestorSocio.BuscarSocio(dnitraer);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int fa = 0;
            if(mtxtDni.Text != dnitraer)
            {
                if (GestorSocio.ExisteDNI(mtxtDni.Text))
                {
                    MessageBox.Show("El DNI ingresado ya existe en la base de datos", "Error del sistema.", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                    return;
                }
            }
            datos.Nombre = txtNombre.Text;
            datos.Apellido = txtApellido.Text;
            datos.Genero = cmbGenero.Text;
            datos.Edad = (int)numEdad.Value;
            datos.DNI = mtxtDni.Text;
            datos.Celular = mtxtCelular.Text;
            try
            {
                datos.Mail = new MailAddress(txtMail.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("El mail ingresado no es valido.", "Error del sistema", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Error);
            }
            fa = GestorSocio.ModificarSocio(datos);
            if (fa == 0) { MessageBox.Show("Hubo un error al modificar el socio", "Error del sistema.", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            MessageBox.Show("La operación se completó exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
