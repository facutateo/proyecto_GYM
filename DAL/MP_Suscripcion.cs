using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using BE;


namespace DAL
{
    public class MP_Suscripcion
    {
        Accesos acceso= Accesos.Instancia;
        public int AltaSuscripcion(BE.Suscripcion suscripcion)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[6];
            parametros[0] = new SqlParameter("@idSocio", suscripcion.IdSocio);
            parametros[1] = new SqlParameter("@idPlan", suscripcion.IdPlan);
            parametros[2] = new SqlParameter("@fechaInicio", suscripcion.FechaInicio);
            parametros[3] = new SqlParameter("@fechaVencimiento", suscripcion.FechaVencimiento);
            parametros[4] = new SqlParameter("@modalidadPago", suscripcion.ModalidadPago);
            parametros[5] = new SqlParameter("@estado", suscripcion.Estado);
            FA = acceso.Escribir("AltaSuscripcion", parametros);
            return FA;
        }
        
        public int BajaSuscripcion(BE.Suscripcion suscripcion)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idSuscripcion", suscripcion.IdSuscripcion);
            FA = acceso.Escribir("BajaSuscripcion", parametros);
            return FA;
        }

        public int ModificarSuscripcion(BE.Suscripcion suscripcion)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[7];
            parametros[0] = new SqlParameter("@idSuscripcion", suscripcion.IdSuscripcion);
            parametros[1] = new SqlParameter("@idSocio", suscripcion.IdSocio);
            parametros[2] = new SqlParameter("@idPlan", suscripcion.IdPlan);
            parametros[3] = new SqlParameter("@fechaInicio", suscripcion.FechaInicio);
            parametros[4] = new SqlParameter("@fechaVencimiento", suscripcion.FechaVencimiento);
            parametros[5] = new SqlParameter("@modalidadPago", suscripcion.ModalidadPago);
            parametros[6] = new SqlParameter("@estado", suscripcion.Estado);
            FA = acceso.Escribir("ModificarSuscripcion", parametros);
            return FA;
        }

        public List<BE.Suscripcion> ListarSuscripcion(int idSocio)
        {
            List<BE.Suscripcion> Lista = new List<BE.Suscripcion>();
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idSocio", idSocio);
            DataTable dt = acceso.Leer("ListarSuscripcion", parametros,CommandType.StoredProcedure);

            foreach(DataRow fila in dt.Rows)
            {
                BE.Suscripcion suscripcion = new BE.Suscripcion();
                suscripcion.IdSuscripcion = Convert.ToInt32(fila["idSuscripcion"]);
                suscripcion.IdSocio = idSocio; // el SP ListarSuscripcion no devuelve idSocio
                suscripcion.IdPlan = Convert.ToInt32(fila["idPlan"]);
                suscripcion.FechaInicio = (DateTime)fila["fechaInicio"];
                suscripcion.FechaVencimiento = (DateTime)fila["fechaVencimiento"];
                suscripcion.ModalidadPago = fila["modalidadPago"].ToString();
                suscripcion.Estado = (bool)fila["estado"];
                Lista.Add(suscripcion);
            }
            return Lista;
        }
    }
}
