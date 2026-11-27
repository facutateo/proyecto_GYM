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
    public partial class GUI_Inscripcion : Form
    {
        public GUI_Inscripcion()
        {
            InitializeComponent();
        }
        BLL.Inscripcion gestorInscripcion = new BLL.Inscripcion();
        BLL.HorarioActividad gestorHorarioActividad = new BLL.HorarioActividad();
        BLL.Socio gestorSocio = new BLL.Socio();
        BE.Socio socio;
        BE.Inscripcion seleccionada;
        List<BE.Inscripcion> inscripciones = new List<BE.Inscripcion>();
        List<BE.Cronograma> cronograma = new List<BE.Cronograma>();

        private void GUI_Inscripcion_Load(object sender, EventArgs e)
        {
            cronograma = gestorHorarioActividad.ListarCronograma();
            cmbClase.DataSource = cronograma;
            cmbClase.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!gestorSocio.ExisteDNI(txtDni.Text.Trim()))
                {
                    throw new Exception("No existe ese DNI en la base de datos");
                }
                socio = gestorSocio.BuscarSocio(txtDni.Text.Trim());
                lblSocio.Text = $"Socio: {socio.Nombre} {socio.Apellido}" + (socio.Estado ? "" : " (dado de baja)");
                ActualizarGrilla();
                Limpiar();
            }
            catch (Exception ex)
            {
                socio = null;
                lblSocio.Text = "Socio: -";
                dgvInscripcion.DataSource = null;
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private BE.Cronograma BuscarClase(BE.Inscripcion inscripcion)
        {
            return cronograma.Find(c => c.IdActividad == inscripcion.IdActividad && c.IdHorario == inscripcion.IdHorario);
        }

        private void ActualizarGrilla()
        {
            dgvInscripcion.DataSource = null;
            if (socio == null)
            {
                return;
            }
            inscripciones = gestorInscripcion.ListarInscripcionPorSocio(socio.IdSocio);
            dgvInscripcion.DataSource = inscripciones.OrderByDescending(i => i.Fecha).Select(i => new
            {
                i.IdInscripcion,
                Actividad = BuscarClase(i)?.Actividad ?? i.IdActividad.ToString(),
                Dia = BuscarClase(i)?.DiaSemana ?? "",
                Hora = BuscarClase(i) == null ? "" : BuscarClase(i).HoraInicio.ToString(@"hh\:mm"),
                Fecha = i.Fecha.ToShortDateString()
            }).ToList();
        }

        private void Limpiar()
        {
            seleccionada = null;
            cmbClase.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
            dgvInscripcion.ClearSelection();
            ActualizarCupo();
        }

        private void ActualizarCupo()
        {
            lblCupo.Text = "Cupo disponible: -";
            if (cmbClase.SelectedItem is BE.Cronograma clase)
            {
                lblCupo.Text = $"Cupo disponible: {gestorInscripcion.CupoDisponible(clase, dtpFecha.Value)} de {clase.CupoMaximo}";
            }
        }

        private void cmbClase_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarCupo();
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            ActualizarCupo();
        }

        private void dgvInscripcion_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvInscripcion.CurrentRow == null)
            {
                return;
            }
            int id = Convert.ToInt32(dgvInscripcion.CurrentRow.Cells["IdInscripcion"].Value);
            seleccionada = inscripciones.Find(i => i.IdInscripcion == id);
            if (seleccionada != null)
            {
                cmbClase.SelectedItem = BuscarClase(seleccionada);
                dtpFecha.Value = seleccionada.Fecha;
            }
        }

        private void CargarDatos(BE.Inscripcion inscripcion)
        {
            if (socio == null)
            {
                throw new Exception("Primero debe buscar un socio por DNI");
            }
            if (!(cmbClase.SelectedItem is BE.Cronograma clase))
            {
                throw new Exception("Debe seleccionar una clase");
            }
            inscripcion.IdSocio = socio.IdSocio;
            inscripcion.IdActividad = clase.IdActividad;
            inscripcion.IdHorario = clase.IdHorario;
            inscripcion.Fecha = dtpFecha.Value.Date;
        }

        private void btnInscribir_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                BE.Inscripcion nueva = new BE.Inscripcion();
                CargarDatos(nueva);
                fa = gestorInscripcion.AltaInscripcion(nueva);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al registrar la inscripción");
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
                    throw new Exception("Debe seleccionar una inscripción de la lista");
                }
                BE.Inscripcion modificada = new BE.Inscripcion();
                modificada.IdInscripcion = seleccionada.IdInscripcion;
                CargarDatos(modificada);
                fa = gestorInscripcion.ModificarInscripcion(modificada);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al modificar la inscripción");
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
                    throw new Exception("Debe seleccionar una inscripción de la lista");
                }
                if (MessageBox.Show("¿Desea cancelar la inscripción seleccionada?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                fa = gestorInscripcion.BajaInscripcion(seleccionada);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al cancelar la inscripción");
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
