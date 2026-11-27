using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Actividad
    {
        DAL.MP_Actividad mp = new DAL.MP_Actividad();

        public int AltaActvidad(BE.Actividad actividad)
        {
            ValidarActividad(actividad);
            return mp.AltaActividad(actividad);
        }

        public int BajaActividad(BE.Actividad actividad)
        {
            return mp.BajaActividad(actividad);
        }

        public int ModificarActividad(BE.Actividad actividad)
        {
            ValidarActividad(actividad);
            return mp.ModificarActividad(actividad);
        }

        public List<BE.Actividad> ListarActividad()
        {
            return mp.ListarActividad();
        }

        private void ValidarActividad(BE.Actividad actividad)
        {
            if (string.IsNullOrWhiteSpace(actividad.Nombre))
            {
                throw new Exception("Debe ingresar el nombre de la actividad");
            }
        }
    }
}
