using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MIS_DLL;
using MIS_BLL;
using System.Data;
using System.Data.SqlClient;
using MIS_BLL.Inventory;
using MIS_DLL.Inventory;

namespace MIS
{
    public partial class SignUp : System.Web.UI.Page
    {
        DBconnection DCON = new DBconnection();
        DBcontainer dc = new DBcontainer();
        SignUp_BLL SignUp_BLL = new SignUp_BLL();
        SqlCommand cmd = new SqlCommand();
        DataTable dt = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            SqlConnection con = DCON.GetConnection();
            con.Open();
            cmd = DCON.GetProcedure("sp_user_details", con);
            dc.UserName = txtName.Text;
            dc.Password = txtPass.Text;
            dc.City = ddlCity.SelectedValue;
            dc.Gender = rbnGender.SelectedValue;
            dc.Email = txtMail.Text;
            cmd.Parameters.AddWithValue("username", txtName.Text);
            dt = DCON.GetDataTable(cmd);
            if (dt.Rows.Count > 0)
            {
                lblMsg.Text = "User already exist";
            }
            else
            {                                           
                SqlCommand cmd = new SqlCommand("sp_Insert_User", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("username", txtName.Text);
                cmd.Parameters.AddWithValue("password", txtPass.Text);
                cmd.Parameters.AddWithValue("City", ddlCity.SelectedValue);
                cmd.Parameters.AddWithValue("Gender", rbnGender.SelectedValue);
                cmd.Parameters.AddWithValue("Mail", txtMail.Text);
                lblMsg.Text = "Successfully created";
                cmd.ExecuteNonQuery();
            }



        }
    }
}