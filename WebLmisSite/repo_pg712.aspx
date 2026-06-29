<%@ Page Language="VB" AutoEventWireup="true" CodeFile="repo_pg712.aspx.vb" Inherits="pg712" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=10.2.3600.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
      <script type="text/javascript" language="javascript">
          javascript: window.history.forward(1)
    </script>
    <title>Untitled Page</title>
    
      <style type="text/css" charset="utf-8">
          .form_lbl {}
      </style>
</head>
<body style="height: 276px">
    <form id="form1" runat="server">
         <div style="text-align:center; vertical-align:top"><asp:Button ID="btnOk" runat="server" Text="७/१२ योग्य आहे" CssClass="form_lbl" Visible="false" BackColor="#FFFF99" BorderColor="Aqua" Font-Bold="True" Font-Size="Medium" Height="50px" Width="150px" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Button ID="btnNotOk" runat="server" Text="७/१२ योग्य नाही" CssClass="form_lbl" Visible="false" BackColor="#FFFF99" BorderColor="Aqua" Font-Bold="True" Font-Size="Medium" Height="50px" Width="150px" /></div>
   
        <div style="" >
          <asp:Image ID="Img712" runat="server" />
          <asp:ScriptManager ID="scrptmhr1" runat="server"  AsyncPostBackTimeout="360"></asp:ScriptManager></div>
        <div>
        <asp:Label ID="lblmessage" runat="server"></asp:Label><br />
        <%-- <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true"
            Visible="False" />--%>&nbsp;
        <rsweb:ReportViewer ID="ReportViewer712" runat="server" Width="0px"  Height="0px"  ShowPageNavigationControls="false"  ShowExportControls="false" ShowDocumentMapButton="false" ShowPrintButton="false" ShowToolBar="false" ShowRefreshButton="false" ></rsweb:ReportViewer>


    </div>
        <div style="align-items:center;text-align:center">
            </div>
    </form>
</body>
</html>
