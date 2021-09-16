<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SignUp.aspx.cs" Inherits="MIS.SignUp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table class="auto-style1">  
                <tr>  
                    <td class="auto-style2">Name :</td>  
                    <td>  
                        <asp:TextBox ID="txtName" runat="server"></asp:TextBox>  
                    &nbsp;  
                    </td>  
  
               </tr>  
                <tr>  
                    <td class="auto-style2">Password</td>  
                     <td> <asp:TextBox ID="txtPass" runat="server" TextMode="Password"></asp:TextBox></td>  
                </tr>  
                <tr>  
                    <td class="auto-style2">Confirm Password</td>  
                    <td>  
                        <asp:TextBox ID="txtConfirmPass" runat="server" TextMode="Password"></asp:TextBox>  
                    </td>  
                </tr>  
                <tr>  
                    <td class="auto-style2">City</td>  
                    <td>  
                        <asp:DropDownList ID="ddlCity" runat="server">  
                            <asp:ListItem Text="Select City" Value="select" Selected="True"></asp:ListItem>  
                            <asp:ListItem Text="Kathmandu" Value="Kathmandu"></asp:ListItem>  
                            <asp:ListItem Text="Bhaktapur" Value="Bhaktapur"></asp:ListItem>  
                            <asp:ListItem Text="Lalitpur" Value="Lalitpur"></asp:ListItem>  
                        </asp:DropDownList>  
                    </td>  
                </tr>  
                <tr>  
                    <td class="auto-style2">Gender</td>  
                    <td>  
                        <asp:RadioButtonList ID="rbnGender" runat="server">  
                            <asp:ListItem>Male</asp:ListItem>  
                            <asp:ListItem>Female</asp:ListItem>  
                        </asp:RadioButtonList>  
                    </td>  
               </tr>  
                <tr>  
                    <td class="auto-style2">Mail</td>  
                    <td>  
                        <asp:TextBox ID="txtMail" runat="server"></asp:TextBox>  
                    </td>  
                </tr>  
                <tr>  
                    <td class="auto-style2">  
                        <asp:Button ID="btnSignUp" runat="server" Text="SignUp" OnClick="btnSignUp_Click" />  
                    </td>  
                </tr>  
                <tr>  
                    <td class="auto-style2">  
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;<asp:Label ID="lblMsg" runat="server"></asp:Label>
                    </td>  
                </tr>  
                <tr>  
                    <td class="auto-style2">  
                        &nbsp;</td>  
                </tr>  
                <tr>  
                    <td class="auto-style2">  
                        &nbsp;</td>  
                </tr>  
            </table>
        </div>
    </form>
</body>
</html>
