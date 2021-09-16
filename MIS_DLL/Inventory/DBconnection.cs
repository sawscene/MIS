using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace MIS_DLL
{
    public class DBconnection
    {
        string Connection = ConfigurationManager.ConnectionStrings["DBCONNECTION"].ToString();
        public SqlConnection GetConnection()
        {
            SqlConnection con = new SqlConnection(Connection);
            return con;
        }
        public SqlCommand GetQuery(string query, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.CommandType = CommandType.Text;
            return cmd;
        }

        public SqlCommand GetProcedure(string procedure,SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(procedure, con);
            cmd.CommandType = CommandType.StoredProcedure;
            return cmd;
        }

        public DataTable GetDataTable( SqlCommand cmd)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            adp.Fill(dt);
            return dt;
        }
        public DataSet GetDataSet(SqlCommand cmd)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            adp.Fill(ds);
            return ds;
        }

    }
}