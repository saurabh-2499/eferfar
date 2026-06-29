<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_pgBigMutNoChange.aspx.cs" Inherits="pgBigMutNoChange" %>
 
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


    <script type="text/javascript">
        function confirm_save() {

            if (!confirm('गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करण्यासाठी सदर माहिती साठवा करायची आहे का? साठवा करायची असल्यास OK क्लिक करा. साठवा करायची नसल्यास Cancel क्लिक करा.')) {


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

            if (!confirm('गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करण्यासाठी सर्व फेरफार क्रमांक निवडुन घोषणा करावी.\ nनिवडलेल्या फेरफार क्रमांकांची घोषणा करायची आहे का ? असल्यास OK क्लिक करा. घोषणा करायची नसल्यास Cancel क्लिक करा.')) {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "notOk";
                document.forms[0].appendChild(confirm_value);
                // alert('कृपया, ७/१२ कन्फर्म करायचा आहे किंवा एडिट करायचा आहे हे तपासुन पहा.');

                return false;
            }
        }


        function confirm_select() {

            if (!confirm('गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करण्यासाठी सर्व फेरफार क्रमांक निवडले आहेत का ?  निवडले असल्यास OK क्लिक करा. निवडले नसल्यास Cancel क्लिक करा.')) {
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


    <div class="clear_br">

         <div class="row"  >
        <asp:Label ID="lblNote" runat="server" ForeColor="Red" Text="टीप: खालील सदर यादीतील फेरफार क्रमांक दुरुस्त करायचे असल्यास 'कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती  या फेरफराचा उपयोग करावा' ." CssClass="form_lbl_B_med"></asp:Label><br/>
        <asp:Label ID="lblnote2" runat="server" ForeColor="Blue" Text="गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक जे ऑनलाईन  ई-फेरफार प्रणाली मध्ये तयार झाले नसुन,  त्यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करायचे असल्यास 'कलम १५५ च्या आदेशाने गावातील चालू फेरफार क्रमांका पेक्षा मोठ्या फेरफार क्रमांकाना कायम करणे' या फेरफराचा उपयोग करावा." CssClass="form_lbl_B_med"></asp:Label>
            </div>
        <br />
     

                                   <div class="row">

                                      
                                       <asp:Panel ID="pnlCheckboxMutNoList" runat="server"  Visible="False" >
                                         
                                         
                                            &nbsp;&nbsp; <asp:Label ID="Label3" runat="server" Text=" गावाचा ऑनलाइन फेरफार क्रमांक : " CssClass="form_lblhead"  ForeColor="#cc0066" ></asp:Label> &nbsp;&nbsp; <asp:Label ID="lblOnlineMutNoL1" runat="server" Text="  " CssClass="form_lbl_B_med" BackColor="YellowGreen"></asp:Label>
                                            &nbsp;&nbsp; <asp:Label ID="Label5" runat="server" Text=" गावातील चालु फेरफार क्रमांक : " CssClass="form_lblhead" ForeColor="Green" ></asp:Label> &nbsp;&nbsp; <asp:Label ID="lblCurrentMutNoL1" runat="server" Text="  "  CssClass="form_lbl_B_med" BackColor="YellowGreen"></asp:Label> 
                                           <br/>
                                            &nbsp;&nbsp;<asp:Label ID="Label4" runat="server" Text=" गावातील चालु फेरफार क्रमांकापेक्षा मोठे  असलेले फेरफार क्रमांक : " CssClass="form_lblhead" ForeColor="OrangeRed"></asp:Label>
                                        <asp:Panel ID="pnlCheckbox" runat="server" Width="85%" Height="2%" ScrollBars="auto">
                                         &nbsp;&nbsp;<asp:CheckBoxList ID="CheckBoxList1" TabIndex="2" runat="server" CssClass="checkbox_face" RepeatDirection="Horizontal" OnSelectedIndexChanged="CheckBoxList1_SelectedIndexChanged" AutoPostBack="True" Font-Names="Sakal Marathi"></asp:CheckBoxList>
                                         </asp:Panel>
                                        

                                        
                  <center>
                   <asp:Button ID="btnAssignMutNo" runat="server" Text="फेरफार क्रमांक निवडुन झाले आहेत." CssClass="form_lbl" ToolTip="फेरफार क्रमांक निवडुन झाले आहेत करण्यासाठी येथे क्लिक करा." Enabled="False" OnClick="btnAssignMutNo_Click" OnClientClick="confirm_select();"  ></asp:Button> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 </center>
             <br />
                                            </asp:Panel>
                                    </div>


        <div class="row">

            <asp:Panel ID="PnlgdvMutNo" runat="server" Height ="50%" ScrollBars="Auto">
                 <asp:GridView ID="gdvMutNo" runat="server" AutoGenerateColumns="False" BorderStyle="None" BorderWidth="1px" CellSpacing="3" CssClass="grid"    TabIndex="1" >
                        <Columns>
                            <asp:TemplateField Visible="false">
                                <HeaderTemplate>
                                    <asp:Label ID="lblnivda" runat="server" CssClass="form_lbl" Text="निवडा"></asp:Label>
                                    &nbsp;<asp:CheckBox ID="chkeffect" runat="server" AutoPostBack="True" OnCheckedChanged="chkeffect_CheckedChanged" ToolTip="मोठा फेरफार क्रमांक बदलण्यासाठी येथे निवडा करा." />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <center>
                                        <asp:CheckBox ID="chkselect" runat="server" AutoPostBack="True" OnCheckedChanged="chkselect_CheckedChanged" ToolTip="<%# ((GridViewRow)Container).RowIndex %>" />
                                    </center>
                                </ItemTemplate>
                                <ItemStyle Width="1%" />
                            </asp:TemplateField>
                          
                              <asp:TemplateField HeaderText="मोठा फेरफार क्रमांक">
                                <ItemTemplate>
                                    <asp:Label ID="lblMutNo" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("big_mut_no") %>'> </asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="6%" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="फेरफार क्रमांक < गावाचा ऑनलाइन फेरफार क्रमांक" Visible="false">
                                <ItemTemplate>
                                     <asp:TextBox ID="txtMutNo" runat="server"  CssClass="form_lbl" Enabled="true" Text='<%# Eval("new_mut_no") %>' OnTextChanged="txtMutNo_TextChanged"></asp:TextBox>
                                     <asp:RegularExpressionValidator ID="regevOtherRights" runat="server" CssClass="form_lbl" Visible="true" ControlToValidate="txtMutNo" ErrorMessage="योग्य फेरफार क्रमांक टाका." ValidationExpression="^[0-9]*$" ValidationGroup="a"></asp:RegularExpressionValidator>
                                </ItemTemplate>
                                <ItemStyle Width="5%" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="शेरा">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtRemark" runat="server"  CssClass="form_lbl" Enabled="true" Text='<%# Eval("remark") %>' Width="99%" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidatorRemark" runat="server" ControlToValidate="txtRemark" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$&>*;%/+]*$" ErrorMessage="*कृपया कृपया फक्त अंक, अक्षरे, - डॅश  _ अन्डरस्कोर, . पुर्णविराम भरा." Visible="true" />
                     <cc1:validatorcalloutextender ID="ValidatorCalloutExtender1" runat="server" TargetControlID="RegularExpressionValidatorRemark"></cc1:validatorcalloutextender>
                                </ItemTemplate>
                                <ItemStyle Width="94%" />
                            </asp:TemplateField>

                             

                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                        <PagerStyle CssClass="gridpager" />
                        <SelectedRowStyle CssClass="gridselectdrow" />
                        <HeaderStyle CssClass="gridheader" />
                        <RowStyle CssClass="gridrow" />

               

                    </asp:GridView>

               
                    
                  

            </asp:Panel>
             <br />


            <div class="row">
                <center>
                   <asp:Button ID="btnDeclaration" runat="server" Text="घोषणा करणे" CssClass="form_lbl" ToolTip="घोषणा करण्यासाठी येथे क्लिक करा." Enabled="False" OnClick="btnDeclaration_Click"  Visible="false" OnClientClick="confirm_confirm();" ></asp:Button> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                </center>
                  <br />

                <asp:CheckBox ID="CheckBoxDeclaration" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBoxDeclaration_CheckedChanged" Visible="False" /><asp:Label ID="lblDeclaration" runat="server" Text="गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करणे या कलम-१५५ च्या फेरफाराने मी निवडलेले सर्व फेरफारांना दप्तरी असलेल्या नोंदी नुसार  शेरे भरले. चालू फेरफार क्रमांका  पेक्षा मोठे असलेले फेरफार क्रमांक हे ऑनलाईन इ-फेरफार प्रणाली मध्ये तयार झाले नाहीत यासाठी मी या सर्व निवडलेल्या व शेरा भरलेल्या फेरफार क्रमांकाना ऑनलाईन इ-फेरफार प्रणाली मध्ये तयार झाले नसल्याचे व मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे या फेरफार द्वारे कायम करत आहे." Visible="False"></asp:Label>
                
                    

            </div>



              <center>
                  <div class="row">
                   <asp:Button ID="btnSave" runat="server" Text="साठवा"
                                CssClass="form_lbl" ToolTip="साठवा करण्यासाठी येथे क्लिक करा." Enabled="False" OnClick="btnSave_Click" OnClientClick="confirm_save();"  ></asp:Button> &nbsp;&nbsp;
             <asp:Button ID="btnbackOwnerMutNo" runat="server" Text="मागे जा"
                                CssClass="form_lbl" ToolTip="मागे जाण्यासाठी येथे क्लिक करा." OnClick="btnbackOwnerMutNo_Click" ></asp:Button>&nbsp;&nbsp;
             
                 <asp:Button ID="btnCancel" runat="server" Text=" रद्द करा"
                                CssClass="form_lbl" ToolTip=" रद्द करण्यासाठी येथे क्लिक करा." OnClick="btnCancel_Click"  ></asp:Button>&nbsp;&nbsp;</div>
                  <br />
                  <div class="row">
             
            <asp:Button ID="btnReport" runat="server" Text="गावातील चालू फेरफार क्रमांकापेक्षा मोठ्या फेरफार क्रमांकांची यादी बघणे"
                                CssClass="form_lbl" ToolTip=" गावातील चालू फेरफार क्रमांकापेक्षा मोठ्या फेरफार क्रमांकांची यादी बघण्यासाठी येथे क्लिक करा." OnClick="btnReport_Click" Width="513px"  ></asp:Button>
                  &nbsp;&nbsp;             
            <asp:Button ID="btnReportconfirmedMut" runat="server" Text="गावातील चालू फेरफार क्रमांकापेक्षा कायम केलेल्या मोठ्या फेरफार क्रमांकांची यादी बघणे"
                                CssClass="form_lbl" ToolTip="गावातील चालू फेरफार क्रमांकापेक्षा कायम केलेल्या मोठ्या फेरफार क्रमांकांची यादी बघण्यासाठी येथे क्लिक करा." OnClick="btnReportconfirmedMut_Click" Width="615px"  ></asp:Button>
                      </div>
                  </center>

            
        </div>

    </div>
</asp:Content>

