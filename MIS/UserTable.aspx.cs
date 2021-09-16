using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MIS_DLL;
using MIS_DLL.Inventory;
using MIS_BLL;
using MIS_BLL.Inventory;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace MIS
{
    public partial class UserTable : System.Web.UI.Page
    {
        DBconnection DCON = new DBconnection();
        DBcontainer dc = new DBcontainer();
        UserTable_BLL UserTable_BLL = new UserTable_BLL();
        SqlCommand cmd = new SqlCommand();
        DataTable dt = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                bindReport();
                btnUpdate.Enabled = false;
            }
        }
        public void bindReport()
        {

            
            SqlConnection con = DCON.GetConnection();
            con.Open();
            cmd = DCON.GetProcedure("sp_select_UserTable", con);
            cmd.ExecuteNonQuery();
            dt = DCON.GetDataTable(cmd);
            gvUserTable.DataSource = dt;
            gvUserTable.DataBind();
        }

        public void clear()
        {
            txtFName.Text = "";
            txtUName.Text = "";
            txtPassword.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtStatus.Text = "";
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (txtFName.Text == "" || txtUName.Text == "" || txtPassword.Text == "" || txtPhone.Text == "" || txtEmail.Text == "")
            {
                lblMsg.Text = "Fill every Details!!!!";
            }
            else
            {
                dc.Name = txtFName.Text;
                dc.UserName = txtUName.Text;
                dc.Password = txtPassword.Text;
                dc.Phone = txtPhone.Text;
                dc.Email = txtEmail.Text;
                dc.Status = txtStatus.Text;
                UserTable_BLL.Insert_UserTable(dc);
                lblMsg.Text = "Saved Successfuly :)";
                bindReport();
                clear();
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            dc.U_Id = Int32.Parse(ViewState["U_IdView"].ToString());
            dc.Name = txtFName.Text;
            dc.UserName = txtUName.Text;
            dc.Password = txtPassword.Text;
            dc.Phone = txtPhone.Text;
            dc.Email = txtEmail.Text;
            dc.Status = txtStatus.Text;
            UserTable_BLL.Update_UserTable(dc);
            lblMsg.Text = "Updated Successfully :)";
            btnUpdate.Enabled = true;
            bindReport();
            clear();
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            if (txtUId.Text == "")
            {
                lblMsg.Text = "Enter Valid User ID";
            }
            else
            {
                dc.U_Id = Int32.Parse(txtUId.Text);
                UserTable_BLL.Delete_UserTable(dc);
                lblMsg.Text = "Deleted Successfully";
                bindReport();
                clear();
            }
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            ViewState["U_IdView"] = row.Cells[0].Text;
            txtFName.Text = row.Cells[1].Text;
            txtUName.Text = row.Cells[2].Text;
            txtPassword.Text = row.Cells[3].Text;
            txtEmail.Text = row.Cells[4].Text;
            txtPhone.Text = row.Cells[5].Text;
            txtStatus.Text = row.Cells[6].Text;
            btnSave.Enabled = false;
            btnUpdate.Enabled = true;
        }
    }
}