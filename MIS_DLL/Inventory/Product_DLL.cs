using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace MIS_DLL.Inventory
{

    public class Product_DLL
    {
        DBconnection DCON = new DBconnection();
        public void Insert_Product(DBcontainer dc)
        {

            SqlConnection con = DCON.GetConnection();
            con.Open();
            SqlCommand cmd = DCON.GetProcedure("sp_insert_Product", con);
            cmd.Parameters.AddWithValue("@User_Id", dc.U_Id);
            cmd.Parameters.AddWithValue("@Product_Name", dc.Product_Name);
            cmd.Parameters.AddWithValue("@Quantity", dc.Quantity);
            cmd.Parameters.AddWithValue("@Rate", dc.Rate);
            cmd.Parameters.AddWithValue("@Total", dc.Total);
            cmd.Parameters.AddWithValue("@Unit_Date", dc.Date);
            cmd.Parameters.AddWithValue("@Unit_Id", dc.Unit_Id);
            cmd.ExecuteNonQuery();
        }

        public void Update_Product(DBcontainer dc)
        {

            SqlConnection con = DCON.GetConnection();
            con.Open();
            SqlCommand cmd = DCON.GetProcedure("sp_update_Product", con);
            cmd.Parameters.AddWithValue("@Product_Id", dc.Product_Id);
            cmd.Parameters.AddWithValue("@User_Id", dc.U_Id);
            cmd.Parameters.AddWithValue("@Product_Name", dc.Product_Name);
            cmd.Parameters.AddWithValue("@Quantity", dc.Quantity);
            cmd.Parameters.AddWithValue("@Rate", dc.Rate);
            cmd.Parameters.AddWithValue("@Total", dc.Total);
            cmd.Parameters.AddWithValue("@Unit_Date", dc.Date);
            cmd.Parameters.AddWithValue("@Unit_Id", dc.Unit_Id);
            cmd.ExecuteNonQuery();
        }
        public void Delete_Product(DBcontainer dc)
        {
            SqlConnection con = DCON.GetConnection();
            con.Open();
            SqlCommand cmd = DCON.GetProcedure("sp_Delete_Product", con);
            cmd.Parameters.AddWithValue("@Product_Id", dc.Product_Id);
            cmd.ExecuteNonQuery();
        }
    }
}