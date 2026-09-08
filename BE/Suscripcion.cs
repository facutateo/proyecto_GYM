using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Suscripcion
    {
		private int idSuscripcion;

		public int IdSuscripcion
		{
			get { return idSuscripcion; }
			set { idSuscripcion = value; }
		}

		private int idSocion;

		public int IdSocio
		{
			get { return idSocion; }
			set { idSocion = value; }
		}

		private int idPlan;

		public int IdPlan
		{
			get { return idPlan; }
			set { idPlan = value; }
		}
		private DateTime fechaInicio;

		public DateTime FechaInicio
		{
			get { return fechaInicio; }
			set { fechaInicio = value; }
		}
		private DateTime fechaVencimiento;

		public DateTime FechaVencimiento
		{
			get { return fechaVencimiento; }
			set { fechaVencimiento = value; }
		}

		private string modalidadPago;

		public string ModadlidadPago
		{
			get { return modalidadPago; }
			set { modalidadPago = value; }
		}
		private string estado;

		public string Estado
		{
			get { return estado; }
			set { estado = value; }
		}



	}
}
