using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Beneficio
    {
		private int idBeneficio;

		public int IdBeneficio
		{
			get { return idBeneficio; }
			set { idBeneficio = value; }
		}
		private string descripcion;

		public string Descripcion
		{
			get { return descripcion; }
			set { descripcion = value; }
		}
		private string comercio;

		public string Comercio
		{
			get { return comercio; }
			set { comercio = value; }
		}
		private decimal descuento;

		public decimal Descuento
		{
			get { return descuento; }
			set { descuento = value; }
		}

	}
}
