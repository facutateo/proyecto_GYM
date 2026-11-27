using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    // Fila del reporte de suscripciones próximas a vencer
    public class SuscripcionPorVencer
    {
		private int idSuscripcion;

		public int IdSuscripcion
		{
			get { return idSuscripcion; }
			set { idSuscripcion = value; }
		}
		private string socio;

		public string Socio
		{
			get { return socio; }
			set { socio = value; }
		}
		private string dni;

		public string DNI
		{
			get { return dni; }
			set { dni = value; }
		}
		private string celular;

		public string Celular
		{
			get { return celular; }
			set { celular = value; }
		}
		private string mail;

		public string Mail
		{
			get { return mail; }
			set { mail = value; }
		}
		private string plan;

		public string Plan
		{
			get { return plan; }
			set { plan = value; }
		}
		private DateTime fechaVencimiento;

		public DateTime FechaVencimiento
		{
			get { return fechaVencimiento; }
			set { fechaVencimiento = value; }
		}
		private int diasRestantes;

		public int DiasRestantes
		{
			get { return diasRestantes; }
			set { diasRestantes = value; }
		}

	}
}
