using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_PlanServicio
    {
        Accesos acceso = Accesos.Instancia;

        public int AsignarServicioAPlan(BE.PlanServicio planServicio)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@idPlan", planServicio.IdPlan);
            parametros[1] = new SqlParameter("@idServicio", planServicio.IdServicio);
            FA = acceso.Escribir("AsignarServicioAPlan", parametros);
            return FA;
        }

        public int QuitarServicioPlan(BE.PlanServicio planServicio)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@idPlan", planServicio.IdPlan);
            parametros[1] = new SqlParameter("@idServicio", planServicio.IdServicio);
            FA = acceso.Escribir("QuitarServicioPlan", parametros);
            return FA;
        }

        public List<BE.Servicio> ListarServicioPlan(int idPlan)
        {
            List<BE.Servicio> lista = new List<BE.Servicio>();
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idPlan", idPlan);
            DataTable dt = acceso.Leer("ListarServicioPlan", parametros, CommandType.StoredProcedure);

            foreach (DataRow fila in dt.Rows)
            {
                BE.Servicio servicio = new BE.Servicio();
                servicio.IdServicio = Convert.ToInt32(fila["idServicio"]);
                servicio.Nombre = fila["nombre"].ToString();
                lista.Add(servicio);
            }
            return lista;
        }
    }
}
