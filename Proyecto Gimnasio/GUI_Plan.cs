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
    public partial class GUI_Plan : Form
    {
        public GUI_Plan()
        {
            InitializeComponent();
        }
        BLL.Plan gestorPlan = new BLL.Plan();
        BLL.Servicios gestorServicio = new BLL.Servicios();
        BLL.Beneficio gestorBeneficio = new BLL.Beneficio();
        BLL.PlanServicio gestorPlanServicio = new BLL.PlanServicio();
        BLL.PlanBeneficio gestorPlanBeneficio = new BLL.PlanBeneficio();
        BE.Plan seleccionado;

        private void GUI_Plan_Load(object sender, EventArgs e)
        {
            cmbServicio.DataSource = gestorServicio.ListarServicio();
            cmbServicio.DisplayMember = "Nombre";
            cmbServicio.SelectedIndex = -1;
            cmbBeneficio.DataSource = gestorBeneficio.ListarBeneficio();
            cmbBeneficio.DisplayMember = "Descripcion";
            cmbBeneficio.SelectedIndex = -1;
            ActualizarGrilla();
        }

        private void ActualizarGrilla()
        {
            dgvPlan.DataSource = null;
            dgvPlan.DataSource = gestorPlan.ListarPlan();
        }

        private void ActualizarServiciosYBeneficios()
        {
            lstServicios.DataSource = null;
            lstBeneficios.DataSource = null;
            if (seleccionado != null)
            {
                lstServicios.DataSource = gestorPlanServicio.ListarServicioPlan(seleccionado.IdPlan);
                lstServicios.DisplayMember = "Nombre";
                lstBeneficios.DataSource = gestorPlanBeneficio.ObtenerBeneficiosPorPlan(seleccionado.IdPlan);
                lstBeneficios.DisplayMember = "Descripcion";
            }
        }

        private void Limpiar()
        {
            seleccionado = null;
            txtNombre.Clear();
            numPrecioBase.Value = 0;
            lstServicios.DataSource = null;
            lstBeneficios.DataSource = null;
            dgvPlan.ClearSelection();
        }

        private void dgvPlan_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPlan.CurrentRow != null && dgvPlan.CurrentRow.DataBoundItem is BE.Plan plan)
            {
                seleccionado = plan;
                txtNombre.Text = plan.Nombre;
                numPrecioBase.Value = plan.PrecioBase;
                ActualizarServiciosYBeneficios();
            }
        }

        private void CargarDatos(BE.Plan plan)
        {
            plan.Nombre = txtNombre.Text.Trim();
            plan.PrecioBase = numPrecioBase.Value;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                BE.Plan nuevo = new BE.Plan();
                CargarDatos(nuevo);
                fa = gestorPlan.AltaPlan(nuevo);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al agregar el plan");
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
                    throw new Exception("Debe seleccionar un plan de la lista");
                }
                CargarDatos(seleccionado);
                fa = gestorPlan.ModificarPlan(seleccionado);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al modificar el plan");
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
                    throw new Exception("Debe seleccionar un plan de la lista");
                }
                if (MessageBox.Show($"¿Desea eliminar el plan {seleccionado.Nombre}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                fa = gestorPlan.BajaPlan(seleccionado);
                if (fa == 0)
                {
                    throw new Exception("No se pudo eliminar el plan. Verifique que no tenga suscripciones asociadas.");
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

        private void btnAsignarServicio_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                if (seleccionado == null)
                {
                    throw new Exception("Debe seleccionar un plan de la lista");
                }
                if (!(cmbServicio.SelectedItem is BE.Servicio servicio))
                {
                    throw new Exception("Debe seleccionar un servicio");
                }
                BE.PlanServicio planServicio = new BE.PlanServicio();
                planServicio.IdPlan = seleccionado.IdPlan;
                planServicio.IdServicio = servicio.IdServicio;
                fa = gestorPlanServicio.AsignarServicioAPlan(planServicio);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al asignar el servicio");
                }
                ActualizarServiciosYBeneficios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuitarServicio_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                if (seleccionado == null || !(lstServicios.SelectedItem is BE.Servicio servicio))
                {
                    throw new Exception("Debe seleccionar un servicio del plan");
                }
                BE.PlanServicio planServicio = new BE.PlanServicio();
                planServicio.IdPlan = seleccionado.IdPlan;
                planServicio.IdServicio = servicio.IdServicio;
                fa = gestorPlanServicio.QuitarServicioPlan(planServicio);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al quitar el servicio");
                }
                ActualizarServiciosYBeneficios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAsignarBeneficio_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                if (seleccionado == null)
                {
                    throw new Exception("Debe seleccionar un plan de la lista");
                }
                if (!(cmbBeneficio.SelectedItem is BE.Beneficio beneficio))
                {
                    throw new Exception("Debe seleccionar un beneficio");
                }
                BE.PlanBeneficio planBeneficio = new BE.PlanBeneficio();
                planBeneficio.IdPlan = seleccionado.IdPlan;
                planBeneficio.IdBeneficio = beneficio.IdBeneficio;
                fa = gestorPlanBeneficio.AsignarBeneficioAPlan(planBeneficio);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al asignar el beneficio");
                }
                ActualizarServiciosYBeneficios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuitarBeneficio_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                if (seleccionado == null || !(lstBeneficios.SelectedItem is BE.Beneficio beneficio))
                {
                    throw new Exception("Debe seleccionar un beneficio del plan");
                }
                BE.PlanBeneficio planBeneficio = new BE.PlanBeneficio();
                planBeneficio.IdPlan = seleccionado.IdPlan;
                planBeneficio.IdBeneficio = beneficio.IdBeneficio;
                fa = gestorPlanBeneficio.QuitarBeneficioDePlan(planBeneficio);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al quitar el beneficio");
                }
                ActualizarServiciosYBeneficios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
