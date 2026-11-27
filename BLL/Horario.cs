using DAL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Horario
    {
        MP_Horario mp = new MP_Horario();

        public static readonly string[] DiasSemana = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };

        public int AltaHorario(BE.Horario horario)
        {
            ValidarHorario(horario);
            return mp.AltaHorario(horario);
        }

        public int BajaHorario(BE.Horario horario)
        {
            return mp.BajaHorario(horario);
        }

        public int ModificarHorario(BE.Horario horario)
        {
            ValidarHorario(horario);
            return mp.ModificarHorario(horario);
        }

        public List<BE.Horario> ListarHorario()
        {
            return mp.ListarHorario();
        }

        // Convierte el DayOfWeek de una fecha al nombre que se guarda en Horario.diaSemana
        public static string NombreDia(DateTime fecha)
        {
            return DiasSemana[((int)fecha.DayOfWeek + 6) % 7];
        }

        // Compara ignorando mayúsculas y tildes ("Miercoles" == "Miércoles")
        public static bool EsMismoDia(string dia1, string dia2)
        {
            return string.Compare(dia1, dia2, CultureInfo.InvariantCulture, CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreCase) == 0;
        }

        private void ValidarHorario(BE.Horario horario)
        {
            if (horario.DiaSemana == null || !DiasSemana.Any(d => EsMismoDia(d, horario.DiaSemana)))
            {
                throw new Exception("Debe seleccionar un día de la semana válido");
            }
            if (horario.CupoMaximo <= 0)
            {
                throw new Exception("El cupo máximo debe ser mayor a 0");
            }
        }
    }
}
