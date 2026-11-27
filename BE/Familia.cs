using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    // Patron Composite: compuesto. Agrupa patentes y otras familias (ej: Administrador, Usuario).
    public class Familia : Permiso
    {
		private List<Permiso> hijos = new List<Permiso>();

		public override bool EsFamilia
		{
			get { return true; }
		}

		public override List<Permiso> Hijos
		{
			get { return hijos; }
		}

		public override void Agregar(Permiso permiso)
		{
			if (!hijos.Any(h => h.IdPermiso == permiso.IdPermiso))
			{
				hijos.Add(permiso);
			}
		}

		public override void Quitar(Permiso permiso)
		{
			hijos.RemoveAll(h => h.IdPermiso == permiso.IdPermiso);
		}

		public override bool TienePermiso(string nombrePermiso)
		{
			if (Nombre == nombrePermiso)
			{
				return true;
			}
			return hijos.Any(h => h.TienePermiso(nombrePermiso));
		}

		public override bool Contiene(Permiso permiso)
		{
			if (IdPermiso == permiso.IdPermiso)
			{
				return true;
			}
			return hijos.Any(h => h.Contiene(permiso));
		}
	}
}
