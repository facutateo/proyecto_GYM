using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Horario
    {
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
		private string diaSemana;

		public string DiaSemana
		{
			get { return diaSemana; }
			set { diaSemana = value; }
		}
		private TimeSpan horaInicio;

		public TimeSpan HoraInicio
		{
			get { return horaInicio; }
			set { horaInicio = value; }
		}

		private int cupoMaximo;

		public int CupoMaximo
		{
			get { return cupoMaximo; }
			set { cupoMaximo = value; }
		}



	}
}
