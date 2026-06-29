<%@ Page Title="" Language="C#" MasterPageFile="~/newmasterweblmis.master" AutoEventWireup="true" Async="true"  CodeFile="utility_pgMutationNoChange.aspx.cs" Inherits="pgMutationNoChange" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

 
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="clear"> </div>
    <div class="row">
        <asp:Label ID="Label8" runat="server" Text="फेरफार क्रमांक : " Font-Bold="true"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblMutNo" runat="server" Text="" Font-Bold="true" ForeColor="Purple"></asp:Label>&nbsp;&nbsp;
    <asp:Label ID="Label1" runat="server" Text="तहसिलदार : " Font-Bold="true"></asp:Label>&nbsp;&nbsp;<asp:TextBox ID="txtTahsildar" runat="server"></asp:TextBox>&nbsp;&nbsp;<asp:Label ID="Label3" runat="server" Text="यांचे कडील म. ज. म. १९६६ चे कलम १९९५ खालील " Font-Bold="true"></asp:Label>
    <asp:Label ID="Label2" runat="server" Text=" आदेश क्रमांक :" Font-Bold="true"></asp:Label>&nbsp;&nbsp;<asp:TextBox ID="txtAdeshNo" runat="server"></asp:TextBox>&nbsp;&nbsp;<asp:Label ID="Label4" runat="server" Text=" दिनांक :" Font-Bold="true" ></asp:Label>&nbsp;&nbsp;<asp:TextBox ID="txtDate" runat="server" Font-Bold="true" AutoPostBack="true"></asp:TextBox> 
          <img id="img1" src="Image/calender.jpg" alt="Text" />&nbsp;&nbsp;&nbsp;&nbsp;
      <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDate"
        PopupButtonID="img1" Format="dd/MM/yyyy" ></cc1:CalendarExtender> <asp:Label ID="Label5" runat="server" Text="प्रमाणे मौजे :" Font-Bold="true"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblVillage" runat="server" Text="   " ForeColor="Purple"></asp:Label>&nbsp;&nbsp;<asp:Label ID="Label6" runat="server" Text=" तालुका :" Font-Bold="True"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblTahsil" runat="server" Text="" Font-Bold="true"  ForeColor="Purple"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;  <asp:Label ID="Label7" runat="server" Text="या गावातील ई-फेरफार आज्ञावली सुरु करताना शेवटचा फेरफार क्रमांक चुकीचा नमुद केलेले आहेत. त्याच क्रमांकाचे जुने फेरफार हस्तलिखीत गा.नं.नं.६ मध्ये यापूर्वी नोंदविलेले असलेने या फेरफारांचे क्रमांक दुरुस्त करण्यात येत आहेत." Font-Bold="true"></asp:Label>&nbsp;&nbsp;&nbsp; <br />
      </div>
    <br />
     <center> <asp:Button ID="btnMutNoCorrect" runat="server" Text="फेरफार क्रमांकाची दुरुस्ती" OnClick="btnMutNoCorrect_Click" ToolTip="फेरफार क्रमांकाची दुरुस्ती करणे"></asp:Button> </center>
           <br />
     <DIV class="right_gridnew"><asp:Panel id="pnlOldBhogvatdar1" runat="server" CssClass="bhogvat_grdpnl" Height="300px" ScrollBars="Auto"><%--seema11--%>
                                <asp:GridView ID="gdvMutNo" runat="server" BorderWidth="1px" CssClass="grid"
                                    BorderStyle="None" AutoGenerateColumns="False" CellSpacing="3" TabIndex="1" Height="200px">
                                    <Columns>
                                       <asp:TemplateField HeaderText="अ.क्रमांक" >
                                            <ItemTemplate >
                                                <asp:Label ID="lblColumn1" runat="server" Enabled="false" Text='<%# Eval("sr_no") %>'
                                                    CssClass="form_lbl" ></asp:Label>
                                                <asp:TextBox ID="grd2text1" runat="server" Enabled="false" Text='<%# Eval("sr_no") %>'
                                                    Visible="false" CssClass="form_txt_85"></asp:TextBox>
                                            </ItemTemplate>
                                            <ItemStyle Width="1%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="जुने फेरफार क्रमांक">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn3" runat="server" Enabled="false" Text='<%# Eval("mut_no") %>'
                                                    CssClass="form_lbl"></asp:Label>
                                                <asp:TextBox ID="grd2text3" runat="server" Enabled="false" Text='<%# Eval("mut_no") %>'
                                                    Visible="false" CssClass="form_txt_85"></asp:TextBox>
                                            </ItemTemplate>
                                            <ItemStyle Width="7%" />
                                        </asp:TemplateField>
                                         <asp:TemplateField HeaderText="सुधारीत फेरफार क्रमांक">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn2" runat="server" Enabled="false" Text='<%# Eval("new_mut_no") %>'
                                                    CssClass="form_lbl"></asp:Label>
                                                <asp:TextBox ID="grd2text2" runat="server" Enabled="false" Text='<%# Eval("new_mut_no") %>'
                                                    Visible="false" CssClass="form_txt_85"></asp:TextBox>
                                            </ItemTemplate>
                                            <ItemStyle Width="7%" />
                                        </asp:TemplateField>

                                         <asp:TemplateField HeaderText="फेरफार रजिस्टर उतारा " >
                                            <ItemTemplate>
                                                <asp:Button ID="btnVI" runat="server" Text="फेरफार रजिस्टर उतारा पहा / डिजिटल स्वाक्षरी करा" OnClick="btnVI_Click" Enabled="False" ToolTip="फेरफार रजिस्टर उतारा पहाणे / डिजिटल स्वाक्षरी करणे"    />
                                            </ItemTemplate>
                                            <ItemStyle Width="7%" />
                                        </asp:TemplateField>
                                       
                                    </Columns>
                                    <FooterStyle CssClass="gridfooter" />
                                    <PagerStyle CssClass="gridpager" />
                                    <SelectedRowStyle CssClass="gridselectdrow" />
                                    <HeaderStyle CssClass="gridheader" />
                                    <RowStyle CssClass="gridrow" />
                                </asp:GridView>
                            </asp:Panel> </DIV>

     <div class="row"><center>
         <asp:Button ID="btnSave" runat="server" Enabled="False" OnClick="btnSave_Click" Text="साठवा" ToolTip="साठवा" />
         </center>
    </div>
</asp:Content>

