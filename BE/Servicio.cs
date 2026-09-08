using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Servicio
    {
		private int idServicio;

		public int IdServicio
		{
			get { return idServicio; }
			set { idServicio = value; }
		}
		private string nombre;

		public string Nombre
		{
			get { return nombre; }
			set { nombre = value; }
		}

	}
}
