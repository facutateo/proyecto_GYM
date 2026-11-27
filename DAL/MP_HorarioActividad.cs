using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_HorarioActividad
    {
        Accesos acceso = Accesos.Instancia;

        public int AsignarHorarioAActividad(BE.HorarioActividad horarioActividad)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@idActividad", horarioActividad.IdActividad);
            parametros[1] = new SqlParameter("@idHorario", horarioActividad.IdHorario);
            FA = acceso.Escribir("AsignarHorarioAActividad", parametros);
            return FA;
        }

        public int QuitarHorarioDeActividad(BE.HorarioActividad horarioActividad)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@idActividad", horarioActividad.IdActividad);
            parametros[1] = new SqlParameter("@idHorario", horarioActividad.IdHorario);
            FA = acceso.Escribir("QuitarHorarioDeActividad", parametros);
            return FA;
        }

        public List<BE.Horario> ObtenerHorariosPorActividad(int idActividad)
        {
            List<BE.Horario> lista = new List<BE.Horario>();
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idActividad", idActividad);
            DataTable dt = acceso.Leer("ObtenerHorariosPorActividad", parametros, CommandType.StoredProcedure);

            foreach (DataRow fila in dt.Rows)
            {
                lista.Add(MP_Horario.MapearHorario(fila));
            }
            return lista;
        }

        public List<BE.Actividad> ObtenerActividadesPorHorario(int idHorario)
        {
            List<BE.Actividad> lista = new List<BE.Actividad>();
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idHorario", idHorario);
            DataTable dt = acceso.Leer("ObtenerActividadesPorHorario", parametros, CommandType.StoredProcedure);

            foreach (DataRow fila in dt.Rows)
            {
                BE.Actividad actividad = new BE.Actividad();
                actividad.IdActividad = Convert.ToInt32(fila["idActividad"]);
                actividad.Nombre = fila["Actividad"].ToString();
                lista.Add(actividad);
            }
            return lista;
        }

        public List<BE.Cronograma> ListarCronograma()
        {
            List<BE.Cronograma> lista = new List<BE.Cronograma>();
            DataTable dt = acceso.Leer("ListarCronogramaCompleto", null, CommandType.StoredProcedure);

            foreach (DataRow fila in dt.Rows)
            {
                BE.Cronograma clase = new BE.Cronograma();
                clase.IdActividad = Convert.ToInt32(fila["idActividad"]);
                clase.Actividad = fila["Actividad"].ToString();
                clase.IdHorario = Convert.ToInt32(fila["idHorario"]);
                clase.DiaSemana = fila["diaSemana"].ToString();
                clase.HoraInicio = (TimeSpan)fila["horaInicio"];
                clase.CupoMaximo = Convert.ToInt32(fila["cupoMaximo"]);
                lista.Add(clase);
            }
            return lista;
        }
    }
}
