using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using MIS_DLL;
using MIS_BLL;
using MIS_BLL.Inventory;

namespace MIS
{
    public partial class UnitTable : System.Web.UI.Page
    {
        DBconnection DCON = new DBconnection();
        DBcontainer dc = new DBcontainer();
        UnitTable_BLL UnitTable_BLL = new UnitTable_BLL();
        SqlCommand cmd = new SqlCommand();
        DataTable dt = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                bindReport();
                btnUpd.Enabled = false;
            }
        }
        public void bindReport()
        {
            SqlConnection con = DCON.GetConnection();
            con.Open();
            cmd = DCON.GetProcedure("sp_select_UnitTable", con);
            cmd.ExecuteNonQuery();
            dt = DCON.GetDataTable(cmd);
            gvUnitTable.DataSource = dt;
            gvUnitTable.DataBind();
        }

        public void clear()
        {
           
            txtUnitName.Text = "";
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (txtUnitName.Text == "")
            {
                lblMsg.Text = "Please enter UnitName!!!!";
            }
            else {
                dc.Unit_Name = txtUnitName.Text;
                UnitTable_BLL.Insert_UnitTable(dc);
                lblMsg.Text = "Saved Successfully";
                bindReport();
                clear();
            }


        }

        protected void btnUpd_Click(object sender, EventArgs e)
        {

            dc.Unit_Name = txtUnitName.Text;
            UnitTable_BLL.Update_UnitTable(dc);
            lblMsg.Text = "Update Successfully";
            btnUpd.Enabled = true;
            bindReport();
            clear();

        }

        //protected void btnDel_Click(object sender, EventArgs e)
        //{
            
        //        dc.Unit_Name = txtUnitName.Text;
        //        UnitTable_BLL.Delete_UnitTable(dc);
        //        lblMsg.Text = "Delete Successfully";
        //        bindReport();
        //        clear();
            

        //}
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            ViewState["U_IdView"] = row.Cells[0].Text;
            txtUnitName.Text = row.Cells[1].Text;
            btnSave.Enabled = false;
            btnUpd.Enabled = true;
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            string Unit = row.Cells[1].Text;
            SqlConnection con = DCON.GetConnection();
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_Delete_UnitTable", con);
            cmd.Parameters.AddWithValue("@Unit", Unit);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.ExecuteNonQuery();
            bindReport();
            clear();
            lblMsg.Text = "Delete Successfully";
        }


    }
}