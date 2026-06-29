<%@ Page  Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true" CodeFile="pgViewUplodedNotice.aspx.cs" Inherits="pgViewUplodedNotice" Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::." %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ OutputCache Location="None" VaryByParam="None" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
   <%-- <script type="text/javascript">
        function openFile(link) {
            var filePath = link.getAttribute("href");
            window.open(filePath, "_blank");
        }
    </script>--%>
  <br />
    <br />
              <center> <asp:Label ID="Label4" runat="server" Text="फेरफार क्रमांक निवडा" cssclass="form_lblhead"></asp:Label>&nbsp;&nbsp;
                  <asp:DropDownList ID="drdnMutno" runat="server" Enabled="true" AutoPostBack="True"  OnSelectedIndexChanged="drdnMutno_SelectedIndexChanged"  TabIndex="3" CssClass="form_drptxt">  </asp:DropDownList></center><br />
                        <asp:Label ID="lblerrormsg" runat="server" CssClass="form_lbl_red_s"></asp:Label><br />
                <div class="row">
                <asp:Panel ID="pnlNoticeUploadedDetails" runat="server" Style="width: 100%" Width="100%">
                    <asp:GridView ID="grdNoticeUploadedDetails" runat="server" AllowPaging="True" AutoGenerateColumns="False" CellPadding="0" CellSpacing="1" PageSize="5" ShowFooter="True"  TabIndex="9" CssClass="grid" OnPageIndexChanging="grdNoticeUploadedDetails_PageIndexChanging">
                      <PagerSettings FirstPageText="First" LastPageText="Last" />
                        <Columns>                                                
                            <asp:TemplateField HeaderText="Check" Visible="False">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkCheck" runat="server" Enabled="false" Text="Check" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="प्रथम नांव">
                                <ItemTemplate>
                                    <asp:Label ID="lblfnm" runat="server" Text='<%# Bind("firstname") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="वडील/पतीचे नांव">
                                <ItemTemplate>
                                    <asp:Label ID="lblmnm" runat="server" Text='<%# Bind("middlename") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="आडनांव">
                                <ItemTemplate>
                                    <asp:Label ID="lbllnm" runat="server" Text='<%# Bind("surname") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="पत्ता" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lbladdress" runat="server" Text='<%# Bind("address") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="पिनकोड" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblpincode" runat="server" Text='<%# Bind("pincode") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="खाता क्रमांक" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblkno" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="अपलोड केलेली नोटिस" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblfilenm" runat="server" Text='<%# Bind("file_name") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="अपलोड केलेली नोटिस पहाणे">
                                <ItemTemplate>
<%--                                   <asp:LinkButton ID="lnkOpen" runat="server" Text="Open File"  CommandArgument='<%# Eval("file_path") %>' OnClientClick="openFile(this); return false;"></asp:LinkButton>--%>
     <%--                              <asp:HyperLink ID="lnkView" runat="server" NavigateUrl='<%# Eval("file_path") %>' Target="_blank"   Text="View" />--%>
                                   <asp:LinkButton ID="LinkButton1" runat="server" Text="View"  CommandName="DownloadFile" CommandArgument='<%# Eval("file_path") %>' OnCommand="LinkButton1_Command" /> &nbsp;&nbsp;&nbsp;&nbsp;
                                   <asp:LinkButton ID="lnkDownload" runat="server" Text="Download"  CommandName="DownloadFile" CommandArgument='<%# Eval("file_path") %>' OnCommand="DownloadFile_Command" />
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

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>       
            </ContentTemplate>
          </asp:UpdatePanel>
         <asp:HiddenField ID="hf" runat="server" />
            <asp:HiddenField ID="hfyd" runat="server" />
            <asp:HiddenField ID="hfdate" runat="server" />
            <asp:HiddenField ID="hf_file" runat="server" />
            <asp:HiddenField ID="hfname" runat="server" />
            <asp:HiddenField ID="hfcrdnm" runat="server" />
            <asp:HiddenField ID="hfVillageName" runat="server" />
            <asp:HiddenField ID="hdfMutationSroTh" runat="server" />
         <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
                    <ProgressTemplate>                                               
                   <div id="blur" >
               
                         <asp:Panel ID="PanelProgress" runat="server" CssClass="PanelPopUp" Style="left: 42%;  position: absolute; top: 35%" Width="300" Height="100">
                             <br />
                                         <img src="Image/process.gif"   width="200px" height="300px"/>
                         <br />
                         <br />
                        <br />
                        
                    </asp:Panel> 
                       </div>                          
                    </ProgressTemplate>
                </asp:UpdateProgress> 

</asp:Content>

