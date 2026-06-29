<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgNew712AddEntry.aspx.cs" Inherits="pgNew712AddEntry" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
   
    <br />
    <div class="row">
      
                         <asp:Panel ID="panelpins" runat="server" Visible="true" BorderWidth="1px" Width="1200px" ScrollBars="Auto">
                                <div class="clear_br"></div>
                                &nbsp;<asp:Label ID="lblSurvey" runat="server" CssClass="form_lbl">सर्व्हे क्रमांक</asp:Label>&nbsp;
                      <asp:TextBox ID="txtsurvey" TabIndex="16" runat="server" Width="50px" ToolTip="कृपया सर्व्हे क्रमांक टाका" CausesValidation="True" MaxLength="20" AutoPostBack="True" OnTextChanged="txtsurvey_TextChanged"></asp:TextBox><div class="clear_br"></div>&nbsp; 
                      
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtsurvey" Display="None"
                        CssClass="form_lbl" ErrorMessage="सर्व्हे क्रमांक टाका...!!!" SetFocusOnError="false" ValidationGroup="Valid"></asp:RequiredFieldValidator>

                                <asp:Label ID="lblsub" runat="server" CssClass="form_lbl">उपविभाग</asp:Label>&nbsp;&nbsp;&nbsp;

                         <asp:TextBox ID="txtpin1" runat="server" TabIndex="5" Visible="true"  Width="30px" AutoPostBack="True" Enabled="False" OnTextChanged="txtpin1_TextChanged"></asp:TextBox>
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
                                 <asp:Button ID="btnSave" runat="server" Text="साठवा" OnClick="btnSave_Click" Enabled="False" ToolTip="साठवा करण्यासाठी येथे क्लिक करा ." /> &nbsp;&nbsp;
                                 <asp:Button ID="btnCancel" runat="server" Text="रद्द करा" OnClick="btnCancel_Click" Enabled="False" ToolTip="रद्द करण्यासाठी येथे क्लिक करा ." />
                                     </center>
                             </div>
                             <br />


                           <asp:RegularExpressionValidator ID="RegularExpressionValidatorpin" runat="server" ControlToValidate="txtsurvey" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" />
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

</asp:Content>

