using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MIS_DLL.Inventory;
using MIS_DLL;


namespace MIS_BLL.Inventory
{
    public class Product_BLL
    {
        Product_DLL product_DLL = new Product_DLL();
        public void Insert_Product(DBcontainer dc)
        {
            product_DLL.Insert_Product(dc);
        }
        public void Update_Product(DBcontainer dc)
        {
            product_DLL.Update_Product(dc);
        }
        public void Delete_Product(DBcontainer dc)
        {
            product_DLL.Delete_Product(dc);
        }
    }
}
