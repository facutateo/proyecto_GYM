using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    // Singleton con el usuario logueado, igual que Accesos en la DAL
    public class Sesion
    {
        private Sesion() { }

        private static Sesion instancia;

        public static Sesion Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new Sesion();
                }
                return instancia;
            }
        }

        private BE.Usuario usuario;

        public BE.Usuario Usuario
        {
            get { return usuario; }
        }

        public bool EstaLogueado
        {
            get { return usuario != null; }
        }

        internal void IniciarSesion(BE.Usuario usuarioLogueado)
        {
            usuario = usuarioLogueado;
        }

        public void CerrarSesion()
        {
            usuario = null;
        }

        // Le pregunta al rol del usuario (Composite) si tiene la patente
        public bool TienePermiso(string nombrePatente)
        {
            if (usuario == null || usuario.Rol == null)
            {
                return false;
            }
            return usuario.Rol.TienePermiso(nombrePatente);
        }
    }
}
