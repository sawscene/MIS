using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace MIS_DLL.Inventory
{
    public class UserTable_DLL
    {
        DBconnection DCON = new DBconnection();
        public void Insert_UserTable(DBcontainer dc)
        {
            SqlConnection con = DCON.GetConnection();
            con.Open();
            SqlCommand cmd = DCON.GetProcedure("sp_insert_UserTable", con);
           // cmd.Parameters.AddWithValue("@U_Id", dc.U_Id);
            cmd.Parameters.AddWithValue("@Name", dc.Name);
            cmd.Parameters.AddWithValue("@UserName", dc.UserName);
            cmd.Parameters.AddWithValue("@Password", dc.Password);
            cmd.Parameters.AddWithValue("@Email", dc.Email);
            cmd.Parameters.AddWithValue("@Phone", dc.Phone);
            cmd.Parameters.AddWithValue("@Status", dc.Status);
            cmd.ExecuteNonQuery();
        }
       
        public void Update_UserTable(DBcontainer dc)
        {
            SqlConnection con = DCON.GetConnection();
            con.Open();
            SqlCommand cmd = DCON.GetProcedure("sp_update_UserTable", con);
            cmd.Parameters.AddWithValue("@U_Id", dc.U_Id);
            cmd.Parameters.AddWithValue("@Name", dc.Name);
            cmd.Parameters.AddWithValue("@UserName", dc.UserName);
            cmd.Parameters.AddWithValue("@Password", dc.Password);
            cmd.Parameters.AddWithValue("@Email", dc.Email);
            cmd.Parameters.AddWithValue("@Phone", dc.Phone);
            cmd.Parameters.AddWithValue("@Status", dc.Status);
            cmd.ExecuteNonQuery();
        }
        public void Delete_UserTable(DBcontainer dc)
        {
            SqlConnection con = DCON.GetConnection();
            con.Open();
            SqlCommand cmd = DCON.GetProcedure("sp_delete_UserTable", con);
            cmd.Parameters.AddWithValue("@U_Id", dc.U_Id);
            cmd.ExecuteNonQuery();
        }
    }
}