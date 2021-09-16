using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using MIS_DLL.Inventory;
using MIS_DLL;
using MIS_BLL.Inventory;
using MIS_BLL;

namespace MIS
{
    public partial class Login : System.Web.UI.Page
    {
        DBconnection DCON = new DBconnection();
        SqlCommand cmd = new SqlCommand();
        DBcontainer dc = new DBcontainer();
        DataTable dt = new DataTable();
        Login_BLL Login_BLL = new Login_BLL();


        protected void Page_Load(object sender, EventArgs e)
        {

        }



        protected void btnLogin_Click1(object sender, EventArgs e)
        {
            SqlConnection con = DCON.GetConnection();
            con.Open();
            cmd = DCON.GetProcedure("sp_user_details", con);
            dc.UserName = txtUser.Text;
            dc.Password = txtPass.Text;
            cmd.Parameters.AddWithValue("username", txtUser.Text);
            dt = DCON.GetDataTable(cmd);
            if(txtUser.Text=="" || txtPass.Text=="")
            {
                lblMsg.Text = "Enter UserName and Password";

            }
            else 
            {
                if (ddlSelectUser.SelectedIndex > -1)
                {
                    if (ddlSelectUser.SelectedValue.ToString() == "Admin")
                    {
                        if (txtUser.Text == "Sashin Ranjitkar" && txtPass.Text == "12345")
                        {
                            Response.Redirect("MasterHome.aspx");
                        }
                        else
                        {
                            lblMsg.Text = "If you are Admin,Enter the correct Id and Password";
                        }
                    }
                    else if(ddlSelectUser.SelectedValue.ToString()=="User")
                    {
                        string Id = dt.Rows[0]["ID"].ToString();
                        string UserName = dt.Rows[0]["UserName"].ToString();
                        string Password = dt.Rows[0]["Password"].ToString();
                        if ((UserName != "Sashin Ranjitkar") && (txtPass.Text == Password))
                        {
                            Session["UserName"] = UserName;
                            Response.Redirect("dashboard.aspx");
                        }
                        else
                        {
                            lblMsg.Text = "Enter Valid UserName and Password";
                        }
                    }


                else
                    {
                        lblMsg.Text = "Select a Role";
                    }
                }
            }
            //if (dt.Rows.Count > 0)
            //{
            //    string Id = dt.Rows[0]["ID"].ToString();
            //    string UserName = dt.Rows[0]["UserName"].ToString();
            //    string Password = dt.Rows[0]["Password"].ToString();

            //    if((txtUser.Text=="Sashin Ranjitkar") && (txtPass.Text=="12345"))
            //    {
            //        Session["UserName"] = UserName;
            //        Response.Redirect("SignUp.aspx");
            //    }
            //    else
            //    { 
            //         if ((UserName != "Sashin Ranjitkar") && (txtPass.Text==Password ))
            //         {
            //            Session["UserName"] = UserName;
            //             Response.Redirect("dashboard.aspx");
            //         }
            //         else
            //        {
            //            lblMsg.Text = "Enter Valid UserName and Password";
            //        }
            //    }

            //}
            //else
            //{
            //    lblMsg.Text = "You are not valid user";
            //}


        }

        
    }
}