using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Usuario
    {
        MP_Usuario mp = new MP_Usuario();

        // Devuelve true si el usuario y la contraseña son correctos y deja la sesión iniciada
        public bool Login(string nombreUsuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(clave))
            {
                throw new Exception("Debe ingresar usuario y contraseña");
            }
            BE.Usuario usuario = mp.Login(nombreUsuario.Trim(), Encriptacion.Hashear(clave));
            if (usuario == null)
            {
                return false;
            }
            if (usuario.Rol == null)
            {
                throw new Exception("El usuario no tiene un rol asignado");
            }
            Sesion.Instancia.IniciarSesion(usuario);
            return true;
        }

        public int AltaUsuario(BE.Usuario usuario, string clave)
        {
            ValidarUsuario(usuario);
            if (string.IsNullOrWhiteSpace(clave) || clave.Length < 6)
            {
                throw new Exception("La contraseña debe tener al menos 6 caracteres");
            }
            if (mp.ExisteNombreUsuario(usuario.NombreUsuario))
            {
                throw new Exception("Ya existe un usuario con ese nombre");
            }
            usuario.Clave = Encriptacion.Hashear(clave);
            return mp.AltaUsuario(usuario);
        }

        public int BajaUsuario(BE.Usuario usuario)
        {
            if (Sesion.Instancia.Usuario != null && Sesion.Instancia.Usuario.IdUsuario == usuario.IdUsuario)
            {
                throw new Exception("No puede darse de baja a sí mismo");
            }
            return mp.BajaUsuario(usuario);
        }

        public int ModificarUsuario(BE.Usuario usuario, string nombreAnterior)
        {
            ValidarUsuario(usuario);
            if (usuario.NombreUsuario != nombreAnterior && mp.ExisteNombreUsuario(usuario.NombreUsuario))
            {
                throw new Exception("Ya existe un usuario con ese nombre");
            }
            if (Sesion.Instancia.Usuario != null && Sesion.Instancia.Usuario.IdUsuario == usuario.IdUsuario && !usuario.Estado)
            {
                throw new Exception("No puede desactivar su propio usuario");
            }
            return mp.ModificarUsuario(usuario);
        }

        public int CambiarClave(BE.Usuario usuario, string claveNueva)
        {
            if (string.IsNullOrWhiteSpace(claveNueva) || claveNueva.Length < 6)
            {
                throw new Exception("La contraseña debe tener al menos 6 caracteres");
            }
            usuario.Clave = Encriptacion.Hashear(claveNueva);
            return mp.CambiarClave(usuario);
        }

        public List<BE.Usuario> ListarUsuario()
        {
            return mp.ListarUsuarios();
        }

        private void ValidarUsuario(BE.Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
            {
                throw new Exception("Debe ingresar un nombre de usuario");
            }
            if (usuario.Rol == null || !usuario.Rol.EsFamilia)
            {
                throw new Exception("Debe seleccionar un rol (familia de permisos)");
            }
        }
    }
}
