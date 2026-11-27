using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    // Patron Composite: hoja. Representa un permiso puntual del sistema.
    public class Patente : Permiso
    {
		public override bool EsFamilia
		{
			get { return false; }
		}

		public override List<Permiso> Hijos
		{
			get { return new List<Permiso>(); }
		}

		public override void Agregar(Permiso permiso)
		{
			throw new InvalidOperationException("Una patente no puede contener otros permisos");
		}

		public override void Quitar(Permiso permiso)
		{
			throw new InvalidOperationException("Una patente no contiene otros permisos");
		}

		public override bool TienePermiso(string nombrePermiso)
		{
			return Nombre == nombrePermiso;
		}

		public override bool Contiene(Permiso permiso)
		{
			return IdPermiso == permiso.IdPermiso;
		}
	}
}
