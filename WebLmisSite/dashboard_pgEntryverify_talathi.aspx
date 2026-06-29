<%@ Page EnableEventValidation="false" Language="C#" MasterPageFile="~/InnerMaster.master"
    AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"  CodeFile="dashboard_pgEntryverify_talathi.aspx.cs"
    Inherits="pgEntryverify_talathi" Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."
    Culture="auto" meta:resourcekey="PageResource1" UICulture="auto" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=10.2.3600.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ OutputCache Location="None" VaryByParam="None" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <script type="text/javascript">
                function CheckOne(obj) {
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


                function change(obj) {
                    if (obj.checked) {
                        if (confirm('सदर फेरफाराचे पूर्वावलोकन योग्य आहे व हा फेरफार मंजूर करावयाचा आहे का ?')) {
                            return true;
                        }
                        else {
                            obj.checked = false;
                            return false;
                        }

                    }
                }

                function change1(obj) {
                    if (obj.checked) {
                        if (confirm('सदर फेरफाराचे पूर्वावलोकन योग्य नाही व हा फेरफार नामंजूर करावयाचा आहे का ?')) {
                            return true;
                        }
                        else {
                            obj.checked = false;
                            return false;
                        }
                    }
                }

            </script>     



            <asp:Panel ID="pnl2" runat="server" Visible="false">               
                <asp:MultiView ID="MultiView1" runat="server">
                    <asp:View ID="View2" runat="server">
                            <marquee style="font-weight: bold; background-color:aqua; font-size: 14px;  color: #006600">आपल्या साजामधील काही ७/१२ अभिलेख फेरफार नोंदी प्रमाणित झाल्यानंतर डिजिटल स्वाक्षरीत झालेले नाहीत. या सातबारांची यादी 'फेरफार पश्चात ७/१२ अभिलेख डिजिटल स्वाक्षांकित करण्यास पात्र  सर्व्हे क्रमांकाचा अहवाल' या अहवालात दिलेली आहे. तरी सदर अहवालाचा उपयोग करून  ७/१२ तात्काळ डिजिटल स्वाक्षरीत करण्यात यावेत.</marquee>
              
                        <div>
                            <table>
                                <tr>
                                    <td valign="top"> PageSize:
                            <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="PageSize_Changed">
                                <asp:ListItem Text="10" Value="10" />
                                <asp:ListItem Text="25" Value="25" />
                                <asp:ListItem Text="50" Value="50" />
                            </asp:DropDownList></td>
                                    <td style="width: 29px; " valign="top">
                                        <asp:HyperLink ID="HyperLink1" runat="server" Font-Size="Medium" NavigateUrl="~/utility_pgselectMutation.aspx">फेरफारची माहिती भरणे</asp:HyperLink>
                                    </td>
                                    <td style="width: 15px; " valign="top"></td>
                                    <td style="width: 30px; " valign="top">
                                        <asp:HyperLink ID="HyperLink3" runat="server" Font-Size="Medium" NavigateUrl="~/notice_pgLrMutationEntry.aspx">  नमुना-9 नोटीस </asp:HyperLink>
                                    </td>
                                    <td style="width: 15px; " valign="top"></td>
                                    <td style="width: 30px; " valign="top">
                                        <asp:Button ID="tbnDSDAfterMutationPendancy" runat="server" Text="फेरफार पश्चात ७/१२ अभिलेख डिजिटल स्वाक्षांकित करण्यास पात्र  सर्व्हे क्रमांकाचा अहवाल" OnClick="tbnDSDAfterMutationPendancy_Click" />
                                    </td>
                                    <td style="width: 15px; " valign="top"></td>
                                    <td valign="top" style="width: 300px; " >
                                         <div style="float:left;height: 60px;margin-top:-8%;">    
                                        <asp:ImageButton ID="imgbtnsms"  runat="server"  ImageUrl="~/Image/read.png" Height="60px" OnClick="imgbtnsms_Click" />
                                   </div>
                                        <div style="float:left;border-radius:50%;width: 30px;height: 25px;background-color:red;text-align:center;vertical-align:middle;margin-top:-8%;">
                                             <asp:Label ID="lblsmsmsg1" runat="server" Text=""></asp:Label>
                                            </div>
                                        <div style="float:left;margin-top:-8%;">                                 <asp:Label ID="lblsmsmsg2" runat="server" Text=""></asp:Label>
                                            </div>       
                                        </td>
                                    <td style="width: 300px; " valign="top"> <asp:Button ID="btnPushAadharData" runat="server" CssClass="form_lbl" OnClick="btnPushAadharData_Click" Text="Import Aadhar Data" Visible="False" />
                                        </td>
                                </tr>
                                <tr>
                                    
                                    <td style="width: 54px; height: 1px;" valign="top">
                                        <asp:Button ID="btn15daysCompleted" runat="server" BackColor="DarkSeaGreen" ForeColor="Black" BorderColor="Black" Text="नोटीस देऊन १५ दिवस पूर्ण झालेले" OnClick="btn15daysCompleted_Click"  />

                                    </td>

                                     <td style="width: 54px; height: 1px;" valign="top">
                                        <asp:Button ID="btn15daysNotCompleted" runat="server" BackColor="Teal" ForeColor="Black" BorderColor="Black" Text="नोटीस बजाउन १५ दिवस न झालेले" OnClick="btn15daysNotCompleted_Click" />

                                    </td>

                                     <td style="width: 54px; height: 1px;" valign="top">
                                        <asp:Button ID="btnNoticeNOtServed" runat="server" BackColor="Thistle" ForeColor="Black" BorderColor="Black" Text="नोटीस न बजावलेले" OnClick="btnNoticeNOtServed_Click"  />

                                    </td>  
                                    
                                    <td style="width: 54px; height: 1px;" valign="top">
                                        <asp:Button ID="btnObjected" runat="server" BackColor="crimson" ForeColor="Black" BorderColor="Black" Text="आक्षेप असलेले" OnClick="btnObjected_Click" />

                                    </td>  
                                    
                                     <td style="width: 54px; height: 1px;" valign="top">
                                        <asp:Button ID="btnObjectionNotGiven" runat="server" BackColor="DarkKhaki" ForeColor="Black" BorderColor="Black" Text="हरकत न भरलेले" OnClick="btnObjectionNotGiven_Click"  />

                                    </td> 
                                    <td style="height: 1px;" valign="top">
                                        <asp:Button ID="btnWrongPreview" runat="server" BackColor="PeachPuff" ForeColor="Black" BorderColor="Black" Text="सर्कल पूर्वावलोकन नामंजूर" OnClick="btnWrongPreview_Click" />
                                        <asp:Label ID="lbledittype" runat="server" Text="फेरफार प्रकार" CssClass="form_lbl"></asp:Label>
                                         <asp:DropDownList ID="dlledittype" runat="server"  AutoPostBack="true" CssClass="form_drptxt" OnSelectedIndexChanged="dlledittype_SelectedIndexChanged"  >
                        </asp:DropDownList>
                                    </td>                                  

                    
                       
                    </div>
                                </tr>
                            </table>
                        </div>
                        <asp:Panel ID="Panel10" runat="server">                            

                            <asp:Panel ID="Panel3" runat="server"  Width="95%" >
                                &nbsp;<asp:GridView ID="gdvCertify" runat="server" AutoGenerateColumns="False" BorderWidth="1px"
                                    CellPadding="4" CssClass="grid" meta:resourcekey="gdvCertifyResource1" OnRowCommand="gdvCertify_RowCommand"
                                    OnRowDataBound="gdvCertify_RowDataBound" OnRowEditing="gdvCertify_RowEditing" TabIndex="3">
                                    <Columns>
                                        <asp:TemplateField HeaderText="निवडा" meta:resourcekey="TemplateFieldResource1" Visible="False">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged"
                                                    onclick="CheckOne(this)" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="checklist" meta:resourcekey="TemplateFieldResource1"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="btnchecklist" runat="server" CommandName="select" meta:resourcekey="btnchecklistResource1"
                                                    Text="check" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="नवीन खाते" meta:resourcekey="TemplateFieldResource51">
                                            <ItemTemplate>
                                                <asp:Button ID="btnNewKh" runat="server" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"
                                                    CommandName="btnNewKh" Text="नवीन खाते" ToolTip="नोंदणीकृत फेरफारकरीता या पर्यायाचा वापर करावा" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField  HeaderText="रजिस्टर फेरफार प्रक्रिया" meta:resourcekey="TemplateFieldResource51">
                                            <ItemTemplate>
                                                <asp:Button ID="btnskn" runat="server" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"
                                                    CommandName="btnskn" Text="रजिस्टर फेरफार प्रक्रिया" ToolTip="नोंदणीकृत फेरफारकरीता या पर्यायाचा वापर करावा" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="पूर्वावलोकन" meta:resourcekey="TemplateFieldResource51">
                                            <ItemTemplate>
                                                <asp:Button ID="Preview" runat="server" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"
                                                    CommandName="Preview" Text="पूर्वावलोकन" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       <%-- seema--%>
                                         <asp:TemplateField HeaderText="सर्कल सुचना " >
                                            <ItemTemplate>
                                                <asp:Button ID="Preview_certificationnew" runat="server" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"
                                                    CommandName="Preview_certificationnew" Enabled="false" Text="सर्कल सुचना" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <%-- seema--%>

                                        <asp:TemplateField HeaderText="हरकतीचा शेरा भरा" meta:resourcekey="TemplateFieldResource51">
                                            <ItemTemplate>
                                                <asp:Button ID="editObjection" runat="server" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"
                                                    CommandName="editObjection" Text="हरकतीचा शेरा भरा" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        

                                        <asp:TemplateField HeaderText="पूर्वावलोकन शेरा" meta:resourcekey="TemplateFieldResource51" Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="Preview_certification" runat="server" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"
                                                    CommandName="Preview_certification" Enabled="false" Text="पूर्वावलोकन शेरा" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="७/१२ प्रमाणीत करणे" meta:resourcekey="TemplateFieldResource3"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="button1" runat="server" CommandName="select" CssClass="form_lbl"
                                                    meta:resourcekey="button1Resource1" Text="प्रमाणीत करणे" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Preview" meta:resourcekey="TemplateFieldResource4"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="btnprv" runat="server" CommandName="select" CssClass="form_lbl" meta:resourcekey="btnprvResource1"
                                                    Text="पूर्वावलोकन" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फ़ेरफ़ार रद्द करणे" meta:resourcekey="TemplateFieldResource5"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="btnMutCancel" runat="server" CommandName="select" CssClass="form_lbl"
                                                    meta:resourcekey="btnMutCancelResource1" Text="रद्द करा" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="तलाठि शेरा" meta:resourcekey="TemplateFieldResource6"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="btnDeal" runat="server" CommandName="select" CssClass="form_lbl"
                                                    meta:resourcekey="btnDealResource1" Text="शेरा" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:CommandField ButtonType="Button" EditText="Change" HeaderText="SellerNameChange"
                                            meta:resourcekey="CommandFieldResource1" ShowEditButton="True" Visible="False" />
                                        <asp:TemplateField HeaderText="७/१२ पहा" meta:resourcekey="TemplateFieldResource7"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="button2" runat="server" CommandName="select" CssClass="form_lbl"
                                                    meta:resourcekey="button2Resource1" Text="७/१२" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फ़ेरफ़ार माहिती" meta:resourcekey="TemplateFieldResource8"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="btnMuationshow" runat="server" CommandName="select" CssClass="form_lbl"
                                                    meta:resourcekey="btnMuationshowResource1" Text="फ़ेरफ़ार" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फ़ेरफ़ार रजिस्ट्रर(6)" meta:resourcekey="TemplateFieldResource9"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="btn6dshow" runat="server" CommandName="select" CssClass="form_lbl"
                                                    meta:resourcekey="btn6dshowResource1" Text="6" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sro बजावलेली नोटिस" meta:resourcekey="TemplateFieldResource10"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="buttonnotices" runat="server" CommandName="select" CssClass="form_lbl"
                                                    meta:resourcekey="buttonnoticesResource1" Text="नोटिस ९" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="तलाठि बजावलेली नोटिस" meta:resourcekey="TemplateFieldResource11"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Button ID="butttalthinotices" runat="server" CommandName="select" CssClass="form_lbl"
                                                    meta:resourcekey="butttalthinoticesResource1" Text="त.नोटिस ९" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="TemplateFieldResource12" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblccode" runat="server" CssClass="form_lbl" meta:resourcekey="lblccodeResource1"
                                                    Text='<%# Eval("ccode") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="गाव" meta:resourcekey="TemplateFieldResource13">
                                            <ItemTemplate>
                                                <asp:Label ID="lblvillage" runat="server" CssClass="form_lbl" meta:resourcekey="lblvillageResource1"
                                                    Text='<%# Eval("village_name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फेरफार क्रमांक" meta:resourcekey="TemplateFieldResource14">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn0" runat="server" CssClass="form_lbl" meta:resourcekey="lblColumn0Resource1"
                                                    Text='<%# Eval("mut_no") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फेरफाराचा प्रकार" meta:resourcekey="TemplateFieldResource15">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmut_name" runat="server" CssClass="form_lbl" meta:resourcekey="lblmut_nameResource1"
                                                    Text='<%# Eval("mut_name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फ़ेरफ़ाराचे type" meta:resourcekey="TemplateFieldResource16"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmut_type" runat="server" CssClass="form_lbl" meta:resourcekey="lblmut_typeResource1"
                                                    Text='<%# Eval("mut_type") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         
                                        <asp:TemplateField HeaderText="सर्वे क्रमांक" meta:resourcekey="TemplateFieldResource17">
                                            <ItemTemplate>
                                                <asp:Label ID="lblpins" runat="server" CssClass="form_lbl" meta:resourcekey="lblpinsResource1"
                                                    Text='<%# Eval("pincase") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="सर्वे क्रमांक" meta:resourcekey="TemplateFieldResource18"
                                            Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn" runat="server" CssClass="form_lbl" meta:resourcekey="lblColumnResource1"
                                                    Text='<%# Eval("pin") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फेरफार योग्यरीत्या प्रमाणित झाला" Visible="False">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox4" runat="server" AutoPostBack="True"  />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फेरफार योग्यरीत्या प्रमाणित झाला नाही" Visible="False">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox5" runat="server" AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="TemplateFieldResource19" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn1" runat="server" CssClass="form_lbl" meta:resourcekey="lblColumn1Resource1"
                                                    Text='<%# Eval("pin1") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="TemplateFieldResource20" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn2" runat="server" CssClass="form_lbl" meta:resourcekey="lblColumn2Resource1"
                                                    Text='<%# Eval("pin2") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="TemplateFieldResource21" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn3" runat="server" CssClass="form_lbl" meta:resourcekey="lblColumn3Resource1"
                                                    Text='<%# Eval("pin3") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="TemplateFieldResource22" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn4" runat="server" CssClass="form_lbl" meta:resourcekey="lblColumn4Resource1"
                                                    Text='<%# Eval("pin4") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="TemplateFieldResource23" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn5" runat="server" CssClass="form_lbl" meta:resourcekey="lblColumn5Resource1"
                                                    Text='<%# Eval("pin5") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="TemplateFieldResource24" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn6" runat="server" CssClass="form_lbl" meta:resourcekey="lblColumn6Resource1"
                                                    Text='<%# Eval("pin6") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="TemplateFieldResource25" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn7" runat="server" CssClass="form_lbl" meta:resourcekey="lblColumn7Resource1"
                                                    Text='<%# Eval("pin7") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="TemplateFieldResource26" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn8" runat="server" CssClass="form_lbl" meta:resourcekey="lblColumn8Resource1"
                                                    Text='<%# Eval("pin8") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="notice_issue_date" NullDisplayText="नोटीस बजावलेली नाही" HeaderText="नोटीस बजावल्याचा दिनांक" ControlStyle-CssClass="form_lbl" />


                                        <asp:TemplateField meta:resourcekey="TemplateFieldResource17" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObjection" runat="server" CssClass="form_lbl" meta:resourcekey="lblpinsResource1"
                                                    Text='<%# Eval("isobjection") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="TemplateFieldResource30" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReg" runat="server" CssClass="form_lbl" meta:resourcekey="lblpinsResource1"
                                                    Text='<%# Eval("table_name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                          <asp:TemplateField meta:resourcekey="TemplateFieldResource30" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblcircleremark" runat="server" CssClass="form_lbl" meta:resourcekey="lblpinsResource1"
                                                    Text='<%# Eval("circle_remark") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                         <asp:TemplateField  Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblnamanjur" runat="server" CssClass="form_lbl" 
                                                    Text='<%# Eval("ref_no2") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField  Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblnotice_code" runat="server" CssClass="form_lbl" 
                                                    Text='<%# Eval("notice_code") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField  Visible="False">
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

                                         <asp:TemplateField HeaderText="फेरफाराचे एकूण दिवस" meta:resourcekey="TemplateFieldResource14">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldays" runat="server" CssClass="form_lbl" meta:resourcekey="lblColumn0Resource1"
                                                    Text='<%# Eval("pending_days") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:BoundField DataField="notice_inti_date" NullDisplayText="नोटीस काढलेली नाही" HeaderText="नोटीस काढल्याचा दिनांक" ControlStyle-CssClass="form_lbl" />
                                                                  
                                         </Columns>
                                    <FooterStyle CssClass="gridfooter" />
                                    <PagerStyle CssClass="gridpager" />
                                    <SelectedRowStyle CssClass="gridselectdrow" />
                                    <HeaderStyle CssClass="gridheader1" />
                                    <RowStyle CssClass="gridrow" />
                                </asp:GridView>
                            </asp:Panel>
                            <br />
                             <asp:Repeater ID="rptPager" runat="server" >
                                <ItemTemplate>
                                    <asp:LinkButton  Font-Size="Large"  ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' OnClick="Page_Changed"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:Repeater>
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
                    </asp:View>
                
                </asp:MultiView>
            </asp:Panel>

        </ContentTemplate>


    </asp:UpdatePanel>

    <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
        <ProgressTemplate>


            <div id="blur">

                <asp:Panel ID="PanelProgress" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
                    <br />
                    <img src="Image/process.gif"  width="200px" height="300px" />
                    <br />
                    <br />
                    <br />

                </asp:Panel>

            </div>


        </ProgressTemplate>
    </asp:UpdateProgress>

    <asp:MultiView ID="MultiView2" runat="server">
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
            <%-- <marquee style="font-weight: bold; font-size: 13px; color: #006600">!!!!! युजरने व्हेरीफ़ै बटन वापरुन नंतर सर्टीफ़ै बटन क्लीक करावे !!!!!</marquee>--%>
        </asp:View>

      

    </asp:MultiView>

     <%-- seema--%>
     <div id="divpopup" class="ontop_cirlce">
                <div style="background-color: white; position: fixed; left: 15%; top: 30%; min-height: 10%; min-width: 30%; border: 2px solid orange;">
                    <center>
                        <table>
                            <tr>
                                <td style="width: 30px"></td>
                                <td style="width: 800px"></td>
                                <td style="width: 60px"></td>
                            </tr>
                             <tr>
                                <td style="width: 30px"></td>
                                <td style="width: 800px; color:red;""> सर्कल यांसकडून ग्राम महसूल अधिकारी यांस सुचना : </td>
                                <td style="width: 60px"></td>
                            </tr>
                           
                              <tr>
                                <td> 
              <%--  <asp:Label ID="lblremarkco" runat="server" Text="शेरा"  CssClass="form_lbl_med" ></asp:Label>--%></td>
                                  <td>
                                    <asp:TextBox ID="txtremark" runat="server" CssClass="form_txt_query" TextMode="MultiLine" ReadOnly="true"  BorderColor="Blue" BorderWidth="1" Width="800px" Height="200px"  ></asp:TextBox>
                    </td>
                                <td> <asp:Button ID="btnback" runat="server" Text="मागे जा" OnClick="btnback_Click" 
                                     CssClass="form_lbl" />
                                    </td>
                            </tr>
                        </table>
                    </center>
                </div>
            </div>
     <%-- seema--%>

    <asp:HiddenField ID="hf1" runat="server" />
    &nbsp;
    <asp:HiddenField ID="hfservarthpk" runat="server" />
    <br />
    <br />
    <asp:HiddenField ID="hfRorSignedString" runat="server" />
    <asp:HiddenField ID="hfRorSigningString" runat="server" />
    <asp:HiddenField ID="hfRorCertifiedString" runat="server" />
    &nbsp;
    <asp:HiddenField ID="hf_villagecode" runat="server" />
    <asp:HiddenField ID="hf_sevarth" runat="server" />
    <asp:HiddenField ID="hf_dbnm" runat="server" />
    <asp:HiddenField ID="hf_schmanm" runat="server" />
    <asp:HiddenField ID="hfc" runat="server" Value="" />
    <asp:HiddenField ID="hfCheckData" runat="server" />
    <asp:HiddenField ID="hf_verify" runat="server" />
</asp:Content>
