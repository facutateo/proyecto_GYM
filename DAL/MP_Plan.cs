using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_Plan
    {
        Accesos acceso = Accesos.Instancia;

        public int AltaPlan(BE.Plan plan)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@nombre",plan.Nombre);
            parametros[1] = new SqlParameter("@precioBase", plan.PrecioBase);
            FA = acceso.Escribir("AltaPlan", parametros);
            return FA;
        }
        public int BajaPlan(BE.Plan plan)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idPlan",plan.IdPlan);
            FA = acceso.Escribir("BajaPlan", parametros);
            return FA;
        }
        public int ModificarPlan(BE.Plan plan)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[3];
            parametros[0]= new SqlParameter("@idPlan", plan.IdPlan);
            parametros[1] = new SqlParameter("@nombre", plan.Nombre);
            parametros[2] = new SqlParameter("@precioBase", plan.PrecioBase);
            FA = acceso.Escribir("ModificarPlan", parametros);
            return FA;
        }
        public List<BE.Plan> ListaPlan()
        {
            List<BE.Plan> Lista = new List<BE.Plan>();
            DataTable dt = acceso.Leer("select idPlan, nombre, precioBase from [Plan]", null, CommandType.Text);

            foreach (DataRow fila in dt.Rows)
            {
                BE.Plan plan = new BE.Plan();
                plan.IdPlan = Convert.ToInt32(fila["idPlan"]);
                plan.Nombre = fila["idSocio"].ToString();
                plan.PrecioBase = (decimal)fila["precioBase"];
                Lista.Add(plan);
            }
            return Lista;
        }
    }
}
