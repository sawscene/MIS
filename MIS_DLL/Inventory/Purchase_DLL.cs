using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


namespace MIS_DLL.Inventory
{
    
    public class Purchase_DLL
    {
        DBconnection DCON = new DBconnection();
        public void Insert_Purchase(DBcontainer dc)
        {
            SqlConnection con = DCON.GetConnection();
            con.Open();
            SqlCommand cmd = DCON.GetProcedure("sp_Insert_Purchase", con);
            cmd.Parameters.AddWithValue("@Purchase_Id", dc.Purchase_Id);
            cmd.Parameters.AddWithValue("@Product_Id", dc.ProductPurchase_Id);
            cmd.Parameters.AddWithValue("@User_ID", dc.U_Id);
            cmd.Parameters.AddWithValue("@Quantity", dc.Quantity);
            cmd.Parameters.AddWithValue("@Rate", dc.Rate);
            cmd.Parameters.AddWithValue("@Discount", dc.Discount);
            cmd.Parameters.AddWithValue("@Total", dc.Total);
            cmd.Parameters.AddWithValue("@Date", dc.Date);
            cmd.Parameters.AddWithValue("@Unit_ID", dc.Unit_Id);
            cmd.ExecuteNonQuery();
        }
    }
}