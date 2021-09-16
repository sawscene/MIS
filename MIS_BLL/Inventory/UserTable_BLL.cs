using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MIS_DLL;
using MIS_DLL.Inventory;

namespace MIS_BLL.Inventory
{
    public class UserTable_BLL
    {
        UserTable_DLL UserTable_DLL = new UserTable_DLL();
        public void Insert_UserTable(DBcontainer dc)
        {
            UserTable_DLL.Insert_UserTable(dc);
        }
        public void Update_UserTable(DBcontainer dc)
        {
            UserTable_DLL.Update_UserTable(dc);
        }
        public void Delete_UserTable(DBcontainer dc)
        {
            UserTable_DLL.Delete_UserTable(dc);
        }
    }
}