<%@ Page Language="C#" MasterPageFile="InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="notice_pgNotice9.aspx.cs" Inherits="pgNotice9" Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."    %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<%@ OutputCache Location="None" VaryByParam="None" %>   
    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">        
    <a id="MainContent" name="MainContent"></a>
    <div id="page_header">
        </div>
    <asp:Panel ID="pnlTransaction" runat="server" ScrollBars="Both" CssClass="bs_pnl" Height="500px">
        <asp:GridView ID="gvTransaction" runat="server" AutoGenerateColumns="False" PageSize="15"
            ShowFooter="True" OnSelectedIndexChanging="gvTransaction_SelectedIndexChanging"
            CssClass="grid_dark">
            <PagerSettings LastPageText="Last" />
            <Columns>
                <asp:CommandField ShowSelectButton="True" SelectText="निवडा " />
                <asp:TemplateField HeaderText="censuscode" Visible="False">
                    <ItemTemplate>
                        <asp:Label ID="lblvillagecode" runat="server" Text='<%# Bind("censuscode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="गावांचे नांव" Visible="False">
                    <ItemTemplate>
                        <asp:Label ID="lblvillagename" runat="server" Text='<%# Bind("village_name") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="फेरफार क्रं. - दिनांक">
                    <ItemTemplate>
                        <asp:Label ID="lbldocnoyear" runat="server" Text='<%# Bind("docnoyear") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="फ़ेरफ़ाराचे नाव">
                    <ItemTemplate>
                        <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("mut_name") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lbltype" runat="server" Text='<%# Bind("mut_type") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:CommandField ShowDeleteButton="True" Visible="False" DeleteText="डाउनलोड" HeaderText="डाउनलोड">
                    <HeaderStyle Font-Size="Small" HorizontalAlign="Center" />
                    <ItemStyle Font-Size="Small" HorizontalAlign="Center" />
                </asp:CommandField>
                <asp:CommandField EditText="अपलोड" HeaderText="अपलोड" Visible="False" ShowEditButton="True">
                    <HeaderStyle Font-Size="Small" HorizontalAlign="Center" />
                    <ItemStyle Font-Size="Small" HorizontalAlign="Center" />
                </asp:CommandField>
            </Columns>
            <FooterStyle CssClass="gridfooter" />
            <PagerStyle CssClass="gridpager" />
            <SelectedRowStyle CssClass="gridselectdrow" />
            <HeaderStyle CssClass="gridheader" />
            <RowStyle CssClass="gridrow" />
        </asp:GridView>
           <asp:TextBox ID="txtdeal" runat="server" Visible="False" CssClass="form_txt"></asp:TextBox>
    </asp:Panel>  
    <asp:HiddenField ID="hfVillageName" runat="server" />
    <asp:HiddenField ID="hfCcode" runat="server" />
    <asp:HiddenField ID="hdfDiscticCode" runat="server" />
    <asp:HiddenField ID="hdfTalukacode" runat="server" />
    <asp:HiddenField ID="hdfMuttype" runat="server" />
    <asp:HiddenField ID="hfmutno" runat="server" />

             <asp:HiddenField ID="hf" runat="server" />
            <asp:HiddenField ID="hfyd" runat="server" />
            <asp:HiddenField ID="hfdate" runat="server" />
            <asp:HiddenField ID="hf_file" runat="server" />
            <asp:HiddenField ID="hfname" runat="server" />
            <asp:HiddenField ID="hfcrdnm" runat="server" />

           

    
</asp:Content>
