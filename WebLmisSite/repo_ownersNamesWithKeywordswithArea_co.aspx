<%@ Page Title="" Language="C#" MasterPageFile="~/circlemaster.master" AutoEventWireup="true" CodeFile="repo_ownersNamesWithKeywordswithArea_co.aspx.cs" Inherits="repo_surveyNoReservedByTah" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="clear_br"></div>

     <div class="ROW">
        &nbsp;&nbsp;&nbsp;<asp:ImageButton ID="btnExportToExcel" runat="server" Height="52px" ImageUrl="~/Image/excel.png" OnClick="btnExportToExcel_Click" Width="50px" />
    </div>

    <div class="row"  >
        <center>
        <asp:Label ID="lblreport" runat="server" Text=" " Width="94%"></asp:Label>
            </center>
    </div>
    <div class="clear_br"></div>
</asp:Content>

