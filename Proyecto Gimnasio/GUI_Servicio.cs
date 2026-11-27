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
    public partial class GUI_Servicio : Form
    {
        public GUI_Servicio()
        {
            InitializeComponent();
        }
        BLL.Servicios gestorServicio = new BLL.Servicios();
        BE.Servicio seleccionado;

        private void GUI_Servicio_Load(object sender, EventArgs e)
        {
            ActualizarGrilla();
        }

        private void ActualizarGrilla()
        {
            dgvServicio.DataSource = null;
            dgvServicio.DataSource = gestorServicio.ListarServicio();
        }

        private void Limpiar()
        {
            seleccionado = null;
            txtNombre.Clear();
            dgvServicio.ClearSelection();
        }

        private void dgvServicio_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvServicio.CurrentRow != null && dgvServicio.CurrentRow.DataBoundItem is BE.Servicio servicio)
            {
                seleccionado = servicio;
                txtNombre.Text = servicio.Nombre;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                BE.Servicio nuevo = new BE.Servicio();
                nuevo.Nombre = txtNombre.Text.Trim();
                fa = gestorServicio.AltaServicio(nuevo);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al agregar el servicio");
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
                    throw new Exception("Debe seleccionar un servicio de la lista");
                }
                seleccionado.Nombre = txtNombre.Text.Trim();
                fa = gestorServicio.ModificarServicio(seleccionado);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al modificar el servicio");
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

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                if (seleccionado == null)
                {
                    throw new Exception("Debe seleccionar un servicio de la lista");
                }
                if (MessageBox.Show($"¿Desea eliminar el servicio {seleccionado.Nombre}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                fa = gestorServicio.BajaServicio(seleccionado.IdServicio);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al eliminar el servicio");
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
