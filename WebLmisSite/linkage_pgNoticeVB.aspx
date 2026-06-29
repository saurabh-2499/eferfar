<%@ Page Language="VB" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="linkage_pgNoticeVB.aspx.vb" Inherits="pgNoticeVB" Title="फेरफार नोंदवही" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
    <script type="text/javascript">

  // Get the instance of PageRequestManager.
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        // Add initializeRequest and endRequest
        prm.add_initializeRequest(prm_InitializeRequest);
        prm.add_endRequest(prm_EndRequest);

        // Called when async postback begins
        function prm_InitializeRequest(sender, args) {
            // get the divImage and set it to visible
            var panelProg = $get('divImage');
            panelProg.style.display = '';
            // reset label text
            var lbl = $get('<%= lblMessage.ClientID%>');
       lbl.innerHTML = 'Loading......';

       // Disable button that caused a postback
       //$get(args._postBackElement.id).disabled = true;
   }

   // Called when async postback ends
   function prm_EndRequest(sender, args) {
       // get the divImage and hide it again
       var panelProg = $get('divImage');
       panelProg.style.display = 'none';

       // Enable button that caused a postback
      // $get(sender._postBackSettings.sourceElement.id).disabled = false;
   }
    </script>
    <a id="MainContent" name="MainContent"></a>
    <div class="printdiv">
        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Image/print.jpg" CssClass="printbtn" />
    </div>
    <asp:Panel ID="printPanel" runat="server">
        <%--<div id="page_header">
            &nbsp;</div>--%>
        <div class="row">
            <center>
                <asp:Button ID="btnhelp" runat="server" OnClick="btnhelp_Click" TabIndex="3" Text="मदत"
                    ToolTip="मदत" CssClass="form_lbl" Visible="False" />
                <asp:Button ID="btnPrint" runat="server" OnClick="btnPrint_Click" Text="नोटीस तयार करा"
                    ToolTip="नोटीस तयार करा" CssClass="form_lbl" Visible="False" /></center>
        </div>
        <%--<div class="clear_br">
        </div>--%>
        <div class="row">
            <%-- <div style="float:left;width:20%">--%>
                 &nbsp;<asp:Label ID="lblMessage" runat="server" CssClass="form_lbl_B_med"></asp:Label><%--</div>--%>
        </div>
        <center>
            <asp:Button ID="btnNotice9" runat="server" Text="नमुना ९ ची नोटीस दाखवा" CssClass="form_lbl" Visible="False" />
            <asp:Button ID="btnSign" runat="server" Text="नमुना ९ च्या पी.ड़ी.एफ़ वर सही करा" CssClass="form_lbl" Visible="False" />
            <asp:Button ID="btnFerfarMahiti" runat="server" Text="फेरफार माहिती" Visible="False" />&nbsp;
            <asp:Button ID="btn712Pramane" runat="server" Text="फेरफार माहिती ७/१२ प्रमाणे" Visible="False" />
            <asp:Button ID="btnFerfarRegister" runat="server" Text="फ़ेरफ़ार रजिस्टर" Visible="False" />
            <asp:Button ID="Button1" runat="server" Text="tapshil" Visible="False" /></center>
        <center>
            &nbsp;</center>
        <div class="row">
            <asp:Panel ID="Panel1" runat="server">
                <asp:GridView ID="gvTransaction" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    CellSpacing="1"
                    PageSize="15" ShowFooter="True" CssClass="grid">
                    <PagerSettings LastPageText="Last" />
                    <Columns>
                        <asp:CommandField ShowSelectButton="True" SelectText="निवडा"></asp:CommandField>
                        <asp:TemplateField HeaderText="क्रं." Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblNumber" runat="server" Text="*"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="गावाचे नाव">
                            <ItemTemplate>
                                <asp:Label ID="lblvillagename" runat="server" Text='<%# Bind("village_name") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="दस्त क्रमांक/वर्षे">
                            <ItemTemplate>
                                <asp:Label ID="lbldocnoyear" runat="server" Text='<%# Bind("docnoyear") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblsurveyno" runat="server" Text='<%# Bind("surveyno") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="7/12 सर्व्हे क्रमांक" Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblsurveynoror" runat="server" Text='<%# Bind("surveynoror") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblarea" runat="server" Text='<%# Bind("area") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ccode" Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblcensuscode" runat="server" Text='<%# Bind("censuscode") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="mutationno" Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblmutationno" runat="server" Text='<%# Bind("mutationno") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="mut_type" Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblmuttype" runat="server" Text='<%# Bind("mut_type") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="sro_code" Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblSroCode" runat="server" Text='<%# Bind("loginid")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="uniquedocnumber" Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblUniqueDocNumber" runat="server" Text='<%# Bind("uniquedocnumber")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
            </asp:Panel>
        </div>
        <div class="clear_br">
            <asp:TextBox ID="txtdata" ReadOnly="True" runat="server" Width="801px"></asp:TextBox><br />
        </div>
        <div class="clear_br">
        </div>
        <center>
            <%--<cr:crystalreportviewer id="ReportViewer1" Visible="false" runat="server" hascrystallogo="False"
                reportsourceid="CrystalReportSource1" displaygrouptree="False" enabledatabaselogonprompt="False"
                hasdrillupbutton="False" hastogglegrouptreebutton="False" hasviewlist="False"
                class="crystalreport"></cr:crystalreportviewer>
            <cr:crystalreportsource id="CrystalReportSource1" runat="server">
                        <Report FileName="Report\NoticeIXTH.rpt">
                        </Report>
                    </cr:crystalreportsource>--%>
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="0px" Height="0px" ShowPageNavigationControls="false" ShowExportControls="false" ShowDocumentMapButton="false" ShowPrintButton="false" ShowToolBar="false" ShowRefreshButton="false">
            </rsweb:ReportViewer>
            &nbsp;<asp:TextBox ID="txtdeal" runat="server" Visible="False"></asp:TextBox>
        </center>
        <asp:HiddenField ID="hfdocno" runat="server" />
        <asp:HiddenField ID="hfdocyear" runat="server" />
        <asp:HiddenField ID="hfMutno" runat="server" />
        <asp:HiddenField ID="hfMutType" runat="server" />
        <asp:HiddenField ID="hfDistrictCode" runat="server" />
        <asp:HiddenField ID="hfDatabaseName" runat="server" />
        <asp:HiddenField ID="hfschemaname" runat="server" />
        <asp:HiddenField ID="hfvillageccode" runat="server" />
        <asp:HiddenField ID="hfTalukaCode" runat="server" />
        <asp:HiddenField ID="hfSignature" runat="server" />
        <asp:HiddenField ID="hfUniqueDocNumber" runat="server" />
    </asp:Panel>

    <div id="divImage" style="display: none">
                         <div id="blur">

                <asp:Panel ID="Panel2" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
              
                        <img alt="" src="Image/process.gif"  width="200px" height="300px" />
                     <asp:Label ID="lblText" runat="server" Font-Bold="true" ForeColor="White" Font-Size="Medium" Text=""></asp:Label>
                    </asp:Panel>
            </div>
                    <%--</div>--%> 
             </ContentTemplate>
       
    </asp:UpdatePanel>
</asp:Content>
