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
    public partial class GUI_Login : Form
    {
        public GUI_Login()
        {
            InitializeComponent();
        }
        BLL.Usuario gestorUsuario = new BLL.Usuario();
        int intentos = 0;
        const int intentosMaximos = 3;

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!gestorUsuario.Login(txtUsuario.Text, txtClave.Text))
                {
                    intentos++;
                    if (intentos >= intentosMaximos)
                    {
                        MessageBox.Show("Superó la cantidad de intentos permitidos. El sistema se cerrará.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.DialogResult = DialogResult.Cancel;
                        this.Close();
                        return;
                    }
                    throw new Exception($"Usuario o contraseña incorrectos. Le quedan {intentosMaximos - intentos} intentos.");
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtClave.Clear();
                txtClave.Focus();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
