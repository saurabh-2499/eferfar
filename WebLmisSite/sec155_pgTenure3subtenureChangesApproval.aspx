<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgTenure3subtenureChangesApproval.aspx.cs" Inherits="pgTenureChangesApproval" Title="Untitled Page" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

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


<div class="clear_br"></div>
    <div style="background-color:aqua";  >

  <h3 >टीप : सदर  फेरफाराचा  फेरफार रजिस्टर  पाहण्यासाठी , सामान्य फेरफारातील "अपूर्ण फेरफाराची माहिती भरा" या पर्यायातून फेरफार क्रमांक निवडून "फेरफाराचा संपूर्ण तपशील पहा" या बटणावर क्लिक करावे . फेरफाराची माहिती तपासून बघावी . फेरफरची अतिरिक्त माहिती भरायची असल्यास ती भरून माहिती साठवा करावे . "फेरफार रजिस्टर" या बटणावर क्लिक करून फेरफार रजिस्टर पहावे . </h3>
 
</div>
   
    <div class="row">
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lblMutno" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="Label2" runat="server" CssClass="form_lbl" Text="फेरफार  क्रमांक"></asp:Label> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                       
                            <asp:Label ID="lblMutNoDisp" runat="server" Text=""></asp:Label>
                            <br />
                            
                        </div>

    <div class="column" align="left">
                            <asp:Label ID="Label104" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblOrderNo" runat="server" CssClass="form_lbl" Text="आदेश क्रमांक"></asp:Label>
                        </div>
                        <div class="inner_column1">
                            <asp:TextBox ID="txtOrderNo" runat="server" CssClass="form_txt_160" TabIndex="4" ValidationGroup="Check" MaxLength="200" OnTextChanged="txtOrderNo_TextChanged"></asp:TextBox>
                            <br />
                            <asp:RequiredFieldValidator ID="reqOrderNo" runat="server" ControlToValidate="txtOrderNo"
                                Display="None" ErrorMessage="कृपया आदेश क्रमांक भरा . " SetFocusOnError="True"
                                ValidationGroup="Check">*</asp:RequiredFieldValidator>
                        </div>


    <div class="row">
                            <div class="column" align="left">
                                <asp:Label ID="Label105" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblDate" runat="server" CssClass="form_lbl" Text="आदेश दिनांक"></asp:Label>
                            </div>
                            <div class="inner_column1">
                                <asp:TextBox ID="txtOrderdate" runat="server" CssClass="form_txt_160" TabIndex="5" ValidationGroup="Check" AutoPostBack="True"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="reqOrderdate" runat="server" ControlToValidate="txtOrderdate"
                                    Display="None" ErrorMessage="कृपया दिनांक निवडा. " SetFocusOnError="True" ValidationGroup="Check">*</asp:RequiredFieldValidator>
                                <img id="imgCal" src="Image/calender.jpg" />
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtOrderNo"
                                Display="None" ErrorMessage="कृपया आदेश क्रमांक भरा . " SetFocusOnError="True"
                                ValidationGroup="Check">*</asp:RequiredFieldValidator>
                        </div>
  <%-- <div class="row">
                <div class="col-md-4">
                </div>
                <div class="col-md-1" style="left: 0px; top: 0px">
                    <asp:Label ID="Label1" runat="server" Font-Names="Sakal Marathi" Text="गाव निवडा :"
                        Width="117px" Font-Bold="True"></asp:Label></div>
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlvillage" runat="server" AutoPostBack="True" Font-Names="Sakal Marathi"
                        Style="background-color: transparent; color: Black;"  OnSelectedIndexChanged="ddlvillage_SelectedIndexChanged"
                        CssClass="dropdown">
                    </asp:DropDownList></div>
                <div class="col-md-4">
                    <asp:Label ID="lblVilage_name" runat="server" Font-Names="Sakal Marathi" Width="117px"
                        Font-Bold="True" BackColor="Transparent" ForeColor="Indigo"></asp:Label></div>
            </div>--%>
            <br />

      <br />
            
             <div class="col-md-5">
                     </div>
                     <div >
                    <center>
                    <asp:GridView id="dgvTenureCorrectionApproval" tabIndex="2" runat="server"  BackColor="#DAE5F4" OnRowCommand="dgvTenureCorrectionApproval_RowCommand" OnPageIndexChanging="dgvTenureCorrectionApproval_PageIndexChanging" PageSize="20" AllowPaging="True" OnRowDataBound="RowDataBound" AutoGenerateColumns="False">
                        <PagerSettings FirstPageText="First" LastPageText="Last"  />
                        <Columns>
                            <asp:TemplateField HeaderText="निवडा" >
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="chkSelect" Visible="true" OnCheckedChanged="chkSelect_CheckedChanged"  />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                                <HeaderTemplate>
                                    <asp:CheckBox ID="checkAll" runat="server" OnCheckedChanged="checkAll_CheckedChanged"
                                        onclick="checkAll(this);" Text=" निवडा " Visible="true" />
                                </HeaderTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्वे क्रमांक ">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_no" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="जुना भूधारणा प्रकार ">
                                <ItemTemplate>
                                    <asp:Label ID="lblOldTenureName" runat="server" Text='<%# Bind("old_tenure_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                              <asp:TemplateField HeaderText="नविन भूधारणा प्रकार">
                                <ItemTemplate>
                                    <asp:Label ID="lblNewTenureName" runat="server" Text='<%# Bind("new_tenure_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="नविन उपभूधारणा प्रकार">
                                <ItemTemplate>
                                    <asp:Label ID="lblNewSubTenureName" runat="server" Text='<%# Bind("new_tenure_sub_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="नविन उप-उपभूधारणा प्रकार">
                                <ItemTemplate>
                                    <asp:Label ID="lblNewSubSubTenureName" runat="server" Text='<%# Bind("new_tenure_sub1_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            
                            
                        </Columns>
                    </asp:GridView>
                    </center>
                    </div>
                      <br />
                       <div class="row">
                <div class="col-md-4">
                </div>
                <div class="col-md-4">
                    <center>
                        <asp:Button ID="btnSave" runat="server" Text="माहिती साठवा" CssClass="form_lbl"
                            Font-Names="Sakal Marathi"  Enabled="false" Font-Bold="True" OnClick="btnSave_Click" /> &nbsp;&nbsp;
                            <asp:Button ID="btnBack" runat="server" Text="मागे जा" CssClass="form_lbl"
                            Font-Names="Sakal Marathi" Font-Bold="True" OnClick="btnBack_Click" /></center>
                </div>
                <div class="col-md-4">
                </div>
            </div>

    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" PopupButtonID="imgCal"
                        TargetControlID="txtOrderdate">
                    </cc1:CalendarExtender>
</asp:Content>

