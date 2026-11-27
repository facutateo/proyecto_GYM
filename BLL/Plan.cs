using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class Plan
    {
        MP_Plan mp = new MP_Plan();
        public int AltaPlan(BE.Plan plan)
        {
            ValidarPlan(plan);
            return mp.AltaPlan(plan);
        }

        public int BajaPlan(BE.Plan plan)
        {
            return mp.BajaPlan(plan);
        }

        public int ModificarPlan(BE.Plan plan)
        {
            ValidarPlan(plan);
            return mp.ModificarPlan(plan);
        }

        public List<BE.Plan> ListarPlan()
        {
            return mp.ListaPlan();
        }

        private void ValidarPlan(BE.Plan plan)
        {
            if (string.IsNullOrWhiteSpace(plan.Nombre))
            {
                throw new Exception("Debe ingresar el nombre del plan");
            }
            if (plan.PrecioBase <= 0)
            {
                throw new Exception("El precio base debe ser mayor a 0");
            }
        }
    }
}
