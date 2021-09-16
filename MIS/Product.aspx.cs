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
    public partial class Product : System.Web.UI.Page
    {
        DBconnection DCON = new DBconnection();
        DBcontainer dc = new DBcontainer();
        Product_BLL Product_BLL = new Product_BLL();
        SqlCommand cmd = new SqlCommand();
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();
        double Quantity = 0;
        double Rate = 0;
        double Total = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                bindReport();
                List();
            }
            ddlUid.Items.Insert(0, new ListItem("--Select Item--", "0"));
        }
        public void List()
        {
            SqlConnection con = DCON.GetConnection();
            con.Open();
            cmd = DCON.GetQuery("select * from UnitTable", con);
            cmd.CommandType = CommandType.Text;
            DataTable dt = new DataTable();
            
            dt = DCON.GetDataTable(cmd);
                ddlUid.DataTextField = "Unit_Name";
                ddlUid.DataValueField = "Unit_ID";
                ddlUid.DataSource = dt;
                ddlUid.DataBind();
        


            //SqlConnection con = DCON.GetConnection();
            //con.Open();
            //cmd = DCON.GetProcedure("sp_select_Product", con);
            //cmd.ExecuteNonQuery();
            //dt = DCON.GetDataTable(cmd);
            //gvProduct.DataSource = dt;
            //gvProduct.DataBind();
        }
        public void bindReport()
        {
            SqlConnection con = DCON.GetConnection();
            con.Open();
            cmd = DCON.GetProcedure("sp_select_Product", con);
            cmd.ExecuteNonQuery();
            dt = DCON.GetDataTable(cmd);
            gvProduct.DataSource = dt;
            gvProduct.DataBind();
        }
        public void clear()
        {
           
            
            txtProductName.Text = "";
            txtQuantity.Text = "";
            txtRate.Text = "";
            txtTotal.Text = "";
            txtDate.Text = "";
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (txtProductName.Text == "" || txtQuantity.Text == "" || txtRate.Text == ""||txtTotal.Text==""||txtDate.Text=="")
            {
                lblMsg.Text = "Fill every Details!!!!";
            }
            else
            {
                //dc.User_Id = Convert.ToInt32(Session["U_Id"].ToString());
                dc.Product_Name = txtProductName.Text;
                dc.Quantity = Decimal.Parse(txtQuantity.Text);
                dc.Rate = Decimal.Parse(txtRate.Text);
                dc.Total = Decimal.Parse(txtTotal.Text);
                dc.Date = DateTime.Parse(txtDate.Text);
                Product_BLL.Insert_Product(dc);
                lblMsg.Text = "Saved Successfuly :)";
                bindReport();
                clear();
            }
        }

        protected void btnUpd_Click(object sender, EventArgs e)
        {
            
            //dc.U_Id = Int32.Parse(txtUser_Id.Text);
            dc.Product_Name = txtProductName.Text;
            dc.Quantity = Decimal.Parse(txtQuantity.Text);
            dc.Rate = Decimal.Parse(txtRate.Text);
            dc.Total = Decimal.Parse(txtTotal.Text);
            dc.Date = DateTime.Parse(txtDate.Text);
            Product_BLL.Update_Product(dc);
            lblMsg.Text = "Update Successfuly :)";
            bindReport();
            clear();
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            if (txtProductName.Text == "")
            {
                lblMsg.Text = "Enter Valid Product Name";
            }
            else
            {
                //dc.Product_Id = Int32.Parse(txtProduct_Id.Text);
                Product_BLL.Delete_Product(dc);
                lblMsg.Text = "Deleted Successfully";
                bindReport();
                clear();
            }
        }
        public void calculate()
        {

            if (txtQuantity.Text != "")
            {
                Quantity = Convert.ToDouble(txtQuantity.Text);
            }

            if (txtRate.Text != "")
            {
                Rate = Convert.ToDouble(txtRate.Text);
            }

            Total = Quantity * Rate;
            txtTotal.Text = Total.ToString();
        }

        protected void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            calculate();
        }

        protected void txtRate_TextChanged(object sender, EventArgs e)
        {
            calculate();
        }

    }
}