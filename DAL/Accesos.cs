using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class Accesos
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cmd;

        public void Conectar() 
        {
            cn.ConnectionString = @"Server = TU_SERVIDOR; Database = Gimnasio; User Id = TU_USUARIO; Password = TU_CLAVE; TrustServerCertificate = True;";
            cn.Open();
        }
        public void Desconectar() 
        {
            cn.Close();
            cn.Dispose();
        }

        public int Escribir(string query, SqlParameter[] parametros) 
        {
            try
            {
                Conectar();
                int fa = 0;
                cmd =  new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = query;

                cmd.Parameters.AddRange(parametros);
                fa = cmd.ExecuteNonQuery();
                return fa;

            }
            catch (Exception ex)
            {

                throw;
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
            catch (Exception ex)
            {

                throw;
            }
            finally
            {
                Desconectar();
            }
        }
    }
}
