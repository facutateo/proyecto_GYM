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
    public partial class GUI_Permiso : Form
    {
        public GUI_Permiso()
        {
            InitializeComponent();
        }
        BLL.Permiso gestorPermiso = new BLL.Permiso();
        List<BE.Permiso> permisos = new List<BE.Permiso>();

        private void GUI_Permiso_Load(object sender, EventArgs e)
        {
            Actualizar();
        }

        private void Actualizar()
        {
            permisos = gestorPermiso.ListarPermiso();

            // Arbol: cada familia como raíz, con todo su contenido (Composite)
            tvPermisos.BeginUpdate();
            tvPermisos.Nodes.Clear();
            foreach (BE.Permiso familia in permisos.Where(p => p.EsFamilia).OrderBy(p => p.Nombre))
            {
                tvPermisos.Nodes.Add(CrearNodo(familia));
            }
            tvPermisos.ExpandAll();
            tvPermisos.EndUpdate();

            cmbFamilia.DataSource = null;
            cmbFamilia.DataSource = permisos.Where(p => p.EsFamilia).OrderBy(p => p.Nombre).ToList();
            cmbFamilia.DisplayMember = "Nombre";

            cmbPermiso.DataSource = null;
            cmbPermiso.DataSource = permisos.OrderByDescending(p => p.EsFamilia).ThenBy(p => p.Nombre)
                .Select(p => new ItemPermiso(p)).ToList();
            cmbPermiso.DisplayMember = "Texto";
        }

        private TreeNode CrearNodo(BE.Permiso permiso)
        {
            TreeNode nodo = new TreeNode(permiso.EsFamilia ? $"{permiso.Nombre} (familia)" : permiso.Nombre);
            nodo.Tag = permiso;
            foreach (BE.Permiso hijo in permiso.Hijos)
            {
                nodo.Nodes.Add(CrearNodo(hijo));
            }
            return nodo;
        }

        private void tvPermisos_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Parent == null && e.Node.Tag is BE.Permiso familia)
            {
                cmbFamilia.SelectedItem = ((List<BE.Permiso>)cmbFamilia.DataSource).Find(p => p.IdPermiso == familia.IdPermiso);
            }
        }

        private void btnAgregarFamilia_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                fa = gestorPermiso.AltaFamilia(txtNombreFamilia.Text);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al agregar la familia");
                }
                MessageBox.Show("La operación se completó exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNombreFamilia.Clear();
                Actualizar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminarFamilia_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                if (!(cmbFamilia.SelectedItem is BE.Permiso familia))
                {
                    throw new Exception("Debe seleccionar una familia");
                }
                if (MessageBox.Show($"¿Desea eliminar la familia {familia.Nombre}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                fa = gestorPermiso.BajaFamilia(familia);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al eliminar la familia");
                }
                MessageBox.Show("La operación se completó exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Actualizar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                BE.Permiso familia = cmbFamilia.SelectedItem as BE.Permiso;
                ItemPermiso item = cmbPermiso.SelectedItem as ItemPermiso;
                fa = gestorPermiso.AsignarPermiso(familia, item?.Permiso);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al asignar el permiso");
                }
                Actualizar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Quita el permiso seleccionado en el árbol de la familia que lo contiene directamente
        private void btnQuitar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            try
            {
                TreeNode nodo = tvPermisos.SelectedNode;
                if (nodo == null || nodo.Parent == null)
                {
                    throw new Exception("Seleccione en el árbol el permiso que quiere quitar de su familia");
                }
                BE.Permiso familia = (BE.Permiso)nodo.Parent.Tag;
                BE.Permiso permiso = (BE.Permiso)nodo.Tag;
                if (MessageBox.Show($"¿Desea quitar {permiso.Nombre} de la familia {familia.Nombre}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                fa = gestorPermiso.QuitarPermiso(familia, permiso);
                if (fa == 0)
                {
                    throw new Exception("Hubo un error al quitar el permiso");
                }
                Actualizar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Para mostrar en el combo si cada permiso es familia o patente
        private class ItemPermiso
        {
            public ItemPermiso(BE.Permiso permiso)
            {
                Permiso = permiso;
            }
            public BE.Permiso Permiso { get; }
            public string Texto
            {
                get { return Permiso.EsFamilia ? $"{Permiso.Nombre} (familia)" : $"{Permiso.Nombre} (patente)"; }
            }
        }
    }
}
