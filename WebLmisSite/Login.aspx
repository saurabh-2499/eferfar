                                                                       <%@ Page Language="C#" MasterPageFile="~/newmasterweblmis.master" AutoEventWireup="true" Async="true" ClientTarget="uplevel"
    MaintainScrollPositionOnPostback="true" CodeFile="Login.aspx.cs" Inherits="pgLogin"
    Title=".लॉगिन::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::." EnableViewState="false" %>

<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- 1 16-12-2015 script for logout when user close the browser-->


    <script src="Javascript/md5-paj.js" type="text/javascript"></script>
    <script src="Javascript/Sha256.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">

        function RegisterTK() {
            try {
                var certificte = new ActiveXObject("pdfSigner.Class1");

                var c = certificte.certificate_token();
                document.getElementById("<%=HiddenField1.ClientID %>").value = c;

            }
            catch (ex) {
                alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
            }
        }

        // Login Time Authentication of Digital SIgnature - If the user is Registered or not and also the user DSC is matching or not
        function EncryptPass() {
            //entered user name and password is stored in variable next checked for length >0, then it is converted to mdf and output converted into SHA256
            // this is done due to first time user registered in stored in MD5. As per Secutiry audit they haave told to make it SHA256, SO we have converted
            // into SHA256 for already MD5 data. Next saltstr session is added to SHA256 hash, saltstr is randomly generated. 
            // this is assigned to hfhp and to password textbox. Next DSC attached is checked. For this certificate_token is fetched from DSC
            // for usage in verification in next page after user verification (login correct and registered)

            try {
                var Pass = document.getElementById("<%=txtPassword.ClientID%>").value;
        if (Pass.length > 0) {
            var MD5Hash = SHA256(hex_md5(Pass));

            var salt = '<%= Session["SaltStr"].ToString() %>';
        MD5Hash = hex_md5(salt + MD5Hash);
        document.getElementById("<%=hfhp.ClientID%>").value = MD5Hash;
document.getElementById("<%=txtPassword.ClientID%>").value = MD5Hash;
    }
    var certificte = new ActiveXObject("pdfSigner.Class1");
    var c = hex_md5(certificte.certificate_token().toString().split('#')[0] + salt);
    document.getElementById("<%=HiddenField1.ClientID %>").value = c;
}
    catch (ex) {
        alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
    }

}


function checkPassword() {

<%-- var strng = document.getElementById("<%=txtPassword.ClientID%>").value;
var anUpperCase = /[A-Z]/;
var aLowerCase = /[a-z]/;
var aNumber = /[0-9]/;
var aSpecial = /[@#$*.;,:_]/;
var error = "";

var illegalChars = /[\W_]g/; // this is for special character

if ((strng.length < 8) || (strng.length > 50)) {
alert("Minimum password length is 8");

document.getElementById("<%=txtPassword.ClientID%>").value = "";
return false;
}
else if (illegalChars.test(strng)) {
alert("The password contains illegal characters.");
document.getElementById("<%=txtPassword.ClientID%>").value = "";
return false;
}
else if (strng.search(anUpperCase) == -1 || strng.search(aLowerCase) == -1 || strng.search(aNumber) == -1 || strng.search(aSpecial) == -1) {
document.getElementById("<%=txtPassword.ClientID%>").value = '';

alert("The password must contain at least one Capital letter,one Small letter,one Special Character and one Digit.");
document.getElementById("<%=txtPassword.ClientID%>").value = "";

return false;

}
else {--%>
    return EncryptPass();
    // }

}


    </script>
    <script language="javascript" type="text/javascript">


        function disableautocompletion(id) {
            var passwordControl = document.getElementById(id);
            passwordControl.setAttribute("autocomplete", "off");
        }
    </script>

    <script type="text/javascript">

        var imageAddr = window.location.protocol + "//" + window.location.host + "/eferfar2beta/Image/chatrapati.jpg";
        //var imageAddr = window.location.protocol + "//" + window.location.host + "/" + window.location.pathname + "/checkspeed/Image/chatrapati.jpg";
        //var imageAddr = window.location.protocol + "//" + window.location.host.split(':')[0] +  "/checkspeed/Image/chatrapati.jpg";

        var downloadSize = 966987; //bytes

        function ShowProgressMessage(msg) {
            if (console) {
                if (typeof msg == "string") {
                    console.log(msg);
                } else {
                    for (var i = 0; i < msg.length; i++) {
                        console.log(msg[i]);
                    }
                }
            }

            var oProgress = document.getElementById("speedprogress");
            if (oProgress) {
                var actualHTML = (typeof msg == "string") ? msg : msg.join("<br />");
                oProgress.innerHTML = actualHTML;
            }
        }

        function ShowProgressImage(msg) {

            var oProgress = document.getElementById("progressImage");
            var oProgress2 = document.getElementById("speedprogress2");

            if (msg == "ok") {
                oProgress.src = "Image/ok.png";
                var actualHTML = "Your network speed is <br/>\"OK\"";
                oProgress2.innerHTML = actualHTML;
            }
            if (msg == "bad") {
                oProgress.src = "Image/bad.png";
                var actualHTML = "Your network speed is <br/>\"LOW\"";
                oProgress2.innerHTML = actualHTML;
            }
            if (msg == "good") {
                oProgress.src = "Image/good.png";
                var actualHTML = "Your network speed is <br/>\"GOOD\"";
                oProgress2.innerHTML = actualHTML;
            }
            if (msg == "verygood") {
                oProgress.src = "Image/verygood.png";
                var actualHTML = "Your network speed is <br/> \"VERY GOOD\"";
                oProgress2.innerHTML = actualHTML;
            }
            if (msg == "error") {
                oProgress.src = "Image/signal.png";
                var actualHTML = "";
                oProgress2.innerHTML = actualHTML;
            }
        }

        function InitiateSpeedDetection() {
            //alert(imageAddr);
            ShowProgressMessage("Checking your network speed...");
            window.setTimeout(MeasureConnectionSpeed, 1);
        };

        if (window.addEventListener) {
            window.addEventListener('load', InitiateSpeedDetection, false);
        } else if (window.attachEvent) {
            window.attachEvent('onload', InitiateSpeedDetection);
        }



        function MeasureConnectionSpeed() {
            var startTime, endTime;
            var download = new Image();
            download.onload = function () {
                endTime = (new Date()).getTime();
                showResults();
            }

            download.onerror = function (err, msg) {
                ShowProgressMessage("Javascript Disabled or <br/> error in download");
                ShowProgressImage("error");
            }

            startTime = (new Date()).getTime();
            var cacheBuster = "?nnn=" + startTime;
            download.src = imageAddr + cacheBuster;

            function showResults() {
                var duration = (endTime - startTime) / 1000;
                // var bitsLoaded = downloadSize * 8;
                // var speedBps = (bitsLoaded / duration).toFixed(2);
                var speedKbps = ((downloadSize / 1024) / duration).toFixed(2);
                var speedMbps = (speedKbps / 1024).toFixed(2);
                ShowProgressMessage(["Your connection speed is:",
                speedKbps + " kbps",
                speedMbps + " Mbps"
                ]);

                document.getElementById("<%=hfSpeed.ClientID%>").value = speedKbps;
                if (speedKbps <= 256) {

                    ShowProgressImage("bad");
                }
                else if (speedKbps <= 512 && speedKbps > 256) {
                    ShowProgressImage("ok");
                }
                else if (speedKbps < 2048 && speedKbps > 512) {
                    ShowProgressImage("good");
                }
                else if (speedKbps >= 2048) {
                    ShowProgressImage("verygood");
                }
            }
        }
    </script>
    <style type="text/css" charset="utf-8">
        .blinking {
            animation: blinkingText 1.2s infinite;
        }

        @keyframes blinkingText {
            0% {
                color: #000;
                background-color: yellow;
            }

            20% {
                color: #000;
                background-color: transparent;
            }

            40% {
                color: white;
                background-color: blue;
            }

            60% {
                color: #000;
                background-color: transparent;
            }

            80% {
                color: yellow;
                background-color: red;
            }
        }
    </style>
    <div>

        <div id="site_main_content">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">

                <ContentTemplate>

                    <asp:Panel ID="pnl_Login" runat="server">

                        <div style="float: left; width: 20%">
                            <div style="float: left; margin-left: 10px; margin-top: 10px;">
                                <h1 id="speedprogress"></h1>
                                <div style="margin-left: 10px; margin-top: 10px;">
                                    <img id="progressImage" alt="" src="Image/process.gif">
                                    <h1 id="speedprogress2">please wait...</h1>
                                </div>
                            </div>
                        </div>
                        <div style="float: left; width: 60%">
                            <div class="login_box">

                                <div id="page_header">
                                    प्रवेश पटल
                                </div>

                                <%-- <div class="clear">
<asp:Label ID="TotalUsersOnlineLabel" runat="server" CssClass="form_lbl" ForeColor="purple" ></asp:Label>
<br/>
</div>

<div class="clear">
<asp:Label ID="UsersOnlineLabel" runat="server" CssClass="form_lbl" ForeColor="#FF3300" ></asp:Label>
<br/>
<br />
</div>--%>
                                <div class="clear">


                                    <%--  <asp:HyperLink ID="HyperLink1" runat="server" ForeColor="blue" Font-Underline="true"
                                        NavigateUrl="https://10.187.203.134/checkspeed/checkspeed.html">नेटवर्क चे स्पीड चेक करण्यासाठी येथे क्लिक करा</asp:HyperLink>--%>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="log_col_Left">
                                        <asp:Label ID="lblUserName" runat="server" Text="सेवार्थ आय.डी." CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="log_col">
                                        <asp:TextBox ID="txtLoginName" runat="server" MaxLength="12" autocomplete="on" AutoCompleteType="Enabled"
                                            onfocus="disableautocompletion(this.id);" EnableViewState="False" CssClass="form_txt"
                                            ValidationGroup="login"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtLoginName"
                                            ErrorMessage="User Name Required" SetFocusOnError="True" Width="1px" Display="Dynamic"
                                            ValidationGroup="login">*</asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="clear_br">
                                </div>
                                <div class="row">
                                    <div class="log_col_Left">
                                        <asp:Label ID="lblPassword" runat="server" Text="पासवर्ड" CssClass="form_lbl"></asp:Label>
                                    </div>
                                    <div class="log_col">
                                        <asp:TextBox ID="txtPassword" runat="server" MaxLength="40" Font-Names="Arial" TextMode="Password"
                                            onfocus="disableautocompletion(this.id);" EnableViewState="False" autocomplete="on" AutoCompleteType="Enabled"
                                            CssClass="form_txt" ValidationGroup="login"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                                            ErrorMessage="Password Required" SetFocusOnError="True" Display="Dynamic" ValidationGroup="login">*</asp:RequiredFieldValidator><br />
                                    </div>
                                </div>
                                <div class="clear_br">
                                </div>
                                <div class="row">
                                    <div class="log_col_Left">
                                        <img alt="" src="utility_JpegImage.aspx" />
                                    </div>
                                    <div class="log_col">
                                        <asp:TextBox ID="CodeNumberTextBox" runat="server" Font-Names="Arial Unicode MS"
                                            CssClass="form_txt" onfocus="disableautocompletion(this.id);" MaxLength="6"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="CodeNumberTextBox"
                                            CssClass="form_lbl_red_s" Display="Dynamic" ErrorMessage="कृपया, सदर जागे मध्ये सांकेतिक अक्षरे भरू नका."
                                            Font-Bold="True" SetFocusOnError="true" ValidationExpression="^[ A-Za-z0-9{}]*$"
                                            ValidationGroup="login" Width="122px"></asp:RegularExpressionValidator><br />
                                        <br />
                                        <asp:Label ID="Label5" runat="server" CssClass="form_lbl" Text="दिलेली सांकेतिक अक्षरे भरा."></asp:Label>
                                    </div>
                                </div>
                                <div class="clear_br">
                                </div>
                                <center>
                                    <asp:Button ID="cmdLogin" runat="server" TabIndex="0" OnClientClick="EncryptPass()"
                                        OnClick="cmdLogin_Click" Text="लॉगिन" CssClass="form_lbl" ValidationGroup="login" />

                                     <asp:Button ID="btnParichay" runat="server" TabIndex="0" 
                                        Text="परिचय लॉगिन" CssClass="form_lbl" OnClick="btnParichay_Click"  />
                                </center>
                                <div class="clear_br">
                                </div>
                                <center>
                                    <asp:HyperLink ID="hprHelpDesk" runat="server" ForeColor="blue" Font-Underline="true"
                                        NavigateUrl="~/Downloads/HelpDesk.pdf">विभाग निहाय मदत कक्षाची संपर्क माहिती.</asp:HyperLink>
                                    <br />
                                    <br />
                                    <asp:HyperLink ID="hprLink" runat="server" ForeColor="blue" Font-Underline="true"
                                        NavigateUrl="~/Downloads/Signature_ESDS.msi">Download New ActiveX Componenet</asp:HyperLink>


                                    <br />
                                    <br />

                                    <asp:Label ID="lblserver" runat="server" Font-Bold="True" Font-Size="Large" ForeColor="Blue"></asp:Label>

                                </center>
                                <%-- <marquee direction="left" scrollamount="5" loop="true" width="100%" onmouseover="this.stop();" onmouseout="this.start();" >
<asp:Label id="lblMarquee" runat="server" Text="सर्व ई-फेरफार वापरकर्त्यांना कळविण्यात येते कि सदर आज्ञावली २१/१०/२०१५ रोजी रात्री ८ पासून १० वाजेपर्यंत पर्यंत वापरू नये. " ForeColor="Red" Font-Bold="True" Font-Names="Sakal Marathi"></asp:Label>
</marquee>--%>
                                <asp:Label ID="lblattemptno" runat="server" ForeColor="Red"></asp:Label>
                                <asp:Label ID="lblerror" runat="server" CssClass="form_lbl_red_s" ForeColor="Red"></asp:Label>&nbsp;
                                <asp:Label ID="Errormsg" runat="server" CssClass="form_lbl_red_s"></asp:Label>
                                <center>
                                    &nbsp;<br />
                                </center>
                                <cc1:ValidatorCalloutExtender ID="vceUserName" runat="server" TargetControlID="rfvUserName">
                                </cc1:ValidatorCalloutExtender>
                                <cc1:ValidatorCalloutExtender ID="vcePassword" runat="server" TargetControlID="rfvPassword">
                                </cc1:ValidatorCalloutExtender>
                                <asp:HiddenField ID="hfhp" runat="server" />
                                <asp:HiddenField ID="HiddenField1" runat="server" />
                                <div style="display: none">
                                    <div class="clear">
                                    </div>
                                    <div class="row">
                                        <div class="log_col_Left">
                                            <asp:Label ID="lblnewpass" runat="server" CssClass="form_lbl" Text="नाविन पासवर्ड"
                                                Visible="false"></asp:Label>
                                        </div>
                                        <div class="log_col">
                                            <asp:TextBox ID="txtnewpass" runat="server" AutoCompleteType="Enabled" CssClass="form_txt"
                                                EnableViewState="False" Font-Names="Arial" MaxLength="12" onfocus="disableautocompletion(this.id);"
                                                TextMode="Password" Visible="false"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="clear">
                                    </div>
                                    <div class="row">
                                        <div class="log_col_Left">
                                            <asp:Label ID="lblconfirmpass" runat="server" CssClass="form_lbl" Text="नाविन पासवर्ड कंफर्म करा"
                                                Visible="false"></asp:Label>
                                        </div>
                                        <div class="log_col">
                                            <asp:TextBox ID="txtconfirmpass" runat="server" AutoCompleteType="Enabled" CssClass="form_txt"
                                                EnableViewState="False" Font-Names="Arial" MaxLength="12" onfocus="disableautocompletion(this.id);"
                                                TextMode="Password" Visible="false">a</asp:TextBox>
                                        </div>
                                        <div class="clear">
                                        </div>
                                    </div>
                                    <asp:RadioButton ID="rbmul" runat="server" Text="Mul" AutoPostBack="True" Visible="False"
                                        CssClass="form_lbl" />&nbsp;<asp:RadioButton ID="rbhav" runat="server" Text="hav"
                                            AutoPostBack="True" Visible="False" CssClass="form_lbl" />
                                    <asp:DropDownList ID="ddldistrict" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddldistrict_SelectedIndexChanged"
                                        CssClass="form_drptxt" Visible="False">
                                    </asp:DropDownList>
                                    <asp:DropDownList ID="ddltaluka" runat="server" AppendDataBoundItems="True" AutoPostBack="True"
                                        OnSelectedIndexChanged="ddltaluka_SelectedIndexChanged" CssClass="form_drptxt"
                                        Visible="False">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <%-- <div >
                                    <img id="imageMahasulDiwas" width="210px" height="210px" alt="" src="Image/Mahsul_diwas.gif">
                                   
                             </div>--%>
                        <%--   <div style="float: left; width: 20%">
                            <div style="margin-left: 10px; margin-top: 10px;">
                               <div style="margin-left: 10px; margin-top: 10px;">
                                   <asp:Label ID="Label1" runat="server" CssClass="blinking" Text="प्रलंबीत फेरफार मार्गदर्शिका तक्ता" Font-Bold="True" Font-Size="Large"></asp:Label>                          
                                </div>
                                <div style="margin-left: 10px; margin-top: 10px;">
                                    <a id="LinkButton1" class="form_lbl" href="Downloads/Pralambit-Ferfar%20Cases%20-%20Same%20Survey%20-%20Same%20Mutation%20Type.pdf" style="font-size: large; ">तक्ता १ : प्रलंबीत सर्वे क्रमांकावर त्याच फेरफार प्रकारचा फेरफार पुन्हा घेणे</a>                                   
                                </div>
                                 <div style="margin-left: 10px; margin-top: 10px;">                                   
                                     <a id="LinkButton4" class="form_lbl"  href="Downloads/Pralambit%20Ferfar%20Cases%20-%20Other%20Mutations.pdf" style="font-size: large; text-decoration: underline;">तक्ता २ : प्रलंबीत सर्वे क्रमांकावर घेता येणारे व न घेता येणारे फेरफार प्रकार </a>
                                </div>
                            </div>
                        </div>--%>
                        <br />
                        <br />
                    </asp:Panel>
                </ContentTemplate>

            </asp:UpdatePanel>


            <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
                <ProgressTemplate>


                    <div id="blur">

                        <asp:Panel ID="PanelProgress" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
                            <br />
                            <img src="Image/process.gif" alt="loading..." width="200px" height="300px" />
                            <div class="clear_br">
                            </div>

                        </asp:Panel>
                    </div>



                </ProgressTemplate>
            </asp:UpdateProgress>

        </div>
    </div>

    <asp:HiddenField ID="hfSpeed" runat="server" />
</asp:Content>
