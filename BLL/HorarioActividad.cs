using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class HorarioActividad
    {
        MP_HorarioActividad mp = new MP_HorarioActividad();

        public int AsignarHorarioAActividad(BE.HorarioActividad horarioActividad)
        {
            if (mp.ObtenerActividadesPorHorario(horarioActividad.IdHorario).Any(a => a.IdActividad == horarioActividad.IdActividad))
            {
                throw new Exception("La actividad ya se dicta en ese horario");
            }
            return mp.AsignarHorarioAActividad(horarioActividad);
        }

        public int QuitarHorarioDeActividad(BE.HorarioActividad horarioActividad)
        {
            return mp.QuitarHorarioDeActividad(horarioActividad);
        }

        public List<BE.Horario> ObtenerHorariosPorActividad(int idActividad)
        {
            return mp.ObtenerHorariosPorActividad(idActividad);
        }

        public List<BE.Actividad> ObtenerActividadesPorHorario(int idHorario)
        {
            return mp.ObtenerActividadesPorHorario(idHorario);
        }

        public List<BE.Cronograma> ListarCronograma()
        {
            return mp.ListarCronograma();
        }
    }
}
