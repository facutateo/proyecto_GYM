using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Accesos
    {
        SqlConnection cn;
        SqlCommand cmd;
        private Accesos() 
        {
            cn = new SqlConnection(@"Server = TU_SERVIDOR; Database = Gimnasio; User Id = TU_USUARIO; Password = TU_CLAVE; TrustServerCertificate = True;");
        }

        private static Accesos instancia;

        public static Accesos Instancia
        {
            get { if (instancia == null) 
                { 
                    instancia = new Accesos();
                }
                return instancia;
            }
        }

        public void Conectar() 
        {
            if (cn.State != ConnectionState.Open)
            {
                cn.Open();
            }
        }
        public void Desconectar() 
        {
            if (cn.State != ConnectionState.Closed)
            {
                cn.Close();
            }
        }

        public int Escribir(string query, SqlParameter[] parametros) 
        {
            SqlTransaction transaction = null;
            try
            {
                Conectar();
                int fa = 0;
                cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.Transaction = cn.BeginTransaction();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = query;
                cmd.Parameters.AddRange(parametros);
                transaction = cmd.Transaction;
                fa = cmd.ExecuteNonQuery();
                transaction.Commit();
                return fa;
            }
            catch
            {
                transaction?.Rollback();
                return 0;
            }
            finally
            {
                Desconectar();
            }
                
        }

        public DataTable Leer(string query, SqlParameter[] parametros)
        {
            DataTable dt = new DataTable();
            try
            {
                Conectar();
                cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = query;

                if (parametros != null)
                {
                    cmd.Parameters.AddRange(parametros);
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                return dt;
            }
            catch
            {
                dt.Clear();
                return dt;
            }
            finally
            {
                Desconectar();
            }
        }
    }
}
