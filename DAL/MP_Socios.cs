using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_Socios
    {
        Accesos acceso = new Accesos();

        public int AltaSocio(BE.Socio socio)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[10];
            parametros[0] = new SqlParameter("@idSocio", socio.IDSocio);
            parametros[1] = new SqlParameter("@nombre", socio.Nombre);
            parametros[2] = new SqlParameter("@apellido", socio.Apellido);
            parametros[3] = new SqlParameter("@genero", socio.Genero); 
            parametros[4] = new SqlParameter("@edad", socio.Edad);
            parametros[5] = new SqlParameter("@DNI", socio.DNI);
            parametros[6] = new SqlParameter("@celular", socio.Celular);
            parametros[7] = new SqlParameter("@mail", socio.Mail.Address);
            parametros[8] = new SqlParameter("@fechaAlta", socio.FechaAlta.Date);
            parametros[9] = new SqlParameter("@estado", socio.Estado);

            FA = acceso.Escribir("AltaSocio", parametros);

            return FA;
            
        }

        public int BajaSocio(BE.Socio socio)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idSocio", socio.IDSocio);
            FA = acceso.Escribir("BajaSocio", parametros);
            return FA;
        }
    }
}
