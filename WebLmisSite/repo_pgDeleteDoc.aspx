<%@ Page Language="C#" AutoEventWireup="true" Async="true"  CodeFile="repo_pgDeleteDoc.aspx.cs" Inherits="pgDeleteDoc" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">   
    <style type="text/css" charset="utf-8">
        
        .auto-style5 {
            text-align: center;
        }

        </style>
    <title>.::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::.</title>
</head>
<body>
    <form id="form1" runat="server">    
        <div>
            <asp:Label ID="lbl_error" runat="server" ForeColor="Red" Font-Names="Sakal Marathi"></asp:Label>
            <asp:HiddenField ID="hfDistrictCode" runat="server" />
            <asp:HiddenField ID="hfDatabaseName" runat="server" />
            <asp:HiddenField ID="hfTalukaCode" runat="server" />
            <asp:HiddenField ID="hfschemaname" runat="server" />
            <asp:HiddenField ID="hfvillageccode" runat="server" />
        </div>
    </form>
</body>
</html>
