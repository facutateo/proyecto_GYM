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
            return mp.AltaPlan(plan);
        }

        public int BajaPlan(BE.Plan plan)
        {
            return mp.BajaPlan(plan);
        }

        public int ModificarPlan(BE.Plan plan)
        {
            return mp.ModificarPlan(plan);
        }

        public List<BE.Plan> ListarPlan()
        {
            return mp.ListaPlan();
        }
    }
}
