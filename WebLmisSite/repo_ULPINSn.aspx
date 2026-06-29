<%@ Page Language="C#" AutoEventWireup="true" CodeFile="repo_ULPINSn.aspx.cs" Inherits="repo_ULPINSn" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
      <form id="form1" runat="server">
    <div>
    
       
    
        <asp:ImageButton ID="btnExportToExcel" runat="server" Height="52px" ImageUrl="~/Image/excel.png" OnClick="btnExportToExcel_Click" Width="50px" />
    
       <asp:Button ID="btn_back" runat="server"  
            Text="मागे जा" Font-Names="Sakal Marathi" OnClick="btn_back_Click" />
    
    </div>
    </form>

     <asp:Label ID="lblreport" runat="server" Text=""></asp:Label>
</body>
</html>
