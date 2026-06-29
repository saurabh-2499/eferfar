<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgAreaCorrections.aspx.cs" Inherits="pgAreaCorrections" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
    <script type="text/javascript" >
        function TotalKshtra() {



            if (document.getElementById("<%=txtNewArea1.ClientID %>").value == "") {
              document.getElementById("<%=txtNewArea1.ClientID %>").value = 0.0000;
         }

         if (document.getElementById("<%=txtNewArea2.ClientID %>").value == "") {
              document.getElementById("<%=txtNewArea2.ClientID %>").value = 0.0000;
         }

         if (document.getElementById("<%=txtNewArea3.ClientID %>").value == "") {
              document.getElementById("<%=txtNewArea3.ClientID %>").value = 0.0000;
         }

         if (document.getElementById("<%=txtNewArea4.ClientID %>").value == "") {
              document.getElementById("<%=txtNewArea4.ClientID %>").value = 0.0000;
    }

    if (document.getElementById("<%=txtNewArea5.ClientID %>").value == "") {
              document.getElementById("<%=txtNewArea5.ClientID %>").value = 0.0000;
         }


         Area1 = parseFloat(document.getElementById("<%=txtNewArea1.ClientID %>").value);
          Area2 = parseFloat(document.getElementById("<%=txtNewArea2.ClientID %>").value);
          Area3 = parseFloat(document.getElementById("<%=txtNewArea3.ClientID %>").value);
          Area4 = parseFloat(document.getElementById("<%=txtNewArea4.ClientID %>").value);
          Area5 = parseFloat(document.getElementById("<%=txtNewArea5.ClientID %>").value);

          totalArea = Area1 + Area2 + Area3 + Area4 + Area5;
          document.getElementById("<%=txtNewArea6.ClientID %>").value = totalArea.toFixed(4);
     }

        function NaAreaclick()
        {
            if (confirm("७/१२  बिनशेती (NA ) करायचा आहे काय?") == true)
            {
                document.getElementById("<%=txtNewArea1.ClientID %>").value = 0.0000;
                document.getElementById("<%=txtNewArea2.ClientID %>").value = 0.0000;
                document.getElementById("<%=txtNewArea3.ClientID %>").value = 0.0000;
                document.getElementById("<%=txtNewArea4.ClientID %>").value = 0.0000;
                document.getElementById("<%=txtNewArea5.ClientID %>").value = 0.0000;
                document.getElementById("<%=txtNewArea6.ClientID %>").value = 0.0000;
                document.getElementById("<%=txtNewArea7.ClientID %>").value = 0.0000;
                document.getElementById("<%=txtNewArea8.ClientID %>").value = 0.0000;
                document.getElementById("<%=txtNewArea9.ClientID %>").value = 0.0000;
            }
        }

         function Areaclick() {
             document.getElementById("<%=txtNewArea11.ClientID %>").value = 0.0000
             document.getElementById("<%=txtNewArea12.ClientID %>").value = 0.0000;
         }


       
        function confirm_Save()
        {

            if (!confirm('७/१२ वरील केलेल्या क्षेत्राची दुरुस्ती  योग्य आहे का ? असल्यास OK क्लिक करा.  योग्य  नसल्यास Cancel क्लिक  करा.'))
            {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "notOk";
                 document.forms[0].appendChild(confirm_value);
                 alert('कृपया, क्षेत्राची दुरुस्ती योग्यरित्या करुन माहिती साठवा करा..!');
                 return false;
             }
             else {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "Ok";
                 document.forms[0].appendChild(confirm_value);
                 
             }
            
         }
         

     
        </script>

    <div class="clear_br">

    </div>

    <div class="row">
        &nbsp;<asp:Label ID="Label12" runat="server" Text="टीप. १) सदर गावातील, निवडलेल्या सर्व्हे क्रमांकावर क्षेत्र व एकक योग्य असल्यास,पुढील बाबींची नोंद घ्यावी." Font-Bold="False" ForeColor="Green" Font-Names="Sakal Marathi"></asp:Label>&nbsp;<asp:Label ID="Label11" runat="server" Text="कृषिक ७/१२ चे एकक कायम ठेवुन कृषिक क्षेत्राची योग्य ती दुरुस्ती (कमी/जास्त/वर्गीकरण) करता येइल. अकृषिक ७/१२ चे एकक कायम ठेवुन अकृषिक क्षेत्राची योग्य ती दुरुस्ती (कमी/जास्त) करता येइल.  " Font-Bold="False" ForeColor="#6600CC" Font-Names="Sakal Marathi"></asp:Label><br />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;<asp:Label ID="Label1" runat="server" Text="२) निवडलेल्या सर्व्हे क्रमांकावर क्षेत्र व एकक यांची तफावत असल्यास ,पुढील  बाबींची नोंद घ्यावी." Font-Bold="False" ForeColor="Red" Font-Names="Sakal Marathi"></asp:Label>
        &nbsp;<asp:Label ID="Label3" runat="server" Text="एकक योग्य आहे व क्षेत्र सुद्धा संखे नुसार योग्य आहे परंतु ते योग्य रकाण्यामध्ये भरले नाही अश्या वेळेस जर क्षेत्र हे एककास अनुसरून असल्यास फक्त योग्य रकाना निवडा. 
           उदाहरण:- एकक योग्य आहे:हेक्टर व क्षेत्र हे बिन शेती रकाण्यामध्ये भरले आहे (०. ०४ आर) अशा वेळेस क्षेत्र हे बिन शेती रकाण्यामधून काढून जिरायत, बागायत.. इत्यादी मध्ये भरावे (हस्तलिखित उत्तर-या नुसार) : (०. ०४ हेक्टर ) याचा विचार  करावा व योग्य निर्णय घ्यावा. 
           एकक योग्य आहे परंतु क्षेत्र  संखे नुसार अयोग्य आहे व ते योग्य रकाण्यामध्ये भरले नाही अश्या वेळेस 
           १. जर क्षेत्र बिन शेती रकाण्यामधून काढून जिरायत, बागायत.. इत्यादी मध्ये भरावे (हस्तलिखित उत्तर-या नुसार) लागणार असल्यास क्षेत्राला गुणिले १०० करावे 
           उदाहरण:- एकक योग्य आहे:आर परंतु क्षेत्र हे बिन शेती रकाण्यामध्ये विरुद्ध शेती एककानुसार भरले आहे (०.०८ हेक्टर). अशा वेळेस क्षेत्र हे शेती रकाण्यामधून काढून बिन शेती मध्ये भरताना ८ आर भरावे लागेल किंवा कसे याचा विचार करावा व योग्य निर्णय घ्यावा.
           २. जर क्षेत्र शेती रकाण्यामधून काढून बिन शेती मध्ये भरावे (हस्तलिखित उत्तर-या नुसार) लागणार असल्यास क्षेत्राला भागिले १०० करावे. 
           उदाहरण:- एकक योग्य आहे :हेक्टर परंतु क्षेत्र हे बिन शेती रकाण्यामध्ये विरुद्ध शेती एककानुसार (आर नुसार) भरले आहे (५ आर). अशा वेळेस क्षेत्र हे बिन शेती रकाण्यामधून काढून जिरायत, बागायत.. इत्यादी मध्ये भरताना ०.०५ हेक्टर भरावे लागेल किंवा कसे याचा विचार करावा व योग्य निर्णय घ्यावा . 
           अर्थात हा निर्णय सर्व बाबींचा व अभिलेखाचा विचार करूनच घ्यावा. हि टीप फक्त मार्गदर्शक सूचना वजा आहे. दुरुस्ती हि पूर्णतः आपणास जसे योग्य व उचित वाटते त्यानुसारच  करावी याची कृपया नोंद घ्यावी !!!" ForeColor="#6600CC" Font-Names="Sakal Marathi"></asp:Label><br />    
                                                  
    </div>
    <br />


    <div class="row">
        &nbsp;&nbsp;<asp:label runat="server" text="सर्व्हे क्रमांक"></asp:label> &nbsp;&nbsp;
         
                        <asp:TextBox ID="txtsurvey" runat="server" TabIndex="18" CssClass="form_txt" MaxLength="20" CausesValidation="True" Width="90px"
                            ToolTip="कृपया सर्व्हे क्रमांक टाका"></asp:TextBox>&nbsp;&nbsp;
                        <asp:Button ID="btnSearchSurveyNo" Text="सर्व्हे क्रमांक शोधा" runat="server" OnClick="btnSearchSurveyNo_Click" OnClientClick="return confirm_survey();" ValidationGroup="Valid"
                            ToolTip="सर्वे क्रमांक शोधा" TabIndex="19" CssClass="form_lbl" /> &nbsp;&nbsp;<asp:Label ID="lblSurvey" runat="server" Text=" निवडलेला सर्व्हे क्रमांक :" Visible="false"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblSurveyDisp" runat="server" Text=" " Visible="false"></asp:Label>
        <br />
                <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
                    CssClass="grid" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging"
                    BorderStyle="None" BorderWidth="1px" CellSpacing="3">
                    <FooterStyle />
                    <RowStyle />
                    <PagerStyle VerticalAlign="Top" />
                    <SelectedRowStyle />
                    <HeaderStyle VerticalAlign="Top" />
                    <Columns>
                        <asp:TemplateField HeaderText="निवडा">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkselect" runat="server" CommandName="Select" Enabled="true"
                                    CssClass="form_lbl" Text="निवडा"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
                <br />

        <div class="row">

           <center>
            <asp:button  id ="btnArea"  runat="server" text="७ वरील क्षेत्राची दुरुस्ती" OnClick="btnArea_Click" Enabled="False"   />&nbsp;&nbsp;
            <asp:button  id ="btnOwner"  runat="server" text="भोगवटदारांच्या समोरील क्षेत्राची दुरुस्ती" OnClick="btnOwner_Click" Enabled="False" />
               &nbsp;
               &nbsp;<asp:button  id ="btnform1"  runat="server" text="आकारबंद क्षेत्राची दुरुस्ती" OnClick="btnform1_Click" Enabled="False" Visible="False" />
               &nbsp;</center>
        </div>

         <center>
                        <div id="divpopup_area" class="ontop"></div>
                        <asp:Panel ID="Panel41" runat="server" CssClass="popupPnl_holderhakkden" Visible="False" BackColor="#EFEFEF">
                            <br />
                            <center>
                                <asp:Label ID="Label19" runat="server" Text="७ वरील क्षेत्राची माहिती" Font-Bold="True" CssClass="form_lblhead"></asp:Label></center>
                            <hr />
                            <div class="row">
                                <div class="column" align="right">
                                    <asp:Label ID="Label86" runat="server" Text="क्षेत्राचे एकक निवडा" CssClass="form_lbl" Visible="false"></asp:Label>
                                </div>
                                
                            </div>
                            <div class="clear_br"></div>
                            <div class="row">
                                <div class="column_s_wid6"></div>
                                <!-- <script language="javascript" type="text/javascript">Blink('prem_hint');</script>-->
                                <div class="column_margin10_adj">
                                    <asp:Label ID="lblmut_no2" runat="server" CssClass="form_lbl" Visible="False">फेरफार क्रमांक</asp:Label>
                                </div>
                                <div class="column_womargin">
                                    <asp:TextBox ID="txtmut_no2" runat="server" CssClass="form_txt" Visible="False"></asp:TextBox>
                                </div>
                            </div>
                            <div class="clear_br"></div>
                            <div class="partition">
                                <center>
                                    <asp:Label ID="Label33" runat="server" Text="<u> मुळ ७/१२ वरिल क्षेत्र </u>" CssClass="form_b_color"></asp:Label>
                                </center>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label47" runat="server" Text="जिरायत" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea1" runat="server" CssClass="form_txt_xs" Enabled="False" MaxLength="10">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label56" runat="server" Text="जुडी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea10" runat="server" CssClass="form_txt_xs" Enabled="False" MaxLength="10">0.0000</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label48" runat="server" Text="बागायत" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea2" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label54" runat="server" Text=" पो.ख. वर्ग-१" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea8" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.0000</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label49" runat="server" Text="तरी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea3" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label55" runat="server" Text=" पो.ख. वर्ग-२" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea9" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.0000</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label50" runat="server" Text="वरकस" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea4" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label53" runat="server" Text="आकारणी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea7" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.00</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label51" runat="server" Text="इतर" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea5" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label57" runat="server" Text=" एन. ए .क्षेत्र" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea11" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label52" runat="server" Text=" एकुण लागवड योग्य" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea6" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False"></asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label58" runat="server" Text="आकारणी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea12" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.00</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">&nbsp;</div>
                                    <div class="column_womargin">&nbsp;</div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label59" runat="server" Text="फेरफार क्र" CssClass="form_lbl" Visible="False"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea13" runat="server" MaxLength="10" CssClass="form_txt_xs" Enabled="False" Visible="False"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="partition">
                                <%--class="partition"--%><center>
                                    <asp:Label ID="Label60" runat="server" Text="<u> क्षेत्रात होणारे बदल </u>" CssClass="form_b_color"></asp:Label>
                                </center>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label34" runat="server" Text="जिरायत" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea1" TabIndex="1" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="जिरायत क्षेत्र टाका" CausesValidation="True" AutoPostBack="True">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label43" runat="server" Text="जुडी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea10" TabIndex="9" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="कृपया जुडी टाका" AutoPostBack="True">0.0000</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label35" runat="server" Text="बागायत" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea2" TabIndex="2" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="बागायत क्षेत्र टाका" CausesValidation="True" AutoPostBack="True">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label41" runat="server" Text=" पो.ख. वर्ग-१" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea8" TabIndex="7" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="कृपया पो.ख. वर्ग-१ टाका" AutoPostBack="True">0.0000</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label36" runat="server" Text="तरी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea3" TabIndex="3" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="तरी क्षेत्र टाका" AutoPostBack="True">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label42" runat="server" Text=" पो.ख. वर्ग-२" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea9" TabIndex="8" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="कृपया  पो.ख. वर्ग-२ टाका" AutoPostBack="True">0.0000</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label37" runat="server" Text="वरकस " CssClass="form_lbl" ToolTip="वरकस क्षेत्र टाका"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea4" TabIndex="4" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="क्षेत्र टाका" AutoPostBack="True">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label40" runat="server" Text="आकारणी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea7" TabIndex="6" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="कृपया आकारणी टाका" AutoPostBack="True">0.00</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label38" runat="server" Text="इतर" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea5" TabIndex="5" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="ईतर क्षेत्र टाका" AutoPostBack="True">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label44" runat="server" Text=" एन. ए .क्षेत्र" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea11" TabIndex="10" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="कृपया  एन. ए .क्षेत्र टाका" CausesValidation="True" AutoPostBack="True">0</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label39" runat="server" Text=" एकुण लागवड योग्य" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea6" TabIndex="5" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False" CausesValidation="True" AutoPostBack="True"></asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label45" runat="server" Text="आकारणी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea12" TabIndex="11" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="कृपया आकारणी टाका" AutoPostBack="True">0.00</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label46" runat="server" Text="फेरफार क्र" CssClass="form_lbl" Visible="False"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea13" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False" Visible="False"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clear_br"></div>
                            <div class="row">
                                <center>
                                    <asp:Label ID="Label65" runat="server" CssClass="form_lbl_red_s"></asp:Label>
                                    <asp:Label ID="Label66" runat="server" CssClass="form_lbl_red_s"></asp:Label>
                                </center>
                            </div>
                            <div class="clear_br">
                                <center>
                                    <asp:Button ID="btnKshetraExit" TabIndex="12" OnClick="btnKshetraExit_Click" runat="server" Text="माहिती साठवा" CssClass="form_lbl" ToolTip="माहिती साठवा"></asp:Button>&nbsp;
                        <asp:Button ID="btnCancel" runat="server" Visible="false" Text="रद्द करा" CssClass="form_lbl" OnClick="btnCancel_Click"></asp:Button>
                                    <asp:Button ID="btnback" OnClick="btnback_Click" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा"></asp:Button></center>
                            </div>
                        </asp:Panel>
                    </center>
                    <br />

         


        
                    
    </div>

                    <asp:Panel ID="Panel51" runat="server" CssClass="popupPnl_holderhakkden" Visible="false" BackColor="#EFEFEF">
                        <br />

                       
                        <div class="row">
                           
                            <center>
                                <asp:Label ID="Label2" runat="server" Text="भोगवटादाराची माहिती" CssClass="form_lblhead" Font-Bold="True"></asp:Label></center>
                        </div>
                        <hr />
                        <div style="float: left; margin-left: 1%; width: 43%">
                        </div>
                        <div class="clear">
                        </div>
                        <div class="row">
                            

                            <div class="right_gridnew">
                                <asp:Panel ID="pnlOldBhogvatdar1" runat="server" CssClass="bhogvat_grdpnl" Height="350px" ScrollBars="Auto">
                                    
                                    <asp:GridView ID="gdvOldBhogvatdar1" runat="server" BorderWidth="1px" CssClass="grid"
                                        BorderStyle="None" AutoGenerateColumns="False" CellSpacing="3" OnRowDataBound="gdvOldBhogvatdar1_RowDataBound"
                                        OnRowDeleting="gdvOldBhogvatdar1_RowDeleting" OnRowEditing="gdvOldBhogvatdar1_RowEditing1"
                                        OnSelectedIndexChanged="gdvOldBhogvatdar1_SelectedIndexChanged1" OnSelectedIndexChanging="gdvOldBhogvatdar1_SelectedIndexChanging1"
                                        TabIndex="1">
                                        <Columns>

                                            <asp:TemplateField><HeaderTemplate><asp:Label ID="lblnivda" runat="server" Text="निवडा" CssClass="form_lbl"></asp:Label><asp:CheckBox ID="chkeffect" runat="server" OnCheckedChanged="chkeffect_CheckedChanged" ToolTip="फेरफारात  सहभाग  घेणारे सर्व खातेदार निवडण्यासाठी  येथे निवडा करा."
                                                        AutoPostBack="True" /></HeaderTemplate><ItemTemplate><asp:CheckBox ID="chkselect" runat="server" ToolTip="<%# ((GridViewRow)Container).RowIndex %>" OnCheckedChanged="chkselect_CheckedChanged" AutoPostBack="True" /></ItemTemplate><ItemStyle Width="6%" /></asp:TemplateField>
                                           
                                            <asp:TemplateField HeaderText="खाता. क्र"><ItemTemplate><asp:Label ID="Label1" runat="server" Enabled="false" Text='<%# Eval("seller_khata_no") %>'
                                                        CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text1" runat="server" Enabled="false" Text='<%# Eval("seller_khata_no") %>'
                                                            Visible="false" CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="7%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="पहिले नाव"><ItemTemplate><script type="text/javascript">//<!--
                                                                                                        var devExists = false; var devEditExists = false; var doctype = true; var formName = ""; var textAreaName = ""; var inputModeRadioName = ""; var textFieldArr = new Array(); var comments = new Array(); var commentDivs = new Array(); var rteArr = new Array(); var divRelativePos = false; var acEnabled = false; var dx = false;
                                                                                                        //--></script><div id="rtDiv1"></div><asp:Label ID="Label3" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                                        CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text2" runat="server" Text='<%# Eval("fname") %>' Visible="false"
                                                            CssClass="form_txt_85">
                                                        </asp:TextBox><script type="text/javascript">//<!--
                                                                          textFieldArr[textFieldArr.length] = "grd2text2"; devExists = true;
                                                                          //--></script><script type="text/javascript">                                                                          //<!--
                                                                          rtDiv = document.getElementById('rtDiv1');
                                                                          //--></script></ItemTemplate><ItemStyle Width="12%" HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="मधले   नाव        "><ItemTemplate><asp:Label ID="Label4" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                                        CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text3" runat="server" Text='<%# Eval("mname") %>' Visible="false"
                                                            CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="12%" HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="शेवटचे नाव        "><ItemTemplate><asp:Label ID="Label5" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                                        CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text4" runat="server" Text='<%# Eval("lname") %>' Visible="false"
                                                            CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="12%" HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="टोपण नाव           "><ItemTemplate><asp:Label ID="Label6" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'
                                                        CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text5" runat="server" Text='<%# Eval("topan_name") %>' Visible="false"
                                                            CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="12%" HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" शिल्लक क्षेत्र               "><ItemTemplate><asp:Label ID="Label7" runat="server" Enabled="true" Text='<%# Eval("seller_area_tot") %>'
                                                        CssClass="form_lbl">
                                                    </asp:Label><asp:TextBox ID="grd2text6" runat="server" MaxLength="10" Text='<%# Eval("seller_area_tot") %>'
                                                        Visible="False" CssClass="form_txt_85" AutoPostBack="True" OnTextChanged="grd2text6_TextChanged"
                                                        ToolTip="<%#((GridViewRow)Container).RowIndex %>"></asp:TextBox></ItemTemplate><ItemStyle Width="7%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="आकारणी"><ItemTemplate><asp:Label ID="Label8" runat="server" Enabled="true" Text='<%# Eval("na_assessment") %>'
                                                        CssClass="form_lbl">
                                                    </asp:Label><asp:TextBox ID="grd2text7" runat="server" MaxLength="10" Text='<%# Eval("na_assessment") %>' Visible="false"
                                                        CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="5%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="आणे              " Visible="false"><ItemTemplate><asp:Label ID="Label9" runat="server" Enabled="true" Text='<%# Eval("anne") %>'
                                                        CssClass="form_lbl">
                                                    </asp:Label><asp:TextBox ID="grd2text8" runat="server" MaxLength="10" Text='<%# Eval("anne") %>' Visible="false"
                                                        CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="5%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" पै                 " Visible="false"><ItemTemplate><asp:Label ID="lblColumn9" runat="server" Enabled="true" Text='<%# Eval("pai") %>'
                                                        CssClass="form_lbl">
                                                    </asp:Label><asp:TextBox ID="grd2text9" runat="server" MaxLength="10" Text='<%# Eval("pai") %>' Visible="false"
                                                        CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="5%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="usrno " Visible="False"><ItemTemplate><asp:Label ID="lblColumn10" runat="server" Enabled="true" Text='<%# Eval("usrno") %>'
                                                        CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text10" runat="server" MaxLength="10" Text='<%# Eval("usrno") %>' Visible="true"
                                                            CssClass="form_txt_85"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" पोट. ख.                "><ItemTemplate><asp:Label ID="lblColumn11" runat="server" Enabled="true" Text='<%# Eval("potkharaba") %>'
                                                        CssClass="form_lbl">
                                                    </asp:Label><asp:TextBox ID="grd2text11" runat="server" MaxLength="10" Text='<%# Eval("potkharaba") %>' Visible="false"
                                                        CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="7%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" पोट. ख.                " Visible="False"><ItemTemplate><asp:Label ID="lblColumn13" runat="server" Enabled="true" Text='<%# Eval("tenure_code") %>'
                                                        CssClass="form_lbl">
                                                    </asp:Label><asp:TextBox ID="grd2text13" runat="server" MaxLength="10" Text='<%# Eval("tenure_code") %>' Visible="false"
                                                        CssClass="form_txt_85"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" marked                " Visible="False"><ItemTemplate><asp:Label ID="lblMarked" runat="server"  Text='<%# Eval("marked") %>'
                                                        CssClass="form_lbl">
                                                    </asp:Label><asp:TextBox ID="grd2textMarked" runat="server" MaxLength="10" Text='<%# Eval("marked") %>' Visible="false"
                                                        CssClass="form_txt_85"></asp:TextBox></ItemTemplate></asp:TemplateField>

                                            <asp:TemplateField><ItemTemplate><asp:LinkButton ID="LinkButton1" runat="server" CommandName="select" CssClass="form_lbl"
                                                        Enabled="true" Text="संपादन"></asp:LinkButton></ItemTemplate><ItemStyle Width="7%" /></asp:TemplateField>
                                        </Columns>
                                        <FooterStyle CssClass="gridfooter" />
                                        <PagerStyle CssClass="gridpager" />
                                        <SelectedRowStyle CssClass="gridselectdrow" />
                                        <HeaderStyle CssClass="gridheader" />
                                        <RowStyle CssClass="gridrow" />
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>

                        <div id="divkhata" class="ontop"></div>
                        <%--0809--%>
                        <center>
                            <asp:Button ID="btnbackbgvt" OnClick="btnbackbgvt_Click" runat="server" Text="साठवा करुन पुढे जा" CssClass="form_lbl" ToolTip="साठवा करुन पुढे जा"></asp:Button>

                            <%--0409--%><asp:Button ID="btnbackbog" runat="server" Text="मागे जा"
                                CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnbackbog_Click1"></asp:Button>
                            <%--0409--%>
                        </center>
                    </asp:Panel>
     <div id="divpopup_Form1area" class="ontop"></div>

    <asp:Panel ID="PanelForm1" runat="server" CssClass="popupPnl_holderhakkden" Visible="false" BackColor="#EFEFEF">
        <br />
         <div class="row">
                           
                            <center>
                                <asp:Label ID="Label10" runat="server" Text="आकारबंद क्षेत्राची  माहिती" CssClass="form_lblhead" Font-Bold="True"></asp:Label></center>
                        </div>
                <div class="row">
                    
                        &nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblForm1Tenure" runat="server" Text="भूधारणा"></asp:Label>&nbsp;&nbsp;&nbsp; &nbsp;
                   
                        <asp:DropDownList ID="ddltenure" runat="server" AutoPostBack="True"></asp:DropDownList>
                   
               </div>
               <br/>

                <div class="row">
                   
                        &nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblForm1TotalArea" runat="server" Text="एकुण क्षेत्र"></asp:Label>&nbsp;&nbsp;
                    
                        <asp:TextBox ID="txtForm1TotalArea" runat="server"></asp:TextBox>
                    
               </div>
               <br />


                <div class="row">
                   
                        &nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblForm1PotType" runat="server" Text="पो.ख.प्रकार"></asp:Label>&nbsp;&nbsp;
                   
                        <asp:DropDownList ID="ddluncultivable" runat="server" AutoPostBack="True"></asp:DropDownList>
                   
                 </div>
                    <br/>


                  <div class="row">
                    
                        &nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblForm1PotArea" runat="server" Text="पो.ख.क्षेत्र"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;
                   
                        <asp:TextBox ID="txtForm1PotArea" runat="server"></asp:TextBox>
                   
                  </div>
                  <br />

                  <div class="row">
                  
                        &nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblForm1CultiArea" runat="server" Text="एकुण लागवडी योग्य क्षेत्र"></asp:Label>&nbsp;&nbsp;
                   
                        <asp:TextBox ID="txtForm1CultiArea" runat="server"></asp:TextBox>
                    
                    </div>
                    <br />

                   <div class="row">
                    
                        &nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblForm1CultiAssessment" runat="server" Text="आकारणी"></asp:Label>&nbsp;&nbsp;
                    
                        <asp:TextBox ID="txtForm1Assessment" runat="server"></asp:TextBox>
                   
                    </div>
                    <br />

        <div class="row">
            <center>
                <asp:Button ID="btnForm1Save" runat="server" CssClass="form_lbl" OnClick="btnForm1Save_Click" Text="साठवा" ToolTip="माहिती साठवण्यासाठी येथे क्लिक करा." />
                &nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="btnForm1Back" runat="server" CssClass="form_lbl" OnClick="btnForm1Back_Click" Text="मागे जा" ToolTip="मागे जाण्यासाठी येथे क्लिक करा." />
            </center>
        </div>
        <br />    
           

    </asp:Panel>

    <div class="row">
        <center> 
        <asp:Button ID="btnMainSave" runat="server" Text="साठवा" CssClass="form_lbl" ToolTip="माहिती साठवण्यासाठी येथे क्लिक करा." OnClick="btnMainSave_Click" Enabled="False" Visible="False" OnClientClick="return confirm_Save();" />&nbsp;&nbsp;<asp:Button ID="btnCan" runat="server" Text="रद्द करा" CssClass="form_lbl" ToolTip=" रद्द करण्यासाठी येथे क्लिक करा." OnClick="btnCan_Click"    />
                           &nbsp;&nbsp;</center>
    </div>

    <asp:updatepanel id="UpdatePanel1" runat="server">
    <ContentTemplate>
        <asp:Button ID="btnNotUse" runat="server" Text="Button" Style="display: none" />
       <cc1:modalpopupextender ID="mpe" runat="server" PopupControlID="pnlPopup" TargetControlID="btnNotUse"
                    OkControlID="btnYes" BackgroundCssClass="modalBackground" BehaviorID="ModalPopBehave" />

                <asp:Panel ID="pnlPopup" Visible="false" runat="server" Style="visibility: hidden; background-color: #FFFFFF; width: 40%; height: 20%; border: 3px solid #0DA9D0; border-radius: 12px; padding: 0;">
                    <div style="background-color: #2FBDF1; height: 30px; color: White; line-height: 30px; text-align: center; font-weight: bold; border-top-left-radius: 6px; border-top-right-radius: 6px;">
                        Confirmation
                    </div>
                    <div style="font-family: Arial; font-size: 14pt;">
                        <asp:Label ID="lblpopup" runat="server" Text="Label"></asp:Label>
                    </div>
                    <div style="padding: 6px;" align="right">
                        <asp:Button ID="btnYes" runat="server" Text="OK" Style="background-color: #2FBDF1; border: 1px solid #0DA9D0;" />
                    </div>
                </asp:Panel>
        </ContentTemplate>
        </asp:updatepanel>
    <asp:HiddenField ID="hfRptName" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hfOther" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hfDBATool" runat="server"></asp:HiddenField>
</asp:Content>

