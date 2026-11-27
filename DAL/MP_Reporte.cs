using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_Reporte
    {
        Accesos acceso = Accesos.Instancia;

        public decimal GananciaTotal()
        {
            DataTable dt = acceso.Leer("ReporteGananciaTotal", null, CommandType.StoredProcedure);
            if (dt.Rows.Count == 0)
            {
                return 0;
            }
            return Convert.ToDecimal(dt.Rows[0]["total"]);
        }

        public List<BE.ReporteMes> GananciaPorMes()
        {
            return LeerReporteMes("ReporteGananciaPorMes");
        }

        public List<BE.ReporteMes> AltasPorMes()
        {
            return LeerReporteMes("ReporteAltasPorMes");
        }

        public List<BE.ReporteMes> InscripcionesPorMes()
        {
            return LeerReporteMes("ReporteInscripcionesPorMes");
        }

        public List<BE.ReporteItem> PlanMasUtilizado()
        {
            return LeerReporteItem("ReportePlanMasUtilizado");
        }

        public List<BE.ReporteItem> ClasesMasInscriptos()
        {
            return LeerReporteItem("ReporteClasesMasInscriptos");
        }

        public List<BE.SuscripcionPorVencer> SuscripcionesPorVencer(int dias)
        {
            List<BE.SuscripcionPorVencer> lista = new List<BE.SuscripcionPorVencer>();
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@dias", dias);
            DataTable dt = acceso.Leer("ReporteSuscripcionesPorVencer", parametros, CommandType.StoredProcedure);

            foreach (DataRow fila in dt.Rows)
            {
                BE.SuscripcionPorVencer suscripcion = new BE.SuscripcionPorVencer();
                suscripcion.IdSuscripcion = Convert.ToInt32(fila["idSuscripcion"]);
                suscripcion.Socio = fila["socio"].ToString();
                suscripcion.DNI = fila["DNI"].ToString();
                suscripcion.Celular = fila["celular"].ToString();
                suscripcion.Mail = fila["mail"].ToString();
                suscripcion.Plan = fila["plan"].ToString();
                suscripcion.FechaVencimiento = (DateTime)fila["fechaVencimiento"];
                suscripcion.DiasRestantes = Convert.ToInt32(fila["diasRestantes"]);
                lista.Add(suscripcion);
            }
            return lista;
        }

        private List<BE.ReporteMes> LeerReporteMes(string procedimiento)
        {
            List<BE.ReporteMes> lista = new List<BE.ReporteMes>();
            DataTable dt = acceso.Leer(procedimiento, null, CommandType.StoredProcedure);

            foreach (DataRow fila in dt.Rows)
            {
                BE.ReporteMes item = new BE.ReporteMes();
                item.Anio = Convert.ToInt32(fila["anio"]);
                item.Mes = Convert.ToInt32(fila["mes"]);
                item.Valor = Convert.ToDecimal(fila["valor"]);
                lista.Add(item);
            }
            return lista;
        }

        private List<BE.ReporteItem> LeerReporteItem(string procedimiento)
        {
            List<BE.ReporteItem> lista = new List<BE.ReporteItem>();
            DataTable dt = acceso.Leer(procedimiento, null, CommandType.StoredProcedure);

            foreach (DataRow fila in dt.Rows)
            {
                BE.ReporteItem item = new BE.ReporteItem();
                item.Descripcion = fila["descripcion"].ToString();
                item.Cantidad = Convert.ToInt32(fila["cantidad"]);
                item.Porcentaje = Convert.ToDecimal(fila["porcentaje"]);
                lista.Add(item);
            }
            return lista;
        }
    }
}
