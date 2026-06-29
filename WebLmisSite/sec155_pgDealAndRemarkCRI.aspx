<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgDealAndRemarkCRI.aspx.cs" Inherits="pgDealAndRemarkCRI" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
        function numeric(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode > 31 && ((charCode >= 48 && charCode <= 57) || charCode == 46))
                return true;
            else {
                alert('कृपया फेरफार क्रमांक अंकात भरा.....!!!!!!');
                return false;
            }
        }
    </script>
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
            if (confirm("सदर गावातील सर्व चुकीचे फेरफार तपशिल / मंडळ अधिकारी शेरा दुरुस्त करण्याचे काम झाले आहे का?")) {
                confirm_value.value = "Y";
            } else {
                confirm_value.value = "N";
            }
              document.forms[0].appendChild(confirm_value);
         }

         function nTimesAllow() {
             var confirm_value = document.createElement("INPUT");
             confirm_value.type = "hidden";
             confirm_value.name = "confirm_value";
             if (confirm("सदर फेरफार क्रमांक कलम १५५ च्या आदेशाने फेरफार रजिस्टर दुरुस्त करण्यासाठी दुबार उपलब्ध करायचा आहे का?")) {
                 confirm_value.value = "Y";
             } else {
                 confirm_value.value = "N";
             }
             document.forms[0].appendChild(confirm_value);
         }

         function AreYouSure_confirm() {
             var confirm_value = document.createElement("INPUT");
             confirm_value.type = "hidden";
             confirm_value.name = "confirm_value1";
             if (confirm("सर्व दुरुस्त केलेले फेरफाराचे तपशिल / मंडळ अधिकारी शेरा अचूक असल्याची खात्री केली आहे का?")) {
                 confirm_value.value = "Y";
             } else {
                 confirm_value.value = "N";
             }
             document.forms[0].appendChild(confirm_value);
         }
    </script>
    <asp:Panel ID="pnlDealRemarkChange" runat="server">
        <br />
        <div class="row">
            <center>
                <div style="border-style: solid; border-color: inherit; border-width: thin; width: 80%">
                    <asp:Label ID="lblMutNo" runat="server" Text="फेरफार क्रमांक टाका" Font-Names="Sakal Marathi" Font-Size="Medium" BackColor="#CC66FF"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtMutNo" runat="server" Font-Names="Sakal Marathi" Font-Size="Medium" Width="84px" onkeypress="return numeric(event)"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="btnSearch" runat="server" Text="फेरफार क्रमांकाची माहिती पहा" Font-Names="Sakal Marathi" Font-Size="Medium" OnClick="btnSearch_Click" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="btnworkComplte" runat="server" Text="काम संपल्याची घोषणा करा" Font-Names="Sakal Marathi" Font-Size="Medium"  Enabled="false" OnClick="btnworkComplte_Click"  OnClientClick=" AreYouSure();" /> 
                    <asp:Button ID="BtnNtimesAllow" runat="server" Text="कलम १५५ च्या आदेशाने फेरफार रजिस्टर दुरुस्त करण्यासाठी दुबार उपलब्ध करणे " Font-Names="Sakal Marathi" Font-Size="Medium"  Enabled="true"   OnClientClick="nTimesAllow();" OnClick="BtnNtimesAllow_Click" />
                </div>
            </center>
        </div>
        <br />
        <asp:Panel ID="pnlMutNoSearch" runat="server">
            <center>
                <asp:Label ID="lblMutNoDetails" runat="server" Font-Names="Sakal Marathi" Font-Size="Medium" Visible="False" BackColor="#CC66FF"></asp:Label>
              <br /> <br /><div><center> <asp:Button ID="btnSave" runat="server" Text="साठवा" Font-Names="Sakal Marathi" Font-Size="Medium" Enabled="False" Visible="False" OnClick="btnSave_Click" OnClientClick="AreYouSure_confirm();"/></center> </div>
                
                <asp:GridView ID="gdvMutNoSearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
                    CssClass="grid" BorderStyle="None" BorderWidth="1px" CellSpacing="3" Width="95%">

                    <PagerStyle VerticalAlign="Top" />
                    <HeaderStyle VerticalAlign="Top" />
                    <Columns>
                        <asp:TemplateField HeaderText="फेरफार क्रमांक" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblMutNo" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फेरफार प्रकार" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblmut_name" runat="server" Enabled="true" Text='<%# Eval("mut_name") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फेरफार दिनांक" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblmut_date" runat="server" Enabled="true" Text='<%# Eval("mut_date") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फेरफाराचा तपशिल" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <div style="text-align:left">
                                <asp:Label ID="lbldeal_text" runat="server" Enabled="true" Text='<%# Eval("deal_text") %>'
                                    CssClass="form_lbl"></asp:Label></div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="मंडळ अधिकारी शेरा" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                 <div style="text-align:left">
                                <asp:Label ID="lblcircle_remark" runat="server" Enabled="true" Text='<%# Eval("circle_remark") %>'
                                    CssClass="form_lbl"></asp:Label></div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>                
                  <asp:GridView ID="gvdealremarkConfirm" runat="server" AutoGenerateColumns="False" CellPadding="1"
                    CssClass="grid" BorderStyle="None" BorderWidth="1px" CellSpacing="3" Width="100%" Visible="false" OnRowDataBound ="RowDataBound">
                    <PagerStyle VerticalAlign="Top" />
                    <HeaderStyle VerticalAlign="Top" />
                    <Columns>
                         <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left">
                            <HeaderTemplate>
                               निवडा <asp:CheckBox ID="checkAll" runat="server" onclick="checkAll(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="CheckBox1" runat="server" onclick="Check_Click(this)" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फेरफार क्रमांक" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblMutNo" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("survey_numbers") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फेरफाराचा तपशिल(जुना)" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <div style="text-align:left">
                                <asp:Label ID="lblold_deal_text" runat="server" Enabled="true" Text='<%# Eval("old_deal_text") %>'
                                    CssClass="form_lbl"></asp:Label></div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फेरफाराचा तपशिल(नवीन)" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <div style="text-align:left">
                                <asp:Label ID="lblnewdeal_text" runat="server" Enabled="true" Text='<%# Eval("new_deal_text") %>'
                                    CssClass="form_lbl"></asp:Label></div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="मंडळ अधिकारी शेरा(जुना)" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <div style="text-align:left">
                                <asp:Label ID="lblold_remark_text" runat="server" Enabled="true" Text='<%# Eval("old_remark_text") %>'
                                    CssClass="form_lbl"></asp:Label></div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="मंडळ अधिकारी शेरा(नवीन)" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <div style="text-align:left">
                                <asp:Label ID="lblnew_remark_text" runat="server" Enabled="true" Text='<%# Eval("new_remark_text") %>'
                                    CssClass="form_lbl"></asp:Label></div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="बदल करण्याचे कारण" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                 <div style="text-align:left">
                                <asp:Label ID="lblchange_reason" runat="server" Enabled="true" Text='<%# Eval("change_reason") %>'
                                    CssClass="form_lbl"></asp:Label></div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
            </center>
        </asp:Panel>
        <br />
        <asp:Panel ID="pnlNewDealRemarks" runat="server">
            <div>
                <center>
                    <asp:Label ID="lblNewDeal" runat="server" Text="फेरफाराचा तपशिल (नवीन) " Font-Names="Sakal Marathi" Font-Size="Medium" BackColor="#CC66FF" Visible="False"></asp:Label>
                    <br /> <br />
                <div style="text-align:left"><asp:Label ID="lblGuid" runat="server" Font-Names="Sakal Marathi" Font-Size="Medium" Visible="False"  Text="टीप: फेरफाराचा तपशिल भरताना , नोंदीचा प्रकार , फेरफाराचा दिनांक व माहिती मिळालेचा दिनांक यामध्ये बदल करू नये. " ForeColor ="Red"></asp:Label></div>
                    <asp:TextBox ID="txtNewDeal" runat="server" Height="153px" TextMode="MultiLine" Width="992px" Enabled="False" Visible="False" Font-Names="Sakal Marathi" Font-Size="Small"></asp:TextBox></center>
            </div>
            <br /> <br />
            <div>
                <center>
                    <asp:Label ID="lblNewRemark" runat="server" Text="मंडळ अधिकारी शेरा (नवीन) " Font-Names="Sakal Marathi" Font-Size="Medium" BackColor="#CC66FF" Visible="False"></asp:Label>
                    <br />
                    <asp:TextBox ID="c" runat="server" Height="88px" TextMode="MultiLine" Width="992px" Enabled="False" Visible="False" Font-Names="Sakal Marathi" Font-Size="Small"></asp:TextBox></center>
            </div>
             <br /> <br />
            <div>
                <center>
                    <asp:Label ID="lblChangeReason" runat="server" Text="फेरफाराचा तपशिल / मंडळ अधिकारी शेरा बदलण्याचे कारण. " Font-Names="Sakal Marathi" Font-Size="Medium" BackColor="#CC66FF" Visible="False"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtReason" runat="server" Height="50px" TextMode="MultiLine" Width="992px" Enabled="False" Visible="False" Font-Names="Sakal Marathi" Font-Size="Medium"></asp:TextBox></center>
            </div>
             
        </asp:Panel>
    </asp:Panel>
</asp:Content>

