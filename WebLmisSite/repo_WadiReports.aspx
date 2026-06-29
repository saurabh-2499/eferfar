<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="repo_WadiReports.aspx.cs" Inherits="WadiReports" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <script type="text/javascript">
     function openreport() {

            window.open("repo_rptSurveyold.aspx");
            window.open("repo_rptSurveynew.aspx");
            window.open("repo_rptSurveyoldnc.aspx");
            window.open("repo_rptSurveynewnc.aspx");
          //  window.open("repo_rptSurveyoldvillage.aspx");

     }
             </script>

       <asp:Panel ID="pnlmut" runat="server">
        <div class="clear_br"></div>
        <div align="left">
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblmutno" runat="server" Text="फेरफार क्रमांक :"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:TextBox ID="txtmutno" runat="server" ></asp:TextBox>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;

             <asp:Button ID="Button1" runat="server" Text="अहवाल" OnClick="btnchange_Click"   />
        </div>
            


    </asp:Panel>

   

</asp:Content>

