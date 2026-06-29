<%@ Page Language="C#" AutoEventWireup="true" Async="true"  CodeFile="repo_pgmut_register.aspx.cs" Inherits="pgmut_register" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>गाव नमुना सहा</title>
    <style type="text/css" charset="utf-8">
        @media print {
   thead {display: table-header-group;}
            tbody {
                display: table-footer-group;
            }
}
</style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
         <asp:Image ID="btnPrint" runat="server" Height="34px" ImageUrl="~/Image/print.JPG" onclick="PopUpWindow()" Visible="False" Width="46px" />
                    &nbsp;<br /> &nbsp;&nbsp;&nbsp;<asp:ImageButton ID="btnExportToExcel" runat="server" Height="52px" ImageUrl="~/Image/excel.png" OnClick="btnExportToExcel_Click" Width="50px" />
              
        </div>
        <asp:Label ID="lblMsg" runat="server"></asp:Label>
    </form>
</body>
</html>
