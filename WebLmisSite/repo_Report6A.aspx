<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="repo_Report6A.aspx.cs" Inherits="Report6A" Title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="text-align:center" >
        <asp:Label ID="btnMutationRegister" runat="server" 
        Text="विवादग्रस्त प्रकरणांची नोंदवही" CssClass="form_lbl" />
        <br />
        <br />
                 
    <asp:GridView ID="grd_mutation" runat="server" CssClass="grid" OnSelectedIndexChanged="grd_mutation_SelectedIndexChanged" Font-Names="Sakal Marathi">
        <Columns>
            <asp:CommandField SelectText="निवडा" ShowSelectButton="True" />
        </Columns>
      <FooterStyle CssClass="gridfooter" />
            <PagerStyle CssClass="gridpager" />
            <SelectedRowStyle CssClass="gridselectdrow" />
            <HeaderStyle CssClass="gridheader" />
            <RowStyle CssClass="gridrow" />
    </asp:GridView>
    </div>
    
</asp:Content>

