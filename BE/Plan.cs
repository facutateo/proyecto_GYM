using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Plan
    {

		private int idPlan;

		public int IdPlan
		{
			get { return idPlan; }
			set { idPlan = value; }
		}

		private string nombre;

		public string Nombre
		{
			get { return nombre; }
			set { nombre = value; }
		}
		private decimal precioBase;

		public decimal PrecioBase
		{
			get { return precioBase; }
			set { precioBase = value; }
		}


	}
}
