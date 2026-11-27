using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_Actividad
    {
        Accesos acceso = Accesos.Instancia;
        public int AltaActividad(BE.Actividad actividad)
        {
            int FA = 0;
            SqlParameter[] parametros= new SqlParameter[1];
            parametros[0] = new SqlParameter("@nombre",actividad.Nombre);
            FA= acceso.Escribir("AltaActividad",parametros);
            return FA;
        }
        public int BajaActividad(BE.Actividad actividad)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idActividad", actividad.IdActividad);
            FA = acceso.Escribir("BajaActividad", parametros);
            return FA;
        }
        public int ModificarActividad(BE.Actividad actividad)
        {
            int FA = 0;
            SqlParameter[] parametros=new SqlParameter[2];
            parametros[0] = new SqlParameter("@idActividad",actividad.IdActividad);
            parametros[1] = new SqlParameter("@nombre", actividad.Nombre);
            FA = acceso.Escribir("ModificarActividad", parametros);
            return FA;
        }
        public List<BE.Actividad> ListarActividad()
        {
            List<BE.Actividad> Lista = new List<BE.Actividad>();
            DataTable dt = acceso.Leer("select idActividad, nombre from Actividad", null, CommandType.Text);

            foreach(DataRow fila in dt.Rows)
            {
                BE.Actividad actividad= new BE.Actividad();
                actividad.IdActividad=(int)fila["idActividad"];
                actividad.Nombre = (string)fila["nombre"];
                Lista.Add(actividad);
            }
            return Lista;
        }
    }
}
