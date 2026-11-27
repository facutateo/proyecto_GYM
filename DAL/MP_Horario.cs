using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_Horario
    {
        Accesos acceso = Accesos.Instancia;

        public int AltaHorario(BE.Horario horario)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[3];
            parametros[0] = new SqlParameter("@diaSemana", horario.DiaSemana);
            parametros[1] = new SqlParameter("@horaInicio", horario.HoraInicio);
            parametros[2] = new SqlParameter("@cupoMaximo", horario.CupoMaximo);
            FA = acceso.Escribir("AltaHorario", parametros);
            return FA;
        }

        public int BajaHorario(BE.Horario horario)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idHorario", horario.IdHorario);
            FA = acceso.Escribir("BajaHorario", parametros);
            return FA;
        }

        public int ModificarHorario(BE.Horario horario)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[4];
            parametros[0] = new SqlParameter("@idHorario", horario.IdHorario);
            parametros[1] = new SqlParameter("@diaSemana", horario.DiaSemana);
            parametros[2] = new SqlParameter("@horaInicio", horario.HoraInicio);
            parametros[3] = new SqlParameter("@cupoMaximo", horario.CupoMaximo);
            FA = acceso.Escribir("ModificarHorario", parametros);
            return FA;
        }

        public List<BE.Horario> ListarHorario()
        {
            List<BE.Horario> lista = new List<BE.Horario>();
            DataTable dt = acceso.Leer("select idHorario, diaSemana, horaInicio, cupoMaximo from Horario", null, CommandType.Text);

            foreach (DataRow fila in dt.Rows)
            {
                lista.Add(MapearHorario(fila));
            }
            return lista;
        }

        internal static BE.Horario MapearHorario(DataRow fila)
        {
            BE.Horario horario = new BE.Horario();
            horario.IdHorario = Convert.ToInt32(fila["idHorario"]);
            horario.DiaSemana = fila["diaSemana"].ToString();
            horario.HoraInicio = (TimeSpan)fila["horaInicio"];
            horario.CupoMaximo = Convert.ToInt32(fila["cupoMaximo"]);
            return horario;
        }
    }
}
