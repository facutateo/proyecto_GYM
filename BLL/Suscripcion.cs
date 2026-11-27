using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Suscripcion
    {
        MP_Suscripcion mp = new MP_Suscripcion();
        MP_Plan mpPlan = new MP_Plan();

        public const string ModalidadMensual = "Mensual";
        public const string ModalidadDebito6Meses = "Débito automático 6 meses";
        // Descuento que se aplica cuando se paga con débito automático por 6 meses
        public const decimal DescuentoDebito6Meses = 0.10m;

        public static readonly string[] Modalidades = { ModalidadMensual, ModalidadDebito6Meses };

        public int AltaSuscripcion(BE.Suscripcion suscripcion)
        {
            ValidarSuscripcion(suscripcion);
            return mp.AltaSuscripcion(suscripcion);
        }

        public int BajaSuscripcion(BE.Suscripcion suscripcion)
        {
            return mp.BajaSuscripcion(suscripcion);
        }
         public int ModificarSuscripcion(BE.Suscripcion suscripcion)
        {
            ValidarSuscripcion(suscripcion);
            return mp.ModificarSuscripcion(suscripcion);
        }

        public List<BE.Suscripcion> ListarSuscripcion(int idSocio)
        {
            return mp.ListarSuscripcion(idSocio);
        }

        // Mensual vence al mes, débito automático a los 6 meses
        public DateTime CalcularFechaVencimiento(DateTime fechaInicio, string modalidadPago)
        {
            if (modalidadPago == ModalidadDebito6Meses)
            {
                return fechaInicio.Date.AddMonths(6);
            }
            return fechaInicio.Date.AddMonths(1);
        }

        // Monto de un pago: mensual = precio del plan, débito 6 meses = 6 cuotas con descuento
        public decimal CalcularMonto(BE.Suscripcion suscripcion)
        {
            BE.Plan plan = mpPlan.ListaPlan().Find(p => p.IdPlan == suscripcion.IdPlan);
            if (plan == null)
            {
                throw new Exception("El plan de la suscripción no existe");
            }
            if (suscripcion.ModalidadPago == ModalidadDebito6Meses)
            {
                return Math.Round(plan.PrecioBase * 6 * (1 - DescuentoDebito6Meses), 2);
            }
            return plan.PrecioBase;
        }

        private void ValidarSuscripcion(BE.Suscripcion suscripcion)
        {
            if (suscripcion.IdSocio <= 0)
            {
                throw new Exception("Debe seleccionar un socio");
            }
            if (suscripcion.IdPlan <= 0)
            {
                throw new Exception("Debe seleccionar un plan");
            }
            if (!Modalidades.Contains(suscripcion.ModalidadPago))
            {
                throw new Exception("Debe seleccionar una modalidad de pago válida");
            }
            if (suscripcion.FechaVencimiento.Date <= suscripcion.FechaInicio.Date)
            {
                throw new Exception("La fecha de vencimiento debe ser posterior a la de inicio");
            }
        }
    }
}
