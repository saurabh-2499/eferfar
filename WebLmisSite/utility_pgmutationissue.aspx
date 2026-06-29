<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="utility_pgmutationissue.aspx.cs" Inherits="utility_pgmutationissue"  Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."  %>

<%@ OutputCache Location="None" VaryByParam="None" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server" onload="setSession();">   
    
    <%--<marquee onmouseover="this.stop()" onmouseout="this.start()" >फ़ेरफ़ार घेण्यासाठी व  एल आर - एस.आर.ओ लिंकेज साठीच्या सुचना Startup Window मध्ये दिल्याप्रमाने पुर्ण करुनच आज्ञावली चा वापर सुरु करा</marquee>--%>

    <script type="text/javascript" language="javascript">
        function Confirm() {
            var confirm_value = document.createElement("INPUT");
            confirm_value.type = "hidden";
            confirm_value.name = "confirm_value";
            if (confirm("अतिरिक्त तहसिलदार कार्यालयाचे नाव व ठिकाणाची नोंदणी करावयाची आहे काय ? ")) {
                confirm_value.value = "Yes";
            } else {
                confirm_value.value = "No";
            }
            document.forms[0].appendChild(confirm_value);
        }
        function confirm_survey() {

            if (document.getElementById("<%= txtsurvey.ClientID %>").value == "") {
                alert(' फेरफार क्रमांक भरा ');
                  return false;
              }

          }

        document.onreadystatechange = function () {
            if (document.readyState == "interactive") {
                document.getElementById('myHiddenDiv').style.display = "none";;
            }
        }
        function showDiv() {
            //document.getElementById('myHiddenDiv').style.display =""; 
            // document.images["myAnimatedImage"].src="Image/Processing1.gif"
            try {
                var certificte = new ActiveXObject("pdfSigner.Class1");

                var c = certificte.CheckInstallation();

                document.getElementById("<%=Version.ClientID %>").value = c;
            }
            catch (ex) {

            }
        }

      <%--  function MultipleUserLogin()
        {
            if (confirm('जर तुम्ही दुसऱ्या मशीनवरून काम करत असाल तर आपल्या या लॉगिन ने पूर्वीचे लॉगिन हे लॉग आउट होईल अन्यथा आपणास पुढे काम करता येणार नाही.\n आपणास तरीही लॉगिन करावयाचे आहे का?'))
            {
                document.getElementById("<%=hfMultipleUsers.ClientID %>").value = "true"; 
            }
            else
            {
                window.location = window.location.protocol + '//' + window.location.hostname + '/eferfar2beta/logout.aspx';
            }
        }--%>
        //  window.onload = function () { alert("It's loaded!") }

        document.onreadystatechange = function () {
            if (document.readyState == "interactive") {
                document.getElementById('myHiddenDiv').style.display = "none";;
            }
        }
             

        function RORWEb() {
            try {

                document.getElementById('myHiddenDiv').style.display = "";
                document.images["myAnimatedImage"].src = "Image/process.gif";
                var certificte = new ActiveXObject("pdfSigner.Class1");
                var c = certificte.certificate_token();
                var pk = '<%= Session["pk"].ToString() %>';
                if (c.split('#')[0] == pk) {
                    if (confirm("सूचना : या प्रोसेसला वेळ लागू शकतो.")) {
                        var flag = '<%= Session["IsSigned"].ToString() %>';
                         if (flag == 'True') {
                             var newwin = window.open('process.aspx', '_blank', 'height=350,width=234,top=200,left=630,status=yes,toolbar=no,menubar=no,location=no,scrollbars=no,resizable=no,titlebar=no');
                             
                             var villagecode = document.getElementById("<%=hf_villagecode.ClientID %>").value;
                                 var sevarth = document.getElementById("<%=hf_sevarth.ClientID %>").value;
                                 var dbnm = document.getElementById("<%=hfDb.ClientID %>").value;
                                 var schema = '<%= Session["SchemaName"].ToString() %>';
                                 var certificte = new ActiveXObject("pdfSigner.Class1");
                                 var count = certificte.BulkDataSign89(villagecode, sevarth, pk, dbnm, schema,'T');
                                 document.getElementById("<%=hfDb.ClientID %>").value = '';
                                 newwin.close();
                                 alert(" सदर गावाचे तलाठ्यांमार्फत होणाऱ्या सर्व्हेचे डेटा सैनिंग पूर्ण झालेले आहे.");                            
                         }

                     }
                 }
                 else {
                     alert('सदर डीजीटल सिग्नेचरची नोंदणी झालेली नाही.');
                 }
                 document.getElementById('myHiddenDiv').style.display = "none";
             }
             catch (ex) {

                 var exmsg = ex.message;

                 if (exmsg == 'Cannot find table 0.') {
                     alert(" सदर गावाचे सैनिंग पूर्ण झालेले आहे.");
                     document.getElementById('myHiddenDiv').style.display = "none";
                     newwin.close();
                 }
                 else {
                     document.getElementById('myHiddenDiv').style.display = "none";
                     alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
                     newwin.close();
                 }


             }

         }
    </script>

    <asp:HiddenField ID="Version" runat="server" />
    <asp:HiddenField ID="hfMultipleUsers" runat="server" />
    <div class="printdiv">
        <%--    <br />
    <asp:Label ID="lblcnt" class="loading" runat="server"></asp:Label>
     %<br />--%>
    </div>
    <a id="MainContent" name="MainContent"></a>


    <%-- <asp:TemplateField HeaderText="डिजिटल साईन झालेले सर्व्हे/गट संख्या">
                        <ItemTemplate >
                            <asp:Label ID="lblsign_Survey" runat="server" Text='<%# Bind("sign_survey") %>'></asp:Label>
                        </ItemTemplate>
                        <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    </asp:TemplateField>--%>

    <div class="loading" align="center">
        <h1>कृपया प्रतीक्षा करा.....</h1>
        <br />
        <%--    <br />
    <asp:Label ID="lblcnt" class="loading" runat="server"></asp:Label>
     %<br />--%>
        <img alt="" src="Image/process.gif" style="width: 212px; height: 220px" />
    </div>


    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel ID="Panel1" runat="server" CssClass="all_pnl95">
                  <div class="column_10per_womargin" style="text-align:left;">
                        <asp:Label ID="Label1" runat="server" CssClass="form_txt" Text="फेरफार क्रमांक"></asp:Label>
                    </div>
                    <div class="column_10per_womargin">
                      
                        <asp:TextBox ID="txtsurvey" runat="server" TabIndex="18" CssClass="form_txt" MaxLength="20" CausesValidation="True" Width="90px"
                            ToolTip="कृपया फेरफार क्रमांक टाका"></asp:TextBox>
                    </div>
                 <div class="column_adjs">
                        <asp:Button ID="btnSearchSurveyNo" Text="शोधा" runat="server" OnClientClick="return confirm_survey();" ValidationGroup="Valid"
                            ToolTip="शोधा" TabIndex="19" CssClass="form_lbl" OnClick="btnSearchSurveyNo_Click" Width="261px" /></div>
                        <br/><br /><br />
                <asp:Button ID="btnBacktoOptions" runat="server" Text="मागे जा" Visible="true" CssClass="form_lbl" OnClick ="btnBacktoOptions_Click" ToolTip="मागील मेनुवर जाण्यासाठी येथे क्लिक करा."/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </center>
                                <br />
            
                
                  &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        
               
                
            <asp:CheckBox ID="chkconfirm" runat="server" Text="जुना ७/१२ बंद करून नवीन पोटहिस्सा तयार करणे या फेरफार द्वारे प्रमाणित सदर फेरफार मंजूर झाला तथापि यातील काही सर्वे क्रमांक हे पूर्णतः ग्राम महसूल अधिकारी यांचे मार्फत भरले गेले नव्हते. यासाठी हा मंजूर फेरफार दुबार उपलब्ध करून उर्वरित सर्वे क्रमांक ग्राम महसूल अधिकारी यांचे मार्फत भरून प्रमाणित करण्यासाठी उपलब्ध करून देण्यात येत आहे. " Visible="false" AutoPostBack="True" OnCheckedChanged="chkconfirm_CheckedChanged" OnUnload="chkconfirm_Unload" Height="72px" Width="1179px" />
                    &nbsp;&nbsp;&nbsp;&nbsp;<div class="column_adjs">
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnconfirm" Text="त्रृटी नष्ट करा" runat="server" Visible="false"
                            ToolTip="Confirm" TabIndex="19" CssClass="form_lbl"  Width="223px" OnClick="btnconfirm_Click" /></div>
                <div class="column_adjs">
                        &nbsp;&nbsp;<asp:Button ID="btncancel" Text="रद्द करा " runat="server" Visible="false"
                            ToolTip="Cancel" TabIndex="19" CssClass="form_lbl"  Width="261px" OnClick="btncancel_Click" /></div>
                 <br />
                 <br /> <br />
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
                 <br />
                   </asp:Panel>

              
         
            &nbsp;<br />
            <asp:Panel ID="pnl2" runat="server" Visible="False" Width="100%">
        

                <asp:HiddenField ID="hftype" runat="server" />
                <asp:HiddenField ID="hfBulkVCode" runat="server" />
                <asp:HiddenField ID="hfSevarth" runat="server" />
                <asp:HiddenField ID="hf_hash" runat="server" />
                <asp:HiddenField ID="hf_hashSign" runat="server" />
                <asp:HiddenField ID="hfKey" runat="server" />
                <asp:HiddenField ID="hf_villagecode" runat="server" />
                <asp:HiddenField ID="hf_sevarth" runat="server" />
                 <asp:HiddenField ID="hfDb" runat="server" />


                <asp:HiddenField ID="hf_host" runat="server" />
                <asp:HiddenField ID="hf_port" runat="server" />
                <asp:HiddenField ID="hfFlag" runat="server" />

                
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
        <ProgressTemplate>

            <div id="blur">

                <asp:Panel ID="PanelProgress" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
                    <br />
                    <img src="Image/process.gif"  width="200px" height="300px" />
                    <br />
                    <br />
                    <br />

                </asp:Panel>
                &nbsp;&nbsp;
            </div>


        </ProgressTemplate>
    </asp:UpdateProgress>





    <span id="myHiddenDiv" style="display: none">

        <div id="blur">
            &nbsp;
        </div>
        <div id="progress1">
            <img id="myAnimatedImage" alt="" src="" />

        </div>
    </span>


    <span id="Span1" style="display: none">
        <div id="Div1">&nbsp;</div>
        <div id="Div2">
            <img id="Img1" alt="" src="" />
            <font color="white">Please wait............</font>
        </div>
    </span>
    


    <asp:Image ID="Image1" runat="server" ImageUrl="~/Image/process.gif" Style="visibility: hidden" />


</asp:Content>
