<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/newmasterweblmis.master"
     CodeFile="utility_frmVerify_mantra.aspx.cs" Inherits="frmVerify_mantra" Title=".::राष्ट्रीय  भूमि अभिलेख आधुनिकीकरण कार्यक्रम,महाराष्ट्र राज्य::." %>

<%@ OutputCache Location="None" VaryByParam="None" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   <script src="Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
<script src="Javascript/jqFancyTransitions.1.8.min.js" type="text/javascript"></script>
     <script src="jquery-2.2.4.js" type="text/javascript"></script>
    <script src="LegendScript.js" type="text/javascript"></script>
    <script src="Javascript/aes.js"  type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        // Template Format
        var TEMPLATE_FORMAT_ANSI378 = 256;
        var TEMPLATE_FORMAT_SG400 = 512;
        var TEMPLATE_FORMAT_ISO19794 = 768;

        var quality = 60; //(1 to 100) (recommanded minimum 55)
        var timeout = 10; // seconds (minimum=10(recommanded), maximum=60, unlimited=0 )

        var template_1 = "";
        var template_2 = "";

        //var secugen_lic = "Z3TMtcHxHFozsMwAx6itUuUYj74aGMpwbK1e/2nxL3wRnUldFX4orRQPau73YBsY";
        //var params = "licstr=" + encodeURIComponent(secugen_lic);


        function succMatch(result) {
            //var	threshold = $('#sl1').slider('getValue');
            var threshold = '100';//getElementById('#sl1');
            if (result.ErrorCode == 0) {
                if (result.MatchingScore >= threshold)
                    alert("MATCHED !!! (" + result.MatchingScore + ")");
                else
                    alert("NOT MATCHED ?? (" + result.MatchingScore + ")");
            }
            else {
                alert("Error Scanning Fingerprint ErrorCode = " + result.ErrorCode);
            }
        }
        function succTwo(result) {
            if (result.ErrorCode == 0) {
                /* 	Display BMP data in image tag
                    BMP data is in base 64 format 
                */
                if (result != null && result.BMPBase64.length > 0) {
                    document.getElementById("image2").src = "data:image/bmp;base64," + result.BMPBase64;
                }
                template_2 = result.TemplateBase64;
            }
            else {
                alert("Error Scanning Fingerprint ErrorCode = " + result.ErrorCode);
            }
        }
        function succOne(result) {
            if (result.ErrorCode == 0) {
                /* 	Display BMP data in image tag
                    BMP data is in base 64 format 
                */
                if (result != null && result.BMPBase64.length > 0) {
                    // alert(result.TemplateBase64);
                    document.getElementById("image1").src = "data:image/bmp;base64," + result.BMPBase64;
                    document.getElementById("<%=HDThumb.ClientID %>").value = result.TemplateBase64;
           // alert(document.getElementById("<%=HDThumb.ClientID %>").value);

        }
        template_1 = result.TemplateBase64;
    }
    else {
        alert("Error Scanning Fingerprint ErrorCode = " + result.ErrorCode);
    }
}
function failureFunc(error) {
}
function matchScore(succFunc, failFunc) {

    if (template_1 == "" || template_2 == "") {
        alert("Please scan two fingers to verify!!");
        return;
    }
    var uri = "https://localhost:8000/SGIMatchScore";
    var params = "template1=" + encodeURIComponent(template_1);
    params += "&template2=" + encodeURIComponent(template_2);
    var secugen_lic = '<%= Session["secugen_key"].ToString() %>';
    params	+= "&licstr=" + encodeURIComponent(secugen_lic);
    params += "&templateFormat=" + "ISO";
    $.ajax(
        {
            url: uri,
            type: "POST",
            cache: false,
            data: params,
            dataType: "json",
            success: function (result) { succMatch(result); },
            error: function (xhr, status, error) { (error); }
        });
}

        function capture_img(succFunc, failFunc) {
            var uri = "https://localhost:8000/SGIFPCapture";
            // var params = "Quality=" + "60";
            var secugen_lic = '<%= Session["secugen_key"].ToString() %>';
           
            var params	= "licstr=" + encodeURIComponent(secugen_lic);
            $.ajax(
                {
                    url: uri,
                    type: "POST",
                    data: params,
                    cache: false,
                    dataType: "json",
                    success: function (result) { succFunc(result); },
                    error: function (xhr, status, error) { failFunc(error); }
                });
        }

        function fnOpenDevice() {
            document.getElementById("objFP").DeviceID = -1;
            document.getElementById("objFP").CodeName = document.getElementById("dev").value;
            document.getElementById("objFP").MinutiaeMode = 768;
            document.getElementById("OBJECT1").DeviceID = -1;
            document.getElementById("OBJECT1").CodeName = document.getElementById("dev").value;
            document.getElementById("OBJECT1").MinutiaeMode = 768;

        }

        function fnOpenDevice_secugen() {
            document.getElementById("objFP1").DeviceID = -1;
            document.getElementById("objFP1").CodeName = document.getElementById("dev").value;
            document.getElementById("objFP1").MinutiaeMode = 768;
            document.getElementById("OBJECT2").DeviceID = -1;
            document.getElementById("OBJECT2").CodeName = document.getElementById("dev").value;
            document.getElementById("OBJECT2").MinutiaeMode = 768;

        }

        //function fnCapture(idx)
        //{
        //	document.form1.objFP[idx].Capture();
        //	var result = document.form1.objFP[idx].ErrorCode;
        //	if (result == 0)
        //	{	
        //		//var strimg1 = objFP.ImageTextData;
        //	    
        //		var strmin = document.form1.objFP[idx].MinTextData;
        //		
        //        if (0 == idx)
        //            document.form1.min1.value = strmin;
        //        else
        //            document.form1.min2.value = strmin;

        // }
        //	else if(result == '57')
        //	{
        //	    alert("अंगठा बायोमॅटिंक वर ठेवा..!");
        //	}
        //	else if(result == '2')
        //	{
        //	    alert("Please Click On Open Device");
        //	}	
        //	
        //	return;
        //}


        function fnCapture0() {
            document.getElementById("objFP").Capture();
            var result = document.getElementById("objFP").ErrorCode;

            if (result == 0) {
                var strmin = document.getElementById("objFP").MinTextData;
                document.getElementById("min1").value = strmin;

            }
            else if (result == '57') {
                alert("अंगठा बायोमॅटिंक वर ठेवा..!");
            }
            else if (result == '2') {
                alert("Please Click On Open Device");
            }

            return;
        }


        function fnCapture0_secugen() {

            document.getElementById("objFP1").Capture();

            var result = document.getElementById("objFP1").ErrorCode;

            if (result == 0) {
                var strmin = document.getElementById("objFP1").MinTextData;
            }
            else if (result == '57') {
                alert("अंगठा बायोमॅटिंक वर ठेवा..!");
            }
            else if (result == '2') {
                alert("Please Click On Open Device");
            }

            return;
        }


        function fnCapture1() {
            document.getElementById("OBJECT1").Capture();
            var result = document.getElementById("OBJECT1").ErrorCode;

            if (result == 0) {
                var strmin = document.getElementById("OBJECT1").MinTextData;
                // document.getElementById("min2").value = strmin;

            }
            else if (result == '57') {
                alert("अंगठा बायोमॅटिंक वर ठेवा..!");
            }
            else if (result == '2') {
                alert("Please Click On Open Device");
            }

            return;
        }


        function fnCapture1_secugen() {
            document.getElementById("OBJECT2").Capture();
            var result = document.getElementById("OBJECT2").ErrorCode;

            if (result == 0) {
                var strmin = document.getElementById("OBJECT2").MinTextData;
                document.getElementById("min2").value = strmin;

            }
            else if (result == '57') {
                alert("अंगठा बायोमॅटिंक वर ठेवा..!");
            }
            else if (result == '2') {
                alert("Please Click On Open Device");
            }

            return;
        }



        function SubmitsEncry() {

          //  debugger;
            var salt = '<%= Session["SaltStr"].ToString() %>';
            var objThumb = document.getElementById("<%=HDThumb.ClientID %>").value;
           // alert(objThumb);
            if (objThumb == "") {
                alert('Please  Provide  Thumb.');
                return false;
            }
            else {
                var key = CryptoJS.enc.Utf8.parse('7061737323313233');
                var iv = CryptoJS.enc.Utf8.parse('7061737323313233');


                var encryptedThumb1 = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(objThumb + salt), key,
                {
                    keySize: 128 / 8,
                    iv: iv,
                    mode: CryptoJS.mode.CBC,
                    padding: CryptoJS.pad.Pkcs7
                });



                document.getElementById("<%=HDThumb.ClientID %>").value = encryptedThumb1;
                //                document.getElementById("<%=HDThumbstr.ClientID %>").value =salt;              

            }
        }


        function SubmitsEncry_secugen() {

            debugger;
            try{
                var salt = '<%= Session["SaltStr"].ToString() %>';
                var objThumb = document.getElementById("<%=HDThumb.ClientID %>").value;
                //alert(objThumb);
                if (objThumb == "") {
                    alert('Please  Provide  Thumb.');
                    return false;
                }
                else {
                    var key = CryptoJS.enc.Utf8.parse('7061737323313233');
                    var iv = CryptoJS.enc.Utf8.parse('7061737323313233');


                    var encryptedThumb1 = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(objThumb + salt), key,
                    {
                        keySize: 128 / 8,
                        iv: iv,
                        mode: CryptoJS.mode.CBC,
                        padding: CryptoJS.pad.Pkcs7
                    });

             

                    document.getElementById("<%=HDThumb.ClientID %>").value = encryptedThumb1;
                   // alert(document.getElementById("<%=HDThumb.ClientID %>").value);

                }
            }
            catch (err) {
                alert(err.message);
            }
        }


     

         function Capturebio() {
             try {
                 //debugger;
                 document.getElementById("FPImage2").CodeName = 5;
                 var res = CaptureFinger(quality, timeout);
                 if (res.httpStaus) {
                     if (res.data.ErrorCode == "0") {
                         // document.getElementById('<%=txtFName.ClientID%>').value = res.data.IsoTemplate;
                        document.getElementById('<%=HDThumb.ClientID%>').value = res.data.IsoTemplate;
                        document.getElementById('FPImage2').src = "data:image/bmp;base64," + res.data.BitmapData;
                        document.getElementById('FPImage2').style.display = 'block';
                        document.getElementById('objFP').style.display = 'none';
                        document.getElementById("objFP").value = res.data.IsoTemplate

                    }
                }
                else {
                    alert(res.err);
                }
            }
            catch (e) {
                alert(e);
            }
            return false;
        }


        //----------------------------------------------------secugen capture code----------------------------------------------------

        //----------------------------------------------Precision capture code----------------------------------------------------------


        function SubmitsEncry_precision() {

            debugger;
            var salt = '<%= Session["SaltStr"].ToString() %>';
            var objThumb = document.getElementById('<%=HDThumb.ClientID%>').value;

            if (objThumb == "") {
                alert('Please  Provide  Thumb.');
                return false;
            }
            else {
                var key = CryptoJS.enc.Utf8.parse('7061737323313233');
                var iv = CryptoJS.enc.Utf8.parse('7061737323313233');


                var encryptedThumb1 = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(objThumb + salt), key,
                {
                    keySize: 128 / 8,
                    iv: iv,
                    mode: CryptoJS.mode.CBC,
                    padding: CryptoJS.pad.Pkcs7
                });


                document.getElementById("<%=HDThumb.ClientID %>").value = encryptedThumb1;

            }
        }
        function cleardata() {
            //document.getElementById('txterrorcode').value = "";
           // document.getElementById('txtisotemplate').value = "";
           // document.getElementById('txtisoimage').value = "";
           // document.getElementById('txtsdkversion').value = "";
           // document.getElementById('txtnfiq').value = "";
           // document.getElementById('txtserialnumber').value = "";
           // document.getElementById('txtscnrstatus').value = "";
           // document.getElementById('txtmodel').value = "";
          //  document.getElementById('txtdeviceid').value = "";
          //  document.getElementById('txtmake').value = "";
           // document.getElementById('txtfingerstatus').value = "";
          //  document.getElementById('txtskey').value = "";
        }
        function CheckScanner() {

            cleardata();
            var res = DeviceInfo();

            if (res.ServerStatus == "true") {
                if (res.IsScannerConnected) {
                    alert("Scanner Connected");
                    document.getElementById('txtscnrstatus').value = res.IsScannerConnected;
                    document.getElementById('txtsdkversion').value = res.Version;
                    document.getElementById('txtserialnumber').value = res.SerialNumber;
                    document.getElementById('txtmodel').value = res.Model;
                    document.getElementById('txtmake').value = res.Make;
                    document.getElementById('txtfingerstatus').value = res.IsFingerDetected;
                    document.getElementById('txtdeviceid').value = res.DeviceID;
                }
                else {
                    document.getElementById('txterrorcode').value = res.IsScannerConnected;
                    alert("Scanner not connected");
                }
            } else {
                alert(res.ServerStatus);
            }
            return false;
        }
        function VerificationCapture() {
           
            document.getElementById("myImg").src = "Images/thumb.gif";
            var enableencryption = 'false';
            var blenc = (enableencryption == 'true');
            var request = {
                "EnableEncryption": blenc
            };
            cleardata();
            //alert("Capture Count:");
            var res = Capture(request);

            if (res.ServerStatus == "true") {
                if (res.ErrorCode == "0") {
                    document.getElementById('<%=HDThumb.ClientID%>').value = res.Feature;
                    alert("Fingerprint Captured Succesfully");
                    //document.getElementById('txterrorcode').value = res.ErrorCode;
                    //document.getElementById('txtisotemplate').value = res.Feature;
                    //document.getElementById('txtisoimage').value = res.StringImage;
                   // document.getElementById('txtnfiq').value = res.NFIQValue;
                   // document.getElementById('txtskey').value = res.SessionID;

                   
                    //document.getElementById('FPImage3').src = "data:image/bmp;base64," + res.Feature;
                    //document.getElementById('FPImage3').style.display = 'block';
                    //document.getElementById('objFP3').style.display = 'none';
                    //document.getElementById("objFP3").value = res.Feature
                }
                else {
                    // document.getElementById('txterrorcode').value = res.ErrorCode;
                    document.getElementById("myImg").src = "Images/thumb1.gif";
                    alert("Fingerprint capture failed");
                   
                }
            } else {
                alert(res.ServerStatus);
            }

            return false;
            //}, 5000);
        }

        function ExecuteCommand() {

            var path = document.getElementById('txtexepath').value;
            var request = {
                "Command": path
            };
            cleardata();
            //alert("Capture Count:");
            var res = Execute(request);

            if (res.ServerStatus == "true") {
                if (res.ErrorCode == "0") {
                    alert("Executable executed Succesfully");
                    //document.getElementById('txterrorcode').value = res.ErrorCode;
                }
                else {
                   // document.getElementById('txterrorcode').value = res.ErrorCode;
                    alert("Executable execution failed");
                }
            } else {
                alert(res.ServerStatus);
            }

            return false;
            //}, 5000);
        }



        $(document).ready(function () {
            document.getElementById('txtexepath').value = '';
        });

    </script>

    <div id="site_main_content">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnl_Login" runat="server">
                    <div class="login_box">
                        <div id="page_header">
                            <asp:Label ID="Label3" runat="server" Text="प्रवेश पटल"></asp:Label>
                        </div>
                        <div class="row">
                            <div class="log_col_Left">
                                <asp:Label ID="Label4" runat="server" Text="सेवार्थ आयडी:" CssClass="form_lbl"></asp:Label>
                            </div>
                            <div class="log_col">
                                <asp:TextBox ID="txtsevarth_id" runat="server" CssClass="form_txt" Enabled="false"></asp:TextBox>
                            </div>
                        </div>
                          <div class="clear">
                                <br />
                            </div>
                        <div class="row">
                            <div class="log_col_Left">
                                <asp:Label ID="Label1" runat="server" Text="साधन निवडा :" CssClass="form_lbl"></asp:Label>
                            </div>
                            <div class="log_col">
                                <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
                                    <asp:ListItem>Mantra</asp:ListItem>
                                    <asp:ListItem>Secugen</asp:ListItem>                                    
                                    <asp:ListItem>Precision</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                           <div class="clear">
                                <br />
                            </div>
                        <asp:Panel ID="pnl_mantra" runat="server" Visible="true">
                            <div class="row">
                                <div class="column_big_smargin" style="text-align: center">
                                    <object id="objFP" border="1" classid="CLSID:D547FDD7-82F6-44e8-AFBA-7553ADCEE7C8"
                                        codebase="http://127.0.0.1/BioMetricWebSite/Forms/sgfplibx.ocx#version=3.5.0.0"
                                        height="182" name="objFP" style="left: 0px; width: 130px; top: 0px; height: 182px"
                                        width="149">
                                        <param name="_Version" value="131073" />
                                        <param name="_ExtentX" value="2646" />
                                        <param name="_ExtentY" value="1323" />
                                        <param name="_StockProps" value="64" />
                                        <param name="CodeName" value="3" />
                                        <param name="MinutiaeMode" value="768" />
                                    </object>
                                    <object id="OBJECT1" border="1" classid="CLSID:D547FDD7-82F6-44e8-AFBA-7553ADCEE7C8"
                                        codebase="http:///127.0.0.1/BioMetricWebSite/Forms/sgfplibx.ocx#version=3.5.0.0"
                                        name="objFP" style="left: 0px; visibility: hidden; width: 1px; top: 0px;" visible="false">
                                        <param name="_Version" value="131073" />
                                        <param name="_ExtentX" value="2646" />
                                        <param name="_ExtentY" value="1323" />
                                        <param name="_StockProps" value="64" />
                                        <param name="CodeName" value="3" />
                                        <param name="MinutiaeMode" value="768" />
                                    </object>
                                    <center>
                                        <img border="2" id="FPImage2" alt="Fingerpint Image" style="width: 130px; height: 182px; display: none"
                                            src="" /></center>
                                </div>
                                <div class="column_big_smargin" style="text-align: center">
                                    <input id="Button1" name="btnCapture1" onclick="Capturebio();" type="button" value="बोटांचा ठसा"
                                        class="form_lbl" style="padding: 0px 24px; border-radius: 5px; border: 1px solid rgb(0, 255, 255); border-image: none; text-align: center; color: rgb(255, 255, 255); text-decoration: none; vertical-align: top; display: inline-block; visibility: visible; min-height: 30px; min-width: 96px; text-shadow: 0px 1px #154c86; background-clip: padding-box; background-color: green; background-image: linear-gradient(to bottom,rgba(255,255,255,.3),rgba(255,255,255,0) 50%,rgba(0,0,0,.12) 51%,rgba(0,0,0,.04)); box-shadow: inset 0px 1px rgba(255,255,255,0.4), 0px 1px 2px rgba(0,0,0,0.2); mouse-m" />
                                    <asp:Button ID="btnCaptureThumb" runat="server" OnClientClick="SubmitsEncry();" OnClick="btnCaptureThumb_Click"
                                        Text="बोटांचा ठसा तपसा" CssClass="form_lbl" />
                                    <%--<asp:Button ID="btnCaptureThumb" runat="server"  OnClick="btnCaptureThumb_Click"
                        Text="बोटांचा ठसा तपसा" CssClass="form_lbl" />--%>
                                </div>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="pnl_secugen" runat="server" Visible="false">               

                         
                            <div class="row">
                                <div class="column_big_smargin" style="text-align: center">
                                     <img class="easyui-tooltip" style="width: 100%; max-width: 200px; border-radius: 15px"
				id="image1" alt="FingerPrint" src="Image/thumb.gif"
				onclick="capture_img(succOne, failureFunc)"/>  
                <object id="OBJECT" border="1" classid="CLSID:D547FDD7-82F6-44e8-AFBA-7553ADCEE7C8"
                    codebase="http:///127.0.0.1/BioMetricWebSite/Forms/sgfplibx.ocx#version=3.5.0.0"
                    name="objFP" style="left: 0px; visibility: hidden; width: 1px; top: 0px;" visible="false">
                    <param name="_Version" value="131073">
                    <param name="_ExtentX" value="2646">
                    <param name="_ExtentY" value="1323">
                    <param name="_StockProps" value="64">
                    <param name="CodeName" value="3">
                    <param name="MinutiaeMode" value="768">
                </object>
                                  
                                </div>
                                 <div class="clear">
                                <br />
                            </div>
                                <div class="column_big_smargin">
                                    <input id="Button4" name="btnCapture1" onclick="capture_img(succOne, failureFunc)" type="button" value="बोटांचा ठसा"
                                        class="form_lbl" />
                                     <asp:Button ID="Button2" runat="server" CssClass="form_lbl" OnClick="btnCaptureThumb_secugen_Click" OnClientClick="SubmitsEncry_secugen();" Text="बोटांचा ठसा तपसा" />
							
                                    <br />
                                    <br />
                                </div>
                            </div>

                        </asp:Panel>

                         <asp:Panel ID="pnlPrecision" runat="server" Visible="false">

                               <%--<div class="column_big_smargin" style="text-align: center">
                                    <object id="objFP3" border="1" classid="CLSID:D547FDD7-82F6-44e8-AFBA-7553ADCEE7C8"
                                        codebase="http://127.0.0.1/BioMetricWebSite/Forms/sgfplibx.ocx#version=3.5.0.0"
                                        height="182" name="objFP" style="left: 0px; width: 130px; top: 0px; height: 182px"
                                        width="149">
                                        <param name="_Version" value="131073" />
                                        <param name="_ExtentX" value="2646" />
                                        <param name="_ExtentY" value="1323" />
                                        <param name="_StockProps" value="64" />
                                        <param name="CodeName" value="3" />
                                        <param name="MinutiaeMode" value="768" />
                                    </object>
                                    <object id="OBJECT3" border="1" classid="CLSID:D547FDD7-82F6-44e8-AFBA-7553ADCEE7C8"
                                        codebase="http:///127.0.0.1/BioMetricWebSite/Forms/sgfplibx.ocx#version=3.5.0.0"
                                        name="objFP" style="left: 0px; visibility: hidden; width: 1px; top: 0px;" visible="false">
                                        <param name="_Version" value="131073" />
                                        <param name="_ExtentX" value="2646" />
                                        <param name="_ExtentY" value="1323" />
                                        <param name="_StockProps" value="64" />
                                        <param name="CodeName" value="3" />
                                        <param name="MinutiaeMode" value="768" />
                                    </object>
                                    <%--<center>
                                        <img border="2" id="FPImage3" alt="Fingerpint Image" style="width: 130px; height: 182px; display: none"
                                            src="" /></center>
                                </div>
										--%>	 
										
                             <table width="100%">
							<%--<tr>
								<td width="220px">
									Fingerprint ISO Template:
								</td>
								<td colspan = "6">
									<textarea type="text" value="" id="txtisotemplate" style="width: 78%; height:60px; " readonly="readonly" class="form-control" /> </textarea>
								</td>
							</tr>
							<tr>
								<td>
									Fingerprint ISO Image:
								</td>
								<td colspan = "6">
									<textarea type="text" value="" id="txtisoimage" style="width: 78%; height:80px;" readonly="readonly" class="form-control" /> </textarea>
								</td>
							</tr>--%>	
                                 
                                 <caption>
                                     <img id="myImg" height="350" src="Images/thumb1.gif" width="300"> </img></caption>
							
						</table>
                             <br/>
                             <input type="submit" id="btnGetFeature" value="बोटांचा ठसा" class="btn btn-primary btn-200" onclick="this.disabled = true; this.value = 'Please Wait...'; var res = VerificationCapture(); this.value = 'बोटांचा ठसा'; this.disabled = false; return res;" />
										   
                               <asp:Button ID="Button5" runat="server" CssClass="form_lbl" OnClick="btnCaptureThumb_secugen_Click" OnClientClick="SubmitsEncry_precision();" Text="बोटांचा ठसा तपसा" />
										   
                             </asp:Panel>

                        <div class="clear">
                            <br />
                        </div>
                        <center>
                            <asp:Label ID="lblMessage" runat="server" CssClass="form_lbl_red_s"></asp:Label>
                        </center>
                        <center>
                            <asp:Button ID="btnLogin" runat="server" OnClick="btnLogin_Click" Text="पुढे जा"
                                class="form_lbl" Visible="False" />&nbsp;
                <asp:Button ID="btnchangepwd" runat="server" Text="पासवर्ड बदला" OnClick="btnchangepwd_Click"
                    class="form_lbl" Visible="False" />&nbsp;
                        </center>
                        <center>
                            <input name="min2" id="min2" type="hidden" />
                        </center>
                        <asp:HiddenField ID="min123" runat="server" />
                        <asp:HiddenField ID="hfDatabase" runat="server" />
                        <asp:HiddenField ID="hfSchema" runat="server" />
                        <asp:HiddenField ID="hfTalukaCode" runat="server" />
                        <asp:HiddenField ID="hfDistrict" runat="server" />
                        <asp:HiddenField ID="hfDistrictCode" runat="server" />
                        <asp:HiddenField ID="hfTalukaName" runat="server" />
                        <asp:HiddenField ID="HDThumb" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="HDThumbstr" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="txtFName" runat="server" />
                        <div style="display: none">
                            <asp:Label ID="Label5" runat="server" Text="min1 :" Visible="False"></asp:Label>
                            <input name="min1" id="min1" type="hidden" />
                            <asp:Label ID="Label7" runat="server" Text="min2 :" Visible="False"></asp:Label>
                            <input name="btnCapture2" onclick="fnCapture1_secugen();" style="visibility: hidden; width: 13px; height: 11px"
                                type="button" value="Capture" />
                        </div>
                    </div>

                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>

    </div>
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
</asp:Content>
