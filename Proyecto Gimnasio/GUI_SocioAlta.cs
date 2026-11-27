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
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                BE.Socio nuevo = new BE.Socio();
                nuevo.Nombre = txtNombre.Text;
                nuevo.Apellido = txtApellido.Text;
                nuevo.Genero = cmbGenero.Text;
                nuevo.Edad = (int)numEdad.Value;
                nuevo.DNI = mtxtDni.Text;
                nuevo.Celular = mtxtCelular.Text;
                nuevo.FechaAlta = DateTime.Today;
                nuevo.Estado = true;
                nuevo.Mail = new MailAddress(txtMail.Text);
                fa = gestorSocio.AltaSocio(nuevo);
                if (fa == 0) 
                { 
                    throw new Exception("Hubo un error al agregar el socio"); 
                }
                MessageBox.Show("La operación se completó exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error del sistema", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Error);
                return;
            }
            
            this.Close();
        }
    }
}
