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
    public partial class GUI_Usuario : Form
    {
        public GUI_Usuario()
        {
            InitializeComponent();
        }
        BLL.Usuario gestorUsuario = new BLL.Usuario();
        BLL.Permiso gestorPermiso = new BLL.Permiso();
        BE.Usuario seleccionado;
        List<BE.Usuario> usuarios = new List<BE.Usuario>();
        List<BE.Permiso> familias = new List<BE.Permiso>();

        private void GUI_Usuario_Load(object sender, EventArgs e)
        {
            familias = gestorPermiso.ListarFamilia();
            cmbRol.DataSource = familias;
            cmbRol.DisplayMember = "Nombre";
            ActualizarGrilla();
            Limpiar();
        }

        private void ActualizarGrilla()
        {
            usuarios = gestorUsuario.ListarUsuario();
            dgvUsuario.DataSource = null;
            dgvUsuario.DataSource = usuarios.Select(u => new
            {
                u.IdUsuario,
                Usuario = u.NombreUsuario,
                Rol = u.Rol == null ? "-" : u.Rol.Nombre,
                Estado = u.Estado ? "Activo" : "Inactivo"
            }).ToList();
        }

        private void Limpiar()
        {
            seleccionado = null;
            txtNombreUsuario.Clear();
            txtClave.Clear();
            cmbRol.SelectedIndex = -1;
            chkEstado.Checked = true;
            dgvUsuario.ClearSelection();
        }

        private void dgvUsuario_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsuario.CurrentRow == null)
            {
                return;
            }
            int id = Convert.ToInt32(dgvUsuario.CurrentRow.Cells["IdUsuario"].Value);
            seleccionado = usuarios.Find(u => u.IdUsuario == id);
            if (seleccionado != null)
            {
                txtNombreUsuario.Text = seleccionado.NombreUsuario;
                txtClave.Clear();
                cmbRol.SelectedItem = seleccionado.Rol == null ? null : familias.Find(f => f.IdPermiso == seleccionado.Rol.IdPermiso);
                chkEstado.Checked = seleccionado.Estado;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                BE.Usuario nuevo = new BE.Usuario();
                nuevo.NombreUsuario = txtNombreUsuario.Text.Trim();
                nuevo.Rol = cmbRol.SelectedItem as BE.Permiso;
                nuevo.Estado = chkEstado.Checked;
                fa = gestorUsuario.AltaUsuario(nuevo, txtClave.Text);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al agregar el usuario");
                }
                MessageBox.Show("La operación se completó exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActualizarGrilla();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                if (seleccionado == null)
                {
                    throw new Exception("Debe seleccionar un usuario de la lista");
                }
                BE.Usuario modificado = new BE.Usuario();
                modificado.IdUsuario = seleccionado.IdUsuario;
                modificado.NombreUsuario = txtNombreUsuario.Text.Trim();
                modificado.Rol = cmbRol.SelectedItem as BE.Permiso;
                modificado.Estado = chkEstado.Checked;
                fa = gestorUsuario.ModificarUsuario(modificado, seleccionado.NombreUsuario);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al modificar el usuario");
                }
                // La contraseña solo se cambia si se escribió una nueva
                if (!string.IsNullOrEmpty(txtClave.Text))
                {
                    fa = gestorUsuario.CambiarClave(modificado, txtClave.Text);
                    if (fa == 0)
                    {
                        throw new Exception("Se modificaron los datos pero hubo un error al cambiar la contraseña");
                    }
                }
                MessageBox.Show("La operación se completó exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActualizarGrilla();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                if (seleccionado == null)
                {
                    throw new Exception("Debe seleccionar un usuario de la lista");
                }
                if (MessageBox.Show($"¿Desea dar de baja al usuario {seleccionado.NombreUsuario}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                fa = gestorUsuario.BajaUsuario(seleccionado);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al dar de baja el usuario");
                }
                MessageBox.Show("La operación se completó exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActualizarGrilla();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}
