using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace MIS_DLL.Inventory
{
    

    public class SignUp_DLL
    {
        DBconnection DCON = new DBconnection();

        public void Insert_User(DBcontainer dc)
        {

            SqlConnection con = DCON.GetConnection();
            con.Open();
            SqlCommand cmd = DCON.GetProcedure("sp_Insert_User", con);
            cmd.Parameters.AddWithValue("@UserName", dc.UserName);
            cmd.Parameters.AddWithValue("@Password", dc.Password);
            cmd.Parameters.AddWithValue("@City", dc.City);
            cmd.Parameters.AddWithValue("@Gender", dc.Gender);
            cmd.Parameters.AddWithValue("@Mail", dc.Email);
            cmd.ExecuteNonQuery();
        }
    }
}