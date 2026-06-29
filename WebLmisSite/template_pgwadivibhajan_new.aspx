<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="template_pgwadivibhajan_new.aspx.cs" Inherits="pgwadivibhajan_new" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">

        function Confirm() {
            var confirm_value = document.createElement("INPUT");

            confirm_value.type = "hidden";
            confirm_value.name = "confirm_value";


            if (confirm("जुन्या व नवीन गावातील सर्व सर्व्हे क्रमांक आपण बरोबर बदलले आहेत का? आपण बदललेले सर्व नवीन सर्व्हे क्रमांक बरोबर असतील तरच ok बटनवर क्लिक करा अथवा आपणास नवीन सर्व्हे क्रमांकांमध्ये काही दुरुस्ती करावयाची असल्यास Cancel बटनवर क्लिक करा.OK बटन क्लिक केल्यानंतर आपणास सदर फेरफार मध्ये काहीही बदल करता येणार नाही.सदर फेरफार प्रमाणित केल्यानंतर आपणास बदललेल्या सर्व्हे क्रमांकांमध्ये काहीही बदल करता येणार नाही याची कृपया नोंद घ्यावी."))
            {
                confirm_value.value = "Yes";
            }
            else {
                confirm_value.value = "No";
            }
            document.forms[0].appendChild(confirm_value);

        }

        function checkDate1(sender, args) {
            if (sender._selectedDate > new Date()) {
                alert("योग्य  दिनांक  भरा !");
                document.getElementById("<%=dText1.ClientID%>").value = '';

            }

        }
        function checkDate2(sender, args) {
            if (sender._selectedDate > new Date()) {
                alert("योग्य  दिनांक  भरा !");
                document.getElementById("<%=dText2.ClientID%>").value = '';

            }

        }
        function confirm_check() {
            if (confirm("नवीन गावात जाणारे सर्व सर्व्हे क्रमांक  निवडून झाले आहेत का ? ") == true) {
                document.getElementById('ctl00_ContentPlaceHolder1_HiddenField1').value = "true";
                return true;
            }
            else {
                document.getElementById('ctl00$ContentPlaceHolder1$HiddenField1').value = "false";
                return false;
            }
            return false;
        }
        function allselect_check() {
            if (confirm("नवीन गावात जाणारे सर्व सर्व्हे निवडून झाले आहेत का ?झाले असतील तर OK वर क्लिक करा.अजून सर्व्हे क्रमांक घ्यायचे असतील तर CANCEL क्लिक करा.  ? ") == true) {
                document.getElementById('ctl00_ContentPlaceHolder1_HiddenField1').value = "true";
                return true;
            }
            else {
                document.getElementById('ctl00$ContentPlaceHolder1$HiddenField1').value = "false";
                return false;
            }
            return false;
        }
        function final_save() {
            var confirm_value = document.createElement("INPUT");
            confirm_value.type = "hidden";
            confirm_value.name = "confirm_value";
            if (confirm("वाडीविभाजन या फेरफाराने जे सर्व्हे क्रमांक नवीन गावात जाणार आहेत  ते सर्व निवडून झाले आहेत का ?\nजे सर्व्हे क्रमांक बदलायचे आहेत ते बदलून झाले आहेत का?\nOK म्हणल्यास हा फेरफार साठवला जाईल परत त्यात कोणता ही बदल करता येणार नाही.") == true) {
                confirm_value.value = "Yes";
            }
            else {
                confirm_value.value = "No";
            }
           
            document.forms[0].appendChild(confirm_value);

           // CheckSign();
        }


        function CheckSign() {
            try {
                var certificte = new ActiveXObject("pdfSigner.Class1");
                var c = certificte.certificate_token();
                var pk = '<%= Session["pk"].ToString() %>';
           if (c.split('#')[0] == pk) {
               // alert("You can continue.....");
           }
           else {
               alert('You are using wrong digital signature..');
               window.location = window.location.protocol + '//' + window.location.hostname + '/eferfar2beta/logout.aspx';
               return false;
           }
       }
       catch (ex) {
           alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
           window.location = window.location.protocol + '//' + window.location.hostname + '/eferfar2beta/logout.aspx';
           return false;
       }
       return true;
        }


        function openreport() {

            window.open("repo_rptSurveyold.aspx");
            window.open("repo_rptSurveynew.aspx");
            window.open("repo_rptSurveyoldnc.aspx");
            window.open("repo_rptSurveynewnc.aspx");
            window.open("repo_rptSurveyoldvillage.aspx");

        }


    </script>
    <div class="clear_br"></div>
    <asp:Panel ID="pnlmut" runat="server">
        <div class="clear_br"></div>
        <div align="left">
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblmutno" runat="server" Text="फेरफार क्रमांक :"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:TextBox ID="txtmutno" runat="server" Enabled="false"></asp:TextBox>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblwadimut" runat="server" Text="जतन केलेले फेरफार क्रमांक" Visible="False"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;
                <asp:DropDownList ID="ddlolmutno" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlolmutno_SelectedIndexChanged" Visible="False">
                </asp:DropDownList>
            
        </div>


    </asp:Panel>
    <div class="clear_br"></div>
    <div class="all_pnl" align="center">

        <asp:Panel runat="server" ID="pnl_wadi_menu">
            <div class="clear_br"></div>
            <asp:Button ID="btnprereq" runat="server" OnClick="btnprereq_Click" Text="1.वाडीविभाजन पुर्वतयारी " />
            <asp:Button ID="btnpinsel" runat="server" OnClick="btnpinsel_Click" Text="2.सर्व्हे क्रमांक निवडा"  />
            <asp:Button ID="btnshowsurvey" runat="server" OnClick="btnshowsurvey_Click" Text="5/11.निवडलेले / बदललेले सर्व्हे क्रमांक पहा " Width="265px" />
            <asp:Button ID="btnpinchange" runat="server" Text="6.सर्व्हे क्रमांक बदलणे" OnClick="btnpinchange_Click"></asp:Button>
            
           <%-- <asp:Button ID="btnshowchsurvey" runat="server" OnClick="btnshowchsurvey_Click" Text="11.बदललेले सर्व्हे क्रमांक पहा " Enabled="false" Width="224px" />--%>
            <asp:Button ID="btnnewvillage" runat="server" Text="12.नवीन गाव निवडा" OnClick="btnnewvillage_Click" Enabled="False"></asp:Button>
           

          
           

        </asp:Panel>

         <asp:Label ID="lblmsg" runat="server" Visible="false" Font-Bold="true" ForeColor="Red"></asp:Label>
        <asp:Panel ID="pnlsurveyselection" runat="server" class="all_pnl" Visible="false">
            <div>
                <div class="clear_br"></div>
                <asp:Panel ID="pnlrdbtn" runat="server" BorderWidth="1" Width="25%">
                <asp:RadioButtonList ID="rdbpinsel" runat="server" RepeatDirection="Horizontal" AutoPostBack="True" Visible="false" OnSelectedIndexChanged="rdbpinsel_SelectedIndexChanged">
                    <asp:ListItem >सर्व सर्व्हे क्रमांक </asp:ListItem>
                   <%-- <asp:ListItem>Serially</asp:ListItem>--%>
                </asp:RadioButtonList>
                    </asp:Panel>
                <br />
                <div>
                    <asp:Panel ID="pnlseries" runat="server" Visible="false">
                        <asp:Label ID="lblfirstsurvey" runat="server" Text="पहिला सर्व्हे क्रमांक "></asp:Label>
                        <asp:TextBox ID="txtfirstsurvey" runat="server" MaxLength="5"></asp:TextBox>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
               <asp:Label ID="lbllastsurvey" runat="server" Text="शेवटचा सर्व्हे क्रमांक "></asp:Label>
                        <asp:TextBox ID="txtlastsurvey" runat="server" MaxLength="5"></asp:TextBox>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                       <asp:Button ID="btnsearch" runat="server" OnClick="btnsearch_Click" Text="शोधा " />
                    </asp:Panel>
                </div>
                <br />
                  <asp:Label ID="Label1" runat="server" Font-Bold="true" Visible="false" Text="Note: 1.आपणास सर्व्हे क्रमांक जर नवीन गावात पाठवायचा असेल व सदरचा सर्व्हे क्रमांक नवीन गावात बदलावयाचा नसेल तर फक्त नवीन गावात जाणारे सर्व्हे क्रमांक निवडा (First Column) मधील checkbox टिक करा . " ></asp:Label>
                <br />
                  <asp:Label ID="Label2"  runat="server" Font-Bold="true" Visible="false" Text="Note: 2.आपणास सर्व्हे क्रमांक जर नवीन गावात पाठवायचा असेल व सदरचा सर्व्हे क्रमांक नवीन गावात बदलावयाचा असेल तर दोन्ही Column  मधील checkbox टिक करा ."  ></asp:Label>
                <br />
                 <asp:Label ID="Label3"  runat="server" Font-Bold="true" Visible="false" Text="Note: 3.आपणास सर्व्हे क्रमांक जर जुन्या गावात बदलावयाचा असेल तर फक्त सर्व्हे क्रमांक बदलण्यासाठी टिक करा (Second Column) मधील checkbox टिक करा . " ></asp:Label>
                <br />
                <br />
                <asp:Panel ID="pnlshowsurvey" runat="server" ScrollBars="Vertical" Height="300px">

                    
                    <asp:GridView ID="grdpin" runat="server" AutoGenerateColumns="False" Width="70%" Visible="False">

                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:Label ID="lblmvpin" runat="server" Text="नवीन गावात जाणारे सर्व्हे क्रमांक निवडा" Width="100px"></asp:Label>
                                    <asp:CheckBox ID="mvpinheader" runat="server" Checked="False" OnCheckedChanged="mvpinheader_CheckedChanged" AutoPostBack="true" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkmvpin" runat="server" Checked="False" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे क्रमांक बदलण्यासाठी टिक करा">
                                <HeaderTemplate>
                                    <asp:Label ID="lblchngpin" runat="server" Text="सर्व्हे क्रमांक बदलण्यासाठी टिक करा" Width="80px"></asp:Label>
                                    <asp:CheckBox ID="chngpinheader" runat="server" Checked="False" AutoPostBack="true" OnCheckedChanged="chngpinheader_CheckedChanged" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkchngpin" runat="server" Checked="False" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin1" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin2" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin3" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin4" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin5" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin6" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin7" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin8" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे क्रमांक" ItemStyle-Width="40%">
                                <ItemTemplate>
                                    <asp:Label ID="lblsurvey" runat="server" Text='<%# Bind("SurveyNo") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="gridheader1" />
                    </asp:GridView>
                </asp:Panel>
                <div class="clear_br"></div>
                <asp:Button ID="btnsave" runat="server" Text="3.निवडलेले सर्व्हे क्रमांक गावात पाठवा" Visible="false" OnClick="btnsave_Click" OnClientClick="return confirm_check();" />
                <asp:Button ID="btnsaveall" runat="server" Text="4.निवडलेले सर्व सर्व्हे क्रमांक साठवा " OnClick="btnsaveall_Click" Visible="false" />
                <br />
                <br />
                <asp:HiddenField ID="hfCcode" runat="server" />
                <asp:HiddenField ID="HiddenField1" runat="server" />
                <br />
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlchngpin" runat="server" BorderWidth="1">
            <div class="clear_br"></div>
           
            <asp:Button ID="visible_old" runat="server" Text="7.नवीन गावात जाणारे सर्व्हे क्रमांक बदला." OnClick="visible_old_Click" Visible="false" />
            <asp:Button ID="visible_new" runat="server" Text="9.जुन्या गावातील सर्व्हे क्रमांक बदला. " OnClick="visible_new_Click" Visible="false" />
            
            <br /><br />
              <asp:Label ID="Label4" runat="server" Font-Bold="true" Text="Note : कृपया सर्व्हे क्रमांक बदलण्यापूर्वी सर्व्हे क्रमांकासमोरील Checkbox क्लिक करा ..!!! " Visible="false"></asp:Label>

            <div class="clear_br"></div>
            <div>
                <asp:Label ID="lbllimitchange" runat="server" Text="किती सर्व्हे क्रमांक बदल्याचे आहेत त्याची संख्या भरा. " Visible="false"></asp:Label>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:TextBox ID="txtcount" runat="server" Visible="false" MaxLength="5"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnchngcount" runat="server" Text="सर्व्हे क्रमांक दाखवा" OnClick="btnchngcount_Click" Visible="false" />
                <hr />
            </div>
            <asp:Panel ID="pnlnewvillage" runat="server" Visible="false">

                <div class="clear_br"></div>
                <asp:Label ID="lblnewpinchng" runat="server" Text="नविन गावातील सर्व्हे क्रमांक बदला. " Font-Bold="True" Font-Size="Medium"></asp:Label>
                <div class="clear_br"></div>
                <asp:GridView ID="grdnewpin" runat="server" AutoGenerateColumns="False">
                    <Columns>

                        <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:Label ID="lblallselect" runat="server" Text="नवीन गावात बदलणारे सर्व्हे क्रमांक निवडा" Width="100px"></asp:Label>
                                    <asp:CheckBox ID="chkallselect" runat="server" Checked="False" OnCheckedChanged="chkallselect_CheckedChanged" AutoPostBack="true" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkselect" runat="server" Checked="False" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>

                        <asp:TemplateField HeaderText="Pin">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin1">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin2">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin3">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin4">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin5">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin6">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin7">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin8">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin" runat="server" Text='<%# Bind("newpin") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin1">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin1" runat="server" Text='<%# Bind("newpin1") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin2">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin2" runat="server" Text='<%# Bind("newpin2") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin3">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin3" runat="server" Text='<%# Bind("newpin3") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin4">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin4" runat="server" Text='<%# Bind("newpin4") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin5">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin5" runat="server" Text='<%# Bind("newpin5") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin6">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin6" runat="server" Text='<%# Bind("newpin6") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin7">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin7" runat="server" Text='<%# Bind("newpin7") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin8">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin8" runat="server" Text='<%# Bind("newpin8") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                     <HeaderStyle CssClass="gridheader1" />
                </asp:GridView>
                <div class="clear_br"></div>
                 <%-- <asp:Button ID="btnverify" runat="server" Text="Verify" Height="25px" OnClick="btnverify_Click" />--%>
                <asp:Button ID="btnnvsave" runat="server" Text="8.नविन गावात बदलेले सर्व्हे क्रमांक साठवा. " OnClick="btnnvsave_Click" Height="25px" />
            </asp:Panel>
            <div class="clear_br"></div>
            <asp:Panel ID="pnloldvillage" runat="server" Visible="false">
                <div class="clear_br"></div>
                <asp:Label ID="lbloldpinchng" runat="server" Text="जुन्या गावातील सर्व्हे क्रमांक बदला. " Font-Bold="True" Font-Size="Medium"></asp:Label>
                <div class="clear_br"></div>
                <asp:GridView ID="grdoldpin" runat="server" AutoGenerateColumns="False">
                    <Columns>
                          <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:Label ID="lblallselecto" runat="server" Text="जुन्या गावात बदलणारे सर्व्हे क्रमांक निवडा" Width="100px"></asp:Label>
                                    <asp:CheckBox ID="chkallselecto" runat="server" Checked="False" OnCheckedChanged="chkallselecto_CheckedChanged" AutoPostBack="true" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkselecto" runat="server" Checked="False" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin">
                            <ItemTemplate>
                                <asp:Label ID="ovoldpin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin1">
                            <ItemTemplate>
                                <asp:Label ID="ovoldpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin2">
                            <ItemTemplate>
                                <asp:Label ID="ovoldpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin3">
                            <ItemTemplate>
                                <asp:Label ID="ovoldpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin4">
                            <ItemTemplate>
                                <asp:Label ID="ovoldpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin5">
                            <ItemTemplate>
                                <asp:Label ID="ovoldpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin6">
                            <ItemTemplate>
                                <asp:Label ID="ovoldpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin7">
                            <ItemTemplate>
                                <asp:Label ID="ovoldpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin8">
                            <ItemTemplate>
                                <asp:Label ID="ovoldpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin">
                            <ItemTemplate>
                                <asp:TextBox ID="ovnewpin" runat="server" Text='<%# Bind("newpin") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin1">
                            <ItemTemplate>
                                <asp:TextBox ID="ovnewpin1" runat="server" Text='<%# Bind("newpin1") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin2">
                            <ItemTemplate>
                                <asp:TextBox ID="ovnewpin2" runat="server" Text='<%# Bind("newpin2") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin3">
                            <ItemTemplate>
                                <asp:TextBox ID="ovnewpin3" runat="server" Text='<%# Bind("newpin3") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin4">
                            <ItemTemplate>
                                <asp:TextBox ID="ovnewpin4" runat="server" Text='<%# Bind("newpin4") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin5">
                            <ItemTemplate>
                                <asp:TextBox ID="ovnewpin5" runat="server" Text='<%# Bind("newpin5") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin6">
                            <ItemTemplate>
                                <asp:TextBox ID="ovnewpin6" runat="server" Text='<%# Bind("newpin6") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin7">
                            <ItemTemplate>
                                <asp:TextBox ID="ovnewpin7" runat="server" Text='<%# Bind("newpin7") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin8">
                            <ItemTemplate>
                                <asp:TextBox ID="ovnewpin8" runat="server" Text='<%# Bind("newpin8") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                     <HeaderStyle CssClass="gridheader1" />
                </asp:GridView>
                <div class="clear_br"></div>
                <asp:Button ID="btnovsave" runat="server" Text="10.जुन्या गावात बदलेले सर्व्हे क्रमांक साठवा." OnClick="btnovsave_Click" />
                <div class="clear_br"></div>
                <asp:Button ID="btnchngcomplete" runat="server" OnClick="btnchngcomplete_Click" Text="सर्व सर्व्हे क्रमांक बदलून झाले आहेत. " Visible="false" />
            </asp:Panel>
        </asp:Panel>
        <br />
        <asp:Label ID="Label5" runat="server" EnableViewState="False" Text="वाडीविभाजन झालेले नवीन गाव :" Visible="false" Font-Bold="true" ForeColor="Red"></asp:Label>
        &nbsp;
             <asp:Label ID="lblNewVillage" runat="server" Visible="false" Font-Bold="true" ForeColor="Red"></asp:Label>
        <br />

         <div class="clear_br"></div>
            <asp:Button ID="btnsavenewvillage" runat="server" Text="निवडलेले गाव साठवा " Visible="false" OnClick="btnsavenewvillage_Click" />
            <div class="clear_br"></div>

        <asp:Panel ID="pnlnewvillageselection" runat="server" ScrollBars="Vertical" Height="300px" Visible="false">
            <div class="clear_br"></div>


            <asp:GridView ID="grdnewvillage" runat="server" AutoGenerateColumns="False" OnRowDeleting="grdnewvillage_RowDeleting">
                <Columns>
                    <asp:CommandField DeleteText="निवडा " HeaderText="वाडीविभाजन झालेले नवीन गाव" ShowDeleteButton="True" ItemStyle-Width="40px" />
                    <asp:TemplateField HeaderText="नांव">
                        <ItemTemplate>
                            <asp:Label ID="lblVillageName" runat="server" Text='<%# Bind("village_name") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="सेन्सस कोड">
                        <ItemTemplate>
                            <asp:Label ID="lblCCode" runat="server" Text='<%# Bind("ccode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                 <HeaderStyle CssClass="gridheader1" />
            </asp:GridView>
           
        </asp:Panel>
        <asp:Panel ID="pnldeal" runat="server" Visible="false">
            <div class="clear_br"></div>
            <asp:Label ID="lbldeal" runat="server" Text="व्यवहाराचा तपशील " Visible="false"></asp:Label>
            <div class="clear_br"></div>
            <asp:TextBox ID="txtDeal" runat="server" Width="616px" Height="151px" TextMode="MultiLine" Visible="false"></asp:TextBox>
            <br />
            <asp:Button ID="btndealsave" runat="server" OnClick="btndealsave_Click" Text="18.साठवा " />
            <div class="clear_br"></div>
        </asp:Panel>
        <asp:Panel ID="pnleditsurvey" runat="server" Visible="false" ScrollBars="Vertical">
            <div class="clear_br"></div>
            <asp:GridView ID="grdshowsurvey" runat="server" AutoGenerateColumns="False" OnRowDeleting="grdshowsurvey_RowDeleting" OnSelectedIndexChanged="grdshowsurvey_SelectedIndexChanged" OnRowDataBound="grdshowsurvey_RowDataBound">
                <Columns>
                    <asp:CommandField DeleteText="नष्ट करा" HeaderText="निवडलेल्या सर्व्हे क्रमांकातून नष्ट करा" ShowDeleteButton="True" ItemStyle-Width="100px">
                        <ItemStyle Width="100px" HorizontalAlign="Center" />
                    </asp:CommandField>
                    <asp:TemplateField HeaderText="सर्व्हे क्रमांक नवीन गावात जाणार आहे का?" ItemStyle-Width="10%">
                        <ItemTemplate>
                            <asp:Label ID="lblmovepin" runat="server" Text='<%# Bind("movepin") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="सर्व्हे क्रमांक बदलायचा आहे का?" ItemStyle-Width="10%">
                        <ItemTemplate>
                            <asp:Label ID="lblupdatepin" runat="server" Text='<%# Bind("updatepin") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="फेरफार क्रमांक " ItemStyle-Width="10%">
                        <ItemTemplate>
                            <asp:Label ID="lblmutno" runat="server" Text='<%# Bind("mut_no") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Pin" Visible="False">
                        <ItemTemplate>
                            <asp:Label ID="lblpin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Pin1" Visible="False">
                        <ItemTemplate>
                            <asp:Label ID="lblpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Pin2" Visible="False">
                        <ItemTemplate>
                            <asp:Label ID="lblpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Pin3" Visible="False">
                        <ItemTemplate>
                            <asp:Label ID="lblpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Pin4" Visible="False">
                        <ItemTemplate>
                            <asp:Label ID="lblpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Pin5" Visible="False">
                        <ItemTemplate>
                            <asp:Label ID="lblpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Pin6" Visible="False">
                        <ItemTemplate>
                            <asp:Label ID="lblpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Pin7" Visible="False">
                        <ItemTemplate>
                            <asp:Label ID="lblpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Pin8" Visible="False">
                        <ItemTemplate>
                            <asp:Label ID="lblpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="जुना सर्व्हे क्रमांक ">
                        <ItemTemplate>
                            <asp:Label ID="lblsurveyno" runat="server" Text='<%# Bind("SurveyNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="नवीन सर्व्हे क्रमांक ">
                        <ItemTemplate>
                            <asp:Label ID="lblnewsurveyno" runat="server" Text='<%# Bind("NewSurveyNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="NewPin">
                        <ItemTemplate>
                            <asp:Label ID="lblnewpin" runat="server" Text='<%# Bind("newpin") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="NewPin1">
                        <ItemTemplate>
                            <asp:Label ID="lblNewPin1" runat="server" Text='<%# Bind("newpin1") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="NewPin2">
                        <ItemTemplate>
                            <asp:Label ID="lblnewpin2" runat="server" Text='<%# Bind("newpin2") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="NewPin3">
                        <ItemTemplate>
                            <asp:Label ID="lblnewpin3" runat="server" Text='<%# Bind("newpin3") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="NewPin4">
                        <ItemTemplate>
                            <asp:Label ID="lblnewpin4" runat="server" Text='<%# Bind("newpin4") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="NewPin5">
                        <ItemTemplate>
                            <asp:Label ID="lblnewpin5" runat="server" Text='<%# Bind("newpin5") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="NewPin6">
                        <ItemTemplate>
                            <asp:Label ID="lblnewpin6" runat="server" Text='<%# Bind("newpin6") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="NewPin7">
                        <ItemTemplate>
                            <asp:Label ID="lblnewpin7" runat="server" Text='<%# Bind("newpin7") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="NewPin8">
                        <ItemTemplate>
                            <asp:Label ID="lblnewpin8" runat="server" Text='<%# Bind("newpin8") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                 <HeaderStyle CssClass="gridheader1" />
            </asp:GridView>
            <div class="clear_br"></div>
        </asp:Panel>
        <asp:Panel ID="paneldealinfo" runat="server" Visible="false" HorizontalAlign="Justify" Style="margin-left=30px">
            <div class="clear_br"></div>
          
            <table  cellspacing="0" frame="box">
                <tr>
                    <td style="width: 76px" ></td>
                    <td ><center>
                        <asp:Label ID="lblwadideal" runat="server" Text="व्यवहारासंबधी माहिती भरा." Font-Bold="true" CssClass="form_lblhead"></asp:Label></center><hr /></td>
                    
                    <td>&nbsp;</td>
                    
                </tr>
                <tr>   <td style="width: 76px" ></td>
                    <td></td>
                    <td>&nbsp;</td>
                </tr>
                <tr align="justify">
                       <td style="width: 76px" ></td>
                    <td>
                        <asp:Label ID="lblno" runat="server" Text="महाराष्ट्र शासन राजपत्र क्रमांक"></asp:Label>
                    
                        <asp:TextBox ID="txtrajno" runat="server" ></asp:TextBox>
                        <asp:Label ID="lbladhisuchnano" runat="server" Text="ची शासकीय अधिसूचना, महसुल व वनविभाग यांचेकडील क्रमांक"></asp:Label>
                   
                   
                        <asp:TextBox ID="txtvanvibhagno" runat="server" ></asp:TextBox>
                        <asp:Label ID="lbldate" runat="server" Text="दिनांक :"></asp:Label>
                    
                        <asp:TextBox ID="dText1" runat="server" CssClass="form_txt_160" onkeydown="return false;" TabIndex="12" ValidationGroup="Check" Width="119px"></asp:TextBox>
                        <asp:ImageButton ID="dImageButton1" runat="server" ImageUrl="~/Image/calender.jpg" TabIndex="4" />
                        <cc1:CalendarExtender ID="dCE2" runat="server" Format="dd/MM/yyyy" PopupButtonID="dImageButton1" TargetControlID="dText1" OnClientDateSelectionChanged="checkDate1">
                        </cc1:CalendarExtender>
                    </td>
                      <td style="width: 76px">&nbsp;</td>
                </tr>
              <tr>
                        <td style="width: 76px"></td>
                        <td></td>
                        <td>&nbsp;</td>
                    </tr>
                    
                    <tr align="justify">
                        <td style="width: 76px"></td>
                        <td>
                            <asp:Label ID="lblanvye" runat="server" Text="अन्वये"></asp:Label>
                            <asp:TextBox ID="txtoldvillage" runat="server" MaxLength="50"></asp:TextBox>
                            <asp:Label ID="lbloldvillage" runat="server" Text="या महसुली गावातुन वाडी विभाजनाने"></asp:Label>
                            <asp:TextBox ID="txtnewvillage" runat="server" MaxLength="50"></asp:TextBox>
                            <asp:Label ID="lblnvillage" runat="server" Text="हे/ही नवीन गाव/गावे निर्माण होऊन त्यांना महसुली गावांचा दर्जा देण्यात आलेला आहे."></asp:Label>
                            <hr />
                        </td>
                        <td>&nbsp;</td>
                    </tr>
                   
                    <tr>
                        <td style="width: 76px"></td>
                        <td></td>
                        <td>&nbsp;</td>
                    </tr>
                    <tr align="justify">
                        <td style="width: 76px"></td>
                        <td>
                            <asp:Label ID="lblofficername" runat="server" Text="उपाधीक्षक  भूमी अभिलेख"></asp:Label>
                            <asp:TextBox ID="lroffice" runat="server" ></asp:TextBox>
                            यांचेकडील क्रमांक
                            <asp:TextBox ID="lrofficeno" runat="server" ></asp:TextBox>
                            दिनांक :
                            <asp:TextBox ID="dText2" runat="server" CssClass="form_txt_160" onkeydown="return false;" TabIndex="12" ValidationGroup="Check" Width="119px"></asp:TextBox>
                            <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/Image/calender.jpg" TabIndex="4" Width="16px" />
                            <cc1:CalendarExtender ID="CalendarExtender2" runat="server" Format="dd/MM/yyyy" PopupButtonID="ImageButton2" TargetControlID="dText2" OnClientDateSelectionChanged="checkDate2">
                            </cc1:CalendarExtender>
                        </td>
                        <td>&nbsp;</td>
                    </tr>
                   
                    <tr>
                        <td style="width: 76px"></td>
                        <td></td>
                        <td>&nbsp;</td>
                    </tr>
                    <tr align="justify">
                        <td style="width: 76px"></td>
                        <td>
                            <asp:Label ID="lbldata" runat="server" Text="अन्वये मुळ महसुली गावासाठी व नव्याने निर्माण झालेल्या महसुली गावासाठी नवीन आकारबंद व गटसुची तयार होवून गाव अमंलासाठी प्राप्त झालेली आहे. त्याप्रमाणे मुळ महसुली गाव व नवीन महसुली गांवासाठी खालीलप्रमाणे गट /सर्व्हे नंबर दुरुस्त करून गांव वहीवाटीस अंमल देण्यात आलेला आहे."></asp:Label>
                        </td>
                        <td>&nbsp;</td>
                    </tr>
                <tr>
                    <td colspan="2" align="center">
                        <hr />
                        <asp:Button ID="btndealinfosave" runat="server" Text="16.साठवा" OnClick="btndealinfosave_Click" />
                    </td>
                </tr>
               
            </table>
            
            <div class="clear_br"></div>
        </asp:Panel>

         <asp:Panel ID="pnlconfirm" runat="server" class="all_pnl" Visible="false">
            <div>
                <div class="clear_br"></div>
                <%--<asp:Panel ID="Panel2" runat="server" BorderWidth="1" Width="25%">
                <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal" AutoPostBack="True" Visible="false" OnSelectedIndexChanged="rdbpinsel_SelectedIndexChanged">
                    <asp:ListItem >सर्व सर्व्हे क्रमांक </asp:ListItem>
                    <asp:ListItem>Serially</asp:ListItem>
                </asp:RadioButtonList>
                    </asp:Panel>--%>
               
         
                <br />
                 <div align="left">
                  <asp:Label ID="Label8" runat="server" Font-Bold="true" Text="1.आपण जुन्या व नवीन गावात सर्व्हे क्रमांक बदलताना Duplicate सर्व्हे क्रमांक भरला नाही याची खात्री केली आहे का ? " ></asp:Label>
                <br />
                
                 <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal" >
                    <asp:ListItem >होय </asp:ListItem>
                   <asp:ListItem>नाही</asp:ListItem>
                </asp:RadioButtonList></div>
                <br />
                 <div align="left">
                  <asp:Label ID="Label9"  runat="server" Font-Bold="true"  Text="2.आपण जुन्या गावात सर्व्हे क्रमांक बदलताना अगोदरपासून उपलब्ध असलेला सर्व्हे क्रमांक, परत भरला नाही याची खात्री केली आहे का ?"  ></asp:Label> <br />
                <asp:RadioButtonList ID="RadioButtonList2" runat="server" RepeatDirection="Horizontal"  >
                    <asp:ListItem >होय </asp:ListItem>
                   <asp:ListItem>नाही</asp:ListItem>
                </asp:RadioButtonList></div>
                <br />
                <div align="left">
                 <asp:Label ID="Label10"  runat="server" Font-Bold="true" Text="3.आपण जुन्या व नवीन गावात बदललेले सर्व नवीन सर्व्हे क्रमांक बरोबर आहेत याची खात्री केली आहे का ? " ></asp:Label> <br />
                <asp:RadioButtonList ID="RadioButtonList3" runat="server" RepeatDirection="Horizontal" >
                    <asp:ListItem >होय</asp:ListItem>
                   <asp:ListItem>नाही</asp:ListItem>
                </asp:RadioButtonList></div>
                <br />
              
             
                <div class="clear_br"></div>
                <asp:Button ID="Button2" runat="server" Text="पडताळणी"  OnClick="Button2_Click" />
               <br />
               
                <asp:HiddenField ID="HiddenField2" runat="server" />
                <asp:HiddenField ID="HiddenField3" runat="server" />
                <br />
            </div>
        </asp:Panel>
        <asp:panel id="pnlwadideal" border="1" runat="server">
             <asp:Button ID="btnReport" runat="server" Text="13.अहवाल" OnClick="btnReport_Click" Enabled="false" />
           <%--  <asp:Button ID="btnReportnew" runat="server" Text="नवीन गावातील सर्व्हे क्रमांकाची यादी" OnClick="btnReportnew_Click" Enabled="false" />--%>
             <asp:Button ID="btncorrect" runat="server" Text="14.पडताळणी"  OnClick="btncorrect_Click" OnClientClick="Confirm();" Enabled="false" />
            <asp:Button ID="btndealinfo" runat="server" Text="15.व्यवहाराचा तपशील संबधी माहिती भरा. " OnClick="btndealinfo_Click"  Enabled="false"/>
            <asp:Button ID="btnwadideal" runat="server" Text="17.व्यवहाराचा तपशील" OnClick="btnwadideal_Click" Enabled="false" ></asp:Button>
            <asp:Button ID="btnmainsave" runat="server" OnClick="btnmainsave_Click" Text="19.काम संपल्याची घोषणा व फेरफार साठवणे " OnClientClick="return final_save();" Enabled="False" Width="283px" />

        </asp:panel>


    </div>
</asp:Content>
