<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgOtherRightTypeChangeMutNo.aspx.cs" Inherits="pgOtherRightTypeChangeMutNo" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function Check_Click(objRef) {
            //Get the Row based on checkbox
            var row = objRef.parentNode.parentNode;
            if (objRef.checked) {
                //If checked change color to Aqua
                row.style.backgroundColor = "aqua";
            }
            else {
                //If not checked change back to original color
                if (row.rowIndex % 2 == 0) {
                    //Alternating Row Color
                    row.style.backgroundColor = "#C2D69B";
                }
                else {
                    row.style.backgroundColor = "white";
                }
            }

            //Get the reference of GridView
            var GridView = row.parentNode;

            //Get all input elements in Gridview
            var inputList = GridView.getElementsByTagName("input");

            for (var i = 0; i < inputList.length; i++) {
                //The First element is the Header Checkbox
                var headerCheckBox = inputList[0];

                //Based on all or none checkboxes
                //are checked check/uncheck Header Checkbox
                var checked = true;
                if (inputList[i].type == "checkbox" && inputList[i] != headerCheckBox) {
                    if (!inputList[i].checked) {
                        checked = false;
                        break;
                    }
                }
            }
            headerCheckBox.checked = checked;

        }
    </script>
    <script type="text/javascript">
        function checkAll(objRef) {
            var GridView = objRef.parentNode.parentNode.parentNode;
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                    if (objRef.checked) {
                        //If the header checkbox is checked
                        //check all checkboxes
                        //and highlight all rows
                        row.style.backgroundColor = "aqua";
                        inputList[i].checked = true;
                    }
                    else {
                        //If the header checkbox is checked
                        //uncheck all checkboxes
                        //and change rowcolor back to original
                        if (row.rowIndex % 2 == 0) {
                            //Alternating Row Color
                            row.style.backgroundColor = "#C2D69B";
                        }
                        else {
                            row.style.backgroundColor = "white";
                        }
                        inputList[i].checked = false;
                    }
                }
            }
        }
    </script>
    <script type="text/javascript">
        function MouseEvents(objRef, evt) {
            var checkbox = objRef.getElementsByTagName("input")[0];
            if (evt.type == "mouseover") {
                objRef.style.backgroundColor = "orange";
            }
            else {
                if (checkbox.checked) {
                    objRef.style.backgroundColor = "aqua";
                }
                else if (evt.type == "mouseout") {
                    if (objRef.rowIndex % 2 == 0) {
                        //Alternating Row Color
                        objRef.style.backgroundColor = "#C2D69B";
                    }
                    else {
                        objRef.style.backgroundColor = "white";
                    }
                }
            }
        }
    </script>
    <script type="text/javascript">
        function AreYouSure() {
            var confirm_value = document.createElement("INPUT");
            confirm_value.type = "hidden";
            confirm_value.name = "confirm_value";
            if (confirm(" करणेसाठी निवडलेले सर्वे सर्व्हे क्रमांकांसाठी काम संपल्याची घोषणा करावयाची आहे असल्यास OK बटन क्लिक करा अन्यथा Cancel बटन क्लिक करा")) {
                confirm_value.value = "Y";
            } else {
                confirm_value.value = "N";
            }
            document.forms[0].appendChild(confirm_value);
        }
    </script>
    <asp:Panel ID="pnl_orcodechange" runat="server">
        <div class="row">
            <center>
                <div>
                    <asp:Label ID="lblMutName" runat="server" Text="फेरफार प्रकार:" Font-Names="Sakal Marathi" Font-Size="Medium" BackColor="#CC66FF"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblMutNameVal" runat="server" Font-Names="Sakal Marathi" Font-Size="Medium"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblMutNo" runat="server" Text="फेरफार क्रमांक:" Font-Names="Sakal Marathi" Font-Size="Medium" BackColor="#CC66FF"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblMutNoVal" runat="server" Font-Names="Sakal Marathi" Font-Size="Medium"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                         <asp:Button ID="btnBack" runat="server" Font-Names="Sakal Marathi" OnClick="btnBack_Click" Text="मागे जा" />
                </div>
            </center>
        </div>
        <br />
        <div class="row">
            <div class="column" align="left">
                <asp:Label ID="Label104" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblOrderNo" runat="server" CssClass="form_lbl" Text="आदेश क्रमांक"></asp:Label>
            </div>
            <div class="inner_column1">
                <asp:TextBox ID="txtOrderNo" runat="server" CssClass="form_txt_160" TabIndex="4" ValidationGroup="Check" MaxLength="200"></asp:TextBox>
                <asp:RequiredFieldValidator ID="reqOrderNo" runat="server" ControlToValidate="txtOrderNo"
                    Display="None" ErrorMessage="कृपया आदेश क्रमांक भरा . " SetFocusOnError="True"
                    ValidationGroup="Check">*</asp:RequiredFieldValidator>
            </div>
            <div class="column_womargin" align="left">
                <asp:Label ID="Label105" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblDate" runat="server" CssClass="form_lbl" Text=" आदेश दिनांक"></asp:Label>
            </div>
            <div class="inner_column1">
                <asp:TextBox ID="txtOrderdate" runat="server" CssClass="form_txt_160" TabIndex="5" ValidationGroup="Check"></asp:TextBox>
                <asp:RequiredFieldValidator ID="reqOrderdate" runat="server" ControlToValidate="txtOrderdate"
                    Display="None" ErrorMessage="कृपया दिनांक निवडा. " SetFocusOnError="True" ValidationGroup="Check">*</asp:RequiredFieldValidator>
                <img id="imgCal" src="Image/calender.jpg" />
            </div>
        </div>
        <br /> <br /> <br />
        <div>
            <center>

                <asp:GridView ID="gdv_orcodeConfirm" runat="server" AutoGenerateColumns="False" CellPadding="1"
                    BorderStyle="Solid" BorderWidth="1px" CellSpacing="3" OnRowDataBound="RowDataBound" CssClass="grid">
                    <FooterStyle />
                    <RowStyle />
                    <PagerStyle VerticalAlign="Top" />
                    <SelectedRowStyle />
                    <HeaderStyle VerticalAlign="Top" />
                    <Columns>
                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" Visible="false">
                            <HeaderTemplate>
                                निवडा
                                <asp:CheckBox ID="checkAll" runat="server" onclick="checkAll(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="CheckBox1" runat="server" onclick="Check_Click(this)" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फेरफार क्रमांक" HeaderStyle-Font-Names="Sakal Marathi">
                            <ItemTemplate>
                                <asp:Label ID="lblMutNo" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक" HeaderStyle-Font-Names="Sakal Marathi">
                            <ItemTemplate>
                                <asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="इतर अधिकाराचा प्रकार" HeaderStyle-Font-Names="Sakal Marathi">
                            <ItemTemplate>
                                <asp:Label ID="lblold_orname" runat="server" Enabled="true" Text='<%# Eval("old_orname") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="इतर अधिकाराचा उपप्रकार" HeaderStyle-Font-Names="Sakal Marathi">
                            <ItemTemplate>
                                <asp:Label ID="lblold_orsubname" runat="server" Enabled="true" Text='<%# Eval("old_orsubname") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="इतर अधिकाराचा प्रकार (नवीन)" HeaderStyle-Font-Names="Sakal Marathi">
                            <ItemTemplate>
                                <asp:Label ID="lblnew_orname" runat="server" Enabled="true" Text='<%# Eval("new_orname") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="इतर अधिकाराचा उपप्रकार (नवीन)" HeaderStyle-Font-Names="Sakal Marathi">
                            <ItemTemplate>
                                <asp:Label ID="lblnew_orsubname" runat="server" Enabled="true" Text='<%# Eval("new_orsubname") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left" />
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
                <asp:Repeater ID="rptPager" runat="server">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkPage" runat="server" CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' Font-Size="Large" OnClick="Page_Changed" Text='<%#Eval("Text") %>'></asp:LinkButton>
                    </ItemTemplate>
                </asp:Repeater>
                <br />
                <br />
            </center>
        </div>
        <div class="row">
            <div class="column_s_wid10">
                <asp:Label ID="Label4" runat="server" Text="व्यवहाराचा तपशील" CssClass="form_lbl"></asp:Label>
                <asp:Label ID="Label15" runat="server" ForeColor="red" Text="*"></asp:Label>
            </div>
            <div class="column_popup">
                <asp:Label ID="lblDealdetails" runat="server"></asp:Label>
                <br />
                <asp:TextBox ID="txtdeal" runat="server" TextMode="MultiLine" CssClass="form_txt_96" TabIndex="20" onkeydown="return (event.keyCode!=13);"
                    Height="140px" Width="899px" Enabled="False"></asp:TextBox>
                <br />
                <br />
                <asp:TextBox ID="txtadddeal" runat="server" TextMode="MultiLine" CssClass="form_txt_96" TabIndex="20" onkeydown="return (event.keyCode!=13);"
                    Height="80px" Width="896px" Enabled="False"></asp:TextBox>

            </div>
            <div class="column_womargin">
            </div>
        </div>
        <div class="clear_br">
        </div>


        <div class="row">
            <center>
                <asp:Label ID="lblMessagehow" runat="server" CssClass="form_lbl_red_s" Font-Bold="True" ForeColor="#009900" Visible="False"></asp:Label>
            </center>
            <center>
                <asp:Button ID="btn_show" runat="server" OnClick="btn_show_Click" Text="व्यवहाराचा तपशील व पूर्वावलोकन"
                    TabIndex="7" ValidationGroup="check" CssClass="form_lbl" Width="250px" />
                &nbsp;&nbsp;&nbsp;
                     <asp:Button ID="btnsave_btm" TabIndex="23" OnClick="btnSave_Click" runat="server" Text="माहिती साठवा" OnClientClick="return CheckSign();" CssClass="form_lbl" ValidationGroup="check"></asp:Button>
                &nbsp;&nbsp;&nbsp;
            <asp:Button ID="btnReport6D_btm" TabIndex="24" OnClick="btnReport6D_Click" Enabled="false" runat="server" Text="फ़ेरफ़ार रजिस्टर उतारा" CssClass="form_lbl"></asp:Button>
            </center>
        </div>

    </asp:Panel>
    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" PopupButtonID="imgCal"
        TargetControlID="txtOrderdate">
    </cc1:CalendarExtender>
</asp:Content>

