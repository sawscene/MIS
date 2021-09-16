<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UnitTable.aspx.cs" Inherits="MIS.UnitTable" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            width: 114px;
        }
        .auto-style4 {
            width: 224px;
        }
        .auto-style5 {
            width: 313px;
        }
        .auto-style6 {
            width: 77px;
        }
        .auto-style7 {
            width: 77px;
            height: 26px;
        }
        .auto-style8 {
            width: 114px;
            height: 26px;
        }
        .auto-style9 {
            width: 224px;
            height: 26px;
        }
        .auto-style10 {
            width: 313px;
            height: 26px;
        }
        .auto-style11 {
            height: 26px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <table class="auto-style1">
            <tr>
                <td class="auto-style6">&nbsp;</td>
                <td class="auto-style2">&nbsp;</td>
                <td class="auto-style4">
                    &nbsp;</td>
                <td class="auto-style5">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style7"></td>
                <td class="auto-style8">Unit Name</td>
                <td class="auto-style9">
                    <asp:TextBox ID="txtUnitName" runat="server" Width="119px"></asp:TextBox>
                </td>
                <td class="auto-style10">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblMsg" runat="server"></asp:Label>
                    &nbsp;</td>
                <td class="auto-style11"></td>
            </tr>
            <tr>
                <td class="auto-style6">&nbsp;</td>
                <td class="auto-style2">&nbsp;</td>
                <td class="auto-style4">
                    <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Save" />
&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnUpd" runat="server" OnClick="btnUpd_Click" Text="Update" />
                &nbsp;&nbsp;&nbsp;
                    </td>
                <td class="auto-style5">
                    &nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style6">&nbsp;</td>
                <td class="auto-style2">&nbsp;</td>
                <td class="auto-style4">&nbsp;</td>
                <td class="auto-style5">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style6">&nbsp;</td>
                <td class="auto-style2">&nbsp;</td>
                <td class="auto-style4">
                    <asp:GridView ID="gvUnitTable" runat="server" AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField ConvertEmptyStringToNull="False" DataField="Unit_ID" HeaderText="Unit_ID" />
                            <asp:BoundField DataField="Unit_Name" HeaderText="Units" />
                            <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <asp:Button ID="btnEdit" runat="server" OnClick="btnEdit_Click" Text="Edit" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:Button ID="btnDelete" runat="server" OnClick="btnDelete_Click" Text="Delete" />
                                </ItemTemplate>
                                                           </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
                <td class="auto-style5">
                    &nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>
        <div>
        </div>
    </form>
</body>
</html>
