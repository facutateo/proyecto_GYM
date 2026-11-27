using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    // Una clase del cronograma: una actividad dictada en un horario (resultado de ListarCronogramaCompleto)
    public class Cronograma
    {
		private int idActividad;

		public int IdActividad
		{
			get { return idActividad; }
			set { idActividad = value; }
		}
		private string actividad;

		public string Actividad
		{
			get { return actividad; }
			set { actividad = value; }
		}
		private int idHorario;

		public int IdHorario
		{
			get { return idHorario; }
			set { idHorario = value; }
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

		public override string ToString()
		{
			return $"{Actividad} - {DiaSemana} {HoraInicio:hh\\:mm} (cupo {CupoMaximo})";
		}
	}
}
