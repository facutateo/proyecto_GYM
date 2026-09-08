using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Factura
    {
		private int idFactura;

		public int IdFactura
		{
			get { return idFactura; }
			set { idFactura = value; }
		}
		private int idSuscripcion;

		public int IdSuscripcion
		{
			get { return idSuscripcion; }
			set { idSuscripcion = value; }
		}
		private DateTime fechaPago;

		public DateTime FechaPago
		{
			get { return fechaPago; }
			set { fechaPago = value; }
		}
		private decimal monto;

		public decimal Monto
		{
			get { return monto; }
			set { monto = value; }
		}

	}
}
