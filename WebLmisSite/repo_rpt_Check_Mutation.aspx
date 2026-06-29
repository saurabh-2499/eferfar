<%@ Page Language="C#" AutoEventWireup="true" Async="true"  CodeFile="repo_rpt_Check_Mutation.aspx.cs" Inherits="rpt_Check_Mutation" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>फ़ेरफ़ार माहिती पडताळणी अहवाल</title>
  
     <script src="Javascript/mfs100-9.0.2.6.js" type="text/javascript"></script>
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
            secugen_lic = '<%= Session["secugen_key"].ToString() %>';
            
            params += "&licstr=" + encodeURIComponent(secugen_lic);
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


        function fnCapture0_secugen(succFunc, failFunc) {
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

            debugger;
            var salt = '<%= Session["SaltStr_mutsave"].ToString() %>';
               // var objThumb = document.getElementById("objFP").MinTextData;
               var objThumb = document.getElementById("objFP").value;
               var objThumb_width = document.getElementById("FPImage2").width;
               var objThumb_height = document.getElementById("FPImage2").height;
               if (objThumb_width == 0 || objThumb_height == 0) {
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

            try {
                var salt = '<%= Session["SaltStr_mutsave"].ToString() %>';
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
                debugger;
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
        // -->

    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Label ID="lblHead" runat="server"></asp:Label>
        <br />      
        <center>
        <asp:Panel ID="pnl_Login" runat="server" Visible="false" Width="45%" BorderWidth="1px">
                <div class="login_box">
                    <div id="page_header">
                        <asp:Label ID="Label3" runat="server" Text="ग्राम महसूल अधिकारी यांची ठसा पडताळणी" Font-Bold="True" BackColor="#3399FF" Font-Names="Sakal Marathi"></asp:Label>
                    </div>
                    <div class="row">
                        <div class="log_col_Left">
                            <br />
                            <asp:Label ID="Label4" runat="server" Text="सेवार्थ आयडी:" CssClass="form_lbl" Font-Bold="True" Font-Names="Sakal Marathi" Font-Size="Medium"></asp:Label>
                            &nbsp;<asp:Label ID="txtsevarth_id" runat="server" Font-Names="Sakal Marathi"></asp:Label>
                        </div>
                        <div class="log_col">
                        </div>
                    </div>
                    <%-- <div class="clear">
            </div>
            <div class="row">
                <div class="log_col">
                    <asp:Label ID="Label6" runat="server" Text="साधन निवडा :" CssClass="form_lbl"></asp:Label></div>
                <div class="log_col">
                    <select name="dev" id="dev" class="form_txtdrp">                       
                        <option value="1" selected="selected">फ़.डी.यु०२</option>
                        <option value="2">फ़.डी.यु०३</option>
                                                <option value="3">फ़.डी.यु०४</option>                       
                      
                    </select>
                    <br />
                    <input id="Button2" name="open" onclick="fnOpenDevice();" type="button" value="साधन चालु करा"
                        class="form_lbl" />
                </div>
            </div>--%>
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
                                        class="form_lbl" style="padding: 0px 24px; border-radius: 5px; border: 1px solid rgb(0, 255, 255); border-image: none; text-align: center;
 color: rgb(255, 255, 255); text-decoration: none; vertical-align: top; display: inline-block; visibility: visible; min-height: 30px; min-width: 96px; text-shadow: 0px 1px #154c86;
  background-clip: padding-box; background-color: green; background-image: linear-gradient(to bottom,rgba(255,255,255,.3),rgba(255,255,255,0) 50%,rgba(0,0,0,.12) 51%,rgba(0,0,0,.04));
   box-shadow: inset 0px 1px rgba(255,255,255,0.4), 0px 1px 2px rgba(0,0,0,0.2); mouse-m" />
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
				onclick="fnCapture0_secugen(succOne, failureFunc);"/>  
                <object id="OBJECT" border="1" classid="CLSID:D547FDD7-82F6-44e8-AFBA-7553ADCEE7C8"
                    codebase="http:///127.0.0.1/BioMetricWebSite/Forms/sgfplibx.ocx#version=3.5.0.0"
                    name="objFP" style="left: 0px; visibility: hidden; width: 1px; top: 0px;" visible="false">
                    <param name="_Version" value="131073"/>
                    <param name="_ExtentX" value="2646"/>
                    <param name="_ExtentY" value="1323"/>
                    <param name="_StockProps" value="64"/>
                    <param name="CodeName" value="3"/>
                    <param name="MinutiaeMode" value="768"/>
                </object>
                                </div>
                                 <div class="clear">
                                <br />
                            </div>
                                <div class="column_big_smargin">
                                    <input id="Button4" name="btnCapture1" onclick="fnCapture0_secugen(succOne, failureFunc);" type="button" value="बोटांचा ठसा"
                                        class="form_lbl" />
                                    <br />
                                    <br />
                                    <asp:Button ID="Button5" runat="server" OnClientClick="SubmitsEncry_secugen();" OnClick="btnCaptureThumb_secugen_Click" Text="बोटांचा ठसा तपसा"
                                        CssClass="form_lbl" />
                                </div>
                            </div>
                            

                        </asp:Panel>

                    <div class="clear">
                    </div>
                    <center>
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
                    </center>
                    <center>
                        &nbsp;
                
                    </center>
                    <center>
                        <input name="min2" id="min2" type="hidden" />
                    </center>                   
                     <div style="display: none">
                        <asp:Label ID="Label5" runat="server" Text="min1 :" Visible="False"></asp:Label>
                        <input name="min1" id="min1" type="hidden" />
                        <asp:Label ID="Label7" runat="server" Text="min2 :" Visible="False"></asp:Label>
                        <input name="btnCapture2" onclick="fnCapture1();" style="visibility: hidden; width: 13px; height: 11px"
                            type="button" value="Capture" />
                    </div>                 
                </div>

                      </asp:Panel>
      </center>
    <center style="color: #ff6633; background-color: #ccffff">
        पूर्वावलोकन पडताळणी योग्य असल्यास "माहिती बरोबर आहे" बटन क्लिक करा आणि पडताळणी योग्य
        नसल्यास "माहिती बरोबर नाही" बटन क्लिक करा
        </center>
        <center>
            <br />
            <asp:Label ID="Label8" runat="server" Font-Bold="True" Text="शेरा :"></asp:Label>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="txtRemark" runat="server" Height="91px" TextMode="MultiLine" Width="507px"></asp:TextBox>
            <br />
            <br />
            <asp:Panel runat="server" Enabled="false" ID="pnl1">
        <asp:Button ID="btnCorrect" runat="server" Font-Names="Sakal Marathi" Text="माहिती बरोबर आहे" Height="31px" Width="130px" OnClick="btnCorrect_Click" Enabled="False" />&nbsp;
        <asp:Button ID="btnIncorrect" runat="server" Font-Names="Sakal Marathi" Text="माहिती बरोबर नाही" Height="32px" Width="131px" OnClick="btnIncorrect_Click" Enabled="False" />
        </asp:Panel>
                </center>
        <br />
        <asp:Label ID="lblrpt" runat="server" ></asp:Label>
    </div>
        <hr />
        <div style="text-align:center">
            <center>
                 <asp:GridView ID="grdPinList" runat="server" AutoGenerateColumns="False" TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4" OnSelectedIndexChanging="grdPinList_SelectedIndexChanging" >
             <Columns>    
                    
                                <asp:CommandField SelectText="पूर्वावलोकन" ShowSelectButton="True" />
                  <asp:TemplateField HeaderText="ccode" meta:resourcekey="TemplateFieldResource13" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblccode" runat="server" Text='<%# Eval("ccode") %>' CssClass="form_lbl"
                                            meta:resourcekey="lblvillageResource1"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="पिन" meta:resourcekey="TemplateFieldResource13">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin" runat="server" Text='<%# Eval("pin") %>' CssClass="form_lbl"
                                            meta:resourcekey="lblvillageResource1"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                  <asp:TemplateField HeaderText="पिन1" meta:resourcekey="TemplateFieldResource13">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin1" runat="server" Text='<%# Eval("pin1") %>' CssClass="form_lbl"
                                            meta:resourcekey="lblvillageResource1"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                 <asp:TemplateField  HeaderText="पिन2" meta:resourcekey="TemplateFieldResource13">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin2" runat="server" Text='<%# Eval("pin2") %>'  ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                   <asp:TemplateField HeaderText="पिन3"  meta:resourcekey="TemplateFieldResource13">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin3" runat="server" Text='<%# Eval("pin3") %>'  ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                  <asp:TemplateField HeaderText="पिन4" meta:resourcekey="TemplateFieldResource13">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin4" runat="server" Text='<%# Eval("pin4") %>' CssClass="form_lbl"
                                            meta:resourcekey="lblvillageResource1"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                  <asp:TemplateField HeaderText="पिन5" meta:resourcekey="TemplateFieldResource13">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin5" runat="server" Text='<%# Eval("pin5") %>' CssClass="form_lbl"
                                            meta:resourcekey="lblvillageResource1"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                  <asp:TemplateField HeaderText="पिन6" meta:resourcekey="TemplateFieldResource13">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin6" runat="server" Text='<%# Eval("pin6") %>' CssClass="form_lbl"
                                            meta:resourcekey="lblvillageResource1"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                  <asp:TemplateField HeaderText="पिन7" meta:resourcekey="TemplateFieldResource13">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin7" runat="server" Text='<%# Eval("pin7") %>' CssClass="form_lbl"
                                            meta:resourcekey="lblvillageResource1"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                  <asp:TemplateField HeaderText="पिन8" meta:resourcekey="TemplateFieldResource13">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin8" runat="server" Text='<%# Eval("pin8") %>' CssClass="form_lbl"
                                            meta:resourcekey="lblvillageResource1"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                 </Columns>
              <FooterStyle CssClass="gridfooter" />
                <PagerStyle CssClass="gridpager" />
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
                <AlternatingRowStyle BackColor="#B8D1F3" />
    </asp:GridView>
            </center>
        </div>
                    <asp:HiddenField ID="HDThumb" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="HDThumbstr" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="txtFName" runat="server" />  
    </form>
</body>
</html>
