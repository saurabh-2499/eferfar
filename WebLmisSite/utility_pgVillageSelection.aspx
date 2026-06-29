<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="utility_pgVillageSelection.aspx.cs" Inherits="pgVillageSelection"  Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."  %>

<%@ OutputCache Location="None" VaryByParam="None" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server" onload="setSession();">   
    
    <%--<marquee onmouseover="this.stop()" onmouseout="this.start()" >फ़ेरफ़ार घेण्यासाठी व  एल आर - एस.आर.ओ लिंकेज साठीच्या सुचना Startup Window मध्ये दिल्याप्रमाने पुर्ण करुनच आज्ञावली चा वापर सुरु करा</marquee>--%>

    <script type="text/javascript" language="javascript">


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
                             var newwin = window.open('utility_process.aspx', '_blank', 'height=350,width=234,top=200,left=630,status=yes,toolbar=no,menubar=no,location=no,scrollbars=no,resizable=no,titlebar=no');
                             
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
            <asp:Panel ID="Panel1" runat="server">
                <%-- <marquee direction="left" scrollamount="5" loop="true" width="100%" bgcolor="yellow"
                    onmouseover="this.stop();" onmouseout="this.start();">
<asp:Label id="lblMarque"  runat="server" Text="सर्व वापरकर्त्यांना कळविण्यात येते कि  वारस, बोजा चढविणे, इकरार, मयताचे नाव कमी करणे, ए.क्यु.मॅ. नोंद कमी करणे, अ.पा.क शेरा कमी करणे व  विश्वताचे नाव बदलणे या फेरफार प्रकारांची नोंद ई-फेरफार आज्ञावलीतून बंद केली आहे, सदर फेरफारांची नोंद ई-हक्क प्रणाली वापरून करावी. " ForeColor="purple"   Font-Bold="True" ></asp:Label>
                    

</marquee>--%>
                <asp:Panel ID="printPanel" runat="server">
                    <a target="_blank"  href="https://pdeigr.maharashtra.gov.in/frmLogin.aspx"> ई-हक्क प्रणाली वापरण्यासाठी येथे क्लिक करा.</a>
                    <div class="bs_pnl_s">
                        <asp:GridView ID="dgvVillageSelection" runat="server" AutoGenerateColumns="False" 
                            TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4" OnRowDeleting="dgvVillageSelection_RowDeleting"
                             OnRowCommand="dgvVillageSelection_RowCommand" >
                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                            <Columns>
                                
                               <%-- <asp:CommandField ShowSelectButton="True"  HeaderText="गाव निवडा" SelectText='निवडा'>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                                </asp:CommandField>--%>

                                <%-- <asp:TemplateField HeaderText="गावाचे नाव">
                                    <ItemTemplate>
                                        <asp:Label ID="lblVillageName" runat="server" Text='<%# Bind("village_name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>--%>

                                <asp:TemplateField HeaderText="गावाचे नाव" >
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                                            <ItemTemplate>
                                                <asp:ImageButton ID="btnVillage" runat="server" CssClass="ButtonAsLink" AlternateText='<%# Bind("village_name") %>'
                                                    
                                                      CommandName="VILLAGE"
                                                    CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"  />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                <asp:CommandField HeaderText="ई-फेरफार डॅशबोर्ड" DeleteText="डॅशबोर्ड" ShowDeleteButton="True" >
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                                </asp:CommandField>
                              <%--  <asp:CommandField EditText="" SelectText='<%# Eval("document_pendancy") %>' ShowEditButton="True" />--%>

                                 <asp:TemplateField HeaderText="प्रलंबित नोंदणीकृत दस्त" >
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                                            <ItemTemplate>
                                                <asp:ImageButton ID="btnReg" runat="server" CssClass="ButtonAsLink" AlternateText='<%# Bind("document_pendancy") %>'
                                                    
                                                      CommandName="REG"
                                                    CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"  />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                <%--  <asp:TemplateField HeaderText="प्रलंबित ई-हक्क(pde) अर्ज" >
                                      <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                                            <ItemTemplate >
                                                <asp:ImageButton ID="btnPDE" runat="server"  CssClass="ButtonAsLink"  AlternateText='<%# Bind("pendancy") %>'  CommandName="PDE"
                                                    CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"  />
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                          
                               
                                <asp:TemplateField HeaderText="सेन्सस कोड" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCCode" runat="server" Text='<%# Bind("ccode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                               <%-- <asp:TemplateField HeaderText="एकूण सर्व्हे/गट संख्या">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSurvey" runat="server" Text='<%# Bind("survey") %>'></asp:Label>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="डिजिटल साईन झालेले सर्व्हे/गट संख्या">
                        <ItemTemplate >
                            <asp:Label ID="lblsign_Survey" runat="server" Text='<%# Bind("sign_survey") %>'></asp:Label>
                        </ItemTemplate>
                        <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    </asp:TemplateField>--%>
                            </Columns>
                            <FooterStyle CssClass="gridfooter" />
                            <PagerStyle CssClass="gridpager" />
                            <SelectedRowStyle CssClass="gridselectdrow" />
                            <HeaderStyle CssClass="gridheader" />
                            <RowStyle CssClass="gridrow" />
                            <AlternatingRowStyle BackColor="#B8D1F3" />
                        </asp:GridView>
                    </div>
                    <div class="clear_br">
                        <br />
                    </div>
                    <div class="clear_br">

                        <asp:HyperLink ID="HyperLink1" runat="server" Font-Bold="True" Font-Size="Medium" NavigateUrl="~/Downloads/Standard Operations Procedure.docx">फेरफार माहिती भरणे व प्रमाणित करणे यांचे SOP</asp:HyperLink>

                    </div>

                    <%-- <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Button" />--%>

                </asp:Panel>
            </asp:Panel>
            <br />
            <asp:Panel ID="pnl2" runat="server" Visible="False" Width="100%">
                &nbsp;<asp:Button ID="btn_mut_no" runat="server" Text="चालू फेरफार क्रमांक अद्यावत करणे"  CssClass="form_lbl" Font-Names="Sakal Marathi" OnClick="btn_mut_no_Click" Width="276px" Enabled="False" />&nbsp;
            <asp:Button ID="btnVillageProc" runat="server" Text="डाटा प्रक्रिया" CssClass="form_lbl" OnClick="btnVillageProc_Click"  Font-Names="Sakal Marathi" Visible="False" />
                &nbsp;<asp:Button ID="Button2" runat="server"  OnClick="Button2_Click" Text="शिल्लक सर्व्हे साईन पूर्वतयारी" OnClientClick="showDiv();"
                    Width="251px" CssClass="form_lbl" Enabled="False" />&nbsp;&nbsp;<asp:Button ID="btnBulkSign" runat="server" CssClass="form_lbl"  Text="शिल्लक सर्व्हे डाटा साइन"
                        Width="213px" Font-Names="Sakal Marathi" OnClientClick="RORWEb();" Visible="false"  OnClick="btnBulkSign_Click" Enabled="False" />&nbsp;<asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="फेरफार" CssClass="form_lbl" Font-Names="Sakal Marathi"  Width="135px" Enabled="False" />&nbsp;
        <asp:Button ID="btnToken" runat="server" OnClick="btnToken_Click" Text="Token Registration" CssClass="form_lbl" Enabled="False" Visible="False"  />&nbsp;&nbsp;<asp:Button ID="btnDataPosting" Font-Names="Sakal Marathi" CssClass="form_lbl" runat="server" OnClick="btnDataPosting_Click" Text="डेटा पोस्टिंग" Width="171px" />
                <br />
                <br />
                <asp:Label ID="signStatus" runat="server" Font-Bold="True" ForeColor="#FF0066" Font-Size="Medium"></asp:Label>

                
                <br />
                <asp:Label ID="postingStatus" runat="server" Font-Bold="True" ForeColor="#FF0066" Font-Size="Medium"></asp:Label>

               

                <br />
                <asp:Label ID="lbl_error" Visible="false" runat="server" Text=""></asp:Label>
               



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
