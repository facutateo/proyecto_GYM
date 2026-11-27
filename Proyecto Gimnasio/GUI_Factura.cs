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
    public partial class GUI_Factura : Form
    {
        public GUI_Factura()
        {
            InitializeComponent();
        }
        BLL.Factura gestorFactura = new BLL.Factura();
        BLL.Suscripcion gestorSuscripcion = new BLL.Suscripcion();
        BLL.Socio gestorSocio = new BLL.Socio();
        BLL.Plan gestorPlan = new BLL.Plan();
        BE.Socio socio;
        BE.Suscripcion suscripcionSeleccionada;
        BE.Factura facturaSeleccionada;
        List<BE.Suscripcion> suscripciones = new List<BE.Suscripcion>();
        List<BE.Plan> planes = new List<BE.Plan>();

        private void GUI_Factura_Load(object sender, EventArgs e)
        {
            planes = gestorPlan.ListarPlan();
            dtpFechaPago.Value = DateTime.Today;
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
                lblSocio.Text = $"Socio: {socio.Nombre} {socio.Apellido}";
                suscripcionSeleccionada = null;
                ActualizarSuscripciones();
                ActualizarFacturas();
                Limpiar();
            }
            catch (Exception ex)
            {
                socio = null;
                lblSocio.Text = "Socio: -";
                dgvSuscripcion.DataSource = null;
                dgvFactura.DataSource = null;
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string NombrePlan(int idPlan)
        {
            BE.Plan plan = planes.Find(p => p.IdPlan == idPlan);
            return plan == null ? idPlan.ToString() : plan.Nombre;
        }

        private void ActualizarSuscripciones()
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
                Vencimiento = s.FechaVencimiento.ToShortDateString(),
                Estado = s.Estado ? "Activa" : "Inactiva"
            }).ToList();
        }

        private void ActualizarFacturas()
        {
            dgvFactura.DataSource = null;
            lblTotalPagado.Text = "Total pagado: -";
            if (suscripcionSeleccionada == null)
            {
                return;
            }
            List<BE.Factura> facturas = gestorFactura.ListarFactura(suscripcionSeleccionada.IdSuscripcion);
            dgvFactura.DataSource = facturas;
            lblTotalPagado.Text = $"Total pagado: {facturas.Sum(f => f.Monto):C}";
        }

        private void Limpiar()
        {
            facturaSeleccionada = null;
            dtpFechaPago.Value = DateTime.Today;
            numMonto.Value = 0;
            if (suscripcionSeleccionada != null)
            {
                numMonto.Value = gestorSuscripcion.CalcularMonto(suscripcionSeleccionada);
            }
            dgvFactura.ClearSelection();
        }

        private void dgvSuscripcion_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSuscripcion.CurrentRow == null)
            {
                return;
            }
            int id = Convert.ToInt32(dgvSuscripcion.CurrentRow.Cells["IdSuscripcion"].Value);
            suscripcionSeleccionada = suscripciones.Find(s => s.IdSuscripcion == id);
            ActualizarFacturas();
            Limpiar();
        }

        private void dgvFactura_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFactura.CurrentRow != null && dgvFactura.CurrentRow.DataBoundItem is BE.Factura factura)
            {
                facturaSeleccionada = factura;
                dtpFechaPago.Value = factura.FechaPago;
                numMonto.Value = factura.Monto;
            }
        }

        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                if (suscripcionSeleccionada == null)
                {
                    throw new Exception("Debe seleccionar una suscripción");
                }
                BE.Factura nueva = new BE.Factura();
                nueva.IdSuscripcion = suscripcionSeleccionada.IdSuscripcion;
                nueva.FechaPago = dtpFechaPago.Value.Date;
                nueva.Monto = numMonto.Value;
                fa = gestorFactura.AltaFactura(nueva);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al registrar el pago");
                }
                MessageBox.Show("La operación se completó exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActualizarFacturas();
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
                if (facturaSeleccionada == null)
                {
                    throw new Exception("Debe seleccionar una factura de la lista");
                }
                facturaSeleccionada.FechaPago = dtpFechaPago.Value.Date;
                facturaSeleccionada.Monto = numMonto.Value;
                fa = gestorFactura.ModificarFactura(facturaSeleccionada);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al modificar la factura");
                }
                MessageBox.Show("La operación se completó exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActualizarFacturas();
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
                if (facturaSeleccionada == null)
                {
                    throw new Exception("Debe seleccionar una factura de la lista");
                }
                if (MessageBox.Show("¿Desea eliminar la factura seleccionada?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                fa = gestorFactura.BajaFactura(facturaSeleccionada);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al eliminar la factura");
                }
                MessageBox.Show("La operación se completó exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActualizarFacturas();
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
