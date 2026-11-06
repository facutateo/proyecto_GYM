using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{

    public class MP_Servicios
    {
        Accesos acceso = Accesos.Instancia;

        public int AltaServicio(BE.Servicio servicio)
        {
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@nombre", servicio.Nombre);

            return acceso.Escribir("AltaServicio", parametros);

        }

        public int BajaServicio(int idServicio)
        {
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idServicio", idServicio);

            return acceso.Escribir("BajaServicio", parametros);
        }

        public int ModificarServicio(BE.Servicio servicio) 
        {
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@idServicio", servicio.IdServicio);
            parametros[1] = new SqlParameter("@nombre", servicio.Nombre);

            return acceso.Escribir("ModificarServicio", parametros);
        }

        public List<BE.Servicio> ListarServicio()
        {
            List<BE.Servicio> lista = new List<BE.Servicio>();
            DataTable dt = acceso.Leer("select idServicio, nombre from Servicio", null, CommandType.Text);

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
