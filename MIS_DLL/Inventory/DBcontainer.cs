using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MIS_DLL
{
    public class DBcontainer
    {
        public int U_Id { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Status { get; set; }

        //UNITTABLE
        public int Unit_Id { get; set; }
        public string Unit_Name { get; set; }

        //PRODUCT

        public int Product_Id { get; set; }
        public string Product_Name { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal Total { get; set; }
        public DateTime Date { get; set; }
        

        //PURCHASE
        public int Purchase_Id { get; set; }
        public decimal Discount { get; set; }
        public int ProductPurchase_Id { get; set; }

        //UserDetails
        public int User_Id { get; set; }
        public string Gender { get; set; }
        public string City { get; set; }





    }
}