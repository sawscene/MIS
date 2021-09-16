using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MIS_DLL.Inventory;
using MIS_DLL;

namespace MIS_BLL.Inventory
{
    public class UnitTable_BLL
    {
        UnitTable_DLL UnitTable_DLL = new UnitTable_DLL();
        public void Insert_UnitTable(DBcontainer dc)
        {
            UnitTable_DLL.Insert_UnitTable(dc);
        }
        public void Update_UnitTable(DBcontainer dc)
        {
            UnitTable_DLL.Update_UnitTable(dc);
        }
        public void Delete_UnitTable(DBcontainer dc)
        {
            UnitTable_DLL.Delete_UnitTable(dc);
        }
    }
}