<%@ Page EnableEventValidation="false" Language="C#" MasterPageFile="~/circlemaster.master"
    AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true" CodeFile="dashboard_pgEntryverify_wadi.aspx.cs"
    Inherits="pgEntryverify_wadi" Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."
    Culture="auto" meta:resourcekey="PageResource1" UICulture="auto" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=10.2.3600.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ OutputCache Location="None" VaryByParam="None" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
       <%-- function MultipleUserLogin() {
            if (confirm('जर तुम्ही दुसऱ्या मशीनवरून काम करत असाल तर आपल्या या लॉगिन ने पूर्वीचे लॉगिन हे लॉग आउट होईल अन्यथा आपणास पुढे काम करता येणार नाही.\n आपणास तरीही लॉगिन करावयाचे आहे का?')) {
                document.getElementById("<%=hfMultipleUsers.ClientID %>").value = "true";
                 }
                 else {
                     window.location = window.location.protocol + '//' + window.location.hostname + '/eferfar2beta/logout.aspx';
                 }
             }--%>

             function Activex(c) {
                 try {

                     var flag = '<%= Session["IsSigned"].ToString() %>';

                        if (flag == 'True') {
                            var pk = '<%= Session["pk"].ToString() %>';
                            var newwin = window.open('utility_process.aspx', '_blank', 'height=350,width=234,top=200,left=630,status=yes,toolbar=no,menubar=no,location=no,scrollbars=no,resizable=no,titlebar=no');
                            var villagecode = document.getElementById("<%=hf_villagecode.ClientID %>").value;
                            var sevarth = document.getElementById("<%=hf_sevarth.ClientID %>").value;
                            var dbnm = document.getElementById("<%=hf_dbnm.ClientID %>").value;
                            var schema = document.getElementById("<%=hf_schmanm.ClientID %>").value;                                                  
                            var certificte = new ActiveXObject("pdfSigner.Class1");                           
                            var count = certificte.BulkDataSign89(villagecode, sevarth, pk, dbnm, schema.concat("#", sevarth));                            
                            document.getElementById("<%=hf_dbnm.ClientID %>").value = '';
                            newwin.close();
                            if (c == undefined) {
                                window.open("repo_pg712.aspx");
                                window.open("repo_Report_6D.aspx");
                            }
                        }
                    }
                    catch (e) {
                        newwin.close();
                        alert("An exception occurred !! Error name: " + e.name + ". Error message: " + e.message);
                    }
                }


                function check_version() {
                    try {
                        var certificte = new ActiveXObject("pdfSigner.Class1");
                        var c = certificte.CheckInstallation();
                    }
                    catch (ex) {
                        alert('Please, install new ActiveX controll');
                    }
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

            // Disable button that caused a postback
            //$get(args._postBackElement.id).disabled = true;
        }

        // Called when async postback ends
        function prm_EndRequest(sender, args) {
            // get the divImage and hide it again
            var panelProg = $get('divImage');
            panelProg.style.display = 'none';

            // Enable button that caused a postback
            // $get(sender._postBackSettings.sourceElement.id).disabled = false;
        }


     

    </script><asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

           
            <script type="text/javascript">
                function CheckOne(obj) {

                    try {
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
                    catch (e) {
                        newwin.close();
                        alert("An exception occurred !! Error name: " + e.name + ". Error message: " + e.message);

                    }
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
            </script>


             
            <asp:Panel ID="pnl2" runat="server" Visible="false"> 
                <asp:MultiView ID="MultiView1" runat="server">
                    <asp:View ID="View2" runat="server">
                        <div>
                            <center>
                                 <div style="float:left;">
                                </div>
                                <div style="float:left;height: 60px;margin-left:10%;margin-top:-2%;">
                                </div>
                                <div style="float:left;margin-top:-2%;">
                                </div>

                                <br />
                                <table>
                                    <tr>

                                        <td style="width: 54px; height: 1px;" valign="top">
                                            &nbsp;</td>
                                        <td style="width: 54px; height: 1px;" valign="top">
                                            &nbsp;</td>

                                        <td style="width: 54px; height: 1px;" valign="top">
                                            &nbsp;</td>
                                        <%-- <td style="width: 54px; height: 1px;" valign="top">
                                        <asp:Button ID="btnNotoceNotGenerated" runat="server" BackColor="lightskyblue" BorderColor="Black" ForeColor="Black" Text="नोटीस तयार न केलेले" OnClick="btnNotoceNotGenerated_Click"    />
                                        
                                    </td> --%>

                                        <td style="width: 54px; height: 1px;" valign="top">
                                            &nbsp;</td>

                                        <td style="width: 54px; height: 1px;" valign="top">
                                            &nbsp;</td>

                                        <td style="width: 54px; height: 1px;" valign="top">
                                            &nbsp;</td>

                                        <td style="width: 54px; height: 1px;" valign="top">
                                            &nbsp;</td>


                                    </tr>

                                </table>
                            </center>
                        </div>
                        <asp:Panel ID="Panel10" runat="server">


                              <asp:Button ID="btnback" runat="server" Text="मागे जा" OnClick="btnback_Click" 
                                    CssClass="form_lbl"  />

                            <br />

                            <center>
                                PageSize:
                            <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="PageSize_Changed">
                                <asp:ListItem Text="10" Value="10" />
                                <asp:ListItem Text="25" Value="25" />
                                <asp:ListItem Text="50" Value="50" />
                            </asp:DropDownList>
                                <asp:Label ID="lblVillage" runat="server" Text="गाव निवडा :" Font-Bold="true" CssClass="form_lbl"></asp:Label>
                                <asp:DropDownList ID="ddlVillage" Height="25px" runat="server" OnSelectedIndexChanged="ddltaluka_SelectedIndexChanged" CssClass="form_lbl" AutoPostBack="true">
                                </asp:DropDownList>
                                <asp:Button ID="btn_checklist" runat="server" CssClass="form_lbl" OnClick="btn_checklist_Click" Text="पडताळणी सुची" />

                           <%--      <asp:Button ID="btnamr" runat="server" CssClass="form_lbl" Text="वाडीविभाजन फेरफार दुरुस्ती" />--%>


                                  <asp:Button ID="btnremaininghsurevy" runat="server" CssClass="form_lbl" Visible="false" Text="वाडीविभाजन फेरफार दुरुस्ती" OnClick="btnremaininghsurevy_Click" />
                                <asp:Button ID="btn_certify" runat="server" Text="फेरफार प्रमाणीत करणे" Enabled="false" OnClick="btn_certify_Click"  
                                    CssClass="form_lbl" />
                                 
                           <%--      OnClientClick="return CheckSign();"--%>

                                 <asp:Button ID="btnstep1" runat="server" Text="खाते नं. क्रमवारी" Enabled="false" ToolTip="Khata Number Arrangment in New Village"
                                    CssClass="form_lbl" OnClick="btnstep1_Click" />

                                 <asp:Button ID="btnstep2" runat="server" Text="Step2"  Enabled="false" ToolTip="Khata Number Arrangment in New Village Step1" Visible="false"
                                    CssClass="form_lbl" OnClick="btnstep2_Click" />

                                 <asp:Button ID="btnstep3" runat="server" Text="नवीन गावात सर्व्हे नं.पाठवणे" Enabled="false"  ToolTip="Survey Numbers Transfer in New Village"
                                    CssClass="form_lbl" OnClick="btnstep3_Click" />

                                 <asp:Button ID="btnstep4" runat="server" Text="जुन्या गावात सर्व्हे नं.बदलणे"  Enabled="false" ToolTip="Survey Numbers Change in Old Village"
                                    CssClass="form_lbl" OnClick="btnstep4_Click" />

                              <%--  new code 24-12-2025--%>
                                 <%--<asp:Button ID="btnfarmidchanges" runat="server" Text="फार्म आयडी अद्यावत करणे" Visible="false" ToolTip="btnfarmidchanges" OnClick="btnfarmidchanges_Click"
                                    CssClass="form_lbl" />--%>


                                 <asp:Button ID="btnstep5" runat="server" Text="Step5"  Enabled="false" Visible="false"
                                    CssClass="form_lbl" OnClick="btnstep5_Click" />

                                 <asp:Button ID="btnstep6" runat="server" Text="Step6" Enabled="false"  Visible="false"
                                    CssClass="form_lbl" OnClick="btnstep6_Click" />

                                  <asp:Button ID="btnstep7" runat="server" Text="Step7" Enabled="false" Visible="false"
                                    CssClass="form_lbl" OnClick="btnstep7_Click"  />

                                   <asp:Button ID="btnstep8" runat="server" Text="Step8" Enabled="false" Visible="false" 
                                    CssClass="form_lbl" OnClick="btnstep8_Click"  />


                                


                                <asp:Button ID="btn_mutation_cancel" runat="server" Text="फेरफार नामंजुर करणे" Enabled="false"   OnClick="btn_mutation_cancel_Click" OnClientClick="return CheckSign();"
                                    CssClass="form_lbl" />
                            </center>
                            <center>
                                <asp:Label ID="lblstr" runat="server"></asp:Label>
                            </center>
                            <br />
                            <asp:Panel ID="Panel3" runat="server">
                                <asp:GridView ID="gdvCertify" runat="server" AutoGenerateColumns="False" CellPadding="4" BorderWidth="1px" TabIndex="3" CssClass="grid" meta:resourcekey="gdvCertifyResource1" >
                                    <Columns>
                                        <asp:TemplateField HeaderText="निवडा" meta:resourcekey="TemplateFieldResource1">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged"
                                                    onclick="CheckOne(this)" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="checklist" meta:resourcekey="TemplateFieldResource1"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="btnchecklist" runat="server" Text="check" CommandName="select" meta:resourcekey="btnchecklistResource1" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="पूर्वावलोकन" Visible="false" meta:resourcekey="TemplateFieldResource51">
                                            <ItemTemplate>
                                                <asp:Button ID="Preview" runat="server" Text="पूर्वावलोकन" Enabled="false" CommandName="Preview"
                                                    CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="पूर्वावलोकन शेरा" Visible="false" meta:resourcekey="TemplateFieldResource51">
                                            <ItemTemplate>
                                                <asp:Button ID="Preview_certification" runat="server" Text="पूर्वावलोकन शेरा" Enabled="false" CommandName="Preview_certification"
                                                    CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="७/१२ प्रमाणीत करणे" meta:resourcekey="TemplateFieldResource3"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="button1" runat="server" CommandName="select" Text="प्रमाणीत करणे"
                                                    CssClass="form_lbl" meta:resourcekey="button1Resource1"></asp:Button>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Preview" meta:resourcekey="TemplateFieldResource4"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="btnprv" runat="server" CommandName="select" Text="पूर्वावलोकन" CssClass="form_lbl"
                                                    meta:resourcekey="btnprvResource1"></asp:Button>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फ़ेरफ़ार रद्द करणे" meta:resourcekey="TemplateFieldResource5"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="btnMutCancel" runat="server" CommandName="select" Text="रद्द करा"
                                                    CssClass="form_lbl" meta:resourcekey="btnMutCancelResource1"></asp:Button>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="तलाठि शेरा" meta:resourcekey="TemplateFieldResource6"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="btnDeal" runat="server" CommandName="select" Text="शेरा" CssClass="form_lbl"
                                                    meta:resourcekey="btnDealResource1"></asp:Button>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:CommandField ButtonType="Button" EditText="Change" HeaderText="SellerNameChange"
                                            ShowEditButton="True" Visible="False" meta:resourcekey="CommandFieldResource1" />
                                        <asp:TemplateField HeaderText="७/१२ पहा" meta:resourcekey="TemplateFieldResource7"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="button2" runat="server" CommandName="select" Text="७/१२" CssClass="form_lbl"
                                                    meta:resourcekey="button2Resource1"></asp:Button>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फ़ेरफ़ार माहिती" meta:resourcekey="TemplateFieldResource8"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="btnMuationshow" runat="server" CommandName="select" Text="फ़ेरफ़ार"
                                                    CssClass="form_lbl" meta:resourcekey="btnMuationshowResource1"></asp:Button>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फ़ेरफ़ार रजिस्ट्रर(6)" meta:resourcekey="TemplateFieldResource9"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="btn6dshow" runat="server" CommandName="select" Text="6" CssClass="form_lbl"
                                                    meta:resourcekey="btn6dshowResource1"></asp:Button>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sro बजावलेली नोटिस" meta:resourcekey="TemplateFieldResource10"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="buttonnotices" runat="server" CommandName="select" Text="नोटिस ९"
                                                    CssClass="form_lbl" meta:resourcekey="buttonnoticesResource1"></asp:Button>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="तलाठि बजावलेली नोटिस" meta:resourcekey="TemplateFieldResource11"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="butttalthinotices" runat="server" CommandName="select" Text="त.नोटिस ९"
                                                    CssClass="form_lbl" meta:resourcekey="butttalthinoticesResource1"></asp:Button>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource12">
                                            <ItemTemplate>
                                                <asp:Label ID="lblccode" runat="server" Text='<%# Eval("ccode") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="गाव" meta:resourcekey="TemplateFieldResource13">
                                            <ItemTemplate>
                                                <asp:Label ID="lblvillage" runat="server" Text='<%# Eval("village_name") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblvillageResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फेरफार क्रमांक" meta:resourcekey="TemplateFieldResource14">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn0" runat="server" Text='<%# Eval("mut_no") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फेरफाराचा प्रकार" meta:resourcekey="TemplateFieldResource15">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmut_name" runat="server" Text='<%# Eval("mut_name") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblmut_nameResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="mut_date" HeaderText="फ़ेरफ़ार दिनांक" ControlStyle-CssClass="form_lbl" />
                                        <asp:TemplateField HeaderText="फ़ेरफ़ाराचे type" Visible="False" meta:resourcekey="TemplateFieldResource16">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmut_type" runat="server" Text='<%# Eval("mut_type") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblmut_typeResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="सर्वे क्रमांक" meta:resourcekey="TemplateFieldResource17">
                                            <ItemTemplate>
                                                <asp:Label ID="lblpins" runat="server" Text='<%# Eval("pincase") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblpinsResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="सर्वे क्रमांक" Visible="False" meta:resourcekey="TemplateFieldResource18">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn" runat="server" Text='<%# Eval("pin") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumnResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="false" HeaderText="फेरफार योग्यरीत्या प्रमाणित झाला">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox2" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox2_CheckedChanged" />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="false" HeaderText="फेरफार योग्यरीत्या प्रमाणित झाला नाही">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox3" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox3_CheckedChanged" />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource19">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn1" runat="server" Text='<%# Eval("pin1") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn1Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource20">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn2" runat="server" Text='<%# Eval("pin2") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn2Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource21">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn3" runat="server" Text='<%# Eval("pin3") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn3Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource22">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn4" runat="server" Text='<%# Eval("pin4") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn4Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource23">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn5" runat="server" Text='<%# Eval("pin5") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn5Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource24">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn6" runat="server" Text='<%# Eval("pin6") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn6Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource25">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn7" runat="server" Text='<%# Eval("pin7") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn7Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource26">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn8" runat="server" Text='<%# Eval("pin8") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn8Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="notice_issue_date" NullDisplayText="नोटीस बजावलेली नाही" HeaderText="नोटीस बजावल्याचा दिनांक" ControlStyle-CssClass="form_lbl" />
                                        <%-- <asp:TemplateField Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblnoticenames" runat="server" Text='<%# Eval("newnoticenamesmutno") %>' CssClass="form_lbl"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                        <%--<asp:TemplateField HeaderText="नोटीस बजावल्याचा दिनांक"  meta:resourcekey="TemplateFieldResource17">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoticeDate" runat="server" Text='<%# Eval("notice_issue_date") %>'
                                            CssClass="form_lbl" meta:resourcekey="lblpinsResource1"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource17">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObjection" runat="server" Text='<%# Eval("isobjection") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblpinsResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblnamanjur" runat="server" CssClass="form_lbl"
                                                    Text='<%# Eval("ref_no2") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblnotice_code" runat="server" CssClass="form_lbl"
                                                    Text='<%# Eval("notice_code") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldays_left" runat="server" CssClass="form_lbl"
                                                    Text='<%# Eval("days_left") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblor_code4" runat="server" CssClass="form_lbl"
                                                    Text='<%# Eval("or_code4") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmut_status_code" runat="server" CssClass="form_lbl"
                                                    Text='<%# Eval("mut_status_code") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle CssClass="gridfooter" />
                                    <PagerStyle CssClass="gridpager" />
                                    <SelectedRowStyle CssClass="gridselectdrow" BackColor="#FF80FF" BorderColor="#400000" />
                                    <HeaderStyle CssClass="gridheader1" />
                                    <RowStyle CssClass="gridrow" />
                                </asp:GridView>

                                <br />
                            </asp:Panel>
                            <asp:Repeater ID="rptPager" runat="server">
                                <ItemTemplate>
                                    <asp:LinkButton Font-Size="Large" ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' OnClick="Page_Changed"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:Repeater>

                            <br />
                            <asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>

                            <br />
                            <asp:HiddenField ID="HiddenField1" runat="server" />
                            <center>
                                <asp:Label ID="lbl" runat="server" Visible="False" CssClass="form_lbl" meta:resourcekey="lblResource1"></asp:Label>
                            </center>
                            <center>
                                <asp:Label ID="lbldigimsg" runat="server" CssClass="form_lbl" ForeColor="Black" meta:resourcekey="lblResource1"></asp:Label>&nbsp;</center>
                        </asp:Panel>
                        <div class="clear_br">
                        </div>
                        <asp:Panel ID="Panel2" runat="server" meta:resourcekey="Panel2Resource1">
                
                            <div class="row">
                                <div class="column_womargin">
                                    <asp:Label ID="Label5" runat="server" Text="व्यवहाराचा तपशील" CssClass="form_lbl"
                                        Visible="False"></asp:Label>
                                </div>
                                <asp:TextBox ID="txtdealnew" Enabled="false" runat="server" Height="45px" TextMode="MultiLine"
                                    Width="684px" Visible="False"></asp:TextBox>
                            </div>
                            <div class="clear">
                                <br />
                            </div>
                            <center>
                                <asp:HiddenField ID="hfSignature" runat="server" />
                            </center>
                        </asp:Panel>
                            </asp:View>
                    <asp:View ID="viewCircledeal" runat="server">
                        <asp:Panel ID="Panel22" runat="server" Height="210px" Width="835px" meta:resourcekey="Panel22Resource1">
                            <div class="row">
                                <center>
                                    <asp:Button ID="btnSave" runat="server" Text="साठवा" OnClick="btnSave_Click" CssClass="form_lbl"
                                        meta:resourcekey="btnSaveResource1" />                                 
                                </center>
                            </div>
                            <div class="clear_br">
                            </div>
                            <div class="row">
                                <div class="column_womargin1">
                                    <asp:Label ID="Label32" runat="server" Text="सर्कल शेरा" CssClass="form_lbl_med"
                                        meta:resourcekey="Label32Resource1"></asp:Label>
                                </div>
                                <asp:TextBox ID="txtcricleDeal" runat="server" CssClass="form_txt_query" meta:resourcekey="txtcricleDealResource1" Height="129px" TextMode="MultiLine" Width="652px"></asp:TextBox>
                            </div>
                        </asp:Panel>
                      
                    </asp:View>
                </asp:MultiView>
            </asp:Panel>
                  

            <asp:HiddenField ID="hf1" runat="server" />
            <asp:HiddenField ID="hfservarthpk" runat="server" />
            <asp:HiddenField ID="hfRorSignedString" runat="server" />
            <asp:HiddenField ID="hfRorSigningString" runat="server" />
            <asp:HiddenField ID="hfRorCertifiedString" runat="server" />
            <asp:HiddenField ID="hf_villagecode" runat="server" />
            <asp:HiddenField ID="hf_sevarth" runat="server" />
            <asp:HiddenField ID="hf_dbnm" runat="server" />
            <asp:HiddenField ID="hf_schmanm" runat="server" />
            <asp:HiddenField ID="hfc" runat="server" Value="" />
            <asp:HiddenField ID="hfCheckData" runat="server" />
            <asp:HiddenField ID="hf_verify" runat="server" />
            <asp:HiddenField ID="hfRptName" runat="server" />
            <asp:HiddenField ID="hfOther" runat="server" />
            <asp:HiddenField ID="hfDBATool" runat="server" />

            <asp:HiddenField ID="hfpin" runat="server" />
            <asp:HiddenField ID="hfpin1" runat="server" />
            <asp:HiddenField ID="hfpin2" runat="server" />
            <asp:HiddenField ID="hfpin3" runat="server" />
            <asp:HiddenField ID="hfpin4" runat="server" />
            <asp:HiddenField ID="hfpin5" runat="server" />
            <asp:HiddenField ID="hfpin6" runat="server" />
            <asp:HiddenField ID="hfpin7" runat="server" />
            <asp:HiddenField ID="hfpin8" runat="server" />
            <asp:HiddenField ID="hfTalathiPublicKey" runat="server" />
            <asp:HiddenField ID="hfMultipleUsers" runat="server" />

               <div id="divImage" style="display: none">
                                 <div id="blur">

                        <asp:Panel ID="Panel1" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
              
                                <img alt="" src="Image/process.gif"  width="200px" height="300px" />
                             <asp:Label ID="lblText" runat="server" Font-Bold="true" ForeColor="White" Font-Size="Medium" Text=""></asp:Label>
                            </asp:Panel>
                    </div>
                            </div> 
        </ContentTemplate>
        
    </asp:UpdatePanel>


    <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
        <ProgressTemplate>
            <div id="blur">

                <asp:Panel ID="PanelProgress" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
                    <br />
                    <img src="Image/process.gif" width="200px" height="300px" />
                    <br />
                    <br />
                    <br />

                </asp:Panel>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>

</asp:Content>
