<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="MIS.Dashboard" %>

<!DOCTYPE html>  
  
<html xmlns="http://www.w3.org/1999/xhtml">  
<head runat="server">  
    <title>c# corner</title>  
    <link href="my.css" rel="stylesheet" />  
    <%--<asp:ContentPlaceHolder ID="head" runat="server">  --%>
    </asp:ContentPlaceHolder>  
</head>  
<body>  
    <!DOCTYPE html>  
    <form id="form1" runat="server">  
      
<html>  
<head>  
    <title>my layout</title>  
    <link rel="stylesheet" type="text/css" href="my.css" />  
</head>  
<body>  
<header id="header">  
<h1>Inventory Management System</h1>  
</header>  
<nav id="nav">  
    <ul>  
        <li><a href="UserTable.aspx">UserTable</a></li>  
        <li><a href="Product.aspx">Product</a></li>  
        <li><a href="Purchase.aspx">Purchase</a></li>  
        <li><a href="Sales.aspx">Sales</a></li>      
    </ul>  
</nav>  
    <div id="con">  
    </div>  
  
  
<footer id="footer">  
    copyright @c# corner  
</footer>  
</body>  
</html>  
      
    </form>  
</body>  
</html>