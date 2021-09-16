using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MIS_DLL;
using MIS_DLL.Inventory;

namespace MIS_BLL.Inventory
{
    public class SignUp_BLL
    {
        SignUp_DLL SignUp_DLL = new SignUp_DLL();
        public void Insert_User(DBcontainer dc)
        {
            SignUp_DLL.Insert_User(dc);
        }
    }
}