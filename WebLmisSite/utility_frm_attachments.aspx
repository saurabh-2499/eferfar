<%@ Page Language="C#" AutoEventWireup="true" CodeFile="utility_frm_attachments.aspx.cs" Inherits="frm_attachments" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript">
        function openInNewTab() {
            window.document.forms[0].target = '_blank';
            setTimeout(function () { window.document.forms[0].target = ''; }, 0);
        }
</script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <asp:GridView ID="gdvWarasNames" runat="server" BorderColor="Black" BorderStyle="Solid" BorderWidth="2px" CellPadding="4" CellSpacing="2" CssClass="dgvHeader"  OnSelectedIndexChanged="gdvWarasNames_SelectedIndexChanged" ScrollBars="Auto" SelectedIndex="0" Width="1177px">
            <Columns>
                                            <%--<asp:CommandField HeaderText="Select"   ShowSelectButton="True" />--%>
                                            <asp:TemplateField HeaderText="निवडा" >
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnSelect" runat="server" CommandName="Select" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" OnClientClick="openInNewTab()" Font-Bold="True" >
                                                       फाईल  पहा
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                </asp:TemplateField>
                
            </Columns>
            <FooterStyle CssClass="gridfooter" />
            <PagerStyle CssClass="gridpager" />
            <SelectedRowStyle CssClass="gridselectdrow" />
            <HeaderStyle BackColor="#404040" BorderColor="#404040" CssClass="gridheader" ForeColor="White" />
            <RowStyle CssClass="gridrow" />
        </asp:GridView>
    
    </div>
    </form>
</body>
</html>