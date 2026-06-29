<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"  CodeFile="linkage_pgLREntry.aspx.cs" Inherits="pgLREntry" Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."
    ValidateRequest="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <a id="MainContent" name="MainContent"></a>
    <div class="printdiv">
     
    </div>
    
      <asp:Panel ID="pnl1" runat="server" Width="454px" Visible="false">   <b>डीजीटल सिग्नेचर कार्यान्वित केली आहे का ?</b>   
     
      <div class="row">
            <div class="column">
                <asp:RadioButton ID="rbYes" Text="होय" runat="server" OnCheckedChanged="rbYes_CheckedChanged" AutoPostBack="True" /></div>
            <div class="column">
               <asp:RadioButton ID="RadioButton1" text="नाही" runat="server" OnCheckedChanged="RadioButton1_CheckedChanged" AutoPostBack="True" /></div>
        </div>
     
     </asp:Panel>
     
    <asp:Panel ID="printPanel" runat="server" Visible="true">
        <%--<div id="page_header">
        
            <asp:Label ID="Label3" runat="server" Text="फेरफार संबंधी माहिती" CssClass="form_lbl"></asp:Label>
        </div>--%>
       <%-- <div class="clear_br">
        </div>--%>
        <asp:Panel ID="pnlSelectRegDoc" runat="server">
            <%--<div class="row">
                <asp:Label ID="lblTalukaSelect" runat="server" Text="तालुका निवडा" CssClass="form_lbl"></asp:Label>
                <asp:DropDownList ID="ddlTaluka" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTaluka_SelectedIndexChanged"
                    TabIndex="1" ToolTip="तालुका निवडा" CssClass="form_lbl">
                </asp:DropDownList>
            </div>--%>
            <%--<div class="clear_br">
            </div>--%>
            <div class="row">
               
                <asp:Label ID="lblsrodocinfo" runat="server" Text="सहदुय्यम निबंधकाकडे एकुण नोंदणी झालेले दस्ताची माहिती"
                    CssClass="form_lbl_color_underline"></asp:Label>
            </div>
            <div class="clear_br">
                <br />
            </div>
            <asp:Panel ID="pnlTransaction" runat="server" CssClass="faqpnl" Width="100%" ScrollBars="Auto"
                Height="301px">
                <asp:GridView ID="gvTransaction" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    CellSpacing="1" OnPageIndexChanging="gvTransaction_PageIndexChanging" OnSelectedIndexChanging="gvTransaction_SelectedIndexChanging"
                    PageSize="15" ShowFooter="True" TabIndex="2" CssClass="grid">
                    <PagerSettings LastPageText="Last" />
                    <Columns>
                        <asp:CommandField ShowSelectButton="True" SelectText="निवडा" />
                        <asp:TemplateField HeaderText="क्रं.">
                            <ItemTemplate>
                                <asp:Label ID="lblNumber" runat="server" Text="<%# ((GridViewRow)Container).RowIndex + 1%>"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="सह्दुयम्म निबंधकांचे नाव">
                            <ItemTemplate>
                                <asp:Label ID="lblsroname" runat="server" Text='<%# Bind("sroname") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सह्दुयम्म निबंधकांचे नाव" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblname" runat="server" Text='<%# Bind("loginid") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="गावांचे नांव">
                            <ItemTemplate>
                                <asp:Label ID="lblvillagename" runat="server" Text='<%# Bind("village_name") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="censuscode" Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblvillagecode" runat="server" Text='<%# Bind("censuscode") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="दस्त क्रं./वर्षे">
                            <ItemTemplate>
                                <asp:Label ID="lbldocnoyear" runat="server" Text='<%# Bind("docnoyear") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे नंबर">
                            <ItemTemplate>
                                <asp:Label ID="lblsurveyno" runat="server" Text='<%# Bind("surveyno") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="अधिकार अ.प्र. मि. क्रमांक" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblsurveynoror" runat="server" Text='<%# Bind("surveynoror") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblarea" runat="server" Text='<%# Bind("area") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblsurveypin" runat="server" Text='<%# Bind("lr_surveypin") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblmutype" runat="server" Text='<%# Bind("mut_type") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblotherinfo" runat="server" Text='<%# Bind("otherinfo") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblProperttype" runat="server" Text='<%# Bind("property_single_multiple") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblarticlecode" runat="server" Text='<%# Bind("articlecode") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lbluniquedocnumber" runat="server" Text='<%# Bind("uniquedocnumber") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" HorizontalAlign="Center" />
                </asp:GridView>
                <asp:HiddenField ID="hfvillageccode" runat="server" />
            </asp:Panel>
            <br />
        </asp:Panel>
        <asp:Panel ID="pnlShowSelectedDoc" runat="server" Visible="false">
            <div class="row">
                <center>
                     <asp:Button ID="btnCancel1" runat="server" Text="रदद करा" OnClick="btnCancel_Click"
                        TabIndex="17" ToolTip="रदद करा" CssClass="form_lbl" />
                    <asp:Button ID="btnhelp" runat="server" OnClick="btnhelp_Click" TabIndex="3" Text="मदत"
                        ToolTip="मदत" CssClass="form_lbl" />
                    <asp:Button ID="btnBack" runat="server" TabIndex="3" Text="मागे जा" ToolTip="मागे जा" CssClass="form_lbl"
                        OnClick="btnBack_Click1" CausesValidation="False" />
                </center>
            </div>
            <div class="clear_br">
            </div>
            <div class="row">
                <br />
                <asp:Label ID="lblsingledocinfo" runat="server" Text="सहदुय्यम निबंधकाकडे नोंदणी झालेले दस्ताची माहिती"
                    CssClass="form_lbl_color_underline"></asp:Label>
            </div>
            <div class="clear_br">
            </div>
            <div class="row">
                <div style="float: left; width: 13%">
                    <asp:Label ID="Label2" runat="server" Text="गावाचे नाव" CssClass="form_lbl"></asp:Label></div>
                <div style="float: left; width: 20%">
                    <asp:Label ID="lblVillage" runat="server" Text="--" CssClass="form_lbl_clr"></asp:Label>
                </div>
            </div>
            <div class="clear">
                <br />
            </div>
            <div class="row">
                <div style="float: left; width: 13%">
                    <asp:Label ID="lbldocyear" runat="server" Text="दस्त वर्षे" CssClass="form_lbl"></asp:Label></div>
                <div style="float: left; width: 20%">
                    <asp:TextBox ID="txtdocyear" runat="server" AutoPostBack="True" MaxLength="10" ReadOnly="True"
                        TabIndex="4" ToolTip="दस्त वर्ष भरा" CssClass="form_txt_s"></asp:TextBox>
                </div>
                <div style="float: left; width: 13%">
                    <asp:Label ID="lbldocnumber" runat="server" Text="दस्त क्रमांक" CssClass="form_lbl"></asp:Label></div>
                <div style="float: left; width: 20%">
                    <asp:TextBox ID="txtdocnumber" runat="server" AutoPostBack="True" MaxLength="10"
                        ReadOnly="True" TabIndex="6" ToolTip="दस्त वर्ष भरा" CssClass="form_txt_s"></asp:TextBox>
                </div>
                <div style="float: left; width: 12%">
                    <asp:Label ID="lblarticle" runat="server" Text="दस्तचा प्रकार" CssClass="form_lbl"></asp:Label>
                </div>
                <asp:Label ID="lblarticlename" runat="server" CssClass="form_txt" ForeColor="Red"></asp:Label><br />
                <asp:Label ID="Label1" runat="server" CssClass="form_lbl" Text="फेरफार प्रकार"></asp:Label>&nbsp;&nbsp;&nbsp;
                <asp:Label ID="lblMutType" runat="server" CssClass="form_txt" ForeColor="Blue"></asp:Label><br />
            </div>
            <div class="clear_br">
                <br />
                &nbsp;</div>
            <div class="row">
                <div style="float: left; width: 13%">
                    <asp:Label ID="lblarticle0" runat="server" Text="सर्व्हे क्रमांक" CssClass="form_lbl"></asp:Label>
                </div>
                <div style="float: left; width: 20%">
                    <asp:TextBox ID="txtSurveyNoSRO" runat="server" AutoPostBack="True" MaxLength="10"
                        ReadOnly="True" TabIndex="5" ToolTip="सर्व्हे नंबर भरा" CssClass="form_txt_s"></asp:TextBox>
                </div>
                <div style="float: left; width: 13%">
                    <asp:Label ID="lblarticle1" runat="server" Text="सर्व्हे नंबर भुमिलेखाची" CssClass="form_lbl" Visible="False"></asp:Label></div>
                <div style="float: left; width: 20%">
                    <asp:TextBox ID="txtSurveyNoROR" runat="server" AutoPostBack="True" MaxLength="10"
                        OnTextChanged="txtSurveyNoROR_TextChanged" TabIndex="7" ToolTip="सर्व्हे नंबर भरा"
                        CssClass="form_txt_s" Visible="False"></asp:TextBox>
                    <asp:ImageButton ID="imgPins" runat="server" 
                        OnClick="imgPins_Click" Visible="False" />
                </div>
                <div style="float: left; width: 12%">
                    <asp:Label ID="lblVillageName" runat="server" Text="क्षेत्र" CssClass="form_lbl"></asp:Label></div>
                <div style="float: left; width: 20%">
                    <asp:TextBox ID="txtArea" runat="server" AutoPostBack="True" MaxLength="10" ReadOnly="True"
                        TabIndex="8" ToolTip="क्षेत्र भरा" CssClass="form_txt_s"></asp:TextBox>
                </div>
            </div>
            <div class="clear_br">
                <br />
            </div>
            <div class="row">
                <asp:Panel ID="Panel5" runat="server" Style="width: 100%" Width="100%">
                    <asp:GridView ID="grvPropertyDetails" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                        CellPadding="0" CellSpacing="1" PageSize="5" ShowFooter="True" OnSelectedIndexChanging="grvPropertyDetails_SelectedIndexChanging"
                        OnPageIndexChanging="grvPropertyDetails_PageIndexChanging" OnRowEditing="grvPropertyDetails_RowEditing"
                         OnRowUpdating="grvPropertyDetails_RowUpdating"                        TabIndex="9" CssClass="grid">
                        <PagerSettings FirstPageText="First" LastPageText="Last" />
                        <Columns>
                          <%--  <asp:TemplateField HeaderText="आर">
                                <ItemTemplate>
                                    <asp:Label ID="lblArc" runat="server" Text='<%# Bind("aar") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="स्के.मी.">
                                <ItemTemplate>
                                    <asp:Label ID="lblSqMe" runat="server" Text='<%# Bind("sqm") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                            <asp:CommandField SelectText="निवडा" ShowSelectButton="True" />
                            <asp:CommandField CancelText="रद्द" EditText="दुरुस्ती" UpdateText="साठवा" ShowEditButton="True" />
                            <asp:TemplateField HeaderText="Check" Visible="False">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkCheck" runat="server" Enabled="false" Text="Check" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="युजर नं.">
                                <ItemTemplate>
                                    <asp:Label ID="lblpropertySrno" runat="server" Text='<%# Bind("propertysrno") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="मि.प्र.1 द.प्र">
                                <ItemTemplate>
                                    <asp:Label ID="lblSROAttributeType1" runat="server" Text='<%# Bind("sro_attributetype1") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="मि.नं.1 द.प्र.">
                                <ItemTemplate>
                                    <asp:Label ID="lblSROAttributeValue1" runat="server" Text='<%# Bind("sro_attributevalue1") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="मि.नं.2 द.प्र." Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblSROAttributeType2" runat="server" Text='<%# Bind("sro_attributetype2") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="मि.नं.2 द.प्र." Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblSROAttributeValue2" runat="server" Text='<%# Bind("sro_attributevalue2") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="मि.प्र.अ.प्र." Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblLRAttributeType1" runat="server" Text='<%# Bind("lr_attributetype1") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="मि.नं.अ.प्र." Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblLRAttributeValue1" runat="server" Text='<%# Bind("lr_attributevalue1") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="क्षेत्र">
                                <ItemTemplate>
                                    <asp:Label ID="lblHector" runat="server" Text='<%# Bind("hector") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="इतर अधिकारातील तपशील" HeaderStyle-Width="850px">
                                <ItemTemplate>                                    
                                    <asp:TextBox  ID="txtOther" Enabled="false" Width="800px"  Height="50px" runat="server" Text='<%# Bind("other_rights") %>'></asp:TextBox>
                                </ItemTemplate>
                                <EditItemTemplate>                                    
                                    <asp:TextBox  ID="txtOther" Width="800px" runat="server"   Height="50px" Text='<%# Bind("other_rights") %>' TextMode="MultiLine"></asp:TextBox>
                               </EditItemTemplate>
                                <HeaderStyle Width="850px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Value" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblSelectValue" runat="server" Text='<%# Bind("lr_newattributevalue") %>' TextMode="MultiLine"></asp:Label>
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
                <asp:Button ID="btnSelect" runat="server" CssClass="form_lbl" Text="Select all survey numbers" OnClick="btnSelect_Click" />
                <asp:Label ID="lblErrProperty" runat="server" CssClass="form_lbl"></asp:Label>
            </div>
            <div class="clear_br">
            </div>
            <div class="row">
                <div style="float: left; width: 46%">
                    <asp:Label ID="lblpin1_8" runat="server" Text="खालीलप्रमाणे सर्व्हे नंबर निवडा" CssClass="form_lbl_B"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div style="float: left; width: 13%">
                    <asp:Label ID="lblpin1_9" runat="server" Text="सर्व्हे नंबर" CssClass="form_lbl"></asp:Label>
                </div>
                <div style="float: left; width: 20%">
                    <asp:Label ID="lblpin1_10" runat="server" CssClass="form_lbl_clr"></asp:Label>
                </div>
                <div style="float: left; width: 13%">
                    <asp:Button ID="btn712" runat="server" Text="7/12 पाहाणे" TabIndex="11" ToolTip="7/12 पाहाणे"
                        CssClass="form_lbl" Visible="false" OnClick="btn712_Click" /></div>
            </div>
            <div style="float: left; width: 33%; margin-left: 20%">
               <%-- <asp:LinkButton ID="lbtnpreview1" runat="server" ToolTip="अपत्रक संबंधी पडताळणीची माहिती"
                    CssClass="form_lbl">अपत्रक संबंधी पडताळणीची माहिती</asp:LinkButton>--%>
            </div>
            <div class="clear_br">
            </div>
            <asp:Panel ID="pnlPindown" runat="server" ScrollBars="Auto" Width="100%">
                <asp:GridView ID="gvAllPin" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    CellSpacing="1" OnPageIndexChanging="gvAllPin_PageIndexChanging" OnSelectedIndexChanging="gvAllPin_SelectedIndexChanging"
                    PageSize="5" ShowFooter="True" TabIndex="10" CssClass="grid">
                    <PagerSettings FirstPageText="First" LastPageText="Last" />
                    <Columns>
                        <%--<asp:CommandField ShowSelectButton="True"  />--%>
                        <asp:TemplateField HeaderText="ऑपरेशन">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkoperation" runat="server" CommandName="Select">निवडा</asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="33%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे नंबर">
                            <ItemTemplate>
                                <asp:Label ID="lblpin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="11%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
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
                <asp:HiddenField ID="hfAllPinIndex" runat="server" />
            </asp:Panel>
            <div class="clear_br">
            </div>
            <div class="row">
                <asp:Panel ID="pnlRISSup" runat="server">
                    <br />
                    <asp:Label ID="lblSROParties" runat="server" Text="सह. दुय्यम निबंधक यांचे कडुन प्राप्त झालेली पक्षकारांची माहिती "
                        CssClass="form_lbl_color_underline"></asp:Label>
                    <asp:Image ID="Image3" runat="server"  />
                </asp:Panel>
            </div>
            <div class="clear_br">
            </div>
            <asp:Panel ID="pnlRISSdown" runat="server" Style="width: 100%" Width="100%">
                <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                    CellPadding="0" CellSpacing="1" PageSize="5" ShowFooter="True" OnPageIndexChanging="GridView1_PageIndexChanging"
                    TabIndex="11" CssClass="grid">
                    <PagerSettings FirstPageText="First" LastPageText="Last" />
                    <Columns>
                        <asp:TemplateField HeaderText="पक्षकाराचा प्रकार">
                            <ItemTemplate>
                                <asp:Label ID="lblPartyType" runat="server" Text='<%# Bind("partytype") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="प्रथम नांव">
                            <ItemTemplate>
                                <asp:Label ID="lblPartyFName" runat="server" Text='<%# Bind("firstname") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="वडील/पतीचे नांव">
                            <ItemTemplate>
                                <asp:Label ID="lblPartyMName" runat="server" Text='<%# Bind("middlename") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="आडनांव">
                            <ItemTemplate>
                                <asp:Label ID="lblPartyLName" runat="server" Text='<%# Bind("surname") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पत्ता">
                            <ItemTemplate>
                                <asp:Label ID="Label4" runat="server" Text='<%# Bind("address") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिनकोड" Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="Label16" runat="server" Text='<%# Bind("pincode") %>' Visible="false"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="नावे लागवडी योग्य क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="Label20" runat="server" Text='<%# Bind("nave_area") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="विक्री लागवडी योग्य  क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="Label18" runat="server" Text='<%# Bind("vikri_area") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="7%" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="नावे पोटखराब क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="Label24" runat="server" Text='<%# Bind("nave_pot") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="विक्री पोटखराब क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="Label25" runat="server" Text='<%# Bind("vikri_pot") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="खा क्र">
                            <ItemTemplate>
                                <asp:Label ID="Label19" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपस्थीत">
                            <ItemTemplate>
                                <asp:Label ID="Label17" runat="server" Text='<%# Bind("IsPresent") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="6%" />
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
            </asp:Panel>
            <div class="clear_br">
            </div>
            <div class="row">
                <asp:Panel ID="pnl712up" runat="server">
                    <br />
                    <asp:Label ID="lblSeller" runat="server" Text="फ़ेरफ़ार नोंदणीकामी हितसबंधित व्यकतीचि नावे"
                        CssClass="form_lbl_color_underline"></asp:Label>
                    <asp:Image ID="Image2" runat="server"  /></asp:Panel>
            </div>
            <div class="clear_br">
            </div>
            <div class="row">
                <asp:Panel ID="pnl712down" runat="server">
                    <asp:GridView ID="gvPartyDetails" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                        BorderWidth="1px" CellPadding="0" CellSpacing="1" Font-Size="Medium" PageSize="5"
                        ShowFooter="True" Style="font-size: small; vertical-align: top; width: 100%;"
                        OnRowDataBound="gvPartyDetails_RowDataBound" OnRowDeleting="gvPartyDetails_RowDeleting"
                        OnRowCancelingEdit="gvPartyDetails_RowCancelingEdit" OnRowEditing="gvPartyDetails_RowEditing"
                        OnRowCommand="gvPartyDetails_RowCommand" OnPageIndexChanging="gvPartyDetails_PageIndexChanging"
                        OnRowUpdating="gvPartyDetails_RowUpdating" TabIndex="12" Font-Names="Sakal Marathi"
                        Width="502px">
                        <PagerSettings FirstPageText="First" LastPageText="Last" />
                        <Columns>
                            <asp:TemplateField HeaderText="पक्षकाराचा प्रकार">
                                <ItemTemplate>
                                    <asp:Label ID="lblPartyType" runat="server" Text='<%# Bind("PartyType") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="प्रथम नांव">
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtFNameR" runat="server" Text='<%# Bind("FNAME") %>' Width="100px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvFNameR" runat="server" ControlToValidate="txtFNameR"
                                        Display="Dynamic"><br />Enter First Name</asp:RequiredFieldValidator>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <edititemtemplate>
                                        <asp:TextBox ID="txtNewFNameR" runat="server" Visible="false" Width="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNewFNameR" runat="server" 
                                            ControlToValidate="txtNewFNameR" Enabled="false" 
                                            Display="Dynamic"><br />Enter First Name</asp:RequiredFieldValidator>
                                    </edititemtemplate>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblPartyFNameR" runat="server" Text='<%# Bind("FNAME") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="वडील/पतीचे नांव">
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtMiddleNameR" runat="server" Text='<%# Bind("MNAME") %>' Width="100px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtMiddleNameR" runat="server" ControlToValidate="txtMiddleNameR"
                                        Display="Dynamic"><br />Enter Middle Name</asp:RequiredFieldValidator>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <edititemtemplate>
                                        <asp:TextBox ID="txtNewMiddleNameR" runat="server" Visible="false" 
                                            Width="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNewMiddleNameR" runat="server" 
                                            ControlToValidate="txtNewMiddleNameR" Enabled="false" 
                                          Display="Dynamic"><br />Enter Middle Name</asp:RequiredFieldValidator>
                                    </edititemtemplate>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblPartyMNameR" runat="server" Text='<%# Bind("MNAME") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="आडनांव">
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtSurNameR" runat="server" Text='<%# Bind("LNAME") %>' Width="100px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtSurNameR" runat="server" ControlToValidate="txtSurNameR"
                                        Display="Dynamic"><br />Enter Sur Name</asp:RequiredFieldValidator>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <edititemtemplate>
                                        <asp:TextBox ID="txtNewSurNameR" runat="server" Visible="false" Width="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNewSurNameR" runat="server" 
                                            ControlToValidate="txtNewSurNameR" Enabled="false" Display="Dynamic">
                                            <br />Enter Sur Name
                                            </asp:RequiredFieldValidator>
                                    </edititemtemplate>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblPartyLNameR" runat="server" Text='<%# Bind("LNAME") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="पत्ता">
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtAddressR" runat="server" Text='<%# Bind("Address") %>' Width="100px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtAddressR" runat="server" ControlToValidate="txtAddressR"
                                        Display="Dynamic"><br />Enter Address</asp:RequiredFieldValidator>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <edititemtemplate>
                                        <asp:TextBox ID="txtNewAddressR" runat="server" Visible="false" Width="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNewAddressR" runat="server" 
                                            ControlToValidate="txtNewAddressR" Enabled="false" Display="Dynamic"><br />Enter Address</asp:RequiredFieldValidator>
                                    </edititemtemplate>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblAddressR" runat="server" Text='<%# Bind("Address") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="पिनकोड">
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtPinCodeR" runat="server" Text='<%# Eval("PinCode") %>' Width="50px"
                                        MaxLength="6"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtPinCodeR" runat="server" ControlToValidate="txtPinCodeR"
                                      Display="Dynamic"><br />Enter PIN</asp:RequiredFieldValidator>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <edititemtemplate></edititemtemplate>
                                    <asp:TextBox ID="txtNewPinCodeR" runat="server" MaxLength="6" Visible="false" Width="70px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtNewPinCodeR" runat="server" ControlToValidate="txtNewPinCodeR"
                                        Enabled="false" Display="Dynamic"><br />Enter PIN</asp:RequiredFieldValidator>
                                    <br />
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblPinCodeR" runat="server" Text='<%# Bind("PinCode") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="उपस्थीत" Visible="False">
                                <EditItemTemplate>
                                    <asp:CheckBox ID="chkPresentR" runat="server" Text='<%# Bind("IsPresent") %>' Width="30px" />
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <edititemtemplate></edititemtemplate>
                                    <asp:CheckBox ID="chkNewPresentR" runat="server" Visible="false" Width="50px" />
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblPresentR" runat="server" Text='<%# Bind("IsPresent") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField ShowHeader="False">
                                <EditItemTemplate>
                                    <asp:LinkButton ID="LinkButton8" runat="server" CausesValidation="False" CommandName="Update"
                                        Text="Update" Width="70px"></asp:LinkButton>|
                                    <asp:LinkButton ID="LinkButton6" runat="server" CausesValidation="False" CommandName="Cancel"
                                        Text="रद्द करा" Width="60px"></asp:LinkButton>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <asp:LinkButton ID="LinkButton7" runat="server" CausesValidation="False" CommandName="नविन"
                                        Text="नविन" Width="70px"></asp:LinkButton>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="LinkButton8" runat="server" CausesValidation="False" CommandName="Edit"
                                        Text="संपादन करा" Width="70px"></asp:LinkButton>|
                                    <asp:LinkButton ID="lnkDelete" runat="server" CausesValidation="False" CommandName="Delete"
                                        Text="रद्द करा"></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle Width="15%" />
                            </asp:TemplateField>
                            <%--  <asp:CommandField ShowDeleteButton="True" ShowHeader="True" CancelText="रद्द करा"
                            DeleteText="नष्ट करा" EditText="संपादन करा" SelectText="निवडा" UpdateText="संपादन करा" />--%>
                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                        <PagerStyle CssClass="gridpager" />
                        <SelectedRowStyle CssClass="gridselectdrow" />
                        <HeaderStyle CssClass="gridheader" />
                        <RowStyle CssClass="gridrow" />
                    </asp:GridView>
                </asp:Panel>
                <asp:Label ID="lblPurchaserMsg" runat="server" CssClass="form_lbl"></asp:Label>
            </div>
            <div class="clear">
                <br />
            </div>
            <div class="row">
                <div>
                    &nbsp;</div>
                <div style="float: left; width: 13%">
                    <asp:Label ID="Label11" runat="server" Text="इतर माहिती" CssClass="form_lbl"></asp:Label>
                </div>
                <div style="float: left; width: 53%">
                    <asp:TextBox ID="txtOtherInfo" runat="server" TextMode="MultiLine" TabIndex="14"
                        ToolTip="इतर माहिती भरा" CssClass="form_txt" Width="100%" Height="50px"></asp:TextBox>
                </div>
            </div>
            <div class="clear">
            </div>
            <br />
            <center><asp:Button ID="btnSave" runat="server" Text="साठवा " ValidationGroup="check" OnClick="btnSave_Click"
                        Enabled="False" TabIndex="15" ToolTip="साठवा " CssClass="form_lbl" />
                    <asp:Button ID="btnCancel" runat="server" Text="रदद करा" OnClick="btnCancel_Click"
                        TabIndex="17" ToolTip="रदद करा" CssClass="form_lbl" Visible="False" />
                   
                         <asp:Button ID="btnCancel2" runat="server" Text="रदद करा" OnClick="btnCancel_Click"
                        TabIndex="17" ToolTip="रदद करा" CssClass="form_lbl" /> 
                        <asp:Button ID="btnBack2" runat="server" TabIndex="3" Text="मागे जा" ToolTip="मागे जा" CssClass="form_lbl"
                        OnClick="btnBack_Click1" CausesValidation="False" />
                        <br />
                        <asp:Label ID="lblMessage" runat="server" CssClass="form_lbl_red_s"></asp:Label><br />
                        </center>
        </asp:Panel>
    </asp:Panel>
   <%-- <cc1:CollapsiblePanelExtender ID="cpe712pnl" runat="Server" CollapseControlID="pnl712up"
        Collapsed="false" CollapsedText="Collapsed" ExpandControlID="pnl712up" ExpandDirection="Vertical"
        ExpandedText="Opened" ScrollContents="False" SuppressPostBack="true" TargetControlID="pnl712down"
        TextLabelID="TextLabel">
    </cc1:CollapsiblePanelExtender>
    <cc1:CollapsiblePanelExtender ID="cperisspnl" runat="Server" CollapseControlID="pnlrissup"
        Collapsed="false" CollapsedText="Collapsed" ExpandControlID="pnlrissup" ExpandDirection="Vertical"
        ExpandedText="Opened" ScrollContents="False" SuppressPostBack="true" TargetControlID="pnlrissdown"
        TextLabelID="TextLabel">
    </cc1:CollapsiblePanelExtender>--%>
<%--    <cc1:ValidatorCalloutExtender ID="vcerfvddlMutType" runat="server" TargetControlID="rfvddlMutType">
    </cc1:ValidatorCalloutExtender>--%>
    <asp:HiddenField ID="hfDistrictCode" runat="server" />
    <asp:HiddenField ID="hfDatabaseName" runat="server" />
    <asp:HiddenField ID="hfschemaname" runat="server" />
    <asp:HiddenField ID="hfTalukaCode" runat="server" />
    <asp:HiddenField ID="hfPropertytype" runat="server" />
     <asp:HiddenField ID="hfUniqueDocNumber" runat="server" />
    <asp:HiddenField ID="hfSroId" runat="server" />
</asp:Content>
