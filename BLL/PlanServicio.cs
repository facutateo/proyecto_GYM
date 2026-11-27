using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class PlanServicio
    {
        MP_PlanServicio mp = new MP_PlanServicio();

        public int AsignarServicioAPlan(BE.PlanServicio planServicio)
        {
            if (mp.ListarServicioPlan(planServicio.IdPlan).Any(s => s.IdServicio == planServicio.IdServicio))
            {
                throw new Exception("El plan ya incluye ese servicio");
            }
            return mp.AsignarServicioAPlan(planServicio);
        }

        public int QuitarServicioPlan(BE.PlanServicio planServicio)
        {
            return mp.QuitarServicioPlan(planServicio);
        }

        public List<BE.Servicio> ListarServicioPlan(int idPlan)
        {
            return mp.ListarServicioPlan(idPlan);
        }
    }
}
