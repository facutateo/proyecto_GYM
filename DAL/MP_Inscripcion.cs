using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_Inscripcion
    {
        Accesos acceso = Accesos.Instancia;

        public int AltaInscripcion(BE.Inscripcion inscripcion)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[4];
            parametros[0] = new SqlParameter("@idSocio", inscripcion.IdSocio);
            parametros[1] = new SqlParameter("@idHorario", inscripcion.IdHorario);
            parametros[2] = new SqlParameter("@idActividad", inscripcion.IdActividad);
            parametros[3] = new SqlParameter("@fecha", inscripcion.Fecha.Date);
            FA = acceso.Escribir("AltaInscripcion", parametros);
            return FA;
        }

        public int BajaInscripcion(BE.Inscripcion inscripcion)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idInscripcion", inscripcion.IdInscripcion);
            FA = acceso.Escribir("BajaInscripcion", parametros);
            return FA;
        }

        public int ModificarInscripcion(BE.Inscripcion inscripcion)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[5];
            parametros[0] = new SqlParameter("@idInscripcion", inscripcion.IdInscripcion);
            parametros[1] = new SqlParameter("@idSocio", inscripcion.IdSocio);
            parametros[2] = new SqlParameter("@idHorario", inscripcion.IdHorario);
            parametros[3] = new SqlParameter("@idActividad", inscripcion.IdActividad);
            parametros[4] = new SqlParameter("@fecha", inscripcion.Fecha.Date);
            // El SP en la base se llama asi (con el error de tipeo)
            FA = acceso.Escribir("ModificiarInscripcion", parametros);
            return FA;
        }

        public List<BE.Inscripcion> ListarInscripcion()
        {
            List<BE.Inscripcion> lista = new List<BE.Inscripcion>();
            DataTable dt = acceso.Leer("select idInscripcion, idSocio, idHorario, idActividad, fecha from Inscripcion", null, CommandType.Text);

            foreach (DataRow fila in dt.Rows)
            {
                BE.Inscripcion inscripcion = new BE.Inscripcion();
                inscripcion.IdInscripcion = Convert.ToInt32(fila["idInscripcion"]);
                inscripcion.IdSocio = Convert.ToInt32(fila["idSocio"]);
                inscripcion.IdHorario = Convert.ToInt32(fila["idHorario"]);
                inscripcion.IdActividad = Convert.ToInt32(fila["idActividad"]);
                inscripcion.Fecha = (DateTime)fila["fecha"];
                lista.Add(inscripcion);
            }
            return lista;
        }

        public int ContarInscriptos(int idHorario, DateTime fecha)
        {
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@idHorario", idHorario);
            parametros[1] = new SqlParameter("@fecha", fecha.Date);
            DataTable dt = acceso.Leer("ContarInscriptos", parametros, CommandType.StoredProcedure);
            return Convert.ToInt32(dt.Rows[0]["cantidad"]);
        }
    }
}
