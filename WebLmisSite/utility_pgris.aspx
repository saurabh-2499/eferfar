<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="utility_pgris.aspx.cs" Inherits="pgOrisa"  Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."  %>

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
            <asp:Panel ID="Panel1" runat="server">
                <asp:Panel ID="printPanel" runat="server">
                    <div class="bs_pnl_s">

                        <asp:GridView ID="dgvVillageSelection" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanging="dgvVillageSelection_SelectedIndexChanging"
                            TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4" OnRowDeleting="dgvVillageSelection_RowDeleting" Visible="False">
                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                            <Columns>
                               <%-- <asp:CommandField DeleteText="डॅशबोर्ड" ShowDeleteButton="True" />--%>
                                <asp:CommandField ShowSelectButton="True" SelectText="निवडा">
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:CommandField>
                                <asp:TemplateField HeaderText="कोड" Visible="False">
                                    <ItemTemplate>
                                        <asp:Label ID="lblVillageCode" runat="server" Text='<%# Bind("village_code") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="नांव">
                                    <ItemTemplate>
                                        <asp:Label ID="lblVillageName" runat="server" Text='<%# Bind("village_name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="सेन्सस कोड">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCCode" runat="server" Text='<%# Bind("ccode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="एकूण सर्व्हे/गट संख्या" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSurvey" runat="server" Text='<%# Bind("survey") %>'></asp:Label>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>

                                <%-- <asp:TemplateField HeaderText="डिजिटल साईन झालेले सर्व्हे/गट संख्या">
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
                       </asp:Panel>
                  </asp:Panel>
                     <asp:Panel ID="Panel2" runat="server">
                    <div class="all_pnl95">
                           <asp:RadioButton ID="rbmutation" runat="server" Checked="True" Text="Mutation Wise" OnCheckedChanged="rbmutation_CheckedChanged" AutoPostBack="True" />
                           &nbsp;&nbsp;
                         <asp:RadioButton ID="rbsurvey" runat="server" Text="Survey wise" OnCheckedChanged="rbsurvey_CheckedChanged" AutoPostBack="True" />
                           &nbsp;&nbsp;
                         <asp:RadioButton ID="rbvillage" runat="server" OnCheckedChanged="rbvillage_CheckedChanged" Text="Village wise" AutoPostBack="True" />
                         &nbsp;&nbsp;
                        <asp:RadioButton ID="rdboldnew712revert" runat="server" OnCheckedChanged="rdboldnew712revert_CheckedChanged" Text ="बंद ७/१२ दुरुस्ती" AutoPostBack ="true" />
                         &nbsp;&nbsp;
                        <asp:RadioButton ID="rbCloseROR" runat="server" OnCheckedChanged="rbCloseROR_CheckedChanged" Text="७/१२ बंद करणे" AutoPostBack="True" />
                           &nbsp;&nbsp;
                        <asp:RadioButton ID="rbNewROR" runat="server" OnCheckedChanged="rbNewROR_CheckedChanged" Text="नवीन ७/१२ तयार करणे" AutoPostBack="True" />
                           &nbsp;&nbsp;
                          <asp:RadioButton ID="rb6c" runat="server" OnCheckedChanged="rb6c_CheckedChanged" Text="डुप्लिकेट वारस नोंदवही दुरुस्ती" AutoPostBack="True" />
                           &nbsp;&nbsp;
                          <asp:RadioButton ID="rb6cdeclcancel" runat="server" OnCheckedChanged="rb6cdeclcancel_CheckedChanged" Text="वारस नोंदवही काम संपल्याची घोषणा  रद्द करणे" AutoPostBack="True" />
                           &nbsp;&nbsp;&nbsp;
                           <br />
                         <asp:RadioButton ID="rbOrder118IXCancel" runat="server" OnCheckedChanged="rbOrder118IXCancel_CheckedChanged" Text="आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफारची नोटिस रद्द करणे" AutoPostBack="True" />
                           &nbsp;&nbsp;
                        <asp:RadioButton ID="rdboldnew712" runat="server" OnCheckedChanged ="rdboldnew712_CheckedChanged" Text="आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफारची स्थिती अद्यावत करणे" AutoPostBack ="true"  />
                         &nbsp;&nbsp;
                        <asp:RadioButton ID="kdmcross" runat="server" OnCheckedChanged ="kdmcross_CheckedChanged" Text="CDKDCM" AutoPostBack ="true"  />
                         &nbsp;&nbsp;
                        <asp:RadioButton ID="rdbtahpermission" runat="server" OnCheckedChanged="rdbtahpermission_CheckedChanged" Text="भूधारणा सरकार असलेल्या सर्व्हे क्रमांकावर फेरफार घेण्यासाठी परवानगी घेणे दुरुस्ती " AutoPostBack ="true"  />
                        <br />
                        &nbsp;&nbsp;
                        <asp:RadioButton ID="testButton1" runat="server" OnCheckedChanged="testpermission_CheckedChanged" Text="git hub testing purposed" AutoPostBack ="true"  />
                         &nbsp;&nbsp;
                        <asp:RadioButton ID="rutuButton1" runat="server" OnCheckedChanged="rutupermission_CheckedChanged" Text="rutuja git hub testing purposed" AutoPostBack ="true"  />
                        <br />

                        <%--<asp:RadioButton ID="rdb32G" runat="server" OnCheckedChanged ="rdb32G_CheckedChanged" Text ="आदेशाने भूधारणा बदलणे, अनुषंगिक भोगवटा आणि इतर अधिकारात दुरुस्ती करणे" AutoPostBack ="true" />
                         <br />--%>

                        <asp:GridView ID="dgvissuemaster" runat="server" AutoGenerateColumns="False" 
                            TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4" OnSelectedIndexChanging="dgvissuemaster_SelectedIndexChanging" >
                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                            <Columns>
                              <%--<asp:CommandField DeleteText="डॅशबोर्ड" ShowDeleteButton="True" />--%>
                                <asp:CommandField ShowSelectButton="True" SelectText="निवडा">
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:CommandField>
                                <asp:TemplateField HeaderText="कोड" Visible="False">
                                    <ItemTemplate>
                                        <asp:Label ID="lblissueno" runat="server" Text='<%# Bind("issue_no") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="नांव">
                                    <ItemTemplate>
                                        <asp:Label ID="lblissuedetails" runat="server" Text='<%# Bind("issue_details") %>'></asp:Label>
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
                           <br />
                        <asp:GridView ID="gvms" runat="server" AutoGenerateColumns="False" 
                            TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4" OnSelectedIndexChanging="gvms_SelectedIndexChanging"  >
                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                            <Columns>
                              <%--  <asp:CommandField DeleteText="डॅशबोर्ड" ShowDeleteButton="True" />--%>
                                <asp:CommandField ShowSelectButton="True" SelectText="निवडा">
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:CommandField>
                                <asp:TemplateField HeaderText="ccode" Visible="False">
                                    <ItemTemplate>
                                        <asp:Label ID="lblccode" runat="server" Text='<%# Bind("ccode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="फेरफार क्रमांक">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmut_no" runat="server" Text='<%# Bind("mut_no") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                  <asp:TemplateField HeaderText="फेरफार प्रकार">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmut_name" runat="server" Text='<%# Bind("mut_name") %>'></asp:Label>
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

</asp:Panel>

                    <div class="clear_br">
                        <br />
                    </div>
                    <div class="clear_br">

                        <asp:HyperLink ID="HyperLink1" runat="server" Font-Bold="True" Font-Size="Medium" NavigateUrl="~/Downloads/Standard Operations Procedure.docx" Visible="False">फेरफार माहिती भरणे व प्रमाणित करणे यांचे SOP</asp:HyperLink>

                    </div>



              
         
            <br />
            <asp:Panel ID="pnl2" runat="server" Visible="False" Width="100%">
         <%--       &nbsp;<asp:Button ID="btn_mut_no" runat="server" Text="चालू फेरफार क्रमांक अद्यावत करणे"  CssClass="form_lbl" Font-Names="Sakal Marathi" OnClick="btn_mut_no_Click" Width="276px" Enabled="False" />&nbsp;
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
                <marquee direction="left" scrollamount="5" loop="true" width="100%" bgcolor="aqua"
                    onmouseover="this.stop();" onmouseout="this.start();">
<asp:Label id="lblmsg" runat="server" Text="सर्व वापरकर्त्यांना कळविण्यात येते की सोमवार पासून शुक्रवार पर्यंत सकाळी ८ वाजल्या पासून संध्याकाळी ६ वाजेपर्यंत शिल्लक डेटा पोस्टिंग करता येणार नाही." ForeColor="purple"   Font-Bold="True" ></asp:Label>

</marquee>--%>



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
