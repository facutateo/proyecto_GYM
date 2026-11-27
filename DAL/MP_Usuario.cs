using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_Usuario
    {
        Accesos acceso = Accesos.Instancia;
        MP_Permiso mpPermiso = new MP_Permiso();

        public int AltaUsuario(BE.Usuario usuario)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[4];
            parametros[0] = new SqlParameter("@nombreUsuario", usuario.NombreUsuario);
            parametros[1] = new SqlParameter("@clave", usuario.Clave);
            parametros[2] = new SqlParameter("@idRol", usuario.Rol.IdPermiso);
            parametros[3] = new SqlParameter("@estado", usuario.Estado);
            FA = acceso.Escribir("AltaUsuario", parametros);
            return FA;
        }

        public int BajaUsuario(BE.Usuario usuario)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idUsuario", usuario.IdUsuario);
            FA = acceso.Escribir("BajaUsuario", parametros);
            return FA;
        }

        public int ModificarUsuario(BE.Usuario usuario)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[4];
            parametros[0] = new SqlParameter("@idUsuario", usuario.IdUsuario);
            parametros[1] = new SqlParameter("@nombreUsuario", usuario.NombreUsuario);
            parametros[2] = new SqlParameter("@idRol", usuario.Rol.IdPermiso);
            parametros[3] = new SqlParameter("@estado", usuario.Estado);
            FA = acceso.Escribir("ModificarUsuario", parametros);
            return FA;
        }

        public int CambiarClave(BE.Usuario usuario)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@idUsuario", usuario.IdUsuario);
            parametros[1] = new SqlParameter("@clave", usuario.Clave);
            FA = acceso.Escribir("CambiarClaveUsuario", parametros);
            return FA;
        }

        public BE.Usuario Login(string nombreUsuario, string claveHash)
        {
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@nombreUsuario", nombreUsuario);
            parametros[1] = new SqlParameter("@clave", claveHash);

            DataTable dt = acceso.Leer("Login", parametros, CommandType.StoredProcedure);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            List<BE.Permiso> permisos = mpPermiso.ListarPermisos();
            return MapearUsuario(dt.Rows[0], permisos);
        }

        public List<BE.Usuario> ListarUsuarios()
        {
            List<BE.Usuario> lista = new List<BE.Usuario>();
            DataTable dt = acceso.Leer("select idUsuario, nombreUsuario, clave, idRol, estado from Usuario", null, CommandType.Text);
            List<BE.Permiso> permisos = mpPermiso.ListarPermisos();

            foreach (DataRow fila in dt.Rows)
            {
                lista.Add(MapearUsuario(fila, permisos));
            }
            return lista;
        }

        public bool ExisteNombreUsuario(string nombreUsuario)
        {
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@nombreUsuario", nombreUsuario);
            DataTable dt = acceso.Leer("ExisteNombreUsuario", parametros, CommandType.StoredProcedure);
            return Convert.ToBoolean(dt.Rows[0]["Existe"]);
        }

        private BE.Usuario MapearUsuario(DataRow fila, List<BE.Permiso> permisos)
        {
            BE.Usuario usuario = new BE.Usuario();
            usuario.IdUsuario = Convert.ToInt32(fila["idUsuario"]);
            usuario.NombreUsuario = fila["nombreUsuario"].ToString();
            usuario.Clave = fila["clave"].ToString();
            usuario.Estado = (bool)fila["estado"];
            int idRol = Convert.ToInt32(fila["idRol"]);
            usuario.Rol = permisos.Find(p => p.IdPermiso == idRol);
            return usuario;
        }
    }
}
