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
            return mp.AltaFactura(factura);
        }

        public int BajaFactura(BE.Factura factura)
        {
            return mp.BajaFactura(factura);
        }

        public int ModificarFactura(BE.Factura factura)
        {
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
    }
}
