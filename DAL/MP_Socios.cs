using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_Socios
    {
        Accesos acceso = Accesos.Instancia;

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

        public int BajaSocio(string dni)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@DNI", dni);
            FA = acceso.Escribir("BajaSocio", parametros);
            return FA;
        }

        public int ModificarSocio(BE.Socio socio)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[9];
            parametros[0] = new SqlParameter("@idSocio", socio.IdSocio);
            parametros[1] = new SqlParameter("@nombre", socio.Nombre);
            parametros[2] = new SqlParameter("@apellido", socio.Apellido);
            parametros[3] = new SqlParameter("@genero", socio.Genero);
            parametros[4] = new SqlParameter("@edad", socio.Edad);
            parametros[5] = new SqlParameter("@DNI", socio.DNI);
            parametros[6] = new SqlParameter("@celular", socio.Celular);
            parametros[7] = new SqlParameter("@mail", socio.Mail.Address);
            parametros[8] = new SqlParameter("@estado", socio.Estado);
            FA = acceso.Escribir("ModificarSocio", parametros);
            return FA;

        }

        public List<BE.Socio> ListarSocios()
        {
            List<BE.Socio> lista = new List<BE.Socio>();
            DataTable dt = acceso.Leer("select idSocio,nombre,apellido,genero,edad,DNI,celular,mail,fechaAlta,estado from Socio", null,CommandType.Text);

            foreach (DataRow fila in dt.Rows)
            {
                BE.Socio socio = new BE.Socio();
                socio.IdSocio = Convert.ToInt32(fila["idSocio"]);
                socio.Nombre = fila["nombre"].ToString();
                socio.Apellido = fila["apellido"].ToString();
                socio.Genero = fila["genero"].ToString();
                socio.Edad = Convert.ToInt32(fila["edad"]);
                socio.DNI = fila["DNI"].ToString();
                socio.Celular = fila["celular"].ToString();          
                socio.Mail = new MailAddress(fila["mail"].ToString());    //ESTO FUNCIONA USANDO using Net.Mail arriba de todo
                socio.FechaAlta = (DateTime)fila["fechaAlta"];
                socio.Estado = (bool)fila["estado"];
                lista.Add(socio);
            }
            return lista;
        }

        public BE.Socio BuscarSocio(string dni)
        {
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@DNI", dni);

            DataTable dt = acceso.Leer("BuscarSocio", parametros,CommandType.StoredProcedure);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            DataRow fila = dt.Rows[0];
            BE.Socio socio = new BE.Socio();
            socio.IdSocio = Convert.ToInt32(fila["idSocio"]);
            socio.Nombre = fila["nombre"].ToString();
            socio.Apellido = fila["apellido"].ToString();
            socio.Genero = fila["genero"].ToString();
            socio.Edad = Convert.ToInt32(fila["edad"]);
            socio.DNI = fila["DNI"].ToString();
            socio.Celular = fila["celular"].ToString();
            socio.Mail = new MailAddress(fila["mail"].ToString());    
            socio.FechaAlta = (DateTime)fila["fechaAlta"];
            socio.Estado = (bool)fila["estado"];
            return socio;
        }

        public int RenovarSocio(int idSocio, DateTime nuevaFecha)
        {
            int fa = 0;
            SqlParameter[] parametros = new SqlParameter[2];
            parametros[0] = new SqlParameter("@idSocio", idSocio);
            parametros[1] = new SqlParameter("@fechaAlta", nuevaFecha);
            fa = acceso.Escribir("RenovarSocio", parametros);
            return fa;
        }
        
        public bool ExisteDNI(string dni)
        {
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@DNI", dni);
            DataTable dt = acceso.Leer("ExisteDniSocio", parametros, CommandType.StoredProcedure);
            return Convert.ToBoolean(dt.Rows[0]["Existe"]);
        }

    }
}
