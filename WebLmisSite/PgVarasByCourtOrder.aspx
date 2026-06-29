<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="PgVarasByCourtOrder.aspx.cs" Inherits="PgVarasByCourtOrder" Title=".::राष्ट्रीय  भूमि अभिलेख आधुनिकीकरण कार्यक्रम,महाराष्ट्र राज्य::." %>

<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <script type="text/javascript">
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
         </script>

   


            <script type="text/javascript">
                function checkDate(sender, args) {
                    if (sender._selectedDate > new Date()) {
                        alert("योग्य  दिनांक  भरा !");
                        document.getElementById("<%=txtdate.ClientID%>").value = '';

                    }

                }
                function checkDate1(sender, args) {
                    if (sender._selectedDate > new Date()) {
                        alert("योग्य  दिनांक  भरा !");
                        document.getElementById("<%=txtvarsdate.ClientID%>").value = '';

                    }

                }
            </script>

            <script type="text/javascript" language="javascript">
                function DeCheckAll() {
                    var GridVwHeaderChckbox = document.getElementById("<%=dgvEffectareano.ClientID %>");
                    if (GridVwHeaderChckbox.rows[i].cells[0].getElementById("chkServey").checked == false) {
                        //GridVwHeaderChckbox.getElementsByTagName("chkboxSelectAll")
                        ////document.getElementById("chkboxSelectAll").
                        document.getElementsByTagName("INPUT")["chkboxSelectAll"].checked = false


                    }

                }
            </script>
            <script type="text/javascript" language="javascript">
                function CheckAllServey(Checkbox) {
                    var GridVwHeaderChckbox = document.getElementById("<%=dgvEffectareano.ClientID %>");
                    for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                        GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = Checkbox.checked;
                    }
                }
            </script>

            <script type="text/javascript">
                function Validate(sender, args) {
                    var gridView = document.getElementById("<%=dgvEffectareano.ClientID %>");
                    var checkBoxes = gridView.getElementsByTagName("input");
                    for (var i = 0; i < checkBoxes.length; i++) {
                        if (checkBoxes[i].type == "checkbox" && checkBoxes[i].checked) {
                            args.IsValid = true;
                            document.getElementById("<%=hdIsServyselect.ClientID%>").value = "Y";
                return;
            }
        }
        args.IsValid = false;
    }

    function funAtleatOneCheck() {

        var GridVwHeaderChckbox = document.getElementById("<%=dgvEffectareano.ClientID %>");
                    var cnt = 0
                    for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                        if (GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked == true) {
                            cnt++;
                        }
                    }
                    if (cnt <= GridVwHeaderChckbox.rows.length && cnt != 0) {
                        document.getElementById("<%=hdIsServyselect.ClientID%>").value = "Y";
                    }
                    else {
                        alert("Please Select  One  Recored");
                    }

<%--                    var gridView = document.getElementById("<%=dgvEffectareano.ClientID %>");
                     var checkBoxes = gridView.getElementsByTagName("input");
                     for (var i = 0; i < checkBoxes.length; i++) {
                         if (checkBoxes[i].type == "checkbox" && checkBoxes[i]["chkboxSelectAll"].checked) {
                             //args.IsValid = true;
                             document.getElementById("<%=hdIsServyselect.ClientID%>").value = "Y";
                             
                return;
                         }
                         else
                         {
                             alert("Please Select  One  Recored");
                             return;
                         }
        }
        args.IsValid = false;--%>
                }
            </script>
            <script type="text/javascript">
                function closePop() {
                    document.getElementById('div_bhudharna').style.display = "none";
                }
            </script>

            <script type="text/javascript">

                function showsearchbox() {
                    document.getElementById('searchbox').style.display = "block";
                    document.getElementById('fncalllbl').style.display = "none";
                }

                function ECT() {
                    var txt = "प्रतिबंधीत सर्व्हे / गट क्रमांक";
                    var disp_txt;
                    var disp_DBA;
                    if (document.getElementById("<%=hfRptName.ClientID%>").value != '') {
                        disp_txt = txt + "\n " + document.getElementById("<%=hfRptName.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे जमाबंदी आयुक्त कार्यालय यांचे परिपत्रक क्रमांक/रा.भू.अ.आ.का.४/डे.दु.आ./प्र.क्रमांक १७/२०१४ दि. २३/०७/२०१४ अन्वये हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येनार नाही याची नोद घ्यावी !!!\n";
                    }
                    if (document.getElementById("<%=hfDBATool.ClientID%>").value != '') {
                        disp_DBA = "\n" + document.getElementById("<%=hfDBATool.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येणार नाही याची नोंद घ्यावी !!!\n";
                    }
                    alert(disp_txt + disp_DBA);
                }

                function ECT_Other() {
                    alert(document.getElementById("<%=hfOther.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येणार नाही याची नोंद घ्यावी !!!\n");
                }

                function confirm_Search_khataname() {

                    if (document.getElementById("<%= txtNameCriteria.ClientID %>").value == "" && document.getElementById("<%=txtkhatanoInput.ClientID %>").value == "") {
                        alert('खातेदार शोधण्यासाठी नाव अथवा खाता क्रमांक भरा');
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

            </script>

            <script type="text/javascript">
                function Print(elementId) {

                    var printContent = document.getElementById(elementId);

                    var windowUrl = 'about:blank';

                    var uniqueName = new Date();

                    var windowName = 'Print' + uniqueName.getTime();

                    var printWindow = window.open(windowUrl, windowName, 'left=20,top=20,width=1000,height=1000,toolbar=1,resizable=0');

                    printWindow.document.write(
                        '<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01//EN" "http://www.w3.org/TR/html4/strict.dtd">' +
                        '<html><head>' +
                        '  <link rel="stylesheet" type="text/css" charset="utf-8" href="CSS/StyleSheet.css" />' +
                        '</head><body>' + printContent.innerHTML +
                        '</body></html>'
                    );


                    //printWindow.document.write(printContent.innerHTML);

                    printWindow.document.close();

                    printWindow.focus();

                    printWindow.print();

                    printWindow.close();

                }
            </script>
            <script type="text/javascript" language="javascript">
                function funClearOtherInput() {
                    var varkhatano = document.getElementById("<%=txtkhatanoInput.ClientID %>")
                    if (varkhatano.value != '') {
                        var varNameCriteria = document.getElementById("<%=txtNameCriteria.ClientID %>")
                        varNameCriteria.value = '';
                    }
                    else {
                        varkhatano.value = '';
                    }

                }
            </script>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <a id="MainContent" name="MainContent"></a>

            <div class="printdiv">
                <%-- <img src="Image/print.JPG" class="printbtn" alt="Print" onclick="Print('printPanel')" />--%>
            </div>

            <script type="text/javascript" src="stylescript/InputCheck.js"> </script>


            <div id="printPanel">
                <div class="row" style="display: none">
                    <div class="column_s_wid10">
                        <asp:Label ID="lblvillage" runat="server" Text="गाव :" CssClass="form_lbl"></asp:Label>
                    </div>
                    <div class="column_18perwomargin">
                        <asp:Label ID="lblvillagename" runat="server" CssClass="form_lbl_B"></asp:Label>
                    </div>
                    <div class="column_womargin">
                        <asp:Label ID="lbltaluka" runat="server" CssClass="form_lbl" Text="तालुका :"></asp:Label>
                    </div>
                    <div class="column_womargin">
                        <asp:Label ID="lbltalukaname" runat="server" CssClass="form_lbl_B"></asp:Label>
                    </div>
                    <div class="column">
                        <asp:Label ID="lbldistrict" runat="server" CssClass="form_lbl" Text="जिल्हा :"></asp:Label>
                    </div>
                    <div class="column_womargin">
                        <asp:Label ID="lbldistrictname" runat="server" CssClass="form_lbl_B"></asp:Label>
                    </div>
                </div>

                <center>
                    <asp:Button ID="btnBack" runat="server" Text="मागे जा" OnClick="btnBack_Click"
                        CssClass="form_lbl" />
                    <asp:Button ID="btnCancel" runat="server" Text="रदद करा" OnClick="btnCancel_Click"
                        CssClass="form_lbl" />
                    <asp:Button ID="btnContinue" runat="server" TabIndex="5" Text="जतन केलेली माहिती" ToolTip="जतन केलेली माहिती"
                        CssClass="form_lbl" OnClick="btnContinue_Click" />
                    <asp:Button ID="btnSave" runat="server" Enabled="False" Text="माहिती साठवा" ValidationGroup="check"
                        OnClick="btnSave_Click" CssClass="form_lbl" OnClientClick="return CheckSign();"/>
                    <asp:Button ID="btnReport6D" runat="server" OnClick="btnReport6D_Click" Text="फ़ेरफ़ार रजिस्टर उतारा"
                        CssClass="form_lbl" Enabled="False" /></center>
                <br />
                <center>
                    <asp:Label ID="lblTransId" runat="server" Text="जतन क्रमांक : " Font-Bold="True" CssClass="form_lbl_red_s" ToolTip="जतन क्रमांक : "></asp:Label>
                    <asp:Label ID="lblTransactionId" runat="server" CssClass="form_lbl_red_s" Font-Bold="true"></asp:Label></center>

                <asp:Panel ID="pnltrans" runat="server" Visible="false">
                    <center>

                        <asp:Label ID="lbltrans" runat="server" Text="जतन क्रमांक :" Visible="False" Font-Names="Sakal Marathi" Font-Bold="True"></asp:Label><br />
                        <asp:DropDownList ID="drpTransactionID" runat="server" CssClass="form_drptxt_160" Visible="false" AutoPostBack="True" OnSelectedIndexChanged="drpTransactionID_SelectedIndexChanged">
                        </asp:DropDownList>
                    </center>
                </asp:Panel>

                <hr />

                <div class="row">
                    <div class="column_10per_womargin">
                        <asp:Label ID="Label5" runat="server" Text="फ़ेरफ़ार क्रमांक :" CssClass="form_lbl"> </asp:Label>
                    </div>
                    <div class="column_womargin">
                        <asp:Label ID="lblMutNo" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="Red"></asp:Label>
                    </div>
                    <div class="column_womargin">
                        <asp:Label ID="Label7" runat="server" Text="फ़ेरफ़ार प्रकार :" CssClass="form_lbl"></asp:Label>
                    </div>
                    <div class="inner_column2">
                        <asp:Label ID="lblmutype" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="Red"></asp:Label>
                    </div>
                    <asp:TextBox ID="txtVarsRegistername" runat="server" TabIndex="2" CssClass="form_txt"></asp:TextBox>
                </div>
                <div class="clear_br">
                    <br />
                </div>
                <hr />
                <div class="row">
                    <center>
                        <asp:Label ID="Label12" runat="server" Text=" खातेदार शोधणे (नावानुसार /खाते क्रमांकानुसार )" CssClass="btn-form_lbl" Font-Bold="true" Font-Names="Sakal Marathi" Font-Size="Large"></asp:Label></center>
                </div>
                <br />
                <div class="row">
                    <div class="row">
                        <div class="column_10per_womargin">
                            <asp:Label ID="lblsellerkhata" runat="server" Text="खाता क्रमांक" CssClass="form_lbl"></asp:Label>
                            <asp:Label ID="Label14" runat="server" ForeColor="red" Text="*"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtkhatanoInput" runat="server" CssClass="form_txt"></asp:TextBox>
                            <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="Not a valid Integer." ControlToValidate="txtkhatanoInput"
                                Type="Integer" Operator="DataTypeCheck"> </asp:CompareValidator><br />
                        </div>
                        <div class="column_womargin">
                            <center>
                                <asp:Label ID="lblor" runat="server" ForeColor="blue" Text="अथवा" CssClass="btn-form_lbl" Font-Bold="true" Font-Names="Sakal Marathi" Font-Size="Large"></asp:Label>
                            </center>
                        </div>


                        <div class="column_womargin">
                            <asp:Label ID="Label3" runat="server" CssClass="form_lbl" Text="नाव (आडनाव  किंवा पहिले नाव) :"></asp:Label>
                        </div>
                        <div class="inner_column2">
                            <asp:TextBox ID="txtNameCriteria" runat="server" CssClass="form_txt" MaxLength="20" onkeydown="return (event.keyCode!=13);"></asp:TextBox>

                            <asp:RequiredFieldValidator ID="rfvNameCriteria" runat="server" ControlToValidate="txtNameCriteria"
                                ErrorMessage="कृपया खातेदार शोधण्यासाठी नाव भरा ." ValidationGroup="khata" Display="None" SetFocusOnError="True"></asp:RequiredFieldValidator>
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                <asp:Button ID="btnsearch" runat="server" CssClass="form_lbl" OnClick="btnsearch_Click" OnClientClick="return confirm_Search_khataname()"
                    TabIndex="1" Text="खातेदार शोधणे" ValidationGroup="khata" Width="140px" />
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">

                        <asp:Panel ID="pnlHolder" runat="server" Visible="false">
                            <div class="column_10per_womargin" style="width: 8%">
                                <asp:Label ID="lblregisername" runat="server" Text="खातेदार निवडा" CssClass="form_lbl"></asp:Label>
                                <asp:Label ID="Label6" runat="server" ForeColor="red" Text="*"></asp:Label>
                            </div>
                            <div class="column_womargin">
                                <asp:DropDownList ID="ddlregistername" runat="server" CssClass="form_txt_160" EnableTheming="False" OnSelectedIndexChanged="ddlregistername_SelectedIndexChanged"
                                    AutoPostBack="True" Enabled="False" TabIndex="2" Font-Names="Sakal Marathi">
                                </asp:DropDownList>
                            </div>
                        </asp:Panel>
                        <div class="column_10per_womargin">
                            <asp:Label ID="Label13" runat="server" CssClass="form_lbl" Text="निवडलेले खातेदार"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:Label ID="lblDeadName" runat="server" CssClass="form_lbl" Text="" ForeColor="green"></asp:Label>
                        </div>
                        &nbsp; &nbsp;
                    </div>

                    <div class="clear_br">
                    </div>
                    <hr />
                    <div style="text-align: center">
                        <asp:Button ID="btneffect" runat="server" BackColor="orange" CssClass="form_lbl" OnClick="btneffect_Click" Text="परिणाम होणारे सर्व्हे क्रमांक निवडा" Visible="false" Width="230px" />
                        <br />
                        <br />
                        <div class="row">
                            <div style="width: auto">
                                <center>

                                    <asp:Panel ID="pnlFinalPins" runat="server" Visible="false" Height="150px" Width="90%" ScrollBars="Auto" BackColor="#EFEFEF">
                                        <br />
                                        <asp:Label ID="lblpinsname" runat="server" Text="निवडलेले सर्वे  क्रमांक :" CssClass="form_lbl" Visible="true" Font-Size="Larger" BackColor="#6666ff" Font-Names="Sakal Marathi"> </asp:Label>
                                        <br />
                                        <br />
                                        <asp:GridView ID="grdFinalPins" runat="server" AutoGenerateColumns="False"
                                            CssClass="grid" Width="95%" OnRowDeleting="grdFinalPins_RowDeleting">
                                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                                            <Columns>
                                                <asp:CommandField ShowDeleteButton="True" ShowHeader="True" HeaderText="निवडा" DeleteText="नष्ट करा" />
                                                <%-- <asp:TemplateField ItemStyle-Width="40px">
                                     <HeaderTemplate>
                                            <asp:CheckBox ID="chkboxSelectAll" runat="server" onclick="CheckAllServey(this);" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkServey" runat="server" onclick="DeCheckAll();"></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="सर्व्हे नं.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpins" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="खाता नं.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblKhata_no" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="सर्व्हे नं." Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <FooterStyle CssClass="gridfooter" />
                                            <PagerStyle CssClass="gridpager" />
                                            <SelectedRowStyle CssClass="gridselectdrow" />
                                            <HeaderStyle CssClass="gridheader" />
                                            <RowStyle CssClass="gridrow" />
                                        </asp:GridView>
                                    </asp:Panel>
                                </center>
                            </div>
                            <asp:Label ID="lblPinToAffect0" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="Red" Visible="false"></asp:Label>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <hr />
                    <div>
                        <div style="text-align: left; float: left; width: 100%;">
                            <asp:Panel ID="pnlWarasNames" runat="server" ScrollBars="horizontal" Visible="false" CssClass="bs_pnl">

                                <asp:Label ID="Label2" runat="server" Text="वारसांची नावे खालील प्रमाणे" CssClass="form_b_color"></asp:Label>
                                <asp:GridView ID="grvVars" runat="server" AutoGenerateColumns="False"
                                    OnRowCancelingEdit="grvVars_RowCancelingEdit" OnRowCommand="grvVars_RowCommand"
                                    OnRowDeleting="grvVars_RowDeleting" OnRowEditing="grvVars_RowEditing" OnRowUpdating="grvVars_RowUpdating" CssClass="grid" ShowFooter="True">

                                    <Columns>
                                        <asp:TemplateField HeaderText="अ.क्रमांक" Visible="False">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtAno" runat="server" Text='<%# Bind("usrno") %>'></asp:TextBox>
                                                <%--asp:RequiredFieldValidator ID="rfvtxtFirstNameS" runat="server" ControlToValidate="txtAno"
                                ErrorMessage="अ.क्रमांक टाका"></asp:RequiredFieldValidator>--%>
                                            </EditItemTemplate>
                                            <FooterTemplate>
                                                <edititemtemplate></edititemtemplate>
                                                <asp:TextBox ID="txtNewAnoS" runat="server" Visible="false" CssClass="form_txt"></asp:TextBox>
                                                <%--<asp:RequiredFieldValidator ID="rfvtxtNewFirstNameS2" runat="server" ControlToValidate="txtNewAnoS"
                                Enabled="false" ErrorMessage="अ.क्रमांक टाका"></asp:RequiredFieldValidator>--%>

                                                <%--  <asp:RegularExpressionValidator ID="revtxtNewAnoS" runat="server" ErrorMessage="<br/>योग्य अ.क्रमांक टाका"
                                    Display="Dynamic" ControlToValidate="txtNewAnoS" ValidationExpression="^[0-9]{1,2}$"></asp:RegularExpressionValidator>
                                                --%>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblAnoS" runat="server" Text='<%# Bind("usrno") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="प्रथम नांव">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtFirstNameS" runat="server" Text='<%# Bind("fname") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtNewFirstNameS" runat="server" ControlToValidate="txtFirstNameS"
                                                    ErrorMessage="प्रथम नाव टाका"></asp:RequiredFieldValidator>
                                            </EditItemTemplate>

                                            <FooterTemplate>
                                                <edititemtemplate></edititemtemplate>
                                                <asp:TextBox ID="txtNewFirstNameS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtNewFirstNameS" runat="server" ControlToValidate="txtNewFirstNameS"
                                                    Enabled="false" ErrorMessage="प्रथम नाव टाका"></asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblPartyFNameS" runat="server" Text='<%# Bind("fname") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="वडील/पतीचे नांव">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtMiddleNameS" runat="server" Text='<%# Bind("mname") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>
                                                <%--  <asp:RequiredFieldValidator ID="rfvtxtMiddleNameS" runat="server" ControlToValidate="txtMiddleNameS"
                                ErrorMessage="वडील/पतीचे नाव टाका"></asp:RequiredFieldValidator>--%>
                                            </EditItemTemplate>
                                            <FooterTemplate>
                                                <edititemtemplate></edititemtemplate>
                                                <asp:TextBox ID="txtNewMiddleNameS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>
                                                <%-- <asp:RequiredFieldValidator ID="rfvtxtNewMiddleNameS" runat="server" ControlToValidate="txtNewMiddleNameS"
                                Enabled="false" ErrorMessage="वडील/पतीचे नाव टाका"></asp:RequiredFieldValidator>--%>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblPartyMNameS" runat="server" Text='<%# Bind("mname") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="आडनांव">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtSurNameS" runat="server" Text='<%# Bind("lname") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>
                                                <%--<asp:RequiredFieldValidator ID="rfvtxtSurNameS" runat="server" ControlToValidate="txtSurNameS"
                                ErrorMessage="आडनाव टाका"></asp:RequiredFieldValidator>--%>
                                            </EditItemTemplate>
                                            <FooterTemplate>
                                                <edititemtemplate></edititemtemplate>
                                                <asp:TextBox ID="txtNewSurNameS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>
                                                <%-- <asp:RequiredFieldValidator ID="rfvtxtNewSurNameS" runat="server" ControlToValidate="txtNewSurNameS"
                                Enabled="false" ErrorMessage="आडनाव टाका"></asp:RequiredFieldValidator>--%>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblPartyLNameS" runat="server" Text='<%# Bind("lname") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="टोपन नाव">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtAddressS" runat="server" Text='<%# Bind("topan_name") %>' CssClass="form_txt" MaxLength="75"></asp:TextBox>
                                                <%--<asp:RequiredFieldValidator ID="rfvtxtAddressS" runat="server" ControlToValidate="txtAddressS"
                                ErrorMessage="टोपन नाव टाका" ></asp:RequiredFieldValidator>--%>
                                            </EditItemTemplate>
                                            <FooterTemplate>
                                                <edititemtemplate></edititemtemplate>
                                                <asp:TextBox ID="txtNewAddressS" runat="server" Visible="false" CssClass="form_txt" MaxLength="75"></asp:TextBox>
                                                <%-- <asp:RequiredFieldValidator ID="rfvtxtNewAddressS" runat="server" ControlToValidate="txtNewAddressS"
                                Enabled="false" ErrorMessage="टोपन नाव टाका" ></asp:RequiredFieldValidator>--%>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label18" runat="server" Text='<%# Bind("topan_name") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="वय">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtPinCodeS" runat="server" Text='<%# Eval("buyer_age") %>' CssClass="form_txt" MaxLength="2"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtPinCodeS" runat="server" ControlToValidate="txtPinCodeS"
                                                    ErrorMessage="वय टाका"></asp:RequiredFieldValidator>
                                            </EditItemTemplate>
                                            <FooterTemplate>
                                                <edititemtemplate></edititemtemplate>
                                                <asp:TextBox ID="txtNewPinCodeS" runat="server" Visible="false" CssClass="form_txt" MaxLength="2"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtNewPinCodeS" runat="server" ControlToValidate="txtNewPinCodeS"
                                                    Enabled="false" ErrorMessage="वय टाका"></asp:RequiredFieldValidator>

                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label19" runat="server" Text='<%# Bind("buyer_age") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="नाते">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtAreaS" runat="server" Text='<%# Eval("buyer_relation") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtAreaS" runat="server" ControlToValidate="txtAreaS"
                                                    ErrorMessage="नाते टाका"></asp:RequiredFieldValidator>
                                            </EditItemTemplate>
                                            <FooterTemplate>
                                                <edititemtemplate></edititemtemplate>
                                                <asp:TextBox ID="txtNewAreaS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtNewAreaS" runat="server" ControlToValidate="txtNewAreaS"
                                                    ErrorMessage="नाते टाका"></asp:RequiredFieldValidator>
                                                <%-- <asp:RangeValidator ID="rextxtAreaS" runat="server" MaximumValue="4" MinimumValue="1" ControlToValidate="txtAreaS"
                                 ErrorMessage="योग्य नाते भरा"></asp:RangeValidator>--%>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label16" runat="server" Text='<%# Bind("buyer_relation") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="अ.पा.क्र">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtPresentS" runat="server" Text='<%# Eval("buyer_apk") %>' MaxLength="1" CssClass="form_txt"></asp:TextBox>
                                                <%--<asp:RequiredFieldValidator ID="rfvtxtPresentS" runat="server" ControlToValidate="txtPresentS"
                                ErrorMessage="अ.पा.क्रमांक टाका" ></asp:RequiredFieldValidator>--%>
                                            </EditItemTemplate>
                                            <FooterTemplate>
                                                <edititemtemplate></edititemtemplate>
                                                <asp:TextBox ID="txtNewPresentS" runat="server" MaxLength="1" Text='<%# Eval("buyer_apk") %>' CssClass="form_txt"
                                                    Visible="False" Width="50px"></asp:TextBox>
                                                <%-- <asp:RequiredFieldValidator ID="rfvtxtNewPresentS" runat="server" ControlToValidate="txtNewPresentS"
                                Enabled="false" ErrorMessage="अ.पा.क्रमांक टाका" Visible="False"></asp:RequiredFieldValidator>--%>

                                                <asp:RegularExpressionValidator ID="revtxtNewPresentS" runat="server" ErrorMessage="योग्य अ.पा.क्रमांक टाका"
                                                    Display="Dynamic" ControlToValidate="txtNewPresentS"
                                                    ValidationExpression="^([1-9])|0$"></asp:RegularExpressionValidator>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label20" runat="server" Text='<%# Bind("buyer_apk") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField ShowHeader="False">
                                            <EditItemTemplate>
                                                <asp:LinkButton ID="LinkButton5" runat="server" CausesValidation="False" CommandName="Update"
                                                    Text="सुधारणा" Width="40px"></asp:LinkButton>
                                                <asp:LinkButton ID="LinkButton6" runat="server" CausesValidation="False" CommandName="Cancel"
                                                    Text="रद्द करा" Width="72px"></asp:LinkButton>
                                            </EditItemTemplate>
                                            <FooterTemplate>
                                                <asp:LinkButton ID="LinkButton7" runat="server" CausesValidation="False" CommandName="New"
                                                    Text="नवीन" Width="70px"></asp:LinkButton>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LinkButton8" runat="server" CausesValidation="False" CommandName="Edit"
                                                    Text="संपादन" Width="40px"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:CommandField ShowDeleteButton="True" ShowHeader="True" DeleteText="नष्ट करा"
                                            EditText="संपादन" />
                                    </Columns>
                                    <FooterStyle CssClass="gridfooter" />
                                    <SelectedRowStyle CssClass="gridselectdrow" />
                                    <HeaderStyle CssClass="gridheader" />
                                    <RowStyle CssClass="gridrow" />
                                </asp:GridView>
                                <br />
                            </asp:Panel>
                            <center>
                                <asp:Label ID="lblMessage" runat="server" CssClass="form_lbl_red_s" Visible="false"></asp:Label></center>
                        </div>

                        <%--<div style="text-align:left; float:right; width:20%;">--%>


                        <%--</div>--%>
                    </div>
                    <center>
                        <br />
                        &nbsp;</center>
                    <hr />
                    <div class="row">
                        <div class="column_10per_womargin">
                            <asp:Label ID="lbldate" runat="server" Text="मृत्यू दिनांक" CssClass="form_lbl"></asp:Label>
                            <asp:Label ID="Label8" runat="server" ForeColor="red" Text="*"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtdate" runat="server" Enabled="False" CssClass="form_txt" onkeydown="return false;" ValidationGroup="check"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="txtdate"
                                ErrorMessage="मृत्यू दिनांक भरा " ValidationGroup="check" Display="None" SetFocusOnError="True"></asp:RequiredFieldValidator>
                            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Image/calender.jpg" TabIndex="1" />
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">
                        <div class="column_10per_womargin">
                            <asp:Label ID="Label1" runat="server" Text="अर्जदाराचे नाव " CssClass="form_lbl"></asp:Label>
                            <asp:Label ID="Label9" runat="server" ForeColor="red" Text="*"></asp:Label>
                        </div>

                        <div class="column_womargin" style="width: 15%">
                            <asp:TextBox ID="txtArjadar" runat="server" CssClass="form_txt" ValidationGroup="check" onkeydown="return (event.keyCode!=13);" MaxLength="100"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="reqArjadar" runat="server" ControlToValidate="txtArjadar"
                                ErrorMessage="कृपया अर्जदाराचे नाव भरा ." ValidationGroup="check" Display="None" SetFocusOnError="True"></asp:RequiredFieldValidator><br />
                        </div>
                        <div class="column_womargin">
                            <asp:Label ID="lblvarregno" runat="server" Text="वारस नोंदवही नोंद क्रमांक " CssClass="form_lbl"></asp:Label>
                            <asp:Label ID="Label10" runat="server" ForeColor="red" Text="*"></asp:Label>
                        </div>
                        <div class="inner_column2">
                            <asp:TextBox ID="txtvarsregiserno" runat="server" Enabled="False" onkeydown="return (event.keyCode!=13);" ValidationGroup="check"
                                TabIndex="4" CssClass="form_txt" MaxLength="10"></asp:TextBox>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp;                  
                   
                        <asp:RegularExpressionValidator ID="rexvarsregiserno" runat="server" ErrorMessage="कृपया अंक  भरा. "
                            ValidationExpression="^([0-9]{0,18})(\.[0-9]{0,4})?$" ValidationGroup="check" ControlToValidate="txtvarsregiserno" Display="None" SetFocusOnError="True"></asp:RegularExpressionValidator>&nbsp;<br />
                            &nbsp;<asp:RequiredFieldValidator ID="reqvarsregiserno" runat="server" ControlToValidate="txtvarsregiserno"
                                ErrorMessage="कृपया नोंदवही नोंद  क्रमांक भरा . " ValidationGroup="check" Display="None" SetFocusOnError="True"></asp:RequiredFieldValidator>
                        </div>
                        <div class="column_10per_womargin" style="width: 8%">
                            <asp:Label ID="lbldate1" runat="server" Text="दिनांक" CssClass="form_lbl"></asp:Label>
                            <asp:Label ID="Label11" runat="server" ForeColor="red" Text="*"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtvarsdate" runat="server" Enabled="False" TabIndex="6" onkeydown="return false;" CssClass="form_txt" ValidationGroup="check"></asp:TextBox>
                            <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/Image/calender.jpg"
                                TabIndex="5" />
                            <asp:RequiredFieldValidator ID="reqvarsdate" runat="server" ControlToValidate="txtvarsdate"
                                Display="None" ErrorMessage="कृपया दिनांक निवडा." ValidationGroup="check" SetFocusOnError="True"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">
                        <div class="column_10per_womargin">
                            <asp:Label ID="Label17" runat="server" Text="कोर्ट/ विश्वस्त खात्यावरील वारस  आदेशाचा तपशील" CssClass="form_lbl"></asp:Label>
                            <asp:Label ID="Label21" runat="server" ForeColor="red" Text="*"></asp:Label>
                        </div>
                        <div>
                            <asp:TextBox ID="txtcourtorderdetail" runat="server" CssClass="form_txt" Height="100px" Width="70%" ForeColor="Blue" Visible="true" TextMode="MultiLine" Font-Size="Larger" ValidationGroup="check"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtcourtorderdetail"
                                Display="None" ErrorMessage="कोर्ट/ विश्वस्त खात्यावरील वारस  आदेशाचा तपशील भरा." ValidationGroup="check" SetFocusOnError="True"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <hr />

                    <div id="div_bhudharna" class="ontop"></div>
                    <center>
                        <asp:Panel ID="pnlSurvey" runat="server" Visible="false" Height="150px" ScrollBars="Auto" CssClass="popupPnl_bhudarna" BackColor="#EFEFEF">
                            <br />
                            <asp:Label ID="lblareano" runat="server" Text="परिणाम होणारे सर्व्हे क्रमांक निवडा." CssClass="form_b_color"></asp:Label><br />
                            <asp:GridView ID="dgvEffectareano" runat="server" AutoGenerateColumns="False"
                                OnSelectedIndexChanging="dgvEffectareano_SelectedIndexChanging" OnRowEditing="dgvEffectareano_RowEditing"
                                CssClass="grid" Width="95%">
                                <PagerSettings FirstPageText="First" LastPageText="Last" />
                                <Columns>
                                    <asp:CommandField ButtonType="Button" EditText="निवडा" HeaderText="७/१२ दाखवा" ShowEditButton="True"
                                        Visible="False" SelectText="निवडा" />

                                    <asp:TemplateField ItemStyle-Width="40px">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkboxSelectAll" runat="server" onclick="CheckAllServey(this);" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkServey" runat="server"></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="सर्व्हे नं.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpins" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="खाता नं.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblKhata_no" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="सर्व्हे नं." Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <FooterStyle CssClass="gridfooter" />
                                <PagerStyle CssClass="gridpager" />
                                <SelectedRowStyle CssClass="gridselectdrow" />
                                <HeaderStyle CssClass="gridheader" />
                                <RowStyle CssClass="gridrow" />
                            </asp:GridView>
                            <br />

                            <asp:Button ID="btnCancelAffServey" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="Close Window" OnClick="btnCancelAffServey_Click" OnClientClick="closePop();"></asp:Button>
                            <asp:Button ID="btnbackvaras" runat="server" Text="साठवा आणि पुढे जा" CssClass="form_lbl" ToolTip="Select Above Servey and  go Ahed." OnClick="btnbackvaras_Click" OnClientClick="funAtleatOneCheck();"></asp:Button>
                            <%--<asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="Please select at least one record."
    ClientValidationFunction="Validate" ForeColor="Red" ControlToValidate="btnbackvaras"></asp:CustomValidator>--%>
                        </asp:Panel>
                    </center>

                    <div class="clear_br">
                    </div>
                    <asp:Panel ID="pnlShowDeal" runat="server" Visible="false">
                        <div class="row">
                            <div class="column_s_wid10">
                                <asp:Label ID="Label4" runat="server" Text="व्यवहाराचा तपशील" CssClass="form_lbl"></asp:Label>
                                <asp:Label ID="Label15" runat="server" ForeColor="red" Text="*"></asp:Label>
                            </div>
                            <div class="column_popup">
                                <asp:Label ID="lblDealdetails" runat="server"   ></asp:Label>
                            <br />
                                <asp:TextBox ID="txtdeal" runat="server" TextMode="MultiLine" CssClass="form_txt_96" TabIndex="20" onkeydown="return (event.keyCode!=13);"
                                    Height="160px" Width="1150px"></asp:TextBox>
                                <br />
                                <br />
                                <asp:TextBox ID="txtadddeal" runat="server" TextMode="MultiLine" CssClass="form_txt_96" TabIndex="20" onkeydown="return (event.keyCode!=13);"
                                    Height="90px" Width="1150px" Visible="False"></asp:TextBox>

                            </div>
                            <div class="column_womargin">
                            </div>
                        </div>
                        <div class="clear_br">
                        </div>
                    </asp:Panel>

                    <div class="row">
                        <center>
                            <asp:Label ID="lblMessagehow" runat="server" CssClass="form_lbl_red_s" Visible="false" Font-Bold="True"></asp:Label>
                        </center>
                        <center>
                            <asp:Button ID="btnCancel_btm" TabIndex="22" OnClick="btnCancel_Click" runat="server" Text="रदद करा" CssClass="form_lbl"></asp:Button>
                            <asp:Button ID="btn_show" runat="server" OnClick="btn_show_Click" Text="व्यवहाराचा तपशील व पूर्वावलोकन"
                                TabIndex="7" ValidationGroup="check" CssClass="form_lbl" Width="250px" />
                            <asp:Button ID="btnSaveDocInfo" runat="server" CssClass="form_lbl" Text="माहिती जतन करा" OnClick="btnSaveDocInfo_Click" BackColor="Orange" />
                            <asp:Button ID="btnsave_btm" TabIndex="23" OnClick="btnSave_Click" runat="server" Text="माहिती साठवा" CssClass="form_lbl" Enabled="false" ValidationGroup="check" OnClientClick="return CheckSign();"></asp:Button>
                            <%--<asp:Button ID="btnsave_btm" TabIndex="23" OnClick="btnSave_Click" runat="server" Text="माहिती साठवा" CssClass="form_lbl" Enabled="false" ValidationGroup="check" ></asp:Button>--%>
                            <asp:Button ID="btnReport6D_btm" TabIndex="24" OnClick="btnReport6D_Click" Enabled="false" runat="server" Text="फ़ेरफ़ार रजिस्टर उतारा" CssClass="form_lbl"></asp:Button>
                        </center>
                    </div>

                    <asp:RequiredFieldValidator ID="rfvdate1" runat="server" ControlToValidate="txtdate"
                        ErrorMessage="मृत्यू दिनांक भरा " ValidationGroup="check">*</asp:RequiredFieldValidator>
                    <asp:RequiredFieldValidator ID="rvfdate2" runat="server" ControlToValidate="txtvarsdate"
                        ErrorMessage="वारस नोंद दिनांक भरा " ValidationGroup="check">*</asp:RequiredFieldValidator>
                    <asp:RequiredFieldValidator ID="rfvno" runat="server" ControlToValidate="txtvarsregiserno"
                        ErrorMessage="वारस नोंदवही नोंद क्र भरा " ValidationGroup="check">*</asp:RequiredFieldValidator>
                    <cc1:CalendarExtender ID="CalendarExtendertxtDate" runat="server" Format="dd/MM/yyyy"
                        PopupButtonID="ImageButton1" TargetControlID="txtdate" BehaviorID="CalendarExtendertxtDate" OnClientDateSelectionChanged="checkDate">
                    </cc1:CalendarExtender>
                    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" PopupButtonID="ImageButton2" OnClientDateSelectionChanged="checkDate1"
                        TargetControlID="txtvarsdate" BehaviorID="CalendarExtender1">
                    </cc1:CalendarExtender>
                    <asp:HiddenField ID="hdfforname" runat="server" />
                    <asp:HiddenField ID="hdfMutno" runat="server" />
                    &nbsp;<cc1:ValidatorCalloutExtender ID="vcevarsdate" runat="server" TargetControlID="reqvarsdate">
                    </cc1:ValidatorCalloutExtender>
                    <cc1:ValidatorCalloutExtender ID="vceArjadar1" runat="server" TargetControlID="reqArjadar">
                    </cc1:ValidatorCalloutExtender>
                    <cc1:ValidatorCalloutExtender ID="vcekhatedar" runat="server" TargetControlID="rfvNameCriteria">
                    </cc1:ValidatorCalloutExtender>
                    <cc1:ValidatorCalloutExtender ID="vcevarsregiserno1" runat="server" TargetControlID="reqvarsregiserno">
                    </cc1:ValidatorCalloutExtender>
                    <cc1:ValidatorCalloutExtender ID="vcevarsregiserno" runat="server" TargetControlID="rexvarsregiserno">
                    </cc1:ValidatorCalloutExtender>
                    <cc1:ValidatorCalloutExtender ID="vcedate1" runat="server" TargetControlID="rfvdate1">
                    </cc1:ValidatorCalloutExtender>
                    <cc1:ValidatorCalloutExtender ID="vcalldate2" runat="server" TargetControlID="rvfdate2">
                    </cc1:ValidatorCalloutExtender>
                    <cc1:ValidatorCalloutExtender ID="vacallno" runat="server" TargetControlID="rfvno">
                    </cc1:ValidatorCalloutExtender>


                    <asp:HiddenField ID="hdfccode" runat="server" />
                    <asp:HiddenField ID="hdfMutType" runat="server" />
                    <asp:HiddenField ID="hdfMutName" runat="server" />
                    <asp:HiddenField ID="hdfOprType" runat="server" />
                    <asp:HiddenField ID="hdfSroThtype" runat="server" />
                    <asp:HiddenField ID="hdfuserid" runat="server" />
                    <asp:HiddenField ID="hfRptName" runat="server" />
                    <asp:HiddenField ID="hfOther" runat="server" />
                    <asp:HiddenField ID="hfDBATool" runat="server" />
                    <asp:HiddenField ID="hdIsServyselect" runat="server" />
                </div>

                <asp:Button ID="btnNotUse" runat="server" Text="Button" Style="display: none" />
                <cc1:ModalPopupExtender ID="mpe" runat="server" PopupControlID="pnlPopup" TargetControlID="btnNotUse"
                    OkControlID="btnYes" BackgroundCssClass="modalBackground" />

                <asp:Panel ID="pnlPopup" runat="server" Style="background-color: #FFFFFF; width: 40%; height: 20%; border: 3px solid #0DA9D0; border-radius: 12px; padding: 0;">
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

                 <div id="divImage" style="display: none">
                         <div id="blur">

                <asp:Panel ID="Panel1" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
              
                        <img alt="" src="Image/process.gif"  width="200px" height="300px" />
                     <asp:Label ID="lblText" runat="server" Font-Bold="true" ForeColor="White" Font-Size="Medium" Text=""></asp:Label>
                    </asp:Panel>
            </div>
                    </div>     
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="ddlregistername" />
        </Triggers>
    </asp:UpdatePanel>
    
</asp:Content>
