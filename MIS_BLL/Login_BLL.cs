using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MIS_DLL;
using MIS_DLL.Inventory;
using System.Data;

namespace MIS_BLL
{
    public class Login_BLL
    {
        Login_DLL Login_DLL = new Login_DLL();
        public DataTable select_UserDetails(DBcontainer dc)
        {
            return Login_DLL.select_UserDetails(dc);
        }

    }
}