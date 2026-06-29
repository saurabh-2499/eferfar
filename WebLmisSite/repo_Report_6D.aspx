<%@ Page Language="C#" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true" CodeFile="repo_Report_6D.aspx.cs" Inherits="Report_6D" Title="फेरफार पत्रक" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ OutputCache Location="None" VaryByParam="None" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>.::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::.</title>

    <style type="text/css" charset="utf-8" media="print">
        .dontprint {
            display: none;
        }
    </style>
</head>
<script type="text/javascript" language="javascript">
    // Signing of Data

    function Activex() {
        try {

            alert('टीप: सदर फेरफार साइन केल्याने, \n१. On-Screen पाहिलेला पाहिलेले फेरफार रेजिस्टर अभिलेख हे डिजिटल स्वाक्षांकित करण्यासाठी मी सहमत आहे.   \n२. हे फेरफार रेजिस्टर पुढे https://digitalsatbara.mahabhumi.gov.in/dslr या संकेत स्थळावरून नागरिकांसाठी उपलब्ध होणार आहे हे मला माहित आहे.');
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

            }
            else {
                alert('तुम्ही चुकीची डिजिटल सिग्नेचर वापरात आहात..');
            }
        }
        catch (ex) {
            //alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);            

        }
    }



    // Signing of Document 
    function pdf() {
        try {

            alert("कृपया अपने कार्ड का चयन करें।");
            var certificte = new ActiveXObject("pdfSigner.Class1");
            var cert = certificte.sel_certificate().split("#");
            var valDate = cert[0];
            var cardcaname = cert[1].split(",");
            var serialno = cert[2];
            var cardusername = cert[3].split(",");
            var crdnm = cert[1];
            // Notafter  validupto    Issuername.name   Authorise issue  serialnumber serialno  subjectname  name 
            // card.NotAfter + "#" + card.IssuerName.Name + "#" + card.SerialNumber.ToString() + "#" + card.SubjectName.Name;             
            document.getElementById("<%=hf_serail_key.ClientID %>").value = serialno;
             document.getElementById("<%=hfname.ClientID %>").value = cardusername;
                document.getElementById("<%=hfcrdnm.ClientID %>").value = crdnm;
                var documentStr = document.getElementById("<%=hf.ClientID %>").value;
                var documnetPositionCord = document.getElementById("<%=hfyd.ClientID %>").value;
                var serialPk = document.getElementById("<%=hf_serail_key.ClientID %>").value;
                var date = document.getElementById("<%=hfdate.ClientID %>").value;
                //var array = path.split(',');
                var c = certificte.PDFSigner(documentStr, documnetPositionCord, serialPk, date);
                document.getElementById("<%=txt.ClientID %>").value = c;

                }
                catch (ex) {
                    alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
                }
            }

</script>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="360">
        </asp:ScriptManager>

        <asp:Label ID="report" runat="server" Text=""></asp:Label>
        <div class="dontprint">
            <asp:TextBox ID="TextBox1" runat="server" Visible="False" BorderStyle="None"></asp:TextBox>
            <asp:Button ID="btnBack" runat="server" OnClick="btnBack_Click" Text="Back" Visible="False"
                CssClass="form_lbl" />
            <div class="row">
                <div class="column">
                    <asp:Label ID="Label1" runat="server" Text="जिल्हा " Visible="False" CssClass="form_lbl"></asp:Label>
                </div>
                <div class="column">
                    <asp:Label ID="lbldistrictname" runat="server" Visible="False" CssClass="form_lbl"></asp:Label>
                </div>
                <div class="column">
                    <asp:DropDownList ID="ddldist" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddldist_SelectedIndexChanged"
                        Visible="False" CssClass="form_txt">
                    </asp:DropDownList>
                </div>
            </div>
            <div class="row">
                <div class="column">
                    <asp:Label ID="Label2" runat="server" Text="तालुका" Visible="False" CssClass="form_lbl"></asp:Label>
                </div>
                <div class="column">
                    <div style="width:70%;float:left;" >

                    <asp:Label ID="lbltalukaname" runat="server" Visible="False" CssClass="form_lbl"></asp:Label>                  
                    <asp:Label ID="Label5" runat="server">डाटा साइन करा</asp:Label>
                    &nbsp;<asp:ImageButton ID="ImageButton1" runat="server" OnClick="ImageButton1_Click1" Text="डाटा साइन करा" OnClientClick="Activex();" Height="105px" ImageUrl="~/Image/sign_data (1).png" Width="94px" ToolTip="Data Sign" />
                    <br /> <asp:Label ID="lblmessage" runat="server" CssClass="form_lbl_red_s"></asp:Label>
                        <%--PDF साइन करा
                    <asp:ImageButton ID="ImageButton2" runat="server" OnClientClick="pdf();" Text="साइन PDF" Height="101px" ImageUrl="~/Image/sign_pdf.png" Width="90px" ToolTip="PDF sign" OnClick="ImageButton2_Click" />--%>

                   
                    <asp:Label ID="lblcntstr" runat="server"></asp:Label>
                    <asp:Label ID="lblservrth" runat="server" Visible="False"></asp:Label>
                        </div>
                     <div style="width:30%;float:right;" >
                         <asp:ImageButton ID="btnImgNotice" runat="server" Height="90px" ImageUrl="~/Image/notice.jpg" OnClick="btnImgNotice_Click" Width="90px" />
                         नमुना ९ नोटीस तयार करा</div>
                </div>
                <div class="column">
                    <asp:DropDownList ID="ddltal" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddltal_SelectedIndexChanged"
                        Visible="False" CssClass="form_txt">
                    </asp:DropDownList>
                </div>
            </div>
            <div class="row">
                <div class="column">
                    <asp:Label ID="Label3" runat="server" Text="गाव :" Visible="False" CssClass="form_lbl"></asp:Label>
                </div>
                <div class="column">
                    <asp:Label ID="lblvillagename" runat="server" Visible="False" CssClass="form_lbl"></asp:Label>
                </div>
                <div class="column">
                    <asp:DropDownList ID="ddlgaon" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlgaon_SelectedIndexChanged"
                        Visible="False" CssClass="form_txt">
                    </asp:DropDownList>
                </div>
            </div>
            <div class="row">
                <div class="column">
                    <asp:Label ID="Label4" runat="server" Text="फेरफार क्रमांक:" Visible="False" CssClass="form_lbl"></asp:Label>
                </div>
                <div class="column">
                    <asp:TextBox ID="txtmut_no" runat="server" Visible="False" CssClass="form_txt" BorderStyle="None"></asp:TextBox>
                </div>
                <div class="column">
                    <asp:Button ID="btnsearch" runat="server" OnClick="btnsearch_Click" Text="Search"
                        Visible="False" CssClass="form_lbl" />
                </div>
            </div>
            <div class="row" style="float:left;">
               
            </div>
            <%--  <asp:Panel ID="Panel1" runat="server" Visible="False">
                <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true"
                    ReuseParameterValuesOnRefresh="True" HasCrystalLogo="False" Visible="False" OnUnload="CrystalReportViewer1_Unload" />
            </asp:Panel>--%>

            <asp:Panel ID="Panel1" runat="server" Visible="true">

                <center>
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="0px" Height="0px" ShowPageNavigationControls="false" ShowExportControls="false" ShowDocumentMapButton="false" ShowPrintButton="false" ShowToolBar="false" ShowRefreshButton="false"></rsweb:ReportViewer>

                </center>

            </asp:Panel>


            <asp:HiddenField ID="hftype" runat="server" />

            <asp:HiddenField ID="hfCcode" runat="server" />
            <asp:HiddenField ID="hdfMutno" runat="server" />
            <asp:HiddenField ID="hdfccode" runat="server" />
            <asp:HiddenField ID="hdfMutType" runat="server" />
            <asp:HiddenField ID="hdfMutName" runat="server" />
            <asp:HiddenField ID="hdfuserid" runat="server" />
            <br />
            <asp:HiddenField ID="hfconcatnatestr" runat="server" />
            <asp:HiddenField ID="hfservarthpk" runat="server" />
            <asp:HiddenField ID="hfSignDataString" runat="server" />
            <br />
            <asp:TextBox ID="txt" runat="server" Text="" BorderStyle="None"></asp:TextBox>
            <br />
            <asp:HiddenField ID="hf_serail_key" runat="server" />
            <asp:HiddenField ID="hf" runat="server" />
            <asp:HiddenField ID="hfyd" runat="server" />
            <asp:HiddenField ID="hfdate" runat="server" />
            <asp:HiddenField ID="hf_file" runat="server" />
            <asp:HiddenField ID="hfname" runat="server" />
            <asp:HiddenField ID="hfcrdnm" runat="server" />
        </div>
    </form>
</body>
</html>
