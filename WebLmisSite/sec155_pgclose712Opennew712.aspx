<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_pgclose712Opennew712.aspx.cs" Inherits="pgclose712Opennew712" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script type="text/javascript">
     function checkDate(sender, args) {
       if (sender._selectedDate > new Date()) {
             alert("योग्य  दिनांक  भरा !");
             document.getElementById("<%=txtRevertOrderDate.ClientID%>").value = '';

                    }

                }


            </script>


     <script language="javascript" type="text/javascript">



         function confirm_close() {

             if (!confirm('आदेशातील सर्व सर्व्हे क्रमांक बंद करण्यासाठी साठविल्याची घोषणा करायची आहे का ? घोषणा करायची असल्यास OK क्लिक करा. घोषणा करायची नसल्यास Cancel क्लिक करा.')) {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "notOk";
                 document.forms[0].appendChild(confirm_value);
                 alert('कृपया, आदेशातील सर्व सर्व्हे क्रमांक बंद करण्यासाठी साठवा करुन घोषणा करा.');
                 return false;
             }
             else {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "Ok";
                 document.forms[0].appendChild(confirm_value);
             }
             return true;
         }

         function confirm_closesurvey() {

             if (!confirm('सदर सर्व्हे क्रमांक बंद करण्यासाठी साठवायचा आहे का ? असल्यास OK क्लिक करा. बंद करायचा नसल्यास Cancel क्लिक  करा.')) {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "notOk";
                 document.forms[0].appendChild(confirm_value);
                 alert('कृपया, आदेशातील सर्व्हे क्रमांक बंद करण्यासाठी  निवडुन  साठवा करा.');
                
             }
             else {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "Ok";
                 document.forms[0].appendChild(confirm_value);
             }
             return true;
         }

         function confirm_new712decl() {

             if (!confirm('आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी साठविल्याची घोषणा करायची आहे का ? घोषणा करायची असल्यास OK क्लिक करा. घोषणा करायची नसल्यास Cancel क्लिक  करा.')) {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "notOk";
                 document.forms[0].appendChild(confirm_value);
                 alert('कृपया, आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी साठवा करुन घोषणा करा.');
                 return false;
             }
             else {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "Ok";
                 document.forms[0].appendChild(confirm_value);
             }
             return true;
         }
        

          </script>


    <div class="clear_br">
    </div>

    <asp:RadioButtonList ID="rbtnSelectChoise" AutoPostBack="true" OnSelectedIndexChanged="rbtnSelectChoise_SelectedIndexChanged" runat="server">
        <asp:ListItem Text="आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे" Value="0" Selected="True"></asp:ListItem>
        <asp:ListItem Text="आदेशाने जुने बंद केलेले ७/१२ पुन्हा चालु करणे व नवीन तयार केलेले पोटहिस्से बंद करणे" Value="1"></asp:ListItem>
    </asp:RadioButtonList>

    
<asp:Panel ID="pnlCreate" runat="server" Visible="false">

    


     <div class="row">
          
               <asp:Panel ID="pnlOptions" runat="server">
                   &nbsp;&nbsp;<asp:Label ID="lblParshishtDisp" runat="server" CssClass="form_lbl" Text="परिशिष्ट क्रमांक :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblParshisht" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>  <br />
                   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   <asp:Button ID="btnClose712" runat="server" CssClass="form_lbl" Enabled="true" OnClick="btnClose712_Click" Text="आदेशाने जुना ७/१२ बंद करणे" ToolTip="आदेशाने जुना ७/१२ बंद करण्यासाठी येथे क्लिक करा." Width="298px" />
                   &nbsp;&nbsp;&nbsp; &nbsp;<asp:Button ID="btnSavedColseSave" runat="server" CssClass="form_lbl" OnClick="btnSavedColseSave_Click" Text="७/१२ बंद करण्यासाठी साठवलेले सर्व्हे क्रमांक व माहिती" ToolTip="७/१२ बंद करण्यासाठी साठवलेले सर्व्हे क्रमांक व माहिती बघण्यासाठी येथे क्लिक करा." Width="471px" />
                   &nbsp;&nbsp;<asp:Button ID="btnDeclSave" runat="server" CssClass="form_lbl" OnClick="btnDeclSave_Click" OnClientClick="return confirm_close(click);" Text="आदेशातील सर्व सर्व्हे क्रमांक बंद करण्यासाठी साठविल्याची घोषणा  करणे" ToolTip="आदेशातील सर्व सर्व्हे क्रमांक बंद करण्यासाठी साठविल्याची घोषणा करण्यासाठी येथे क्लिक करा." Width="553px" />
                   <br />
                   <br />
                   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;<asp:Button ID="btnOpen712" runat="server" Text="आदेशाने नवीन पोट हिस्सा तयार करणे" ToolTip="आदेशाने नवीन पोट हिस्सा तयार करण्यासाठी येथे क्लिक करा." CssClass="form_lbl" OnClick="btnOpen712_Click1" Width="298px" />&nbsp;&nbsp;&nbsp; &nbsp;<asp:Button ID="btnSavedOpenSurvey" runat="server" CssClass="form_lbl"  Text="नवीन पोट हिस्सा तयार करण्यासाठी साठवलेले सर्व्हे क्रमांक व माहिती" ToolTip="नवीन पोट हिस्सा तयार करण्यासाठी साठवलेले सर्व्हे क्रमांक व माहिती बघण्यासाठी येथे क्लिक करा." Width="471px" OnClick="btnSavedOpenSurvey_Click" />
                   &nbsp;&nbsp;&nbsp; &nbsp;<asp:Button ID="btnDeclOpen" runat="server" CssClass="form_lbl"  OnClientClick="return confirm_new712decl(click);" Text="आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी साठविल्याची घोषणा  करणे" ToolTip="आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी साठविल्याची घोषणा करणे" Width="553px" OnClick="btnDeclOpen_Click" /><br /></asp:Panel>
               
       </div>


     <div class="clear_br">
    </div>
    <br />
                        <br /><br /><br /><br /><br /><br /><br />

                    <div id="divpopup_chklOwnerMutNo" class="close7" ></div>
       
                    <div class="row">
                        <br/>
                        <br/>
                        <asp:Panel ID="pnlSurveySelection" runat="server" CssClass="popupPnl_bhudarna_survey"  Visible="false">
                            <center>
                                <br />
                                <br />
                                <asp:Label ID="lblSurveyCloseOption" runat="server" Text="आदेशाने जुना ७/१२ बंद  करणे" CssClass="form_bl_color"></asp:Label><br />
                            </center>
                            <div class="row">
                         &nbsp;<asp:Label  ID="lblSurveyDisp" runat="server" Text="सर्व्हे क्रमांक:"></asp:Label> &nbsp; <asp:TextBox ID="txtsurvey" runat="server" TabIndex="18" CssClass="form_txt" MaxLength="20" CausesValidation="True" Width="90px"
                            ToolTip="कृपया सर्व्हे क्रमांक टाका."   ></asp:TextBox> &nbsp;<asp:Button ID="btnSearchSurveyNo" Text="शोधा" runat="server" 
                            ToolTip="सर्वे क्रमांक शोधण्यासाठी येथे क्लिक करा."  CssClass="form_lbl" OnClick="btnSearchSurveyNo_Click" Width="42px" /> &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;<asp:Button ID="btnBacktoOptions1" runat="server" CssClass="form_lbl" OnClick="btnBacktoOptions1_Click" Text="मागे जा" Visible="false" Width="59px"  ToolTip="मागील मेनुवर जाण्यासाठी येथे क्लिक करा."/>
                            </div>

                            <div class="row">
                                
                                <br />
                                &nbsp;&nbsp;<asp:Label ID="lblParshishtNoDisp" runat="server" CssClass="form_lbl" Text="परिशिष्ट क्रमांक :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblParshishtNo" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>  <br />
                                &nbsp;&nbsp;<asp:Label ID="lblSurveyCloseDisp" runat="server" CssClass="form_lbl" Text="७/१२ बंद करण्यासाठी निवडलेला सर्व्हे क्रमांक व माहिती :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblSurveyClose" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>  <br />
                                 &nbsp;&nbsp;&nbsp;<asp:Label ID="lblTenureCloseDisp" runat="server" CssClass="form_lbl" Text="भूधारणा :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblTenureClose" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>
                                 &nbsp;&nbsp;&nbsp;<asp:Label ID="lblUnitCloseDisp" runat="server" CssClass="form_lbl" Text="क्षेत्र एकक :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblUnitClose" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>
                                 &nbsp;&nbsp;&nbsp;<asp:Label ID="lblAreaTypeCloseDisp" runat="server" CssClass="form_lbl" Text="क्षेत्र प्रकार :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblAreaTypeClose" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>
                                 &nbsp;&nbsp;&nbsp;<asp:Label ID="lblCultiAreaCloseDisp" runat="server" CssClass="form_lbl" Text="लागवडीयोग्य क्षेत्र :" Visible="false" Font-Names="Sakal Marathi"></asp:Label> &nbsp;&nbsp;<asp:Label ID="lblCultiAreaClose" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>
                                &nbsp; &nbsp;&nbsp;<asp:Label ID="lblCultiAssesmentCloseDisp" runat="server" CssClass="form_lbl" Text=" आकारणी :" Visible="false" Font-Names="Sakal Marathi"></asp:Label> &nbsp;&nbsp;<asp:Label ID="lblCultiAssesmentClose" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>
                                 &nbsp;&nbsp;&nbsp;<asp:Label ID="lblPotkharabaCloseDisp" runat="server" CssClass="form_lbl" Text="पोटखराबा क्षेत्र :" Visible="false" Font-Names="Sakal Marathi"></asp:Label> &nbsp;&nbsp;<asp:Label ID="lblPotkharabaClose" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label><br />
                                <br />
                                <center><asp:Button ID="btnSaveClose712" runat="server" Text=" ७/१२ बंद करणे" CssClass="form_lbl"  Enabled="true" OnClick="btnSaveClose712_Click" Visible="False" OnClientClick="return confirm_closesurvey(click);" />&nbsp;&nbsp;&nbsp;<asp:Button ID="btnBacktoOptions" runat="server" Text="मागे जा" Visible="false" CssClass="form_lbl" OnClick="btnBacktoOptions_Click"  />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </center>
                                <br />
                            </div>
                   
                            <br />
                    
    

  
            <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
                    CssClass="grid" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging"
                    BorderStyle="None" BorderWidth="1px" CellSpacing="3" >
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
       

                      

                             </asp:Panel>


                         </div>
                <br />

     <div id="divpopup_pnlgdvClosesurvey" class="ontop" ></div>
    <div class="row">
                           <br />

                        <asp:Panel ID="pnlgdvSavedClosesurvey" runat="server" Visible="false"  CssClass="popupPnl_bhudarna_survey">
                            <br />
                            <center><asp:Label ID="lblSavedclose712Disp" runat="server" CssClass="form_bl_color" Text="७/१२ बंद करण्यासाठी साठवलेले सर्व्हे क्रमांक व माहिती" Visible="false" Font-Names="Sakal Marathi"></asp:Label></center>&nbsp;&nbsp;<br />
                             
                                &nbsp;<asp:Label ID="lblSaved712TransNoDisp" runat="server" CssClass="form_lbl" Text="परिशिष्ट क्रमांक :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblSaved712TransNo" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>  <br />
                         <asp:GridView ID="gdvClosesurvey" runat="server" AutoGenerateColumns="False" CellPadding="1" AllowPaging="True" 
                    CssClass="grid" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging"
                    BorderStyle="None" BorderWidth="1px" CellSpacing="3" OnPageIndexChanging="gdvClosesurvey_PageIndexChanging" OnRowDeleting="gdvClosesurvey_RowDeleting" >

                    <FooterStyle />
                    <RowStyle />
                    <PagerStyle VerticalAlign="Top" />
                    <SelectedRowStyle />
                    <HeaderStyle VerticalAlign="Top" />

                           
                        <PagerSettings FirstPageText="First" LastPageText="Last"  />
                    <Columns>
                        
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("oldsurvey") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="भूधारणा">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("oldtenure") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="क्षेत्र एकक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("oldunit") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="लागवडीयोग्य क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("oldculti_area") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="आकारणी">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("oldassessment") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पोटखराबा क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("potkharaba") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="एन.ए.क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("oldna_area_h") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="एन.ए.आकारणी">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("oldna_assessment") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="क्षेत्र प्रकार ">
                            <ItemTemplate >
                                <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("oldarea_type") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                         <asp:CommandField   ShowDeleteButton="True" Visible="true" ShowHeader="True" HeaderText="मिटवा"
                                        DeleteText="नष्ट करा"></asp:CommandField>

                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>

                            <br />

                             <center><asp:Button ID="btnBackToClose712Panel" runat="server" Text="मागे जा" Visible="false" CssClass="form_lbl" OnClick="btnBackToClose712Panel_Click"  />
                            &nbsp;&nbsp;&nbsp;&nbsp; </center>

                            </asp:Panel>
        </div>

                            <br />



     <br />

    <div id="divpopup_NewSurvey" class="ontop" ></div>
    <div class="row">
      
                         <asp:Panel ID="panelNewSurvey" runat="server" Visible="false" BorderWidth="1px" Width="1200px" ScrollBars="Auto" CssClass="popupPnl_bhudarna_survey">

                             <br />
                               <center><asp:Label ID="lblNewSurveyOpen" runat="server" CssClass="form_bl_color" Text="आदेशाने नवीन पोट हिस्सा तयार करणे" Visible="false" Font-Names="Sakal Marathi"></asp:Label></center>&nbsp;&nbsp;<br />
                             
                                &nbsp;&nbsp;<asp:Label ID="lblNewSurveyParshishtDisp" runat="server" CssClass="form_lbl" Text="परिशिष्ट क्रमांक :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblNewSurveyParshisht" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblTotalOldAreaHectorDisp" runat="server" CssClass="form_lbl" Text="बंद ७/१२ एकूण क्षेत्र (हे.आर.चौ.मी एककात) :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblTotalOldAreaHector" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <br />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Label ID="lblTotalOldAreaRDisp" runat="server" CssClass="form_lbl" Text="बंद ७/१२ एकूण क्षेत्र (आर.चौ.मी एककात ) :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblTotalOldAreaR" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>  &nbsp;&nbsp;&nbsp;<br />
                                      &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="LblavailableAreaHDisp" runat="server" CssClass="form_lbl" Font-Names="Sakal Marathi" Text="नवीन ७/१२ तयार करण्यास एकूण उपलब्ध क्षेत्र (हे.आर.चौ.मी एककात ) :" Visible="false"></asp:Label>
                             &nbsp;&nbsp;<asp:Label ID="LblavailableAreaH" runat="server" CssClass="form_lbl" Font-Names="Sakal Marathi" ForeColor="#CC0099" Visible="False"></asp:Label>
                             &nbsp;&nbsp;&nbsp;<br />
                                      &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="LblavailableAreaRDisp" runat="server" CssClass="form_lbl" Font-Names="Sakal Marathi" Text="नवीन ७/१२ तयार करण्यास एकूण उपलब्ध क्षेत्र (आर.चौ.मी एककात ) :" Visible="false"></asp:Label>
                             &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="LblavailableAreaR" runat="server" CssClass="form_lbl" Font-Names="Sakal Marathi" ForeColor="#CC0099" Visible="False"></asp:Label>
                             &nbsp;&nbsp;&nbsp;<br />&nbsp;<br /><div class="clear_br">
                             </div>
                             &nbsp;<asp:Label ID="lblSurvey" runat="server" CssClass="form_lbl">सर्व्हे क्रमांक</asp:Label>&nbsp;
                      <asp:TextBox ID="txtNewSurvey" TabIndex="16" runat="server" Width="50px" ToolTip="कृपया सर्व्हे क्रमांक टाका" CausesValidation="True" MaxLength="20" AutoPostBack="True" OnTextChanged="txtNewSurvey_TextChanged" Height="22px"></asp:TextBox><div class="clear_br"></div>&nbsp; 
                      
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtsurvey" Display="None"
                        CssClass="form_lbl" ErrorMessage="सर्व्हे क्रमांक टाका...!!!" SetFocusOnError="false" ValidationGroup="Valid"></asp:RequiredFieldValidator>
                                <asp:Label ID="lblsub" runat="server" CssClass="form_lbl">उपविभाग</asp:Label>&nbsp;&nbsp;&nbsp;
                         <asp:TextBox ID="txtpin1" runat="server" TabIndex="5" Visible="true" Width="30px" AutoPostBack="True" Enabled="False" OnTextChanged="txtpin1_TextChanged"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin2" runat="server"  TabIndex="5" Visible="true" Width="30px" AutoPostBack="True" Enabled="False" OnTextChanged="txtpin2_TextChanged"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin3" runat="server"  TabIndex="5" Visible="true" Width="30px" AutoPostBack="True" Enabled="False" OnTextChanged="txtpin3_TextChanged"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin4" runat="server"  TabIndex="5" Visible="true" Width="30px" AutoPostBack="True" Enabled="False" OnTextChanged="txtpin4_TextChanged"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin5" runat="server"  TabIndex="5" Visible="true" Width="30px" AutoPostBack="True" Enabled="False" OnTextChanged="txtpin5_TextChanged"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin6" runat="server"  TabIndex="5" Visible="true" Width="30px" AutoPostBack="True" Enabled="False" OnTextChanged="txtpin6_TextChanged"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin7" runat="server"  TabIndex="5" Visible="true" Width="30px" AutoPostBack="True" Enabled="False" OnTextChanged="txtpin7_TextChanged"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin8" runat="server"  TabIndex="5" Visible="true" Width="30px" AutoPostBack="True" Enabled="False" OnTextChanged="txtpin8_TextChanged"></asp:TextBox>
                                 &nbsp; <asp:Button ID="btnGo" runat="server" Text=" पुढे जा" OnClick="btnGo_Click" Enabled="False" />
                                <div class="clear_br">
                    
                         &nbsp;&nbsp;<asp:Label ID="Label1" runat="server" CssClass="form_lbl" Text="भूधारणा" Visible="true"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                             <asp:DropDownList ID="drpTenure" runat="server" Visible="true" Enabled="False" OnSelectedIndexChanged="drpTenure_SelectedIndexChanged" AutoPostBack="True">
                                                            <asp:ListItem Value="0">--निवडा--</asp:ListItem>
                                                            <asp:ListItem Value="1">भोगवटादार वर्ग -1</asp:ListItem>
                                                            <asp:ListItem Value="2">भोगवटादार वर्ग - 2</asp:ListItem>
                                                            <asp:ListItem Value="3">सरकार</asp:ListItem>
                                                            <asp:ListItem Value="4">सरकारी पट्टेदार</asp:ListItem>
                                                        </asp:DropDownList>
                             <div class="clear_br">
                    
                                                                                                                     </div>                                                                                             </div>
                             &nbsp;&nbsp;<asp:Label ID="lblUnit" runat="server" CssClass="form_lbl" Text="क्षेत्र एकक" Visible="true"></asp:Label>&nbsp;&nbsp;&nbsp;
                             <asp:DropDownList ID="drpAreaUnit" runat="server" Visible="true" Enabled="False" AutoPostBack="True" OnSelectedIndexChanged="drpAreaUnit_SelectedIndexChanged">
                                                            <asp:ListItem Value="0">--निवडा--</asp:ListItem>
                                                            <asp:ListItem Value="1">हे.आर.चौ.मी</asp:ListItem>
                                                            <asp:ListItem Value="2">आर.चौ.मी</asp:ListItem>
                                                        </asp:DropDownList>
                             <div class="clear_br">
                    
                                                                                                                     </div>

                              &nbsp;&nbsp;<asp:Label ID="lblAreaType" runat="server" CssClass="form_lbl" Text="क्षेत्र प्रकार" Visible="true"></asp:Label>&nbsp;&nbsp;&nbsp;
                             <asp:DropDownList ID="drpAreaType" runat="server" Visible="true" AutoPostBack="True" Enabled="False" OnSelectedIndexChanged="drpAreaType_SelectedIndexChanged">
                                                            <asp:ListItem Value="0">--निवडा--</asp:ListItem>
                                                            <asp:ListItem Value="1">लागवडी योग्य क्षेत्र </asp:ListItem>
                                                            <asp:ListItem Value="2">एन. ए. क्षेत्र</asp:ListItem>
                                                        </asp:DropDownList>
                             <div class="clear_br">
                    
                                                                                                                     </div>

                             &nbsp;&nbsp;<asp:Label ID="Label2" runat="server" CssClass="form_lbl" Text="क्षेत्र" Visible="true"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                             <asp:Label ID="lblCultiArea" runat="server" Text="लागवडीयोग्य क्षेत्र"></asp:Label> &nbsp;<asp:TextBox ID="txtCultiArea" runat="server" Enabled="False" AutoPostBack="True" OnTextChanged="txtCultiArea_TextChanged">0.0000</asp:TextBox>
                             <asp:Label ID="lblCultiAssesment" runat="server" Text=" आकारणी"></asp:Label> &nbsp;<asp:TextBox ID="txtAssesment" runat="server" Enabled="False" AutoPostBack="True" OnTextChanged="txtAssesment_TextChanged">0.00</asp:TextBox>
                             <asp:Label ID="lblPotkharaba" runat="server" Text="पोटखराबा क्षेत्र"></asp:Label> &nbsp;<asp:TextBox ID="txtPotkharaba" runat="server" Enabled="False" AutoPostBack="True" OnTextChanged="txtPotkharaba_TextChanged">0.0000</asp:TextBox><br/> <div class="clear_br">
                             <%-- <asp:RegularExpressionValidator ID="regev" runat="server" CssClass="form_lbl" Visible="true" ControlToValidate="txtCultiArea" ErrorMessage="योग्य फेरफार क्रमांक टाका." ValidationExpression="^[0-9]*$" ValidationGroup="a"></asp:RegularExpressionValidator>--%>
                                                                                                                     </div>
                             &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblNA" runat="server" Text="एन. ए. क्षेत्र"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;<asp:TextBox ID="txtNA" runat="server" Enabled="False" AutoPostBack="True" OnTextChanged="txtNA_TextChanged">0.00</asp:TextBox>
                             <asp:Label ID="LblNAAssesment" runat="server" Text="आकारणी"></asp:Label> &nbsp;<asp:TextBox ID="txtNAAssesment" runat="server" Enabled="False" AutoPostBack="True">0.00</asp:TextBox>
                             <div class="clear_br">
                    
                                                                                                                     </div>

                             <div class="row">
                                 <center>
                                 <asp:Button ID="btnSave" runat="server" Text="साठवा" OnClick="btnSave_Click" Enabled="False"   CssClass="form_lbl" ToolTip="साठवा करण्यासाठी येथे क्लिक करा ." /> &nbsp;&nbsp;
                                 <asp:Button ID="btnCancel" runat="server" Text="रद्द करा" OnClick="btnCancel_Click" Enabled="False"   CssClass="form_lbl" ToolTip="रद्द करण्यासाठी येथे क्लिक करा ." />&nbsp;&nbsp;
                                    <asp:Button ID="btnBackNewSurvey" runat="server" Text="मागे जा" Visible="false" CssClass="form_lbl"  ToolTip="मागे जाण्यासाठी येथे क्लिक करा ." OnClick="btnBackNewSurvey_Click"  />
                                     </center>
                             </div>
                             <br />

                              
                               <asp:RegularExpressionValidator ID="RegularExpressionValidatorpin" runat="server" ControlToValidate="txtNewSurvey" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" />
                    <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server" TargetControlID="RegularExpressionValidatorpin"></cc1:ValidatorCalloutExtender>

                               <asp:RegularExpressionValidator ID="RegularExpressionValidatorpin1" runat="server" ControlToValidate="txtpin1" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" />
                    <cc1:ValidatorCalloutExtender ID="vcemutreason" runat="server" TargetControlID="RegularExpressionValidatorpin1"></cc1:ValidatorCalloutExtender>

                             <asp:RegularExpressionValidator ID="RegularExpressionValidatorpin2" runat="server" ControlToValidate="txtpin2" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" />
                    <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="server" TargetControlID="RegularExpressionValidatorpin2"></cc1:ValidatorCalloutExtender>

                             <asp:RegularExpressionValidator ID="RegularExpressionValidatorpin3" runat="server" ControlToValidate="txtpin3" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" />
                    <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender3" runat="server" TargetControlID="RegularExpressionValidatorpin3"></cc1:ValidatorCalloutExtender>

                             <asp:RegularExpressionValidator ID="RegularExpressionValidatorpin4" runat="server" ControlToValidate="txtpin4" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" />
                    <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender4" runat="server" TargetControlID="RegularExpressionValidatorpin4"></cc1:ValidatorCalloutExtender>

                             <asp:RegularExpressionValidator ID="RegularExpressionValidatorpin5" runat="server" ControlToValidate="txtpin5" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" />
                    <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender5" runat="server" TargetControlID="RegularExpressionValidatorpin5"></cc1:ValidatorCalloutExtender>

                             <asp:RegularExpressionValidator ID="RegularExpressionValidatorpin6" runat="server" ControlToValidate="txtpin6" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" />
                    <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender6" runat="server" TargetControlID="RegularExpressionValidatorpin6"></cc1:ValidatorCalloutExtender>

                             <asp:RegularExpressionValidator ID="RegularExpressionValidatorpin7" runat="server" ControlToValidate="txtpin7" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" />
                    <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender7" runat="server" TargetControlID="RegularExpressionValidatorpin7"></cc1:ValidatorCalloutExtender>

                             <asp:RegularExpressionValidator ID="RegularExpressionValidatorpin8" runat="server" ControlToValidate="txtpin8" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%.+-]*$"     ErrorMessage="*कृपया फक्त अंक अक्षरे किंवा  / भरा." Visible="True" />
                    <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender8" runat="server" TargetControlID="RegularExpressionValidatorpin8"></cc1:ValidatorCalloutExtender>

                            </asp:Panel>
           
                       
    </div>

    <br />
    <div id="divpopup_pnlgdvOpensurvey" class="ontop" ></div>
    <div class="row">
                           <br />

                        <asp:Panel ID="pnlgdvOpensurvey" runat="server" Visible="false"  CssClass="popupPnl_bhudarna_survey">
                            <br />
                            <center><asp:Label ID="lblSavedOpen712Disp" runat="server" CssClass="form_bl_color" Text="आदेशाने नवीन पोट हिस्सा तयार करण्यासाठी साठवलेले सर्व्हे क्रमांक व माहिती" Visible="false" Font-Names="Sakal Marathi"></asp:Label></center>&nbsp;&nbsp;<br />
                             
                                &nbsp;<asp:Label ID="lblParshishtOpenDisp" runat="server" CssClass="form_lbl" Text="परिशिष्ट क्रमांक :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblParshishtOpen" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>  <br />
                         <asp:GridView ID="gdvNewSurveySaved" runat="server" AutoGenerateColumns="False" CellPadding="1" AllowPaging="True" 
                    CssClass="grid" 
                    BorderStyle="None" BorderWidth="1px" CellSpacing="3" OnPageIndexChanging="gdvNewSurveySaved_PageIndexChanging" OnSelectedIndexChanging="gdvNewSurveySaved_SelectedIndexChanging" OnRowDeleting="gdvNewSurveySaved_RowDeleting"  >

                    <FooterStyle />
                    <RowStyle />
                    <PagerStyle VerticalAlign="Top" />
                    <SelectedRowStyle />
                    <HeaderStyle VerticalAlign="Top" />

                           
                        <PagerSettings FirstPageText="First" LastPageText="Last"  />
                    <Columns>
                        
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("newsurvey") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="भूधारणा">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("newtenure") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="क्षेत्र एकक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("newunit") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="लागवडीयोग्य क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("newculti_area") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="आकारणी">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("newassessment") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पोटखराबा क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("newpotkharaba") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="एन.ए.क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("newna_area_h") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="एन.ए.आकारणी">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("newna_assessment") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="क्षेत्र प्रकार ">
                            <ItemTemplate >
                                <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("newarea_type") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>

                         <asp:CommandField   ShowDeleteButton="True" Visible="true" ShowHeader="True" HeaderText="मिटवा"
                                        DeleteText="नष्ट करा"></asp:CommandField>
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>

                            <br />
                            
                             <center><asp:Button ID="btnOpenSurveySavedBack" runat="server" Text="मागे जा" Visible="false" CssClass="form_lbl" OnClick="btnOpenSurveySavedBack_Click"  />
                            &nbsp;&nbsp;&nbsp;&nbsp; </center>

                            </asp:Panel>
        </div>

                            <br />
    <div id="divpopup_pnlOpensurveyDecl" class="ontop" ></div>
    <div class="row">
         <br />

                        <asp:Panel ID="pnlOpensurveyDecl" runat="server" Visible="false"  CssClass="popupPnl_bhudarna_survey">
                            <br />
                            <center><asp:Label ID="lblNew712decl" runat="server" CssClass="form_bl_color" Text="आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी साठविल्याची घोषणा करणे" Visible="false" Font-Names="Sakal Marathi"></asp:Label></center>&nbsp;&nbsp;<br />
                             &nbsp;<asp:Label ID="lblOpenSurveyDeclPershishtDisp" runat="server" CssClass="form_lbl" Text="परिशिष्ट क्रमांक :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblOpenSurveyDeclPershisht" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>  &nbsp;<br />
                             &nbsp;<asp:Label ID="lblOfficerDisp" runat="server" CssClass="form_lbl" Text="सक्षम अधिकारी   :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;

                            <asp:DropDownList ID="drpOfficersTypes" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpOfficersTypes_SelectedIndexChanged" >
                                 <asp:ListItem Value="0">--निवडा--</asp:ListItem>
                                 <asp:ListItem Value="1">जिल्हाधिकारी</asp:ListItem>
                                 <asp:ListItem Value="2">उपविभागीय अधिकारी</asp:ListItem>
                                 <asp:ListItem Value="3">तहसिलदार</asp:ListItem>
                                 <asp:ListItem Value="4">अप्पर तहसीलदार</asp:ListItem>
                                 <asp:ListItem Value="5">उपसंचालक भूमि अभिलेख</asp:ListItem>
                                 <asp:ListItem Value="6">अधीक्षक भूमि अभिलेख</asp:ListItem>
                                 <asp:ListItem Value="7">उपअधीक्षक&nbsp; भूमि अभिलेख</asp:ListItem>
                                
                            </asp:DropDownList>
                            <asp:Label ID="lblselectedOfficer" runat="server" CssClass="form_lbl" Visible="False"  Text=" " Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>  &nbsp;<br /> 
                             &nbsp;<asp:Label ID="lblReson" runat="server" CssClass="form_lbl" Text="आदेशाचा प्रकार  :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:DropDownList ID="drpAadeshType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpAadeshType_SelectedIndexChanged">
                                 <asp:ListItem Value="0">--निवडा--</asp:ListItem>
                                 <asp:ListItem Value="1">बिनशेती आदेश </asp:ListItem>
                                 <asp:ListItem Value="2">भूसंपादन आदेश</asp:ListItem>
                                 <asp:ListItem Value="3">फाळणी १२ आदेश</asp:ListItem>
                                 <asp:ListItem Value="4">क.जा.प. आदेश</asp:ListItem>
                                 <asp:ListItem Value="5">पोटहिस्सा पत्रक आदेश</asp:ListItem>
                                 <asp:ListItem Value="6">आकारफोड आदेश</asp:ListItem>
                                 <asp:ListItem Value="7">जमिन मंजूरी आदेश</asp:ListItem>
                                 <asp:ListItem Value="8">पुनर्वसन जमिन वाटप आदेश</asp:ListItem>
                                 <asp:ListItem Value="9">एकत्रीकरण आदेश</asp:ListItem>
                                <asp:ListItem Value="10">दुरूस्ती योजना आदेश</asp:ListItem>
                                 <%-- 18-07-2025 --%>
                               <%--  <asp:ListItem Value="11">इतर</asp:ListItem>--%>
                            </asp:DropDownList>

                            &nbsp; &nbsp;<asp:Label ID="lblSelectedAadeshtype" runat="server" CssClass="form_lbl" Text=" " Visible="false" Font-Names="Sakal Marathi" ForeColor="#CC0099"></asp:Label>
                            <br />


                              
                            
                                <asp:Label ID="lblDate" runat="server" CssClass="form_lbl" Text="आदेश दिनांक"></asp:Label>
                           
                                <asp:TextBox ID="txtOrderdate" runat="server" CssClass="form_txt_160" TabIndex="5" ValidationGroup="Check"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="reqOrderdate" runat="server" ControlToValidate="txtOrderdate"
                                    Display="None" ErrorMessage="कृपया दिनांक निवडा. " SetFocusOnError="True" ValidationGroup="Check">*</asp:RequiredFieldValidator>
                                <img id="imgCal" src="Image/calender.jpg" />
                           
                            
                        <br />



                            &nbsp;&nbsp;<asp:Label ID="lblTalathiRemark" runat="server" CssClass="form_lbl" Text="ग्राम महसूल अधिकारी शेरा" Visible="false" Font-Names="Sakal Marathi" ></asp:Label>&nbsp;&nbsp; <asp:TextBox ID="txtTalathiRemark" runat="server" TextMode="MultiLine" Width="758px" Enabled="False" OnTextChanged="txtTalathiRemark_TextChanged" AutoPostBack="True"></asp:TextBox>


                            <br />

                             <div class="row">
                                 <center>
                                 <asp:Button ID="btnSaveOpenDecl" runat="server" Text="साठवा"  Enabled="False"   CssClass="form_lbl" ToolTip="साठवा करण्यासाठी येथे क्लिक करा ." OnClick="btnSaveOpenDecl_Click" OnClientClick="return confirm_new712decl(click);" /> &nbsp;&nbsp;
                                 <asp:Button ID="btnBackOpenDecl" runat="server" Text="मागे जा" Visible="false" CssClass="form_lbl"  ToolTip="मागे जाण्यासाठी येथे क्लिक करा ." OnClick="btnBackOpenDecl_Click"   />
                                     </center>
                             </div>
                            </asp:Panel>


    </div>

    </asp:Panel>

    <asp:Panel runat="server" ID="pnlRevertBack" Visible="false" BorderStyle="Dotted" BorderColor="White">
        <br />

        <center><asp:Label ID="Label6" runat="server" CssClass="form_bl_color" Text="आदेशाने जुने बंद केलेले ७/१२ पुन्हा चालु करणे व नवीन तयार केलेले पोटहिस्से बंद करणे" Font-Names="Sakal Marathi"></asp:Label></center>
       
        <br />
        <asp:Label runat="server" CssClass="form-lable" Text="आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे या फेरफाराने सदर गावातील प्रमाणित केलेले फेरफार क्रमांक :" Font-Bold="true"></asp:Label><br />
        <asp:DropDownList ID="ddlMutNO" CssClass="form-control" runat="server" OnSelectedIndexChanged="ddlMutNO_SelectedIndexChanged" AutoPostBack="true">
            
        </asp:DropDownList>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

       <asp:Label ID="lblSelectedMutNoDisp" runat="server" CssClass="form-label" Font-Bold="true" Text="निवडलेला फेरफार क्रमांक : "></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp; <asp:Label ID="lblSelectedMutNo" runat="server" CssClass="form-label" Font-Bold="true" Text=""></asp:Label><br /><br />

        <asp:Panel ID="pnlgdvRevertClosedSurvey" runat="server" Visible="false"  >
                            <br />
                            &nbsp;<asp:Label ID="lblgdvRevertClosedOpenSurvey" runat="server" CssClass="form_bl_color" Text="निवडलेल्या सदर फेरफार क्रमांकाने साठवलेली माहिती व अपेक्षित स्थिती बदल :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<br />
                             
                                &nbsp;<asp:Label ID="Label4" runat="server" CssClass="form_lbl" Text="परिशिष्ट क्रमांक :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:Label ID="Label5" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>  <br />
                         <asp:GridView ID="gdvRevertClosedSurvey" runat="server" AutoGenerateColumns="False" CellPadding="1" AllowPaging="True" 
                    CssClass="grid" OnSelectedIndexChanging="gdvRevertClosedSurvey_SelectedIndexChanging"
                    BorderStyle="None" BorderWidth="1px" CellSpacing="3" OnPageIndexChanging="gdvRevertClosedSurvey_PageIndexChanging" OnRowDeleting="gdvRevertClosedSurvey_RowDeleting" >

                    <FooterStyle />
                    <RowStyle />
                    <PagerStyle VerticalAlign="Top" />
                    <SelectedRowStyle />
                    <HeaderStyle VerticalAlign="Top" />

                           
                        <PagerSettings FirstPageText="First" LastPageText="Last"  />
                    <Columns>
                        
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("survey") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="भूधारणा">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("tenure") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="क्षेत्र एकक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("unit") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="लागवडीयोग्य क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("culti_area") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="आकारणी">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("assessment") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पोटखराबा क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("potkharaba") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="एन.ए.क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("na_area_h") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="एन.ए.आकारणी">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("na_assessment") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="क्षेत्र प्रकार ">
                            <ItemTemplate >
                                <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("area_type") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>

                          <asp:TemplateField HeaderText="सध्यस्थिती">
                            <ItemTemplate  >
                                <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("status") %>'
                                    CssClass="form_lbl" BackColor="#ff6666"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="स्थिती बदल">
                            <ItemTemplate >
                                <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("newstatus") %>'
                                    CssClass="form_lbl" BackColor="#99ff99"></asp:Label>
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

                             <center><asp:Button ID="Button3" runat="server" Text="मागे जा" Visible="false" CssClass="form_lbl" OnClick="btnBackToClose712Panel_Click"  />
                            &nbsp;&nbsp;&nbsp;&nbsp; </center>

                            </asp:Panel>


         <asp:Label runat="server" CssClass="form-label" Text="फेरफाराचे कारण " Font-Bold="true"></asp:Label><br />
        <asp:DropDownList ID="ddlRevertMutationReason" CssClass="form-control" runat="server" AutoPostBack="true" Enabled="false" OnSelectedIndexChanged="ddlRevertMutationReason_SelectedIndexChanged" >
            
        </asp:DropDownList><br /><br />

      
         <asp:Label runat="server" CssClass="form-label" Text="सक्षम अधिकारी" Font-Bold="true"></asp:Label><br />
        <asp:DropDownList ID="ddlRevertOrderOfficer" CssClass="form-control" runat="server" AutoPostBack="true" Enabled="false" OnSelectedIndexChanged="ddlRevertOrderOfficer_SelectedIndexChanged"                         >
            
        </asp:DropDownList><br /><br />



       <asp:Label runat="server" CssClass="form-label" Text="आदेश क्रमांक " Font-Bold="true"></asp:Label><br />
        <asp:TextBox ID="txtRevertOrderNo" CssClass="form-control" runat="server"  Width="650px" Enabled="false" OnTextChanged="txtRevertOrderNo_TextChanged"></asp:TextBox><br /><br />

         <asp:Label runat="server" CssClass="form-label" Text="आदेश दिनांक " Font-Bold="true"></asp:Label><br />
        
        

        <asp:TextBox ID="txtRevertOrderDate" runat="server"  onkeydown="return false;" CssClass="form_txt" AutoPostBack="true"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="reqgetdate" runat="server" ControlToValidate="txtRevertOrderDate"
                            Display="None" ErrorMessage="कृपया दिनांक भरा. " SetFocusOnError="True" ValidationGroup="check"></asp:RequiredFieldValidator>
                        <img id="img1" src="Image/calender.jpg" alt="Text" tabindex="5" />




   

        
        
        <br /><br />

         <asp:Label runat="server" CssClass="form-label" Text="आदेश दस्तावेज व  इतर " Font-Bold="true"></asp:Label><br />
        
        <asp:FileUpload ID="fu1" runat="server"  CssClass="form-control"/>
        <asp:Button ID="btnUpload" runat="server" CssClass="btn btn-primary" Text="अपलोड" OnClick="btnUpload_Click" Enabled="false" />
        <br /><br />



        <%-- <div class="row">
                                                 <div class="col-md-6">
                                                     <div class="row">
                                                         <div class="col-md-8">
                                                             <asp:Label ID="Label51" runat="server" Text="Notification or related Documents :" Font-Bold="true"></asp:Label>
                                                             <asp:Label ID="Label3" runat="server" Text="*" Style="color: red"></asp:Label>
                                                             <asp:FileUpload ID="FileUpload1" CssClass="upload form-control" runat="server" ValidateRequestMode="Disabled" />
                                                         </div>
                                                         <div class="col-md-4">
                                                             <center>
                                                                 <br />
                                                                 <asp:Button ID="btnUpload" runat="server" CssClass="btn btn-primary" Text="Notification or related Documents Upload" OnClick="btnUpload_Click" Font-Bold="true" />
                                                             </center>
                                                         </div>
                                                     </div>
                                                 </div>
                                                
                                             </div>--%>


              <div class="row">

                                                             <center>
                                                              &nbsp;  <asp:GridView ID="grd1" runat="server" CssClass="grid" AutoGenerateColumns="False" width="60%" OnSelectedIndexChanged="grd1_SelectedIndexChanged" >
                                                                    <Columns>
                    
                                                                        <asp:TemplateField HeaderText="पाहणे" meta:resourcekey="TemplateFieldResource1">
                                                                                            <ItemTemplate>
                                                                                                <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged"
                                                                                                    onclick="CheckOne(this)" />
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>

                                                                     <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource12">

                                                                                            <ItemTemplate>
                                                                                                <asp:Label ID="lbldistcode" runat="server" Text='<%# Eval("dist_code") %>' CssClass="form_lbl"
                                                                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>
                                                                         <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource12">
                                                                                            <ItemTemplate>
                                                                                                <asp:Label ID="lbltalukacode" runat="server" Text='<%# Eval("taluka_code") %>' CssClass="form_lbl"
                                                                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource12">
                                                                                            <ItemTemplate>
                                                                                                <asp:Label ID="lblccode" runat="server" Text='<%# Eval("ccode") %>' CssClass="form_lbl"
                                                                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>
                                                                           <asp:TemplateField  HeaderText="आदेश क्रमांक">
                                                                                            <ItemTemplate>
                                                                                                <asp:Label ID="lblmutno" runat="server" Text='<%# Eval("order_no") %>' CssClass="form_lbl"
                                                                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>
                                                                         <asp:TemplateField  HeaderText="आदेश दस्तावेज व इतर ">
                                                                                            <ItemTemplate>
                                                                                                 <asp:Label ID="lblfilename" runat="server" Text='<%# Eval("file_name") %>' CssClass="form_lbl"
                                                                                                    meta:resourcekey="lblccodeResource1"></asp:Label>                                             
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>
                                                                        <asp:CommandField SelectText="नष्ट करणे" ShowSelectButton="True" />
                        
                                                                    </Columns>
                                                                     <FooterStyle CssClass="gridfooter" />
                                                                                    <PagerStyle CssClass="gridpager" />
                                                                                    <SelectedRowStyle CssClass="gridselectdrow" BackColor="#FF80FF" BorderColor="#400000" />
                                                                                    <HeaderStyle CssClass="gridheader1" />
                                                                                    <RowStyle CssClass="gridrow" />
                                                                </asp:GridView>
                                                  </center>
                                                         </div>

       
        <asp:Label runat="server" CssClass="form-label" Text="व्यवहाराचा तपशील" Font-Bold="true" Enabled="false"></asp:Label><br />
        <asp:TextBox ID="txtRevertDeal" CssClass="form-control" runat="server" TextMode="MultiLine" Width="1239px" Enabled="false" Height="255px"></asp:TextBox><br /><br />
        <asp:Label runat="server" CssClass="form-label" Text="अतिरिक्त व्यवहाराचा तपशील" Font-Bold="true" ></asp:Label><br />
        <asp:TextBox ID="txtRevertAddDeal" CssClass="form-control" runat="server" TextMode="MultiLine" Width="1232px" Height="45px" Enabled="false"></asp:TextBox><br /><br />

        <asp:Label runat="server" CssClass="form-label" Text="ग्राम महसूल अधिकारी शेरा" Font-Bold="true"></asp:Label><br />
        <asp:TextBox ID="txtRevertTalathiRemark" CssClass="form-control" runat="server" TextMode="MultiLine" Width="1232px" Height="45px" Enabled="false"></asp:TextBox><br /><br />

        



        <center>
            <asp:Button ID="btnRevertDeal" runat="server" Text="व्यवहाराचा तपशील" OnClick="btnRevertDeal_Click" Enabled="false" /> &nbsp;&nbsp;
            <asp:Button ID="btnRevertCancel" runat="server" Text="रद्द करणे" OnClick="btnRevertCancel_Click"  />&nbsp;&nbsp;
            <asp:Button ID="btnRevertFerfarCreation" runat="server" Text="फेरफार क्रमांक तयार करणे" OnClick="btnRevertFerfarCreation_Click" Enabled="false" />
        </center>
    </asp:Panel>
 

     <cc1:ValidatorCalloutExtender ID="vcegetdate" runat="server" TargetControlID="reqgetdate">
            </cc1:ValidatorCalloutExtender>


     <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" PopupButtonID="imgCal"
                        TargetControlID="txtOrderdate">
                    </cc1:CalendarExtender>
     <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtOrderdate"
                PopupButtonID="img1" Format="dd/MM/yyyy" OnClientDateSelectionChanged="checkDate">
            </cc1:CalendarExtender>

    <cc1:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtRevertOrderDate" 
                PopupButtonID="img1" Format="dd/MM/yyyy" OnClientDateSelectionChanged="checkDate">
            </cc1:CalendarExtender>




    <asp:UpdatePanel ID="UpdatePanel1" runat="server"></asp:UpdatePanel>

   
    
     
</asp:Content>

