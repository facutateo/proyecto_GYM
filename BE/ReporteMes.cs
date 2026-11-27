using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    // Fila de un reporte agrupado por mes (ganancia, altas o inscripciones)
    public class ReporteMes
    {
		private int anio;

		public int Anio
		{
			get { return anio; }
			set { anio = value; }
		}
		private int mes;

		public int Mes
		{
			get { return mes; }
			set { mes = value; }
		}
		private decimal valor;

		public decimal Valor
		{
			get { return valor; }
			set { valor = value; }
		}

		public string Periodo
		{
			get { return $"{Mes:00}/{Anio}"; }
		}

	}
}
