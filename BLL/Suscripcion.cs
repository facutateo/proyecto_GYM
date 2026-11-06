using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Suscripcion
    {
        MP_Suscripcion mp = new MP_Suscripcion();
        public int AltaSuscripcion(BE.Suscripcion suscripcion)
        {
            return mp.AltaSuscripcion(suscripcion);
        }

        public int BajaSuscripcion(BE.Suscripcion suscripcion)
        {
            return mp.BajaSuscripcion(suscripcion);
        }
         public int ModificarSuscripcion(BE.Suscripcion suscripcion)
        {
            return mp.ModificarSuscripcion(suscripcion);
        }

        public List<BE.Suscripcion> ListarSuscripcion(int idSocio)
        {
            return mp.ListarSuscripcion(idSocio);
        }
    }
}
