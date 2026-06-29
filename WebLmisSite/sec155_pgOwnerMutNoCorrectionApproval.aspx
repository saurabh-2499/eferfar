<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgOwnerMutNoCorrectionApproval.aspx.cs" Inherits="pgOwnerMutNoCorrectionApproval" Title="Untitled Page" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div class="clear_br"></div> 
<div class="clear_br"></div>
    <div style="background-color:aqua";  >

  <h3 >टीप : सदर  फेरफाराचा  फेरफार रजिस्टर  पाहण्यासाठी , सामान्य फेरफारातील "अपूर्ण फेरफाराची माहिती भरा" या पर्यायातून फेरफार क्रमांक निवडून "फेरफाराचा संपूर्ण तपशील पहा" या बटणावर क्लिक करावे . फेरफाराची माहिती तपासून बघावी . फेरफरची अतिरिक्त माहिती भरायची असल्यास ती भरून माहिती साठवा करावे . "फेरफार रजिस्टर" या बटणावर क्लिक करून फेरफार रजिस्टर पहावे . </h3>
 
</div>
  <%-- <div class="row">
                <div class="col-md-4">
                </div>
                <div class="col-md-1" style="left: 0px; top: 0px">
                    <asp:Label ID="Label1" runat="server" Font-Names="Sakal Marathi" Text="गाव निवडा :"
                        Width="117px" Font-Bold="True"></asp:Label></div>
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlvillage" runat="server" AutoPostBack="True" Font-Names="Sakal Marathi"
                        Style="background-color: transparent; color: Black;"  OnSelectedIndexChanged="ddlvillage_SelectedIndexChanged"
                        CssClass="dropdown">
                    </asp:DropDownList></div>
                <div class="col-md-4">
                    <asp:Label ID="lblVilage_name" runat="server" Font-Names="Sakal Marathi" Width="117px"
                        Font-Bold="True" BackColor="Transparent" ForeColor="Indigo"></asp:Label></div>
            </div>--%>
            <br />

    <div class="clear_br"></div> 

    <div class="row">
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lblMutno" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="Label2" runat="server" CssClass="form_lbl" Text="फेरफार  क्रमांक"></asp:Label> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                       
                            <asp:Label ID="lblMutNoDisp" runat="server" Text=""></asp:Label>
                            <br />
                            
                        </div>


    <div class="row">


    <div class="column" align="left">
                            <asp:Label ID="Label104" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblOrderNo" runat="server" CssClass="form_lbl" Text="आदेश क्रमांक"></asp:Label>
                        </div>
                        <div class="inner_column1">
                            <asp:TextBox ID="txtOrderNo" runat="server" CssClass="form_txt_160" TabIndex="4" ValidationGroup="Check" MaxLength="200" OnTextChanged="txtOrderNo_TextChanged"></asp:TextBox>
                            <br />
                            <asp:RequiredFieldValidator ID="reqOrderNo" runat="server" ControlToValidate="txtOrderNo"
                                Display="None" ErrorMessage="कृपया आदेश क्रमांक भरा . " SetFocusOnError="True"
                                ValidationGroup="Check">*</asp:RequiredFieldValidator>
                        </div>


    <div class="row">
                            <div class="column" align="left">
                                <asp:Label ID="Label105" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblDate" runat="server" CssClass="form_lbl" Text="आदेश दिनांक"></asp:Label>
                            </div>
                            <div class="inner_column1">
                                <asp:TextBox ID="txtOrderdate" runat="server" CssClass="form_txt_160" TabIndex="5" ValidationGroup="Check" AutoPostBack="True"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="reqOrderdate" runat="server" ControlToValidate="txtOrderdate"
                                    Display="None" ErrorMessage="कृपया दिनांक निवडा. " SetFocusOnError="True" ValidationGroup="Check">*</asp:RequiredFieldValidator>
                                <img id="imgCal" src="Image/calender.jpg" />
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtOrderNo"
                                Display="None" ErrorMessage="कृपया आदेश क्रमांक भरा . " SetFocusOnError="True"
                                ValidationGroup="Check">*</asp:RequiredFieldValidator>
                        </div>
 <div class="clear_br">

 </div>

            
             <div class="col-md-5">
                     </div>
                     <div class="col-md-5">
                    <center>
                    <asp:GridView id="dgvOwnerMutNoCorrectionApproval" tabIndex="2" runat="server" CssClass="grid_dark" BackColor="#DAE5F4" OnRowCommand="dgvOwnerMutNoCorrectionApproval_RowCommand" OnPageIndexChanging="dgvOwnerMutNoCorrectionApproval_PageIndexChanging" PageSize="20" AllowPaging="True" OnRowDataBound="RowDataBound" AutoGenerateColumns="False">
                        <PagerSettings FirstPageText="First" LastPageText="Last"  />
                        <Columns>
                            <asp:TemplateField HeaderText="निवडा" >
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="chkSelect" Visible="true" OnCheckedChanged="chkSelect_CheckedChanged" AutoPostBack="True"  />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्वे क्रमांक ">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_no" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="खाता क्रमांक ">
                                <ItemTemplate>
                                    <asp:Label ID="lblkhata_no" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                              <asp:TemplateField HeaderText="नाव">
                                <ItemTemplate>
                                    <asp:Label ID="lblName" runat="server" Text='<%# Bind("fullname") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="जुना फेरफार क्रमांक">
                                <ItemTemplate>
                                    <asp:Label ID="lblOldMutNo" runat="server" Text='<%# Bind("old_mut_no") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="नविन फेरफार क्रमांक">
                                <ItemTemplate>
                                    <asp:Label ID="lblNewMutNo" runat="server" Text='<%# Bind("new_mut_no") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            
                            
                        </Columns>
                        <FooterStyle CssClass="gridfooter"  />
                        <PagerStyle CssClass="gridpager"  />
                        <SelectedRowStyle CssClass="gridselectdrow"  />
                        <HeaderStyle CssClass="gridheader"  />
                        <RowStyle CssClass="gridrow"  />
                        <AlternatingRowStyle BackColor="#B8D1F3"  />
                    </asp:GridView>
                    </center>
                    </div>
                      <br />
                       <div class="row">
                <div class="col-md-4">
                </div>
                <div class="col-md-4">
                    <center>
                        <asp:Button ID="btnSave" runat="server" Text="माहिती साठवा" CssClass="form_lbl"
                            Font-Names="Sakal Marathi"  Enabled="false" Font-Bold="True" OnClick="btnSave_Click" /> &nbsp;&nbsp;
                            <asp:Button ID="btnBack" runat="server" Text="मागे जा" CssClass="form_lbl"
                            Font-Names="Sakal Marathi" Font-Bold="True" OnClick="btnBack_Click" /></center>
                </div>
                <div class="col-md-4">
                </div>
            </div>
     <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" PopupButtonID="imgCal"
                        TargetControlID="txtOrderdate">
                    </cc1:CalendarExtender>
</asp:Content>

