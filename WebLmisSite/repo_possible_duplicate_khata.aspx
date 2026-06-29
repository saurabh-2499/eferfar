<%@ Page Language="C#" AutoEventWireup="true" Async="true"  CodeFile="repo_possible_duplicate_khata.aspx.cs" Inherits="repo_possible_duplicate_khata" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>संभाव्य डुप्लिकेट खात्यांचा अहवाल</title>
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
        <br />
        <br />
        <asp:Button ID="btnupdate" runat="server" OnClick ="btnupdate_Click" Text="UPDATE" OnClientClick ="updateConfirmation();" Height ="30px" Width ="79px" Font-Names ="Sakal Marathi" />
    </form>
</body>
</html>
