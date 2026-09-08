using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public  class Inscripcion
    {
		private int idInscripcion;

		public int IdInscripcion
		{
			get { return idInscripcion; }
			set { idInscripcion = value; }
		}
		private int idSocio;

		public int IdSocio
		{
			get { return idSocio; }
			set { idSocio = value; }
		}
		private int idHorario;

		public int IdHorario
		{
			get { return idHorario; }
			set { idHorario = value; }
		}
		private int idActividad;

		public int IdActividad
		{
			get { return idActividad; }
			set { idActividad = value; }
		}
		private DateTime fecha;

		public DateTime Fecha
		{
			get { return fecha; }
			set { fecha = value; }
		}

	}
}
