<%@ Page Language="C#" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true" CodeFile="utility_pgmutchecklist_waras_vfvi.aspx.cs" Inherits="pgmutchecklist"
    Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::." %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server" lang="mr">

    <meta http-equiv="content-type" content="text/html; charset=utf-8" />
    <meta name="keywords" content="डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),बोजा फेरफार ,तहसिलदार,ग्राम महसूल अधिकारी,सर्कल ऑफिसर,तालुका ,जिल्हा,गाव,खाता,वारस,अंगठा तपासनी,७/१२ प्रमाणीत करणे,फ़ेरफ़ार रद्द करणे,
  तलाठि शेरा,७/१२ पहा" />
    <title>.::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::.</title>
    <link href="MainpageStyleSheet.css" rel="stylesheet" type="text/css" charset="utf-8" />
    <link rel="stylesheet" href="stylescript/style.css" type="text/css" charset="utf-8" />
    <link id="Link1" rel="stylesheet" href="stylescript/StyleSheet.css" type="text/css" charset="utf-8" runat="server" />


    <script type="text/javascript" src="Javascript/Sha256.js"></script>
    <script type="text/javascript"  src="Javascript/sha1.js"></script>
    <link href="CSS/dropdown.css" rel="stylesheet" type="text/css" charset="utf-8" />
    <link href="CSS/StyleSheet.css" rel="stylesheet" type="text/css" charset="utf-8" />





    <script type="text/javascript" language="javascript">
        javascript: window.history.forward(1)
    </script>

    <meta http-equiv="content-type" content="text/html; charset=utf-8" />

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <br />
                <br />
                <div id="main_content">
                    <marquee direction="left" scrollamount="5" loop="true" width="100%" bgcolor="#ffffff"
                        onmouseover="this.stop();" onmouseout="this.start();">
<asp:Label id="Label4" runat="server" Text="ज्या पर्यायाच्या (एक/अनेक) आधारे हा फेरफार प्रमाणित करावयाचा आहे त्या पर्यायास निवडावे.(Click करावे) जे पर्याय (एक/अनेक) फेरफार प्रमाणित करण्यासाठी उपयुक्त नाहीत असे आपणास वाटते त्यांना निवडू नये.(Click करू नये)
" ForeColor="red" Font-Bold="True" ></asp:Label>

</marquee>
                    <center>
                        <div style="text-align: left">
                            &nbsp;<asp:Label ID="lblvillage" runat="server" CssClass="form_lbl" Text="गाव :"></asp:Label>
                            <asp:Label ID="lblvillagename" runat="server" CssClass="form_lbl" ForeColor="Red" Font-Bold="True"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="Label1"
                                runat="server" Text="वारस नोंदवही क्रमांक :" CssClass="form_lbl"></asp:Label><asp:Label
                                    ID="lblMutNo" runat="server" CssClass="form_lbl" ForeColor="Red" Font-Bold="True"></asp:Label>
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;
                    <asp:Label ID="Label2" runat="server" Text="फ़ेरफ़ार प्रकार :" CssClass="form_lbl"></asp:Label><asp:Label
                        ID="lblmutype" runat="server" CssClass="form_lbl" ForeColor="Red" Font-Bold="True"></asp:Label>
                            <script type="text/javascript" language="javascript">

                               
                                function d2h(d) {
                                    return d.toString(16);
                                }

                                function Activex() {
                                    try {
                                        var cnc1 = d2h(sha1(document.getElementById("<%= txtcricleDeal.ClientID %>").innerText));
                                       // alert(SHA256(document.getElementById("<%= txtcricleDeal.ClientID %>").innerText));
                                        //alert(cnc1);
                                        //alert(document.getElementById("<%= txtcricleDeal.ClientID %>").innerText);
                var pk = '<%= Session["pk"].ToString() %>';
                // alert(sevarth);
                var cert = new ActiveXObject("pdfSigner.Class1");
                                        //alert(cert); 
                document.getElementById("<%= hfHashDataString.ClientID %>").value = cnc1;
                document.getElementById("<%= hfSignDataString.ClientID %>").value = cert.SignDataString(cnc1, pk);
                                        return true;
                }
                catch (e) {
                    alert("An exception occurred !! Error name: " + e.name + ". Error message: " + e.message);
                    return false;
                }
            }

                            </script>

                            <br />
                            <br />
                            <div class="row">

                                <div class="partition">
                                    <asp:CheckBoxList ID="CheckBoxList1" runat="server" CssClass="form_lbl" OnSelectedIndexChanged="CheckBoxList1_SelectedIndexChanged1" AutoPostBack="True">
                                    </asp:CheckBoxList>
                                </div>
                                <div class="row">
                                    <asp:Button ID="Button1" runat="server" Text="जमीन मालकाने" Visible="False" OnClick="Button1_Click" Width="110" />
                                    <asp:Button ID="Button2" runat="server" Text="मुखत्यार धारकाने " Visible="False" OnClick="Button2_Click" Width="110" />
                                </div>
                                <br />
                                <div class="row">
                                    <asp:Label ID="Label5" runat="server" Text="Label" Visible="False" Width="110"></asp:Label>
                                    <asp:TextBox ID="TextBox1" runat="server" Visible="False" CssClass="form_txt_160" AutoPostBack="True" OnTextChanged="CheckBoxList1_SelectedIndexChanged1"></asp:TextBox>
                                    <asp:Label ID="Label6" runat="server" Text="Label" Visible="False" Width="110"></asp:Label>
                                    <asp:TextBox ID="TextBox2" runat="server" Visible="False" CssClass="form_txt_160" AutoPostBack="True" OnTextChanged="CheckBoxList1_SelectedIndexChanged1"></asp:TextBox>
                                </div>
                                <br />
                                <div class="row">
                                    <asp:Label ID="Label7" runat="server" Text="Label" Visible="False" Width="110"></asp:Label>
                                    <asp:TextBox ID="TextBox3" runat="server" Visible="False" CssClass="form_txt_160" AutoPostBack="True" OnTextChanged="CheckBoxList1_SelectedIndexChanged1"></asp:TextBox>
                                    <asp:Label ID="Label8" runat="server" Text="Label" Visible="False" Width="110"></asp:Label>
                                    <asp:TextBox ID="TextBox4" runat="server" Visible="False" CssClass="form_txt_160" AutoPostBack="True" OnTextChanged="CheckBoxList1_SelectedIndexChanged1"></asp:TextBox>&nbsp;
                                </div>
                                <br />
                                <div class="row">
                                    <asp:Button ID="Button3" runat="server" Text="भोगवटा वर्ग १" Visible="False" OnClick="Button3_Click" Width="110" />
                                    <asp:Button ID="Button4" runat="server" Text="भोगवटा वर्ग २" Visible="False" OnClick="Button4_Click" Width="110" />
                                </div>
                            </div>
                            <br />
                            <br />
                            <br />
                            <br />
                            <div class="clear"></div>
                            <div class="row">
                                <asp:CheckBox ID="chkCertify" runat="server" ForeColor="Green" Text="वारस नोंदवही प्रमाणित" AutoPostBack="true" RepeatDirection="Horizontal" Width="182px" Font-Bold="True" Font-Size="Large" OnCheckedChanged="chkCertify_CheckedChanged" />
                                <asp:CheckBox ID="chkReject" runat="server" ForeColor="Red" Text="वारस नोंदवही नामंजूर" AutoPostBack="true" RepeatDirection="Horizontal" Width="182px" Font-Bold="True" Font-Size="Large" OnCheckedChanged="chkReject_CheckedChanged" />
                            </div>

                            <div class="clear"></div>
                            <br />
                            <center>
                                <div class="row">
                                    <div class="column_25perwomargin">
                                        <asp:Label ID="Label3" runat="server" Text="वारस नोंदवही प्रमाणन आधिकरी  शेरा" CssClass="form_lbl"
                                            meta:resourcekey="Label2Resource1"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtcricleDeal" TabIndex="4" runat="server" CssClass="form_txt_query"
                                        meta:resourcekey="txtDealResource1" Height="77px" TextMode="MultiLine" Width="683px" AutoPostBack="True" OnTextChanged="txtcricleDeal_TextChanged"></asp:TextBox><br />
                                </div>
                            </center>
                            <br />
                            <%--                    <div class="row" style="display:none">
                            --%>
                            <div class="row">
                                <div class="column_25perwomargin">
                                </div>

                                <asp:TextBox ID="txtdeal" runat="server" Height="132px" ReadOnly="True" TextMode="MultiLine"
                                    Width="850px" Visible="False"></asp:TextBox>
                            </div>
                            <div class="clear"></div>
                            <br />
                            <center>
                                <asp:Label ID="lblmsg" runat="server" ForeColor="Red" Visible="False"></asp:Label><br />
                            </center>
                            <br />
                            <center>
                                <asp:Button ID="btndeal" runat="server" OnClick="btndeal_Click" Text="व्यवहाराचा तपशील" Visible="False" />
                                <asp:Button ID="btn_save" runat="server" OnClientClick=" return Activex();" OnClick="btn_save_Click" Text="साठवा" CssClass="form_lbl" /></center>
                            <div class="clear"></div>
                            <br />
                            <asp:HiddenField ID="hfvillagecode" runat="server" />
                        </div>
                    </center>

                    <asp:HiddenField ID="hfmuationnumber" runat="server" />

                    <asp:HiddenField ID="hfmuttype" runat="server" />
                    <asp:HiddenField ID="hfSignature" runat="server" />
                    <asp:HiddenField ID="hfSignDataString" runat="server" />
                    <asp:HiddenField ID="hfHashDataString" runat="server" />
                    <asp:HiddenField ID="hfrorSignDataString" runat="server" />
                    <asp:HiddenField ID="hfconcatnatestr" runat="server" />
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
    </form>
</body>
</html>
