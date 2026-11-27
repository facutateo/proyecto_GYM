using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class PlanBeneficio
    {
        MP_PlanBeneficio mp = new MP_PlanBeneficio();

        public int AsignarBeneficioAPlan(BE.PlanBeneficio planBeneficio)
        {
            if (mp.ObtenerBeneficiosPorPlan(planBeneficio.IdPlan).Any(b => b.IdBeneficio == planBeneficio.IdBeneficio))
            {
                throw new Exception("El plan ya otorga ese beneficio");
            }
            return mp.AsignarBeneficioAPlan(planBeneficio);
        }

        public int QuitarBeneficioDePlan(BE.PlanBeneficio planBeneficio)
        {
            return mp.QuitarBeneficioDePlan(planBeneficio);
        }

        public List<BE.Beneficio> ObtenerBeneficiosPorPlan(int idPlan)
        {
            return mp.ObtenerBeneficiosPorPlan(idPlan);
        }
    }
}
