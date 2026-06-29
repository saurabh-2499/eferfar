<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="template__pgSurveyExchange.aspx.cs" Inherits="pgSurveyExchange" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <script type="text/javascript">

       
       function checkDate(sender, args) {
           if (sender._selectedDate > new Date()) {
               alert("योग्य  दिनांक  भरा !");
               document.getElementById("<%=txtDate.ClientID%>").value = '';
             }
         }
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

         function ECT() {
             var txt = "प्रतिबंधीत सर्व्हे / गट क्रमांक";
             var disp_txt;
             var disp_DBA;
             if (document.getElementById("<%=hfRptName.ClientID%>").value != '') {
                disp_txt = txt + "\n " + document.getElementById("<%=hfRptName.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे जमाबंदी आयुक्त कार्यालय यांचे परिपत्रक क्रमांक/रा.भू.अ.आ.का.४/डे.दु.आ./प्र.क्रमांक १७/२०१४ दि. २३/०७/२०१४ अन्वये हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येनार नाही याची नोद घ्यावी !!!\n";

            }
            if (document.getElementById("<%=hfDBATool.ClientID%>").value != '') {
                   disp_DBA = "\n" + document.getElementById("<%=hfDBATool.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे या सर्व्हे क्रमांकवर इ-फ़ेरफ़ार घेण्याआधी योग्य ती दुरुस्ती करावी याची नोंद घ्यावी !!!\n";

                    }
                    alert(disp_txt + disp_DBA);
                }

                function ECT_Other() {
                    alert(document.getElementById("<%=hfOther.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येणार नाही याची नोंद घ्यावी !!!\n");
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
               alert('तुम्ही चुकीची डिजिटल सिग्नेचर वापरात आहात..');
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

            </script>

  
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                <ContentTemplate>
            <div id="printPanel">
                <div class="row">
                    <center>
                        <asp:Button ID="btnprev" runat="server" OnClick="btnprev_Click" Text="मागे जा"
                            TabIndex="4" CssClass="form_lbl" CausesValidation="False" EnableViewState="False" />
                        &nbsp;&nbsp;<asp:Button ID="btnCancel" runat="server" OnClick="btnCancel_Click" Text="रदद करा"
                            TabIndex="6" CssClass="form_lbl" />&nbsp;&nbsp;<asp:Button ID="btnsave" runat="server" OnClick="btnsave_Click" Text="माहिती साठवा" ValidationGroup="check"
                                TabIndex="5" CssClass="form_lbl" Enabled="false"  OnClientClick="return CheckSign();"/>&nbsp;
                <asp:Button ID="btnreport6d" runat="server" OnClick="btnreport6d_Click" Text="फ़ेरफ़ार रजिस्टर उतारा"
                    TabIndex="3" CssClass="form_lbl" />
                    </center>
                </div>

                <div class="row" style="display: none">
                    <div class="column_s_wid10">
                        <asp:Label ID="lblvillage" runat="server" Text="गाव :" CssClass="form_lbl"></asp:Label>
                    </div>
                    <div class="column_18perwomargin">
                        <asp:Label ID="lblvillagename" runat="server" CssClass="form_lbl_B"></asp:Label>
                    </div>
                    <div class="column_womargin">
                        <asp:Label ID="lbltaluka" runat="server" CssClass="form_lbl" Text="तालुका :"></asp:Label>
                    </div>
                    <div class="column_womargin">
                        <asp:Label ID="lbltalukaname" runat="server" CssClass="form_lbl_B"></asp:Label>
                    </div>
                    <div class="column">
                        <asp:Label ID="lbldistrict" runat="server" CssClass="form_lbl" Text="जिल्हा :"></asp:Label>
                    </div>
                    <div class="column_womargin">
                        <asp:Label ID="lbldistrictname" runat="server" CssClass="form_lbl_B"></asp:Label>
                    </div>
                </div>
                <div class="clear_br">
                </div>

                <div class="row">
                    <div class="column_s_wid10">
                        <asp:Label ID="Label3" runat="server" Text="फेरफार क्रमांक :" CssClass="form_lbl"></asp:Label>
                    </div>
                    <div class="column_18perwomargin">
                        <asp:Label ID="lblMutNo" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="Red"></asp:Label>
                    </div>
                    <div class="column_womargin">
                        <asp:Label ID="Label6" runat="server" Text="फेरफार प्रकार :" CssClass="form_lbl"></asp:Label>
                    </div>
                    <div class="inner_column3">
                        <asp:Label ID="lblmutype" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="Red"></asp:Label>
                    </div>
                </div>
                 <div class="clear_br">
                </div>
                    <div class="row"> 
                        <div class="column_womargin">      
    <asp:Label ID="Label7" runat="server" Text="मा. उपविभागिय अधिकारी " ></asp:Label></div>&nbsp;&nbsp;<asp:TextBox ID="txtTahsildar" onkeypress="IsNOTDigit(this,event)" runat="server"></asp:TextBox>&nbsp;&nbsp;<asp:Label ID="Label9" runat="server" Text="यांचेकडील आदेश क्रमांक :" ></asp:Label>
    <asp:TextBox ID="txtAdeshNo" runat="server"></asp:TextBox>&nbsp;&nbsp;<asp:Label ID="Label11" runat="server" Text=" दिनांक :" ></asp:Label>&nbsp;&nbsp;<asp:TextBox ID="txtDate" runat="server" Font-Bold="true" AutoPostBack="true" onkeydown = "return false;" ></asp:TextBox> 
          <img id="img1" src="Image/calender.jpg" alt="Text" />&nbsp;&nbsp;&nbsp;&nbsp;
      <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDate" OnClientDateSelectionChanged="checkDate"
        PopupButtonID="img1" Format="dd/MM/yyyy" ></cc1:CalendarExtender> 
                <%--  <asp:Label ID="Label15" runat="server" Text=" येथे गट नं. / स. नं." Font-Bold="true"></asp:Label>&nbsp;&nbsp;&nbsp;<asp:Label ID="Labelgat" runat="server" Text="" Font-Bold="true"></asp:Label> <br />--%>
      &nbsp;&nbsp;&nbsp;
            </div>
            <hr />
                <div class="clear_br">
                </div>
                <div class="row">
                    <div class="column_womargin">
                        अदलाबदली करण्यासाठी सर्व्हे/गट निवडा
                    </div>

                </div>
                <div class="clear_br">
                </div>
                <hr />
                 <div class="clear_br">
                </div>
                <div class="row">
                    <div class="column_womargin">
                    </div>
                    <div class="column_18perwomargin">
                        पहिला सर्व्हे/गट निवडा
                    </div>
                    <div class="column_womargin">
                        <asp:TextBox ID="txtSurvey1" runat="server"></asp:TextBox>
                    </div>
                    <div class="column_womargin">
                        <asp:Button ID="btnShow1" CssClass="" runat="server" Text="शोधा" OnClick="btnShow1_Click" />
                    </div>
                      <div class="column_40per">
                        <asp:Panel ID="pnl1" runat="server" ScrollBars="Auto" Width="450px" Height="100px">
                            <asp:GridView ID="grdSurvey1" runat="server" AutoGenerateColumns="false" CssClass="grid">
                                <Columns>
                                    <asp:TemplateField HeaderText="निवडा" meta:resourcekey="TemplateFieldResource1">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="CheckBox1" runat="server" onclick="CheckOne(this)"/>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="सर्व्हे नं.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin" runat="server" Text='<%# Bind("pin") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin1" runat="server" Text='<%# Bind("pin1") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin2" runat="server" Text='<%# Bind("pin2") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin3" runat="server" Text='<%# Bind("pin3") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin4" runat="server" Text='<%# Bind("pin4") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin5" runat="server" Text='<%# Bind("pin5") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin6" runat="server" Text='<%# Bind("pin6") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin7" runat="server" Text='<%# Bind("pin7") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin8" runat="server" Text='<%# Bind("pin8") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>

                </div>
                <div class="clear_br">
                </div>
                <hr />
                 <div class="clear_br">
                </div>
                <div class="row">
                    <div class="column_womargin">
                    </div>
                    <div class="column_18perwomargin">
                        दुसरा सर्व्हे/गट निवडा
                    </div>
                    <div class="column_womargin">
                        <asp:TextBox ID="txtSurvey2" runat="server"></asp:TextBox>
                    </div>
                    <div class="column_womargin">
                        <asp:Button ID="btnShow2" CssClass="" runat="server" Text="शोधा" OnClick="btnShow2_Click" />
                    </div>
                    <div class="column_40per">
                        <asp:Panel ID="pnl2" runat="server" ScrollBars="Auto" Width="450px" Height="100px">
                            <asp:GridView ID="grdSurvey2" runat="server" AutoGenerateColumns="false" CssClass="grid">
                                <Columns>
                                    <asp:TemplateField HeaderText="निवडा" meta:resourcekey="TemplateFieldResource1">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="CheckBox1" runat="server" onclick="CheckOne(this)" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="सर्व्हे नं.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin" runat="server" Text='<%# Bind("pin") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin1" runat="server" Text='<%# Bind("pin1") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin2" runat="server" Text='<%# Bind("pin2") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin3" runat="server" Text='<%# Bind("pin3") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin4" runat="server" Text='<%# Bind("pin4") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin5" runat="server" Text='<%# Bind("pin5") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin6" runat="server" Text='<%# Bind("pin6") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin7" runat="server" Text='<%# Bind("pin7") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin8" runat="server" Text='<%# Bind("pin8") %>' CssClass="form_lbl"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>

                 <div class="clear_br">
                </div>
                <hr />
                 <div class="clear_br">
                </div>

                  <asp:Panel ID="pnlShowDeal" runat="server" Visible="false">
                    <div class="row">
                        <div class="column_s_wid10">
                            <asp:Label ID="Label2" runat="server" Text="व्यवहाराचा तपशील" CssClass="form_lbl"></asp:Label>
                            <%--  <asp:Label ID="Label15" runat="server" ForeColor="red" Text="*"></asp:Label>--%>
                        </div>
                        <div class="column_popup">
                             <asp:Label ID="lblDealdetails" runat="server" ></asp:Label>
                            <asp:TextBox ID="txtdeal" runat="server" TextMode="MultiLine" CssClass="form_txt_96" TabIndex="20" onkeydown="return (event.keyCode!=13);"
                                Height="110px" Width="1140px"></asp:TextBox>
                            <br />
                            <br />
                        </div>
                        <div class="column_womargin">
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                </asp:Panel>

                 <div class="clear_br">
                </div>
                <hr />
                 <div class="clear_br">
                </div>
                <div class="row">
                    <center>
                        <asp:Label ID="lblMessage" runat="server" Font-Bold="true" Visible="false" CssClass="form_lbl_red_ss"></asp:Label>
                        <div class="clear_br"></div>

                        <asp:Button ID="btnCancel_btm" runat="server" OnClick="btnCancel_Click" Text="रदद करा"
                            TabIndex="22" CssClass="form_lbl" />&nbsp;
                <asp:Button ID="btn_show" runat="server" OnClick="btn_show_Click" Text="व्यवहाराचा तपशील" TabIndex="21"
                    ValidationGroup="Check" CssClass="form_lbl" Width="250" />&nbsp;
                 
                <asp:Button ID="btnsave_btm" runat="server" OnClick="btnsave_Click" Text="माहिती साठवा "
                    ValidationGroup="Check" TabIndex="23" CssClass="form_lbl" Enabled="false" OnClientClick="return CheckSign();" />&nbsp;
                <asp:Button ID="btnReport6" runat="server" OnClick="btnreport6d_Click" Text="फेरफार रजिस्टर उतारा"
                    TabIndex="24" CssClass="form_lbl" /></center>
                </div>
                <div class="clear_br">
                </div>
            </div>
</ContentTemplate>
            </asp:UpdatePanel>
              
            <asp:Button ID="btnNotUse" runat="server" Text="Button" Style="display: none" />
            <asp:HiddenField ID="hfVillageName" runat="server" />
            <asp:HiddenField ID="hfCcode" runat="server" />
            <asp:HiddenField ID="hfMut_No" runat="server" />
            <asp:HiddenField ID="hdfMutType" runat="server" />
            <asp:HiddenField ID="hfRptName" runat="server" />
            <asp:HiddenField ID="hfOther" runat="server" />
            <asp:HiddenField ID="hfDBATool" runat="server" />
        </ContentTemplate>
    </asp:UpdatePanel>


    <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
        <ProgressTemplate>
            <div id="blur">
                <asp:Panel ID="PanelProgress" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
                    <br />
                    <img alt="" src="Image/process.gif"  width="200px" height="300px" />
                    <br />
                    <br />
                    <br />
                </asp:Panel>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
</asp:Content>

