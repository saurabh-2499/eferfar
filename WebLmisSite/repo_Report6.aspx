<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="repo_Report6.aspx.cs" Inherits="Report6" Title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="text-align:center" >
        <asp:Button ID="btnMutationRegister" runat="server" OnClick="btnMutationRegister_Click"
        Text="पूर्ण गावाचे फेरफार रेजीस्टर" CssClass="form_lbl" />
        <br />
        <br />
                    <asp:Label ID="Label38" runat="server" CssClass="LabelFont" Font-Bold="True" Font-Size="Large" Height="34px" Text="फेरफार क्र. पासून" Width="162px"></asp:Label>
                &nbsp;<asp:TextBox ID="txtmutnofrom" runat="server" Font-Size="Large" Width="110px"></asp:TextBox>
                &nbsp;
                    <asp:Label ID="Label39" runat="server" CssClass="LabelFont" Font-Bold="True" Font-Size="Large" Height="34px" Text="फेरफार क्र. पर्यंत" Width="148px"></asp:Label>
                    <asp:TextBox ID="txtmutnoto" runat="server" Font-Size="Large" Width="111px"></asp:TextBox>
                &nbsp;
                    <asp:Button ID="btnRangeWise8a" runat="server" CssClass="LabelFont" Text="गावाचे फेरफार रेजीस्टर (Range wise)" Font-Bold="True" Font-Size="Large" Width="317px" OnClick="btnRangeWise8a_Click"/>
    <br />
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

