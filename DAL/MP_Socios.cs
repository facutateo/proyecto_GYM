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
            SqlParameter[] parametros = new SqlParameter[9];
            parametros[0] = new SqlParameter("@nombre", socio.Nombre);
            parametros[1] = new SqlParameter("@apellido", socio.Apellido);
            parametros[2] = new SqlParameter("@genero", socio.Genero); 
            parametros[3] = new SqlParameter("@edad", socio.Edad);
            parametros[4] = new SqlParameter("@DNI", socio.DNI);
            parametros[5] = new SqlParameter("@celular", socio.Celular);
            parametros[6] = new SqlParameter("@mail", socio.Mail.Address);
            parametros[7] = new SqlParameter("@fechaAlta", socio.FechaAlta.Date);
            parametros[8] = new SqlParameter("@estado", socio.Estado);

            FA = acceso.Escribir("AltaSocio", parametros);

            return FA;
            
        }

        public int BajaSocio(BE.Socio socio)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idSocio", socio.IdSocio);
            FA = acceso.Escribir("BajaSocio", parametros);
            return FA;
        }
        

    }
}
