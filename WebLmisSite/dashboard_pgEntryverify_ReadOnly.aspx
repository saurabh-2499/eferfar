<%@ Page EnableEventValidation="false" Language="C#" MasterPageFile="~/TahMaster.master"
    AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true" CodeFile="dashboard_pgEntryverify_ReadOnly.aspx.cs"
    Inherits="dashboard_pgEntryverify_ReadOnly" Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."
    Culture="auto" meta:resourcekey="PageResource1" UICulture="auto" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=10.2.3600.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ OutputCache Location="None" VaryByParam="None" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <script src="Javascript/mfs100-9.0.2.6.js" type="text/javascript"></script>
    <script src="Javascript/jquery-3.1.1.js" type="text/javascript"></script>
    <script src="Javascript/aes.js" type="text/javascript"></script>
   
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
                       
                        if (!confirm('प्रमाणित केलेला ७/१२ हा मी प्रत्यक्ष बघितला आहे.\n\nटीप :\n१) सदर ७/१२ हा योग्यरीत्या प्रमाणित झाला असल्यास "OK" बटन क्लीक करा.\n२) सदर ७/१२ हा योग्यरीत्या प्रमाणित झाला नसल्यास "Cancel" बटन क्लीक करा.'))
                        {
                            document.getElementById("<%=hfCRemark.ClientID %>").value = "STOP";
                            return false;
                        }
                        else
                        {
                            tmp = '';
                            return true;
                        }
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


            <div class="workarea">
                <div class="container-fluid pt-3">
                    <div class="row mt-2 mb-2">
                        <div class="col-md-12">
                            <h2 class="hedline">Circle Dashboard</h2>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-2">
                            <div class="form-group">
                                <asp:Label ID="Label11"  CssClass="lbl1" runat="server" Text="Page Size : "></asp:Label>
                                <asp:DropDownList ID="ddlPageSize" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="PageSize_Changed">
                                <asp:ListItem Text="10" Value="10" />
                                <asp:ListItem Text="25" Value="25" />
                                <asp:ListItem Text="50" Value="50" />
                            </asp:DropDownList>
                                <%--<asp:DropDownList ID="ddlDistrict" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged"></asp:DropDownList>--%>
                            </div>
                        </div>
                        <div class="col-md-4">
                             <div class="form-group">
                                <asp:Label ID="Label8" runat="server" Text="गाव निवडा :" Font-Bold="true" CssClass="lbl1"></asp:Label>
                                <asp:DropDownList ID="ddlVillage" runat="server" OnSelectedIndexChanged="ddltaluka_SelectedIndexChanged" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>   
                            </div> 
                        </div>

                    </div>

                    <div class="row mt-2">
                        <div class="col-md-2">
                            <center>
                                <asp:Button ID="btnAvailableForCertififcation" runat="server"  CssClass=" btn-shine-1"  Text="प्रमाणीत करण्यास उपलब्ध" OnClick="btnAvailableForCertififcation_Click" />
                            </center>
                        </div>
                        <div class="col-md-1">
                            <center>
                                <asp:Button ID="btnCertified" runat="server" CssClass=" btn-shine-1" Text="प्रमाणित झालेले" OnClick="btnCertified_Click" />
                            </center>
                        </div>
                        <div class="col-md-2">
                            <center>
                               <asp:Button ID="btnUnmature" runat="server"  CssClass=" btn-shine-1"  Text="नोटीस बजाउन १५ दिवस न झालेले" OnClick="btnUnmature_Click" />
                            </center>
                        </div>
                        <div class="col-md-2">
                            <center>
                                 <asp:Button ID="btnNoticeNotServed" runat="server"  CssClass=" btn-shine-1"  Text="नोटीस न बजावलेले" OnClick="btnNotoceNotServed_Click" />
                            </center>
                        </div>
                        <div class="col-md-1">
                            <center>
                                <asp:Button ID="btnObjection" runat="server"  CssClass=" btn-shine-1"  Text="आक्षेप असलेले" OnClick="btnObjection_Click" />
                            </center>
                        </div>
                        <div class="col-md-2">
                            <center>
                                <asp:Button ID="btnObjectionNotGiven" runat="server"  CssClass=" btn-shine-1"  Text="हरकत न भरलेले" OnClick="btnObjectionNotGiven_Click" />
                            </center>
                        </div>
                        <div class="col-md-2">
                            <center>
                                <asp:Button ID="btnPreviewFailed" runat="server"  CssClass=" btn-shine-1"  Text="सर्कल पूर्वावलोकन नामंजूर" OnClick="btnPreviewFailed_Click" />
                            </center>
                        </div>
                    </div>



                   <div class="row">
                        <div class="col-md-12">
                            <center>
                                <p class="subtitle fancy" runat="server" id="show1" ><span>प्रमाणीत करण्यास उपलब्ध</span></p>
                                <p class="subtitle fancy" runat="server" id="show2"><span>प्रमाणित झालेले</span></p>
                                <p class="subtitle fancy" runat="server" id="show3" ><span>नोटीस बजाउन १५ दिवस न झालेले</span></p>
                                <p class="subtitle fancy" runat="server" id="show4" ><span>नोटीस न बजावलेले</span></p>
                                <p class="subtitle fancy" runat="server" id="show5" ><span>आक्षेप असलेले</span></p>
                                <p class="subtitle fancy" runat="server" id="show6" ><span>हरकत न भरलेले</span></p>
                                <p class="subtitle fancy" runat="server" id="show7" ><span>सर्कल पूर्वावलोकन नामंजूर</span></p>
                            </center>
                        </div>
                    </div>


                    <asp:Panel ID="pnl2" runat="server" Visible="false">
                <asp:MultiView ID="MultiView1" runat="server">
                    <asp:View ID="View2" runat="server">
                       
                        <asp:Panel ID="Panel10" runat="server">

                            <%--<center>
                                PageSize:
                            
                                <asp:Label ID="lblVillage" runat="server" Text="गाव निवडा :" Font-Bold="true" CssClass="form_lbl"></asp:Label>
                                                              

                                <asp:Label ID="lblReEntryLimit" runat="server" Font-Bold="true" CssClass="form_lbl" Text="" ForeColor="Green"></asp:Label>
                                <br />                             
                             
                            </center>--%>
                            <center>
                                <asp:Label ID="lblstr" runat="server"></asp:Label>
                            </center>
                            <br />
                            <div class="row">
                                <div class="col-md-12">
                                    <asp:Panel ID="Panel3" runat="server" Width="100%">
                                <asp:GridView ID="gdvCertify" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                    OnRowCommand="gdvCertify_RowCommand"
                                    BorderWidth="1px" TabIndex="3" CssClass="grid grdtbl"
                                    meta:resourcekey="gdvCertifyResource1" OnRowDataBound="gdvCertify_RowDataBound" OnDataBound="gdvCertify_DataBound">
                                    <Columns>
                                      <%--  <asp:TemplateField HeaderText="निवडा"  meta:resourcekey="TemplateFieldResource1">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox1" Enabled="false" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged"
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
                                        </asp:TemplateField>--%>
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
                                                <asp:Button ID="button2" runat="server"  Enabled="false"  CommandName="select" Text="७/१२" CssClass="form_lbl"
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
                                       <%-- <asp:TemplateField HeaderText="गाव नमुना ७ ऑनलाईन उपलब्ध करणे">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox2" Enabled="false"  runat="server" AutoPostBack="True" OnClick="RORConfirmation(event);"  OnCheckedChanged="CheckBox2_CheckedChanged" />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>--%>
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
                                    <SelectedRowStyle CssClass="gridselectdrow" BackColor="#fff" BorderColor="#400000" />
                                    <HeaderStyle CssClass="gridheader1 grdhead" />
                                    <RowStyle CssClass="gridrow" />
                                </asp:GridView>

                                <br />
                                   <asp:Repeater ID="rptPager" runat="server">
                                <ItemTemplate>
                                    <asp:LinkButton Font-Size="Large" ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' OnClick="Page_Changed"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:Repeater>

                            &nbsp;
                            <asp:Button Visible="false" ID="Button6" CssClass="form_lbl"  runat="server" Text="डॅशबोर्ड अद्यावत करा" OnClick="Button6_Click" />

                            </asp:Panel>
                                </div>
                            </div>
                         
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



                </div>
            </div>





















            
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
            <div id="divpopup" class="ontop_cirlce" style="display:none">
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

            <%-- seema--%>


            <div id="divpopupCOEh" class="ontop_cirlce" style="display: none">
               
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

            <div id="divpopup_bio" class="ontop_cirlce" style="display: none">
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
                                <div class="column_big_smargin" style="text-align: center">
                                   
                                        <asp:Label ID="Label6" runat="server" Text="Secugen आवृत्ती निवडा :" CssClass="form_lbl"></asp:Label>
                                  
                                   
                                        <select name="dev" id="dev" class="form_txtdrp">
                                            <%--<option value="0">FDP02</option>--%>
                                            <option value="1" selected="selected">फ़.डी.यु०२</option>
                                            <option value="2">फ़.डी.यु०३</option>
                                            <option value="3">फ़.डी.यु०४</option>
                                            <option value="4">फ़.डी.यु०५</option>
                                            <%--  <option value="3">FDU04</option>--%>
                                        </select>
                                        <br />
                                        <input id="Button3" name="open" onclick="fnOpenDevice_secugen();" type="button" value="साधन चालु करा"
                                            class="form_lbl" />
                                   
                                </div>
                            </div>
                            <div class="clear">
                                <br />
                            </div>
                            <div class="row">
                                <div class="column_big_smargin" style="text-align: center">
                                    <object id="objFP1" border="1" classid="CLSID:D547FDD7-82F6-44e8-AFBA-7553ADCEE7C8"
                                        codebase="http://127.0.0.1/BioMetricWebSite/Forms/sgfplibx.ocx#version=3.5.0.0"
                                        height="182" name="objFP1" style="left: 0px; width: 130px; top: 0px; height: 182px"
                                        width="149">
                                        <param name="_Version" value="131073">
                                        <param name="_ExtentX" value="2646">
                                        <param name="_ExtentY" value="1323">
                                        <param name="_StockProps" value="64">
                                        <param name="CodeName" value="3">
                                        <param name="MinutiaeMode" value="768">
                                    </object>
                                    <object id="OBJECT2" border="1" classid="CLSID:D547FDD7-82F6-44e8-AFBA-7553ADCEE7C8"
                                        codebase="http:///127.0.0.1/BioMetricWebSite/Forms/sgfplibx.ocx#version=3.5.0.0"
                                        name="objFP1" style="left: 0px; visibility: hidden; width: 1px; top: 0px;" visible="false">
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
                                    <input id="Button4" name="btnCapture1" onclick="fnCapture0_secugen();" type="button" value="बोटांचा ठसा"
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
