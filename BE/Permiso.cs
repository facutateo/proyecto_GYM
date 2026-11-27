using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    // Patron Composite: componente abstracto.
    // Una Patente es una hoja (un permiso puntual) y una Familia es un
    // compuesto que agrupa patentes y/u otras familias (los roles).
    public abstract class Permiso
    {
		private int idPermiso;

		public int IdPermiso
		{
			get { return idPermiso; }
			set { idPermiso = value; }
		}
		private string nombre;

		public string Nombre
		{
			get { return nombre; }
			set { nombre = value; }
		}

		public abstract bool EsFamilia { get; }

		public abstract List<Permiso> Hijos { get; }

		public abstract void Agregar(Permiso permiso);

		public abstract void Quitar(Permiso permiso);

		// Devuelve true si este permiso es, o contiene en cualquier nivel, al permiso con ese nombre
		public abstract bool TienePermiso(string nombrePermiso);

		// Devuelve true si este permiso es, o contiene en cualquier nivel, al permiso indicado
		public abstract bool Contiene(Permiso permiso);

		public override string ToString()
		{
			return Nombre;
		}
	}
}
