using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Servicios
    {
        MP_Servicios mp = new MP_Servicios();
        public int AltaServicio(BE.Servicio servicio)
        {
            return mp.AltaServicio(servicio);
        }

        public int BajaServicio(int idservicio)
        {
            return mp.BajaServicio(idservicio);
        }

        public int ModificarServicio(BE.Servicio servicio)
        {
            return mp.ModificarServicio(servicio);
        }

        public List<BE.Servicio> ListarServicio()
        {
            return mp.ListarServicio();
        }
    }
}
