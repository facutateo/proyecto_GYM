using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Permiso
    {
        MP_Permiso mp = new MP_Permiso();
        MP_Usuario mpUsuario = new MP_Usuario();

        public List<BE.Permiso> ListarPermiso()
        {
            return mp.ListarPermisos();
        }

        public List<BE.Permiso> ListarFamilia()
        {
            return mp.ListarPermisos().Where(p => p.EsFamilia).ToList();
        }

        public List<BE.Permiso> ListarPatente()
        {
            return mp.ListarPermisos().Where(p => !p.EsFamilia).ToList();
        }

        // Solo se crean familias (roles): las patentes son fijas porque el código las usa
        public int AltaFamilia(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new Exception("Debe ingresar un nombre para la familia");
            }
            if (mp.ListarPermisos().Any(p => p.Nombre.Equals(nombre.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Ya existe un permiso con ese nombre");
            }
            BE.Familia familia = new BE.Familia();
            familia.Nombre = nombre.Trim();
            return mp.AltaPermiso(familia);
        }

        public int BajaFamilia(BE.Permiso familia)
        {
            if (!familia.EsFamilia)
            {
                throw new Exception("Las patentes son propias del sistema y no se pueden eliminar");
            }
            if (mpUsuario.ListarUsuarios().Any(u => u.Rol != null && u.Rol.IdPermiso == familia.IdPermiso))
            {
                throw new Exception("La familia está asignada como rol de uno o más usuarios");
            }
            return mp.BajaPermiso(familia);
        }

        public int AsignarPermiso(BE.Permiso familia, BE.Permiso permiso)
        {
            if (familia == null || !familia.EsFamilia)
            {
                throw new Exception("Solo se pueden agregar permisos a una familia");
            }
            if (permiso == null)
            {
                throw new Exception("Debe seleccionar un permiso");
            }
            // Evita ciclos: la familia no puede contenerse a sí misma en ningún nivel
            if (permiso.Contiene(familia))
            {
                throw new Exception("No se puede asignar: se generaría un ciclo entre familias");
            }
            if (familia.Contiene(permiso))
            {
                throw new Exception("La familia ya incluye ese permiso");
            }
            return mp.AsignarPermisoAFamilia((BE.Familia)familia, permiso);
        }

        public int QuitarPermiso(BE.Permiso familia, BE.Permiso permiso)
        {
            if (familia == null || !familia.EsFamilia)
            {
                throw new Exception("Solo se pueden quitar permisos de una familia");
            }
            BE.Permiso rolActual = Sesion.Instancia.Usuario?.Rol;
            if (rolActual != null && permiso.TienePermiso(BE.Patentes.GestionUsuarios) && rolActual.Contiene(familia))
            {
                throw new Exception("No puede quitarle a su propio rol el permiso de gestión de usuarios");
            }
            return mp.QuitarPermisoDeFamilia((BE.Familia)familia, permiso);
        }
    }
}
