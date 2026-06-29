<%@ Page EnableEventValidation="false" Language="C#" MasterPageFile="~/circlemaster.master"
    AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"  CodeFile="utility_pgCircleBulkSign.aspx.cs"
    Inherits="pgCircleBulkSign" Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."
    Culture="auto" meta:resourcekey="PageResource1" UICulture="auto" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=10.2.3600.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ OutputCache Location="None" VaryByParam="None" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
      <%--  function MultipleUserLogin() {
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
                            alert(" सदर गावाचे सर्कल अधिकाऱ्यांमार्फत होणाऱ्या सर्व्हेचे डेटा सैनिंग पूर्ण झालेले आहे.");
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


           



    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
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

        
                 <div style="align-items:center;width:100%; text-align:center">
                <asp:Label ID="lblVillage" runat="server" CssClass="form_lbl" Font-Bold="true" Text="गाव निवडा :"></asp:Label>
                <asp:DropDownList ID="ddlVillage" runat="server" AutoPostBack="true" CssClass="form_lbl" Height="25px" OnSelectedIndexChanged="ddltaluka_SelectedIndexChanged">
                </asp:DropDownList>
                <div style="align-items:center;width:100%;margin-top:25px;">
                    <asp:Button ID="btnPreSign" runat="server" Text="शिल्लक सर्व्हे साईन पूर्वतयारी" OnClick="btnPreSign_Click" Enabled="False" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Button ID="btnBulkSign" runat="server" Text="शिल्लक सर्व्हे डाटा साइन" OnClick="btnBulkSign_Click" Enabled="False" />
                </div>
                     </div>
            
           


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
