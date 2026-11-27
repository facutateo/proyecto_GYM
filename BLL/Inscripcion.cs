using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Inscripcion
    {
        MP_Inscripcion mp = new MP_Inscripcion();
        MP_HorarioActividad mpHorarioActividad = new MP_HorarioActividad();
        MP_Socios mpSocio = new MP_Socios();

        public int AltaInscripcion(BE.Inscripcion inscripcion)
        {
            ValidarInscripcion(inscripcion);
            return mp.AltaInscripcion(inscripcion);
        }

        public int BajaInscripcion(BE.Inscripcion inscripcion)
        {
            return mp.BajaInscripcion(inscripcion);
        }

        public int ModificarInscripcion(BE.Inscripcion inscripcion)
        {
            ValidarInscripcion(inscripcion);
            return mp.ModificarInscripcion(inscripcion);
        }

        public List<BE.Inscripcion> ListarInscripcion()
        {
            return mp.ListarInscripcion();
        }

        public List<BE.Inscripcion> ListarInscripcionPorSocio(int idSocio)
        {
            return mp.ListarInscripcion().Where(i => i.IdSocio == idSocio).ToList();
        }

        // Lugares libres de una clase en una fecha puntual (el cupo se controla por sesión)
        public int CupoDisponible(BE.Cronograma clase, DateTime fecha)
        {
            return clase.CupoMaximo - mp.ContarInscriptos(clase.IdHorario, fecha);
        }

        private void ValidarInscripcion(BE.Inscripcion inscripcion)
        {
            BE.Socio socio = mpSocio.ListarSocios().Find(s => s.IdSocio == inscripcion.IdSocio);
            if (socio == null || !socio.Estado)
            {
                throw new Exception("El socio no existe o está dado de baja");
            }

            BE.Cronograma clase = mpHorarioActividad.ListarCronograma()
                .Find(c => c.IdActividad == inscripcion.IdActividad && c.IdHorario == inscripcion.IdHorario);
            if (clase == null)
            {
                throw new Exception("La actividad no se dicta en el horario seleccionado");
            }
            if (inscripcion.Fecha.Date < DateTime.Today)
            {
                throw new Exception("No se puede inscribir a una clase en una fecha pasada");
            }
            if (!Horario.EsMismoDia(Horario.NombreDia(inscripcion.Fecha), clase.DiaSemana))
            {
                throw new Exception($"La clase se dicta los días {clase.DiaSemana}, la fecha elegida es {Horario.NombreDia(inscripcion.Fecha)}");
            }

            List<BE.Inscripcion> inscripciones = mp.ListarInscripcion();
            bool yaInscripto = inscripciones.Any(i => i.IdInscripcion != inscripcion.IdInscripcion
                && i.IdSocio == inscripcion.IdSocio
                && i.IdHorario == inscripcion.IdHorario
                && i.Fecha.Date == inscripcion.Fecha.Date);
            if (yaInscripto)
            {
                throw new Exception("El socio ya está inscripto en ese horario para esa fecha");
            }

            int ocupados = inscripciones.Count(i => i.IdInscripcion != inscripcion.IdInscripcion
                && i.IdHorario == inscripcion.IdHorario
                && i.Fecha.Date == inscripcion.Fecha.Date);
            if (ocupados >= clase.CupoMaximo)
            {
                throw new Exception("No hay cupo disponible para esa clase en la fecha elegida");
            }
        }
    }
}
