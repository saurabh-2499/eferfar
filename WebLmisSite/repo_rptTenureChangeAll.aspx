<%@ Page Language="C#" AutoEventWireup="true" Async="true"  CodeFile="repo_rptTenureChangeAll.aspx.cs" Inherits="rptTenureChangeAll" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>१क च्या जमीनींची यादी</title>
    <style type="text/css" charset="utf-8">
        @media print {
   thead {display: table-header-group;}
   tbody (display: table-footer-group;)
}
</style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
     <asp:Label ID="lbl_error" runat="server" ForeColor="Red" Font-Names="Sakal Marathi"></asp:Label>
     <asp:HiddenField ID="hfDatabaseName" runat="server" />
        <asp:HiddenField ID="hfSchemaName" runat="server" />
        <asp:HiddenField ID="hfccode" runat="server" />
    </div>
    </form>
</body>
</html>
