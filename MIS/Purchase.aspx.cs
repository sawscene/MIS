using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MIS_BLL;
using MIS_BLL.Inventory;
using MIS_DLL;
using MIS_DLL.Inventory;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


namespace MIS
{
    public partial class Purchase : System.Web.UI.Page
    {
        DBconnection DCON = new DBconnection();
        SqlCommand cmd = new SqlCommand();
        DataTable dt = new DataTable();
        Purchase_BLL Purchase_BLL = new Purchase_BLL();
        DBcontainer dc = new DBcontainer();
        public void bindReport()
        {


            SqlConnection con = DCON.GetConnection();
            con.Open();
            cmd = DCON.GetProcedure("sp_select_Purchase", con);
            cmd.ExecuteNonQuery();
            dt = DCON.GetDataTable(cmd);
            gvPurchase.DataSource = dt;
            gvPurchase.DataBind();
        }
        public void clear()
        {
            txtPurchaseID.Text = "";
            txtProductID.Text = "";
            txtUserID.Text = "";
            txtQuantity.Text = "";
            txtRate.Text = "";
            txtTotal.Text = "";
            txtDiscount.Text = "";
            txtDate.Text = "";
            txtUnitID.Text = "";
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
            {
                bindReport();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (txtUserID.Text == "" || txtUnitID.Text == "" || txtQuantity.Text == "" || txtRate.Text == "" || txtTotal.Text == "" || txtDate.Text == "" || txtProductID.Text==""||txtDiscount.Text=="")
            {
                lblMsg.Text = "Fill every Details!!!!";
            }
            else
            {
                dc.U_Id = Int32.Parse(txtUserID.Text);
                dc.Unit_Id = Int32.Parse(txtUnitID.Text);
                dc.ProductPurchase_Id = Int32.Parse(txtProductID.Text);
                dc.Quantity = Decimal.Parse(txtQuantity.Text);
                dc.Rate = Decimal.Parse(txtRate.Text);
                dc.Discount = Decimal.Parse(txtDiscount.Text);
                dc.Total = Decimal.Parse(txtTotal.Text);
                dc.Date = DateTime.Parse(txtDate.Text);
                Purchase_BLL.Insert_Purchase(dc);
                lblMsg.Text = "Saved Successfuly :)";
                bindReport();
                clear();
            }
        }
    }
}