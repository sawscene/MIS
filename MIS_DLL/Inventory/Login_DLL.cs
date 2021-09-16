using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace MIS_DLL.Inventory
{
    public class Login_DLL
    {
        DBconnection DCON = new DBconnection();
        public DataTable select_UserDetails(DBcontainer dc)
        {
            DataTable dt = new DataTable();
            SqlConnection con = DCON.GetConnection();
            con.Open();
            SqlCommand cmd = DCON.GetProcedure("sp_user_details", con);
            cmd.ExecuteNonQuery();
            dt = DCON.GetDataTable(cmd);
            return dt;
        }
    }
}