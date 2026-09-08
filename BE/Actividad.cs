using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Actividad
    {
		private int idActividad;

		public int IdActividad
		{
			get { return idActividad; }
			set { idActividad = value; }
		}
		private string nombre;

		public string Nombre
		{
			get { return nombre; }
			set { nombre = value; }
		}

	}
}
