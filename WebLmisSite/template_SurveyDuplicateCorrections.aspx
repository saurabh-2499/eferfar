<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="template_SurveyDuplicateCorrections.aspx.cs" Inherits="template_SurveyDuplicateCorrections" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
      <script type="text/javascript">
          function CheckOne(obj) {
              var grid = obj.parentNode.parentNode.parentNode;
              var inputs = grid.getElementsByTagName("input");
              for (var i = 0; i < inputs.length; i++) {
                  if (inputs[i].type == "checkbox") {
                      if (obj.checked && inputs[i] != obj && inputs[i].checked) {
                          inputs[i].checked = false;
                      }
                  }
              }


          }


       
         function confirm_reject() {

             if (!confirm('सदर सर्व्हे क्रमांकाच्या दुरुस्त्या रद्द करायच्या आहेत का? असल्यास OK क्लिक करा. सदर सर्व्हे क्रमांकाच्या दुरुस्त्या रद्द करायच्या नसल्यास Cancel क्लिक करा.')) {


                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "notOk";
                 document.forms[0].appendChild(confirm_value);
                 // alert('कृपया, ७/१२ कन्फर्म करायचा आहे किंवा एडिट करायचा आहे हे तपासुन पहा.');

                 return false;
             }
         }



          function confirm_confirm() {

              if (!confirm('जे रेकॉर्ड योग्य आहे त्यासमोर टिक करुन ते रेकॉर्ड साठविण्यासाठी निवडावे. \n निवडलेले रेकॉर्ड योग्य आहे, हे साठवा करावयाचे आहे का ?  साठवायाचे असल्यास OK क्लिक करा. साठवायाचे नसल्यास Cancel क्लिक करा.')) {
                  var confirm_value = document.createElement("INPUT");
                  confirm_value.type = "hidden";
                  confirm_value.name = "confirm_value";
                  confirm_value.value = "notOk";
                  document.forms[0].appendChild(confirm_value);
                  // alert('कृपया, ७/१२ कन्फर्म करायचा आहे किंवा एडिट करायचा आहे हे तपासुन पहा.');

                  return false;
              }
          }

          function confirm_declaration() {

              if (!confirm('फेरफारातील सर्व सर्व्हे क्रमांक साठविल्याची घोषणा करण्यासाठी सदर फेरफार क्रमांक निवडावा. \n सदर फेरफारातील सर्व सर्व्हे क्रमांक साठविल्याची घोषणा करावयाचे आहे का ?  करावयाचे असल्यास OK क्लिक करा. करावयाचे नसल्यास Cancel क्लिक करा.')) {
                  var confirm_value = document.createElement("INPUT");
                  confirm_value.type = "hidden";
                  confirm_value.name = "confirm_value";
                  confirm_value.value = "notOk";
                  document.forms[0].appendChild(confirm_value);
                  // alert('कृपया, ७/१२ कन्फर्म करायचा आहे किंवा एडिट करायचा आहे हे तपासुन पहा.');

                  return false;
              }
          }

    </script>
    <div class="row" dir="rtl">
         &nbsp;&nbsp;<asp:Button ID="btnEkFerfarAnekSurvey" TabIndex="13" OnClick="btnEkFerfarAnekSurvey_Click" runat="server"  Text="अपूर्ण फेरफाराची माहिती भरा" CssClass="form_lbl" ToolTip=" यापुर्वी साठविण्यात आलेल्या फेरफार क्रमांक  निवडण्यासाठी येथे क्लिक करा."></asp:Button>&nbsp;&nbsp;
    </div>
    <div class="row">
        &nbsp;&nbsp;<asp:Label ID="lblMutNoDisp" runat="server" Text="फेरफार क्रमांक :" CssClass="form_lbl" Font-Names="Sakal Marathi"></asp:Label> &nbsp;&nbsp;<asp:Label ID="lblMutNo" runat="server" Text=""  CssClass="form_lbl" Font-Names="Sakal Marathi" ></asp:Label><br />
        &nbsp;&nbsp;<asp:Label ID="lblSurveyNoDisp" runat="server" Text="सर्व्हे क्रमांक : " CssClass="form_lbl" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:DropDownList ID="drpSurveyNo" runat="server" CssClass="form_drp" Font-Names="Sakal Marathi" AutoPostBack="True" OnSelectedIndexChanged="drpSurveyNo_SelectedIndexChanged">
        </asp:DropDownList>&nbsp;&nbsp;<asp:Label ID="lblSurveySelectedDisp" runat="server" Text="निवडलेला सर्व्हे क्रमांक :" CssClass="form_lbl" Font-Names="Sakal Marathi" Visible="false"></asp:Label> &nbsp;&nbsp;<asp:Label ID="lblSurveySelcted" runat="server" Text=""  CssClass="form_lbl" Font-Names="Sakal Marathi" Visible="false"></asp:Label>
        &nbsp;&nbsp;<asp:Button ID="btnSearch" runat="server" Text=" पुढे  जा"  CssClass="form_lbl" Font-Names="Sakal Marathi" OnClick="btnSearch_Click"/>
    </div>
      <br />

    
    <div class="row">
        &nbsp;<asp:Label ID="Label1" runat="server" Text="टीप. १) जे रेकॉर्ड योग्य आहे त्यासमोर टिक करुन ते रेकॉर्ड साठविण्यासाठी निवडावे." Font-Bold="False" ForeColor="Red" Font-Names="Sakal Marathi"></asp:Label><br />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;<asp:Label ID="Label3" runat="server" Text="२)  अपूर्ण फेरफाराची माहिती भरा या पर्यायातुन यापुर्वी साठविण्यात आलेल्या फेरफार क्रमांक  निवडुन  एक फेरफार अनेक सर्व्हे  क्रमांक ची नोंद घेता येईल." ForeColor="#6600CC" Font-Names="Sakal Marathi"></asp:Label><br />    
                                                  
    </div
    <br />
 
         <div class="row">
             
                <div class="col-md-5">
                    <asp:GridView ID="gdvSurvey" runat="server" AutoGenerateColumns="False"
                         TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4"
                        AllowPaging="True" OnPageIndexChanging="gdvSurvey_PageIndexChanging" OnRowCommand="gdvSurvey_RowCommand" PageSize="15" OnSelectedIndexChanged="gdvSurvey_SelectedIndexChanged"  >
                        <PagerSettings FirstPageText="First" LastPageText="Last" />
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:CheckBox runat="server" ID="checkAll" Visible="false" Text=" निवडा "   onclick="checkAll(this);" />
                                    <asp:Label ID="Label5" runat="server" Text=" निवडा " Visible="True"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="CheckBox1" Visible="true" OnCheckedChanged="CheckBox1_CheckedChanged"  onclick="CheckOne(this)"  />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट क्रमांक">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_no" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="भूधारणा प्रकार">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_type" runat="server" Text='<%# Bind("tenure_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="भूधारणा उपप्रकार">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_area" runat="server" Text='<%# Bind("subtenure_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="भूधारणा उप उपप्रकार">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_unit" runat="server" Text='<%# Bind("subsubtenure_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="शेतीचे स्थानिक नाव">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_talathi_remark" runat="server" Text='<%# Bind("local_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="सीमा व भुमापन चिन्हे" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin" runat="server" Text='<%# Bind("boundry_id") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="एकक" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin1" runat="server" Text='<%# Bind("unit") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="फेरफार क्रमांक" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin2" runat="server" Text='<%# Bind("mut_no") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="जुना फेरफार क्रमांक" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin3" runat="server" Text='<%# Bind("old_mut_no") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="कंस" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin4" runat="server" Text='<%# Bind("markedtext") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            
                             
                           
                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                        <PagerStyle CssClass="gridpager" />
                        <SelectedRowStyle CssClass="gridselectdrow" />
                        <HeaderStyle CssClass="gridheader" />
                        <RowStyle CssClass="gridrow" />
                        <AlternatingRowStyle BackColor="#B8D1F3" />
                    </asp:GridView>
                </div>
              
            </div>
            <br />
    <div class="clear_br">
                                <center>
                                    <asp:Button ID="btnSave" TabIndex="4" OnClick="btnSave_Click" runat="server" Text="माहिती साठवा" CssClass="form_lbl" ToolTip="माहिती साठवा" Width="189px" Enabled="false" OnClientClick="return  confirm_confirm();"></asp:Button>&nbsp;
                        <asp:Button ID="btnCancel"  runat="server" Text="रद्द करा" CssClass="form_lbl" ToolTip="रद्द करा" OnClick="btnCancel_Click" OnClientClick="return confirm_reject();"></asp:Button>&nbsp;&nbsp;
                                    <asp:Button ID="btnVFVI" OnClick="btnVFVI_Click" runat="server" Text="फेरफार रजीस्टर" CssClass="form_lbl" ToolTip="फेरफारातील सर्व सर्व्हे क्रमांक साठविल्याची घोषणा करण्यासाठी येथे क्लिक करा."  ></asp:Button>&nbsp;&nbsp;
                                    <asp:Button ID="btnDeclaration" OnClick="btnDeclaration_Click" runat="server" Text="फेरफारातील सर्व सर्व्हे क्रमांक साठविल्याची घोषणा करणे" CssClass="form_lbl" ToolTip="फेरफारातील सर्व सर्व्हे क्रमांक साठविल्याची घोषणा करण्यासाठी येथे क्लिक करा." OnClientClick="return confirm_declaration();"  ></asp:Button>
                                </center>
                            </div>
    
       <br />

                    <center>
                        <div id="divpopup_FerfarReuse" class="ontop"></div>
                        <asp:Panel ID="pnlFerfarReuse" runat="server" CssClass="popupPnl_holder_survey" Visible="False" BackColor="#EFEFEF">
                            <div class="clear_br">
                            </div>
                            <div class="btn_close">
                                
                                    <asp:LinkButton id="LinkButton5" runat="server" CommandName="Select" CssClass="form_lbl"
                                        Enabled="true" Text="मागे जा" OnClick="lnkclose_Click"> </asp:LinkButton>
                                   
                                
                            </div>
                            <br />
                            <div class="row">
                                <asp:Label ID="lblFerfarReuse" runat="server" Text="एक फेरफार अनेक सर्व्हे क्र :" Font-Bold="true"></asp:Label>
                                <asp:DropDownList ID="drpFerfar" runat="server" CssClass="form_drptxt_160" ToolTip="फेरफार क्रमांक निवडा." AutoPostBack="true" OnSelectedIndexChanged="drpFerfar_SelectedIndexChanged"></asp:DropDownList>
                                <br />
                              
                            </div>
                            <div class="clear_br">
                                <br />

                            </div>
                        </asp:Panel>
                    </center>
                    <br />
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

