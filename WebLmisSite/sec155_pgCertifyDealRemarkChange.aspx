<%@ Page Title="" Language="C#" MasterPageFile="~/circlemaster.master" AutoEventWireup="true"  CodeFile="sec155_pgCertifyDealRemarkChange.aspx.cs" Inherits="pgCertifyDealRemarkChange" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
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
    <asp:Panel ID="pnlDealRemarkChange" runat="server">
        <br />
        <center>
        <div class="row">
              <center><br /> <asp:GridView ID="gvdealremarkConfirm" runat="server" AutoGenerateColumns="False" CellPadding="1"
                    CssClass="grid" BorderStyle="None" BorderWidth="1px" CellSpacing="3" Width="98%" Visible="false"  OnSelectedIndexChanging="gvdealremarkConfirm_SelectedIndexChanging" OnRowDataBound ="RowDataBound" OnRowCommand="gvdealremarkConfirm_RowCommand">
                    <PagerStyle VerticalAlign="Top" />
                    <HeaderStyle VerticalAlign="Top" />
                    <Columns>
                         <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" Visible="false" ItemStyle-Width="5%" HeaderStyle-Width="5%">
                            <HeaderTemplate>
                               निवडा <asp:CheckBox ID="checkAll" runat="server" onclick="checkAll(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="CheckBox1" runat="server" onclick="Check_Click(this)" />
                            </ItemTemplate>
                             <HeaderStyle HorizontalAlign="Left" Width="5%" />
                             <ItemStyle HorizontalAlign="Left" Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="निवडा.">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkselect" runat="server" CommandName="Select" Enabled="true"
                                    CssClass="form_lbl" Text="निवडा."></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फेरफार क्रमांक" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"  >
                            <ItemTemplate>
                                <asp:Label ID="lblMutNo" runat="server" Enabled="true" Text='<%# Eval("new_mut_no") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फेरफार दिनांक" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"  >
                            <ItemTemplate>
                                <asp:Label ID="lblMutdate" runat="server" Enabled="true" Text='<%# Eval("mut_date") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="परिमाण होणारे फेरफार क्रमांक" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"   >
                            <ItemTemplate>
                                <asp:Label ID="lblAffectedMutNo" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left" >
                            <ItemTemplate>
                                <asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("survey_numbers") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="बदल करण्याचे कारण" ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left"  >
                            <ItemTemplate>
                                 <div style="text-align:left">
                                <asp:Label ID="lblchange_reason" runat="server" Enabled="true" Text='<%# Eval("change_reason") %>'
                                    CssClass="form_lbl"></asp:Label></div>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="फेरफार रजिस्टर" meta:resourcekey="TemplateFieldResource51">
                                            <ItemTemplate>
                                                <asp:Button ID="btnreport6" runat="server" Text="फेरफार रजिस्टर" CommandName="vf6"
                                                    CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" Font-Names="Sakal Marathi" OnClick="btnreport6_Click"/>
                                            </ItemTemplate>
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
         <br />
        <div id="divdetail" style="text-align:center; display:none;">
           <center>
                <table style="border-style: solid; border-width: thin; border-color: inherit; width: 95%;">
                <tr>
                    <td style="text-align: left; width: 20%; vertical-align:top;"><asp:Label ID="lblolddeal" runat="server" Text="फेरफार तपशिल ( जुना )"  Font-Names="Sakal Marathi"  Font-Size ="Medium" Font-Bold="True"></asp:Label></td>
                     <td style="width: 70%;vertical-align:top;"><asp:Label ID="lblOldDeal_Val" runat="server"  Font-Names="Sakal Marathi"  Font-Size ="Small" Width="100%"></asp:Label></td>
                     <td style="width: 10%"></td>
                </tr>
                <tr>
                    <td style="text-align: left; vertical-align:top; width: 20%;"><asp:Label ID="Label1" runat="server" Text="फेरफार तपशिल ( नवीन )"  Font-Names="Sakal Marathi"  Font-Size ="Medium" Font-Bold="True"></asp:Label></td>
                     <td style="width: 70%">
                         <asp:TextBox ID="txtDeal" runat="server" Enabled="False" TextMode="MultiLine" Width="100%" Height="167px"></asp:TextBox>
                    </td>
                     <td style="width: 10%;text-align: center;vertical-align:top;">
                         <asp:LinkButton ID="lnkDeal" runat="server" Font-Names="Sakal Marathi" OnClick="lnkDeal_Click" Text="संपादन" Visible ="false" ></asp:LinkButton>
                    </td>
                </tr>
                     <tr>
                        <td style="width: 20%;"><br/></td>
                        <td style="width: 70%"><br/></td>
                        <td style="width: 10%"><br/></td>
                    </tr>
                <tr>
                    <td style="text-align: left; width: 20%;vertical-align:top;"><asp:Label ID="Label3" runat="server" Text="मंडळ अधिकारी शेरा ( जुना )"   Font-Names="Sakal Marathi"  Font-Size ="Medium" Font-Bold="True"></asp:Label></td>
                     <td style="width: 70%"><asp:Label ID="lblOdlCoRemarkVal" runat="server"  Font-Names="Sakal Marathi"  Font-Size ="Small" Width="100%"></asp:Label></td>
                     <td style="width: 10%"></td>
                </tr>
                   
                <tr>
                    <td style="text-align: left; width: 20%;vertical-align:top;"><asp:Label ID="Label5" runat="server" Text="मंडळ अधिकारी शेरा ( नवीन  )"   Font-Names="Sakal Marathi"  Font-Size ="Medium" Font-Bold="True"></asp:Label></td>
                     <td style="width: 70%">
                         <asp:TextBox ID="txtCoRemardk" runat="server" Enabled="False" TextMode="MultiLine" Width="100%" Height="92px"></asp:TextBox>
                    </td>
                     <td style="width: 10%;text-align: center;vertical-align:top;">
                         <asp:LinkButton ID="lnkCoRemark" runat="server" Font-Names="Sakal Marathi" Text="संपादन" OnClick="lnkCoRemark_Click"></asp:LinkButton>
                    </td>
                </tr>
            </table>
            </center>
        </div><br />
        <div id="divsave"  style="text-align:center;display:none">
            <center>
            <table style="border-style: solid; border-width: thin; border-color: inherit; width: 95%;">
                <tr>
                    <td style="text-align: left; width: 20%; vertical-align:top;"><asp:Label ID="Label2" runat="server" Text="मंडळ अधिकारी शेरा"  Font-Names="Sakal Marathi"  Font-Size ="Medium" Font-Bold="True"></asp:Label></td>
                     <td style="width: 70%;vertical-align:top;"><asp:TextBox ID="txtRemark" runat="server" Enabled="False" TextMode="MultiLine" Width="100%" Height="92px"></asp:TextBox></td>
                     <td style="width: 10%"></td>
                </tr>
                </table></center>
            <asp:Button ID="btnSave" runat="server" Text="फेरफार प्रमाणित करा" OnClick="btnSave_Click" Visible="False" Enabled="false" Font-Names="Sakal Marathi" Font-Size ="Medium" /><br />
            <asp:Label ID="lblMutSaveMsg" runat="server" Text=""  Visible="False" Font-Names="Sakal Marathi" ForeColor="#ff0066" Font-Size ="Medium"></asp:Label>
        </div>
        </asp:Panel>
</asp:Content>

