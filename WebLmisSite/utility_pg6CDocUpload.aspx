<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="utility_pg6CDocUpload.aspx.cs" Inherits="pgUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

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



        function confirm_save() {

            if (!confirm('गाव नमुना ६ क - वारस नोंदवही संबंधी दस्तऐवज अपलोड करुन काम संपल्याची घोषणा करायची आहे का ? असल्यास OK क्लिक करा. घोषणा करायची नसल्यास Cancel क्लिक करा.')) {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "notOk";
                document.forms[0].appendChild(confirm_value);
                alert('कृपया, गाव नमुना ६ क - वारस नोंदवही संबंधी दस्तऐवज अपलोड करुन काम संपल्याची घोषणा करा..!');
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

        function confirm_seen() {

            if (!confirm('गाव नमुना ६ क - वारस नोंदवही संबंधी अपलोड केलेले सर्व दस्तऐवज पाहिले आहेत का ? असल्यास OK क्लिक करा. पाहिले नसल्यास Cancel क्लिक करा.')) {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "notOk";
                document.forms[0].appendChild(confirm_value);
                alert('कृपया, गाव नमुना ६ क - वारस नोंदवही संबंधी अपलोड केलेले सर्व दस्तऐवज  पाहुन  साठवा करा..!');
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



                // -->
                //

            </script>
    


        <div class="row">
<center>        <asp:Label ID="lblmsg" runat="server" CssClass="form_lbl" Font-Bold="True" Font-Size="Large" Visible="False"></asp:Label> </centre> 
        </div>

    <br />
        <div class="row">
              &nbsp;  <asp:Label ID="Label5" runat="server" CssClass="form_lbl" Text="वारस नोंदवही क्रमांक "></asp:Label>
           
                <asp:DropDownList ID="ddlmut_no" runat="server"  CssClass="form_lbl" OnSelectedIndexChanged="ddlmut_no_SelectedIndexChanged" AutoPostBack="True">
                </asp:DropDownList>
           
                <asp:FileUpload ID="fu1" CssClass="form_lbl" runat="server" Width="236px" ValidateRequestMode="Disabled" />
            
                <asp:Button ID="btnUpload" runat="server" CssClass="form_lbl" Text="अपलोड" OnClick="btnUpload_Click" />
            </div>
    <br />
       <div class="row">
              &nbsp;  <asp:GridView ID="grd1" runat="server" CssClass="grid" AutoGenerateColumns="False" OnSelectedIndexChanged="grd1_SelectedIndexChanged">
                    <Columns>
                    
                        <asp:TemplateField HeaderText="निवडा" meta:resourcekey="TemplateFieldResource1">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged"
                                                    onclick="CheckOne(this)" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                     <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource12">

                                            <ItemTemplate>
                                                <asp:Label ID="lbldistcode" runat="server" Text='<%# Eval("dist_code") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                         <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource12">
                                            <ItemTemplate>
                                                <asp:Label ID="lbltalukacode" runat="server" Text='<%# Eval("taluka_code") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource12">
                                            <ItemTemplate>
                                                <asp:Label ID="lblccode" runat="server" Text='<%# Eval("ccode") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                           <asp:TemplateField  HeaderText="वारस नोंदवही क्रमांक">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmutno" runat="server" Text='<%# Eval("waras_vfvi_no") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                         <asp:TemplateField  HeaderText="दस्तऐवज">
                                            <ItemTemplate>
                                                 <asp:Label ID="lblfilename" runat="server" Text='<%# Eval("file_name") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>                                             
                                            </ItemTemplate>
                                        </asp:TemplateField>
                        <asp:CommandField SelectText="Remove" ShowSelectButton="True" />
                    </Columns>
                     <FooterStyle CssClass="gridfooter" />
                                    <PagerStyle CssClass="gridpager" />
                                    <SelectedRowStyle CssClass="gridselectdrow" BackColor="#FF80FF" BorderColor="#400000" />
                                    <HeaderStyle CssClass="gridheader1" />
                                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
            </div>

    <br />

    <div class="row">
      &nbsp;&nbsp;<asp:CheckBox ID="chkConfirmdocumentSeen" runat="server" AutoPostBack="True"  Visible="False" OnCheckedChanged="chkConfirmdocumentSeen_CheckedChanged" />  <asp:Label ID="lblchkConfirm712Seen" runat="server" Text="वारस नोंदवही अपलोड केलेले सर्व दस्तऐवज पाहिले आहेत." Visible="False"></asp:Label> <br />
        <asp:Label ID="lblTalathiRemark" runat="server" CssClass="form_lbl" Text="वारस नोंदवही शेरा"></asp:Label>&nbsp;&nbsp;                <asp:TextBox ID="txtTalathiRemark" runat="server" CssClass="form_lbl" Height="65px" TextMode="MultiLine" Width="805px" ></asp:TextBox>
           
    </div>
    <br />

    <div class ="row">
        <center> <asp:Button ID="btnSave" runat="server" Text="काम संपल्याची घोषणा करणे" OnClick="btnSave_Click" OnClientClick="return confirm_save(click);" Enabled="False" />&nbsp;&nbsp;<asp:Button ID="btnCODocSeen" runat="server" Text="वारस नोंदवही संबंधी अपलोड केलेले सर्व दस्तऐवज पाहिले आहेत"  OnClientClick="return confirm_seen(click);" OnClick="btnCODocSeen_Click" Enabled="False" /> </center>
    </div>



</asp:Content>

                                                                                            