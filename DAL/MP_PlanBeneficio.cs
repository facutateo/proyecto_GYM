using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_PlanBeneficio
    {
        Accesos acceso = Accesos.Instancia;

        public int AsignarBeneficioAPlan(BE.PlanBeneficio planBeneficio)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@idPlan", planBeneficio.IdPlan);
            parametros[1] = new SqlParameter("@idBeneficio", planBeneficio.IdBeneficio);
            FA = acceso.Escribir("AsignarBeneficioAPlan", parametros);
            return FA;
        }

        public int QuitarBeneficioDePlan(BE.PlanBeneficio planBeneficio)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@idPlan", planBeneficio.IdPlan);
            parametros[1] = new SqlParameter("@idBeneficio", planBeneficio.IdBeneficio);
            FA = acceso.Escribir("QuitarBeneficioDePlan", parametros);
            return FA;
        }

        public List<BE.Beneficio> ObtenerBeneficiosPorPlan(int idPlan)
        {
            List<BE.Beneficio> lista = new List<BE.Beneficio>();
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idPlan", idPlan);
            DataTable dt = acceso.Leer("ObtenerBeneficiosPorPlan", parametros, CommandType.StoredProcedure);

            foreach (DataRow fila in dt.Rows)
            {
                lista.Add(MP_Beneficio.MapearBeneficio(fila));
            }
            return lista;
        }
    }
}
