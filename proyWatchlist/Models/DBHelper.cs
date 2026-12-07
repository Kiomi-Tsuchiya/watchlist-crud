using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace proyWatchlist.Models
{
    public class DBHelper
    {

        static string cad_cnx =
            ConfigurationManager.ConnectionStrings["cn1"]
                                .ConnectionString;



        private static void PoblarParametros(
            SqlCommand comando,
            params object[] valores)
        {
            int indice = 0;
            SqlCommandBuilder.DeriveParameters(comando);
            foreach (SqlParameter prm in comando.Parameters)
            {
                if (prm.ParameterName == "@RETURN_VALUE")
                    continue;
                prm.Value = valores[indice] ?? DBNull.Value;
                indice++;
            }
        }

        public static SqlDataReader RetornaReader(
            string NombreSP, params object[] ValuesParams)
        {
            SqlConnection cnx = new SqlConnection(cad_cnx);
            SqlCommand cmd = new SqlCommand(NombreSP, cnx);
            cmd.CommandType = CommandType.StoredProcedure;
            cnx.Open();
            if (ValuesParams.Length > 0)
            {
                PoblarParametros(cmd, ValuesParams);
            }
            SqlDataReader dr = cmd.ExecuteReader(
                CommandBehavior.CloseConnection);
            return dr;
        }



        public static void EjecutaMantenimiento(string NombreSP, params object[] ValuesParams)
        {
            using (SqlConnection cnx = new SqlConnection(cad_cnx))
            using (SqlCommand cmd = new SqlCommand(NombreSP, cnx))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cnx.Open();
                if (ValuesParams.Length > 0)
                {
                    PoblarParametros(cmd, ValuesParams);
                }

                cmd.ExecuteNonQuery();
            }
        }
    }
}