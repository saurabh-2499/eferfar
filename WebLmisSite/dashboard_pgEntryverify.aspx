<%@ Page EnableEventValidation="false" Language="C#" MasterPageFile="~/circlemaster.master"
    AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true" CodeFile="dashboard_pgEntryverify.aspx.cs"
    Inherits="pgEntryverify" Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."
    Culture="auto" meta:resourcekey="PageResource1" UICulture="auto" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=10.2.3600.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ OutputCache Location="None" VaryByParam="None" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <script src="Javascript/mfs100-9.0.2.6.js" type="text/javascript"></script>
     <script src="Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="Javascript/jqFancyTransitions.1.8.min.js" type="text/javascript"></script> 
     <script src="jquery-2.2.4.js" type="text/javascript"></script>
      <script src="LegendScript.js" type="text/javascript"></script>
    <script src="Javascript/aes.js"  type="text/javascript"></script>
    <script type="text/javascript" language="javascript">

        function RejectWarasMSG() {
            var mut_name = '<%= Session["mut_name"].ToString() %>';
            if (mut_name == 'वारस') {
                //if (confirm('आपण निवडलेला फेरफार हा वारस आहे व आपण हा फेरफार नामंजूर करत आहात, यामुळे या फेरफाराने परिणाम होणारे सर्व गट/ सर्वे क्रमांक एकाच वेळेस नामंजूर होतील. त्यामुळे आपणास असे करणे मान्य असल्यास "OK" या बटनावर क्लिक करा.')) {
                //    return true;
                //}
                //else {
                //    return false;
                //}
            }
        }
       <%-- function MultipleUserLogin() {
            if (confirm('जर तुम्ही दुसऱ्या मशीनवरून काम करत असाल तर आपल्या या लॉगिन ने पूर्वीचे लॉगिन हे लॉग आउट होईल अन्यथा आपणास पुढे काम करता येणार नाही.\n आपणास तरीही लॉगिन करावयाचे आहे का?')) {
                document.getElementById("<%=hfMultipleUsers.ClientID %>").value = "true";
            }
            else {
                window.location = window.location.protocol + '//' + window.location.hostname + '/eferfar2beta/logout.aspx';
            }
        }--%>
        // - DATA SIGNING 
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
                            var count = certificte.BulkDataSign89(villagecode, sevarth, pk, dbnm, schema,'C');
                            document.getElementById("<%=hf_dbnm.ClientID %>").value = '';
                            newwin.close();
                            if (c == undefined) {
                               // window.open("repo_pg712.aspx");
                               // window.open("repo_Report_6D.aspx");
                            }
                        }
                    }
            catch (e) {
                document.getElementById("<%= hfSign_DSD.ClientID %>").value = 'false';
                        newwin.close();
                        alert("An exception occurred !! Error name: " + e.name + ". Error message: " + e.message);
                       
                    }
        }


        //function open_new_window(c) {           
        //                        window.open("repo_pg712.aspx");
        //                        window.open("repo_pg712Changes.aspx?isPreview=false");                          
        //        }

        function Activex_single() {
            try {

                var certificte = new ActiveXObject("pdfSigner.Class1");

                var c = certificte.certificate_token();
                var pk = '<%= Session["pk"].ToString() %>';


                if (c.split('#')[0] == pk) {

                    var flag = '<%= Session["IsSigned"].ToString() %>';

                    if (flag == 'True') {


                        var cnc = document.getElementById("<%= hfconcatnatestr.ClientID %>").value;
                         var sevarth = '<%= Session["pk"].ToString() %>';
                         var cert = new ActiveXObject("pdfSigner.Class1");

                         document.getElementById("<%= hfSignDataString.ClientID %>").value = cert.SignDataString(cnc, sevarth);

                      
                        }

                       // alert("कृपया, \"साईन करा\" या बटनावर पुन्हा क्लिक करा.");
                    }
                    else {
                        alert('तुम्ही चुकीची डिजिटल सिग्नेचर वापरात आहात..');
                    }
                }
            catch (ex) {
                document.getElementById("<%= hfSign_DSD.ClientID %>").value = 'false';
                    alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
                    document.getElementById("<%= hfSign.ClientID %>").value = 'false';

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

                function data_sign_dsd() {
                    try {

                        var certificte = new ActiveXObject("pdfSigner.Class1");

                        var c = certificte.certificate_token();
                        var pk = '<%= Session["pk"].ToString() %>';


                    if (c.split('#')[0] == pk) {

                        var flag = '<%= Session["IsSigned"].ToString() %>';

                        if (flag == 'True') {


                            var cnc = document.getElementById("<%= hfconcatnatestr_dsd.ClientID %>").value;
                       // var cnc_form12 = document.getElementById("<%= hfconcatnatestr_form12_dsd.ClientID %>").value;
                        var sevarth = '<%= Session["pk"].ToString() %>';
                        var cert = new ActiveXObject("pdfSigner.Class1");

                        document.getElementById("<%= hfSignDataString_dsd.ClientID %>").value = cert.SignDataString(cnc, sevarth);
                        //document.getElementById("<%= hfSignDataString_form12_dsd.ClientID %>").value = cert.SignDataString(cnc_form12, sevarth);
                    }

                        alert("कृपया, \"फेरफार योग्यरीत्या प्रमाणित झाला\" या पर्यायावर पुन्हा क्लिक करा.");
                }
                else {
                    alert('तुम्ही चुकीची डिजिटल सिग्नेचर वापरात आहात..');
                }
            }
            catch (ex) {
                alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
                document.getElementById("<%= hfSign_DSD.ClientID %>").value = 'false';

            }
        }
           <%--     function verify() {
                    try {
                        var check = document.getElementById("<%= hfCheckData.ClientID %>").value;
                        if (check == '1') {
                            check_version();
                        }
                        var pk = document.getElementById("<%= hfTalathiPublicKey.ClientID %>").value;
                        var signed = document.getElementById("<%= hfRorSignedString.ClientID %>").value;
                        var hf_verify = document.getElementById("<%= hf_verify.ClientID %>").value;
                        var dbname = document.getElementById("<%=hf_dbnm.ClientID %>").value;
                        var schema = '<%= Session["SchemaName"].ToString() %>';
                        var ccode = document.getElementById("<%= hf_villagecode.ClientID %>").value;
                        var pin = document.getElementById("<%= hfpin.ClientID %>").value;
                        var pin1 = document.getElementById("<%= hfpin1.ClientID %>").value;
                        var pin2 = document.getElementById("<%= hfpin2.ClientID %>").value;
                        var pin3 = document.getElementById("<%= hfpin3.ClientID %>").value;
                        var pin4 = document.getElementById("<%= hfpin4.ClientID %>").value;
                        var pin5 = document.getElementById("<%= hfpin5.ClientID %>").value;
                        var pin6 = document.getElementById("<%= hfpin6.ClientID %>").value;
                        var pin7 = document.getElementById("<%= hfpin7.ClientID %>").value;
                        var pin8 = document.getElementById("<%= hfpin8.ClientID %>").value;
                        if (signed != '' && pk != '') {
                            var certificte1 = new ActiveXObject("pdfSigner.Class1");
                            var c = certificte1.VerifySign99(ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, pk, signed, dbname, schema);
                            document.getElementById("<%=hf_dbnm.ClientID %>").value = "";
                            if (c == "1") {
                                if (hf_verify == 'True') {
                                    // alert(" तपासलेली माहिती बरोबर आहे. ");
                                    document.getElementById("<%=btn_checklist.ClientID%>").disabled = false;
                                    document.getElementById("<%=hfc.ClientID%>").value = "True";
                                }
                                else {
                                    // alert(" तपासलेली माहिती चुकिची आहे. ");
                                    document.getElementById("<%=btn_checklist.ClientID%>").disabled = true;
                                    document.getElementById("<%=btn_certify.ClientID%>").disabled = true;
                                    document.getElementById("<%=btn_mutation_cancel.ClientID%>").disabled = true;
                                    document.getElementById("<%=hfc.ClientID%>").value = "False";
                                }
                            }
                            else {
                               // alert(" तपासलेली माहिती बरोबर आहे. ");
                                document.getElementById("<%=btn_checklist.ClientID%>").disabled = false;
                               document.getElementById("<%=hfc.ClientID%>").value = "True";
                           }
                       }
                       else {
                           document.getElementById("<%=hfc.ClientID%>").value = "True";
                            // alert(" तपासलेली माहिती बरोबर आहे. ");
                        }
                    }
                    catch (e) {
                       
                alert("An exception occurred !! Error name: " + e.name + ". Error message: " + e.message);
            }
        }--%>



        function ECT() {
            var txt = "प्रतिबंधीत सर्व्हे / गट क्रमांक";
            var disp_txt;
            var disp_DBA;
            if (document.getElementById("<%=hfRptName.ClientID%>").value == 'अहवाल - १') {
               disp_txt = txt + "\n ७/१२ वरील क्षेत्र व खातेदारांसमोरील नमूद एकूण क्षेत्र यामध्ये तफावत निर्माण होत असल्यामुळे हा फेरफार प्रमाणित करता येणार नाही. तथापि ७/१२ वरील क्षेत्र व खातेदारांचे क्षेत्र हे मेळात असणे गरजेचे आहे, त्यामुळे फेरफार दुरुस्ती (रि-एन्ट्री) अथवा फेरफार नामंजूर या पर्यायाचा वापर करावा. \n";

           }

           else if (document.getElementById("<%=hfRptName.ClientID%>").value != '') {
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
           //biometric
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
            var secugen_lic = '<%= Session["secugen_key"].ToString() %>';
            var uri = "https://localhost:8000/SGIMatchScore";
            var params = "template1=" + encodeURIComponent(template_1);
            params += "&template2=" + encodeURIComponent(template_2);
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
               try{
                   var uri = "https://localhost:8000/SGIFPCapture";
                   var params = "Quality=" + "60";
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
               catch(ex)
               {
                   alert(ex.message);
               }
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
               var salt = '<%= Session["SaltStrNew"].ToString() %>';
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

                var tmp = '';
               function RORConfirmation(e)
                {                   
                    if (tmp == 'Y')
                    {
                       //16-11-2023
                        <%--if (!confirm('प्रमाणित केलेला ७/१२ हा मी प्रत्यक्ष बघितला आहे.\n\nटीप :\n१) सदर ७/१२ हा योग्यरीत्या प्रमाणित झाला असल्यास "OK" बटन क्लीक करा.\n२) सदर ७/१२ हा योग्यरीत्या प्रमाणित झाला नसल्यास "Cancel" बटन क्लीक करा.'))
                        {
                            document.getElementById("<%=hfCRemark.ClientID %>").value = "STOP";
                            return false;
                        }
                        else
                        {--%>
                            tmp = '';
                            return true;
                        //}
                    }
                    else
                    {
                        document.getElementById("<%=hfCRemark.ClientID %>").value = "712";
                        tmp = 'Y';
                        return true;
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



                // -->
                //

            </script>

            <asp:Panel ID="pnl2" runat="server" Visible="false">
                <asp:MultiView ID="MultiView1" runat="server">
                    <asp:View ID="View2" runat="server">
                        <div>
                            <center>
                                <div style="float: left;">
                                    <asp:LinkButton ID="lnkODUReport" runat="server" OnClick="lnkODUReport_Click">ओ.डी.यु मधुन घेतलेल्या नोंदींचा अहवाल तपासण्यासाठी येथे क्लीक करा (सदर अहवाल मंडळ अधिकारी   यांनी वरचेवर तपासावयाचा आहे)</asp:LinkButton>
                                </div>
                                <div style="float: left; height: 60px; margin-left: 10%; margin-top: -2%;">
                                    <%--<asp:Image ID="Image1" runat="server" ImageUrl="~/Image/read.png.png" width="75px" height="60px" OnClick="imgbtnsms_Click"/>--%>
                                   <asp:ImageButton ID="imgbtnsms" runat="server" Height="60px" ImageUrl="~/Image/read.png" OnClick="imgbtnsms_Click" />
                                </div>
                                <div style="float: left; border-radius: 50%; width: 30px; height: 25px; background-color: red; text-align: center; vertical-align: middle; margin-top: -2%;">
                                    <asp:Label ID="lblsmsmsg1" runat="server" Text=""></asp:Label>
                                </div>
                                <div style="float: left; margin-top: -2%;">
                                    <asp:Label ID="lblsmsmsg2" runat="server" Text=""></asp:Label>
                                </div>

                                <br />
                                <table>
                                    <tr>

                                        <td style="width: 54px; height: 1px;" valign="top">
                                            <asp:Button ID="btnAvailableForCertififcation" runat="server" BackColor="Transparent" ForeColor="Black" BorderColor="Black" Text="प्रमाणीत करण्यास उपलब्ध" OnClick="btnAvailableForCertififcation_Click" />

                                        </td>
                                        <td style="width: 54px; height: 1px;" valign="top">
                                            <asp:Button ID="btnCertified" runat="server" BackColor="Green" BorderColor="Black" ForeColor="Black" Text="प्रमाणित झालेले" OnClick="btnCertified_Click" />

                                        </td>

                                        <td style="width: 54px; height: 1px;" valign="top">
                                            <asp:Button ID="btnUnmature" runat="server" BackColor="Gray" BorderColor="Black" ForeColor="Black" Text="नोटीस बजाउन १५ दिवस न झालेले" OnClick="btnUnmature_Click" />

                                        </td>
                                        <%-- <td style="width: 54px; height: 1px;" valign="top">
                                        <asp:Button ID="btnNotoceNotGenerated" runat="server" BackColor="lightskyblue" BorderColor="Black" ForeColor="Black" Text="नोटीस तयार न केलेले" OnClick="btnNotoceNotGenerated_Click"    />
                                        
                                    </td> --%>

                                        <td style="width: 54px; height: 1px;" valign="top">
                                            <asp:Button ID="btnNoticeNotServed" runat="server" BackColor="powderblue" BorderColor="Black" ForeColor="Black" Text="नोटीस न बजावलेले" OnClick="btnNotoceNotServed_Click" />

                                        </td>

                                        <td style="width: 54px; height: 1px;" valign="top">
                                            <asp:Button ID="btnObjection" runat="server" BackColor="crimson" BorderColor="Black" ForeColor="Black" Text="आक्षेप असलेले" OnClick="btnObjection_Click" />

                                        </td>

                                        <td style="width: 54px; height: 1px;" valign="top">
                                            <asp:Button ID="btnObjectionNotGiven" runat="server" BackColor="DarkKhaki" BorderColor="Black" ForeColor="Black" Text="हरकत न भरलेले" OnClick="btnObjectionNotGiven_Click" />

                                        </td>

                                        <td style="width: 54px; height: 1px;" valign="top">
                                            <asp:Button ID="btnPreviewFailed" runat="server" BackColor="PeachPuff" BorderColor="Black" ForeColor="Black" Text="सर्कल पूर्वावलोकन नामंजूर" OnClick="btnPreviewFailed_Click" />

                                        </td>


                                    </tr>

                                </table>
                            </center>
                        </div>
                        <asp:Panel ID="Panel10" runat="server">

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
                                <asp:Label ID="lblferfar" runat="server" Text="फ़ेरफ़ार क्रंमाक:" Font-Bold="true" CssClass="form_lbl" Visible="false"></asp:Label>
                                <asp:DropDownList ID="ddlferfar" Height="25px" runat="server" CssClass="form_lbl" AutoPostBack="true" Visible="false" OnSelectedIndexChanged="ddlferfar_SelectedIndexChanged">
                                </asp:DropDownList>

                                <asp:Label ID="lblReEntryLimit" runat="server" Font-Bold="true" CssClass="form_lbl" Text="" ForeColor="Green"></asp:Label>
                                <br />
                               
                                  <asp:Button ID="btnIndex2" runat="server" OnClick="btnIndex2_Click" Text="इंडेक्स-II" Enabled="false"
                                    CssClass="form_lbl" />
                                  <asp:Button ID="btnScanDocs" runat="server" OnClick="btnScanDocs_Click" Text="स्कॅन्ड डॉक्युमेंट्स" Enabled="false"
                                    CssClass="form_lbl" />
                                <asp:Button ID="btn_report_6" runat="server" OnClick="btn_report_6_Click" Text="फ़ेरफ़ार रजिस्ट्रर"
                                    CssClass="form_lbl" />
                                <asp:Button ID="btn_Talathi_remark" runat="server" Text="तलाठि शेरा" OnClick="btn_Talathi_remark_Click"
                                    CssClass="form_lbl" />
                                <asp:Button ID="btn_7_12" runat="server" Text="७/१२ पहा" OnClick="btn_7_12_Click"
                                    CssClass="form_lbl" />
                                <asp:Button ID="btnStayOnObjection" runat="server" CssClass="form_lbl"  Text="स्थगिती आदेश" Enabled="False" OnClick="btnStayOnObjection_Click" />
                                <asp:Button ID="btnCancelStay" runat="server" CssClass="form_lbl"  Text="स्थगिती आदेश रद्द" Enabled="False" OnClick="btnCancelStay_Click" />
                                <asp:Button ID="btnJudgement" runat="server" CssClass="form_lbl" OnClick="btnJudgement_Click" Text="हरकतीसंबंधी शेरा " Enabled="False" />
                                 <asp:Button ID="btn_checklist" runat="server" Text="पडताळणी सुची" OnClick="btn_checklist_Click"
                                    CssClass="form_lbl" />
                                <asp:Button ID="btn_certify" runat="server" Text="फेरफार प्रमाणीत करणे" OnClick="btn_certify_Click" OnClientClick="return CheckSign();"
                                    CssClass="form_lbl" Width="204px" />
                                <asp:Button ID="btn_mutation_cancel" runat="server" Text="फेरफार नामंजुर करणे" OnClick="btn_mutation_cancel_Click" OnClientClick="return CheckSign();"
                                    CssClass="form_lbl" />
                            </center>
                            <center>
                                <asp:Label ID="lblstr" runat="server"></asp:Label>
                            </center>
                            <br />
                            <asp:Panel ID="Panel3" runat="server">
                                <asp:GridView ID="gdvCertify" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                    OnRowCommand="gdvCertify_RowCommand"
                                    BorderWidth="1px" TabIndex="3" CssClass="grid"
                                    meta:resourcekey="gdvCertifyResource1" OnRowDataBound="gdvCertify_RowDataBound" OnDataBound="gdvCertify_DataBound">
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
                                        <asp:TemplateField HeaderText="पूर्वावलोकन" meta:resourcekey="TemplateFieldResource51">
                                            <ItemTemplate>
                                                <asp:Button ID="Preview" runat="server" Text="पूर्वावलोकन" Enabled="false" CommandName="Preview"
                                                    CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" OnClick="Preview_Click1" />
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="पूर्वावलोकन शेरा" meta:resourcekey="TemplateFieldResource51">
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
                                        <asp:BoundField DataField="mut_date" HeaderText="फ़ेरफ़ार दिनांक" ControlStyle-CssClass="form_lbl">
                                            <ControlStyle CssClass="form_lbl" />
                                        </asp:BoundField>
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

                                       <%-- <asp:TemplateField HeaderText="ULPIN (Active)"  meta:resourcekey="TemplateFieldResource18">
                                            <ItemTemplate>
                                                <asp:Label ID="lblULPIN" runat="server" Text='<%# Eval("ulpin_string") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumnResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ULPIN (InActive)"  meta:resourcekey="TemplateFieldResource18">
                                            <ItemTemplate>
                                                <asp:Label ID="Label8" runat="server" Text='<%# Eval("ulpin_inactive") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumnResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Parent ULPIN (InActive)"  meta:resourcekey="TemplateFieldResource18">
                                            <ItemTemplate>
                                                <asp:Label ID="Label9" runat="server" Text='<%# Eval("parent_ulpin") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumnResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="सर्वे क्रमांक" Visible="False" meta:resourcekey="TemplateFieldResource18">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn" runat="server" Text='<%# Eval("pin") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumnResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="गाव नमुना ७ ऑनलाईन उपलब्ध करणे">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox2"  runat="server" AutoPostBack="True" OnClick="RORConfirmation(event);"  OnCheckedChanged="CheckBox2_CheckedChanged" />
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
                                        <asp:BoundField DataField="notice_issue_date" NullDisplayText="नोटीस बजावलेली नाही" HeaderText="नोटीस बजावल्याचा दिनांक" ControlStyle-CssClass="form_lbl">
                                            <ControlStyle CssClass="form_lbl" />
                                        </asp:BoundField>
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
                                           <asp:TemplateField Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lbltable_name" runat="server" CssClass="form_lbl"
                                                    Text='<%# Eval("table_name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="notice_inti_date" NullDisplayText="नोटीस काढलेली नाही" HeaderText="नोटीस काढल्याचा दिनांक" ControlStyle-CssClass="form_lbl">
                                            <ControlStyle CssClass="form_lbl" />
                                        </asp:BoundField>
                                    </Columns>
                                    <FooterStyle CssClass="gridfooter" />
                                    <PagerStyle CssClass="gridpager" />
                                    <SelectedRowStyle CssClass="gridselectdrow" BackColor="#FF80FF" BorderColor="#400000" />
                                    <HeaderStyle CssClass="gridheader1" />
                                    <RowStyle CssClass="gridrow" />
                                </asp:GridView>

                                <br />
                                   <asp:Repeater ID="rptPager" runat="server">
                                <ItemTemplate>
                                    <asp:LinkButton Font-Size="Large" ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' OnClick="Page_Changed"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:Repeater>

                            &nbsp;
                            <asp:Button ID="Button6" CssClass="form_lbl"  runat="server" Text="डॅशबोर्ड अद्यावत करा" OnClick="Button6_Click" />

                            </asp:Panel>
                         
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
                            <%--<asp:Label ID="lbltext1" runat="server" CssClass="form_b_color" Text="ग्राम महसूल अधिकारी यांच्या कडे  प्राप्त झालेले प्ररंतु  मंजुरीसाठी उपलब्ध नसलेले  फ़ेरफ़ार"></asp:Label><br />
                <asp:GridView ID="gdvPendingMutation" runat="server" AutoGenerateColumns="False"
                    CellPadding="4" BorderWidth="1px" TabIndex="3" CssClass="grid" meta:resourcekey="gdvPendingMutationResource1">
                    <Columns>
                        <asp:TemplateField HeaderText="गाव" meta:resourcekey="TemplateFieldResource27">
                            <ItemTemplate>
                                <asp:Label ID="lblvillage" runat="server" CssClass="form_lbl" Text='<%# Eval("village_name") %>'
                                    meta:resourcekey="lblvillageResource2"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फ़ेरफ़ार क्र्माक" meta:resourcekey="TemplateFieldResource28">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn0" runat="server" CssClass="form_lbl" Text='<%# Eval("mut_no") %>'
                                    meta:resourcekey="lblColumn0Resource2"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फ़ेरफ़ाराचे प्रकार" meta:resourcekey="TemplateFieldResource29">
                            <ItemTemplate>
                                <asp:Label ID="lblmut_name" runat="server" CssClass="form_lbl" Text='<%# Eval("mut_name") %>'
                                    meta:resourcekey="lblmut_nameResource2"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्वे क्रमांक" meta:resourcekey="TemplateFieldResource30">
                            <ItemTemplate>
                                <asp:Label ID="lblpins" runat="server" CssClass="form_lbl" Text='<%# Eval("pincase") %>'
                                    meta:resourcekey="lblpinsResource2"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
                <div class="clear">
                    <br />
                </div>--%>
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
                        <%--<asp:Label ID="lbltext1" runat="server" CssClass="form_b_color" Text="ग्राम महसूल अधिकारी यांच्या कडे  प्राप्त झालेले प्ररंतु  मंजुरीसाठी उपलब्ध नसलेले  फ़ेरफ़ार"></asp:Label><br />
                <asp:GridView ID="gdvPendingMutation" runat="server" AutoGenerateColumns="False"
                    CellPadding="4" BorderWidth="1px" TabIndex="3" CssClass="grid" meta:resourcekey="gdvPendingMutationResource1">
                    <Columns>
                        <asp:TemplateField HeaderText="गाव" meta:resourcekey="TemplateFieldResource27">
                            <ItemTemplate>
                                <asp:Label ID="lblvillage" runat="server" CssClass="form_lbl" Text='<%# Eval("village_name") %>'
                                    meta:resourcekey="lblvillageResource2"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फ़ेरफ़ार क्र्माक" meta:resourcekey="TemplateFieldResource28">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn0" runat="server" CssClass="form_lbl" Text='<%# Eval("mut_no") %>'
                                    meta:resourcekey="lblColumn0Resource2"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फ़ेरफ़ाराचे प्रकार" meta:resourcekey="TemplateFieldResource29">
                            <ItemTemplate>
                                <asp:Label ID="lblmut_name" runat="server" CssClass="form_lbl" Text='<%# Eval("mut_name") %>'
                                    meta:resourcekey="lblmut_nameResource2"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्वे क्रमांक" meta:resourcekey="TemplateFieldResource30">
                            <ItemTemplate>
                                <asp:Label ID="lblpins" runat="server" CssClass="form_lbl" Text='<%# Eval("pincase") %>' meta:resourcekey="lblpinsResource2"&gt; <FOOTERSTYLE CssClass="gridfooter" /><PAGERSTYLE CssClass="gridpager" /><SELECTEDROWSTYLE CssClass="gridselectdrow" /><HEADERSTYLE CssClass="gridheader" /><ROWSTYLE CssClass="gridrow" /><DIV class="clear"><BR /></DIV>--%&gt; <DIV class="row" __designer:dtid="1407374883553449"><DIV class="column_womargin" __designer:dtid="1407374883553450"><asp:Label id="Label5" runat="server" Text="व्यवहाराचा तपशील" CssClass="form_lbl" __designer:dtid="1407374883553451" Visible="False"></asp:Label></DIV><asp:TextBox id="txtdealnew" runat="server" __designer:dtid="1407374883553452" Visible="False" Width="1011px" Height="45px" TextMode="MultiLine" Enabled="false"></asp:TextBox> </DIV><DIV class="clear" __designer:dtid="1407374883553453"><BR __designer:dtid="1407374883553454" /></DIV><CENTER __designer:dtid="1407374883553455"><asp:HiddenField id="hfSignature" runat="server" __designer:dtid="1407374883553456"></asp:HiddenField> </CENTER></asp:Panel> </asp:View> <asp:View id="viewCircledeal" runat="server" __designer:dtid="1407374883553457"><asp:Panel id="Panel22" runat="server" __designer:dtid="1407374883553458" Width="835px" Height="210px" meta:resourcekey="Panel22Resource1"><DIV class="row" __designer:dtid="1407374883553459"><CENTER __designer:dtid="1407374883553460"><asp:Button id="btnSave" onclick="btnSave_Click" runat="server" Text="साठवा" CssClass="form_lbl" __designer:dtid="1407374883553461" meta:resourcekey="btnSaveResource1"></asp:Button> <asp:Button id="btnExit" onclick="btnDealExit_Click" runat="server" Text="बाहेर पडा" CssClass="form_lbl" __designer:dtid="1407374883553462" meta:resourcekey="btnExitResource1"></asp:Button> </CENTER></DIV><DIV class="clear_br" __designer:dtid="1407374883553463"></DIV><DIV class="row" __designer:dtid="1407374883553464"><DIV class="column_womargin1" __designer:dtid="1407374883553465"><asp:Label id="Label32" runat="server" Text="सर्कल शेरा" CssClass="form_lbl_med" __designer:dtid="1407374883553466" meta:resourcekey="Label32Resource1"></asp:Label> </DIV><asp:TextBox id="txtcricleDeal" runat="server" CssClass="form_txt_query" __designer:dtid="1407374883553467" Width="1012px" meta:resourcekey="txtcricleDealResource1"></asp:TextBox> </DIV></asp:Panel> <%--<marquee style="font-weight: bold; font-size: 13px; color: #006600"></marquee>--%>
                    </asp:View>
                    <asp:View ID="viewCircledeal" runat="server">
                        <asp:Panel ID="Panel22" runat="server" Height="210px" Width="835px" meta:resourcekey="Panel22Resource1">
                            <div class="row">
                                <center>
                                    <asp:Button ID="btnSave" runat="server" Text="साठवा" OnClick="btnSave_Click" CssClass="form_lbl"
                                        meta:resourcekey="btnSaveResource1" OnClientClick="RejectWarasMSG()" />
                                    <%--<asp:Button ID="btnExit" runat="server" Text="बाहेर पडा" OnClick="btnDealExit_Click"
                                        CssClass="form_lbl" meta:resourcekey="btnExitResource1" />--%>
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
                        <%--<marquee style="font-weight: bold; font-size: 13px; color: #006600"></marquee>--%>
                    </asp:View>
                </asp:MultiView>
            </asp:Panel>
            <%-- <div class="clear_br">
            </div>--%>
            <%--   <asp:MultiView ID="MultiView2" runat="server">
                <asp:View ID="ViewDeal" runat="server">
                    <asp:Panel ID="Panel1" runat="server" Height="210px" Width="835px" meta:resourcekey="Panel1Resource1">
                        <div class="row">
                            <center>
                                <asp:Button ID="btnDealExit" runat="server" Text="बाहेर पडा" OnClick="btnDealExit_Click"
                                    TabIndex="5" CssClass="form_lbl" meta:resourcekey="btnDealExitResource1" />
                            </center>
                        </div>
                        <div class="clear_br">
                        </div>
                        <div class="row">
                            <div class="column_womargin1">
                                <asp:Label ID="Label2" runat="server" Text="तलाठि शेरा" CssClass="form_lbl_med" meta:resourcekey="Label2Resource1"></asp:Label>
                            </div>
                            <asp:TextBox ID="txtDeal" runat="server" TabIndex="4" CssClass="form_txt_query" meta:resourcekey="txtDealResource1"></asp:TextBox>
                        </div>
                    </asp:Panel>
                    <%-- <marquee style="font-weight: bold; font-size: 13px; color: #006600">!!!!! युजरने व्हेरीफ़ै बटन वापरुन नंतर सर्टीफ़ै बटन क्लीक करावे !!!!!</marquee>
                </asp:View>



            </asp:MultiView>--%>


            <%-- seema--%>
            <div id="divpopup" class="ontop_cirlce">
                <div style="background-color: white; position: fixed; left: 15%; top: 30%; min-height: 10%; min-width: 30%; border: 2px solid orange;">
                    <center>
                        <table>
                             <tr>
                                <td style="width: 30px"></td>
                                <td style="width: 800px; color: red;">सर्कल यांसकडून ग्राम महसूल अधिकारी यांस सुचना : </td>
                                <td style="width: 60px"></td>
                            </tr>

                            <tr>
                                <td style="color: black;">
                                    <%-- <asp:Label ID="lblremarkco" runat="server" Text="शेरा"  CssClass="form_lbl_med" ></asp:Label>--%></td>
                                <td>
                                    <asp:TextBox ID="txtremark" runat="server" CssClass="form_txt_query" TextMode="MultiLine" BorderColor="Blue" BorderWidth="1" Width="800px" Height="200px"></asp:TextBox>

                                </td>
                                <td>
                                    <asp:Button ID="btnsaveremark" runat="server" Text="साठवा" OnClick="btnsaveremark_Click"
                                        CssClass="form_lbl" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 30px"></td>
                                <td style="width: 800px"></td>
                                <td style="width: 60px"></td>
                            </tr>
                            <tr>
                                <td>१)</td>
                                <td style="color: black;">पूर्वावलोकन नुसार फेरफार प्रमाणित केला व फेरफाराचा अंमल ७/१२ वर योग्य रीत्या
                    झाला.
                                </td>
                                <td>
                                    <asp:RadioButton ID="rdo_yes" runat="server" ForeColor="white" AutoPostBack="True" OnCheckedChanged="rdo_yes_CheckedChanged" /></td>

                            </tr>

                            <tr>
                                <td>२)</td>
                                <td style="color: black;">पूर्वावलोकन नुसार फेरफार प्रमाणित केला व फेरफाराचा अंमल ७/१२ वर योग्य रीत्या
                    झाला नाही.</td>
                                <td>
                                    <asp:RadioButton ID="rdo_no" runat="server" ForeColor="orange" AutoPostBack="True" OnCheckedChanged="rdo_no_CheckedChanged" /></td>
                            </tr>

                           
                        </table>
                    </center>
                </div>
            </div>
            <%-- seema--%>


                <div id="divpopup_msg" class="ontop_cirlce">
                <div style="background-color: white; position: absolute; left: 10%; top: 30%; min-height: 10%; min-width: 30%; border: 2px solid orange;margin-right:10%">
                    <center>
                          <asp:Label ID="lblMIS_msg" runat="server" Text="" CssClass="form_lbl_med" ></asp:Label>
                        <asp:Button ID="btnClose" runat="server" Text="मागे जा" OnClick="btnClose_Click"
                                        CssClass="form_lbl" />
                    </center>
                </div>
            </div>
            <%-- seema--%>


            <div id="divpopupCOEh" class="ontop_cirlce">
               
                    <br />
                    <br />
                    <br />
                    <br />
                    <center>
                        <asp:Panel ID="pnlCOEh" runat="server" Visible="False" BorderWidth="2px" Width="80%" BorderColor="Orange" BorderStyle="Solid">
                            <br />
                            <div class="row">

                                <center>
                                    <h2>फेरफार प्रमाणित केला व फेरफाराचा अंमल ७/१२ वर योग्यरीत्या झाला नाही.</h2>
                                </center>
                            </div>
                            <div class="clear_br">

                                <br />
                            </div>
                            <div class="row">
                                <center>
                                    फेरफाराचा अंमल ७/१२ वर योग्यरीत्या न झाल्याची माहिती :&nbsp;&nbsp;<asp:TextBox ID="txtCOEh" runat="server" TextMode="MultiLine" Width="60%" Height="100px"  BorderColor="OrangeRed" BorderStyle="Double" BackColor="Wheat"></asp:TextBox>
                                    <div class="clear_br"></div>
                                    <asp:Button ID="btnCOEhSave" runat="server" Text="साठवा" OnClick="btnCOEhSave_Click" />&nbsp;&nbsp;<asp:Button ID="btnCOEh" runat="server" Text="मागे जा" OnClick="btnCOEh_Click" />
                                    
                                </center>
                            </div>
                            <br />

                        </asp:Panel>
                    </center>
               <%-- </div>--%>
            </div>

            <div id="divpopup_bio" class="ontop_cirlce">
                <%-- <div style="background-color: white; position: fixed; left: 25%; top: 35%; min-height: 60%; min-width: 50%;  border: 2px solid orange;">--%>
                <div style="background-color: white; position: fixed; left: 20%; top: 10%; height: 750px; width: 60%; border: 2px solid orange;">
                    <br />
                   <div style="text-align :right"> <p>
  <input type="button" onclick="document.getElementById('divpopup_bio').style.display = 'none';" value="Close [x]" />
</p></div>
                    <br />
                    <%-- <center>  <asp:Panel ID="pnl_Login" runat="server"  BorderWidth="1px" Width="100%" Height="100%">--%>
                    <br />
                    <br />
                    <div style="background-color: white;    height: 65%; width: 50%;" class="login_box">
                        <div id="page_header">
                            <asp:Label ID="Label3" runat="server" Text="मंडळ अधिकारी  यांची ठसा पडताळणी" Font-Bold="True" BackColor="#3399FF" Font-Names="Sakal Marathi"></asp:Label>
                        </div>
                        <div class="row">
                            <div>
                                <br />
                                <asp:Label ID="Label4" runat="server" Text="सेवार्थ आयडी:" CssClass="form_lbl" Font-Bold="True" Font-Names="Sakal Marathi" Font-Size="Medium"></asp:Label>
                                &nbsp;<asp:Label ID="txtsevarth_id" runat="server" Font-Names="Sakal Marathi"></asp:Label>
                            </div>
                        </div>


                        <div class="clear">
                                <br />
                            </div>
                        <div class="row">
                            <div class="log_col_Left">
                                <asp:Label ID="Label2" runat="server" Text="साधन निवडा :" CssClass="form_lbl"></asp:Label>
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
                                 <img class="easyui-tooltip" style="width: 100%; max-width: 200px; border-radius: 15px"
				id="image1" alt="FingerPrint" src="Image/thumb.gif"
				onclick="fnCapture0_secugen(succOne, failureFunc)"/>  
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
                            <br />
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
                            <asp:Label ID="Label1" runat="server" Text="min1 :" Visible="False"></asp:Label>
                            <input name="min1" id="min1" type="hidden" />
                            <asp:Label ID="Label7" runat="server" Text="min2 :" Visible="False"></asp:Label>
                            <input name="btnCapture2" onclick="fnCapture1();" style="visibility: hidden; width: 13px; height: 11px"
                                type="button" value="Capture" />
                        </div>
                    </div>
                    <%-- </asp:Panel></center> --%>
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
            <asp:HiddenField ID="hfCRemark" runat="server" />
            <asp:HiddenField ID="hfconcatnatestr" runat="server" />
        <asp:HiddenField ID="hfSignDataString" runat="server" />
            <asp:HiddenField ID="HDThumb" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="HDThumbstr" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="txtFName" runat="server" />

             <asp:HiddenField ID="hfconcatnatestr_dsd" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hfconcatnatestr_form12_dsd" runat="server" />

            <asp:HiddenField ID="hfSignDataString_dsd" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hfSignDataString_form12_dsd" runat="server" />  
             <asp:HiddenField ID="hfSign" runat="server" />  
             <asp:HiddenField ID="hfSign_DSD" runat="server" />  
            
                    
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btn_report_6" />
            <asp:PostBackTrigger ControlID="btn_7_12" />
            <asp:PostBackTrigger ControlID="btn_checklist" />
        </Triggers>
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
