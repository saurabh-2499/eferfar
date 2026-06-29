<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="utility_pgWhatsNew.aspx.cs" Inherits="pgOrisa"  Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."  %>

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

    </div>
    <a id="MainContent" name="MainContent"></a>


    <div class="loading" align="center">
        <h1>कृपया प्रतीक्षा करा.....</h1>
        <br />
  
        <img alt="" src="Image/process.gif" style="width: 212px; height: 220px" />
    </div>


    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel ID="Panel1" runat="server">
                <asp:Panel ID="printPanel" runat="server">
                    <div class="bs_pnl_s">
                        <center>
                        <%--<asp:LinkButton ID="lbkbtnwhatsnew" runat="server"  OnClick="lbkbtnwhatsnew_Click" Font-Size="Larger" Font-Bold="true">नवीन काय ? (What's New)</asp:LinkButton>--%>
                            <asp:Label ID="lblwhatsnew" runat="server" Font-Size="XX-Large" Font-Bold="true" Text="नवीन काय ? "></asp:Label>
                            </center>
                    </div>
                       </asp:Panel>

                <asp:Panel ID="Panel3" runat="server">
                    <div class="bs_pnl_s">
                        <center>
                        <table>
                            <tr>
                                <td>
                                    <asp:Label ID="lblfromdate" runat="server" CssClass="form_lbl" Font-Size="Small" Text="दिनांक पासून " Font-Names="Sakal Marathi"></asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlfromdate" runat="server" CssClass="DropDownFont" BackColor="White" Font-Bold="True" Font-Names="Sakal Marathi" Font-Size="Medium" RepeatDirection="Horizontal" AutoPostBack="true" RepeatLayout="Flow" Height="40px" Width="110px"></asp:DropDownList>
                                </td>
                <br />
                                 <td>
                                    <asp:Label ID="lbltodate" runat="server" CssClass="form_lbl" Font-Size="Small" Text="दिनांक पर्यंत" Font-Names="Sakal Marathi"></asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddltodate" runat="server" CssClass="DropDownFont" BackColor="White" Font-Bold="True" Font-Names="Sakal Marathi" Font-Size="Medium" RepeatDirection="Horizontal" AutoPostBack="true" RepeatLayout="Flow" Height="40px" Width="110px"></asp:DropDownList>
                                </td>
                                <td>
                                     <asp:Button ID="btnViewReport" runat="server" Text="माहिती पहा" OnClick="btnViewReport_Click"/>
                                </td>
                            </tr>
                        </table>
                            </center>
                    </div>
                       </asp:Panel>


                  </asp:Panel>
                     <asp:Panel ID="Panel2" runat="server" Width="98%">
                    <div class="bs_pnl_s">  
                          <br />
                        <asp:GridView ID="dgwhatsnewmaster" runat="server"  AutoGenerateColumns="False" 
                            TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4" Width="100%" >
                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                            <Columns>
                                <asp:TemplateField HeaderText="वितरण दिनांक" ItemStyle-Width="20%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblrelease_date" runat="server" Text='<%# Bind("release_date") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="नवीन सोईची माहिती" ItemStyle-Width="60%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmodule_name" runat="server" Text='<%# Bind("release_point") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="शेरा" ItemStyle-Width="20%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblremarks" runat="server" Text='<%# Bind("remarks") %>'></asp:Label>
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
