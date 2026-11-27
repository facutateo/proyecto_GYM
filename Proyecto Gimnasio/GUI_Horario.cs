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
    public partial class GUI_Horario : Form
    {
        public GUI_Horario()
        {
            InitializeComponent();
        }
        BLL.Horario gestorHorario = new BLL.Horario();
        BLL.Actividad gestorActividad = new BLL.Actividad();
        BLL.HorarioActividad gestorHorarioActividad = new BLL.HorarioActividad();
        BE.Horario seleccionado;

        private void GUI_Horario_Load(object sender, EventArgs e)
        {
            cmbDiaSemana.Items.AddRange(BLL.Horario.DiasSemana);
            cmbActividad.DataSource = gestorActividad.ListarActividad();
            cmbActividad.DisplayMember = "Nombre";
            cmbActividad.SelectedIndex = -1;
            ActualizarGrilla();
        }

        private void ActualizarGrilla()
        {
            dgvHorario.DataSource = null;
            dgvHorario.DataSource = gestorHorario.ListarHorario();
        }

        private void ActualizarActividades()
        {
            lstActividades.DataSource = null;
            if (seleccionado != null)
            {
                lstActividades.DataSource = gestorHorarioActividad.ObtenerActividadesPorHorario(seleccionado.IdHorario);
                lstActividades.DisplayMember = "Nombre";
            }
        }

        private void Limpiar()
        {
            seleccionado = null;
            cmbDiaSemana.SelectedIndex = -1;
            dtpHoraInicio.Value = DateTime.Today.AddHours(8);
            numCupoMaximo.Value = 1;
            lstActividades.DataSource = null;
            dgvHorario.ClearSelection();
        }

        private void dgvHorario_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHorario.CurrentRow != null && dgvHorario.CurrentRow.DataBoundItem is BE.Horario horario)
            {
                seleccionado = horario;
                cmbDiaSemana.SelectedIndex = Array.FindIndex(BLL.Horario.DiasSemana, d => BLL.Horario.EsMismoDia(d, horario.DiaSemana));
                dtpHoraInicio.Value = DateTime.Today.Add(horario.HoraInicio);
                numCupoMaximo.Value = horario.CupoMaximo;
                ActualizarActividades();
            }
        }

        private void CargarDatos(BE.Horario horario)
        {
            horario.DiaSemana = cmbDiaSemana.Text;
            horario.HoraInicio = new TimeSpan(dtpHoraInicio.Value.Hour, dtpHoraInicio.Value.Minute, 0);
            horario.CupoMaximo = (int)numCupoMaximo.Value;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                BE.Horario nuevo = new BE.Horario();
                CargarDatos(nuevo);
                fa = gestorHorario.AltaHorario(nuevo);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al agregar el horario");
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
                    throw new Exception("Debe seleccionar un horario de la lista");
                }
                CargarDatos(seleccionado);
                fa = gestorHorario.ModificarHorario(seleccionado);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al modificar el horario");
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
                    throw new Exception("Debe seleccionar un horario de la lista");
                }
                if (MessageBox.Show("¿Desea eliminar el horario seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                fa = gestorHorario.BajaHorario(seleccionado);
                if (fa == 0)
                {
                    throw new Exception("No se pudo eliminar el horario. Verifique que no tenga inscripciones registradas.");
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

        private void btnAsignarActividad_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                if (seleccionado == null)
                {
                    throw new Exception("Debe seleccionar un horario de la lista");
                }
                if (!(cmbActividad.SelectedItem is BE.Actividad actividad))
                {
                    throw new Exception("Debe seleccionar una actividad");
                }
                BE.HorarioActividad horarioActividad = new BE.HorarioActividad();
                horarioActividad.IdHorario = seleccionado.IdHorario;
                horarioActividad.IdActividad = actividad.IdActividad;
                fa = gestorHorarioActividad.AsignarHorarioAActividad(horarioActividad);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al asignar la actividad");
                }
                ActualizarActividades();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuitarActividad_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                if (seleccionado == null || !(lstActividades.SelectedItem is BE.Actividad actividad))
                {
                    throw new Exception("Debe seleccionar una actividad del horario");
                }
                BE.HorarioActividad horarioActividad = new BE.HorarioActividad();
                horarioActividad.IdHorario = seleccionado.IdHorario;
                horarioActividad.IdActividad = actividad.IdActividad;
                fa = gestorHorarioActividad.QuitarHorarioDeActividad(horarioActividad);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al quitar la actividad");
                }
                ActualizarActividades();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
