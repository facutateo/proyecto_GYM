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
    public partial class GUI_Beneficio : Form
    {
        public GUI_Beneficio()
        {
            InitializeComponent();
        }
        BLL.Beneficio gestorBeneficio = new BLL.Beneficio();
        BE.Beneficio seleccionado;

        private void GUI_Beneficio_Load(object sender, EventArgs e)
        {
            ActualizarGrilla();
        }

        private void ActualizarGrilla()
        {
            dgvBeneficio.DataSource = null;
            dgvBeneficio.DataSource = gestorBeneficio.ListarBeneficio();
        }

        private void Limpiar()
        {
            seleccionado = null;
            txtDescripcion.Clear();
            txtComercio.Clear();
            numDescuento.Value = 0;
            dgvBeneficio.ClearSelection();
        }

        private void dgvBeneficio_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBeneficio.CurrentRow != null && dgvBeneficio.CurrentRow.DataBoundItem is BE.Beneficio beneficio)
            {
                seleccionado = beneficio;
                txtDescripcion.Text = beneficio.Descripcion;
                txtComercio.Text = beneficio.Comercio;
                numDescuento.Value = beneficio.Descuento;
            }
        }

        private void CargarDatos(BE.Beneficio beneficio)
        {
            beneficio.Descripcion = txtDescripcion.Text.Trim();
            beneficio.Comercio = txtComercio.Text.Trim();
            beneficio.Descuento = numDescuento.Value;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                BE.Beneficio nuevo = new BE.Beneficio();
                CargarDatos(nuevo);
                fa = gestorBeneficio.AltaBeneficio(nuevo);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al agregar el beneficio");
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
                    throw new Exception("Debe seleccionar un beneficio de la lista");
                }
                CargarDatos(seleccionado);
                fa = gestorBeneficio.ModificarBeneficio(seleccionado);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al modificar el beneficio");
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
                    throw new Exception("Debe seleccionar un beneficio de la lista");
                }
                if (MessageBox.Show($"¿Desea eliminar el beneficio {seleccionado.Descripcion}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                fa = gestorBeneficio.BajaBeneficio(seleccionado);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al eliminar el beneficio");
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
