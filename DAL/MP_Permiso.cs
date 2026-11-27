using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_Permiso
    {
        Accesos acceso = Accesos.Instancia;

        public int AltaPermiso(BE.Permiso permiso)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@nombre", permiso.Nombre);
            parametros[1] = new SqlParameter("@esFamilia", permiso.EsFamilia);
            FA = acceso.Escribir("AltaPermiso", parametros);
            return FA;
        }

        public int BajaPermiso(BE.Permiso permiso)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idPermiso", permiso.IdPermiso);
            FA = acceso.Escribir("BajaPermiso", parametros);
            return FA;
        }

        public int ModificarPermiso(BE.Permiso permiso)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@idPermiso", permiso.IdPermiso);
            parametros[1] = new SqlParameter("@nombre", permiso.Nombre);
            FA = acceso.Escribir("ModificarPermiso", parametros);
            return FA;
        }

        public int AsignarPermisoAFamilia(BE.Familia familia, BE.Permiso permiso)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@idPadre", familia.IdPermiso);
            parametros[1] = new SqlParameter("@idHijo", permiso.IdPermiso);
            FA = acceso.Escribir("AsignarPermisoAFamilia", parametros);
            return FA;
        }

        public int QuitarPermisoDeFamilia(BE.Familia familia, BE.Permiso permiso)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@idPadre", familia.IdPermiso);
            parametros[1] = new SqlParameter("@idHijo", permiso.IdPermiso);
            FA = acceso.Escribir("QuitarPermisoDeFamilia", parametros);
            return FA;
        }

        // Trae todos los permisos y arma el arbol del Composite:
        // cada familia queda con sus hijos (patentes y familias) cargados.
        public List<BE.Permiso> ListarPermisos()
        {
            Dictionary<int, BE.Permiso> permisos = new Dictionary<int, BE.Permiso>();
            DataTable dt = acceso.Leer("select idPermiso, nombre, esFamilia from Permiso", null, CommandType.Text);

            foreach (DataRow fila in dt.Rows)
            {
                BE.Permiso permiso;
                if ((bool)fila["esFamilia"])
                {
                    permiso = new BE.Familia();
                }
                else
                {
                    permiso = new BE.Patente();
                }
                permiso.IdPermiso = Convert.ToInt32(fila["idPermiso"]);
                permiso.Nombre = fila["nombre"].ToString();
                permisos.Add(permiso.IdPermiso, permiso);
            }

            DataTable dtRelaciones = acceso.Leer("select idPadre, idHijo from Permiso_Permiso", null, CommandType.Text);

            foreach (DataRow fila in dtRelaciones.Rows)
            {
                int idPadre = Convert.ToInt32(fila["idPadre"]);
                int idHijo = Convert.ToInt32(fila["idHijo"]);
                if (permisos.ContainsKey(idPadre) && permisos.ContainsKey(idHijo) && permisos[idPadre].EsFamilia)
                {
                    permisos[idPadre].Agregar(permisos[idHijo]);
                }
            }
            return permisos.Values.ToList();
        }

        public BE.Permiso BuscarPermiso(int idPermiso)
        {
            return ListarPermisos().Find(p => p.IdPermiso == idPermiso);
        }
    }
}
