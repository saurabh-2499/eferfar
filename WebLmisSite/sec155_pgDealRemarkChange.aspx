<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgDealRemarkChange.aspx.cs" Inherits="pgDealRemarkChange" MaintainScrollPositionOnPostback="true" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      &nbsp;<script type="text/javascript">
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
    </script><script type="text/javascript">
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
          function checkDate(sender, args) {
              if (sender._selectedDate > new Date()) {
                  alert("योग्य  दिनांक  भरा !");
                  document.getElementById("<%=txtOrderdate.ClientID%>").value = '';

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
    </script><asp:Panel ID="pnlDealRemarkChange" runat="server">
        <br />
        <div class="row">
            <center>
                <div >
                         <asp:Label ID="lblMutName" runat="server" Text="फेरफार प्रकार:" Font-Names="Sakal Marathi" Font-Size="Medium" BackColor="#CC66FF"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblMutNameVal" runat="server"  Font-Names="Sakal Marathi" Font-Size="Medium"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblMutNo" runat="server" Text="फेरफार क्रमांक:" Font-Names="Sakal Marathi" Font-Size="Medium" BackColor="#CC66FF"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblMutNoVal" runat="server"  Font-Names="Sakal Marathi" Font-Size="Medium"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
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

        <br />
        <center>
        <div class="row" style="border-style: solid; border-color: inherit; border-width: thin; width: 98%; text-align:center">
              <center><br /> <asp:GridView ID="gvdealremarkConfirm" runat="server" AutoGenerateColumns="False" CellPadding="1"
                    CssClass="grid" BorderStyle="None" BorderWidth="1px" CellSpacing="3" Width="98%" Visible="false" OnRowDataBound ="RowDataBound">
                    <PagerStyle VerticalAlign="Top" />
                    <HeaderStyle VerticalAlign="Top" />
                    <Columns>
                         <%--<asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" Visible="false" ItemStyle-Width="5%" HeaderStyle-Width="5%">
                            <HeaderTemplate>
                               निवडा <asp:CheckBox ID="checkAll" runat="server" onclick="checkAll(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="CheckBox1" runat="server" onclick="Check_Click(this)" />
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="फेरफार क्रमांक" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="5%" HeaderStyle-Width="5%">
                            <ItemTemplate>
                                <asp:Label ID="lblMutNo" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left"  ItemStyle-Width="10%" HeaderStyle-Width="10%">
                            <ItemTemplate>
                                <asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("survey_numbers") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फेरफाराचा तपशिल(जुना)" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left"  ItemStyle-Width="25%" HeaderStyle-Width="25%">
                            <ItemTemplate>
                                <div style="text-align:left">
                                <asp:Label ID="lblold_deal_text" runat="server" Enabled="true" Text='<%# Eval("old_deal_text") %>'
                                    CssClass="form_lbl"></asp:Label></div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फेरफाराचा तपशिल(नवीन)" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left"  ItemStyle-Width="25%" HeaderStyle-Width="25%">
                            <ItemTemplate>
                                <div style="text-align:left">
                                <asp:Label ID="lblnewdeal_text" runat="server" Enabled="true" Text='<%# Eval("new_deal_text") %>'
                                    CssClass="form_lbl"></asp:Label></div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="मंडळ अधिकारी शेरा(जुना)" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left"  ItemStyle-Width="12.5%" HeaderStyle-Width="12.5%">
                            <ItemTemplate>
                                <div style="text-align:left">
                                <asp:Label ID="lblold_remark_text" runat="server" Enabled="true" Text='<%# Eval("old_remark_text") %>'
                                    CssClass="form_lbl"></asp:Label></div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="मंडळ अधिकारी शेरा(नवीन)" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left"  ItemStyle-Width="12.5%" HeaderStyle-Width="12.5%">
                            <ItemTemplate>
                                <div style="text-align:left">
                                <asp:Label ID="lblnew_remark_text" runat="server" Enabled="true" Text='<%# Eval("new_remark_text") %>'
                                    CssClass="form_lbl"></asp:Label></div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="बदल करण्याचे कारण" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="10%" HeaderStyle-Width="10%">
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
            <asp:Repeater ID="rptPager" runat="server">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkPage" runat="server" CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' Font-Size="Large" OnClick="Page_Changed" Text='<%#Eval("Text") %>'></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:Repeater>   </center> 
            <br />
        </div>
              </center>
        <div style="text-align:center;">
            
            <asp:Button ID="btnSave" runat="server" Text="फेरफार साठवा" OnClick="btnSave_Click" Visible="False" Font-Names="Sakal Marathi" Font-Size ="Medium" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="btnVF6" runat="server" Enabled="False" Font-Names="Sakal Marathi" Font-Size="Medium" OnClick="btnVF6_Click" Text="फेरफार रजिस्टर" />
            <br />
            <asp:Label ID="lblMutSaveMsg" runat="server" Text=""  Visible="False" Font-Names="Sakal Marathi" ForeColor="#ff0066" Font-Size ="Medium"></asp:Label>
        </div>
        </asp:Panel>

       <cc1:calendarextender ID="CalendarExtender1" runat="server" TargetControlID="txtOrderdate"
                PopupButtonID="imgCal" Format="dd/MM/yyyy" OnClientDateSelectionChanged="checkDate">
            </cc1:calendarextender>
</asp:Content>

