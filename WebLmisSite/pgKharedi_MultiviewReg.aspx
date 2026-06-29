<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"
     CodeFile="pgKharedi_MultiviewReg.aspx.cs" Inherits="pgKharedi_MultiviewReg" Title="खरेदी नोंद" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%-- <table width="100%">
                <tr>
                    <td align="left" colspan="2" style="width: 325px">
                        <asp:Label ID="lblstar" runat="server" Text="* सूची अनिवार्यता दर्शवितात." CssClass="form_lbl_red_s"></asp:Label>
                        <asp:Label ID="Label0" runat="server" Text="सर्व अंक इंग्रजीत भरावे." CssClass="form_lbl_red_s"></asp:Label></td>
                    <td align="right" colspan="2" style="width: 186px">
                        
                    </td>
                </tr>
            </table>--%>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>


            <script language="javascript" type="text/javascript">
                // Get the instance of PageRequestManager.
                var prm = Sys.WebForms.PageRequestManager.getInstance();
                // Add initializeRequest and endRequest
                prm.add_initializeRequest(prm_InitializeRequest);
                prm.add_endRequest(prm_EndRequest);

                // Called when async postback begins
                function prm_InitializeRequest(sender, args) {
                    // get the divImage and set it to visible
                    var panelProg = $get('divImage');
                    panelProg.style.display = '';
                    // reset label text
                    var lbl = $get('<%= this.lblText.ClientID %>');
            lbl.innerHTML = 'Loading......';


        }

        // Called when async postback ends
        function prm_EndRequest(sender, args) {
            // get the divImage and hide it again
            var panelProg = $get('divImage');
            panelProg.style.display = 'none';


        }

                function ECT() {
                    var txt = "प्रतिबंधीत सर्व्हे / गट क्रमांक";
                    var disp_txt;
                    var disp_DBA;
                    if (document.getElementById("<%=hfRptName.ClientID%>").value != '') {
                        disp_txt = txt + "\n " + document.getElementById("<%=hfRptName.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे जमाबंदी आयुक्त कार्यालय यांचे परिपत्रक क्रमांक/रा.भू.अ.आ.का.४/डे.दु.आ./प्र.क्रमांक १७/२०१४ दि. २३/०७/२०१४ अन्वये हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येनार नाही याची नोद घ्यावी !!!\n";
                        //alert(txt+"\n "+disp_txt);
                    }
                    if (document.getElementById("<%=hfDBATool.ClientID%>").value != '') {
                        disp_DBA = "\n" + document.getElementById("<%=hfDBATool.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येणार नाही याची नोंद घ्यावी !!!\n";
                        //alert("\n"+disp_DBA);
                    }
                    alert(disp_txt + disp_DBA);
                }

                function ECT_Other() {
                    alert(document.getElementById("<%=hfOther.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येणार नाही याची नोंद घ्यावी !!!\n");
                }

                function Block_Khata() {
                    alert("Shares are not 100% nor 0% defined, so this khata number cannot be taken up for mutation");
                }

                function Block_1c() {
                    alert("Survey No Blocked because 1c entry present.");
                }

                function Buyer_Select() {
                    alert("खाते सामाईक असल्यामुळे एक-एक खातेदार निवडता येणार नाही. कृपया - सामुहीक खाते घेण्या करीता हा पर्याय निवडा");
                }
                function Buyer_Select_samaik() {
                    alert("खाते सामाईक नसल्यामुळे एक-एक खातेदार निवडा. कृपया - सामुहीक खाते घेण्या करीता हा पर्याय निवडा");
                }
                function CartesianProduct() {
                    if (document.getElementById("<%=hfClickCount.ClientID%>").value == '') {
                        if (confirm("लिहुन देणार व घेणार ह्यांच्या तपशिल ची संपुर्ण माहिती भरली आहे का?") == true)
                            document.getElementById("<%=hfFlag.ClientID%>").value = 't';
                        else
                            document.getElementById("<%=hfFlag.ClientID%>").value = 'f';
                    }
                    else {
                        if (confirm("लिहुन देणार व घेणार ह्यांच्या तपशिल ची संपुर्ण माहिती पुन्हा एकदा भरली जाईल!!!") == true)
                            document.getElementById("<%=hfFlagAgain.ClientID%>").value = 't';
                        else
                            document.getElementById("<%=hfFlagAgain.ClientID%>").value = 'f';
                    }
                }

                function funCntIncrement() {
                    var where_to1 = confirm("Do you want to increment the Seller's Temporary count?");
                    if (where_to1 == true) {
                        document.getElementById("<%=hfCountStatus.ClientID%>").value = 't';
            }
            else {
                document.getElementById("<%=hfCountStatus.ClientID%>").value = 'f';
            }
        }

        function Confirm() {
            var chkReg = document.getElementById("<%=hfRegisterFlag.ClientID%>").value;
            if (chkReg == 'Yes+') {
                if (confirm("Do You Want to Re-Generate Notice-IX ?") == true) {
                    document.getElementById("<%=hfSROdeal.ClientID%>").value = 't';
                }
                else {
                    if (confirm("मी हे मान्य करतो की सदर फेरफारची नावे व विक्री क्षेत्र ,खाते क्रमांक इत्यादी व घेणार यांचे खरेदी क्षेत्र,खाते क्रमांक इत्यादीची माहिती ही फेरफार क्रमांकाने तयार केलेली नोटीस-९ अनुसरूणच भरली आहे.यामध्ये कोणत्याही प्रकाराची तफावत नाही.") == true) {
                        document.getElementById("<%=hfSROdeal.ClientID%>").value = 'f';
                    }
                    else {
                        document.getElementById("<%=hfSROdeal.ClientID%>").value = '-';
                        Confirm();
                    }
                }
            }
        }
            </script>
            <script type="text/javascript">
                function checkDate(sender, args) {
                    if (sender._selectedDate > new Date()) {
                        alert("योग्य  दिनांक  भरा !");
                        document.getElementById("<%=txtDateTran.ClientID%>").value = '';
                    }

                }
            </script>

            <script type="text/javascript" src="stylescript/InputCheck.js"> </script>
            <asp:Panel ID="printPanel" runat="server">
                <%--  <div id="page_header">
            <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
        </div>--%>

                <asp:Panel ID="panelsingle" runat="server">


                    <center>
                        <asp:Button ID="btnNew" runat="server" TabIndex="2" Text="नवीन" ToolTip="नवीन" OnClick="btnNew_Click"
                            CssClass="form_lbl" Visible="False" />
                        <asp:Button ID="btnprev" runat="server" OnClick="btnprev_Click" Text="मागे जा"
                            TabIndex="18" CssClass="form_lbl" />
                        <asp:Button ID="btnCancel1" runat="server" TabIndex="5" Text="रदद करा" ToolTip="रदद करा"
                            OnClick="btnCancel_Click" CssClass="form_lbl" Visible="False" />
                        <asp:Button ID="btnContinue" runat="server" TabIndex="5" Text="जतन केलेली माहिती" ToolTip="जतन केलेली माहिती"
                            OnClick="btnContinue_Click" CssClass="form_lbl" Visible="False" />
                        <asp:Button ID="btnSaveProceed" runat="server" Text="माहिती साठवा" OnClick="btnSaveProceed_Click"
                            ValidationGroup="check" CssClass="form_lbl" Visible="False" OnClientClick="Confirm();" Enabled="false" />
                        <asp:Button ID="btnreport6d" runat="server" OnClick="btnreport6d_Click" Text="फ़ेरफ़ार रजिस्टर उतारा"
                            TabIndex="16" CssClass="form_lbl" Enabled="False" />

                    </center>

                    <div class="row">
                        <center>
                            <asp:Label ID="lblTransId" runat="server" Text="जतन क्रमांक : " CssClass="form_lbl_red_s" Font-Bold="True" Visible="False"></asp:Label>
                            <asp:Label ID="lblTransactionId" runat="server" CssClass="form_lbl_red_s" Font-Bold="True" Visible="False"></asp:Label>

                        </center>
                    </div>
                    <%-- <table width="100%">
                <tr>
                    <td align="left" colspan="2" style="width: 325px">
                        <asp:Label ID="lblstar" runat="server" Text="* सूची अनिवार्यता दर्शवितात." CssClass="form_lbl_red_s"></asp:Label>
                        <asp:Label ID="Label0" runat="server" Text="सर्व अंक इंग्रजीत भरावे." CssClass="form_lbl_red_s"></asp:Label></td>
                    <td align="right" colspan="2" style="width: 186px">
                        
                    </td>
                </tr>
            </table>--%>
                    <center>
                        <asp:Panel ID="tranpanel" runat="server" Visible="false">
                            <center>
                                <asp:Label ID="Label7" runat="server" Text="जतन क्रमांक :"
                                    Font-Names="Sakal Marathi" Font-Bold="True" Visible="False"></asp:Label>
                                &nbsp;<asp:DropDownList ID="drpTransactionID" runat="server" CssClass="form_drptxt_160"
                                    OnSelectedIndexChanged="drpTransactionID_SelectedIndexChanged" AutoPostBack="True" Visible="False">
                                </asp:DropDownList>

                            </center>
                        </asp:Panel>
                    </center>

                    <asp:Label ID="lbldocpresent" runat="server" Font-Bold="True" Text="दस्त क्रमांक आधी भरलेला आहे."
                        Visible="False" CssClass="form_lbl_red_s"></asp:Label>
                    <asp:RequiredFieldValidator ID="rfvddldocno" runat="server" ControlToValidate="ddldocno"
                        ErrorMessage="दस्ताचा क्रमांक निवडा" ValidationGroup="check" CssClass="form_lbl_red_s"
                        Display="Dynamic">
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <br />दस्ताचा क्रमांक निवडा</asp:RequiredFieldValidator>

                    <hr />
                    <div id="MainLinks" runat="server" visible="false" style="height: 110px;">
                        <div class="clear_br">
                        </div>
                        <div class="row">
                            <div class="column_s_wid10">
                                <asp:Label ID="Label2" runat="server" Text="फ़ेरफ़ार क्रमांक:" CssClass="form_lbl">
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                </asp:Label>
                            </div>
                            <div class="column_18perwomargin">
                                <asp:Label ID="lblMutNo" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="Red"></asp:Label>
                            </div>
                            <div class="column_s_wid10">
                                <asp:Label ID="Label8" runat="server" Text="फ़ेरफ़ार प्रकार:" CssClass="form_lbl"></asp:Label>
                            </div>
                            <div class="column_18perwomargin">
                                <asp:Label ID="lblmutype" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="Red"></asp:Label>
                            </div>
                        </div>
                        <div class="clear_br">
                        </div>
                        <div class="row">
                            <center>
                                <h1>
                                    <asp:Label ID="Label85" runat="server" Text=" खालील भागांमधील माहिती भरा:-" CssClass="form_b"
                                        Font-Underline="true"></asp:Label></h1>
                                <asp:LinkButton ID="lnkSROInfo" runat="server" OnClick="lnkSROInfo_Click" CssClass="linkButton_btn"
                                    ToolTip="दस्ताची माहिती" TabIndex="1" Font-Underline="false" Font-Bold="true">१) दस्ताची माहिती</asp:LinkButton>
                                <asp:LinkButton ID="lnkSellerInfo" runat="server" OnClick="lnkSellerInfo_Click"
                                    CssClass="linkButton_btn" ToolTip="लिहुन देणाऱ्याची माहिती" TabIndex="2" Font-Underline="false" Font-Bold="true">२) लिहुन देणाऱ्याची माहिती</asp:LinkButton>
                                <asp:LinkButton ID="lnkBuyerInfo" runat="server" OnClick="lnkBuyerInfo_Click" CssClass="linkButton_btn"
                                    ToolTip="लिहुन घेणाऱ्याची माहिती" TabIndex="3" Font-Underline="false" Font-Bold="true">३) लिहुन घेणाऱ्याची माहिती</asp:LinkButton>
                                <asp:LinkButton ID="lnkCartesian" runat="server" OnClick="lnkCartesian_Click" CssClass="linkButton_btn"
                                    ToolTip="लिहुन देणारे व घेणारे खाते यांच्या क्षेत्राच्या देवाण घेवाणाची माहिती"
                                    TabIndex="4" Font-Underline="false" Font-Bold="true">४) लिहुन देणारे व घेणारे खाते यांच्या क्षेत्राच्या देवाण घेवाणाची माहिती</asp:LinkButton>
                                <asp:LinkButton ID="lnkBuyerSellerNames" runat="server" OnClick="lnkBuyerSellerNames_Click"
                                    CssClass="linkButton_btn" ToolTip="लिहुन देणारे व घेणारे खाते यांची माहिती" TabIndex="5" Font-Underline="false" Font-Bold="true">५) लिहुन देणारे व घेणारे खाते यांची माहिती</asp:LinkButton>
                            </center>
                            <%--<asp:Menu ID="menu_info" Orientation="Horizontal" runat="server">
                    <Items>
                        <asp:MenuItem Text="दस्ताची माहिती" Value="0"></asp:MenuItem>
                        <asp:MenuItem Text="लिहुन देणाऱ्याची माहिती" Value="1"></asp:MenuItem>
                        <asp:MenuItem Text="लिहुन घेणाऱ्याची माहिती" Value="2"></asp:MenuItem>
                        <asp:MenuItem Text="लिहुन देणारे व घेणारे खाते यांच्या क्षेत्राच्या देवाण घेवाणाची माहिती" Value="3"></asp:MenuItem>
                        <asp:MenuItem Text="लिहुन देणारे व घेणारे खाते यांची माहिती" Value="4"></asp:MenuItem>
                    </Items>
                    </asp:Menu>--%>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="all_pnl1">
                        <div class="row">
                            <asp:MultiView ID="MultiView1" runat="server">
                                <asp:View ID="viewSROInfo" runat="server">
                                    <center>
                                        <asp:Label ID="lblSroInfo" runat="server" CssClass="form_lbl_red_ss" Text="दस्ताची माहिती"></asp:Label></center>
                                    <br />
                                    <div class="row">

                                        <div class="column_20per">
                                            <asp:Label ID="Label29" runat="server" Text="दुय्यम निबंधक" CssClass="form_lbl" ToolTip="दुय्यम निबंधक"></asp:Label>
                                        </div>
                                        <div class="column_20per_womargin">
                                            <asp:TextBox ID="txtDuNibandhak" runat="server" AutoCompleteType="Enabled" ToolTip="दुय्यम निबंधक भरा." onkeydown="return (event.keyCode!=13);"
                                                CssClass="form_txt_160" MaxLength="50" TabIndex="6"></asp:TextBox>
                                        </div>
                                        <div class="column_20per">
                                            <asp:Label ID="Label11" runat="server" Text="दस्तचा क्रमांक" CssClass="form_lbl"
                                                ToolTip="दस्तचा क्रमांक"></asp:Label>
                                            <asp:Label ID="Label15" runat="server" Text="*" CssClass="form_lbl_red_s"></asp:Label>
                                        </div>
                                        <div class="column_20per_womargin">
                                            <asp:TextBox ID="txtdocnumber" runat="server" AutoCompleteType="Enabled" MaxLength="8"
                                                TabIndex="7" ToolTip="दस्ताचा क्रमांक भरा." CssClass="form_txt_160"></asp:TextBox>
                                            <asp:DropDownList ID="ddldocno" runat="server" AutoPostBack="true" TabIndex="7" ToolTip="दस्ताचा क्रमांक निवडा"
                                                ValidationGroup="vg1" Visible="False" CssClass="form_drptxt_160">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvdocnumber" runat="server" ControlToValidate="txtdocnumber"
                                                ValidationGroup="check" ErrorMessage="दस्ताचा क्रमांक भरा." Display="None"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                    </div>
                                    <div class="row">

                                        <div class="column_20per">
                                            <asp:Label ID="Label26" runat="server" Text="दस्ताचा दिनांक" CssClass="form_lbl"></asp:Label>
                                            <asp:Label ID="Label28" runat="server" Text="*" CssClass="form_lbl_red_s"></asp:Label>
                                        </div>
                                         <div class="column_20per_womargin"">
                                        <asp:TextBox ID="txtDateTran" runat="server" ToolTip="दस्ताची दिनांक भरा"
                                            CssClass="form_txt_160" onkeydown="return false;"></asp:TextBox>
                                        <asp:Image ID="imgDT" runat="server" ImageUrl="~/Image/calender.jpg" TabIndex="8"
                                            ToolTip="दस्ताची दिनांक निवडा" />
                                        <asp:RequiredFieldValidator ID="rfvtxtdatetran" runat="server" ControlToValidate="txtdatetran"
                                            ErrorMessage="दस्ताची दिनांक भरा" ValidationGroup="check" Display="None"></asp:RequiredFieldValidator>
                                        <cc1:CalendarExtender ID="CalendarExtendertxtDateTran" runat="server" BehaviorID="CalendarExtendertxtDateTran"
                                            Format="dd/MM/yyyy" PopupButtonID="imgDT" TargetControlID="txtDateTran" OnClientDateSelectionChanged="checkDate" CssClass="cal">
                                        </cc1:CalendarExtender>
                                        </div>
                                        <div class="column_20per">
                                            <asp:Label ID="Label30" runat="server" Text="दस्ताची किंमत" CssClass="form_lbl"></asp:Label>
                                            <asp:Label ID="Label31" runat="server" Text="*" CssClass="form_lbl_red_s"></asp:Label>
                                        </div>
                                        <div class="column_20per_womargin">
                                            <asp:TextBox ID="txtDocprices" runat="server" AutoCompleteType="Enabled" TabIndex="9"
                                                ToolTip="दस्ताची किंमत भरा" MaxLength="13" CssClass="form_txt_160"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvdocprice" runat="server" ControlToValidate="txtDocprices"
                                                ErrorMessage="दस्ताची किंमत भरा" ValidationGroup="check" Display="None"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage=" दस्ताची योग्य किंमत टाका."
                                                ControlToValidate="txtDocprices" ValidationExpression="^(0|[1-9][0-9]*)$" ValidationGroup="check" Display="None"></asp:RegularExpressionValidator>

                                        </div>
                                    </div>
                                    <div class="clear_br">
                                    </div>
                                    <center>
                                        <asp:Button ID="btnSaveDocInfo" runat="server" Text="माहिती जतन करा" OnClick="btnSaveDocInfo_Click" CssClass="form_lbl" TabIndex="10" ValidationGroup="check" Visible="False" /></center>

                                </asp:View>
                                <asp:View runat="server" ID="viewSellerInfo">
                                    <center>
                                        <asp:Label ID="lblSellerInfo" runat="server" CssClass="form_lbl_red_ss" Text="लिहुन देणाऱ्याची माहिती"></asp:Label></center>
                                    <br />
                                    <%--<asp:Panel ID="Panel5" runat="server"> 
   <asp:UpdatePanel ID="UpdatePanel1" runat="server"> 
      <ContentTemplate> 
         <asp:RadioButtonList ID="RadioButtonList1" runat="server" 
            AutoPostBack="True" BorderColor="#336699" BorderStyle="Solid" 
            Width="100" BorderWidth="1" BackColor="#dadada" 
            OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged"> 
           <asp:ListItem>Samaik</asp:ListItem> 
           <asp:ListItem>Part Definition</asp:ListItem> 
         </asp:RadioButtonList> 
      </ContentTemplate> 
   </asp:UpdatePanel> 
</asp:Panel>

<cc1:PopupControlExtender ID="PopupControlExtender1"  PopupControlID="Panel5" Position="Center" CommitProperty="value" OffsetX="3" runat="server">
</cc1:PopupControlExtender>--%>
                                    <div class="row">
                                        <div class="row">
                                            <div class="column_18perwomargin">
                                                <asp:Label ID="Label5" runat="server" Text="देणाऱ्याचा खाता क्रमांक" CssClass="form_lbl">
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                </asp:Label>
                                            </div>
                                            <div class="column_18perwomargin">
                                                <asp:TextBox ID="txtkhata_no" CssClass="form_txt_160" runat="server" MaxLength="7"></asp:TextBox>
                                            </div>
                                            <div class="column_40">
                                                <asp:Button ID="btnSeller" runat="server" Text="लिहुन देणाऱ्याची माहिती पहा" OnClick="btnSeller_Click"
                                                    BorderWidth="1" CssClass="form_lbl" />
                                            </div>
                                        </div>
                                        <div class="clear_br">
                                        </div>
                                        <div class="row">

                                            <div class="column_18perwomargin">
                                                <asp:Label ID="lblSearchKhata" runat="server" Text="खातेदाराचे नावाने शोधा" CssClass="form_lbl"></asp:Label>
                                            </div>
                                            <div class="column_18perwomargin">
                                                <asp:TextBox ID="txtName" CssClass="form_txt_160" runat="server" OnTextChanged="txtName_TextChanged" MaxLength="100" AutoPostBack="true"></asp:TextBox>
                                            </div>
                                            <div style="float: left;">
                                                <asp:RadioButtonList ID="rdbNameType" AutoPostBack="True" RepeatDirection="Horizontal"
                                                    Font-Size="Small" Font-Names="Sakal Marathi" runat="server" OnSelectedIndexChanged="rdbNameType_SelectedIndexChanged1"
                                                    CssClass="form_lbl_radio_btn">
                                                    <asp:ListItem>प्रथम नांव</asp:ListItem>
                                                    <asp:ListItem>वडील / पतीचे नांव</asp:ListItem>
                                                    <asp:ListItem>आडनांव</asp:ListItem>
                                                    <asp:ListItem>संपुर्ण गाव</asp:ListItem>
                                                </asp:RadioButtonList>


                                            </div>
                                            <div class="column_18perwomargin">
                                                <asp:DropDownList ID="drpNames" runat="server" CssClass="form_drptxt_160" OnSelectedIndexChanged="drpNames_SelectedIndexChanged"
                                                    AutoPostBack="True">
                                                </asp:DropDownList>
                                            </div>
                                            <div>
                                                <asp:Button ID="btnShowAllKhata" runat="server" CssClass="form_lbl" Text="खातेदाराचे नावाचे सर्व खाते दाखवा"
                                                    OnClick="btnShowAllKhata_Click" Visible="False" Height="34px" />
                                            </div>

                                        </div>
                                        <div class="clear_br">
                                        </div>
                                        <div class="row">                                                                               
                                                    <center>
                                                        <asp:GridView ID="grdSROSeller" runat="server" AutoGenerateColumns="False" CellPadding="1" CssClass="grid" BorderStyle="None" BorderWidth="1px" CellSpacing="3" OnSelectedIndexChanging="grdSROSeller_SelectedIndexChanging">
                                                            <FooterStyle />
                                                            <RowStyle />
                                                            <PagerStyle VerticalAlign="Top" />
                                                            <SelectedRowStyle />
                                                            <HeaderStyle VerticalAlign="Top" />
                                                            <Columns>
                                                                <asp:CommandField HeaderText="निवडा" ShowSelectButton="True" SelectText="निवडा" />
                                                                <asp:TemplateField HeaderText="सर्वे क्रमांक"><ItemTemplate><asp:Label ID="lblpins" runat="server" Text='<%# Bind("pincase") %>' CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                                <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin" runat="server" Text='<%# Bind("pin") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                                <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                                <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                                <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                                <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                                <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                                <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                                <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                                <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                                <asp:TemplateField HeaderText="खाता क्रमांक"><ItemTemplate><asp:Label ID="lblkhata_no" runat="server" Enabled="true" Text='<%# Eval("khata_no") %>'
                                                                            CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                            </Columns>
                                                            <FooterStyle CssClass="gridfooter" />
                                                            <PagerStyle CssClass="gridpager" />
                                                            <SelectedRowStyle CssClass="gridselectdrow" />
                                                            <HeaderStyle CssClass="gridheader" />
                                                            <RowStyle CssClass="gridrow" />
                                                        </asp:GridView>                                                                                                           
                                                    </center>                                                                                          
                                        </div>
                                         <div class="clear_br">
                                         </div> 
                                        <div class="row">
                                            <div style="float: left;">

                                                <center>
                                                    <div id="divpopup" class="ontop"></div>
                                                    <asp:Panel ID="pnldivpopup" runat="server" Visible="false">
                                                        <div style="background-color: #FFFFFF; position: fixed; left: 35%; top: 42%; min-height: 10%; min-width: 25%; border: 2px solid black;">
                                                            <center>
                                                                <asp:Label ID="l" runat="server" Text="सामाईक खात्यात १००% हिस्सा नमुद न असल्यामुळे, कृपया खालील पैकी एक पर्याय निवडा...!!!"
                                                                    Font-Names="Sakal Marathi"></asp:Label><br />
                                                                <asp:RadioButtonList Font-Names="Sakal Marathi" Font-Size="Medium" RepeatDirection="Horizontal"
                                                                    ID="rdbSaleType" AutoPostBack="true" runat="server" OnSelectedIndexChanged="rdbSaleType_SelectedIndexChanged"
                                                                    Visible="False">
                                                                    <asp:ListItem>सामुहिक विक्री</asp:ListItem>
                                                                    <asp:ListItem>हिस्सा नमुद करुन विक्री</asp:ListItem>
                                                                </asp:RadioButtonList>
                                                                <br />
                                                                <asp:Button ID="btnCancelSelection" runat="server" Text="मागे जा" Font-Names="Sakal Marathi"
                                                                    Height="32px" OnClick="btnCancelSelection_Click" />
                                                            </center>
                                                        </div>
                                                    </asp:Panel>
                                                </center>
                                                <asp:Label ID="lblMsg" runat="server" Text="सामाईक खात्यात हिस्सा नमुद करुन विक्री करण्यासाठी (खातेदारांचे नवीन ग्रुप) रेडीओ बटन व चेकबोक्स वर क्लीक करावे.इतर खातेदार वरील खात्याच्या ग्रुप मध्ये  समाविष्ट करण्यासाठी चेकबोक्स वर क्लीक करावे."
                                                    CssClass="form_lbl" ForeColor="red" Visible="false"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div style="float: left; width: 100%">
                                            <asp:Panel ID="Panel1" runat="server" Visible="false" ScrollBars="Vertical" CssClass="bs_pnl"
                                                Width="100%" Height="100px">
                                                <asp:GridView ID="grdNameWiseDetails" runat="server" AutoGenerateColumns="False"
                                                    CellPadding="1" CssClass="grid" BorderStyle="None" BorderWidth="1px" CellSpacing="3"
                                                    OnSelectedIndexChanging="grdNameWiseDetails_SelectedIndexChanging" OnRowDataBound="gvAgreed_RowDataBound">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="निवडा"><ItemTemplate><asp:CheckBox ID="chkName" AutoPostBack="true" OnCheckedChanged="chkName_CheckedChanged"
                                                                    runat="server" /></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin" runat="server" Enabled="true" Text='<%# Eval("pin") %>' CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="खाता क्रमांक"><ItemTemplate><asp:Label ID="lblkhatano" runat="server" Enabled="true" Text='<%# Eval("khata_no") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="सर्वे क्रमांक"><ItemTemplate><asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="प्रथम नांव"><ItemTemplate><asp:Label ID="lblfname" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="वडील / पतीचे नांव"><ItemTemplate><asp:Label ID="lblmname" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="आडनांव"><ItemTemplate><asp:Label ID="lbl_lname" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="टोपण नांव"><ItemTemplate><asp:Label ID="lbltopan_name" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे क्षेत्र"><ItemTemplate><asp:Label ID="lblnavearea" runat="server" Enabled="true" Text='<%# Eval("nave_area") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे आकारणी" Visible="False"><ItemTemplate><asp:Label ID="lblnave_assess" runat="server" Enabled="true" Text='<%# Eval("assessment") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="८अ वरील क्षेत्र" Visible="False"><ItemTemplate><asp:Label ID="lbl8A_area" runat="server" Enabled="true" Text='<%# Eval("area_8a") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे आणे" Visible="False"><ItemTemplate><asp:Label ID="lblnaveanne" runat="server" Enabled="true" Text='<%# Eval("anne") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे पै" Visible="False"><ItemTemplate><asp:Label ID="lblnavepai" runat="server" Enabled="true" Text='<%# Eval("pai") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="८अ वरील आकारणी" Visible="False"><ItemTemplate><asp:Label ID="lbl8A_assess" runat="server" Enabled="true" Text='<%# Eval("assessment_8a") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="८अ वरील आणे" Visible="False"><ItemTemplate><asp:Label ID="lbl8A_anne" runat="server" Enabled="true" Text='<%# Eval("anne_8a") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="८अ वरील पै" Visible="False"><ItemTemplate><asp:Label ID="lbl8A_pai" runat="server" Enabled="true" Text='<%# Eval("pai_8a") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे पोटखराब"><ItemTemplate><asp:Label ID="lblnave_potkharaba" runat="server" Enabled="true" Text='<%# Eval("nave_pot") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                         <asp:TemplateField HeaderText="विक्री लागवडी योग्य क्षेत्र"><ItemTemplate><asp:Label ID="lblvikri_area" runat="server" Enabled="true" Text='<%# Eval("vikri_area") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                         <asp:TemplateField HeaderText="विक्री पोटखराब क्षेत्र"><ItemTemplate><asp:Label ID="lblvikri_potkharaba" runat="server" Enabled="true" Text='<%# Eval("vikri_pot") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                    </Columns>
                                                    <FooterStyle CssClass="gridfooter" />
                                                    <PagerStyle CssClass="gridpager" VerticalAlign="Top" />
                                                    <SelectedRowStyle CssClass="gridselectdrow" />
                                                    <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                                                    <RowStyle CssClass="gridrow" />
                                                </asp:GridView>

                                                <asp:GridView ID="grdSellerPartDef" runat="server" AutoGenerateColumns="False" CellPadding="1"
                                                    CssClass="grid" BorderStyle="None" BorderWidth="1px" CellSpacing="3">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="नवीन ग्रुप तयार करणे"><ItemTemplate><asp:RadioButton ID="rdbSellerPartDef" AutoPostBack="true" OnCheckedChanged="rdbSellerPartDef_CheckedChanged"
                                                                    runat="server" /></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="निवडा"><ItemTemplate><asp:CheckBox ID="chkSellerPartDef" AutoPostBack="true" OnCheckedChanged="chkSellerPartDef_CheckedChanged"
                                                                    runat="server" /></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नवीन खाता क्रमांक"><ItemTemplate><asp:Label ID="lblTempKno" Text='<%# Eval("tempKno") %>' CssClass="form_lbl" runat="server"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin" runat="server" Enabled="true" Text='<%# Eval("pin") %>' CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="खाता क्रमांक"><ItemTemplate><asp:Label ID="lblkhatano" runat="server" Enabled="true" Text='<%# Eval("khata_no") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="सर्वे क्रमांक"><ItemTemplate><asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="प्रथम नांव"><ItemTemplate><asp:Label ID="lblfname" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="वडील / पतीचे नांव"><ItemTemplate><asp:Label ID="lblmname" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="आडनांव"><ItemTemplate><asp:Label ID="lbl_lname" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="टोपण नांव"><ItemTemplate><asp:Label ID="lbltopan_name" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे क्षेत्र"><ItemTemplate><asp:Label ID="lblnavearea" runat="server" Enabled="true" Text='<%# Eval("nave_area") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे आकारणी" Visible="False"><ItemTemplate><asp:Label ID="lblnave_assess" runat="server" Enabled="true" Text='<%# Eval("assessment") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="८अ वरील क्षेत्र" Visible="False"><ItemTemplate><asp:Label ID="lbl8A_area" runat="server" Enabled="true" Text='<%# Eval("area_8a") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे आणे" Visible="False"><ItemTemplate><asp:Label ID="lblnaveanne" runat="server" Enabled="true" Text='<%# Eval("anne") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे पै" Visible="False"><ItemTemplate><asp:Label ID="lblnavepai" runat="server" Enabled="true" Text='<%# Eval("pai") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="८अ वरील आकारणी" Visible="False"><ItemTemplate><asp:Label ID="lbl8A_assess" runat="server" Enabled="true" Text='<%# Eval("assessment_8a") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="८अ वरील आणे" Visible="False"><ItemTemplate><asp:Label ID="lbl8A_anne" runat="server" Enabled="true" Text='<%# Eval("anne_8a") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="८अ वरील पै" Visible="False"><ItemTemplate><asp:Label ID="lbl8A_pai" runat="server" Enabled="true" Text='<%# Eval("pai_8a") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे पोटखराब"><ItemTemplate><asp:Label ID="lblnave_potkharaba" runat="server" Enabled="true" Text='<%# Eval("nave_pot") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                         <asp:TemplateField HeaderText="विक्री लागवडी योग्य क्षेत्र"><ItemTemplate><asp:Label ID="lblvikri_area" runat="server" Enabled="true" Text='<%# Eval("vikri_area") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                         <asp:TemplateField HeaderText="विक्री पोटखराब क्षेत्र"><ItemTemplate><asp:Label ID="lblvikri_potkharaba" runat="server" Enabled="true" Text='<%# Eval("vikri_pot") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>

                                                    </Columns>
                                                    <FooterStyle CssClass="gridfooter" />
                                                    <PagerStyle CssClass="gridpager" VerticalAlign="Top" />
                                                    <SelectedRowStyle CssClass="gridselectdrow" />
                                                    <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                                                    <RowStyle CssClass="gridrow" />
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                        &nbsp;
                                <%--<div style="float: left; width: 2%">&nbsp;
                 </div>--%>
                                        <div id="divpopup_khata" class="ontop"></div>
                                        <asp:Panel ID="Panel41" runat="server" CssClass="popupPnl_kul22" Visible="False" BackColor="#EFEFEF">
                                            <center>
                                                <br />

                                                <center>
                                                    <asp:GridView ID="grdKhata" runat="server" AutoGenerateColumns="False" CellPadding="1"
                                                        CssClass="grid" Width="97%" Height="90px" BorderStyle="None" BorderWidth="1px" CellSpacing="3" OnSelectedIndexChanging="grdKhata_SelectedIndexChanging">
                                                        <FooterStyle />
                                                        <RowStyle />
                                                        <PagerStyle VerticalAlign="Top" />
                                                        <SelectedRowStyle />
                                                        <HeaderStyle VerticalAlign="Top" />
                                                        <Columns>
                                                            <asp:CommandField HeaderText="खाता निवडा" ShowSelectButton="True" SelectText="निवडा" />
                                                            <asp:TemplateField HeaderText="खाता क्रमांक"><ItemTemplate><asp:Label ID="lblkhata_no" runat="server" Enabled="true" Text='<%# Eval("khata_no") %>'
                                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                            <asp:TemplateField HeaderText="खाता प्रकार"><ItemTemplate><asp:Label ID="lblkhata_type" runat="server" Enabled="true" Text='<%# Eval("khata_description") %>'
                                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                            <asp:TemplateField HeaderText="प्रथम नांव"><ItemTemplate><asp:Label ID="lblfname" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                            <asp:TemplateField HeaderText="वडील / पतीचे नांव"><ItemTemplate><asp:Label ID="lblmname" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                            <asp:TemplateField HeaderText="आडनांव"><ItemTemplate><asp:Label ID="lbllname" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                            <asp:TemplateField HeaderText="टोपण नांव"><ItemTemplate><asp:Label ID="lbltopan_name" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'
                                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        </Columns>
                                                        <FooterStyle CssClass="gridfooter" />
                                                        <PagerStyle CssClass="gridpager" />
                                                        <SelectedRowStyle CssClass="gridselectdrow" />
                                                        <HeaderStyle CssClass="gridheader" />
                                                        <RowStyle CssClass="gridrow" />
                                                    </asp:GridView>
                                                    <div class="clear_br">
                                                    </div>
                                                    <br />
                                                    <asp:Button ID="btnok" runat="server" Text="मागे जा " CssClass="form_lbl" OnClick="btnok_Click" />
                                                </center>
                                                <%--</div>--%>
                                            </center>
                                        </asp:Panel>

                                    </div>
                                    <div class="clear_br">
                                    </div>
                                    <div class="row">
                                        <div style="float: left; width: 100%">
                                            <asp:Button ID="btnSellerPartDef" runat="server" Visible="false" CssClass="form_lbl"
                                                Text="खातेदार समाविष्ट करणे" OnClick="btnSellerPartDef_Click" />
                                            <asp:Label ID="lblAdd" runat="server" Visible="false" CssClass="form_lbl" Text="वरील प्रमाने खातेदारांच्या विक्रीचा तपशिल फ़ेरफ़ारा मध्ये  समाविष्ट करण्या साठी येथे क्लीक करा"></asp:Label>

                                            <center>
                                                <asp:Label ID="lblSurveySeller" runat="server" CssClass="form_lbl_color_underline_no"
                                                    Text="लिहुन देणाऱ्या खात्यावरील सर्व्हे क्रमांक व त्यावरील क्षेत्र" Width="100%" Visible="false"></asp:Label></center>
                                            <asp:Panel runat="server" ID="panelSurveySellerKhata">
                                                <asp:GridView ID="grdSurveySellerKhataNameWise" runat="server" AutoGenerateColumns="False"
                                                    CellPadding="1" CssClass="grid" BorderStyle="None" BorderWidth="1px" CellSpacing="3"
                                                    OnRowDeleting="grdSurveySellerKhataNameWise_RowDeleting" AllowPaging="True" OnPageIndexChanging="grdSurveySellerKhataNameWise_PageIndexChanging">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText=""><ItemTemplate><asp:LinkButton ID="LinkButton12" runat="server" CausesValidation="False" CommandName="Delete"
                                                                    Text="मिटवा" ToolTip="मिटवा"></asp:LinkButton></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="खाता क्रमांक"><ItemTemplate><asp:Label ID="lblkhata_no" runat="server" Enabled="true" Text='<%# Eval("khata_no") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="तात्पुरता खाता क्रमांक"><ItemTemplate><asp:Label ID="lbltempkhata_no" runat="server" Enabled="true" Text='<%# Eval("temp_khata_no") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="सर्वे क्रमांक"><ItemTemplate><asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin" runat="server" Enabled="true" Text='<%# Eval("pin") %>' CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField Visible="False"><ItemTemplate><asp:Label ID="lblpin8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="प्रथम नांव"><ItemTemplate><asp:Label ID="lblfname" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="वडील / पतीचे नांव"><ItemTemplate><asp:Label ID="lblmname" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="आडनांव"><ItemTemplate><asp:Label ID="lbllname" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="टोपण नांव"><ItemTemplate><asp:Label ID="lbltopan_name" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे क्षेत्र"><ItemTemplate><asp:Label ID="lblnave_area" runat="server" Enabled="true" Text='<%# Eval("nave_area") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे आणे" Visible="False"><ItemTemplate><asp:Label ID="lblnave_anne" runat="server" Enabled="true" Text='<%# Eval("nave_anne") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे पै" Visible="False"><ItemTemplate><asp:Label ID="lblnave_pai" runat="server" Enabled="true" Text='<%# Eval("nave_pai") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे आकारणी" Visible="False"><ItemTemplate><asp:Label ID="lblakarni" runat="server" Enabled="true" Text='<%# Eval("nave_assessment") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="नावे पोटखराब"><ItemTemplate><asp:Label ID="lblpotkharaba" runat="server" Enabled="true" Text='<%# Eval("nave_pot") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                         <asp:TemplateField HeaderText="विक्री लागवडी योग्य क्षेत्र"><ItemTemplate><asp:Label ID="lblvikri_area" runat="server" Enabled="true" Text='<%# Eval("vikri_area") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                         <asp:TemplateField HeaderText="विक्री पोटखराब क्षेत्र"><ItemTemplate><asp:Label ID="lblvikri_potkharaba" runat="server" Enabled="true" Text='<%# Eval("vikri_pot") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                    </Columns>
                                                    <FooterStyle CssClass="gridfooter" />
                                                    <PagerStyle CssClass="gridpager" Font-Names="Sakal Marathi" VerticalAlign="Top" />
                                                    <SelectedRowStyle CssClass="gridselectdrow" />
                                                    <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                                                    <RowStyle CssClass="gridrow" />
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                    </div>
                                    <center>
                                        <asp:Button ID="btnTmpSellerDetails" runat="server" Text="माहिती जतन करा" OnClick="btnTmpSellerDetails_Click" CssClass="form_lbl" Visible="False" />
                                    </center>

                                </asp:View>
                                <asp:View ID="viewBuyerInfo" runat="server">
                                    <center>
                                        <asp:Label ID="Label3" runat="server" CssClass="form_lbl_red_ss" Text="लिहुन घेणाऱ्याची माहिती"></asp:Label></center>
                                    <br />
                                    <div class="row">
                                        <div class="column_18perwomargin">
                                            <asp:Label ID="lblBuyerKhataNo" runat="server" Text="घेणाऱ्याचा खाता क्रमांक" CssClass="form_lbl">
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            </asp:Label>
                                        </div>
                                        <div class="column_18perwomargin">
                                            <asp:TextBox ID="txtBuyerKhataNo" CssClass="form_txt_160" runat="server" MaxLength="7"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Button ID="btnBuyer" runat="server" Text="लिहुन घेणारे खाते" OnClick="btnBuyer_Click"
                                                CssClass="form_lbl" />
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                    </div>
                                    <div class="row">
                                        <div class="column_18perwomargin">
                                            <asp:Label ID="lblShowNamesBuyer" runat="server" Text="खातेदाराचे नावाने शोधा" CssClass="form_lbl"></asp:Label>
                                        </div>
                                        <div class="column_18perwomargin">
                                            <asp:TextBox ID="txtNameBuyer" CssClass="form_txt_160" runat="server" MaxLength="100"></asp:TextBox>
                                        </div>
                                        <div style="float: left;">
                                            <asp:RadioButtonList ID="rdbNameBuyer" AutoPostBack="True" RepeatDirection="Horizontal"
                                                Font-Size="Small" Font-Names="Sakal Marathi" runat="server" OnSelectedIndexChanged="rdbNameBuyer_SelectedIndexChanged1"
                                                CssClass="form_lbl_radio_btn" Width="366px">
                                                <asp:ListItem>प्रथम नांव</asp:ListItem>
                                                <asp:ListItem>वडील / पतीचे नांव</asp:ListItem>
                                                <asp:ListItem>आडनांव</asp:ListItem>
                                                <asp:ListItem>संपुर्ण गाव</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                        <div class="column_18perwomargin">
                                            <asp:DropDownList ID="drpNamesBuyer" runat="server" CssClass="form_drptxt_160" OnSelectedIndexChanged="drpNamesBuyer_SelectedIndexChanged"
                                                AutoPostBack="True">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="column_18perwomargin">
                                            <asp:Button ID="btnShowAllKhataBuyer" runat="server" CssClass="form_lbl" Text="खातेदाराचे नावाचे सर्व खाते दाखवा"
                                                OnClick="btnShowAllKhataBuyer_Click" Width="193px" Visible="False" />
                                        </div>
                                        <div class="clear_br">
                                        </div>
                                        <div class="row">
                                            <div class="column_18perwomargin">
                                                <asp:Button ID="btnNewKhata" runat="server" Text="नवीन खाते क्रमांक तयार करा" OnClick="btnNewKhata_Click"
                                                    CssClass="form_lbl" Visible="False" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                    </div>
                                    <div class="row">                                                                                      
                                                    <center>
                                                        <asp:GridView ID="grdSROBuyer" runat="server" AutoGenerateColumns="False" CellPadding="1" CssClass="grid" BorderStyle="None" BorderWidth="1px" CellSpacing="3" OnSelectedIndexChanging="grdSROBuyer_SelectedIndexChanging">
                                                            <FooterStyle />
                                                            <RowStyle />
                                                            <PagerStyle VerticalAlign="Top" />
                                                            <SelectedRowStyle />
                                                            <HeaderStyle VerticalAlign="Top" />
                                                            <Columns>
                                                                <asp:CommandField HeaderText="निवडा" ShowSelectButton="True" SelectText="निवडा" />
                                                                <%--<asp:TemplateField HeaderText="सर्वे क्रमांक">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblpins" runat="server" Text='<%# Bind("pins") %>' CssClass="form_lbl"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField Visible="False">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblpin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField Visible="False">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField Visible="False">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField Visible="False">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField Visible="False">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField Visible="False">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField Visible="False">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField Visible="False">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField Visible="False">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>--%>
                                                                <asp:TemplateField HeaderText="खाता क्रमांक"><ItemTemplate><asp:Label ID="lblkhata_no" runat="server" Enabled="true" Text='<%# Eval("khata_no") %>'
                                                                            CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                            </Columns>
                                                            <FooterStyle CssClass="gridfooter" />
                                                            <PagerStyle CssClass="gridpager" />
                                                            <SelectedRowStyle CssClass="gridselectdrow" />
                                                            <HeaderStyle CssClass="gridheader" />
                                                            <RowStyle CssClass="gridrow" />
                                                        </asp:GridView>                                                                                                           
                                                    </center>                                                  
                                        </div>
                                    <div class="clear_br">
                                    </div>
                                    <center>
                                        <div id="div_buyer" class="ontop">
                                        </div>
                                        <asp:Panel ID="Panel3_div_buyer" runat="server" CssClass="popupPnl_kul22" Visible="False" BackColor="#EFEFEF">
                                            <%-- <div style="background-color: #FFFFFF; position: fixed; left: 25%; right: 25%; top: 42%;
                                        min-height: 10%; min-width: 25%; border: 2px solid black;">--%>
                                            <br />
                                            <center>
                                                <asp:GridView ID="grdBuyerNameGrid" runat="server" AutoGenerateColumns="False" CellPadding="1"
                                                    CssClass="grid" Width="97%" BorderStyle="None" BorderWidth="1px" CellSpacing="3"
                                                    OnSelectedIndexChanging="grdBuyerNameGrid_SelectedIndexChanging">
                                                    <FooterStyle />
                                                    <RowStyle />
                                                    <PagerStyle VerticalAlign="Top" />
                                                    <SelectedRowStyle />
                                                    <HeaderStyle VerticalAlign="Top" />
                                                    <Columns>
                                                        <asp:CommandField HeaderText="खाता निवडा" ShowSelectButton="true" SelectText="निवडा" />
                                                        <asp:TemplateField HeaderText="खाता क्रमांक"><ItemTemplate><asp:Label ID="lblkhata_no" runat="server" Enabled="true" Text='<%# Eval("khata_no") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="खाता प्रकार"><ItemTemplate><asp:Label ID="lblkhata_type" runat="server" Enabled="true" Text='<%# Eval("khata_description") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="प्रथम नांव"><ItemTemplate><asp:Label ID="lblfname" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="वडील / पतीचे नांव"><ItemTemplate><asp:Label ID="lblmname" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="आडनांव"><ItemTemplate><asp:Label ID="lbllname" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="टोपण नांव"><ItemTemplate><asp:Label ID="lbltopan_name" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'
                                                                    CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                                    </Columns>
                                                    <FooterStyle CssClass="gridfooter" />
                                                    <PagerStyle CssClass="gridpager" />
                                                    <SelectedRowStyle CssClass="gridselectdrow" />
                                                    <HeaderStyle CssClass="gridheader" />
                                                    <RowStyle CssClass="gridrow" />
                                                </asp:GridView>
                                                <br />
                                                <asp:Button ID="btnOKBuyer" runat="server" Text="मागे जा" CssClass="form_lbl" OnClick="btnOKBuyer_Click" />
                                            </center>
                                            <%--  </div>--%>
                                        </asp:Panel>
                                    </center>

                                    <script type="text/javascript" language="javascript">
                                        function DisableAllCheckbox(Checkbox) {
                                            var grdBuyerJointKhata = document.getElementById("<%=grdBuyerNameGridSelect.ClientID %>");
                                            for (i = 1; i < grdBuyerJointKhata.rows.length; i++) {
                                                grdBuyerJointKhata.rows[i].cells[0].getElementsByTagName("INPUT")[0].disabled = true;
                                            }
                                        }
                                    </script>

                                    <div class="row">
                                        <%--             <asp:Panel ID="p3" runat="server" Visible="true" ScrollBars="Vertical" CssClass="bs_pnl"  Width="100%" Height="150px">--%>
                                        <asp:GridView ID="grdBuyerNameGridSelect" runat="server" AutoGenerateColumns="False"
                                            CellPadding="1" CssClass="grid" Width="100%" BorderStyle="None" BorderWidth="1px"
                                            CellSpacing="3">
                                            <Columns>
                                                <asp:TemplateField HeaderText="निवडा"><HeaderTemplate><asp:Label ID="lblHeaderChk" runat="server" Text="सामुहीक खाते घेण्या करीता"></asp:Label><asp:CheckBox ID="chkBuyerNameHeader" AutoPostBack="true" OnCheckedChanged="chkBuyerNameHeader_CheckedChanged"
                                                            runat="server" /></HeaderTemplate><ItemTemplate><asp:CheckBox ID="chkBuyerName" AutoPostBack="true" OnCheckedChanged="chkBuyerName_CheckedChanged"
                                                            runat="server" /></ItemTemplate><ItemStyle Width="15%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="खाता क्रमांक"><ItemTemplate><asp:Label ID="lblkhata_no" runat="server" Enabled="true" Text='<%# Eval("khata_no") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="15%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="प्रथम नांव"><ItemTemplate><asp:Label ID="lblfname" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="15%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="वडील / पतीचे नांव"><ItemTemplate><asp:Label ID="lblmname" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="15%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="आडनांव"><ItemTemplate><asp:Label ID="lbllname" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="15%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="टोपण नांव"><ItemTemplate><asp:Label ID="lbltopan_name" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="25%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="नावे लागवडी योग्य क्षेत्र" Visible="false"><ItemTemplate><asp:Label ID="lblnavearea" runat="server" Enabled="true" Text='<%# Eval("nave_area") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="25%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="नावे पोटखराब" Visible="false"><ItemTemplate><asp:Label ID="lblnavepot" runat="server" Enabled="true" Text='<%# Eval("nave_pot") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="25%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="देणाऱ्याचा सर्वे क्रमांक" Visible="true"><ItemTemplate><asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="25%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="देणाऱ्याचा खाता क्रमांक" Visible="true"><ItemTemplate><asp:Label ID="lblseller_khata_no" runat="server" Enabled="true" Text='<%# Eval("seller_khata_no") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="25%" /></asp:TemplateField>
                                            </Columns>
                                            <FooterStyle CssClass="gridfooter" />
                                            <PagerStyle CssClass="gridpager" VerticalAlign="Top" />
                                            <SelectedRowStyle CssClass="gridselectdrow" />
                                            <HeaderStyle CssClass="gridheader" VerticalAlign="Top" HorizontalAlign="Left" />
                                            <RowStyle CssClass="gridrow" />
                                        </asp:GridView>
                                        <%--        </asp:Panel>--%>
                                        <asp:GridView ID="grdNewBuyersSelect" runat="server" AutoGenerateColumns="False"
                                            CellPadding="1" CssClass="Grid_Data" Width="100%" ShowFooter="true" Visible="true"
                                            BorderStyle="None" BorderWidth="1px" CellSpacing="3" OnRowCancelingEdit="grdNewBuyersSelect_RowCancelingEdit"
                                            OnRowCommand="grdNewBuyersSelect_RowCommand" OnRowEditing="grdNewBuyersSelect_RowEditing"
                                            OnRowUpdating="grdNewBuyersSelect_RowUpdating">
                                            <FooterStyle Width="100%" HorizontalAlign="Center" Font-Names="Sakal Marathi" CssClass="gridpager" />
                                            <PagerStyle HorizontalAlign="Center" Font-Names="Sakal Marathi" CssClass="gridpager" />
                                            <SelectedRowStyle HorizontalAlign="Center" Font-Names="Sakal Marathi" CssClass="gridselectdrow" />
                                            <HeaderStyle Width="100%" HorizontalAlign="Left" Font-Names="Sakal Marathi" CssClass="gridheader" />
                                            <RowStyle HorizontalAlign="Left" Font-Names="Sakal Marathi" CssClass="gridrow" />
                                            <Columns>
                                                <asp:TemplateField><EditItemTemplate><asp:LinkButton ID="btnUpdateA" runat="server" CausesValidation="True" CommandName="Update"
                                                            Text="सुधारीत" Width="30px"></asp:LinkButton>| <asp:LinkButton ID="btnCancelA" runat="server" CausesValidation="False" CommandName="Cancel"
                                                    Text="रद्द"></asp:LinkButton></EditItemTemplate><FooterTemplate><asp:LinkButton ID="btnAddA" runat="server" CausesValidation="False" CommandName="New"
                                                            Text="नवीन" Width="30px"></asp:LinkButton>| <asp:LinkButton ID="LinkCancelA" runat="server" CausesValidation="False" CommandName="Cancel"
                                                    Text="रद्द"></asp:LinkButton></FooterTemplate><ItemTemplate><asp:LinkButton ID="btnEditA" runat="server" CausesValidation="False" CommandName="Edit"
                                                            Text="दुरूस्ती" Width="30px"></asp:LinkButton><%--|
                                        <asp:LinkButton ID="LinkButton13" runat="server" CausesValidation="False" CommandName="Delete"
                                            Text="मिटवा"></asp:LinkButton>--%></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="निवडा"><HeaderTemplate><asp:Label ID="lblHeaderChk" runat="server" Text="सामुहीक खाते घेण्या करीता"></asp:Label><asp:CheckBox ID="chkNewBuyerNameHeader" AutoPostBack="true" OnCheckedChanged="chkNewBuyerNameHeader_CheckedChanged"
                                                            runat="server" /></HeaderTemplate><ItemTemplate><asp:CheckBox ID="chkNewBuyerName" AutoPostBack="true" OnCheckedChanged="chkNewBuyerName_CheckedChanged"
                                                            runat="server" /><asp:Label ID="lblRowChk" runat="server" Font-Size="Small" Text="व्यक्तिगत हिस्सा नमुद करण्या साठी येथे क्लीक करा"></asp:Label></ItemTemplate><ItemStyle Width="16%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="खाता क्रमांक"><ItemTemplate><asp:Label ID="lblkhata_no" runat="server" Enabled="true" Text='<%# Eval("khata_no") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><FooterTemplate><asp:TextBox ID="txtNewKhataNo" runat="server" Visible="false" Enabled="false" CssClass="form_txt_85"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNewKhataNo" runat="server" ControlToValidate="txtNewKhataNo"
                                                            Enabled="false" ErrorMessage="खाता क्रमांकभरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></FooterTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="प्रथम नांव"><ItemTemplate><asp:Label ID="lblfname" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><EditItemTemplate><asp:TextBox ID="txtfname" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtfname" runat="server" ControlToValidate="txtfname"
                                                            Enabled="false" ErrorMessage="प्रथम नांव भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></EditItemTemplate><FooterTemplate><asp:TextBox ID="txtNewfname" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNewfname" runat="server" ControlToValidate="txtNewfname"
                                                            Enabled="false" ErrorMessage="प्रथम नांव भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></FooterTemplate></asp:TemplateField>                                                
                                                <asp:TemplateField HeaderText="वडील / पतीचे नांव"><ItemTemplate><asp:Label ID="lblmname" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><EditItemTemplate><asp:TextBox ID="txtmname" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></EditItemTemplate><FooterTemplate><asp:TextBox ID="txtNewmname" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="आडनांव"><ItemTemplate><asp:Label ID="lbllname" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><EditItemTemplate><asp:TextBox ID="txtlname" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></EditItemTemplate><FooterTemplate><asp:TextBox ID="txtNewlname" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="टोपण नांव"><ItemTemplate><asp:Label ID="lbltopan_name" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'
                                                            CssClass="form_lbl"></asp:Label></ItemTemplate><EditItemTemplate><asp:TextBox ID="txttopan_name" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></EditItemTemplate><FooterTemplate><asp:TextBox ID="txtNewtopan_name" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate></asp:TemplateField>                                               
                                            </Columns>
                                        </asp:GridView>
                                        <asp:Label ID="lblNewBuyersSelect" Style="width: 100%; color: #cc3300; text-align: center"
                                            runat="server" Font-Bold="True" Width="440px"></asp:Label>
                                    </div>
                                    <div class="row">
                                        &nbsp;
                                <div class="row">
                                    <center>
                                        <asp:Label ID="lblBuyerKhata" runat="server" CssClass="form_lbl_color_underline_no"
                                            Text="लिहुन घेणारे खाते" Width="100%" Visible="false"></asp:Label>
                                    </center>
                                    <asp:GridView ID="grdBuyerKhataNameWise" runat="server" AutoGenerateColumns="False"
                                        CellPadding="1" CssClass="grid" BorderStyle="None" BorderWidth="1px" CellSpacing="3"
                                        AllowPaging="True" OnPageIndexChanging="grdBuyerKhataNameWise_PageIndexChanging"
                                        OnRowDeleting="grdBuyerKhataNameWise_RowDeleting">
                                        <Columns>
                                            <asp:TemplateField><ItemTemplate><asp:LinkButton ID="LinkButton12" runat="server" CausesValidation="False" CommandName="Delete"
                                                        Text="मिटवा" ToolTip="मिटवा"></asp:LinkButton></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="नवीन असल्यास "><ItemTemplate><asp:Label ID="lblTempKhata" runat="server" Text='<%# bind("TKN") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText="खाता क्रमांक"><ItemTemplate><asp:Label ID="lblkhata_no" runat="server" Enabled="true" Text='<%# Eval("buyer_khata_no") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText="प्रथम नांव"><ItemTemplate><asp:Label ID="lblfname" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText="वडील / पतीचे नांव"><ItemTemplate><asp:Label ID="lblmname" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText="आडनांव"><ItemTemplate><asp:Label ID="lbl_lname" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText="टोपण नांव"><ItemTemplate><asp:Label ID="lbltopan_name" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText="देणाऱ्याचा सर्वे क्रमांक"><ItemTemplate><asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText="देणाऱ्याचा खाता क्रमांक"><ItemTemplate><asp:Label ID="lblseller_khatano" runat="server" Enabled="true" Text='<%# Eval("seller_khata_no") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                        </Columns>
                                        <FooterStyle CssClass="gridfooter" />
                                        <PagerStyle CssClass="gridpager" Font-Names="Sakal Marathi" VerticalAlign="Top" />
                                        <SelectedRowStyle CssClass="gridselectdrow" />
                                        <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                                        <RowStyle CssClass="gridrow" />
                                    </asp:GridView>
                                    <div class="clear_br">
                                    </div>
                                    <center>
                                        <asp:Button ID="btnTmpBuyer" runat="server" Text="माहिती जतन करा" OnClick="btnTmpBuyer_Click" CssClass="form_lbl" Visible="False" /></center>

                                </div>
                                    </div>
                                </asp:View>
                                <asp:View ID="viewCartsianInfo" runat="server">
                                    <center>
                                        <asp:Label ID="lblCartesianGrid" runat="server" CssClass="form_lbl_red_ss" Text="लिहुन देणारे व घेणारे खाते यांच्या क्षेत्राच्या देवाण घेवाणाची माहिती"></asp:Label></center>
                                    <br />
                                    <div class="row">
                                        <asp:Button ID="btnShowGrid" runat="server" Text="लिहुन देणारे व घेणारे खाते यांची माहिती पहाणे"
                                            OnClick="btnShowGrid_Click" OnClientClick="CartesianProduct();"
                                            CssClass="form_lbl" />&nbsp;<br />
                                    </div>
                                    <br />
                                    <%--<div class="row">--%>
                                    <div class="row">
                                        <asp:Label ID="lblSellerBuyerKhata" runat="server" Text="सर्व्हे क्रमांक-लिहुन देणार खाती - लिहुन घेणार खाती यांच्या साठीची माहिती भरणे"
                                            CssClass="form_lbl_color_underline_no" Visible="False"></asp:Label>
                                        <asp:GridView ID="grdSellerBuyerKhataNameWise" runat="server" AutoGenerateColumns="False"
                                            CellPadding="1" Font-Names="Sakal Marathi" OnPageIndexChanging="grdSellerBuyerKhataNameWise_PageIndexChanging"
                                            OnRowCancelingEdit="grdSellerBuyerKhataNameWise_RowCancelingEdit" OnRowDeleting="grdSellerBuyerKhataNameWise_RowDeleting"
                                            OnRowEditing="grdSellerBuyerKhataNameWise_RowEditing" OnRowUpdating="grdSellerBuyerKhataNameWise_RowUpdating"
                                            ShowFooter="True" AllowPaging="True" PageSize="5" Width="98%" OnRowDataBound="grdSellerBuyerKhataNameWise_RowDataBound">
                                            <EmptyDataTemplate>
                                                no records found!!
                                            </EmptyDataTemplate>
                                            <Columns>
                                                <asp:TemplateField><EditItemTemplate><asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="true" CommandName="Update"
                                                            Text="सुधारीत" ToolTip="सुधारीत"></asp:LinkButton>| <asp:LinkButton ID="LinkButton2" runat="server" CausesValidation="False" CommandName="Cancel"
                                                    Text="रद्द" ToolTip="रद्द"></asp:LinkButton></EditItemTemplate><ItemTemplate><asp:LinkButton ID="LinkButton4" runat="server" CausesValidation="true" CommandName="Edit"
                                                            Text="दुरूस्ती" ToolTip="दुरूस्ती"></asp:LinkButton>| <asp:LinkButton ID="LinkButton12" runat="server" CausesValidation="False" CommandName="Delete"
                                                    Text="मिटवा" ToolTip="मिटवा"></asp:LinkButton></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="सर्वे क्रमांक"><ItemTemplate><asp:Label ID="lblPins" runat="server" Text='<%# Bind("pins") %>'></asp:Label></ItemTemplate><FooterTemplate><asp:TextBox ID="txtNewpins" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNewpins" runat="server" ControlToValidate="txtNewpins"
                                                            Enabled="false" ErrorMessage="सर्वे क्रमांक भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></FooterTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="देणाऱ्याचा खा.क्रमांक"><FooterTemplate><asp:TextBox ID="txtNewKhataNo" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNewKhataNo" runat="server" ControlToValidate="txtNewKhataNo"
                                                            Enabled="false" ErrorMessage="खा.क्रमांक भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></FooterTemplate><ItemTemplate><asp:Label ID="lblSellerKhataNo" runat="server" Text='<%# Bind("seller_khata_no") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="देणाऱ्याचा तात्पुरता खा.क्रमांक असल्यास"><ItemTemplate><asp:Label ID="lblSellerTempKhataNo" runat="server" Text='<%# Bind("seller_temp_khata_no") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="देणाऱ्याचं नाव"><FooterTemplate><asp:TextBox ID="txtNewSellerName" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNewSellerName" runat="server" ControlToValidate="txtNewSellerName"
                                                            Enabled="false" ErrorMessage="नाव भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></FooterTemplate><ItemTemplate><asp:Label ID="lblSellerName" runat="server" Text='<%# Bind("seller_fullname") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="नावे क्षेत्र"><ItemTemplate><asp:Label ID="lbl_Nave_totalArea" runat="server" Text='<%# Bind("nave_totalArea") %>'></asp:Label></ItemTemplate><FooterTemplate><asp:TextBox ID="txtNewNave_totalArea" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="नावे लागवडी योग्य क्षेत्र"><ItemTemplate><asp:Label ID="lbl_Nave_area" runat="server" Text='<%# Bind("nave_area") %>'></asp:Label></ItemTemplate><EditItemTemplate><asp:TextBox ID="txt_Nave_area" runat="server" Text='<%# Bind("nave_area") %>' CssClass="form_txt_85"></asp:TextBox><br /></EditItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="नावे पोटखराब"><ItemTemplate><asp:Label ID="lbl_nave_potkharaba" runat="server" Text='<%# Bind("nave_potkharaba") %>'></asp:Label></ItemTemplate><EditItemTemplate><asp:TextBox ID="txt_Nave_potkharaba" runat="server" Text='<%# Bind("nave_potkharaba") %>'
                                                            CssClass="form_txt_85"></asp:TextBox><br /><asp:RequiredFieldValidator ID="rfvtxt_Nave_potkharaba" runat="server" ControlToValidate="txt_Nave_potkharaba"
                                                            ErrorMessage="पोटखराब क्षेत्र भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></EditItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="नावे आणे" Visible="false"><ItemTemplate><asp:Label ID="lbl_Nave_anne" runat="server" Text='<%# Bind("nave_anne") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="नावे पै" Visible="false"><ItemTemplate><asp:Label ID="lbl_Nave_pai" runat="server" Text='<%# Bind("nave_pai") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="नावे आकारणी" Visible="false"><ItemTemplate><asp:Label ID="lbl_nave_assessment" runat="server" Text='<%# Bind("nave_assessment") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="विक्री लागवडी योग्य क्षेत्र"><EditItemTemplate><asp:TextBox ID="txt_vikri_area" runat="server" Text='<%# Bind("vikri_area") %>'
                                                            CssClass="form_txt_85"></asp:TextBox><br /><asp:RequiredFieldValidator ID="rfvtxt_vikri_area" runat="server" ControlToValidate="txt_vikri_area"
                                                            ErrorMessage="क्षेत्र भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></EditItemTemplate><FooterTemplate><asp:TextBox ID="txtNew_vikri_area" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNew_vikri_area" runat="server" ControlToValidate="txtNew_vikri_area"
                                                            Enabled="false" ErrorMessage="विक्री क्षेत्र भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></FooterTemplate><ItemTemplate><asp:Label ID="lbl_Vikri_area" runat="server" Text='<%# Bind("vikri_area") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="विक्री पोटखराब क्षेत्र"><EditItemTemplate><asp:TextBox ID="txt_vikri_potkharaba" runat="server" Text='<%# Bind("vikri_potkharaba") %>'
                                                            CssClass="form_txt_85"></asp:TextBox><br /><asp:RequiredFieldValidator ID="rfvtxt_vikri_potkharaba" runat="server" ControlToValidate="txt_vikri_potkharaba"
                                                            ErrorMessage="क्षेत्र भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></EditItemTemplate><FooterTemplate><asp:TextBox ID="txtNew_potkharaba_area" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate><ItemTemplate><asp:Label ID="lbl_Vikri_potkharaba" runat="server" Text='<%# Bind("vikri_potkharaba") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="घेणाऱ्याचा खा.क्रमांक नवीन असल्यास "><ItemTemplate><asp:Label ID="lblbuyer_khata_notemp" runat="server" Text='<%# Bind("TKN") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="घेणाऱ्याचा खा.क्रमांक"><ItemTemplate><asp:Label ID="lblbuyer_khata_no" runat="server" Text='<%# Bind("buyer_khata_no") %>'></asp:Label></ItemTemplate><FooterTemplate><asp:TextBox ID="txtNew_buyer_khata_no" runat="server" Visible="false" Text="0" Enabled="false"
                                                            CssClass="form_txt_85"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNew_buyer_khata_no" runat="server" ControlToValidate="txtNew_buyer_khata_no"
                                                            Enabled="false" ErrorMessage="खा.क्रमांक भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></FooterTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="घेणाऱ्या खातेदाराचे नाव"><FooterTemplate><asp:TextBox ID="txtNewBuyerName" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNewBuyerName" runat="server" ControlToValidate="txtNewBuyerName"
                                                            Enabled="false" ErrorMessage="नाव भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></FooterTemplate><ItemTemplate><asp:Label ID="lblBuyerName" runat="server" Text='<%# Bind("buyer_fullname") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="घेणाऱ्या खातेदाराचे हिस्सा लागवडी योग्य क्षेत्र"><EditItemTemplate><asp:TextBox ID="txt_purchase_area" runat="server" Text='<%# Bind("purchase_area") %>'
                                                            CssClass="form_txt_85" OnTextChanged="txt_purchase_area_TextChanged"></asp:TextBox><br /><asp:RequiredFieldValidator ID="rfvtxt_purchase_area" runat="server" ControlToValidate="txt_purchase_area"
                                                            ErrorMessage="क्षेत्र भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></EditItemTemplate><FooterTemplate><asp:TextBox ID="txtNew_purchase_area" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNew_purchase_area" runat="server" ControlToValidate="txtNew_purchase_area"
                                                            Enabled="false" ErrorMessage="Purchase area भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></FooterTemplate><ItemTemplate><asp:Label ID="lbl_purchase_area" runat="server" Text='<%# Bind("purchase_area") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="घेणाऱ्या खातेदाराचे हिस्सा पोटखराब क्षेत्र"><EditItemTemplate><asp:TextBox ID="txt_buyer_potkharaba" runat="server" Text='<%# Bind("buyer_potkharaba") %>'
                                                            CssClass="form_txt_85"></asp:TextBox><br /></EditItemTemplate><FooterTemplate><asp:TextBox ID="txtNew_nave_potkharaba" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate><ItemTemplate><asp:Label ID="lbl_purchase_potkharaba" runat="server" Text='<%# Bind("buyer_potkharaba") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="आकारणी" Visible="false"><EditItemTemplate><asp:TextBox ID="txt_akarni" runat="server" Text='<%# Bind("buyer_assessment") %>'
                                                            Enabled="false" CssClass="form_txt_85"></asp:TextBox><br /></EditItemTemplate><ItemTemplate><asp:Label ID="lbl_akarni" runat="server" Text='<%# Bind("buyer_assessment") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="नवीन फ़ेरफ़ार क्रमांक" Visible="false"><ItemTemplate><asp:Label ID="lbl_mut_no" runat="server" Text='<%# Bind("mut_no") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                            </Columns>
                                            <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                                        </asp:GridView>
                                        <div class="clear_br">
                                        </div>
                                        <center>
                                            <asp:Button ID="btnTmpSellerBuyer" runat="server" Text="माहिती जतन करा" OnClick="btnTmpSellerBuyer_Click" CssClass="form_lbl" Visible="False" /></center>

                                    </div>
                                    <%--</div>--%>
                                </asp:View>
                                <asp:View ID="viewBuyer_Seller_NamesInfo" runat="server">
                                    <center>
                                        <asp:Label ID="Label4" runat="server" CssClass="form_lbl_red_ss" Text="लिहुन देणारे व घेणारे खाते यांची माहिती"></asp:Label></center>
                                    <br />
                                    <div class="row">
                                        <asp:Button ID="btnMut" runat="server" Text="काम संपल्याची घोषणा"
                                            Visible="false" OnClick="btnMut_Click" CssClass="form_lbl" Enabled="False" />&nbsp;&nbsp;&nbsp;
                                <asp:Button ID="btnAddNewBuyers" runat="server" Text="नवीन खातेदारांची नावे भरा "
                                    Visible="false" OnClick="btnAddNewBuyers_Click" CssClass="form_lbl" />
                                    </div>
                                    <div class="clear">
                                        <br />
                                    </div>
                                    <div id="Panel2" class="row">
                                        <%-- <asp:Panel ID="Panel2" runat="server" Width="100%" Height="130px" ScrollBars="both">--%>
                                        <asp:Label ID="lblOtherRights" runat="server" Text="इतर अधिकारांची माहिती" CssClass="form_lbl_color_underline_no"></asp:Label>
                                        <asp:GridView ID="grdMutKharedi" runat="server" AllowPaging="true" AutoGenerateColumns="False"
                                            PageSize="10" TabIndex="25" CssClass="grid" Width="100%" OnPageIndexChanging="grdMutKharedi_PageIndexChanging"
                                            OnRowEditing="grdMutKharedi_RowEditing" OnRowUpdating="grdMutKharedi_RowUpdating"
                                            OnRowCancelingEdit="grdMutKharedi_RowCancelingEdit" Enabled="False">
                                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                                            <Columns>
                                                <asp:TemplateField HeaderText=""><EditItemTemplate><asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="False" CommandName="Update"
                                                            Text="सुधारीत" ToolTip="सुधारीत" Width="50px"></asp:LinkButton>| <asp:LinkButton ID="LinkButton2" runat="server" CausesValidation="False" CommandName="Cancel"
                                                    Text="रद्द" ToolTip="रद्द"></asp:LinkButton></EditItemTemplate><ItemTemplate><asp:LinkButton ID="LinkButton4" runat="server" CausesValidation="False" CommandName="Edit"
                                                            Text="सर्व्हे क्रमांकनिहाय इतर अधिकारांची माहिती भरा" ToolTip="दुरूस्ती"></asp:LinkButton></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="सर्वे क्रमांक"><ItemTemplate><asp:Label ID="lblPins" runat="server" Text='<%# Bind("pins") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="इतर अधिकार"><EditItemTemplate><asp:TextBox ID="txt_Other_Rights" runat="server" Text='<%# Bind("other_rights") %>'
                                                            CssClass="form_txt_85" MaxLength="200"></asp:TextBox><br /></EditItemTemplate><ItemTemplate><asp:Label ID="lblOther_Rights" runat="server" Text='<%# Bind("other_rights") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="फ़ेरफ़ार क्रमांक"><ItemTemplate><asp:Label ID="lblmut_no" runat="server" Text='<%# Bind("mut_no") %>'></asp:Label></ItemTemplate></asp:TemplateField>
                                            </Columns>
                                            <FooterStyle CssClass="gridfooter" />
                                            <PagerStyle CssClass="gridpager" />
                                            <SelectedRowStyle CssClass="gridselectdrow" />
                                            <HeaderStyle CssClass="gridheader" />
                                            <RowStyle CssClass="gridrow" />
                                        </asp:GridView>
                                        <%--</asp:Panel>--%>
                                    </div>
                                    <div class="clear">
                                        <br />
                                    </div>
                                    <center>
                                        <asp:Label ID="Label34" runat="server" Text="संमती देणारे आहेत का?" CssClass="form_lbl"></asp:Label>
                                        <asp:RadioButton ID="rdbAgreedYes" runat="server" Text="होय" OnCheckedChanged="rdbAgreedYes_CheckedChanged"
                                            AutoPostBack="True" GroupName="SammatiName" CssClass="form_lbl" />
                                        <asp:RadioButton ID="rdbAgreedNo" runat="server" Text="नाही" GroupName="SammatiName"
                                            OnCheckedChanged="rdbAgreedNo_CheckedChanged" CssClass="form_lbl" AutoPostBack="true"
                                            Checked="true" />
                                    </center>
                                    <br />
                                    <div class="row">
                                        <asp:Panel ID="Panel4" runat="server" Width="100%" Visible="false" ScrollBars="Vertical"
                                            CssClass="bs_pnl" Height="150px">
                                            <asp:Label ID="Label6" runat="server" Text=" संमती देणाऱ्याची नावे " CssClass="form_lbl_color_underline_no"></asp:Label>
                                            <br />
                                            <asp:GridView ID="gvAgreed" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                                OnPageIndexChanging="gvAgreed_PageIndexChanging" OnRowCancelingEdit="gvAgreed_RowCancelingEdit"
                                                OnRowCommand="gvAgreed_RowCommand" OnRowDeleting="gvAgreed_RowDeleting" OnRowEditing="gvAgreed_RowEditing"
                                                OnRowUpdating="gvAgreed_RowUpdating" Visible="true" PageSize="10" ShowFooter="True"
                                                CssClass="grid" Width="100%" OnRowDataBound="gvAgreed_RowDataBound">
                                                <PagerSettings FirstPageText="First" LastPageText="Last" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText=""><EditItemTemplate><asp:LinkButton ID="btnUpdateA" runat="server" CausesValidation="True" CommandName="Update"
                                                                Text="सुधारीत" Width="50px"></asp:LinkButton>| <asp:LinkButton ID="btnCancelA" runat="server" CausesValidation="False" CommandName="Cancel"
                                                        Text="रद्द"></asp:LinkButton></EditItemTemplate><FooterTemplate><asp:LinkButton ID="btnAddA" runat="server" CausesValidation="False" CommandName="New"
                                                                Text="नवीन" Width="50px"></asp:LinkButton>| <asp:LinkButton ID="LinkCancelA" runat="server" CausesValidation="False" CommandName="Cancel"
                                                        Text="रद्द"></asp:LinkButton></FooterTemplate><ItemTemplate><asp:LinkButton ID="btnEditA" runat="server" CausesValidation="False" CommandName="Edit"
                                                                Text="दुरूस्ती" Width="50px"></asp:LinkButton>| <asp:LinkButton ID="LinkButton13" runat="server" CausesValidation="False" CommandName="Delete"
                                                        Text="मिटवा"></asp:LinkButton></ItemTemplate><ItemStyle Width="15%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText="खाता क्रमांक"><EditItemTemplate><asp:TextBox ID="txtKhataNo" runat="server" Text='<%# Bind("khata_no") %>' CssClass="form_txt_85" MaxLength="8"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtKhataNo" runat="server" ControlToValidate="txtKhataNo"
                                                                ErrorMessage="खाता क्रमांकभरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="कृपया योग्य अंक भरा" ControlToValidate="txtKhataNo" CssClass="form_lbl_red_s" Display="Dynamic" ValidationExpression="^[0-9]{1,5}$"></asp:RegularExpressionValidator></EditItemTemplate><FooterTemplate><edititemtemplate></edititemtemplate><asp:TextBox ID="txtNewKhataNo" runat="server" Visible="false" CssClass="form_txt_85" MaxLength="8"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNewKhataNo" runat="server" ControlToValidate="txtNewKhataNo"
                                                                Enabled="false" ErrorMessage="खाता क्रमांकभरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="कृपया योग्य अंक भरा" ControlToValidate="txtNewKhataNo" CssClass="form_lbl_red_s" Display="Dynamic" ValidationExpression="^[0-9]{1,5}$"></asp:RegularExpressionValidator></FooterTemplate><ItemTemplate><asp:Label ID="lblPartyKhataNo" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label></ItemTemplate><ItemStyle Width="15%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText="प्रथम नांव"><EditItemTemplate><asp:TextBox ID="txtFirstNameA" runat="server" Text='<%# Bind("PartyFName") %>' CssClass="form_txt_85" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtFirstNameA" runat="server" ControlToValidate="txtFirstNameA"
                                                                ErrorMessage="प्रथम नांव भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="editrevFname" runat="server" ErrorMessage="कृपया  प्रथम नांव योग्य भरा" ControlToValidate="txtFirstNameA" CssClass="form_lbl_red_s" Display="Dynamic" ValidationExpression="^[a-zA-Z ]+$"></asp:RegularExpressionValidator></EditItemTemplate><FooterTemplate><edititemtemplate></edititemtemplate><asp:TextBox ID="txtNewFirstNameA" runat="server" Visible="false" CssClass="form_txt_85" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNewFirstNameA" runat="server" ControlToValidate="txtNewFirstNameA"
                                                                Enabled="false" ErrorMessage="प्रथम नांव भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="footerrevFname" runat="server" ErrorMessage="कृपया  प्रथम नांव योग्य भरा" ControlToValidate="txtNewFirstNameA" CssClass="form_lbl_red_s" Display="Dynamic" ValidationExpression="^[a-zA-Z ]+$"></asp:RegularExpressionValidator></FooterTemplate><ItemTemplate><asp:Label ID="lblPartyFNameA" runat="server" Text='<%# Bind("PartyFName") %>'></asp:Label></ItemTemplate><ItemStyle Width="15%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText="वडील/पतीचे नांव"><EditItemTemplate><asp:TextBox ID="txtMiddleNameA" runat="server" Text='<%# Bind("PartyMName") %>'
                                                                Width="100px" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtMiddleNameA" runat="server" ControlToValidate="txtMiddleNameA"
                                                                ErrorMessage="वडील/पतीचे नांव भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="editrevMiddleNameA" runat="server" ErrorMessage="कृपया  वडील/पतीचे नांव योग्य भरा" ControlToValidate="txtMiddleNameA"
                                                                CssClass="form_lbl_red_s" Display="Dynamic" ValidationExpression="^[a-zA-Z ]+$"></asp:RegularExpressionValidator></EditItemTemplate><FooterTemplate><edititemtemplate><asp:TextBox ID="txtNewMiddleNameA" runat="server" Visible="false" 
                                            CssClass="form_txt_85" MaxLength="50" ></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNewMiddleNameA" runat="server" 
                                            ControlToValidate="txtNewMiddleNameA" Enabled="false" 
                                            ErrorMessage="वडील/पतीचे नांव भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="footerrevMiddleNameA" runat="server" ErrorMessage="कृपया  वडील/पतीचे नांव योग्य भरा" ControlToValidate="txtNewMiddleNameA" 
                                                           CssClass="form_lbl_red_s" Display="Dynamic" ValidationExpression="^[a-zA-Z ]+$" ></asp:RegularExpressionValidator></edititemtemplate></FooterTemplate><ItemTemplate><asp:Label ID="lblPartyMNameA" runat="server" Text='<%# Bind("PartyMName") %>'></asp:Label></ItemTemplate><ItemStyle Width="15%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText="आडनांव"><EditItemTemplate><asp:TextBox ID="txtSurNameA" runat="server" Text='<%# Bind("PartyLName") %>' CssClass="form_txt_85" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtSurNameA" runat="server" ControlToValidate="txtSurNameA"
                                                                ErrorMessage="आडनांव भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="EditSurnameNameA" runat="server" ErrorMessage="कृपया  आडनांव नांव योग्य भरा" ControlToValidate="txtSurNameA"
                                                                CssClass="form_lbl_red_s" Display="Dynamic" ValidationExpression="^[a-zA-Z ]+$"></asp:RegularExpressionValidator></EditItemTemplate><FooterTemplate><edititemtemplate><asp:TextBox ID="txtNewSurNameA" runat="server" Visible="false" CssClass="form_txt_85" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNewSurNameA" runat="server" 
                                            ControlToValidate="txtNewSurNameA" Enabled="false" ErrorMessage="आडनांव भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></edititemtemplate><asp:RegularExpressionValidator ID="footerSurnameNameA" runat="server" ErrorMessage="कृपया  आडनांव नांव योग्य भरा" ControlToValidate="txtNewSurNameA"
                                                                CssClass="form_lbl_red_s" Display="Dynamic" ValidationExpression="^[a-zA-Z ]+$"></asp:RegularExpressionValidator></FooterTemplate><ItemTemplate><asp:Label ID="lblPartyLNameA" runat="server" Text='<%# Bind("PartyLName") %>'></asp:Label></ItemTemplate><ItemStyle Width="15%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText="पत्ता"><EditItemTemplate><asp:TextBox ID="txtAddressA" runat="server" Text='<%# Bind("Address") %>' CssClass="form_txt_85" MaxLength="100"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtAddressA" runat="server" ControlToValidate="txtAddressA"
                                                                ErrorMessage="पत्ता भरा  " CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></EditItemTemplate><FooterTemplate><edititemtemplate></edititemtemplate><asp:TextBox ID="txtNewAddressA" runat="server" Visible="false" CssClass="form_txt_85" MaxLength="100"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNewAddressA" runat="server" ControlToValidate="txtNewAddressA"
                                                                Enabled="false" ErrorMessage="पत्ता भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></FooterTemplate><ItemTemplate><asp:Label ID="lblAddressA" runat="server" Text='<%# Bind("Address") %>'></asp:Label></ItemTemplate><ItemStyle Width="15%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText="प्रकार"><EditItemTemplate><asp:DropDownList ID="drpPartyType" runat="server" Visible="false" AutoPostBack="True"><asp:ListItem Value="P">कुल मुखत्यारपत्र</asp:ListItem><asp:ListItem Value="C">संमती</asp:ListItem><asp:ListItem Value="O">इतर</asp:ListItem></asp:DropDownList><asp:RequiredFieldValidator ID="rfvdrpPartyType" runat="server" ControlToValidate="drpPartyType"
                                                                ErrorMessage="प्रकार भरा  " CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></EditItemTemplate><FooterTemplate><asp:DropDownList ID="drpNewPartyType" runat="server" Visible="false" AutoPostBack="True"><asp:ListItem Value="P">कुल मुखत्यारपत्र</asp:ListItem><asp:ListItem Value="C">संमती</asp:ListItem><asp:ListItem Value="O">इतर</asp:ListItem></asp:DropDownList><asp:RequiredFieldValidator ID="rfvdrpNewPartyType" runat="server" ControlToValidate="drpNewPartyType"
                                                                Enabled="false" ErrorMessage="प्रकार भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator></FooterTemplate><ItemTemplate><asp:Label ID="lblPartyType" runat="server" Text='<%# Bind("flag") %>'></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                                </Columns>
                                                <FooterStyle CssClass="gridpager" />
                                                <PagerStyle CssClass="gridpager" />
                                                <SelectedRowStyle CssClass="gridselectdrow" />
                                                <HeaderStyle CssClass="gridheader" />
                                                <RowStyle CssClass="gridrow" />
                                            </asp:GridView>
                                            <asp:Label ID="lblSanmatiMsg" Style="width: 100%; color: #cc3300; text-align: center"
                                                runat="server" Font-Bold="True" Width="440px"></asp:Label>
                                        </asp:Panel>
                                    </div>
                                    <div class="clear_br">
                                    </div>
                                    <%-- not required-----    
                            <center>
                                <asp:Button ID="btnsavedraft" runat="server" Text="माहिती जतन करा"  CssClass="form_lbl" TabIndex="10"  ValidationGroup="check" OnClick="btnsavedraft_Click"/>

                             </center>--%>
                                </asp:View>
                            </asp:MultiView>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <asp:Panel ID="pnlShowDeal" runat="server" Visible="False">

                        <div class="row">
                            <asp:Label ID="Label9" runat="server" Text="व्यवहाराचा तपशील" CssClass="form_lbl"></asp:Label>
                        </div>
                        <div class="row">
                            <asp:RequiredFieldValidator ID="rfvdeal" runat="server" ErrorMessage="व्यवहाराचा तपशील भरा"
                                ControlToValidate="txtdeal" CssClass="form_lbl_red_s" ValidationGroup="save">
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:RequiredFieldValidator>
                            <asp:TextBox ID="txtdeal" runat="server" CssClass="form_txt_96" TextMode="MultiLine"
                                Height="110px" Width="1039px" Enabled="False"></asp:TextBox>
                        </div>

                    </asp:Panel>
                    <div class="clear_br">
                    </div>
                    <center>
                        <asp:Label ID="lblMessage" runat="server" Font-Bold="True" CssClass="form_lbl_red_s"></asp:Label></center>
                    <center>
                        <div class="row">
                            <center>
                                <asp:Button ID="btnprev_btm" runat="server" OnClick="btnprev_Click" Text="मागे जा"
                                    TabIndex="18" CssClass="form_lbl" />
                                <asp:Button ID="btnCancel_btm" runat="server" TabIndex="5" Text="रदद करा" ToolTip="रदद करा"
                                    OnClick="btnCancel_Click" CssClass="form_lbl" Visible="False" />
                                <asp:Button ID="btndealtxt" runat="server" CssClass="form_lbl" Text="व्यवहाराचा तपशील दाखवा"
                                    OnClick="btndealtxt_Click" ValidationGroup="check" />
                                <asp:Button ID="btnSaveProceed_btm" runat="server" Text="माहिती साठवा" OnClick="btnSaveProceed_Click" Enabled="false"
                                    ValidationGroup="check" CssClass="form_lbl" Visible="False" OnClientClick="Confirm();" />
                                <asp:Button ID="btnreport6d_btm" runat="server" OnClick="btnreport6d_Click" Text="फ़ेरफ़ार रजिस्टर उतारा"
                                    TabIndex="16" CssClass="form_lbl" Enabled="False" />
                            </center>
                        </div>
                        <div class="clear_br">
                        </div>
                </asp:Panel>
                <asp:HiddenField ID="hfOperation" runat="server" />
                <asp:HiddenField ID="hfFlag" runat="server" />
                <asp:HiddenField ID="hfFlagAgain" runat="server" />
                <asp:HiddenField ID="hfDistrictCode" runat="server" />
                <asp:HiddenField ID="hfDatabaseName" runat="server" />
                <asp:HiddenField ID="hfSchemaName" runat="server" />
                <asp:HiddenField ID="hfloginid" runat="server" />
                <asp:HiddenField ID="hftahsilcode" runat="server" />
                <asp:HiddenField ID="hfClickCount" runat="server" />
                <asp:HiddenField ID="hfKharediType" runat="server" />
                <asp:HiddenField ID="hfSaleType" runat="server" />
                <asp:HiddenField ID="hdfMutno1" runat="server" />
                <asp:HiddenField ID="hf1" runat="server" />
                <asp:HiddenField ID="hdfccode" runat="server" />
                <asp:HiddenField ID="hdfMutType1" runat="server" />
                <asp:HiddenField ID="hdfMutName" runat="server" />
                <asp:HiddenField ID="hdfOprType" runat="server" />
                <asp:HiddenField ID="hdfSroThtype" runat="server" />
                <asp:HiddenField ID="hdfuserid1" runat="server" />
                <asp:HiddenField ID="hfRptName" runat="server" />
                <asp:HiddenField ID="hfOther" runat="server" />
                <asp:HiddenField ID="hfDBATool" runat="server" />
                <asp:HiddenField ID="hfSellerPartDefKno" runat="server" />
                <asp:HiddenField ID="hfCountStatus" runat="server" />
                <asp:HiddenField ID="hfSROdeal" runat="server" />
                <asp:HiddenField ID="hfRegisterFlag" runat="server" />


                <cc1:ValidatorCalloutExtender ID="vcedocnumber" runat="server" TargetControlID="rfvdocnumber">
                </cc1:ValidatorCalloutExtender>

                <cc1:ValidatorCalloutExtender ID="VceDocdate" runat="server" TargetControlID="rfvtxtdatetran">
                </cc1:ValidatorCalloutExtender>

                <cc1:ValidatorCalloutExtender ID="Vcsdocprice" runat="server" TargetControlID="rfvdocprice">
                </cc1:ValidatorCalloutExtender>
            </asp:Panel>

            <asp:Button ID="btnNotUse" runat="server" Text="Button" Style="display: none" />
            <cc1:ModalPopupExtender ID="mpe" runat="server" PopupControlID="pnlPopup" TargetControlID="btnNotUse"
                OkControlID="btnYes" BackgroundCssClass="modalBackground" />

            <asp:Panel ID="pnlPopup" runat="server" Style="background-color: #FFFFFF; width: 40%; height: 20%; border: 3px solid #0DA9D0; border-radius: 12px; padding: 0;">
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

             <div id="divImage" style="display: none">
                         <div id="blur">

                <asp:Panel ID="Panel3" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
              
                        <img alt="" src="Image/process.gif"  width="200px" height="300px" />
                     <asp:Label ID="lblText" runat="server" Font-Bold="true" ForeColor="White" Font-Size="Medium" Text=""></asp:Label>
                    </asp:Panel>
            </div>
                    </div>  
        </ContentTemplate>
    </asp:UpdatePanel>


 
</asp:Content>
