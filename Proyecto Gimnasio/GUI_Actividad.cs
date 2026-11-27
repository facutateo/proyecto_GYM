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
    public partial class GUI_Actividad : Form
    {
        public GUI_Actividad()
        {
            InitializeComponent();
        }
        BLL.Actividad gestorActividad = new BLL.Actividad();
        BLL.HorarioActividad gestorHorarioActividad = new BLL.HorarioActividad();
        BE.Actividad seleccionada;

        private void GUI_Actividad_Load(object sender, EventArgs e)
        {
            ActualizarGrilla();
        }

        private void ActualizarGrilla()
        {
            dgvActividad.DataSource = null;
            dgvActividad.DataSource = gestorActividad.ListarActividad();
        }

        private void Limpiar()
        {
            seleccionada = null;
            txtNombre.Clear();
            lstHorarios.DataSource = null;
            dgvActividad.ClearSelection();
        }

        private void dgvActividad_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvActividad.CurrentRow != null && dgvActividad.CurrentRow.DataBoundItem is BE.Actividad actividad)
            {
                seleccionada = actividad;
                txtNombre.Text = actividad.Nombre;
                lstHorarios.DataSource = gestorHorarioActividad.ObtenerHorariosPorActividad(actividad.IdActividad)
                    .Select(h => $"{h.DiaSemana} {h.HoraInicio:hh\\:mm} (cupo {h.CupoMaximo})").ToList();
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                BE.Actividad nueva = new BE.Actividad();
                nueva.Nombre = txtNombre.Text.Trim();
                fa = gestorActividad.AltaActvidad(nueva);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al agregar la actividad");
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
                if (seleccionada == null)
                {
                    throw new Exception("Debe seleccionar una actividad de la lista");
                }
                seleccionada.Nombre = txtNombre.Text.Trim();
                fa = gestorActividad.ModificarActividad(seleccionada);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al modificar la actividad");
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
                if (seleccionada == null)
                {
                    throw new Exception("Debe seleccionar una actividad de la lista");
                }
                if (MessageBox.Show($"¿Desea eliminar la actividad {seleccionada.Nombre}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                fa = gestorActividad.BajaActividad(seleccionada);
                if (fa == 0)
                {
                    throw new Exception("No se pudo eliminar la actividad. Verifique que no tenga inscripciones registradas.");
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
