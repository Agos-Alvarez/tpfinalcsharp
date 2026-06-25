using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Npgsql;

namespace Nautilus.db
{
    /*
      clase que provee la interface con la Base de datos PostgreSQL
     */
    public class AccessDB
    {
        
        public static string CadenaConexion
        {
            get { return System.Configuration.ConfigurationManager.ConnectionStrings["pgsqlContext"].ConnectionString; }            
        }
        public static DataTable GetExecuteSQL(string sql, bool isTransaction = false)
        {
            DataSet ds = new DataSet();
            using (NpgsqlConnection conn = new NpgsqlConnection(CadenaConexion))
            {
                conn.Open();
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn);
                ds.Reset();
                da.Fill(ds);
            }
            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count == 0)
                    return null;
                return ds.Tables[0];
            }
            else
                return null;
        }
    }
}
