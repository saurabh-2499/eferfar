<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" MaintainScrollPositionOnPostback="true"
    AutoEventWireup="true" Async="true" CodeFile="sec155_pgEditMenuGovLand.aspx.cs" Inherits="pgEditMenu" Title="सामान्य फेरफार" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" src="stylescript/InputCheck.js"> </script>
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

                                                                                 function CheckSign() {
                                                                                     try {
                                                                                         var certificte = new ActiveXObject("pdfSigner.Class1");
                                                                                         var c = certificte.certificate_token();
                                                                                         var pk = '<%= Session["pk"].ToString() %>';
                if (c.split('#')[0] == pk) {
                    // alert("You can continue.....");
                }
                else {
                    alert('तुम्ही चुकीची डिजिटल सिग्नेचर वापरात आहात.');
                    window.location = window.location.protocol + '//' + window.location.hostname + '/eferfar2beta/utility_pgLogout.aspx';
                    return false;
                }
            }
            catch (ex) {
                alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
                window.location = window.location.protocol + '//' + window.location.hostname + '/eferfar2beta/utility_pgLogout.aspx';
                return false;
            }
            return true;
                                                                                 }

        function Confirm() {

            var chkReg = '<%= Session["Re-Entry"].ToString() %>';
            if (chkReg != '') {
                document.getElementById("<%=hfdealflag.ClientID%>").value = '-';
                <%--if (confirm("Do You Want to Re-Generate Notice-IX ?") == true) {
                    document.getElementById("<%=hfdealflag.ClientID%>").value = 't';
                }
                else {--%>
                                                                                          if (confirm("मी हे मान्य करतो की सदर फेरफारची नावे व विक्री क्षेत्र ,खाते क्रमांक इत्यादी व घेणार यांचे खरेदी क्षेत्र,खाते क्रमांक इत्यादीची माहिती ही फेरफार क्रमांकाने तयार केलेली नोटीस-९ अनुसरूणच भरली आहे.यामध्ये कोणत्याही प्रकाराची तफावत नाही.") == true) {
                                                                                              document.getElementById("<%=hfdealflag.ClientID%>").value = 'f';
                }
                else {
                    document.getElementById("<%=hfdealflag.ClientID%>").value = '-';
                    Confirm();
                    //}
                }
            }
        }

        function confirm_preview() {

            if (!confirm('पुर्वावलोकन योग्य आहे का ? असल्यास OK क्लिक करा. पुर्वावलोकन योग्य  नसल्यास Cancel क्लिक  करा.')) {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "notOk";
                document.forms[0].appendChild(confirm_value);
                alert('कृपया, फेरफाराची माहिती योग्यरित्या भरुन पुर्वावलोकन करा..!');
                return false;
            }
            else {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "Ok";
                document.forms[0].appendChild(confirm_value);
            }
            return CheckSign();
        }

        function ECT() {
            var txt = "प्रतिबंधीत सर्व्हे / गट क्रमांक";
            var disp_txt;
            var disp_DBA;
            if (document.getElementById("<%=hfRptName.ClientID%>").value == 'अहवाल - १')
            {
                disp_txt = txt + "\n ७/१२ वरील क्षेत्र व खातेदारांसमोरील नमूद एकूण क्षेत्र यामध्ये तफावत निर्माण होत असल्यामुळे हा फेरफार साठवता येणार नाही. तथापि ७/१२ वरील क्षेत्र व खातेदारांचे क्षेत्र हे मेळात असणे गरजेचे आहे त्यामुळे योग्य ते क्षेत्र भरून पुन्हा फेरफार साठवा. \n";

            }
            
           else if (document.getElementById("<%=hfRptName.ClientID%>").value != '') {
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
   function PopupCenter(pageURL, title, w, h) {
       var left = (screen.width / 2) - (w / 2);
       var top = (screen.height / 2) - (h / 2);
       var targetWin = window.open(pageURL, title, 'toolbar=no, location=no, directories=no, status=no, menubar=no, scrollbars=yes, resizable=no, copyhistory=no, width=' + w + ', height=' + h + ', top=' + top + ', left=' + left);

   }
    </script>
    <script type="text/javascript" src="stylescript/InputCheck.js"> </script>
    <script type="text/javascript">
        function confirm_delete() {
            if (confirm("खाता क्रमांक या फेरफारात नको असल्यास OK क्लिक करा. ") == true) {

                document.getElementById("<%= HiddenField1.ClientID %>").value = "true";
                return true;
            }
            else {

                document.getElementById("<%= HiddenField1.ClientID %>").value = "false";
                return false;
            }
            return false;
        }
        function confirm_delete_mut() {


            //var cb = $("lstNewFerfarNo").find("option").length;
            //if(cb!=0)
            if (confirm("फेरफार क्रमांक या यादीत नको असल्यास OK क्लिक करा. ") == true) {
                document.getElementById("<%= HiddenField1.ClientID %>").value = "true";
                return true;
            }
            else {
                document.getElementById("<%= HiddenField1.ClientID %>").value = "false";
                return false;
            }
            return false;
        }

        function bhogavat() {
            alert("भोगवटदाराच्या माहितीमध्ये फेरफार घेत असताना (उदा. वारस , खरेदी , अ.पा.क. / ए.कु.मे.  खात्यामध्ये नाव समाविष्ट इ.)अशा  सर्व बाबींसाठी जे खाते व त्यावर असलेली नावे  यांना आपणास सिलेक्ट/निवडा ( टिक ) करावयाचे आहे. जी खाती / नावे सदर फेरफरामध्ये भाग घेत नाहीत त्यांना सिलेक्ट/निवडा ( टिक )  करावयाचे नाही, या गोष्टीची काळजी घ्यावी. तरच फेरफार योग्यरित्या प्रमाणीत होईल.");
        }

        function confirm_btnDelete() {
            if (document.getElementById('ctl00$ContentPlaceHolder1$ddlgaon').disabled == true) {
                return true;
            }
            if (document.getElementById('ctl00$ContentPlaceHolder1$ddlgaon').value == "---निवडा--") {
                alert(' गाव निवडा..  ');
                return false;
            }

            if (document.getElementById('ctl00$ContentPlaceHolder1$txtmutno').value == "") {
                alert(' Please Insert Mut_No ');
                return false;
            }

            if (document.getElementById('ctl00$ContentPlaceHolder1$txtsurvey').value == "") {
                alert(' Please Insert Survey_No ');
                return false;
            }

            if (confirm("संपुर्ण नोद बंद करायची आहे ?") == true) {
                document.getElementById('ctl00$ContentPlaceHolder1$HiddenField1').value = "true";

                return true;
            }
            return false;
        }

        function confirm_Village() {
            if (document.getElementById('ctl00$ContentPlaceHolder1$ddlgaon').value == "---निवडा--") {
                alert(' गाव निवडा..  ');
                return false;
            }
            return true;
        }


        function confirm_Search() {
            if (document.getElementById('ctl00$ContentPlaceHolder1$txtmutno').value == "") {
                alert(' फेरफार क्रमांक भरा ');
                return false;
            }

            if (document.getElementById('ctl00$ContentPlaceHolder1$txtsurvey').value == "") {
                alert(' सर्व्हे क्रमांक भरा ');
                return false;
            }

        }
        function confirm_Search2() {
            if (document.getElementById('ctl00_ContentPlaceHolder1_ddlmut_type').value == "--निवडा--") {
                alert(' फेरफार प्रकार भरा ');
                return false;
            }

            if (document.getElementById("<%= txtsurvey.ClientID %>").value == "") {
             alert(' सर्व्हे क्रमांक भरा ');
             return false;
         }

     }

     function confirm_Search_iterferno() {
         if (document.getElementById('ctl00_ContentPlaceHolder1_TextBox5').value == "") {
             alert('फेरफार क्रमांक भरा ');
             return true;
         }
     }
     function confirm_Search_khatano() {

         if (document.getElementById('ctl00_ContentPlaceHolder1_TextBox4').value == "" && document.getElementById('ctl00_ContentPlaceHolder1_TextBox4').disabled == false) {
             var mut = '<%= Convert.ToString( Session["sub_mut_type"]) %>';
             if (mut != "5" && mut != "25" && mut != "28" && mut != "33" && mut != "34") {
                 alert('खाता क्रमांक भरा ');
                 return true;
             }
         }
     }
     function confirm_Search_khataname() {
         if (document.getElementById('ctl00_ContentPlaceHolder1_txtname1').value == "") {
             alert('खातेदार शोधण्यासाठी नाव भरा');
             return true;
         }
     }

     function confirm_SelfSearch() {

         if (document.getElementById('ctl00$ContentPlaceHolder1$txtserveno1').value == "") {
             alert(' सर्व्हे क्रमांक भरा ');
             return false;
         }

     }
     function confirm_survey() {
         if (document.getElementById('ctl00_ContentPlaceHolder1_txtAdhikarSurvey').value == "") {
             alert(' सर्व्हे क्रमांक भरा ');
             return false;
         }
     }
     function confirm_surveychange() {
         if (document.getElementById('ctl00_ContentPlaceHolder1_txtsurveyPin').value == "") {
             alert(' सर्व्हे क्रमांक भरा ');
             return false;
         }
     }


     function TotalKshtra() {



         if (document.getElementById("<%=txtNewArea1.ClientID %>").value == "") {
             document.getElementById("<%=txtNewArea1.ClientID %>").value = 0.0000;
         }

         if (document.getElementById("<%=txtNewArea2.ClientID %>").value == "") {
             document.getElementById("<%=txtNewArea2.ClientID %>").value = 0.0000;
         }

         if (document.getElementById("<%=txtNewArea3.ClientID %>").value == "") {
             document.getElementById("<%=txtNewArea3.ClientID %>").value = 0.0000;
    }

    if (document.getElementById("<%=txtNewArea4.ClientID %>").value == "") {
             document.getElementById("<%=txtNewArea4.ClientID %>").value = 0.0000;
         }

         if (document.getElementById("<%=txtNewArea5.ClientID %>").value == "") {
             document.getElementById("<%=txtNewArea5.ClientID %>").value = 0.0000;
         }


         Area1 = parseFloat(document.getElementById("<%=txtNewArea1.ClientID %>").value);
         Area2 = parseFloat(document.getElementById("<%=txtNewArea2.ClientID %>").value);
         Area3 = parseFloat(document.getElementById("<%=txtNewArea3.ClientID %>").value);
         Area4 = parseFloat(document.getElementById("<%=txtNewArea4.ClientID %>").value);
         Area5 = parseFloat(document.getElementById("<%=txtNewArea5.ClientID %>").value);

         totalArea = Area1 + Area2 + Area3 + Area4 + Area5;
         document.getElementById("<%=txtNewArea6.ClientID %>").value = totalArea.toFixed(4);
     }

     function NaAreaclick() {
         if (confirm("७/१२  बिनशेती (NA ) करायचा आहे काय?") == true) {
             document.getElementById("<%=txtNewArea1.ClientID %>").value = 0.0000;
             document.getElementById("<%=txtNewArea2.ClientID %>").value = 0.0000;
             document.getElementById("<%=txtNewArea3.ClientID %>").value = 0.0000;
             document.getElementById("<%=txtNewArea4.ClientID %>").value = 0.0000;
             document.getElementById("<%=txtNewArea5.ClientID %>").value = 0.0000;
             document.getElementById("<%=txtNewArea6.ClientID %>").value = 0.0000;
             document.getElementById("<%=txtNewArea7.ClientID %>").value = 0.0000;
             document.getElementById("<%=txtNewArea8.ClientID %>").value = 0.0000;
             document.getElementById("<%=txtNewArea9.ClientID %>").value = 0.0000;
         }

     }
     function Areaclick() {
         document.getElementById("<%=txtNewArea11.ClientID %>").value = 0.0000
        document.getElementById("<%=txtNewArea12.ClientID %>").value = 0.0000;
    }


    function CalculateAreaandValue(gettestbox, e) {
        var str, totalArea, totalValue, remainArea, remainValue;
        str = gettestbox.value;
        a = parseFloat(str);

        totalArea = document.getElementById('ctl00$ContentPlaceHolder1$hfTotalArea').value;

        remainArea = totalArea - str;
        if (remainArea < 0) {
            alert(" एकुण क्षेत्रापेक्षा जास्त नको");
            gettestbox.value = document.getElementById('ctl00$ContentPlaceHolder1$hfTextArea').value;
            return true;
        }

        if (gettestbox.value == "") {
            gettestbox.value = 0.0000;
            return true;
        }

        return false;
    }

    function confirm_Save() {
        if (Session["edit"] == null) {
            alert('साठवण्यासाठी माहिती नाही');
            return false;
        }
        document.getElementById('ctl00$ContentPlaceHolder1$HiddenField1').value = "true";
        return true;
    }

    function getMachineInfo() {
        var wshNetwork = new ActiveXObject("WScript.Network");
        alert(wshNetwork.ComputerName);
        return true;
    }



    function confirm_NA() {
        if (confirm("7/12 NA  आहे ?") == true) {
            document.getElementById('ctl00$ContentPlaceHolder1$txtNewArea1').value = 0.0000;
            document.getElementById('ctl00$ContentPlaceHolder1$txtNewArea2').value = 0.0000;
            document.getElementById('ctl00$ContentPlaceHolder1$txtNewArea3').value = 0.0000;
            document.getElementById('ctl00$ContentPlaceHolder1$txtNewArea4').value = 0.0000;
            document.getElementById('ctl00$ContentPlaceHolder1$txtNewArea5').value = 0.0000;
            document.getElementById('ctl00$ContentPlaceHolder1$txtNewArea6').value = 0.0000;
            document.getElementById('ctl00$ContentPlaceHolder1$txtNewArea7').value = 0.0000;
            document.getElementById('ctl00$ContentPlaceHolder1$txtNewArea8').value = 0.0000;
            document.getElementById('ctl00$ContentPlaceHolder1$txtNewArea9').value = 0.0000;
        }
    }

    function confirm_notNA() {
        if (confirm("क्षेत्र लागवडी योग्य आहे का ?") == true) {
            document.getElementById('ctl00$ContentPlaceHolder1$txtNewArea11').value = 0.0000;
            document.getElementById('ctl00$ContentPlaceHolder1$txtNewArea12').value = 0.0000;

        }
    }


    function Confirm_allsave() {

        var reEntryCheck = '<%= Session["Re-Entry"].ToString() %>';

     if (reEntryCheck != "") {
         if (confirm("सदर फेरफाराची  माहिती माहिती ही यापूर्वीच तयार केलेल्या नमुना ६ व नोटीस ९ मध्ये भरलेली माहितीला अनुसरूनच आहे व यामध्ये कोणती ही इतर किंवा या फेरफारासाठी सलग्न नसलेली माहिती भरलेली नाही असे मी मान्य करतो.\nजर या फेरफारासाठी आधीच तयार झालेल्या  नमुना ६ व नोटीस ९ च्या माहिती व्यतिरिक्त इतर माहिती भरल्यास व त्याचा फेरफार साठवल्यावर व फेरफार मंजूर / नामंजूर झाल्यावर * संपूर्ण जबाबदारी माझी (गावचे ग्राम महसूल अधिकारी) यांची राहील हे मी मान्य करतो.\n\n* चुकीची माहिती भरल्यामुळे काही अडचण / दुष्परिणाम झाल्यास ")) {
         }
         else {
             window.location.reload(false);
             window.stop();
             document.execCommand("Stop", false);
             return false;
         }
     }

     if (Confirm_allsave)
         var deal_type = '<%= Convert.ToString(Session["muliple_deal"]) %>';
         if (deal_type == "muliple_deal") {
             var confirm_value = document.createElement("INPUT");
             confirm_value.type = "hidden";
             confirm_value.name = "confirm_value";
             var b = document.getElementById("btndealpre_multi")

             if (confirm("सर्व सर्व्हे क्रमांकाची माहिती भरून झाली आहे का ? \nअसल्यास OK क्लिक करा. \nपुढील सर्व्हे क्रमांक घ्यावयाचा असल्यास Cancel क्लिक करा. ")) {
                 confirm_value.value = "Yes";
             } else {
                 confirm_value.value = "No";
             }
             document.forms[0].appendChild(confirm_value);
         }
     }

    </script>
    <div id="panelupdate">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnMainAdd" EventName="Click" />
                <asp:PostBackTrigger ControlID="btn712" />
                <asp:PostBackTrigger ControlID="btn_show" />
                <asp:PostBackTrigger ControlID="btnShow712" />
                <asp:PostBackTrigger ControlID="btnMainSave" />
            </Triggers>
            <ContentTemplate>

                <div id="divImage" style="display: none">
                    <div id="blur">

                        <asp:Panel ID="Panel15" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">

                            <img alt="" src="Image/process.gif" width="200px" height="300px" />
                            <asp:Label ID="lblText" runat="server" Font-Bold="true" ForeColor="White" Font-Size="Medium" Text=""></asp:Label>
                        </asp:Panel>
                    </div>
                </div>
                <div id="printPanel">
                    <%-- <div class="clear_br">
                    </div>--%><asp:Panel ID="Panel9" runat="server">
                        <div class="row">
                            <center>
                                <asp:Button ID="btnMainAdd" TabIndex="1" OnClick="btnMainAdd_Click" runat="server" Text="समावेश" CssClass="form_lbl" ToolTip="समावेश" Enabled="False"></asp:Button>
                                <asp:Button ID="btnMainEdit" TabIndex="2" OnClick="btnMainEdit_Click" runat="server" Text="संपादन" CssClass="form_lbl" ToolTip="संपादन"></asp:Button>
                                <asp:Button ID="btnMainDelete" TabIndex="3" OnClick="btnMainDelete_Click" runat="server" Text="नष्ट करा" CssClass="form_lbl" ToolTip="नष्ट करा" Visible="false" OnClientClick="return confirm_btnDelete();"></asp:Button>

                                <asp:Button ID="btnMainCancel" TabIndex="5" OnClick="btnMainCancel_Click" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा"></asp:Button>
                                <asp:Button ID="btnMainVerify" TabIndex="6" OnClick="btnMainVerify_Click" runat="server" Text="७/१२ वर अंमल घेणे" CssClass="form_lbl" ToolTip="७/१२ वर अंमल घेणे" Visible="False"></asp:Button>
                                &nbsp;
                                <asp:Button ID="btnmultiplesurvey" TabIndex="7" OnClick="btnmultiplesurvey_Click" runat="server" Text="एक फेरफार अनेक सर्व्हे क्र" CssClass="form_lbl" Visible="False"></asp:Button>
                                <asp:Button ID="Button1" TabIndex="7" OnClick="Button1_Click" runat="server" Text="अहवाल" CssClass="form_lbl" Visible="False"></asp:Button>
                                <asp:Button ID="btn_pr_mut_no" TabIndex="7" OnClick="btn_pr_mut_no_Click" runat="server" Text=" फेरफार क्रमांक" CssClass="form_lbl" Visible="False"></asp:Button>
                                <asp:TextBox ID="txt_pr_mut_no" runat="server" Width="73px" Visible="False"></asp:TextBox>
                                <asp:Button ID="btn_pr_mut_no_accept" TabIndex="7" OnClick="btn_pr_mut_no_accept_Click" runat="server" Text="साठवा" CssClass="form_lbl" Visible="False"></asp:Button></center>
                        </div>
                    </asp:Panel>
                    <%--<div class="column_s_wid10">--%><%-- <div class="clear_br">
                    </div>--%><%--<div class="column_s_wid10">--%>
                    <asp:Panel ID="Panel10" runat="server" Visible="false">
                        <div class="row">
                            <center>
                                &nbsp;<asp:Button ID="btnferfar" TabIndex="8" OnClick="btnferfar_Click" runat="server" Text="फेरफार घेणे" CssClass="form_lbl" ToolTip="फेरफार घेणे" Enabled="False" Visible="false"></asp:Button>
                                <asp:Button ID="btnchangeserve" TabIndex="10" OnClick="btnchangeserve_Click" runat="server" Text="सर्व्हे क्र बदलणे" CssClass="form_lbl" ToolTip="सर्व्हे क्र बदलणे" Enabled="False" Visible="false"></asp:Button>
                                <asp:Button ID="btn712" TabIndex="11" OnClick="btn712_Click" runat="server" Text="७/१२ बंद करणे" CssClass="form_lbl" ToolTip="७/१२ बंद करणे" Enabled="False" Visible="false"></asp:Button>
                                <asp:Button ID="btnWaras" TabIndex="12" OnClick="btnWaras_Click" runat="server" Text="वारस नोंद" CssClass="form_lbl" ToolTip="वारस नोंद" Enabled="False" Visible="false"></asp:Button>
                                <asp:Button ID="btnMainCancel2" TabIndex="5" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnMainCancel2_Click"></asp:Button>
                                <asp:Button ID="btnVadivibhajan" TabIndex="13" OnClick="btnVadivibhajan_Click" runat="server" Text="वाडीविभाजन" CssClass="form_lbl" ToolTip="वाडी विभाजन" Visible="False" Enabled="False"></asp:Button>
                                <asp:Button ID="btnEkFerfarAnekSurvey" TabIndex="13" OnClick="btnEkFerfarAnekSurvey_Click" runat="server" Text="अपूर्ण फेरफाराची माहिती भरा" CssClass="form_lbl" ToolTip="एक फेरफार अनेक सर्व्हे क्र  "></asp:Button>
                                <asp:Button ID="btn_back" TabIndex="13" OnClick="btn_back_Click" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा" Visible="False" Enabled="False"></asp:Button>
                                <asp:Button ID="btn_imagenary_ferfar" TabIndex="8" OnClick="btn_imagenary_ferfar_Click" runat="server" Text="काल्पनिक फेरफार घेणे" CssClass="form_lbl" ToolTip="काल्पनिक फेरफार घेणे" Visible="False" Enabled="False"></asp:Button>
                                <asp:Button ID="btn_img_waras" TabIndex="8" OnClick="btn_img_waras_Click" runat="server" Text="काल्पनिक वारस नोंद" CssClass="form_lbl" ToolTip="काल्पनिक  वारस नोंद" Visible="False" Enabled="False"></asp:Button></center>
                        </div>
                    </asp:Panel>
                    <%-- <div class="clear_br">
                    </div>--%><br />
                    <asp:HiddenField ID="hfdatetime" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="HiddenField1" runat="server"></asp:HiddenField>
                    <asp:MultiView ID="MultiView2" runat="server">
                        <asp:View ID="Add" runat="server">
                            <div class="clear_br"></div>

                            <asp:Panel ID="Panel8" runat="server" CssClass="all_pnl" Width="99%">
                                <%-- <div class="clear_br">
                    </div>--%><div class="row">
                        <br />
                        <%--<div class="column_s_wid10">--%><%--<br/>&nbsp;--%><asp:Label ID="Label24" runat="server" CssClass="form_lbl" Width="120px">&nbsp; फेरफार क्रमांक :</asp:Label>
                        <asp:TextBox ID="txtmutno" TabIndex="13" runat="server" Width="50px" TextMode="SingleLine" Enabled="False" OnTextChanged="txtmutno_TextChanged" CausesValidation="True"></asp:TextBox>
                    <%--    <asp:Label ID="Label87" runat="server" Text="फेरफाराचा प्रकार :"  CssClass="form_lbl"></asp:Label>&nbsp; --%>
                      <%-- <asp:Label ID="lblGovLandMuttype" runat="server" Text=""  CssClass="form_lbl"></asp:Label>&nbsp; --%>
                    <asp:DropDownList ID="ddlmut_type" TabIndex="14" runat="server" CssClass="form_drptxt" OnSelectedIndexChanged="ddlmut_type_SelectedIndexChanged" AutoPostBack="True" Visible="False"></asp:DropDownList>




                        <asp:RequiredFieldValidator ID="rfvddlmut" runat="server" ControlToValidate="ddlmut_type" InitialValue="--निवडा--" SetFocusOnError="false"
                            CssClass="form_lbl" ErrorMessage="फेरफाराचा प्रकार निवडा...!!!" ValidationGroup="Valid" Display="None"></asp:RequiredFieldValidator>&nbsp;


                     <asp:Label ID="lblGovLandOrderNo" runat="server" Text="आदेश क्रमांक :"  CssClass="form_lbl"></asp:Label>&nbsp; 
                  

                    <asp:DropDownList ID="ddlGovLandOrderNo" TabIndex="14" runat="server" CssClass="form_drptxt"  AutoPostBack="True" Visible="True" OnSelectedIndexChanged="ddlGovLandOrderNo_SelectedIndexChanged" Enabled="False"></asp:DropDownList>
                                                    
                                                    
                     <asp:Label ID="Label25" runat="server" CssClass="form_lbl">सर्व्हे क्रमांक :</asp:Label>&nbsp;
                     <asp:DropDownList ID="ddlGovLandSurveyNo" TabIndex="14" runat="server" CssClass="form_drptxt"  AutoPostBack="True" Visible="True" OnSelectedIndexChanged="ddlGovLandSurveyNo_SelectedIndexChanged" Enabled="False" ></asp:DropDownList>
                      <asp:TextBox ID="txtsurvey" TabIndex="16" runat="server" Width="50px" ToolTip="कृपया सर्व्हे क्रमांक टाका" CausesValidation="True" MaxLength="20" Visible="false"></asp:TextBox>&nbsp; 
                      
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtsurvey" Display="None"
                        CssClass="form_lbl" ErrorMessage="सर्व्हे क्रमांक टाका...!!!" SetFocusOnError="false" ValidationGroup="Valid"></asp:RequiredFieldValidator>&nbsp;
                    
                     <asp:Button ID="btnSearchSurveyNo" TabIndex="17" OnClick="btnSearchSurveyNo_Click" runat="server" Text="शोधा" CssClass="form_lbl" ToolTip="सर्व्हे क्रमांकशोधा" ValidationGroup="Valid" Visible="false"></asp:Button>



                        <%--   </div>    
                    
                    <div class="row">--%><asp:Button ID="btnCharacterSearch" TabIndex="17" OnClick="btnCharacterSearch_Click" runat="server" Text="अक्षरी ७/१२ " CssClass="form_lbl" ToolTip="अक्षरी सर्व्हे क्रमांक शोधा" Visible="false"></asp:Button>
                        <asp:Button ID="btnShow712" TabIndex="21" OnClick="btnShow712_Click" runat="server" Text="७/१२ पहा" CssClass="form_lbl" ToolTip="७/१२ पाहणे" Enabled="false"></asp:Button>
                        <asp:Label ID="Label11" runat="server" Text="सर्व्हे क्रमांक :" CssClass="form_lbl" Visible="false"></asp:Label>
                        <asp:Label ID="Label1" runat="server" CssClass="form_lbl" Visible="false"></asp:Label>
                        <asp:Button ID="btnShowView7" TabIndex="18" OnClick="btnShowView7_Click" runat="server" Text="पुढे" Visible="false" CssClass="form_lbl" ToolTip="पुढे जा" Enabled="False"></asp:Button>
                        <asp:Button ID="btnchange712" OnClick="btnchange712_Click" runat="server" Text="सर्व्हे क्र बदला" CssClass="form_lbl" ToolTip="सर्व्हे क्र बदला" Visible="False" ValidationGroup="Valid"></asp:Button>

                        <%--  0409  --%>
                        <asp:Button ID="btnNew712" OnClick="btnNew712_Click" runat="server" Text="नविन ७/१२ तयार करा" CssClass="form_lbl" ToolTip="नविन ७/१२ तयार करा " Visible="False" ValidationGroup="Valid" OnClientClick="return confirm_Search2();"></asp:Button>
                        <%--  0409  --%>

                        <%--  0409  --%>

                        <%--  0409  --%>
                        <%--<DIV id="divpopup_pins" class="ontop"></DIV>
                <asp:Panel id="pnlpins" runat="server" CssClass="popupPnl_pins" Visible="False" BackColor="#EFEFEF">
                            <div class="clear_br"></div> 
                <center>
                    <asp:TextBox ID="txtpin1" runat="server" Enabled="False" tabIndex="5" Visible="false" Width="50px"></asp:TextBox>
                    &nbsp;
                    <asp:TextBox ID="txtpin2" runat="server" Enabled="False" tabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                    &nbsp;
                    <asp:TextBox ID="txtpin3" runat="server" Enabled="False" tabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                    &nbsp;
                    <asp:TextBox ID="txtpin4" runat="server" Enabled="False" tabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                    &nbsp;
                    <asp:TextBox ID="txtpin5" runat="server" Enabled="False" tabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                    &nbsp;
                    <asp:TextBox ID="txtpin6" runat="server" Enabled="False" tabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                    &nbsp;
                    <asp:TextBox ID="txtpin7" runat="server" Enabled="False" tabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                    &nbsp;
                    <asp:TextBox ID="txtpin8" runat="server" Enabled="False" tabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                </center> <div class="clear_br"></div> 
                    <center><asp:Button id="btnbackpins" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnbackpins_Click"></asp:Button> </center>

                </asp:Panel> <%--  0409  --%>

                        <center>
                            <asp:Panel ID="panelpins" runat="server" Visible="false" BorderWidth="1px" Width="600px" ScrollBars="Auto">
                                <div class="clear_br"></div>
                                <asp:Label ID="lblsub" runat="server" CssClass="form_lbl">उपविभाग</asp:Label>&nbsp;
                         <asp:TextBox ID="txtpin1" runat="server" Enabled="False" TabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin2" runat="server" Enabled="False" TabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin3" runat="server" Enabled="False" TabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin4" runat="server" Enabled="False" TabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin5" runat="server" Enabled="False" TabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin6" runat="server" Enabled="False" TabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin7" runat="server" Enabled="False" TabIndex="5" Visible="false" Width="30px"></asp:TextBox>
                                &nbsp;
                    <asp:TextBox ID="txtpin8" runat="server" Enabled="False" TabIndex="5" Visible="false" Width="30px"></asp:TextBox><div class="clear_br"></div>
                            </asp:Panel>
                        </center>
                        <div class="clear_br"></div>

                        <div class="column_womargin">
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" CssClass="form_lbl" Visible="False" ControlToValidate="txtsurvey" ErrorMessage="enter number only" ValidationExpression="[0-9]|[1-9][0-9]|1[0-9][0-9]|2[0-4][0-9]|25[0-5]" ValidationGroup="a"></asp:RegularExpressionValidator>
                        </div>
                        <div class="column_a">
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="form_lbl" Visible="False" ControlToValidate="txtmutno" ErrorMessage="enter number only" ValidationExpression="[0-9]|[1-9][0-9]|1[0-9][0-9]|2[0-4][0-9]|25[0-5]" ValidationGroup="a"></asp:RegularExpressionValidator>
                        </div>
                    </div>
                            </asp:Panel>

                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                ShowSummary="False" ValidationGroup="Valid" />

                            <br />
                            <%--<cc1:ModalPopupExtender id="ModalPopupExtender22" runat="server" TargetControlID="btnConfirmgrid" PopupControlID="Panelgrid" BackgroundCssClass="modalBackground" DropShadow="false">
                </cc1:ModalPopupExtender> --%>
                            <div id="divpopup_pins" class="ontop_survey"></div>

                            <center>
                                <asp:Panel ID="Panelgrid" runat="server" CssClass="popupPnl_holder_survey" BackColor="#EFEFEF" Visible="false" ScrollBars="auto">
                                    <br />
                                    <div class="btn_close">
                                      
                                            <asp:LinkButton id="lnkclose" runat="server" CommandName="Select" CssClass="form_lbl"
                                                Enabled="true" Text="मागे जा" OnClick="lnkclose_Click"></asp:LinkButton>
                                            <headerstyle width="30px" />
                                    </div>
                                    <br />

                                    <%--<div style="display:none">
                <asp:Button ID="btnConfirmgrid" runat="server" Width="0px"/>
                </div>--%>

                                    <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
                                        CssClass="right_gridnew" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging"
                                        BorderStyle="None" BorderWidth="1px" CellSpacing="3" Width="300px">
                                        <EmptyDataTemplate>
                                            सर्व्हे क्रमांक उपलब्ध नाही
                                        </EmptyDataTemplate>
                                        <EmptyDataRowStyle HorizontalAlign="center" ForeColor="Red" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="निवडा"><ItemTemplate><asp:LinkButton ID="lnkselect" runat="server" CommandName="Select" Enabled="true"
                                                        CssClass="form_lbl" Text="निवडा"></asp:LinkButton></ItemTemplate><HeaderStyle Width="30px" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="सर्व्हे क्रमांक"><ItemTemplate><asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Center" /><HeaderStyle Width="60px" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Center" /></asp:TemplateField>

                                        </Columns>
                                        <FooterStyle CssClass="gridfooter" />
                                        <PagerStyle CssClass="gridpager" VerticalAlign="Top" />
                                        <SelectedRowStyle CssClass="gridselectdrow" />
                                        <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                                        <RowStyle CssClass="gridrow" />
                                    </asp:GridView>

                                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" CellPadding="1"
                                        CssClass="grid_pin" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging"
                                        BorderStyle="None" BorderWidth="1px" CellSpacing="3" Width="300px">
                                        <EmptyDataTemplate>
                                            सर्व्हे क्रमांक उपलब्ध नाही
                                        </EmptyDataTemplate>
                                        <EmptyDataRowStyle HorizontalAlign="center" ForeColor="Red" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="निवडा"><ItemTemplate><asp:LinkButton ID="lnkselect" runat="server" CommandName="Select" Enabled="true"
                                                        CssClass="form_lbl" Text="निवडा"></asp:LinkButton></ItemTemplate><HeaderStyle Width="30px" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="सर्व्हे क्रमांक"><ItemTemplate><asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><HeaderStyle Width="60px" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate></asp:TemplateField>
                                        </Columns>
                                        <FooterStyle CssClass="gridfooter" />
                                        <PagerStyle CssClass="gridpager" VerticalAlign="Top" />
                                        <SelectedRowStyle CssClass="gridselectdrow" />
                                        <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                                        <RowStyle CssClass="gridrow" />
                                    </asp:GridView>


                                </asp:Panel>
                            </center>
                        </asp:View>
                    </asp:MultiView>
                    <asp:MultiView ID="MultiView1" runat="server">
                        <asp:View ID="Viewinfo" runat="server">
                            <div class="all_pnl">
                                <asp:Panel ID="Panellinks" runat="server">
                                    <center>
                                        <h3><%--seema--%>
                                            <asp:Label ID="Label85" runat="server" Text=" ७/१२ वरील खालील भागांमध्ये फेरफारानुसार माहिती भरावी:-" CssClass="form_b"></asp:Label></h3>
                                        <asp:LinkButton ID="lnkKshetra" TabIndex="1" OnClick="lnkKshetra_Click" runat="server" CssClass="linkButton_btn" ToolTip="क्षेत्र" OnClientClick="return confirm_Search();" Font-Underline="false" Font-Bold="true" Enabled="False" Visible="False">क्षेत्र</asp:LinkButton>&nbsp;
                 <asp:LinkButton ID="lnkBhudharna" TabIndex="2" OnClick="lnkBhudharna_Click" runat="server" CssClass="linkButton_btn" ToolTip="भूधारणा" OnClientClick="return confirm_Search();" Font-Underline="false" Font-Bold="true" Enabled="False">भूधारणा</asp:LinkButton>&nbsp;
                  <asp:LinkButton ID="lnkBhogvatdarInfo" TabIndex="3" OnClick="lnkBhogvatdarInfo_Click" runat="server" CssClass="linkButton_btn" ToolTip="भोगवटादार" OnClientClick="bhogavat();" Font-Underline="false" Font-Bold="true" Enabled="False">भोगवटादाराची माहिती</asp:LinkButton>&nbsp; 
                     <asp:LinkButton ID="lnkKul" TabIndex="4" OnClick="lnkKul_Click" runat="server" CssClass="linkButton_btn" ToolTip="कुळ" OnClientClick="return confirm_Search();" Font-Underline="false" Font-Bold="true" Enabled="False">कुळ</asp:LinkButton>&nbsp;
                      <asp:LinkButton ID="lnkEtarAdhikar" TabIndex="5" OnClick="lnkEtarAdhikar_Click" runat="server" CssClass="linkButton_btn" ToolTip="इतर अधिकार" OnClientClick="return confirm_Search();" Font-Underline="false" Font-Bold="true" Enabled="False">इतर अधिकार</asp:LinkButton>&nbsp;
                   <asp:LinkButton ID="lnkEtarFerfarNo" TabIndex="6" OnClick="lnkEtarFerfarNo_Click" runat="server" CssClass="linkButton_btn" ToolTip="इतर फेरफार क्रमांक" OnClientClick="return confirm_Search();" Font-Underline="false" Font-Bold="true" Enabled="False">इतर फेरफार क्रमांक</asp:LinkButton>&nbsp; 
                   <asp:LinkButton id="lnkagriLocalName" tabIndex="7"  runat="server" CssClass="linkButton_btn" ToolTip="शेतीचे स्थानिक नाव भरण्यासाठी येथे क्लिक करा."  Font-Underline="false" Font-Bold="true" Enabled="False" OnClick="lnkagriLocalName_Click">शेतीचे स्थानिक नाव व सीमा आणि भुमापन चिन्हे</asp:LinkButton>&nbsp;
                             <%-- seemanew--%></center>
                                </asp:Panel>
                                <br />
                            </div>
                            <br />

                            <div class="all_pnl">
                                <asp:Panel ID="Paneldeal" runat="server">
                                    <center>
                                        <h3>
                                            <br />
                                            <asp:Button ID="btndealpre" OnClick="LinkButton5_Click" runat="server" Text="व्यवहारासंबधी माहिती भरा" CssClass="form_lbl" Width="180px" Enabled="false"></asp:Button>
                                            <asp:Button ID="btndeal" TabIndex="4" OnClick="btndeal_Click" runat="server" Text="व्यवहाराचा तपशील दाखवा" CssClass="form_lbl" Width="180px" Enabled="False"></asp:Button>

                                            <asp:Button ID="btn_show" TabIndex="7" OnClick="btn_show_Click" runat="server" Text="व्यवहाराच्या दुरुस्त्या पहा" CssClass="form_lbl"></asp:Button>
                                            <asp:Button ID="btnMainSave" TabIndex="4" OnClick="btnMainSave_Click" runat="server" Text="फेरफार साठवा" CssClass="form_lbl" ToolTip="साठवा" OnClientClick="return confirm_preview(click);"></asp:Button>
                                            <asp:Button ID="btnCancel712" OnClick="btnCancel712_Click" runat="server" Text="७/१२ बंद करणे" CssClass="form_lbl" ToolTip="७/१२  बंद करणे " Visible="False" OnClientClick="return confirm_preview(click);"></asp:Button>
                                            <%--  0809--%>
                                            <asp:Button ID="Button5" runat="server" Text="फेरफाराचा संपूर्ण तपशील पहा" OnClick="Button5_Click" CssClass="form_lbl" Visible="False" ToolTip="एक फेरफार अनेक सर्व्हे क्रमांक व्यवहाराचा तपशील दाखवा" Enabled="False" />

                                            <asp:Button ID="btnMulNextSurvey" runat="server" Text="पुढील सर्व्हे क्रमांक " Visible="false" OnClick="btnMulNextSurvey_Click" CssClass="form_lbl" />
                                            <%--  0809--%>



                                            <asp:Button ID="btn_Report_VI_View" runat="server" Text="फेरफार रजिस्टर उतारा" OnClick="btn_Report_VI_View_Click" CssClass="form_lbl" Enabled="False" />
                                            <asp:Button ID="btndealpre_multi" runat="server" Text="व्यवहारासंबधी माहिती भरा" OnClick="LinkButton5_Click" CssClass="form_lbl" Enabled="False" Visible="False" />
                                            <asp:Button ID="btn_Report_VI_View_multi" runat="server" Text="फेरफार रजिस्टर उतारा" OnClick="btn_Report_VI_View_Click" CssClass="form_lbl" Enabled="False" />
                                            <div class="clear_br"></div>
                                            <div class="row">
                                                <center>
                                                    <asp:Label ID="Label67" runat="server" CssClass="form_lbl" ForeColor="Red"></asp:Label>
                                                </center>
                                            </div>
                                            <h3></h3>
                                            <h3></h3>
                                            <h3></h3>
                                            <h3></h3>
                                            <h3></h3>
                                            <h3></h3>
                                            <h3></h3>
                                            <h3></h3>
                                            <h3></h3>
                                            <h3></h3>
                                            <h3></h3>
                                            <h3></h3>
                                        </h3>
                                    </center>
                                </asp:Panel>
                            </div>

                        </asp:View>


                        <asp:View ID="View3" runat="server">
                            &nbsp;<br />
                        </asp:View>
                        <asp:View ID="View4" runat="server">

                            <br />
                        </asp:View>
                        <%--  seema--%>

                        <asp:View ID="View5" runat="server">
                            <div id="divpopup_bhogvatdar" class="ontop"></div>
                            <center>

                                <asp:Panel ID="panelfirst" runat="server" CssClass="popupPnl_holder" BackColor="#EFEFEF">
                                    <br />
                                    <div>
                                        <div class="column_s_wid8">
                                            <asp:Label ID="lbl_error_area" runat="server" CssClass="form_lbl_red_s" Visible="False"></asp:Label>
                                        </div>
                                        <center>
                                            <asp:Label ID="Label88" runat="server" Text="भोगावटदारातील फेरफाराची माहिती" Font-Bold="true" CssClass="form_lblhead" Font-Underline="true"></asp:Label></center>
                                        <div class="clear_br">हक्क घेणारे हे, या सर्वे क्रमांकावरील अगोदर पासून खातेदार असल्यास घेणाऱ्याचे क्षेत्र हे घेणाऱ्याचा खात्यातील - नावासमोर दर्शविलेल्या क्षेत्रामध्ये समाविष्ट (ऍड) करावे. हे सर्व काम हक्क देणाऱ्यांची माहिती (सेलर ग्रीड) मधेच करावयाचे आहे. येथे हक्क घेणाऱ्यांची माहिती (बायर ग्रीड) मध्ये काहीही करावयाचे नाही. जे खातेदार फेरफारात भाग घेत आहेत, त्यांची नावे निवडुन, देणाऱ्याच्या शिल्लक व घेणाऱ्याच्या खरेदी क्षेत्राची योग्य ती दुरुस्ती करावी. अन्यथा हा फेरफार खरेदी टेम्प्लेट मधून घेता येईल याची नोंद घ्यावी.</div>
                                        <div class="clear_br"></div>
                                        <center>
                                            <asp:Button ID="btndenara" OnClick="btndenara_Click" runat="server" Text="हक्क देणाऱ्यांची माहिती" CssClass="form_lbl"></asp:Button>
                                            <asp:Button ID="btnghenara" OnClick="btnghenara_Click" runat="server" Text="हक्क घेणाऱ्यांची माहिती" CssClass="form_lbl" Enabled="false"></asp:Button>
                                            <asp:Button ID="btnBhogvatdarExit" OnClick="btnBhogvatdarExit_Click" runat="server" Text="माहिती साठवा" CssClass="form_lbl" ToolTip="माहिती साठवा" Enabled="false"></asp:Button>
                                            <asp:Button ID="btnbackbhog" OnClick="btnbackbhog_Click" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा"></asp:Button>
                                        </center>
                                        <div class="clear_br">&nbsp;</div>
                                    </div>
                                    <center>
                                        <asp:Label ID="lblmsg" runat="server" Font-Names="Sakal Marathi" Visible="false"></asp:Label></center>
                                </asp:Panel>
                            </center>
                            <%-- <cc1:ModalPopupExtender ID="ModalPopupExtender33" runat="server" BackgroundCssClass="modalBackground"
       DropShadow="false" PopupControlID="Panel51" TargetControlID="btnConfirmbgvt">
            </cc1:ModalPopupExtender>&nbsp;--%><%-- <div style="display:none">
                <asp:Button ID="btnConfirmbgvt" runat="server" Width="0px"/>
                </div>--%><center>
                    <asp:Panel ID="Panel51" runat="server" CssClass="popupPnl_holderhakkden" Visible="false" BackColor="#EFEFEF">
                        <br />

                        <%--seema11--%> <%--0409--%>
                        <div class="row">
                            <%--<DIV class="left_list"><asp:Label id="Label99" runat="server" Text="देणाऱ्याचे खाता क्रमांक" CssClass="form_lbl" Width="120px"></asp:Label> </DIV>--%>
                            <center>
                                <asp:Label ID="Label2" runat="server" Text="हक्क देणाऱ्यांची माहिती" CssClass="form_lblhead" Font-Bold="true"></asp:Label></center>
                        </div>
                        <hr />
                        <div style="float: left; margin-left: 1%; width: 43%">
                            <asp:TextBox ID="TextBox8" runat="server" CssClass="form_txt" Visible="False" Enabled="False" AutoPostBack="True"></asp:TextBox>
                        </div>
                        <div class="clear">
                            <asp:Button ID="btnOldBhogvatdarSearch" runat="server" Text="Search" CssClass="form_lbl" Visible="False" Enabled="False"></asp:Button>
                        </div>
                        <div class="row">
                            <div class="left_list">
                                <asp:Label ID="Label99" runat="server" Text="खाता क्रमांक" CssClass="form_lbl" Width="120px"></asp:Label>
                                <asp:ListBox ID="lstOldBhogvatdar1" runat="server" CssClass="lst_adj" Height="350px" Width="90px" ToolTip="जर खाता क्रमांक या फेरफारात नको असल्यास खाते क्रमांकावर क्लिक करा" OnSelectedIndexChanged="lstOldBhogvatdar1_SelectedIndexChanged1" AutoPostBack="True"></asp:ListBox>
                            </div>
                            <%--0409--%>

                            <div class="right_gridnew">
                                <asp:Panel ID="pnlOldBhogvatdar1" runat="server" CssClass="bhogvat_grdpnl" Height="350px" ScrollBars="Auto">
                                    <%--seema11--%>
                                    <asp:GridView ID="gdvOldBhogvatdar1" runat="server" BorderWidth="1px" CssClass="grid"
                                        BorderStyle="None" AutoGenerateColumns="False" CellSpacing="3" OnRowDataBound="gdvOldBhogvatdar1_RowDataBound"
                                        OnRowDeleting="gdvOldBhogvatdar1_RowDeleting" OnRowEditing="gdvOldBhogvatdar1_RowEditing1"
                                        OnSelectedIndexChanged="gdvOldBhogvatdar1_SelectedIndexChanged1" OnSelectedIndexChanging="gdvOldBhogvatdar1_SelectedIndexChanging1"
                                        TabIndex="1">
                                        <Columns>

                                            <asp:TemplateField><HeaderTemplate><asp:Label ID="lblnivda" runat="server" Text="निवडा" CssClass="form_lbl"></asp:Label><asp:CheckBox ID="chkeffect" runat="server" OnCheckedChanged="chkeffect_CheckedChanged" ToolTip="फेरफारात  सहभाग  घेणारे सर्व खातेदार निवडण्यासाठी  येथे निवडा करा."
                                                        AutoPostBack="True" /></HeaderTemplate><ItemTemplate><asp:CheckBox ID="chkselect" runat="server" ToolTip="<%# ((GridViewRow)Container).RowIndex %>" OnCheckedChanged="chkselect_CheckedChanged" /></ItemTemplate><ItemStyle Width="6%" /></asp:TemplateField>
                                            <asp:TemplateField><HeaderTemplate><asp:Label ID="lblkans" runat="server" Text="कंस करा" CssClass="form_lbl"></asp:Label><asp:CheckBox ID="ckhbracket" runat="server" OnCheckedChanged="ckhbracket_CheckedChanged" ToolTip="फेरफारात सहभाग घेणारे सर्व खातेदार कंस करण्यासाठी येथे कंस करा"
                                                        AutoPostBack="True" /></HeaderTemplate><ItemTemplate><asp:CheckBox ID="chkbrk" runat="server" ToolTip="<%# ((GridViewRow)Container).RowIndex %>" OnCheckedChanged="chkbrk_CheckedChanged"
                                                        AutoPostBack="True" /></ItemTemplate><ItemStyle Width="4%" /></asp:TemplateField>

                                            <asp:TemplateField><HeaderTemplate><asp:Label ID="lblkansadd" runat="server" Text="ऍड करा" CssClass="form_lbl"></asp:Label></HeaderTemplate><ItemTemplate><asp:CheckBox ID="chkadd1" runat="server" ToolTip="<%# ((GridViewRow)Container).RowIndex %>"
                                                        AutoPostBack="True" OnCheckedChanged="chkadd1_CheckedChanged" /></ItemTemplate><ItemStyle Width="4%" /></asp:TemplateField>

                                            <asp:TemplateField HeaderText="खाता. क्र"><ItemTemplate><asp:Label ID="lblColumn1" runat="server" Enabled="false" Text='<%# Eval("seller_khata_no") %>'
                                                        CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text1" runat="server" Enabled="false" Text='<%# Eval("seller_khata_no") %>'
                                                            Visible="false" CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="7%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="पहिले नाव"><ItemTemplate><script type="text/javascript">//<!--
                                                        var devExists = false; var devEditExists = false; var doctype = true; var formName = ""; var textAreaName = ""; var inputModeRadioName = ""; var textFieldArr = new Array(); var comments = new Array(); var commentDivs = new Array(); var rteArr = new Array(); var divRelativePos = false; var acEnabled = false; var dx = false;
                                                        //--></script><div id="rtDiv1"></div><asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                                        CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text2" runat="server" Text='<%# Eval("fname") %>' Visible="false"
                                                            CssClass="form_txt_85">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                        </asp:TextBox><script type="text/javascript">//<!--
                                                                          textFieldArr[textFieldArr.length] = "grd2text2"; devExists = true;
                                                                          //--></script><script type="text/javascript">                                                                          //<!--
                                                                          rtDiv = document.getElementById('rtDiv1');
                                                                          //--></script></ItemTemplate><ItemStyle Width="12%" HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="मधले   नाव        "><ItemTemplate><asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                                        CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text3" runat="server" Text='<%# Eval("mname") %>' Visible="false"
                                                            CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="12%" HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="शेवट्चे  नाव        "><ItemTemplate><asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                                        CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text4" runat="server" Text='<%# Eval("lname") %>' Visible="false"
                                                            CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="12%" HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="टोपण नाव           "><ItemTemplate><asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'
                                                        CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text5" runat="server" Text='<%# Eval("topan_name") %>' Visible="false"
                                                            CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="12%" HorizontalAlign="Center" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" शिल्लक क्षेत्र               "><ItemTemplate><asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("seller_area_tot") %>'
                                                        CssClass="form_lbl">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                    </asp:Label><asp:TextBox ID="grd2text6" runat="server" MaxLength="10" Text='<%# Eval("seller_area_tot") %>'
                                                        Visible="False" CssClass="form_txt_85" AutoPostBack="True" OnTextChanged="grd2text6_TextChanged"
                                                        ToolTip="<%#((GridViewRow)Container).RowIndex %>"></asp:TextBox></ItemTemplate><ItemStyle Width="7%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="आकारणी"><ItemTemplate><asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("na_assessment") %>'
                                                        CssClass="form_lbl">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                    </asp:Label><asp:TextBox ID="grd2text7" runat="server" MaxLength="10" Text='<%# Eval("na_assessment") %>' Visible="false"
                                                        CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="5%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="आणे              "><ItemTemplate><asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("anne") %>'
                                                        CssClass="form_lbl">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                    </asp:Label><asp:TextBox ID="grd2text8" runat="server" MaxLength="10" Text='<%# Eval("anne") %>' Visible="false"
                                                        CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="5%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" पै                 "><ItemTemplate><asp:Label ID="lblColumn9" runat="server" Enabled="true" Text='<%# Eval("pai") %>'
                                                        CssClass="form_lbl">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                    </asp:Label><asp:TextBox ID="grd2text9" runat="server" MaxLength="10" Text='<%# Eval("pai") %>' Visible="false"
                                                        CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="5%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="usrno " Visible="False"><ItemTemplate><asp:Label ID="lblColumn10" runat="server" Enabled="true" Text='<%# Eval("usrno") %>'
                                                        CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text10" runat="server" MaxLength="10" Text='<%# Eval("usrno") %>' Visible="true"
                                                            CssClass="form_txt_85"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" पोट. ख.                "><ItemTemplate><asp:Label ID="lblColumn11" runat="server" Enabled="true" Text='<%# Eval("potkharaba") %>'
                                                        CssClass="form_lbl">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                    </asp:Label><asp:TextBox ID="grd2text11" runat="server" MaxLength="10" Text='<%# Eval("potkharaba") %>' Visible="false"
                                                        CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="7%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" पोट. ख.                " Visible="False"><ItemTemplate><asp:Label ID="lblColumn13" runat="server" Enabled="true" Text='<%# Eval("tenure_code") %>'
                                                        CssClass="form_lbl">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                    </asp:Label><asp:TextBox ID="grd2text13" runat="server" MaxLength="10" Text='<%# Eval("tenure_code") %>' Visible="false"
                                                        CssClass="form_txt_85"></asp:TextBox></ItemTemplate></asp:TemplateField>

                                            <asp:TemplateField><ItemTemplate><asp:LinkButton ID="lnkselect" runat="server" CommandName="select" CssClass="form_lbl"
                                                        Enabled="true" Text="संपादन"></asp:LinkButton></ItemTemplate><ItemStyle Width="7%" /></asp:TemplateField>
                                        </Columns>
                                        <FooterStyle CssClass="gridfooter" />
                                        <PagerStyle CssClass="gridpager" />
                                        <SelectedRowStyle CssClass="gridselectdrow" />
                                        <HeaderStyle CssClass="gridheader" />
                                        <RowStyle CssClass="gridrow" />
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>

                        <div id="divkhata" class="ontop"></div>
                        <%--0809--%>
                        <asp:Panel ID="panelkhata" runat="server" CssClass="popupPnl_khata" BackColor="#EFEFEF" Visible="false">
                            <br />
                            <%--0809--%>
                            <asp:Label ID="lblkhata" runat="server" Text="खाता प्रकार" CssClass="form_lbl"></asp:Label>
                            <asp:DropDownList ID="khata_type" runat="server" Visible="False" OnSelectedIndexChanged="khata_type_SelectedIndexChanged" AutoPostBack="True" ToolTip="खाता प्रकार निवडा व साठवा करुन पुढे जा ">
                            </asp:DropDownList><div class="clear">
                                <br />
                            </div>
                            <asp:Button ID="btnkhataback" runat="server" Text="मागे जा"
                                CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnkhataback_Click"></asp:Button>
                        </asp:Panel>
                        <center>
                            <asp:Button ID="btnbackbgvt" OnClick="btnbackbgvt_Click" runat="server" Text="साठवा करुन पुढे जा" CssClass="form_lbl" ToolTip="साठवा करुन पुढे जा"></asp:Button>

                            <%--0409--%><asp:Button ID="btnbackbog" runat="server" Text="मागे जा"
                                CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnbackbog_Click1"></asp:Button>
                            <%--0409--%>
                        </center>
                    </asp:Panel>

                    <asp:Panel ID="GridPnl" runat="server" CssClass="itar_grdpnl">
                        <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" CssClass="grid"
                            TabIndex="1">
                            <Columns>
                                <asp:TemplateField HeaderText="दुरूस्त" ShowHeader="False"><EditItemTemplate><asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="True" CommandName="Update"
                                            Text="दुरूस्त" Width="50px"></asp:LinkButton>| <asp:LinkButton ID="LinkButton2" runat="server" CausesValidation="False" CommandName="Cancel"
                                            Text="रद्द करा"></asp:LinkButton></EditItemTemplate><FooterTemplate><asp:LinkButton ID="LinkButton3" runat="server" CausesValidation="False" CommandName="AddNew"
                                            Text="Add New"></asp:LinkButton></FooterTemplate><ItemTemplate><asp:LinkButton ID="LinkButton4" runat="server" CausesValidation="False" CommandName="Edit"
                                            Text="संपादन"></asp:LinkButton></ItemTemplate><ItemStyle Width="15%" /></asp:TemplateField>
                                <asp:TemplateField HeaderText="खाता. क्र"><ItemTemplate><asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("khata_no") %>'>
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                        </asp:Label><asp:TextBox ID="grd2text1" runat="server" CssClass="form_txt" Visible="false"></asp:TextBox></ItemTemplate><ItemStyle Width="15%" /></asp:TemplateField>
                                <asp:TemplateField HeaderText="ख़ाता प्रकार."><ItemTemplate><asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("buyer_khata_type") %>'
                                            Visible="true"></asp:Label><asp:DropDownList ID="grd2text2" runat="server" AppendDataBoundItems="True" AutoPostBack="true"
                                                CssClass="form_drptxt" Visible="false"><asp:ListItem>---निवडा--</asp:ListItem></asp:DropDownList></ItemTemplate><ItemStyle Width="25%" /></asp:TemplateField>
                                <asp:TemplateField HeaderText="Sr.no" Visible="False"><ItemTemplate><asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("usrno") %>' Visible="false">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                        </asp:Label><asp:TextBox ID="grd2text3" runat="server" CssClass="form_txt" Visible="false"></asp:TextBox></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                <asp:TemplateField HeaderText="नविन खातेदारचे नाव" Visible="False"><ItemTemplate><asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("buyer_name") %>' Visible="false">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                        </asp:Label><asp:TextBox ID="grd2text4" runat="server" CssClass="form_txt" Visible="false"></asp:TextBox></ItemTemplate><ItemStyle Width="35%" /></asp:TemplateField>
                                <asp:TemplateField HeaderText="नविन खातेदारचे नाव" Visible="False"><ItemTemplate><asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("fname") %>'>
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                        </asp:Label><asp:TextBox ID="grd2text5" runat="server" CssClass="form_txt" Visible="false"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                <asp:TemplateField HeaderText="नविन खातेदारचे नाव" Visible="False"><ItemTemplate><asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("mname") %>'>
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                        </asp:Label><asp:TextBox ID="grd2text6" runat="server" CssClass="form_txt" Visible="false"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                <asp:TemplateField HeaderText="नविन खातेदारचे नाव" Visible="False"><ItemTemplate><asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("lname") %>'>
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                        </asp:Label><asp:TextBox ID="grd2text7" runat="server" CssClass="form_txt" Visible="false"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                <asp:TemplateField HeaderText="नविन खातेदारचे नाव" Visible="False"><ItemTemplate><asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'>
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                        </asp:Label><asp:TextBox ID="grd2text8" runat="server" CssClass="form_txt" Visible="false"></asp:TextBox></ItemTemplate></asp:TemplateField>
                            </Columns>
                            <FooterStyle CssClass="gridpager" />
                            <PagerStyle CssClass="gridpager" />
                            <SelectedRowStyle CssClass="gridselectdrow" />
                            <HeaderStyle CssClass="gridheader" />
                        </asp:GridView>
                    </asp:Panel>
                    <br />


                    <asp:HiddenField ID="hfTextArea" runat="server" Value="0"></asp:HiddenField>
                    <asp:HiddenField ID="hfTextValue" runat="server" Value="0"></asp:HiddenField>
                    <div class="row">
                        <asp:Panel ID="pnlVarasPins" runat="server" Visible="false">
                            <center>
                                <asp:Label ID="Label98" runat="server" Text="खातेदाराच्या नवी असलेले एकूण सर्वे क्रमांक"
                                    CssClass="form_lbl_color_underline" EnableViewState="false"></asp:Label>
                                <br />
                                <asp:ListBox ID="lstPins" runat="server" CssClass="lst_pin"></asp:ListBox>
                            </center>
                        </asp:Panel>
                </center>
                            &nbsp;<br />

                            <br />
                            <asp:Panel ID="PanelGhenara" runat="server" CssClass="popupPnl_holderhakkden" Visible="false" BackColor="#EFEFEF">
                                <br />
                                <center>
                                    <asp:Label ID="Label3" runat="server" Text="हक्क घेणाऱ्यांची माहिती" CssClass="form_lblhead" Font-Bold="true"></asp:Label></center>


                                <%-- 0809--%>
                                <marquee direction="left" scrollamount="4" loop="true" width="100%" bgcolor="#EFEFEF">
<asp:Label id="lblMarquee" runat="server" Text="फेरफारात नविन खातेदार सहभाग घेणार असल्यास त्या खातेदारांचे गावात नविन खाते तयार करण्यासाठी, मेनूतील खातेदारांची माहिती या पर्यायातील -> नविन खाते तयार करणे पर्याय हा वापरावा." ForeColor="Red" Font-Bold="True" Font-Names="Sakal Marathi"></asp:Label><%-- 0809--%>
</marquee>
                                <hr />

                                <div class="row">
                                    <div style="float: left; margin-left: 1%; width: 100%; height: 58px">
                                        <asp:Label ID="lblKhata_no" runat="server" Text="खाता क्रमांक" CssClass="form_lbl"></asp:Label>
                                        <asp:TextBox ID="TextBox4" TabIndex="2" runat="server" CssClass="form_txt" Width="55px" MaxLength="10"></asp:TextBox>
                                        <asp:Button ID="btnNewBhogvatdarAdd" TabIndex="3" OnClick="btnNewBhogvatdarAdd_Click" runat="server" Text="खाते/नाव समाविष्ट करा" CssClass="form_lbl" ToolTip="खाता शोधा" OnClientClick="confirm_Search_khatano()"></asp:Button>
                                        <asp:Button ID="btnnewKhatedar" OnClick="btnnewKhatedar_Click" runat="server" Text="नविन खाते" CssClass="form_lbl" Visible="false"></asp:Button><asp:Label ID="Label89" runat="server" Text=" किंवा खातेदार शोधण्यासाठी नाव भरा : " CssClass="form_lbl"></asp:Label>
                                        <asp:TextBox ID="txtname1" TabIndex="2" runat="server" CssClass="form_txt" MaxLength="100"></asp:TextBox>
                                        <asp:Button ID="btnNewBhovatdarSearch" TabIndex="6" OnClick="btnNewBhovatdarSearch_Click" runat="server" Text="खातेदार शोधा" CssClass="form_lbl" ToolTip="खातेदार शोधा" OnClientClick="confirm_Search_khataname()"></asp:Button>
                                        <asp:DropDownList ID="ddlname" TabIndex="2" runat="server" OnSelectedIndexChanged="ddlname_SelectedIndexChanged" ToolTip="शोधलेले नाव ड्रॉपडाउन मध्ये निवडा" AutoPostBack="True" Width="300px">
                                        </asp:DropDownList>
                                    </div>

                                </div>
                                <div class="left_list">
                                    <asp:ListBox ID="lstNewBhogvatdar" TabIndex="5" runat="server" Width="90px" CssClass="lst_adj" Height="280px" OnSelectedIndexChanged="lstNewBhogvatdar_SelectedIndexChanged" AutoPostBack="True" ToolTip="जर खाता क्रमांक या फेरफारात नको असल्यास खाते क्रमांकावर क्लिक करा"></asp:ListBox>
                                </div>
                                <div class="right_grid">


                                    <asp:Panel ID="pnlgdvNewBhogvatdar" runat="server" CssClass="bhogvat_grdpnl" Height="280px" ScrollBars="Auto">
                                        <%--seema11--%>
                                        <asp:GridView ID="gdvNewBhogvatdar" runat="server" CssClass="हक्क घेणाऱ्यांची माहिती" BackColor="White"
                                            BorderWidth="1px" BorderStyle="None" AutoGenerateColumns="False" CellSpacing="3"
                                            OnSelectedIndexChanging="gdvNewBhogvatdar_SelectedIndexChanging1" OnSelectedIndexChanged="gdvNewBhogvatdar_SelectedIndexChanged1"
                                            OnRowEditing="gdvNewBhogvatdar_RowEditing" OnRowDeleting="gdvNewBhogvatdar_RowDeleting1"
                                            OnRowCancelingEdit="gdvNewBhogvatdar_RowCancelingEdit1" TabIndex="4">
                                            <Columns>

                                                <asp:TemplateField HeaderText="खाता. क्र"><ItemTemplate><asp:Label ID="lblColumn1" runat="server" Enabled="False" Text='<%# Eval("khata_no") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text1" runat="server" Enabled="false" MaxLength="10" Text='<%# Eval("khata_no") %>'
                                                                Visible="false" CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="7%" HorizontalAlign="Center" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="पहिले नाव"><ItemTemplate><script type="text/javascript">//<!--
                                                            var devExists = false; var devEditExists = false; var doctype = true; var formName = ""; var textAreaName = ""; var inputModeRadioName = ""; var textFieldArr = new Array(); var comments = new Array(); var commentDivs = new Array(); var rteArr = new Array(); var divRelativePos = false; var acEnabled = false; var dx = false;
                                                            //--></script><asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text2" runat="server" MaxLength="50" Text='<%# Eval("fname") %>' Visible="false"
                                                                CssClass="form_txt_85">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
                                                    &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                            </asp:TextBox><script type="text/javascript">//<!--
                                                                              textFieldArr[textFieldArr.length] = "grd2text2"; devExists = true;
                                                                              //--></script><%--<script src="Scripts/Photo.jpg" type="text/javascript"></script>--%><script type="text/javascript">                                                                              //<!--
                                                                              rtDiv = document.getElementById('rtDiv1');
                                                                              //--></script></ItemTemplate><ItemStyle Width="14%" HorizontalAlign="Center" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="मधले   नाव        "><ItemTemplate><asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text3" runat="server" MaxLength="50" Text='<%# Eval("mname") %>' Visible="false"
                                                                CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="14%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="शेवटचे  नाव        "><ItemTemplate><asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text4" runat="server" MaxLength="50" Text='<%# Eval("lname") %>' Visible="false"
                                                                CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="14%" HorizontalAlign="Center" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="टोपण  नाव           "><ItemTemplate><asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text5" runat="server" MaxLength="50" Text='<%# Eval("topan_name") %>' Visible="false"
                                                                CssClass="form_txt_85" OnTextChanged="grd2text5_TextChanged"></asp:TextBox></ItemTemplate><ItemStyle Width="13%" HorizontalAlign="Center" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="खरेदी क्षेत्र               "><ItemTemplate><asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("buyer_area_tot") %>'> 
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
                                                        </asp:Label><asp:TextBox ID="grd2text6" runat="server" MaxLength="10" Text='<%# Eval("buyer_area_tot") %>' Visible="false"
                                                            CssClass="form_txt_85" AutoPostBack="True" OnTextChanged="grd2text6_TextChanged1"
                                                            ToolTip="<%#((GridViewRow)Container).RowIndex %>"></asp:TextBox></ItemTemplate><ItemStyle Width="7%" HorizontalAlign="Center" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="आकारणी"><HeaderTemplate><asp:Button ID="btnakarni" runat="server" OnClick="btnakarni_Click" Text="आकारणी" /></HeaderTemplate><ItemTemplate><asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("na_assessment") %>'
                                                            CssClass="form_lbl">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
                                                    &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                        </asp:Label><asp:TextBox ID="grd2text7" onkeypress="IsDigitAndDecimal(this,event)" runat="server" MaxLength="10" Text='<%# Eval("na_assessment") %>' Visible="false"
                                                            CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="5%" HorizontalAlign="Center" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="आणे              "><ItemTemplate><asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("buyer_anne") %>'
                                                            CssClass="form_lbl">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
                                                    &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                        </asp:Label><asp:TextBox ID="grd2text8" runat="server" onkeypress="IsDigitAndDecimal(this,event)" MaxLength="10" Text='<%# Eval("buyer_anne") %>' Visible="false"
                                                            CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="5%" HorizontalAlign="Center" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="  पै                 "><ItemTemplate><asp:Label ID="lblColumn9" runat="server" onkeypress="IsDigitAndDecimal(this,event)" Enabled="true" Text='<%# Eval("buyer_pai") %>'
                                                            CssClass="form_lbl">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
                                                    &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                        </asp:Label><asp:TextBox ID="grd2text9" runat="server" MaxLength="10" Text='<%# Eval("buyer_pai") %>' Visible="false"
                                                            CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="6%" HorizontalAlign="Center" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText=" पोट. ख."><ItemTemplate><asp:Label ID="lblColumn10" runat="server" Enabled="true" Text='<%# Eval("buyer_pot") %>'
                                                            CssClass="form_lbl">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
                                                    &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                        </asp:Label><asp:TextBox ID="grd2text10" runat="server" MaxLength="10" Text='<%# Eval("buyer_pot") %>' Visible="false"
                                                            CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="6%" HorizontalAlign="Center" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="युजर नंबर"><ItemTemplate><asp:Label ID="lblColumn11" runat="server" Enabled="true" Text='<%# Eval("usrno") %>'
                                                            CssClass="form_lbl">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
                                                    &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                        </asp:Label><asp:TextBox ID="grd2text11" runat="server" MaxLength="10" Text='<%# Eval("usrno") %>' Visible="false"
                                                            CssClass="form_txt_85"></asp:TextBox></ItemTemplate><ItemStyle Width="3%" HorizontalAlign="Center" /></asp:TemplateField>
                                                <asp:CommandField ShowDeleteButton="True" Visible="False" ShowHeader="True" HeaderText="मिटवा"
                                                    DeleteText="नष्ट करा"></asp:CommandField>
                                                <asp:TemplateField><ItemTemplate><asp:LinkButton ID="lnkselect" runat="server" AutoPostBack="true" CommandName="select"
                                                            CssClass="form_lbl" Enabled="true" Text="संपादन"></asp:LinkButton></ItemTemplate><ItemStyle Width="6%" /></asp:TemplateField>
                                            </Columns>
                                            <FooterStyle CssClass="gridfooter" />
                                            <PagerStyle CssClass="gridpager" />
                                            <SelectedRowStyle CssClass="gridselectdrow" />
                                            <HeaderStyle CssClass="gridheader" />
                                            <RowStyle CssClass="gridrow" />
                                        </asp:GridView>
                                    </asp:Panel>
                                    &nbsp;<br />
                                    <center>
                                        <%-- <asp:Button ID="btncancelghenara" runat="server" Text="रद्द करा" CssClass="form_lbl" />--%>
                                        <asp:Button ID="btncancelghe" OnClick="btncancelghe_Click" runat="server" Text="साठवा करुन पुढे जा" CssClass="form_lbl" ToolTip="साठवा करुन पुढे जा"></asp:Button>
                                        <%--0409--%>
                                        <asp:Button ID="btnbackghe" runat="server" Text="मागे जा"
                                            CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnbackghe_Click"></asp:Button>
                                        <%--0409--%></center>
                                </div>
                            </asp:Panel>
                        </asp:View>
                        <%--seema--%>

                        <asp:View ID="view6" runat="server">
                            <div id="div_iter1" class="ontop">
                            </div>


                            <asp:Panel ID="panelnew" runat="server" CssClass="popupPnl_holder" BackColor="#EFEFEF" Visible="false">
                                <br />
                                <div>
                                    <div class="column_s_wid8">
                                        <asp:Label ID="Label106" runat="server" CssClass="form_lbl_red_s" Visible="False"></asp:Label>
                                    </div>
                                    <center>
                                        <asp:Label ID="Label107" runat="server" Text="इतर अधिकाराची माहिती" Font-Bold="true" CssClass="form_lblhead"></asp:Label></center>
                                    <div class="clear_br"></div>
                                    <center>



                                        <asp:Button ID="btnEtarHakkNondakami" OnClick="btnEtarHakkNondakami_Click" runat="server" Text="इतर अधिकारातील नोंदी कमी करणे" CssClass="form_lbl" ToolTip="इतर अधिकारातील नोंदी कमी करणे" ></asp:Button>
                                        <asp:Button ID="btnEtarHakkNonda" OnClick="btnEtarHakkNonda_Click" runat="server" Text="इतर हक्कात नविन नोंद" CssClass="form_lbl" ToolTip="इतर हक्कात नविन नोंद"
                                            ></asp:Button>


                                        <asp:Button ID="Button7" OnClick="btnbackbhog_Click" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा"></asp:Button>
                                    </center>
                                </div>
                            </asp:Panel>


                            <center>
                                <asp:Panel ID="Panel1" runat="server" CssClass="popupPnl_iter" Visible="false" BackColor="#EFEFEF">
                                    <br />
                                    <div>
                                        <center>

                                            <asp:Label ID="Label7" runat="server" Text="इतर अधिकारातील नोंदी कमी करणे" Font-Bold="true" CssClass="form_lblhead"></asp:Label>
                                        </center>
                                    </div>
                                    <hr />
                                    <%--<div class="row">
                            <div class="column_s_wid10">
                                <asp:Button ID="btnEtarHakkNonda" TabIndex="1" OnClick="btnEtarHakkNonda_Click" runat="server"
                                    Text="इतर हक्कात नविन नोंद" CssClass="form_lbl" ToolTip="इतर हक्कात नविन नोंद"
                                    ></asp:Button>
                            </div>
                        </div>--%>
                                    <div class="clear_br">
                                        <br />
                                    </div>

                                    <div class="row">
                                        <asp:Panel ID="pnlCheckbox" runat="server" Width="50%" Height="100px" ScrollBars="auto">
                                        <asp:CheckBoxList ID="CheckBoxList1" TabIndex="2" runat="server" CssClass="checkbox_face"
                                            RepeatDirection="Vertical" OnSelectedIndexChanged="CheckBoxList1_SelectedIndexChanged"
                                            AutoPostBack="True">
                                        </asp:CheckBoxList>
                                            </asp:Panel>
                                    </div>

                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="clear_br">
                                    </div>
                                    <div class="row">
                                        <div class="column_s_wid10">
                                            <asp:Label ID="Label6" runat="server" Text="फेरफार क्रमांक" CssClass="form_lbl"></asp:Label>
                                        </div>
                                        <div class="column_18perwomargin">
                                            <asp:TextBox ID="TextBox2" runat="server" CssClass="form_txt_160" ToolTip="कृपया फेरफार क्रमांक टाका"
                                                Enabled="False"></asp:TextBox>
                                        </div>
                                        <div class="column_18perwomargin">
                                            <asp:Label ID="Label4" runat="server" Text="इतर अधिकाराचे प्रकार" Width="180px" CssClass="form_lbl"
                                                ToolTip="इतर अधिकाराचा प्रकार"></asp:Label>
                                        </div>
                                        <div class="column_18perwomargin">
                                            <asp:DropDownList ID="ddlEtarHakkaType" runat="server" CssClass="form_txt_160"
                                                ToolTip="कृपया ईतर अधिकाराचा प्रकार निवडा " Enabled="False">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="column_s_wid10">
                                            <asp:Label ID="Label5" runat="server" Text="उपप्रकार" CssClass="form_lbl"></asp:Label>
                                        </div>
                                        <div class="column_18perwomargin">
                                            <asp:DropDownList ID="ddlEtarHakkaSubType" runat="server" CssClass="form_txt_160" ToolTip="कृपया ईतर अधिकाराचा उपप्रकार निवडा "
                                                Enabled="False">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                        <br />
                                    </div>

                                    <asp:Panel ID="pnlgdvEtarHakka" runat="server" BackColor="#EFEFEF" ScrollBars="Auto"
                                        Height="250px">
                                        <asp:GridView ID="gdvEtarHakka" runat="server" CssClass="grid" BorderWidth="1px"
                                            BorderStyle="None" AutoGenerateColumns="False" CellSpacing="3" TabIndex="3">
                                            <Columns>
                                                <asp:TemplateField HeaderText="कंस"><HeaderTemplate><asp:Label ID="lblkans" runat="server" Text="सर्व निवडा" CssClass="form_lbl"></asp:Label><asp:CheckBox ID="chkkans" runat="server" ToolTip="कंस करण्यासाठी सर्व निवडा"
                                                            AutoPostBack="True" OnCheckedChanged="chkkans_CheckedChanged" /></HeaderTemplate><ItemTemplate><asp:CheckBox ID="chkbrk" runat="server" /><asp:Label ID="lblyes" runat="server" Enabled="true" Visible="false" Text="YES" CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" HorizontalAlign="center" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="फेरफार क्रमांक"><ItemTemplate><asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text1" runat="server" Text='<%# Eval("mut_no") %>' Visible="false"
                                                                CssClass="form_txt"></asp:TextBox></ItemTemplate><ItemStyle Width="10%" HorizontalAlign="center" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="सर्व्हे क्रमांक"><ItemTemplate><asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grdpins" runat="server" Text='<%# Eval("pins") %>' Visible="false"
                                                                CssClass="form_txt"></asp:TextBox></ItemTemplate><ItemStyle Width="10%" HorizontalAlign="center" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="तपशील"><ItemTemplate><asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("tenant_name") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text2" runat="server" Text='<%# Eval("tenant_name") %>' CssClass="form_txt"
                                                                Visible="False"></asp:TextBox></ItemTemplate><ItemStyle Width="60%" HorizontalAlign="left" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="user" Visible="False"><ItemTemplate><asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("usrno") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text3" runat="server" Text='<%# Eval("usrno") %>' Visible="false"
                                                                CssClass="form_txt"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="drp1" Visible="False"><ItemTemplate><asp:Label ID="lblColumn4" runat="server" Visible="false" Enabled="true" Text='<%# Eval("other_rights_code") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text4" runat="server" Text='<%# Eval("other_rights_code") %>'
                                                                CssClass="form_txt" Visible="true"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="drp2" Visible="False"><ItemTemplate><asp:Label ID="lblColumn5" runat="server" Visible="false" Enabled="true" Text='<%# Eval("other_rights_sub_code") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text5" runat="server" Text='<%# Eval("other_rights_sub_code") %>'
                                                                CssClass="form_txt" Visible="true"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                            </Columns>
                                            <FooterStyle CssClass="gridfooter" />
                                            <PagerStyle CssClass="gridpager" />
                                            <SelectedRowStyle CssClass="gridselectdrow" />
                                            <HeaderStyle CssClass="gridheader" />
                                            <RowStyle CssClass="gridrow" />
                                        </asp:GridView>
                                    </asp:Panel>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <center>
                                        <asp:Button ID="btnEtarAdhikarOldExit" TabIndex="5" OnClick="btnEtarAdhikarOldExit_Click"
                                            runat="server" Text="माहिती साठवा" CssClass="form_lbl" ToolTip="माहिती साठवा"></asp:Button>
                                        <asp:Button ID="btnCancelor" runat="server" Text="रद्द करा" Visible="false" CssClass="form_lbl" OnClick="btnCancelor_Click"></asp:Button>
                                        <asp:Button ID="btnbackor" runat="server" Text="मागे जा" CssClass="form_lbl" OnClick="btnbackor_Click"></asp:Button>
                                    </center>
                                </asp:Panel>
                                <%-- seema13--%>
                            </center>

                        </asp:View>
                        <asp:View ID="view7" runat="server">
                            <center>
                                <div id="div_kul" class="ontop">
                                </div>
                                <asp:Panel ID="Panel3" runat="server" CssClass="popupPnl_kul22" Visible="false" BackColor="#EFEFEF">
                                    <div>
                                        <center>
                                            <br />

                                            <asp:Label ID="Label8" runat="server" Text="कुळातील नोंद कमी करणे " Font-Bold="true" CssClass="form_lblhead"></asp:Label>

                                        </center>
                                        <hr />
                                    </div>
                                    <br />
                                    <center>
                                        <asp:Button ID="btnKulNewNonda" TabIndex="1" OnClick="btnKulNewNonda_Click" runat="server"
                                            Text="कुळा मधे नविन नोंद" CssClass="form_lbl" ToolTip="कुळा मधे नविन नोंद" ></asp:Button>
                                    </center>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="column_s_wid10">
                                            <asp:Label ID="Label9" runat="server" Text="फेरफार क्रमांक" CssClass="form_lbl" Visible="false"></asp:Label>
                                        </div>
                                        <div class="column_20per_womargin">
                                            <asp:TextBox ID="TextBox3" runat="server" CssClass="form_txt" Visible="false" Enabled="False" MaxLength="10"></asp:TextBox>
                                        </div>
                                        <div class="column_s_wid10">
                                            <asp:Label ID="Label10" runat="server" Text="कुळाचे प्रकार" CssClass="form_lbl" Visible="false"></asp:Label>
                                        </div>
                                        <div class="column_womargin">
                                            <asp:DropDownList ID="ddlKulType" runat="server" CssClass="form_txt_160" Visible="false"
                                                AppendDataBoundItems="True" Enabled="False" AutoPostBack="True">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <asp:CheckBoxList ID="CheckBoxList2" TabIndex="2" runat="server" CssClass="checkbox_face"
                                            OnSelectedIndexChanged="CheckBoxList2_SelectedIndexChanged" AutoPostBack="True">
                                        </asp:CheckBoxList>
                                        <div class="column_face3">
                                            <asp:Panel ID="pnlgdvKul" runat="server" CssClass="itar_grdpnl" ScrollBars="auto">
                                                <asp:GridView ID="gdvKul" runat="server" CssClass="grid" BackColor="White" BorderWidth="1px"
                                                    BorderStyle="None" AutoGenerateColumns="False" OnRowDataBound="gdvKul_RowDataBound"
                                                    CellSpacing="3" TabIndex="3">
                                                    <RowStyle BackColor="White" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="कंस"><ItemTemplate><asp:CheckBox ID="chkbrk" runat="server" Checked="true" /><asp:Label ID="lblyes" runat="server" Enabled="true" Visible="false" Text="YES" CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle /></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="फेरफार क्रमांक"><ItemTemplate><asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                                                                    CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text1" runat="server" Text='<%# Eval("mut_no") %>' Visible="false" MaxLength="10"
                                                                        CssClass="form_txt"></asp:TextBox></ItemTemplate><ItemStyle /></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="तपशील"><ItemTemplate><asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("tenant_name") %>'
                                                                    CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text2" runat="server" Text='<%# Eval("tenant_name") %>' CssClass="form_txt"
                                                                        Visible="false"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                                        <asp:TemplateField HeaderText="user" Visible="False"><ItemTemplate><asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("usrno") %>'
                                                                    CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text3" runat="server" Text='<%# Eval("usrno") %>' Visible="false"
                                                                        CssClass="form_txt"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                                    </Columns>
                                                    <FooterStyle CssClass="gridfooter" />
                                                    <PagerStyle CssClass="gridpager" />
                                                    <SelectedRowStyle CssClass="gridselectdrow" />
                                                    <HeaderStyle CssClass="gridheader" />
                                                    <RowStyle CssClass="gridrow" />
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                    </div>
                                    <center>
                                        <asp:Button ID="btnKulNondaExit" TabIndex="5" OnClick="btnKulNondaExit_Click" runat="server"
                                            Text="माहिती साठवा" CssClass="form_lbl" ToolTip="माहिती साठवा"></asp:Button>
                                        <asp:Button ID="btnCancelkul" runat="server" Text="रद्द करा" Visible="false" CssClass="form_lbl"
                                            OnClick="btnCancelkul_Click"></asp:Button>
                                        <asp:Button ID="btnbackkul" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा"
                                            OnClick="btnbackkul_Click"></asp:Button></center>
                                    <br />
                                </asp:Panel>
                            </center>
                            <br />
                        </asp:View>

                        <asp:View ID="view8" runat="server">
                            &nbsp;<br />
                        </asp:View>


                        <asp:View ID="View9" runat="server">
                            <div id="div_iter" class="ontop">
                            </div>
                            <center>
                                <asp:Panel ID="Panel4" runat="server" CssClass="popupPnl_iter" Visible="false" BackColor="#EFEFEF">
                                    <br />
                                    <center>

                                        <asp:Label ID="Label91" runat="server" Text="इतर अधिकारात नविन नोंद करणे" Font-Bold="true" CssClass="form_lblhead"></asp:Label>
                                    </center>
                                    <hr />
                                    <div class="clear_br">
                                    </div>
                                    <div class="column_s_wid8">
                                        <asp:Button ID="btnEtarNewAdhikarEnable" TabIndex="1" OnClick="btnEtarNewAdhikarEnable_Click"
                                            runat="server" Text="समावेश" CssClass="form_lbl" ToolTip="समावेश"></asp:Button>&nbsp;
                                    </div>
                                    <div class="clear_br">
                                    </div>

                                    <div class="row">
                                        <div class="column_s_wid22p">
                                            <asp:Label ID="Label16" runat="server" Text="इतर अधिकाराचे प्रकार" CssClass="form_lbl"></asp:Label>
                                        </div>
                                        <div class="column_18perwomargin">
                                            <asp:DropDownList ID="ddlEtarNewAdhikar" TabIndex="2" runat="server" CssClass="form_txt_160"
                                                ToolTip="कृपया ईतर अधिकाराचा प्रकार निवडा " Enabled="False" AppendDataBoundItems="True"
                                                OnSelectedIndexChanged="ddlEtarNewAdhikar_SelectedIndexChanged" AutoPostBack="True">
                                                <asp:ListItem>---निवडा--</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="column_s_wid10">
                                            <asp:Label ID="Label17" runat="server" Text="उपप्रकार" CssClass="form_lbl"></asp:Label>
                                        </div>
                                        <div class="column_18perwomargin">
                                            <asp:DropDownList ID="ddlEtarNewSubAdhikar" TabIndex="3" runat="server" CssClass="form_txt_160"
                                                ToolTip="कृपया ईतर अधिकाराचा उपप्रकार निवडा " Enabled="False" AppendDataBoundItems="True">
                                                <asp:ListItem>---निवडा--</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                    </div>
                                    <center>
                                        <asp:RadioButton ID="rdbsingle" TabIndex="6" runat="server" Text="एक सर्व्हे क्र"
                                            CssClass="form_lbl" AutoPostBack="True" GroupName="Adhikar" OnCheckedChanged="rdbsingle_CheckedChanged"
                                            Checked="True" Visible="false"></asp:RadioButton>
                                        <asp:RadioButton ID="rdbmultiple" TabIndex="7" runat="server" Text="अनेक सर्व्हे क्र"
                                            CssClass="form_lbl" AutoPostBack="True" GroupName="Adhikar" OnCheckedChanged="rdbmultiple_CheckedChanged" Visible="false"></asp:RadioButton>
                                    </center>
                                    <div class="clear_br">
                                    </div>
                                    <div class="set_btn">
                                        <asp:Button ID="btnAddEtarNewAdhikar" TabIndex="4" OnClick="btnAddEtarNewAdhikar_Click"
                                            runat="server" Text="७/१२ वर इतर हक्कात दिसणारा तपशील" CssClass="form_lbl" ToolTip="७/१२ वर इतर हक्कात दिसणारा तपशील" Visible="False"></asp:Button>
                                    </div>
                                    <div class="clear_br">
                                    </div>
                                    <asp:Panel ID="pnlgdvEtarNewAdhikar" runat="server" CssClass="itar_grdpnl" ScrollBars="Auto"
                                        Height="300px">
                                        <asp:GridView ID="gdvEtarNewAdhikar" runat="server" CssClass="grid" BorderWidth="1px"
                                            BorderStyle="None" OnSelectedIndexChanging="gdvEtarNewAdhikar_SelectedIndexChanging"
                                            AutoGenerateColumns="False" CellSpacing="3" TabIndex="5">
                                            <Columns>
                                                <asp:CommandField ShowSelectButton="True" SelectText="नष्ट करा"></asp:CommandField>
                                                <asp:TemplateField HeaderText="फेरफार क्रमांक"><ItemTemplate><asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text1" Text='<%# Eval("mut_no") %>' runat="server" Visible="false"
                                                                CssClass="form_txt"></asp:TextBox></ItemTemplate><ItemStyle HorizontalAlign="Center" Width="10%" /></asp:TemplateField>
                                                  <asp:TemplateField HeaderText="ईतर हक्काचा Prakar"  Visible="false"><ItemTemplate><asp:Label ID="lblOtherRightCode" runat="server" Enabled="true" Text='<%# Eval("other_rights_code") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2textOtherRightsCode" Text='<%# Eval("other_rights_code") %>' runat="server" Visible="false"
                                                                CssClass="form_txt"></asp:TextBox></ItemTemplate><ItemStyle HorizontalAlign="Center" Width="10%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="ईतर हक्काचा up Prakar" Visible="false"><ItemTemplate><asp:Label ID="lblSubOtherRightCode" runat="server" Enabled="true" Text='<%# Eval("other_rights_sub_code") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2textOtherRightsSubCode" Text='<%# Eval("other_rights_sub_code") %>' runat="server" Visible="false"
                                                                CssClass="form_txt"></asp:TextBox></ItemTemplate><ItemStyle HorizontalAlign="Center" Width="10%" /></asp:TemplateField>

                                                 <asp:TemplateField HeaderText="ईतर हक्काचा प्रकार"><ItemTemplate><asp:Label ID="lblOtherRightName" runat="server" Enabled="true" Text='<%# Eval("other_rights_name") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2textOtherRightsName" Text='<%# Eval("other_rights_name") %>' runat="server" Visible="false"
                                                                CssClass="form_txt"></asp:TextBox></ItemTemplate><ItemStyle HorizontalAlign="Center" Width="10%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="ईतर हक्काचा उपप्रकार "><ItemTemplate><asp:Label ID="lblSubOtherRightName" runat="server" Enabled="true" Text='<%# Eval("other_rights_sub_name") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2textOtherRightsSubName" Text='<%# Eval("other_rights_sub_name") %>' runat="server" Visible="false"
                                                                CssClass="form_txt"></asp:TextBox></ItemTemplate><ItemStyle HorizontalAlign="Center" Width="10%" /></asp:TemplateField>

                                                <asp:TemplateField HeaderText=" ईतर हक्काचा  तपशील"><ItemTemplate><asp:Label ID="lblColumn2" runat="server" Visible="false" Enabled="true" Text='<%# Eval("tenant_name") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text2" runat="server" Text='<%# Eval("tenant_name") %>' CssClass="form_txt_95" MaxLength="500"
                                                                Visible="true" TextMode="MultiLine" Height="50px" Rows="5"></asp:TextBox></ItemTemplate><ItemStyle HorizontalAlign="Left" Width="65%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="क्षेत्र"><ItemTemplate><asp:Label ID="lblArea" runat="server" Visible="false" Enabled="true" Text='<%# Eval("buyer_area_tot") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="txtArea" runat="server" Text='<%# Eval("buyer_area_tot") %>' CssClass="form_txt" MaxLength="10"
                                                                Visible="true"></asp:TextBox></ItemTemplate><ItemStyle HorizontalAlign="Left" Width="5%" /><HeaderStyle Width="5%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="क्षेत्र एकक"><ItemTemplate><asp:DropDownList ID="drpAreaType" runat="server" Visible="true"><asp:ListItem Value="0">निवडा</asp:ListItem><asp:ListItem Value="1">हे.आर.चौ.मी</asp:ListItem><asp:ListItem Value="2">आर.चौ.मी</asp:ListItem></asp:DropDownList><asp:Label ID="lblAreaType" runat="server" Text='<%# Bind("area_unit") %>'></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Center" Width="12%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="drp1" Visible="False"><ItemTemplate><asp:Label ID="lblColumn3" runat="server" Visible="false" Enabled="true" Text='<%# Eval("other_rights_code") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text3" runat="server" Text='<%# Eval("other_rights_code") %>'
                                                                CssClass="form_txt" Visible="False"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="drp2" Visible="False"><ItemTemplate><asp:Label ID="lblColumn4" runat="server" Visible="false" Enabled="true" Text='<%# Eval("other_rights_sub_code") %>'
                                                            CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text4" runat="server" Text='<%# Eval("other_rights_sub_code") %>'
                                                                CssClass="form_txt" Visible="False"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                            </Columns>
                                            <FooterStyle CssClass="gridfooter" />
                                            <PagerStyle CssClass="gridpager" />
                                            <SelectedRowStyle CssClass="gridselectdrow" />
                                            <HeaderStyle CssClass="gridheader" />
                                            <RowStyle CssClass="gridrow" />
                                        </asp:GridView>
                                    </asp:Panel>
                                    <div class="clear_br">
                                    </div>
                                    <center>
                                        <asp:Button ID="btnEtarNewAdhikarExit" TabIndex="8" OnClick="btnEtarNewAdhikarExit_Click"
                                            runat="server" Text="माहिती साठवा" CssClass="form_lbl" ToolTip="माहिती साठवा"></asp:Button>
                                        <asp:Button ID="btnCancelOr2" OnClick="btnCancelOr2_Click" runat="server" Text="रद्द करा" Visible="false"
                                            CssClass="form_lbl"></asp:Button>
                                        <asp:Button ID="btnBackOr2" OnClick="btnBackOr2_Click" runat="server" Text="मागे जा"
                                            CssClass="form_lbl" ToolTip="मागे जा"></asp:Button></center>
                                </asp:Panel>
                                <%--seema13--%>
                            </center>
                            <br />
                        </asp:View>






                        <asp:View ID="View10" runat="server">

                            <div id="div_kul2" class="ontop"></div>
                            <center>
                                <asp:Panel ID="Panelkul" runat="server" CssClass="popupPnl_kul" Visible="false" BackColor="#EFEFEF">
                                    <br />
                                    <div>
                                        <center>
                                            <asp:Label ID="Label15" runat="server" Text=" कुळामधे नविन नोंद करणे" Font-Bold="true" CssClass="form_lblhead"></asp:Label></center>

                                        <div class="column_s_wid10">
                                            <asp:Button ID="btnNewKulShow" TabIndex="1" OnClick="btnNewKulShow_Click" runat="server" Text="नविन" CssClass="form_lbl" ToolTip="नविन"></asp:Button>
                                        </div>
                                        <div class="clear_br">
                                            <br />
                                        </div>
                                        <div class="row">
                                            <div class="column_margin10">
                                                <asp:Label ID="Label18" runat="server" Text="कुळाचे प्रकार :" Width="100px" CssClass="form_lbl"></asp:Label>
                                            </div>
                                            <div class="column_s_wid10">
                                                <asp:DropDownList ID="ddlNewKulType" TabIndex="2" runat="server" CssClass="form_drp_minwidth" ToolTip="कृपया कुळाचा प्रकार निवडा " AppendDataBoundItems="True" Enabled="False">
                                                    <asp:ListItem>---निवडा--</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="column_s_wid10">
                                                <asp:Button ID="btnNewKulSave" runat="server" Text="Save" CssClass="form_lbl" Visible="False"></asp:Button>
                                            </div>
                                            <div class="column_margin10">
                                                <asp:Button ID="btnNewKulAdd" TabIndex="3" OnClick="btnNewKulAdd_Click" runat="server" Text="नविन नोंद" CssClass="form_lbl" ToolTip="नविन नोंद" Visible="False"></asp:Button>
                                            </div>
                                        </div>
                                        <div class="clear_br">
                                            <br />
                                        </div>


                                        <asp:Panel ID="pnlgdvNewKul" runat="server" CssClass="faqpnl" ScrollBars="Auto" Height="300px">
                                            <asp:GridView ID="gdvNewKul" runat="server" CssClass="grid" BorderWidth="1px" BorderStyle="None"
                                                OnSelectedIndexChanging="gdvNewKul_SelectedIndexChanging" AutoGenerateColumns="False"
                                                CellSpacing="3" TabIndex="4">
                                                <RowStyle></RowStyle>
                                                <Columns>
                                                    <asp:TemplateField HeaderText="नष्ट करा"><ItemTemplate><asp:LinkButton ID="lnkselect" runat="server" AutoPostBack="true" CommandName="select"
                                                                CssClass="form_lbl" Text="नष्ट करा"></asp:LinkButton></ItemTemplate><ItemStyle HorizontalAlign="Center" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText="फेरफार क्रमांक"><ItemTemplate><asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                                                                CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text1" runat="server" Text='<%# Eval("mut_no") %>' Visible="false" MaxLength="10"
                                                                    CssClass="form_txt"></asp:TextBox></ItemTemplate><ItemStyle HorizontalAlign="Center" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText="कुळाचे नाव"><ItemTemplate><asp:Label ID="lblColumn2" runat="server" Visible="false" Enabled="true" Text='<%# Eval("m_kul") %>'
                                                                CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text2" runat="server" Text='<%# Eval("m_kul") %>' Visible="true" Width="500px" MaxLength="100"></asp:TextBox></ItemTemplate><ItemStyle HorizontalAlign="Left" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText=" खाता क्र" Visible="False"><ItemTemplate><asp:Label ID="lblColumn3" runat="server" Visible="false" Enabled="false" Text='<%# Eval("khata_no") %>'
                                                                CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text3" runat="server" Text='<%# Eval("khata_no") %>' Enabled="false" MaxLength="10"
                                                                    CssClass="form_txt" Visible="true"></asp:TextBox></ItemTemplate><ItemStyle></ItemStyle></asp:TemplateField>
                                                    <asp:TemplateField HeaderText=" क्षेत्र" Visible="False"><ItemTemplate><asp:Label ID="lblColumn4" runat="server" Visible="false" Enabled="true" Text='<%# Eval("m_area") %>'
                                                                CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text4" runat="server" Text='<%# Eval("m_area") %>' Enabled="false" MaxLength="10"
                                                                    CssClass="form_txt" Visible="true"></asp:TextBox></ItemTemplate><ItemStyle></ItemStyle></asp:TemplateField>
                                                    <asp:TemplateField HeaderText="खंड" Visible="False"><ItemTemplate><asp:Label ID="lblColumn5" runat="server" Visible="false" Enabled="true" Text='<%# Eval("m_brand") %>'
                                                                CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text5" runat="server" Text='<%# Eval("m_brand") %>' Enabled="false"
                                                                    CssClass="form_txt" Visible="true"></asp:TextBox></ItemTemplate><ItemStyle></ItemStyle></asp:TemplateField>
                                                    <asp:TemplateField HeaderText=" id" Visible="False"><ItemTemplate><asp:Label ID="lblColumn6" runat="server" Visible="false" Enabled="true" Text='<%# Eval("m_drpid") %>'
                                                                CssClass="form_lbl"></asp:Label><asp:TextBox ID="grd2text6" runat="server" Text='<%# Eval("m_drpid") %>' Visible="false"
                                                                    CssClass="form_txt"></asp:TextBox></ItemTemplate></asp:TemplateField>
                                                </Columns>
                                                <FooterStyle CssClass="gridfooter" />
                                                <PagerStyle CssClass="gridpager" />
                                                <SelectedRowStyle CssClass="gridselectdrow" />
                                                <HeaderStyle CssClass="gridheader" />
                                                <RowStyle CssClass="gridrow" />
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                    <br />
                                    <br />
                                    <center>
                                        <asp:Button ID="btnNewKulExit" TabIndex="5" OnClick="btnNewKulExit_Click" runat="server" Text="माहिती साठवा" CssClass="form_lbl" ToolTip="माहिती साठवा"></asp:Button>
                                        <asp:Button ID="btnCancelkul2" runat="server" Text="रद्द करा" CssClass="form_lbl" OnClick="btnCancelkul2_Click" Visible="false"></asp:Button>
                                        <asp:Button ID="btnbackkul2" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnbackkul2_Click"></asp:Button></center>
                                </asp:Panel>
                            </center>
                        </asp:View>
                        <asp:View ID="ViewMultipleAdhikar" runat="server">


                            <div id="div_multi" class="ontop"></div>

                            <asp:Panel ID="Panel11" runat="server" BackColor="#EFEFEF" CssClass="popupPnl_bhudarna_survey" Visible="false" ScrollBars="Auto">
                                <br />
                                <center>
                                    <asp:Label ID="lblname12" runat="server" Text="अनेक सर्व्हे क्रमांक" Font-Bold="true" CssClass="form_lblhead"></asp:Label></center>
                                <center>
                                    <asp:RadioButton ID="RdbtnHAM" runat="server" Checked="True" GroupName="Area" Text="हे. आर. चौ.मी."
                                        TabIndex="5" CssClass="form_lbl" Visible="false" /><asp:RadioButton ID="RdbtnAM" runat="server" GroupName="Area"
                                            Text="आर. चौ.मी." TabIndex="6" CssClass="form_lbl" Visible="false" /></center>
                                <hr>

                                <br />


                                <div class="row">
                                    <center>
                                        <asp:Label ID="Label62" runat="server" CssClass="form_lbl">सर्व्हे &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; क्र</asp:Label>


                                        &nbsp;&nbsp;&nbsp;&nbsp;
                            
                            
                                <asp:TextBox ID="txtAdhikarSurvey" runat="server" CausesValidation="True" CssClass="form_txt" MaxLength="20"
                                    TabIndex="1" ToolTip="कृपया सर्व्हे क्रमांक टाका"></asp:TextBox>


                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                           
                           
                                <asp:Button ID="btnAdhikarSearch" Text="शोधा" runat="server" OnClick="btnAdhikarSearch_Click" OnClientClick="return confirm_survey();"
                                    ToolTip="शोधा" TabIndex="2" CssClass="form_lbl" />
                                    </center>
                                </div>
                                <br />
                                <asp:Panel ID="pnlgrdMultipleAdhikar" runat="server" ScrollBars="vertical" CssClass="itar_grdpnl">
                                    <asp:Label ID="lblMulSurvey" runat="server" Text="सर्व्हे क्रमांक शोधा" Visible="False"></asp:Label>
                                    <asp:GridView ID="grdMultipleAdhikar" runat="server" AutoGenerateColumns="False"
                                        CssClass="grid" CellPadding="1" BorderStyle="None" BorderWidth="1px" CellSpacing="3"
                                        OnSelectedIndexChanging="grdMultipleAdhikar_SelectedIndexChanging" TabIndex="3">
                                        <Columns>
                                            <asp:TemplateField HeaderText="निवडा"><ItemTemplate><asp:LinkButton ID="lnkselect" runat="server" CommandName="select" Enabled="true"
                                                        CssClass="form_lbl" Text="निवडा"></asp:LinkButton></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="सर्व्हे क्रमांक"><ItemTemplate><asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                        </Columns>
                                        <FooterStyle CssClass="gridfooter" />
                                        <PagerStyle CssClass="gridpager" />
                                        <SelectedRowStyle CssClass="gridselectdrow" />
                                        <HeaderStyle CssClass="gridheader" />
                                        <RowStyle CssClass="gridrow" />
                                    </asp:GridView>
                                </asp:Panel>


                                <div class="clear_br">
                                    <br />
                                </div>


                                <asp:Panel ID="Panel12" runat="server" CssClass="itar_grdpnl" ScrollBars="Auto" Height="200px">
                                    <asp:Label ID="lblmulselect" runat="server" Text="निवडलेले सर्व्हे क्रमांक" Visible="False"></asp:Label>
                                    <asp:GridView ID="grdNewMultiAdhikar" runat="server" AutoGenerateColumns="False"
                                        OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging" BorderStyle="None"
                                        OnRowDeleting="grdNewMultiAdhikar_RowDeleting" TabIndex="4" CssClass="grid">
                                        <PagerStyle VerticalAlign="Top" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Select" Visible="False"><ItemTemplate><asp:LinkButton ID="lnkselect" runat="server" CommandName="select" Enabled="true"
                                                        CssClass="form_lbl" Text="Select"></asp:LinkButton></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="सर्व्हे क्रमांक"><ItemTemplate><asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                            <asp:CommandField ShowDeleteButton="True" DeleteText="नष्ट करा" />
                                        </Columns>
                                        <FooterStyle CssClass="gridfooter" />
                                        <PagerStyle CssClass="gridpager" />
                                        <SelectedRowStyle CssClass="gridselectdrow" />
                                        <HeaderStyle CssClass="gridheader" />
                                        <RowStyle CssClass="gridrow" />
                                    </asp:GridView>
                                    <div class="clear_br">
                                    </div>
                                </asp:Panel>

                                <center>
                                    <asp:Button ID="btnExitMultipleAdk" Text="माहिती साठवा" runat="server" OnClick="btnExitMultipleAdk_Click"
                                        ToolTip="माहिती साठवा" TabIndex="5" CssClass="form_lbl" />
                                    <asp:Button ID="btnCancelmult" runat="server" Text="रद्द करा" Visible="false" CssClass="form_lbl" OnClick="btnCancelmult_Click" />
                                    <asp:Button ID="btnbackmult" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnbackmult_Click"></asp:Button>
                                </center>
                            </asp:Panel>

                        </asp:View>

                        <asp:View ID="View1" runat="server">
                            <div class="all_pnl">

                                <center>
                                    <asp:Label ID="Label95" runat="server" Text="सर्व्हे क्रमांक बदलणे" Font-Bold="True" CssClass="form_lblhead"></asp:Label></center>
                                <div></div>
                                <div class="row">
                                    <div class="column_s_wid6">
                                        <asp:Label ID="Label70" runat="server" CssClass="form_lbl">सर्व्हे क्र</asp:Label>
                                    </div>
                                    <div class="column_womargin10">
                                        <asp:TextBox ID="txtsurveyPin" TabIndex="1" runat="server" CssClass="form_txt" ToolTip="कृपया सर्व्हे क्रमांक टाका" CausesValidation="True"></asp:TextBox>
                                    </div>
                                    <div class="column_margin18p">
                                        <asp:Button ID="ImageButton2" TabIndex="2" OnClick="btnSurveyPinSearch_Click" runat="server" Text="शोधा" CssClass="form_lbl" ToolTip="शोधा" OnClientClick="return confirm_surveychange();"></asp:Button>
                                        <asp:Button ID="btnCharacterSearch1" TabIndex="17" OnClick="btnCharacterSearch1_Click" runat="server" Text="अक्षरी ७/१२ " CssClass="form_lbl" ToolTip="अक्षरी सर्व्हे क्रमांक शोधा" Visible="False" OnClientClick="return confirm_surveychange();"></asp:Button>
                                    </div>
                                </div>
                                <div class="clear_br"></div>

                                <asp:Panel ID="pnlgdvMultipleSearch" runat="server" CssClass="itar_grdpnl" ScrollBars="vertical">
                                    <asp:GridView ID="gdvMultipleSearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
                                        CssClass="grid" BorderStyle="None" BorderWidth="1px" CellSpacing="3" OnSelectedIndexChanging="gdvMultipleSearch_SelectedIndexChanging" TabIndex="3">
                                        <Columns>
                                            <asp:TemplateField HeaderText="निवडा"><ItemTemplate><asp:LinkButton ID="lnkselect" runat="server" CommandName="select" Enabled="true"
                                                        Text="निवडा" CssClass="form_lbl"></asp:LinkButton></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText="सर्व्हे क्रमांक"><ItemTemplate><asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                            <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                                        CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="10%" /></asp:TemplateField>
                                        </Columns>
                                        <FooterStyle CssClass="gridfooter" />
                                        <PagerStyle CssClass="gridpager" />
                                        <SelectedRowStyle CssClass="gridselectdrow" />
                                        <HeaderStyle CssClass="gridheader" />
                                        <RowStyle CssClass="gridrow" />
                                    </asp:GridView>

                                </asp:Panel>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="halfpartition">
                                        &nbsp;
                    
                     <div class="row">
                         <div class="column_margin1">
                             <asp:Label ID="Label96" runat="server" Text="मुळ सर्व्हे क्रमांक" CssClass="form_lbl_B" Visible="false"></asp:Label>
                         </div>
                     </div>
                                        <asp:Panel ID="pnlMultiSurvey" runat="server" CssClass="itar_grdpnl" ScrollBars="Vertical">
                                            <asp:GridView ID="gdvMultipleSurveyPin" runat="server" AutoGenerateColumns="False"
                                                CellPadding="1" CssClass="grid" BorderStyle="None" BorderWidth="1px" CellSpacing="3"
                                                OnRowDeleting="gdvMultipleSurveyPin_RowDeleting" TabIndex="4">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select" Visible="False"><ItemTemplate><asp:LinkButton ID="lnkselect" runat="server" CommandName="select" Enabled="true"
                                                                CssClass="form_lbl" Text="Select"></asp:LinkButton></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText="सर्व्हे क्रमांक"><ItemTemplate><asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                                                                CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                                                CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                                                CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                                                CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                                                CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                                                CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                                                CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                                                CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                                    <asp:TemplateField HeaderText=" "><ItemTemplate><asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                                                CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                                    <asp:CommandField HeaderText=" " ShowDeleteButton="True"><ItemStyle Width="10%" /></asp:CommandField>
                                                </Columns>
                                                <FooterStyle CssClass="gridfooter" />
                                                <PagerStyle CssClass="gridpager" />
                                                <SelectedRowStyle CssClass="gridselectdrow" />
                                                <HeaderStyle CssClass="gridheader" />
                                                <RowStyle CssClass="gridrow" />
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                    <div class="clear_br"></div>
                                    <div class="row">
                                        <div class="column_margin1">
                                            <asp:Label ID="Label97" runat="server" Text="नविन बदलेला सर्व्हे क्रमांक" Visible="false" CssClass="form_lbl_B"></asp:Label>
                                        </div>
                                    </div>
                                    <asp:Panel ID="pnlEditMultipin" runat="server" CssClass="itar_grdpnl" ScrollBars="vertical">
                                        <asp:GridView ID="gdvnewMultiplePin" runat="server" AutoGenerateColumns="False" CellPadding="1"
                                            OnRowCancelingEdit="gdvnewMultiplePin_RowCancelingEdit" OnRowEditing="gdvnewMultiplePin_RowEditing"
                                            OnRowUpdating="gdvnewMultiplePin_RowUpdating" CssClass="grid" BorderStyle="None"
                                            BorderWidth="1px" CellSpacing="3" OnRowDeleting="gdvnewMultiplePin_RowDeleting" TabIndex="5">
                                            <Columns>
                                                <asp:TemplateField HeaderText=" "><EditItemTemplate><asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="True" CommandName="Update"
                                                            CssClass="form_lbl" Text="Update"></asp:LinkButton><asp:LinkButton ID="LinkButton2" runat="server" CausesValidation="False" CommandName="Cancel"
                                                                CssClass="form_lbl" Text="Cancel"></asp:LinkButton></EditItemTemplate><FooterTemplate><asp:LinkButton ID="LinkButton3" runat="server" CausesValidation="False" CommandName="New"
                                                            CssClass="form_lbl" Text="New"></asp:LinkButton></FooterTemplate><ItemTemplate><asp:LinkButton ID="LinkButton4" runat="server" CausesValidation="False" CommandName="Edit"
                                                            CssClass="form_lbl" Text="संपादन"></asp:LinkButton></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>
                                                <asp:TemplateField HeaderText="सर्व्हे क्रमांक"><EditItemTemplate><asp:TextBox ID="txtPin" runat="server" Text='<%# Bind("pin") %>' CssClass="form_txt_85" AutoPostBack="True"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtPin" runat="server" ControlToValidate="txtPin" CssClass="form_lbl" ErrorMessage="Enter Pin" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="RegularExpressionValidatorpin" runat="server" ControlToValidate="txtPin" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" /><cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtenderPin" runat="server" TargetControlID="RegularExpressionValidatorpin"></cc1:ValidatorCalloutExtender></EditItemTemplate><FooterTemplate>
                                                    <edititemtemplate></edititemtemplate><asp:TextBox ID="txtNewPin" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox><asp:RequiredFieldValidator ID="rfvtxtNewPin" runat="server" ControlToValidate="txtNewPin" CssClass="form_lbl" Enabled="false" ErrorMessage="Enter Pin" Display="Dynamic">
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160; 
                                                        &#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;&#160;
                                                    </asp:RequiredFieldValidator></FooterTemplate><ItemTemplate><asp:Label ID="lblSurveyPin" runat="server" Text='<%# Bind("pin") %>' CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>

                                                <asp:TemplateField HeaderText=" "><EditItemTemplate><asp:TextBox ID="txtPin1" runat="server" Text='<%# Bind("pin1") %>' CssClass="form_txt_85"></asp:TextBox><asp:RegularExpressionValidator ID="RegularExpressionValidatorpin1" runat="server" ControlToValidate="txtPin1" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" /><cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server" TargetControlID="RegularExpressionValidatorpin1"></cc1:ValidatorCalloutExtender></EditItemTemplate><FooterTemplate><edititemtemplate></edititemtemplate><asp:TextBox ID="txtNewPin1" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate><ItemTemplate>
                                                    <asp:Label ID="lblSurveyPin1" runat="server" Text='<%# Bind("pin1") %>' CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>


                                                <asp:TemplateField HeaderText=" "><EditItemTemplate><asp:TextBox ID="txtPin2" runat="server" Text='<%# Bind("pin2") %>' CssClass="form_txt_85"></asp:TextBox><asp:RegularExpressionValidator ID="RegularExpressionValidatorpin2" runat="server" ControlToValidate="txtPin1" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" /><cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="server" TargetControlID="RegularExpressionValidatorpin2"></cc1:ValidatorCalloutExtender></EditItemTemplate><FooterTemplate><edititemtemplate></edititemtemplate><asp:TextBox ID="txtNewPin2" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate><ItemTemplate>
                                                    <asp:Label ID="lblSurveyPin2" runat="server" Text='<%# Bind("pin2") %>' CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>

                                                <asp:TemplateField HeaderText=" "><EditItemTemplate><asp:TextBox ID="txtPin3" runat="server" Text='<%# Bind("pin3") %>' CssClass="form_txt_85"></asp:TextBox><asp:RegularExpressionValidator ID="RegularExpressionValidatorpin3" runat="server" ControlToValidate="txtPin2" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" /><cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender3" runat="server" TargetControlID="RegularExpressionValidatorpin3"></cc1:ValidatorCalloutExtender></EditItemTemplate><FooterTemplate><edititemtemplate></edititemtemplate><asp:TextBox ID="txtNewPin3" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate><ItemTemplate>
                                                    <asp:Label ID="lblSurveyPin3" runat="server" Text='<%# Bind("pin3") %>' CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>

                                                <asp:TemplateField HeaderText=" "><EditItemTemplate><asp:TextBox ID="txtPin4" runat="server" Text='<%# Bind("pin4") %>' CssClass="form_txt_85"></asp:TextBox><asp:RegularExpressionValidator ID="RegularExpressionValidatorpin4" runat="server" ControlToValidate="txtPin4" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" /><cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender5" runat="server" TargetControlID="RegularExpressionValidatorpin4"></cc1:ValidatorCalloutExtender></EditItemTemplate><FooterTemplate><edititemtemplate></edititemtemplate><asp:TextBox ID="txtNewPin4" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate><ItemTemplate>
                                                    <asp:Label ID="lblSurveyPin4" runat="server" Text='<%# Bind("pin4") %>' CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>

                                                <asp:TemplateField HeaderText=" "><EditItemTemplate><asp:TextBox ID="txtPin5" runat="server" Text='<%# Bind("pin5") %>' CssClass="form_txt_85"></asp:TextBox><asp:RegularExpressionValidator ID="RegularExpressionValidatorpin5" runat="server" ControlToValidate="txtPin5" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" /><cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender6" runat="server" TargetControlID="RegularExpressionValidatorpin5"></cc1:ValidatorCalloutExtender></EditItemTemplate><FooterTemplate><edititemtemplate></edititemtemplate><asp:TextBox ID="txtNewPin5" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate><ItemTemplate>
                                                    <asp:Label ID="lblSurveyPin5" runat="server" Text='<%# Bind("pin5") %>' CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>

                                                <asp:TemplateField HeaderText=" "><EditItemTemplate><asp:TextBox ID="txtPin6" runat="server" Text='<%# Bind("pin6") %>' CssClass="form_txt_85"></asp:TextBox><asp:RegularExpressionValidator ID="RegularExpressionValidatorpin6" runat="server" ControlToValidate="txtPin6" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" /><cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender7" runat="server" TargetControlID="RegularExpressionValidatorpin6"></cc1:ValidatorCalloutExtender></EditItemTemplate><FooterTemplate><edititemtemplate></edititemtemplate><asp:TextBox ID="txtNewPin6" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate><ItemTemplate>
                                                    <asp:Label ID="lblSurveyPin6" runat="server" Text='<%# Bind("pin6") %>' CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>

                                                <asp:TemplateField HeaderText=" "><EditItemTemplate><asp:TextBox ID="txtPin7" runat="server" Text='<%# Bind("pin7") %>' CssClass="form_txt_85"></asp:TextBox><asp:RegularExpressionValidator ID="RegularExpressionValidatorpin7" runat="server" ControlToValidate="txtPin7" ForeColor = "Red"  dispal="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%/.+-]*$" ErrorMessage="*कृपया फक्त अंक किंवा अक्षरे भरा." Visible="True" /><cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender8" runat="server" TargetControlID="RegularExpressionValidatorpin7"></cc1:ValidatorCalloutExtender></EditItemTemplate><FooterTemplate><edititemtemplate></edititemtemplate><asp:TextBox ID="txtNewPin7" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate><ItemTemplate>
                                                    <asp:Label ID="lblSurveyPin7" runat="server" Text='<%# Bind("pin7") %>' CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>

                                                <asp:TemplateField HeaderText=" "><EditItemTemplate><asp:TextBox ID="txtPin8" runat="server" Text='<%# Bind("pin8") %>' CssClass="form_txt_85"></asp:TextBox><asp:RegularExpressionValidator ID="RegularExpressionValidatorpin8" runat="server" ControlToValidate="txtPin8" ForeColor = "Red"  dispaly="None" ValidationExpression="[^'^<~!?\\\@#$_&>*;%.+-]*$"     ErrorMessage="*कृपया फक्त अंक अक्षरे किंवा  / भरा." Visible="True" /><cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender9" runat="server" TargetControlID="RegularExpressionValidatorpin8"></cc1:ValidatorCalloutExtender></EditItemTemplate><FooterTemplate><edititemtemplate></edititemtemplate><asp:TextBox ID="txtNewPin8" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox></FooterTemplate><ItemTemplate>
                                                    <asp:Label ID="lblSurveyPin8" runat="server" Text='<%# Bind("pin8") %>' CssClass="form_lbl"></asp:Label></ItemTemplate><ItemStyle Width="9%" /></asp:TemplateField>

                                                <asp:CommandField HeaderText=" " ShowDeleteButton="True"><ItemStyle Width="10%" /></asp:CommandField>
                                            </Columns>
                                            <FooterStyle CssClass="gridfooter" />
                                            <PagerStyle CssClass="gridpager" />
                                            <SelectedRowStyle CssClass="gridselectdrow" />
                                            <HeaderStyle CssClass="gridheader" />
                                            <RowStyle CssClass="gridrow" />
                                        </asp:GridView>

                                         
                                    </asp:Panel>
                                </div>
                                <div class="clear">
                                    <br />
                                </div>
                                <center>
                                    <asp:Button ID="btnExitMultiplePin" TabIndex="6" OnClick="btnExitMultiplePin_Click" runat="server" Text="माहिती साठवा" CssClass="form_lbl" ToolTip="माहिती साठवा"></asp:Button></center>

                                

                            </div>
                            <br />
                        </asp:View>



                    </asp:MultiView>
                    <cc1:ModalPopupExtender ID="ModalPopupExtenderVI" runat="server" TargetControlID="btnConfirm_VI" PopupControlID="PanelVI" BackgroundCssClass="modalBackground" DropShadow="false" BehaviorID="ModalPopBehavior">
                    </cc1:ModalPopupExtender>

                    <div style="display: none">
                        <asp:Button ID="btnConfirm_VI" runat="server" Width="0px"></asp:Button>
                    </div>
                    <br />
                    <asp:Panel Style="display: none" ID="PanelVI" runat="server" CssClass="clspanel" Height="500px" Width="1021px" BackColor="#EFEFEF" ScrollBars="Auto" div>
                        <br />
                        <center>
                            <asp:Label ID="lblDeal" runat="server" Text="व्यवहाराचा तपशिल" Font-Bold="True" Font-Size="X-Large" Font-Underline="True" ForeColor="Fuchsia"></asp:Label>
                        </center>
                        <br />
                        &nbsp; &nbsp;&nbsp; &nbsp; &nbsp;&nbsp;
                        <asp:Label ID="lblDealDetails" runat="server" ForeColor="Blue" Font-Size="Larger" Font-Bold="True"></asp:Label>
                        <br />
                        <center>
                            <asp:TextBox ID="lstboxDeal" TabIndex="21" runat="server" Height="212px" Width="92%" ForeColor="Blue" Visible="False" TextMode="MultiLine" Font-Size="Larger" Font-Bold="True" Enabled="true"></asp:TextBox>
                        </center>
                        <center>&nbsp;</center>
                        <center>
                            <asp:Label ID="Label108" runat="server" Text="व्यवहारासंबधी अतिरिक्त माहिती भरावयाची असल्यास खाली भरा." ToolTip="व्यवहारासंबधी अतिरिक्त माहिती भरावयाची असल्यास खाली भरा." Font-Bold="True" Font-Size="X-Large" Font-Underline="True" ForeColor="Fuchsia"></asp:Label></centre>
                <center>
                    <br />
                    <asp:TextBox ID="txtaddDeal" runat="server" EnableViewState="false" ForeColor="Blue" Visible="False" TextMode="MultiLine" Font-Size="Larger" Font-Bold="True" Width="92%" ToolTip="व्यवहारासंबधी अतिरिक्त माहिती भरावयाची असल्यास येथे लिहा."></asp:TextBox></center>
                            <br />
                            <asp:Label ID="lblmarmag" runat="server" Text="फेरफाराच्या तपशिलाची अतिरिक्त माहिती भरण्यासाठी &quot;फेरफाराचा संपूर्ण तपशील पहा &quot; या पर्यायाचा वापर करावा. " ForeColor="Red" Font-Size="Large"></asp:Label><br />
                            <asp:Button ID="btnback_VI" OnClick="btnback_VI_Click" runat="server" Text="साठवा" CssClass="form_lbl" ToolTip="साठवा"></asp:Button>
                            <asp:Button ID="btnbackdeal" OnClick="btnbackdeal_Click" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा"></asp:Button>
                            &nbsp;</center>

                        <center>&nbsp;</center>
                    </asp:Panel>
                    <div style="width: 100%" class="row">
                        &nbsp;
            <asp:TextBox ID="lstboxDealNew" TabIndex="21" runat="server" Height="121px" Width="48%" ForeColor="#1573D4" Visible="False" TextMode="MultiLine"></asp:TextBox>
                        <br />

                    </div>
                    <center>
                        <div id="divpopup_area" class="ontop"></div>
                        <asp:Panel ID="Panel41" runat="server" CssClass="popupPnl_holderhakkden" Visible="False" BackColor="#EFEFEF">
                            <br />
                            <center>
                                <asp:Label ID="Label19" runat="server" Text="क्षेत्रातील फेरफार" Font-Bold="true" CssClass="form_lblhead"></asp:Label></center>
                            <hr />
                            <div class="row">
                                <div class="column" align="right">
                                    <asp:Label ID="Label86" runat="server" Text="क्षेत्राचे एकक निवडा" CssClass="form_lbl"></asp:Label>
                                </div>
                                <div class="column_large" align="left">
                                    <asp:RadioButtonList ID="RadioButtonList1" runat="server" CssClass="form_lbl" Height="1px" Enabled="False" RepeatDirection="horizontal">
                                        <asp:ListItem Value="0">आर.चौ.मी</asp:ListItem>
                                        <asp:ListItem Selected="True" Value="1">हे.आर.चौ.मी</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                            <div class="clear_br"></div>
                            <div class="row">
                                <div class="column_s_wid6"></div>
                                <!-- <script language="javascript" type="text/javascript">Blink('prem_hint');</script>-->
                                <div class="column_margin10_adj">
                                    <asp:Label ID="lblmut_no2" runat="server" CssClass="form_lbl" Visible="False">फेरफार क्रमांक</asp:Label>
                                </div>
                                <div class="column_womargin">
                                    <asp:TextBox ID="txtmut_no2" runat="server" CssClass="form_txt" Visible="False"></asp:TextBox>
                                </div>
                            </div>
                            <div class="clear_br"></div>
                            <div class="partition">
                                <center>
                                    <asp:Label ID="Label33" runat="server" Text="<u> मुळ ७/१२ वरिल क्षेत्र </u>" CssClass="form_b_color"></asp:Label>
                                </center>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label47" runat="server" Text="जिरायत" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea1" runat="server" CssClass="form_txt_xs" Enabled="False" MaxLength="10">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label56" runat="server" Text="जुडी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea10" runat="server" CssClass="form_txt_xs" Enabled="False" MaxLength="10">0.0000</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label48" runat="server" Text="बागायत" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea2" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label54" runat="server" Text=" पो.ख. वर्ग-१" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea8" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.0000</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label49" runat="server" Text="तरी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea3" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label55" runat="server" Text=" पो.ख. वर्ग-२" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea9" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.0000</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label50" runat="server" Text="वरकस" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea4" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label53" runat="server" Text="आकारणी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea7" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.00</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label51" runat="server" Text="इतर" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea5" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label57" runat="server" Text=" एन. ए .क्षेत्र" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea11" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label52" runat="server" Text=" एकुण लागवड योग्य" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea6" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False"></asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label58" runat="server" Text="आकारणी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea12" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False">0.00</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">&nbsp;</div>
                                    <div class="column_womargin">&nbsp;</div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label59" runat="server" Text="फेरफार क्र" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtoldArea13" runat="server" MaxLength="10" CssClass="form_txt_xs" Enabled="False"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="partition">
                                <%--class="partition"--%><center>
                                    <asp:Label ID="Label60" runat="server" Text="<u> क्षेत्रात होणारे बदल </u>" CssClass="form_b_color"></asp:Label>
                                </center>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label34" runat="server" Text="जिरायत" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea1" TabIndex="1" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="जिरायत क्षेत्र टाका" CausesValidation="True">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label43" runat="server" Text="जुडी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea10" TabIndex="9" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="कृपया जुडी टाका">0.0000</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label35" runat="server" Text="बागायत" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea2" TabIndex="2" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="बागायत क्षेत्र टाका" CausesValidation="True">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label41" runat="server" Text=" पो.ख. वर्ग-१" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea8" TabIndex="7" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="कृपया पो.ख. वर्ग-१ टाका">0.0000</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label36" runat="server" Text="तरी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea3" TabIndex="3" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="तरी क्षेत्र टाका">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label42" runat="server" Text=" पो.ख. वर्ग-२" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea9" TabIndex="8" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="कृपया  पो.ख. वर्ग-२ टाका">0.0000</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label37" runat="server" Text="वरकस " CssClass="form_lbl" ToolTip="वरकस क्षेत्र टाका"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea4" TabIndex="4" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="क्षेत्र टाका">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label40" runat="server" Text="आकारणी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea7" TabIndex="6" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="कृपया आकारणी टाका">0.00</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label38" runat="server" Text="इतर" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea5" TabIndex="5" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="ईतर क्षेत्र टाका" AutoPostBack="True">0.0000</asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label44" runat="server" Text=" एन. ए .क्षेत्र" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea11" TabIndex="10" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="कृपया  एन. ए .क्षेत्र टाका" CausesValidation="True" AutoPostBack="True">0</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label39" runat="server" Text=" एकुण लागवड योग्य" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea6" TabIndex="5" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False" CausesValidation="True"></asp:TextBox>
                                    </div>
                                    <div class="column_20per">
                                        <asp:Label ID="Label45" runat="server" Text="आकारणी" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea12" TabIndex="11" runat="server" CssClass="form_txt_xs" MaxLength="10" ToolTip="कृपया आकारणी टाका" AutoPostBack="True">0.00</asp:TextBox>
                                    </div>
                                </div>
                                <div class="clear_br"></div>
                                <div class="row">
                                    <div class="inner_column2">
                                        <asp:Label ID="Label46" runat="server" Text="फेरफार क्र" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="column_womargin">
                                        <asp:TextBox ID="txtNewArea13" runat="server" CssClass="form_txt_xs" MaxLength="10" Enabled="False"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clear_br"></div>
                            <div class="row">
                                <center>
                                    <asp:Label ID="Label65" runat="server" CssClass="form_lbl_red_s"></asp:Label>
                                    <asp:Label ID="Label66" runat="server" CssClass="form_lbl_red_s"></asp:Label>
                                </center>
                            </div>
                            <div class="clear_br">
                                <center>
                                    <asp:Button ID="btnKshetraExit" TabIndex="12" OnClick="btnKshetraExit_Click" runat="server" Text="माहिती साठवा" CssClass="form_lbl" ToolTip="माहिती साठवा"></asp:Button>&nbsp;
                        <asp:Button ID="btnCancel" runat="server" Visible="false" Text="रद्द करा" CssClass="form_lbl"></asp:Button>
                                    <asp:Button ID="btnback" OnClick="btnback_Click" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा"></asp:Button></center>
                            </div>
                        </asp:Panel>
                    </center>
                    <br />
                    &nbsp; <%-- seema13--%><%-- <asp:ListItem Value="3">चौ.मी</asp:ListItem>--%><center>


                        <div id="div_bhudharna" class="ontop"></div>
                        <asp:Panel ID="Panel2" runat="server" CssClass="popupPnl_bhudarnanew" Visible="false" BackColor="#EFEFEF">
                            <%--<DIV class="btn_close"><asp:LinkButton id="close_bh" runat="server" Text="Close" CssClass="form_lbl" Enabled="true" CommandName="Select"></asp:LinkButton> </DIV>--%><br />
                            <center>
                                <asp:Label ID="Label20" runat="server" Text="भूधारणातील फेरफार " Font-Bold="true" CssClass="form_lblhead"></asp:Label></center>
                            <hr />
                            <div class="row">
                                <div class="column_s_wid6"></div>
                                <!-- <script language="javascript" type="text/javascript">Blink('prem_hint');</script>-->
                                <div class="column_margin10_adj">
                                    <asp:Label ID="lblmut_no1" runat="server" CssClass="form_lbl" Visible="False">फेरफार क्रमांक</asp:Label>
                                </div>
                                <div class="column_womargin">
                                    <asp:TextBox ID="txtmut_no1" runat="server" CssClass="form_txt" Visible="False"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="partition">
                                    <center>
                                        <asp:Label ID="Label27" runat="server" Text="<u> मुळ माहिती </u>" CssClass="form_b_color"></asp:Label>
                                    </center>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="column35_wo">
                                            <asp:Label ID="Label30" runat="server" Text="भूधारणा" CssClass="form_lbl"></asp:Label>
                                        </div>
                                        <div class="column35_wo">
                                            <asp:DropDownList ID="ddltenure2" runat="server" CssClass="form_drp_97" Enabled="False" AutoPostBack="True">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="column35_wo">
                                            <asp:Label ID="Label31" runat="server" Text="उप भूधारणा" CssClass="form_lbl"></asp:Label>
                                        </div>
                                        <div class="column35_wo">
                                            <asp:DropDownList ID="ddltenure22" runat="server" CssClass="form_drp_97" Enabled="False" AutoPostBack="True">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="column35_wo">
                                            <asp:Label ID="Label94" runat="server" Text="उप-उपभूधारणा" CssClass="form_lbl"></asp:Label>
                                        </div>
                                        <div class="column35_wo">
                                            <asp:DropDownList ID="ddltenure23" runat="server" CssClass="form_drp_97" Enabled="False" AutoPostBack="True">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                </div>
                                <div class="columnnew">
                                    <asp:Label ID="Label26" runat="server" Text="<u> नविन माहिती </u>" CssClass="form_b_color"></asp:Label>
                                </div>
                                <div class="partition">
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="column35_wo">
                                            <asp:Label ID="Label28" runat="server" Text="भूधारणा" CssClass="form_lbl" Visible="false"></asp:Label>
                                        </div>
                                        <div class="column35_wo">
                                            <asp:DropDownList ID="ddltenure1" TabIndex="1" runat="server" CssClass="form_drp_97" ToolTip="कृपया भुधारणेचा प्रकार निवडा " AppendDataBoundItems="True" OnSelectedIndexChanged="ddltenure1_SelectedIndexChanged" AutoPostBack="True">
                                                <asp:ListItem Value="-1">---निवडा--</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="column35_wo">
                                            <asp:Label ID="Label29" runat="server" Text="उप भूधारणा" CssClass="form_lbl" Visible="false"></asp:Label>
                                        </div>
                                        <div class="column35_wo">
                                            <asp:DropDownList ID="ddltenure12" TabIndex="2" runat="server" CssClass="form_drp_97" ToolTip="कृपया उपभुधारणेचा प्रकार निवडा " AppendDataBoundItems="True" OnSelectedIndexChanged="ddltenure12_SelectedIndexChanged" AutoPostBack="True" Enabled="False">
                                                <asp:ListItem Value="-1">---निवडा--</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="column35_wo">
                                            <asp:Label ID="Label93" runat="server" Text="उप-उपभूधारणा" CssClass="form_lbl" Visible="false"></asp:Label>
                                        </div>
                                        <div class="column35_wo">
                                            <asp:DropDownList ID="ddltenure13" TabIndex="3" runat="server" CssClass="form_drp_97" AppendDataBoundItems="True" OnSelectedIndexChanged="ddltenure13_SelectedIndexChanged" AutoPostBack="True" Enabled="False">
                                                <asp:ListItem Value="-1">---निवडा--</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="clear_br">
                                <center>
                                    <asp:Button ID="btnBhudharnaExit" TabIndex="4" OnClick="btnBhudharnaExit_Click" runat="server" Text="माहिती साठवा" CssClass="form_lbl" ToolTip="माहिती साठवा"></asp:Button>&nbsp;
                        <asp:Button ID="btnCancelBudharna" OnClick="btnCancelBudharna_Click" runat="server" Visible="false" Text="रद्द करा" CssClass="form_lbl" ToolTip="रद्द करा"></asp:Button>
                                    <asp:Button ID="btnbackBudharna" OnClick="btnbackBudharna_Click" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा"></asp:Button>
                                </center>
                            </div>
                        </asp:Panel>
                        <br />
                        <br />
                        <br />
                    </center>



                    <div id="div_iterfer" class="ontop"></div>
                    <center>
                        <asp:Panel ID="Panel5" runat="server" CssClass="popupPnl_kul" Visible="false" BackColor="#EFEFEF">
                            <br />
                            <center>
                                <asp:Label ID="Label21" runat="server" Text="इतर फेरफार क्रमांक" Font-Bold="true" CssClass="form_lblhead"></asp:Label>
                            </center>
                            <hr />
                            <div class="clear_br">
                                <br />
                            </div>
                            <div class="row">
                                <div class="partition">
                                    <div style="margin-left: 5%" class="inner_column3">
                                        <asp:Label ID="Label12" runat="server" Text="नवीन फेरफार क्रमांक" CssClass="form_b_color"></asp:Label>
                                    </div>
                                    <div>
                                        <asp:TextBox ID="TextBox5" TabIndex="1" runat="server" MaxLength="8" CssClass="form_txt_adj" ToolTip="कृपया नवीन फेरफार क्रमांक टाका"></asp:TextBox>
                                        <asp:Button ID="btnEtarFerfarAdd" TabIndex="2" OnClick="btnEtarFerfarAdd_Click" runat="server" Text="समावेश करा " CssClass="form_lbl" ToolTip="समावेश करा " ValidationGroup="a" OnClientClick="return confirm_Search_iterferno();"></asp:Button>
                                    </div>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="TextBox5" Display="Dynamic" 
                                                                        CssClass="form_lbl" ErrorMessage="कृपया नवीन फेरफार क्रमांक टाका...!!!"  ValidationGroup="a"></asp:RequiredFieldValidator>&nbsp;--%>

                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator8" runat="server" CssClass="form_lbl" ControlToValidate="TextBox5" ErrorMessage="कृपया अंक भरा!!!" ValidationExpression="[0-9]+" ValidationGroup="a"></asp:RegularExpressionValidator>
                                    <br />
                                    <div style="margin-left: 5%" class="inner_column3">&nbsp;</div>
                                    <div class="column_face">
                                        <asp:ListBox ID="lstNewFerfarNo" TabIndex="3" runat="server" CssClass="lst_adj" Height="160px" Width="152px" OnSelectedIndexChanged="lstNewFerfarNo_SelectedIndexChanged" AutoPostBack="True"></asp:ListBox>
                                    </div>
                                </div>

                                <div class="partition">
                                    <div class="inner_column40">
                                        <div style="margin-left: 5%" class="inner_column40">&nbsp;</div>
                                        <asp:Label ID="Label13" runat="server" Text="जुने फेरफार क्रमांक" CssClass="form_b_color"></asp:Label>
                                    </div>

                                    <div class="clear_br">
                                        <br />
                                        <div style="margin-left: 5%" class="inner_column3">&nbsp;</div>
                                        <div class="inner_column1">
                                            <asp:ListBox ID="lstOldFerfarNo" runat="server" CssClass="lst_adj" Height="160px" Width="158px" OnSelectedIndexChanged="lstOldFerfarNo_SelectedIndexChanged1" onclick="confirm_delete_mut();" AutoPostBack="True"></asp:ListBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="clear_br">
                                    <br />
                                </div>
                                <div class="clear_br">
                                    <center>
                                        <asp:Button ID="btnEtarFerfarNoExit" TabIndex="12" OnClick="btnEtarFerfarNoExit_Click" runat="server" Text="माहिती साठवा" CssClass="form_lbl" ToolTip="माहिती साठवा"></asp:Button>&nbsp;
                            <asp:Button ID="btnCancelNoEx" OnClick="btnCancelNoEx_Click" runat="server" Visible="false" Text="रद्द करा" CssClass="form_lbl"></asp:Button>
                                        <asp:Button ID="btnbackNoExit" OnClick="btnbackNoExit_Click" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा"></asp:Button>
                                    </center>
                                    <br />
                                </div>
                        </asp:Panel>
                    </center>

                    <%--<div class="row">
                            <div class="column_s_wid10">
                                <asp:Button ID="btnEtarHakkNonda" TabIndex="1" OnClick="btnEtarHakkNonda_Click" runat="server"
                                    Text="इतर हक्कात नविन नोंद" CssClass="form_lbl" ToolTip="इतर हक्कात नविन नोंद"
                                    ></asp:Button>
                            </div>
                        </div>--%><div class="clear">
                            <asp:DropDownList ID="ddlgaon" TabIndex="15" runat="server" CssClass="form_drp" ToolTip="कृपया गाव निवडा" Visible="false" Enabled="False" AppendDataBoundItems="True" EnableTheming="False">
                            </asp:DropDownList>
                            <asp:Button ID="btnVillageOK" TabIndex="16" OnClick="btnVillageOK_Click" runat="server" Text="पुढे जा" CssClass="form_lbl" ToolTip="पुढे जा" Visible="false" Enabled="False"></asp:Button>
                            <asp:Label ID="Label32" runat="server" Text="ग्राम महसूल अधिकारी आयडी :" CssClass="form_lbl" Visible="False"></asp:Label><asp:Label ID="Label61" runat="server" CssClass="form_lbl" Visible="False"></asp:Label>
                        </div>
                </div>
                <%--class="partition"--%><%-- <asp:ListItem Value="3">चौ.मी</asp:ListItem>--%>

                <div id="div_deal" class="ontop"></div>

                <center>
                    <asp:Panel ID="spepanel" runat="server" CssClass="popupPnl_deal" Visible="false" BackColor="#EFEFEF" OnLoad="spepanel_load">

                        <table style="width: 1230px">
                            <caption>
                                <br />
                                <tr>
                                    <td colspan="8" valign="top">
                                        <center>

                                            <asp:Label ID="lblname" runat="server" Text="व्यवहारासंबधी माहिती भरा" Font-Bold="true" CssClass="form_lblhead"></asp:Label>

                                        </center>
                                        <hr />
                                        <p>
                                            <asp:RadioButtonList ID="RadioButtonList2" runat="server" AutoPostBack="True" Height="26px" OnSelectedIndexChanged="RadioButtonList2_SelectedIndexChanged" RepeatDirection="Horizontal" Visible="False" Width="542px" CssClass="form_lbl">
                                                <asp:ListItem>बोजा घेतल्याची माहिती असल्यास </asp:ListItem>
                                                <asp:ListItem>बोजा घेतल्याची माहिती नसल्यास </asp:ListItem>
                                            </asp:RadioButtonList>
                                            &nbsp;
                                        </p>
                                    </td>
                                </tr>
                                <caption>

                                    <tr>
                                        <td style="width: 136px" valign="top">
                                            <asp:Label ID="dLabel1" runat="server" Height="25px" Width="133px" CssClass="form_lbl"></asp:Label>
                                        </td>
                                        <td style="width: 160px" valign="top">
                                            <asp:TextBox ID="dText1" runat="server" CssClass="form_txt_160" onkeydown="return false;" TabIndex="12" ValidationGroup="Check" Width="119px"></asp:TextBox>
                                            <asp:ImageButton ID="dImageButton1" runat="server" ImageUrl="~/Image/calender.jpg" TabIndex="4" />
                                            <cc1:CalendarExtender ID="dCE2" runat="server" Format="dd/MM/yyyy" PopupButtonID="dImageButton1" TargetControlID="dText1">
                                            </cc1:CalendarExtender>
                                            &nbsp;</td>
                                        <td style="width: 45px" valign="top"></td>
                                        <td style="width: 136px" valign="top">
                                            <asp:Label ID="dLabel2" runat="server" Height="25px" Width="133px" CssClass="form_lbl"></asp:Label>
                                        </td>
                                        <td style="width: 160px" valign="top">&nbsp;<asp:TextBox ID="dText2" runat="server" CssClass="form_txt_160" onkeydown="return false;" TabIndex="12" ValidationGroup="Check" Width="109px"></asp:TextBox>
                                            <asp:ImageButton ID="dImageButton2" runat="server" ImageUrl="~/Image/calender.jpg" TabIndex="4" />
                                            <cc1:CalendarExtender ID="dCE3" runat="server" Format="dd/MM/yyyy" PopupButtonID="dImageButton2" TargetControlID="dText2">
                                            </cc1:CalendarExtender>
                                        </td>
                                        <td style="width: 45px" valign="top"></td>
                                        <td style="width: 136px" valign="top"></td>
                                        <td style="width: 132px" valign="top">&nbsp;</td>

                                    </tr>
                                    <tr>
                                        <td colspan="8" valign="top">
                                            <hr />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 136px">
                                            <asp:Label ID="dLabel3" runat="server" CssClass="form_lbl"></asp:Label>
                                        </td>
                                        <td style="width: 160px">
                                            <asp:TextBox ID="dText3" runat="server" Width="133px"></asp:TextBox>
                                        </td>
                                        <td style="width: 45px"></td>
                                        <td style="width: 136px">
                                            <asp:Label ID="dLabel4" runat="server" Width="133px" CssClass="form_lbl"></asp:Label>
                                        </td>
                                        <td style="width: 160px">
                                            <asp:TextBox ID="dText4" runat="server" Width="133px" style="margin-bottom: 0px"></asp:TextBox>
                                            &nbsp;<asp:DropDownList ID="ddlSROBoja" runat="server" CssClass="form_drptxt_160" Visible="False">
                                            </asp:DropDownList>
                                        </td>
                                        <td style="width: 45px"></td>
                                        <td style="width: 136px">
                                            <asp:Label ID="dLabel5" runat="server" Width="133px" CssClass="form_lbl"></asp:Label>
                                        </td>
                                        <td style="width: 132px">
                                            <asp:TextBox ID="dText5" runat="server" Width="133px"></asp:TextBox>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td style="width: 136px">
                                            <asp:Label ID="dLabel6" runat="server" CssClass="form_lbl" Width="131px"></asp:Label>
                                        </td>
                                        <td style="width: 160px">
                                            <asp:TextBox ID="dText6" runat="server" Width="133px"></asp:TextBox>
                                            <asp:DropDownList ID="ddlSRO" runat="server" CssClass="form_drptxt_160" Visible="False">
                                            </asp:DropDownList>
                                        </td>
                                        <td style="width: 45px"></td>
                                        <td style="width: 136px">
                                            <asp:Label ID="dLabel7" runat="server" CssClass="form_lbl" Width="131px"></asp:Label>
                                        </td>
                                        <td style="width: 160px">
                                            <asp:TextBox ID="dText7" runat="server" Width="133px"></asp:TextBox>
                                        </td>
                                        <td style="width: 45px"></td>
                                        <td style="width: 136px">
                                            <asp:Label ID="dLabel8" runat="server" CssClass="form_lbl" Width="132px"></asp:Label>
                                        </td>
                                        <td style="width: 132px">
                                            <asp:TextBox ID="dText8" runat="server" Width="133px"></asp:TextBox>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td style="width: 136px">
                                            <asp:Label ID="dLabel9" runat="server" CssClass="form_lbl" Width="129px"></asp:Label>
                                        </td>
                                        <td style="width: 160px">
                                            <asp:TextBox ID="dText9" runat="server" Width="133px"></asp:TextBox>
                                        </td>
                                        <td style="width: 45px">&nbsp;</td>
                                        <td style="width: 136px">
                                            <asp:Label ID="dLabel10" runat="server" CssClass="form_lbl" Width="132px"></asp:Label>
                                        </td>
                                        <td style="width: 160px">
                                            <asp:TextBox ID="dText10" runat="server" Width="133px"></asp:TextBox>
                                        </td>
                                        <td style="width: 45px">&nbsp;</td>
                                        <td style="width: 136px">&nbsp;</td>
                                        <td style="width: 132px">&nbsp;</td>

                                    </tr>
                                    <tr>
                                        <td colspan="8">
                                            <hr />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 136px">
                                            <asp:Label ID="dLabel11" runat="server" Visible="False" Width="131px" CssClass="form_lbl"></asp:Label>
                                        </td>
                                        <td style="width: 160px">
                                            <asp:DropDownList ID="dDropDownList1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="dDropDownList1_SelectedIndexChanged" Visible="False" CssClass="form_drp_97">
                                            </asp:DropDownList>
                                        </td>
                                        <td style="width: 45px"></td>
                                        <td style="width: 136px">
                                            <asp:Label ID="dLable12" runat="server" Visible="False" Width="132px" CssClass="form_lbl"></asp:Label>
                                        </td>
                                        <td style="width: 160px">
                                            <asp:TextBox ID="dText12" runat="server" AutoPostBack="True" Visible="False" Width="133px"></asp:TextBox>
                                        </td>
                                        <td style="width: 45px"></td>
                                        <td style="width: 136px"></td>
                                        <td style="width: 132px"></td>

                                    </tr>
                                    <tr>
                                        <td colspan="8" align="left">
                                            <asp:GridView ID="grdvarasnames" runat="server" AutoGenerateColumns="False" Visible="False">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="अनुक्रमांक">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblvars_serialno" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="प्रथम नाव">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblvars_fname" runat="server" Text='<%# Eval("fname") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="मधले नाव">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblvars_mname" runat="server" Text='<%# Eval("mname") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="आडनाव">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblvars_lname" runat="server" Text='<%# Eval("lname") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="टोपण नाव">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblvars_topanname" runat="server" Text='<%# Eval("topan_name") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="वय">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="TextBox9" runat="server" Height="20px" Width="59px"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="नाते">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="TextBox10" runat="server" Height="20px" Width="85px"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" colspan="8" style="height: 30px">
                                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                            <%-- 0809--%>
                                            <asp:Button ID="btnsave" runat="server" CssClass="form_lbl" OnClick="btnsave_Click" Text="साठवा " />
                                            <asp:Button ID="Button2" runat="server" CssClass="form_lbl" OnClick="btnBack_Click" Text="मागे जा" />
                                            <%-- 0809--%>
                                        </td>
                                    </tr>
                                </caption>
                            </caption>
                        </table>
                        <asp:HiddenField ID="hf1" runat="server" />
                        <asp:HiddenField ID="hf2" runat="server" />
                    </asp:Panel>
                </center>

                <center>

                    <div id="div_adesh" class="ontop"></div>
                    <asp:Panel ID="PanelAdesh" runat="server" Visible="False" CssClass="popupPnl_adesh" BackColor="#EFEFEF">

                        <br />
                        <center>
                            <asp:Label ID="lbladesh" runat="server" Text="आदेश व दस्तावेज" Font-Bold="true" CssClass="form_lblhead"></asp:Label></center>
                        <hr />
                        <asp:Button ID="btnPrevious" runat="server" CssClass="form_lbl" OnClick="btnPrevious_Click"
                            Text="मुखपृष्ठ" Visible="False" />

                        <asp:Button ID="btnreport6d" runat="server" CssClass="form_lbl" OnClick="btnreport6d_Click"
                            TabIndex="16" Text="फ़ेरफ़ार रजिस्टर उतारा" Visible="False" />
                        <asp:Button ID="Button3" runat="server" CssClass="form_lbl" OnClick="btnverify_Click"
                            TabIndex="6" Text="अंगठा तपासणी" Visible="False" />
                        <asp:Button ID="Button4" runat="server" CssClass="form_lbl" OnClick="btnSave_Click"
                            TabIndex="7" Text="साठवा " ValidationGroup="Check" Visible="False" />
                        <br />
                        <div class="row">
                            <div class="column_womargin" align="left">
                                <asp:Label ID="Label101" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblFerFarReason" runat="server" CssClass="form_lbl" Text="फ़ेरफ़ाराचे कारण"></asp:Label>
                            </div>
                            <div class="inner_column1">
                                <asp:DropDownList ID="ddlmutreason" runat="server" AutoPostBack="True" CssClass="form_txt_160"
                                    OnSelectedIndexChanged="ddlmutreason_SelectedIndexChanged" TabIndex="1" ValidationGroup="Check">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="reqmutreason" runat="server" ControlToValidate="ddlmutreason"
                                    Display="None" ErrorMessage="कृपया फेरफाराचे कारण निवडा . " SetFocusOnError="True" InitialValue="--निवडा--"
                                    ValidationGroup="Check">*</asp:RequiredFieldValidator>
                            </div>
                            <div class="column" align="left">
                                <asp:Label ID="Label102" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblOfficer" runat="server" CssClass="form_lbl" Text="अधिकारी/दस्तावेज़"></asp:Label>
                            </div>
                            <div class="inner_column1">
                                <asp:DropDownList ID="ddlmutsubreason" runat="server" CssClass="form_txt_160" OnSelectedIndexChanged="ddlmutsubreason_SelectedIndexChanged"
                                    TabIndex="2">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="reqmutsubreason" runat="server" ControlToValidate="ddlmutsubreason" InitialValue="--निवडा--"
                                    Display="None" ErrorMessage="कृपया अधिकारी/दस्तावेज  निवडा." SetFocusOnError="True"
                                    ValidationGroup="Check">*</asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="clear_br">
                            &nbsp;
                        </div>
                        <div class="row">
                            <div class="column_womargin" align="left">
                                <asp:Label ID="Label105" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblDate" runat="server" CssClass="form_lbl" Text=" दिनांक"></asp:Label>
                            </div>
                            <div class="inner_column1">
                                <asp:TextBox ID="txtOrderdate" runat="server" CssClass="form_txt_160" TabIndex="5" ValidationGroup="Check"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="reqOrderdate" runat="server" ControlToValidate="txtOrderdate"
                                    Display="None" ErrorMessage="कृपया दिनांक निवडा. " SetFocusOnError="True" ValidationGroup="Check">*</asp:RequiredFieldValidator>
                                <img id="imgCal" src="Image/calender.jpg" />
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtOrderNo"
                                Display="None" ErrorMessage="कृपया आदेश क्रमांक भरा . " SetFocusOnError="True"
                                ValidationGroup="Check">*</asp:RequiredFieldValidator>
                        </div>
                        <%--<asp:TextBox ID="txtOfficerName" runat="server" CssClass="form_txt_160" MaxLength="50"
                        TabIndex="3" ValidationGroup="Check"></asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator ID="reqOfficerName" runat="server" ControlToValidate="txtOfficerName"
                        Display="None" ErrorMessage="कृपया अधिकाऱ्याचे नाव भरा . " SetFocusOnError="True"
                        ValidationGroup="Check">*</asp:RequiredFieldValidator></div>--%>
                        <div class="column" align="left">
                            <asp:Label ID="Label104" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblOrderNo" runat="server" CssClass="form_lbl" Text="आदेश क्रमांक"></asp:Label>
                        </div>
                        <div class="inner_column1">
                            <asp:TextBox ID="txtOrderNo" runat="server" CssClass="form_txt_160" TabIndex="4" ValidationGroup="Check" MaxLength="200"></asp:TextBox>
                            <br />
                            <asp:RequiredFieldValidator ID="reqOrderNo" runat="server" ControlToValidate="txtOrderNo"
                                Display="None" ErrorMessage="कृपया आदेश क्रमांक भरा . " SetFocusOnError="True"
                                ValidationGroup="Check">*</asp:RequiredFieldValidator>
                        </div>

                        <div class="clear_br">
                            &nbsp;
                        </div>

                        <div class="clear_br">
                            &nbsp;
                        </div>

                        <center>
                            <asp:Button ID="btnNext" runat="server" CssClass="form_lbl" OnClick="btnNext_Click"
                                TabIndex="8" Text="साठवा करून पुढे जा" ValidationGroup="Check" ToolTip="साठवा करून पुढे जा" />
                            <asp:Button ID="btnbackadesh" runat="server" CssClass="form_lbl"
                                Text="मागे जा" ToolTip="मागे जा" OnClick="btnbackadesh_Click" /></center>
                    </asp:Panel>


                    <center>
                        <asp:Label ID="Label100" runat="server" CssClass="form_lbl_red_s"></asp:Label></center>
                    <cc1:ValidatorCalloutExtender ID="vcemutreason" runat="server" TargetControlID="reqmutreason">
                    </cc1:ValidatorCalloutExtender>
                    <cc1:ValidatorCalloutExtender ID="vcemutsubreason" runat="server" TargetControlID="reqmutsubreason">
                    </cc1:ValidatorCalloutExtender>
                    <%--class="partition"--%>
                    <cc1:ValidatorCalloutExtender ID="vcereqOrderNo" runat="server" TargetControlID="reqOrderNo">
                    </cc1:ValidatorCalloutExtender>
                    <cc1:ValidatorCalloutExtender ID="vcereqOrderdate" runat="server" TargetControlID="reqOrderdate">
                    </cc1:ValidatorCalloutExtender>
                    <br />

                    <center>
                        <div id="divpopup_FerfarReuse" class="ontop"></div>
                        <asp:Panel ID="pnlFerfarReuse" runat="server" CssClass="popupPnl_holder_survey" Visible="False" BackColor="#EFEFEF">
                            <div class="clear_br">
                            </div>
                            <div class="btn_close">
                                
                                    <asp:LinkButton id="LinkButton5" runat="server" CommandName="Select" CssClass="form_lbl"
                                        Enabled="true" Text="मागे जा" OnClick="lnkclose_Click"> </asp:LinkButton>
                                   
                                
                            </div>
                            <br />
                            <div class="row">
                                <asp:Label ID="lblFerfarReuse" runat="server" Text="एक फेरफार अनेक सर्व्हे क्र :" Font-Bold="true"></asp:Label>
                                <asp:DropDownList ID="drpFerfar" runat="server" CssClass="form_drptxt_160" ToolTip="फेरफार क्रमांक निवडा." AutoPostBack="true" OnSelectedIndexChanged="drpFerfar_SelectedIndexChanged"></asp:DropDownList>
                                <br />
                                <asp:Label ID="lblmutType" runat="server" Text="फेरफार प्रकार :" Font-Bold="true" Visible="false"></asp:Label>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblmutTupeDisplay" runat="server" Text=" " Font-Bold="true" Visible="false"></asp:Label>
                            </div>
                            <div class="clear_br">
                                <br />

                            </div>
                        </asp:Panel>
                    </center>
                    <br />

                      <center>
                        <div id="divpopup_New712" class="ontop"></div>
                        <asp:Panel ID="pnlNew712" runat="server" CssClass="popupPnl_holder_survey" Visible="False" BackColor="#EFEFEF">
                            <div class="clear_br">
                            </div>
                            <div class="btn_close">
                                
                                    <asp:LinkButton id="lnkNew712Back" runat="server" CommandName="Select" CssClass="form_lbl"
                                        Enabled="true" Text="मागे जा" OnClick="lnkNew712Back_Click" > </asp:LinkButton>
                                   
                            </div>
                            <br />
                            <div class="row">
                                <asp:Label ID="lblNewSurvey" runat="server" Text="सर्व्हे क्रमांक :" Font-Bold="true"></asp:Label>
                                <asp:DropDownList ID="drpNewSurvey" runat="server" CssClass="form_drptxt_160" ToolTip="सर्व्हे क्रमांक निवडा." AutoPostBack="true" OnSelectedIndexChanged="drpNewSurvey_SelectedIndexChanged" ></asp:DropDownList>
                                <br />
                                <asp:Label ID="lblSelectedNewSurvey" runat="server" Text="निवडलेला सर्व्हे क्रमांक :" Font-Bold="true" Visible="false"></asp:Label>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblNewSurveyDisp" runat="server" Text=" " Font-Bold="true" Visible="false"></asp:Label>
                            </div>
                            <div class="clear_br">
                                <br />

                            </div>
                        </asp:Panel>
                    </center>
                    <br />



                     <div id="divpopup_LocalNameAdd" class="ontop"></div>

       <asp:Panel ID="pnlLocalNameAdd" runat="server" CssClass="popupPnl_holderhakkden" Visible="false" BackColor="#EFEFEF" > 
              <div class="clear_br">

                        </div>

           <center>
                        <asp:Label id="Label14" runat="server" Text="शेतीचे स्थानिक नाव  व  सीमा आणि भुमापन चिन्हे भरणे"  Font-Bold="True" CssClass="form_lblhead"></asp:Label></center>
                         <div class="clear_br">
                        </div>

           <div class="row">
                <strong style="text-decoration: underline">टीप. : शेतीचे स्थानिक नाव , सीमा आणि भुमापन चिन्हे भरण्याची प्रत्येकी कमाल अक्षर मर्यादा ही ५० आहे. </strong> 
           </div>
            <div class="clear_br">
                        </div>

                         <div class="row">
                             &nbsp; &nbsp;<asp:Label ID="lblAgriLocalNameDisp" runat="server" Text="शेतीचे  स्थानिक  नाव    : " CssClass="form_lbl"></asp:Label>&nbsp; &nbsp;
                              <asp:TextBox ID="txtAgriLocalName" runat="server" Width="26%" ToolTip="येथे शेतीचे स्थानिक नाव भरा अथवा दुरुस्त करा." Height="32px" OnTextChanged="txtAgriLocalName_TextChanged" MaxLength="50"></asp:TextBox>
                              <div class="clear_br">
                             </div>

                             <div class="row">
                             &nbsp; &nbsp;<asp:Label ID="lblBoundryIdDisp" runat="server" Text="सीमा आणि भुमापन चिन्हे :" CssClass="form_lbl"></asp:Label>&nbsp;&nbsp;
                              <asp:TextBox ID="txtBoundryId" runat="server" Width="26%" ToolTip="येथे सीमा आणि भुमापन चिन्हे भरा अथवा दुरुस्त करा." Height="32px" MaxLength="50" OnTextChanged="txtBoundryId_TextChanged" ></asp:TextBox>
                              <div class="clear_br">
                             </div>


                              <center>
                                  <asp:Button ID="btnAgriLocalNameSave" runat="server" Text="साठवा" CssClass="form_lbl"  ToolTip="शेतीचे स्थानिक नाव साठविण्यासाठी येथे क्लिक करा." Font-Names="Sakal Marathi" OnClick="btnAgriLocalNameSave_Click"/>&nbsp;
                                  <asp:Button ID="Button6" runat="server"  Text="मागे जा"  CssClass="form_lbl" CausesValidation="False" EnableViewState="False"  Font-Names="Sakal Marathi" OnClick="Button1_Click1"   />
                              </center>
                              <div class="clear_br">
                                  <asp:HiddenField ID="hf_concated_mut_data" runat="server" />
                                  <asp:HiddenField ID="hfSignDataString" runat="server" />
                                  <asp:HiddenField ID="HiddenField6" runat="server" />
                             </div>
                         </div>
             
                        


       </asp:Panel> 




                    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" PopupButtonID="imgCal"
                        TargetControlID="txtOrderdate">
                    </cc1:CalendarExtender>
                    <%-- <asp:ListItem Value="3">चौ.मी</asp:ListItem>--%><%--seema13--%>
                    <asp:HiddenField ID="HiddenField2" runat="server" />
                    <asp:HiddenField ID="HiddenField3" runat="server" />
                    <asp:HiddenField ID="hfCcode" runat="server" />
                    <asp:HiddenField ID="hdfOprationType" runat="server" />
                    <asp:HiddenField ID="hdfMutationSroTh" runat="server" />
                    <asp:HiddenField ID="hdfuserid" runat="server" />
                    <asp:HiddenField ID="HiddenField4" runat="server" />
                    <asp:HiddenField ID="HiddenField5" runat="server" />


                    &nbsp;</center>


                <%-- 0809--%><asp:HiddenField ID="hfRptName" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hfOther" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hfDBATool" runat="server"></asp:HiddenField>
                <%-- 0809--%>

                <%--<asp:TextBox ID="txtOfficerName" runat="server" CssClass="form_txt_160" MaxLength="50"
                        TabIndex="3" ValidationGroup="Check"></asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator ID="reqOfficerName" runat="server" ControlToValidate="txtOfficerName"
                        Display="None" ErrorMessage="कृपया अधिकाऱ्याचे नाव भरा . " SetFocusOnError="True"
                        ValidationGroup="Check">*</asp:RequiredFieldValidator></div>--%>

                <asp:HiddenField ID="hfdealflag" runat="server" />

                <asp:HiddenField ID="hfReentryByTalathi" runat="server" />

                <asp:Button ID="btnNotUse" runat="server" Text="Button" Style="display: none" />
                <cc1:ModalPopupExtender ID="mpe" runat="server" PopupControlID="pnlPopup" TargetControlID="btnNotUse"
                    OkControlID="btnYes" BackgroundCssClass="modalBackground" BehaviorID="ModalPopBehave" />

                <asp:Panel ID="pnlPopup" Visible="false" runat="server" Style="visibility: hidden; background-color: #FFFFFF; width: 40%; height: 20%; border: 3px solid #0DA9D0; border-radius: 12px; padding: 0;">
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

            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" DynamicLayout="true" runat="server">
        <ProgressTemplate>
            <div id="blur">
                <asp:Panel ID="PanelProgress" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
                    <br />
                    <img src="Image/process.gif" width="200px" height="300px" />
                    <div class="clear_br">
                    </div>
                </asp:Panel>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
</asp:Content>
