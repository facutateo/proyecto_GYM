using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Factura
    {
        MP_Factura mp = new MP_Factura();
        public int AltaFactura(BE.Factura factura)
        {
            ValidarFactura(factura);
            return mp.AltaFactura(factura);
        }

        public int BajaFactura(BE.Factura factura)
        {
            return mp.BajaFactura(factura);
        }

        public int ModificarFactura(BE.Factura factura)
        {
            ValidarFactura(factura);
            return mp.ModificarFactura(factura);
        }

        public List<BE.Factura> ListarFactura(int idSuscripcion)
        {
            return mp.ListarFactura(idSuscripcion);
        }

        public List<BE.Factura> ListarFacturaPorDni(string dni)
        {
            return mp.ListarFacturasPorDni(dni);
        }

        private void ValidarFactura(BE.Factura factura)
        {
            if (factura.IdSuscripcion <= 0)
            {
                throw new Exception("Debe seleccionar una suscripción");
            }
            if (factura.Monto <= 0)
            {
                throw new Exception("El monto debe ser mayor a 0");
            }
        }
    }
}
