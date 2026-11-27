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
    public partial class GUI_Suscripcion : Form
    {
        public GUI_Suscripcion()
        {
            InitializeComponent();
        }
        BLL.Suscripcion gestorSuscripcion = new BLL.Suscripcion();
        BLL.Socio gestorSocio = new BLL.Socio();
        BLL.Plan gestorPlan = new BLL.Plan();
        BE.Socio socio;
        BE.Suscripcion seleccionada;
        List<BE.Suscripcion> suscripciones = new List<BE.Suscripcion>();
        List<BE.Plan> planes = new List<BE.Plan>();

        private void GUI_Suscripcion_Load(object sender, EventArgs e)
        {
            planes = gestorPlan.ListarPlan();
            cmbPlan.DataSource = planes;
            cmbPlan.DisplayMember = "Nombre";
            cmbPlan.SelectedIndex = -1;
            cmbModalidadPago.Items.AddRange(BLL.Suscripcion.Modalidades);
            Limpiar();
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
                dgvSuscripcion.DataSource = null;
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string NombrePlan(int idPlan)
        {
            BE.Plan plan = planes.Find(p => p.IdPlan == idPlan);
            return plan == null ? idPlan.ToString() : plan.Nombre;
        }

        private void ActualizarGrilla()
        {
            dgvSuscripcion.DataSource = null;
            if (socio == null)
            {
                return;
            }
            suscripciones = gestorSuscripcion.ListarSuscripcion(socio.IdSocio);
            dgvSuscripcion.DataSource = suscripciones.Select(s => new
            {
                s.IdSuscripcion,
                Plan = NombrePlan(s.IdPlan),
                Modalidad = s.ModalidadPago,
                Inicio = s.FechaInicio.ToShortDateString(),
                Vencimiento = s.FechaVencimiento.ToShortDateString(),
                Estado = s.Estado ? "Activa" : "Inactiva"
            }).ToList();
        }

        private void Limpiar()
        {
            seleccionada = null;
            cmbPlan.SelectedIndex = -1;
            cmbModalidadPago.SelectedIndex = -1;
            dtpFechaInicio.Value = DateTime.Today;
            chkEstado.Checked = true;
            dgvSuscripcion.ClearSelection();
            RecalcularVencimientoYMonto();
        }

        private void dgvSuscripcion_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSuscripcion.CurrentRow == null)
            {
                return;
            }
            int id = Convert.ToInt32(dgvSuscripcion.CurrentRow.Cells["IdSuscripcion"].Value);
            seleccionada = suscripciones.Find(s => s.IdSuscripcion == id);
            if (seleccionada != null)
            {
                cmbPlan.SelectedItem = planes.Find(p => p.IdPlan == seleccionada.IdPlan);
                cmbModalidadPago.SelectedItem = seleccionada.ModalidadPago;
                dtpFechaInicio.Value = seleccionada.FechaInicio;
                dtpFechaVencimiento.Value = seleccionada.FechaVencimiento;
                chkEstado.Checked = seleccionada.Estado;
                RecalcularMonto();
            }
        }

        private void RecalcularVencimientoYMonto()
        {
            dtpFechaVencimiento.Value = gestorSuscripcion.CalcularFechaVencimiento(dtpFechaInicio.Value, cmbModalidadPago.Text);
            RecalcularMonto();
        }

        private void RecalcularMonto()
        {
            lblMonto.Text = "Monto por pago: -";
            if (cmbPlan.SelectedItem is BE.Plan plan && cmbModalidadPago.SelectedIndex >= 0)
            {
                BE.Suscripcion simulada = new BE.Suscripcion();
                simulada.IdPlan = plan.IdPlan;
                simulada.ModalidadPago = cmbModalidadPago.Text;
                lblMonto.Text = $"Monto por pago: {gestorSuscripcion.CalcularMonto(simulada):C}";
            }
        }

        private void cmbModalidadPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            RecalcularVencimientoYMonto();
        }

        private void dtpFechaInicio_ValueChanged(object sender, EventArgs e)
        {
            RecalcularVencimientoYMonto();
        }

        private void cmbPlan_SelectedIndexChanged(object sender, EventArgs e)
        {
            RecalcularMonto();
        }

        private void CargarDatos(BE.Suscripcion suscripcion)
        {
            if (socio == null)
            {
                throw new Exception("Primero debe buscar un socio por DNI");
            }
            if (!(cmbPlan.SelectedItem is BE.Plan plan))
            {
                throw new Exception("Debe seleccionar un plan");
            }
            suscripcion.IdSocio = socio.IdSocio;
            suscripcion.IdPlan = plan.IdPlan;
            suscripcion.ModalidadPago = cmbModalidadPago.Text;
            suscripcion.FechaInicio = dtpFechaInicio.Value.Date;
            suscripcion.FechaVencimiento = dtpFechaVencimiento.Value.Date;
            suscripcion.Estado = chkEstado.Checked;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                if (socio != null && !socio.Estado)
                {
                    throw new Exception("El socio está dado de baja");
                }
                BE.Suscripcion nueva = new BE.Suscripcion();
                CargarDatos(nueva);
                fa = gestorSuscripcion.AltaSuscripcion(nueva);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al agregar la suscripción");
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
                    throw new Exception("Debe seleccionar una suscripción de la lista");
                }
                CargarDatos(seleccionada);
                fa = gestorSuscripcion.ModificarSuscripcion(seleccionada);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al modificar la suscripción");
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
                    throw new Exception("Debe seleccionar una suscripción de la lista");
                }
                if (MessageBox.Show("¿Desea eliminar la suscripción seleccionada?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                fa = gestorSuscripcion.BajaSuscripcion(seleccionada);
                if (fa == 0)
                {
                    throw new Exception("No se pudo eliminar la suscripción. Si tiene facturas registradas, márquela como inactiva.");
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
