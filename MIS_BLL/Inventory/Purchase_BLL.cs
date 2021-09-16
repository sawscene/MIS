using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MIS_DLL.Inventory;
using MIS_DLL;

namespace MIS_BLL.Inventory
{
    
    public class Purchase_BLL
    {
        Purchase_DLL Purchase_DLL = new Purchase_DLL();
        public void Insert_Purchase(DBcontainer dc)
        {
            Purchase_DLL.Insert_Purchase(dc);
        }
    }
}