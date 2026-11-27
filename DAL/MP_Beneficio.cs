using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_Beneficio
    {
        Accesos acceso = Accesos.Instancia;

        public int AltaBeneficio(BE.Beneficio beneficio)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[3];
            parametros[0] = new SqlParameter("@descripcion", beneficio.Descripcion);
            parametros[1] = new SqlParameter("@comercio", beneficio.Comercio);
            parametros[2] = new SqlParameter("@descuento", beneficio.Descuento);
            FA = acceso.Escribir("AltaBeneficio", parametros);
            return FA;
        }

        public int BajaBeneficio(BE.Beneficio beneficio)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idBeneficio", beneficio.IdBeneficio);
            FA = acceso.Escribir("BajaBeneficio", parametros);
            return FA;
        }

        public int ModificarBeneficio(BE.Beneficio beneficio)
        {
            int FA = 0;
            SqlParameter[] parametros = new SqlParameter[4];
            parametros[0] = new SqlParameter("@idBeneficio", beneficio.IdBeneficio);
            parametros[1] = new SqlParameter("@descripcion", beneficio.Descripcion);
            parametros[2] = new SqlParameter("@comercio", beneficio.Comercio);
            parametros[3] = new SqlParameter("@descuento", beneficio.Descuento);
            FA = acceso.Escribir("ModificarBeneficio", parametros);
            return FA;
        }

        public List<BE.Beneficio> ListarBeneficio()
        {
            List<BE.Beneficio> lista = new List<BE.Beneficio>();
            DataTable dt = acceso.Leer("select idBeneficio, descripcion, comercio, descuento from Beneficio", null, CommandType.Text);

            foreach (DataRow fila in dt.Rows)
            {
                lista.Add(MapearBeneficio(fila));
            }
            return lista;
        }

        internal static BE.Beneficio MapearBeneficio(DataRow fila)
        {
            BE.Beneficio beneficio = new BE.Beneficio();
            beneficio.IdBeneficio = Convert.ToInt32(fila["idBeneficio"]);
            beneficio.Descripcion = fila["descripcion"].ToString();
            beneficio.Comercio = fila["comercio"].ToString();
            beneficio.Descuento = Convert.ToDecimal(fila["descuento"]);
            return beneficio;
        }
    }
}
