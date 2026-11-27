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
            try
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
                throw new Exception("No existe ese DNI en la base de datos");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}","Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
            }
            
            
        }

        public void TraerDatos()
        {
            dnitraer = txtDniTraer.Text;
            datos = GestorSocio.BuscarSocio(dnitraer);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                if (mtxtDni.Text != dnitraer)
                {
                    if (GestorSocio.ExisteDNI(mtxtDni.Text))
                    {
                        throw new Exception("El dni ingresado ya existe en la base de datos");
                    }
                }
                datos.Nombre = txtNombre.Text;
                datos.Apellido = txtApellido.Text;
                datos.Genero = cmbGenero.Text;
                datos.Edad = (int)numEdad.Value;
                datos.DNI = mtxtDni.Text;
                datos.Celular = mtxtCelular.Text;
                datos.Mail = new MailAddress(txtMail.Text);
                fa = GestorSocio.ModificarSocio(datos);
                if (fa == 0) 
                {
                    throw new Exception("Hubo un error en el sistema");
                }
                MessageBox.Show("La operación se completó exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           
            this.Close();
        }
    }
}
