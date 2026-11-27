using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Usuario
    {
		private int idUsuario;

		public int IdUsuario
		{
			get { return idUsuario; }
			set { idUsuario = value; }
		}
		private string nombreUsuario;

		public string NombreUsuario
		{
			get { return nombreUsuario; }
			set { nombreUsuario = value; }
		}
		private string clave;

		// Hash SHA-256 de la contraseña, nunca la contraseña en texto plano
		public string Clave
		{
			get { return clave; }
			set { clave = value; }
		}
		private Permiso rol;

		public Permiso Rol
		{
			get { return rol; }
			set { rol = value; }
		}
		private bool estado;

		public bool Estado
		{
			get { return estado; }
			set { estado = value; }
		}

	}
}
