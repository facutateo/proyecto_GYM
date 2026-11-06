using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_Factura
    {
        Accesos accesos = Accesos.Instancia;

        public int AltaFactura(BE.Factura factura)
        {
            int fa = 0;

            SqlParameter[] parametros = new SqlParameter[3];
            parametros[0] = new SqlParameter("@idSuscripcion", factura.IdSuscripcion);
            parametros[1] = new SqlParameter("@fechaPago", factura.FechaPago);
            parametros[2] = new SqlParameter("@monto", factura.Monto);

            fa = accesos.Escribir("AltaFactura", parametros);
            return fa;

        }

        public int BajaFactura(BE.Factura factura)
        {
            int fa = 0;
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idFactura", factura.IdFactura);

            fa = accesos.Escribir("BajaFactura", parametros);
            return fa;
        }

        public int ModificarFactura(BE.Factura factura) 
        {
            int fa = 0;
            SqlParameter[] parametros = new SqlParameter[4];
            parametros[0] = new SqlParameter("@idFactura", factura.IdFactura);
            parametros[1] = new SqlParameter("@idSuscripcion", factura.IdSuscripcion);
            parametros[2] = new SqlParameter("@fechaPago", factura.FechaPago);
            parametros[3] = new SqlParameter("@monto", factura.Monto);
            fa = accesos.Escribir("ModificarFactura", parametros);
            return fa;

        }

        public List<BE.Factura> ListarFactura(int idSuscripcion)
        {
            List<BE.Factura> lista = new List<BE.Factura>();
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@idSuscripcion", idSuscripcion);

            DataTable dt = accesos.Leer("ListarFactura", parametros,CommandType.StoredProcedure);
            foreach (DataRow fila in dt.Rows) 
            {
                BE.Factura factura = new BE.Factura();
                factura.IdFactura = (int)fila["idFactura"];
                factura.IdSuscripcion = (int)fila["idSuscripcion"];
                factura.FechaPago = (DateTime)fila["fechaPago"];
                factura.Monto = (decimal)fila["monto"];
                lista.Add(factura);
            }
            return lista;
        }

        public List<BE.Factura> ListarFacturasPorDni(string dni)
        {
            List<BE.Factura> list = new List<BE.Factura>();
            SqlParameter[] parametros = new SqlParameter[1];
            parametros[0] = new SqlParameter("@DNI", dni);

            DataTable dt = accesos.Leer("ListarFacturasPorSocio", parametros, CommandType.StoredProcedure);

            foreach(DataRow fila in dt.Rows)
            {
                BE.Factura factura = new BE.Factura();
                factura.IdFactura = (int)fila["idFactura"];
                factura.IdSuscripcion = (int)fila["idSuscripcion"];
                factura.FechaPago = (DateTime)fila["fechaPago"];
                factura.Monto = (decimal)fila["monto"];
                list.Add(factura);
            }
            return list;
        }
    }
}
