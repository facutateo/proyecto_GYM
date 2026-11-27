using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    // Fila de un reporte de porcentajes (plan más utilizado, clases con más inscriptos)
    public class ReporteItem
    {
		private string descripcion;

		public string Descripcion
		{
			get { return descripcion; }
			set { descripcion = value; }
		}
		private int cantidad;

		public int Cantidad
		{
			get { return cantidad; }
			set { cantidad = value; }
		}
		private decimal porcentaje;

		public decimal Porcentaje
		{
			get { return porcentaje; }
			set { porcentaje = value; }
		}

	}
}
