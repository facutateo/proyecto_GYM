using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Reporte
    {
        MP_Reporte mp = new MP_Reporte();

        public decimal GananciaTotal()
        {
            return mp.GananciaTotal();
        }

        public List<BE.ReporteMes> GananciaPorMes()
        {
            return mp.GananciaPorMes();
        }

        public BE.ReporteMes MesMayorGanancia()
        {
            return mp.GananciaPorMes().OrderByDescending(r => r.Valor).FirstOrDefault();
        }

        public BE.ReporteMes MesMenorGanancia()
        {
            return mp.GananciaPorMes().OrderBy(r => r.Valor).FirstOrDefault();
        }

        public List<BE.ReporteItem> PlanMasUtilizado()
        {
            return mp.PlanMasUtilizado();
        }

        public List<BE.ReporteItem> ClasesMasInscriptos()
        {
            return mp.ClasesMasInscriptos();
        }

        // porInscripciones = false -> afluencia medida por altas de suscripción
        // porInscripciones = true  -> afluencia medida por inscripciones a clases
        public List<BE.ReporteMes> AfluenciaPorMes(bool porInscripciones)
        {
            if (porInscripciones)
            {
                return mp.InscripcionesPorMes();
            }
            return mp.AltasPorMes();
        }

        public List<BE.SuscripcionPorVencer> SuscripcionesPorVencer(int dias)
        {
            if (dias < 0)
            {
                throw new Exception("La cantidad de días no puede ser negativa");
            }
            return mp.SuscripcionesPorVencer(dias);
        }
    }
}
