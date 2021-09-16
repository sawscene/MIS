using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace MIS_DLL.Inventory
{
    public class UnitTable_DLL
    {
        DBconnection DCON = new DBconnection();
        public void Insert_UnitTable(DBcontainer dc)
        {
            SqlConnection con = DCON.GetConnection();
            con.Open();
            SqlCommand cmd = DCON.GetProcedure("sp_insert_UnitTable", con);
            cmd.Parameters.AddWithValue("@Unit_Name", dc.Unit_Name);
            //cmd.Parameters.AddWithValue("@Name", dc.Name);
            //cmd.Parameters.AddWithValue("@UserName", dc.UserName);
            //cmd.Parameters.AddWithValue("@Password", dc.Password);
            //cmd.Parameters.AddWithValue("@Email", dc.Email);
            //cmd.Parameters.AddWithValue("@Phone", dc.Phone);
            //cmd.Parameters.AddWithValue("@Status", dc.Status);
            cmd.ExecuteNonQuery();
        }
        public void Update_UnitTable(DBcontainer dc)
        {
            SqlConnection con = DCON.GetConnection();
            con.Open();
            SqlCommand cmd = DCON.GetProcedure("sp_Update_UnitTable",con);
            cmd.Parameters.AddWithValue("@Unit_Name", dc.Unit_Name);
            cmd.Parameters.AddWithValue("Unit_Id", dc.Unit_Id);
            cmd.ExecuteNonQuery();
        }
        public void Delete_UnitTable(DBcontainer dc)
        {
            SqlConnection con = DCON.GetConnection();
            con.Open();
            SqlCommand cmd = DCON.GetProcedure("sp_Delete_UnitTable", con);
            cmd.Parameters.AddWithValue("@Unit", dc.Unit_Name);
            cmd.ExecuteNonQuery();
        }
    }
}