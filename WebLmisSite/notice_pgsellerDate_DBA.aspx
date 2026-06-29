<%@ Page Language="C#" MasterPageFile="~/Copy of InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="notice_pgsellerDate_DBA.aspx.cs" Inherits="PgSellernameChange" Title="नोटिस बजावल्याचा तपशील"
    Culture="auto" meta:resourcekey="PageResource1" UICulture="auto" %>

<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
                <center>
                   गाव : <asp:DropDownList ID="ddlVillage" runat="server" AutoPostBack="true" CssClass="form_lbl" OnSelectedIndexChanged="ddlVillage_SelectedIndexChanged"></asp:DropDownList>
                                                  
                    &nbsp;&nbsp;&nbsp;&nbsp; फेरफार क्रमांक :
                    <asp:DropDownList ID="ddlMut_no" runat="server" AutoPostBack="true" CssClass="form_lbl" OnSelectedIndexChanged="ddlMut_no_SelectedIndexChanged">
                    </asp:DropDownList>
                     
                   
                   
                   
                   
                   
    </center>
           
               <center>
                   <br />
        <asp:Label ID="lblMessage" runat="server" CssClass="form_lbl" meta:resourcekey="lblMessageResource1"
            ForeColor="Red"></asp:Label>
      
    </center>
    <asp:Label ID="lblvillagename" runat="server" CssClass="form_lbl" Visible="false"></asp:Label>
    <div class="clear">
        
    </div>
    <div class="row">
        <div class="column_s_wid10">
            <asp:Label ID="Label3" runat="server" CssClass="form_lbl" Text="फ़ेरफ़ार क्रमांक :"></asp:Label></div>
        <div class="column_18perwomargin">
            <asp:Label ID="lblMutNo" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="#0033CC"></asp:Label></div>
        <div class="column_s_wid10">
            <asp:Label ID="Label5" runat="server" CssClass="form_lbl" Text="फ़ेरफ़ार प्रकार :"></asp:Label></div>
        <div class="column_18perwomargin">
            <asp:Label ID="lblmutype" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="#0033CC"></asp:Label></div>
    </div>
   <div class="clear">
         
    </div><asp:Panel ID="pnlObjection" runat="server">
   
    <div class="row">           
            <asp:RadioButton ID="rbtnObjection" runat="server" GroupName="objection" Text="हरकत प्राप्त झाली" AutoPostBack="true" OnCheckedChanged="rbtnObjection_CheckedChanged"/> 
         <asp:RadioButton ID="rbtnObjNirgat" runat="server" GroupName="objection" Text="हरकत निर्गत झाली" AutoPostBack="true" OnCheckedChanged="rbtnObjNirgat_CheckedChanged" Visible="False" />     
        
    </div>
    <div class="clear">
       
    </div>
    <div class="row">
        <br />
         <asp:Panel ID="pnlObjectiondetails" runat="server" Visible="false">
            <asp:GridView ID="gvPartyDetails" runat="server" AutoGenerateColumns="False" BorderWidth="1px" CellPadding="0" CellSpacing="1" CssClass="grid_dark"
                 Font-Names="Sakal Marathi" Font-Size="Medium" OnRowCancelingEdit="gvPartyDetails_RowCancelingEdit" 
                OnRowCommand="gvPartyDetails_RowCommand"  OnRowDeleting="gvPartyDetails_RowDeleting" 
                OnRowEditing="gvPartyDetails_RowEditing" OnRowUpdating="gvPartyDetails_RowUpdating" PageSize="5" ShowFooter="True" Style="font-size: small;
        vertical-align: top; width: 100%" TabIndex="12" Width="502px">
                <PagerSettings FirstPageText="First" LastPageText="Last" />
                <Columns>
                   
                    <asp:TemplateField HeaderText="प्रथम नांव">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtFnameR" runat="server" Text='<%# Bind("Fname") %>' Width="100px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvFnameR" runat="server" ControlToValidate="txtFnameR" ErrorMessage="Enter First Name"></asp:RequiredFieldValidator>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate>
                                <asp:TextBox ID="txtNewFnameR" runat="server" Visible="false" Width="100px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtNewFnameR" runat="server" ControlToValidate="txtNewFnameR" Enabled="false" ErrorMessage="Enter First Name"></asp:RequiredFieldValidator>
                            </edititemtemplate>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblPartyFnameR" runat="server" Text='<%# Bind("Fname") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="वडील/पतीचे नांव">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtMiddleNameR" runat="server" Text='<%# Bind("Mname") %>' Width="100px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxtMiddleNameR" runat="server" ControlToValidate="txtMiddleNameR" ErrorMessage="Enter Middle Name"></asp:RequiredFieldValidator>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate>
                                <asp:TextBox ID="txtNewMiddleNameR" runat="server" Visible="false" Width="100px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtNewMiddleNameR" runat="server" ControlToValidate="txtNewMiddleNameR" Enabled="false" ErrorMessage="Enter Middle Name"></asp:RequiredFieldValidator>
                            </edititemtemplate>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblPartyMnameR" runat="server" Text='<%# Bind("Mname") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="आडनांव">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtSurNameR" runat="server" Text='<%# Bind("Lname") %>' Width="100px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxtSurNameR" runat="server" ControlToValidate="txtSurNameR" ErrorMessage="Enter Sur Name"></asp:RequiredFieldValidator>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate>
                                <asp:TextBox ID="txtNewSurNameR" runat="server" Visible="false" Width="100px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtNewSurNameR" runat="server" ControlToValidate="txtNewSurNameR" Enabled="false" ErrorMessage="Enter Sur Name"></asp:RequiredFieldValidator>
                            </edititemtemplate>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblPartyLnameR" runat="server" Text='<%# Bind("Lname") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                   
                    <asp:TemplateField HeaderText="दूरध्वनी क्रमांक">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtmobileNoR" runat="server" MaxLength="10" MinLength="10" Text='<%# Eval("mobileNo") %>' Width="50px"></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="rfvtxtmobileNoR" runat="server" ControlToValidate="txtmobileNoR" ErrorMessage="Enter Mobile Number "></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate>
                            </edititemtemplate>
                            <asp:TextBox ID="txtNewmobileNoR" runat="server" MaxLength="10" MinLength="10" Visible="false" Width="70px" onkeypress="IsDigit(this,event)"></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="rfvtxtNewmobileNoR" runat="server" ControlToValidate="txtNewmobileNoR" Enabled="false" ErrorMessage="Enter PIN"></asp:RequiredFieldValidator>--%>
                            <br />
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblmobileNoR" runat="server" Text='<%# Bind("MobileNo") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                   
                     <asp:TemplateField HeaderText=" हरकत आल्याची तारीख " >
                    <ItemTemplate>
                        <asp:Label ID="lbldate" runat="server" Text='<%# Bind("objectiondate") %>' meta:resourcekey="lbldateResource1"></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtObjectiondate" Width="100px" runat="server" onkeydown = "return false;" Text='<%# Bind("objectiondate") %>'></asp:TextBox>
                        <asp:ImageButton ID="imgdocdate" runat="server" ImageUrl="~/Image/calender.jpg"></asp:ImageButton>
                       
                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtObjectiondate"
                            PopupButtonID="imgdocdate" Format="dd/MM/yyyy" CssClass="cal"  >                           
                        </cc1:CalendarExtender>
                           
                           
                    </EditItemTemplate>

                          <FooterTemplate>
                            <edititemtemplate>
                            </edititemtemplate>
                             <asp:TextBox ID="txtnewObjectiondate" Width="100px" Visible="false" runat="server" onkeydown = "return false;" Text='<%# Bind("objectiondate") %>'></asp:TextBox>
                        <asp:ImageButton ID="imgdocdate" Visible="false"  runat="server" ImageUrl="~/Image/calender.jpg"></asp:ImageButton>
                       
                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtnewObjectiondate"
                            PopupButtonID="imgdocdate" Format="dd/MM/yyyy" CssClass="cal"  >                           
                        </cc1:CalendarExtender>       <br />
                        </FooterTemplate>

                </asp:TemplateField>
                    <asp:TemplateField ShowHeader="False">
                        <EditItemTemplate>
                            <asp:LinkButton ID="LinkButton8" runat="server" CausesValidation="False" CommandName="Update" Text="Update" Width="40px"></asp:LinkButton>
                            <asp:LinkButton ID="LinkButton6" runat="server" CausesValidation="False" CommandName="Cancel" Text="रद्द करा" Width="60px"></asp:LinkButton>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:LinkButton ID="LinkButton7" runat="server" CausesValidation="False" CommandName="नविन" Text="नविन" Width="70px"></asp:LinkButton>
                            <asp:LinkButton ID="cancel" runat="server" CausesValidation="False" CommandName="रद्द करा" Text="रद्द करा" Width="70px"></asp:LinkButton>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="LinkButton9" runat="server" CausesValidation="False" CommandName="Edit" Text="संपादन करा" Visible="False" Width="88px"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField CancelText="रद्द करा" DeleteText="नष्ट करा" EditText="संपादन करा" SelectText="निवडा" ShowDeleteButton="True" ShowHeader="True" UpdateText="संपादन करा" Visible="False" />
                </Columns>
                <FooterStyle CssClass="gridfooter" />
                <PagerStyle CssClass="gridpager" />
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>
        </asp:Panel>
        <br />
    </div>
    <div class="row">
        <div class="column_s_wid10">
            <asp:Label ID="Label2" runat="server" Text="हरकतीचा तपशील" CssClass="form_lbl" meta:resourcekey="Label2Resource1" ></asp:Label>
        <asp:Label ID="Label22" runat="server" Text="*" CssClass="form_lbl" ForeColor="Red"></asp:Label></div>
        <div class="column_popup">
           
            <asp:TextBox ID="txtremark" runat="server" TextMode="MultiLine" TabIndex="3" CssClass="form_lbl"
                Height="96px" Width="956px" meta:resourcekey="txtremarkResource1"></asp:TextBox>
                   
                </div>
    </div>
    </asp:Panel>

  <div class="row" style="display: none">
        <asp:Label ID="Labe31" runat="server" Text="बजावलेली शेवटची दिनांक :-" CssClass="form_lbl_B"
            meta:resourcekey="Labe31Resource1"></asp:Label>
        <asp:Label ID="lbllastdate" runat="server" CssClass="form_lbl_B" ForeColor="Navy"
            meta:resourcekey="lbllastdateResource1"></asp:Label>
        <br />
        <asp:TextBox ID="txtdeal" runat="server" TextMode="MultiLine" Visible="false"></asp:TextBox><br />
        <br />
    </div>
            <center><asp:Button ID="btnnameupdate" runat="server" CssClass="form_lbl" OnClick="btnnameupdate_Click" Text="साठवा" />
   </center>
                   &nbsp;
             <asp:HiddenField ID="hfvillagecode" runat="server" />
    
    <asp:HiddenField ID="hfvillagename" runat="server" />
    <asp:HiddenField ID="hfmuationnumber" runat="server" />
    
    <asp:HiddenField ID="hfpin" runat="server" />
    <asp:HiddenField ID="hfpin1" runat="server" />
    <asp:HiddenField ID="hfpin2" runat="server" />
    <asp:HiddenField ID="hfpin3" runat="server" />
    <asp:HiddenField ID="hfpin4" runat="server" />
    <asp:HiddenField ID="hfpin5" runat="server" />
    <asp:HiddenField ID="hfpin6" runat="server" />
    <asp:HiddenField ID="hfpin7" runat="server" />
    <asp:HiddenField ID="hfpin8" runat="server" />
    <asp:HiddenField ID="hfSignature" runat="server" />

             </ContentTemplate>
    </asp:UpdatePanel>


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
