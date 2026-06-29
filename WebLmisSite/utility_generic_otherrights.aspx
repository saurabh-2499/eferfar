<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  MaintainScrollPositionOnPostback="true" CodeFile="utility_generic_otherrights.aspx.cs" Inherits="utility_generic_otherrights" ValidateRequest="false" %>
<%@ OutputCache Location="None" VaryByParam ="None" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/4.0.0/css/bootstrap.min.css.map" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/tab.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/jquery-1.12.0.min.js"></script>
    <script type="text/javascript" src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.6/js/bootstrap.min.js"></script>
    <script type="text/javascript" src="https://kit.fontawesome.com/47a94d57cd.js"></script>

    <script type="text/javascript">
        function SelectOne(chk) {
            //Get the reference of GridView.
            var GridView = chk.parentNode.parentNode.parentNode;

            //Reference the Header CheckBox.
            var headerCheckBox = GridView.rows[0].cells[0].getElementsByTagName("input")[0];;

            var checked = true;

            //Loop through all GridView Rows.
            for (var i = 1; i < GridView.rows.length; i++) {
                //Reference the CheckBox.
                var checkBox = GridView.rows[i].cells[0].getElementsByTagName("input")[0];
                if (!checkBox.checked) {
                    checked = false;
                    break;
                }
            }

            headerCheckBox.checked = checked;
        };
</script>
    <script type="text/javascript">
        function SelectAll(headerCheckBox) {
            //Get the reference of GridView.
            var GridView = headerCheckBox.parentNode.parentNode.parentNode;

            //Loop through all GridView Rows except first row.
            for (var i = 1; i < GridView.rows.length; i++) {
                //Reference the CheckBox.
                var checkBox = GridView.rows[i].cells[0].getElementsByTagName("input")[0];
                checkBox.checked = headerCheckBox.checked;
            }
        }
</script>
   <script type = "text/javascript">
       function CheckBox_Clicked(chk) {
           var grid = chk.parentNode.parentNode.parentNode;
           var chks = grid.getElementsByTagName("input");
           for (var i = 0; i < chks.length; i++) {
               if (chks[i].type == "checkbox" && chks[i] != chk) {
                   chks[i].disabled = chk.checked;
               }
           }
       }
        </script>
    <style type="text/css">
      
#tabs li
{
    min-width: 150px;
    margin-bottom: 10px;
    
}
.para
{
    color: black;
}
.tabs ul li {
    display: inline-block !important;
    margin-right: 10px;
    align-content:center;
    align-items:center;

}

#tabs li .nav-link.active  {
   background: #c1d29f;
    font-size: 14px;
    font-weight: 500;
    color: #000;
    border: 2px solid #092140;
    border-bottom-right-radius: 20px;
    border-top-left-radius: 20px;
    
}
#tabs li .nav-link, .tabs li .nav-link:hover {
    background-color: transparent;
    border: 1px solid #000;
    font-size: 14px;
}
.mt-4
{
    margin-top: 100px;
}

    </style>

    <asp:Panel ID="Panel2" runat="server" ScrollBars="horizontal" CssClass="bs_pnl">
        <div class="tabs">
            <center>
                <ul id="tabs" class="nav nav-tabs">

                    <li class="nav-item">
                        <asp:Button ID="btnAdOtherRights" CssClass="nav-link active" ForeColor="Black" runat="server" Text="इतर अधिकारातील माहिती भरा" OnClick="btnAdOtherRights_Click"></asp:Button>
                    </li>
                    <li class="nav-item">
                        <asp:Button ID="btnMarkOtherRights" CssClass="nav-link" ForeColor="Black" runat="server" Text="इतर अधिकारातील माहिती कंस करा" OnClick="btnMarkOtherRights_Click"></asp:Button>
                    </li>
                </ul>
            </center>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlmutno" runat="server" Visible="false">
        <div class="row">
            <table>
                <tr>
                    <td align="left" colspan="2">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                         <asp:Label ID="lblmutno" runat="server" Text="फेरफार निवडा" Visible="false" CssClass="form_lbl"></asp:Label></td>
                    <td>
                        <asp:DropDownList ID="ddlmutno" runat="server" TabIndex="4" Visible="false" CssClass="form_drptxt" AutoPostBack="true" OnSelectedIndexChanged="ddlmutno_SelectedIndexChanged" Width="161px">
                        </asp:DropDownList></td>
                    <td>
                        <asp:Label ID="lblotherright" runat="server" Visible="false" CssClass="form_lbl" Text="इतर अधिकार"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlotherright" Visible="false" runat="server" AutoPostBack="true" CssClass="form_drptxt" OnSelectedIndexChanged="ddlmotherright_SelectedIndexChanged" TabIndex="4" Width="161px">
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:Label ID="lblotherrightsub" runat="server" Visible="false" Text="इतर अधिकार प्रकार" CssClass="form_lbl"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlotherrightsub" runat="server" Visible="false" TabIndex="4" CssClass="form_drptxt" Width="196px">
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:Button ID="btnaddedsurvey" runat="server" Text="Show Already Added Survey" OnClick="btnaddedsurvey_Click" Visible="false" />
                    </td>
                </tr>
            </table>
            <br />
            <table>
                <tr>
                    <td align="left">
                        <asp:Label ID="lblotherrightsubdetails" runat="server" Visible="false" Text="इतर अधिकार प्रकार तपशील भरा" CssClass="form_lbl"></asp:Label>&nbsp;&nbsp;</td>
                    <td>
                        <asp:TextBox ID="txtotherrightsubdetails" Visible="false" runat="server" Height="30px" Width="500px"></asp:TextBox>
                    </td>
                </tr>
            </table>

        </div> 
    </asp:Panel>
      
    <%-- <asp:ImageButton ID="ImageButton1" runat="server" CssClass="search_img" ImageUrl="images/search.png" ></asp:ImageButton>--%>
  <br />
     <asp:Panel ID="pnlotherrigthtinfofill" runat="server" ScrollBars="horizontal" CssClass="bs_pnl">  
         <br />
         <div class="row">
             <div class="col-md-12">
                 <div class="table-responsive">
                     <asp:GridView ID="grdpin" runat="server" AllowPaging="True" PageSize="10" AutoGenerateColumns="False" Style="position: relative; top: 0px; left: 0px; width: 99%;"
                         BorderColor="#93a5b7" BorderWidth="2px"
                         CssClass="table-bordered dt-responsive dataTable no-footer"
                         EmptyDataText="No Data Found" ShowHeaderWhenEmpty="True" Font-Size="9pt" OnPageIndexChanging="grdpin_PageIndexChanging">
                         <HeaderStyle Height="30px" BackColor="#212529" Font-Bold="True" Font-Size="Medium" ForeColor="White" BorderStyle="Ridge" />
                         <RowStyle Height="20px" Font-Size="9pt" BackColor="#EEEEEE" ForeColor="Black" />
                         <SelectedRowStyle BackColor="#FFFF99" Font-Bold="True" ForeColor="Black" />
                         <AlternatingRowStyle BackColor="White" />                       
                         <Columns>

                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black">
                                 <%--<HeaderTemplate>
                                     <asp:CheckBox ID="checkAll" runat="server" onclick="SelectAll(this)" />
                                 </HeaderTemplate>  onclick="CheckBox_Clicked(this)"--%>
                                 <ItemTemplate>
                                     <asp:CheckBox ID="chkonerecord" runat="server" AutoPostBack="true"  OnCheckedChanged="chkonerecord_CheckedChanged" />
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" />
                             </asp:TemplateField>

                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin" runat="server" Enabled="true" Text='<%# Eval("pin") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin1" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin2" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin3" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin4" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin5" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin6" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin7" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin8" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>                             

                         </Columns>                         
                     </asp:GridView>
                 </div>
             </div>
         </div> 
         <br />
         <div class="row">
             <center>
                 <div class="column_25perwomargin">
                     <asp:Button ID="btnaddsurvey" Visible="false" runat="server" Text="सर्व्हे क्रमांक समाविष्ट करा" OnClick="btnaddsurvey_Click" />
                 </div>
             </center>
         </div>
         <br />
         <br />
         <div class="row">
             <div class="col-md-12">
                 <div class="table-responsive">
                     <asp:GridView ID="grdselected" runat="server" AllowPaging="True" PageSize="10" AutoGenerateColumns="False" Style="position: relative; top: 0px; left: 0px;"
                         BorderColor="#93a5b7" BorderWidth="2px" CssClass="table-bordered dt-responsive dataTable no-footer"
                         EmptyDataText="No Data Found" ShowHeaderWhenEmpty="True"
                         Width="100%" Font-Size="9pt" OnPageIndexChanging="grdselected_PageIndexChanging">
                         <HeaderStyle Height="30px" BackColor="#212529" Font-Bold="True" Font-Size="Medium" ForeColor="White" BorderStyle="Ridge" />
                         <RowStyle Height="20px" Font-Size="9pt" BackColor="#EEEEEE" ForeColor="Black" />
                         <SelectedRowStyle BackColor="#FFFF99" Font-Bold="True" ForeColor="Black" />
                         <AlternatingRowStyle BackColor="White" />
                         <Columns>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin" runat="server" Enabled="true" Text='<%# Eval("pin") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin1" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin2" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin3" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin4" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin5" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin6" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin7" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin8" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblpin8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <%-- <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Tenant Name" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lbltenant_name" runat="server" Enabled="true" Text='<%# Eval("tenant_name") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>--%>

                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार" HeaderStyle-Width="15%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblother_right" runat="server" Enabled="true" Text='<%# Eval("other_rights_name") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार प्रकार" HeaderStyle-Width="15%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblother_right_sub" runat="server" Enabled="true" Text='<%# Eval("other_rights_sub_name") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार तपशील" HeaderStyle-Width="25%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblother_right_details" runat="server" Enabled="true" Text='<%# Eval("other_right_details") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                         </Columns>
                         <%--<FooterStyle CssClass="gridfooter" />
                             <PagerStyle CssClass="gridpager" />
                             <SelectedRowStyle CssClass="gridselectdrow" />
                             <HeaderStyle CssClass="gridheader" />
                             <RowStyle CssClass="gridrow" />--%>
                     </asp:GridView>
                 </div>
             </div>

         </div> 
                                                                                                                                                                                 
     </asp:Panel>    

    <asp:LinkButton ID="lbtAppReceipt" runat="server" CommandName="Select"></asp:LinkButton>
                <ajaxtoolkit:modalpopupextender ID="ModalPopupExtenderaddedSurvey" TargetControlID="lbtAppReceipt" runat="server" PopupControlID="pnladdedsurevy"  BackgroundCssClass="ModalBackground"></ajaxtoolkit:modalpopupextender>
   
      <asp:Panel ID="pnlfinalsurveydetails" runat="server" Visible="false">
          <div class="row">
             
                 <div class="col-md-12">
                     <div class="table-responsive">
                         <asp:GridView ID="grdfinalsurveydetails" runat="server" AllowPaging="True" PageSize="10" AutoGenerateColumns="False" Style="position: relative; top: 0px; left: 0px;"
                             BorderColor="#93a5b7" BorderWidth="2px" ShowFooter="true"
                             CssClass="table-bordered dt-responsive dataTable no-footer"
                             EmptyDataText="No Data Found" ShowHeaderWhenEmpty="True"
                             Width="100%" Font-Size="9pt" AlternatingRowStyle="True" OnPageIndexChanging="grdselected_PageIndexChanging">
                             <HeaderStyle Height="30px" BackColor="#212529" Font-Bold="True" Font-Size="Medium" ForeColor="White" BorderStyle="Ridge" />
                             <RowStyle Height="20px" Font-Size="9pt" BackColor="#EEEEEE" ForeColor="Black" />
                             <SelectedRowStyle BackColor="#FFFF99" Font-Bold="True" ForeColor="Black" />
                             <AlternatingRowStyle BackColor="White" />                            
                             <Columns>
                                 <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lblpinfinal" runat="server" Enabled="true" Text='<%# Eval("pin") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>
                                 <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin1" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lblpin1final" runat="server" Enabled="true" Text='<%# Eval("pin1") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>
                                 <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin2" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lblpin2final" runat="server" Enabled="true" Text='<%# Eval("pin2") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>
                                 <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin3" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lblpin3final" runat="server" Enabled="true" Text='<%# Eval("pin3") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>
                                 <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin4" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lblpin4final" runat="server" Enabled="true" Text='<%# Eval("pin4") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>
                                 <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin5" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lblpin5final" runat="server" Enabled="true" Text='<%# Eval("pin5") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>
                                 <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin6" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lblpin6final" runat="server" Enabled="true" Text='<%# Eval("pin6") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>
                                 <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin7" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lblpin7final" runat="server" Enabled="true" Text='<%# Eval("pin7") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>
                                 <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin8" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lblpin8final" runat="server" Enabled="true" Text='<%# Eval("pin8") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>


                                   <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार" HeaderStyle-Width="15%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lblother_rightfinal" runat="server" Enabled="true" Text='<%# Eval("other_rights_name") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>
                                   <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार प्रकार" HeaderStyle-Width="15%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lblother_right_subfinal" runat="server" Enabled="true" Text='<%# Eval("other_rights_sub_name") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>
                                   <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार तपशील" HeaderStyle-Width="25%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lblother_right_detailsfinal" runat="server" Enabled="true" Text='<%# Eval("other_right_details") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>
                                  
                                   <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार तपशील" HeaderStyle-Width="25%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                     <ItemTemplate>
                                         <asp:Label ID="lbltype" runat="server" Enabled="true" Text='<%# Eval("type") %>' CssClass="form_lbl"></asp:Label>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                 </asp:TemplateField>
                             </Columns>                         
                         </asp:GridView>
                     </div>
                 </div>
              
         </div>
       </asp:Panel>
    <br />
    <br />
    <asp:Panel ID="pnladdedsurevy" runat="server" Visible="false">
      <div class="row">
          <center>
              <asp:Label ID="Label2" runat="server" Font-Bold="true" ForeColor="#000" Text="इतर अधिकारातील माहिती भरलेले सर्व्हे क्रमांक"></asp:Label>
              <br />
          <asp:GridView ID="grdalreadyaddedsurvey" runat="server" AllowPaging="True" PageSize="10" AutoGenerateColumns="False" Style="position: relative; top: 0px; left: 0px; width: 80%;"
                        BorderColor="#93a5b7" BorderWidth="2px"
                        CssClass="table-bordered dt-responsive dataTable no-footer"
                        EmptyDataText="No Data Found" ShowHeaderWhenEmpty="True" Font-Size="9pt" OnPageIndexChanging="grdalreadyaddedsurvey_PageIndexChanging" OnRowCommand="grdalreadyaddedsurvey_RowCommand" OnRowDeleting="grdalreadyaddedsurvey_RowDeleting">
                        <HeaderStyle Height="30px" BackColor="#212529" Font-Bold="True" Font-Size="Medium" ForeColor="White" BorderStyle="Ridge" />
                        <RowStyle Height="20px" Font-Size="9pt" BackColor="#EEEEEE" ForeColor="Black" />
                        <SelectedRowStyle BackColor="#FFFF99" Font-Bold="True" ForeColor="Black" />
                        <AlternatingRowStyle BackColor="White" />

                        <Columns>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpinadded" runat="server" Enabled="true" Text='<%# Eval("pin") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन1" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin1added" runat="server" Enabled="true" Text='<%# Eval("pin1") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन2" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin2added" runat="server" Enabled="true" Text='<%# Eval("pin2") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन3" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin3added" runat="server" Enabled="true" Text='<%# Eval("pin3") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन4" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin4added" runat="server" Enabled="true" Text='<%# Eval("pin4") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन5" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin5added" runat="server" Enabled="true" Text='<%# Eval("pin5") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन6" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin6added" runat="server" Enabled="true" Text='<%# Eval("pin6") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन7" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin7added" runat="server" Enabled="true" Text='<%# Eval("pin7") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन8" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin8added" runat="server" Enabled="true" Text='<%# Eval("pin8") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="फेरफार क्रमांक" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblmut_noadded" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin8" Visible="false" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblother_rights_codeadded" runat="server" Enabled="true" Visible="false" Text='<%# Eval("other_rights_code") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblother_rights_nameadded" runat="server" Enabled="true" Text='<%# Eval("other_rights_name") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="other right sub code" Visible="false" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblother_rights_sub_codeadded" runat="server" Enabled="true" Visible="false" Text='<%# Eval("other_rights_sub_code") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार उपप्रकार" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblother_rights_sub_nameadded" runat="server" Enabled="true" Text='<%# Eval("other_rights_sub_name") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकाराचा तपशील" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lbltenant_nameadded" runat="server" Enabled="true" Text='<%# Eval("other_rights_description") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" Visible="false" HeaderText="User No." HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblusrnoadded" runat="server" Enabled="true" Visible="false" Text='<%# Eval("usrno") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" Visible="false" HeaderText="Old Mut No" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblold_mut_noadded" runat="server" Enabled="true" Visible="false" Text='<%# Eval("old_mut_no") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="नष्ट करा" HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black">
                                <ItemTemplate>
                                    <span onclick="return confirm('Are yor sure you want to delete selected Record?')">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger" CommandName="Delete" Text="नष्ट करा" CausesValidation="false">
                                                                              
                                        </asp:LinkButton>
                                    </span>
                                </ItemTemplate>
                                <HeaderStyle Width="5%" CssClass="text-center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
               <br />
                <asp:Label ID="Label3" runat="server"  Font-Bold="true" ForeColor="#000" Text="इतर अधिकारातील माहिती कंस केलेले सर्व्हे क्रमांक"></asp:Label>
                <br />
              <asp:GridView ID="grdalreadymarkedsurvey" runat="server" AllowPaging="True" PageSize="10" AutoGenerateColumns="False" Style="position: relative; top: 0px; left: 0px; width: 80%;"
                  BorderColor="#93a5b7" BorderWidth="2px"
                  CssClass="table-bordered dt-responsive dataTable no-footer"
                  EmptyDataText="No Data Found" ShowHeaderWhenEmpty="True" Font-Size="9pt" OnPageIndexChanging="grdalreadymarkedsurvey_PageIndexChanging" OnRowCommand="grdalreadymarkedsurvey_RowCommand" OnRowDeleting="grdalreadymarkedsurvey_RowDeleting">
                  <HeaderStyle Height="30px" BackColor="#212529" Font-Bold="True" Font-Size="Medium" ForeColor="White" BorderStyle="Ridge" />
                  <RowStyle Height="20px" Font-Size="9pt" BackColor="#EEEEEE" ForeColor="Black" />
                  <SelectedRowStyle BackColor="#FFFF99" Font-Bold="True" ForeColor="Black" />
                  <AlternatingRowStyle BackColor="White" />

                  <Columns>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblpinmarked" runat="server" Enabled="true" Text='<%# Eval("pin") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन1" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblpin1marked" runat="server" Enabled="true" Text='<%# Eval("pin1") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन2" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblpin2marked" runat="server" Enabled="true" Text='<%# Eval("pin2") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन3" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblpin3marked" runat="server" Enabled="true" Text='<%# Eval("pin3") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन4" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblpin4marked" runat="server" Enabled="true" Text='<%# Eval("pin4") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन5" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblpin5marked" runat="server" Enabled="true" Text='<%# Eval("pin5") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन6" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblpin6marked" runat="server" Enabled="true" Text='<%# Eval("pin6") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन7" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblpin7marked" runat="server" Enabled="true" Text='<%# Eval("pin7") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन8" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblpin8marked" runat="server" Enabled="true" Text='<%# Eval("pin8") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="फेरफार क्रमांक" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblmut_nomarked" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin8" Visible="false" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblother_rights_codemarked" runat="server" Enabled="true" Visible="false" Text='<%# Eval("other_rights_code") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblother_rights_namemarked" runat="server" Enabled="true" Text='<%# Eval("other_rights_name") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="other right sub code" Visible="false" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblother_rights_sub_codemarked" runat="server" Enabled="true" Visible="false" Text='<%# Eval("other_rights_sub_code") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार उपप्रकार" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblother_rights_sub_namemarked" runat="server" Enabled="true" Text='<%# Eval("other_rights_sub_name") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकाराचा तपशील" HeaderStyle-Width="20%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lbltenant_namemarked" runat="server" Enabled="true" Text='<%# Eval("other_rights_description") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" Visible="false" HeaderText="User No." HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblusrnomarked" runat="server" Enabled="true" Visible="false" Text='<%# Eval("usrno") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>
                      <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" Visible="false" HeaderText="Old Mut No" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                          <ItemTemplate>
                              <asp:Label ID="lblold_mut_nomarked" runat="server" Enabled="true" Visible="false" Text='<%# Eval("old_mut_no") %>' CssClass="form_lbl"></asp:Label>
                          </ItemTemplate>
                          <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                      </asp:TemplateField>

                      <asp:TemplateField HeaderText="नष्ट करा" HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black">
                          <ItemTemplate>
                              <span onclick="return confirm('Are yor sure you want to delete selected Record?')">
                                  <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger" CommandName="Delete" Text="नष्ट करा" CausesValidation="false">
                                                                              
                                  </asp:LinkButton>
                              </span>
                          </ItemTemplate>
                          <HeaderStyle Width="5%" CssClass="text-center" />
                          <ItemStyle HorizontalAlign="Center" />
                      </asp:TemplateField>

                  </Columns>
              </asp:GridView>
              </center>
          
      </div>  
           <div style="text-align: right;padding: 20px;margin-right:40px;">
           <center>
            <asp:Button ID="btnclose"  runat="server" Text="Close" OnClick="btnclose_Click" />  
               </center>
               &nbsp;</div>
      </asp:Panel>
   
    <asp:Panel ID="pnlotherrigthtinfomark" runat="server" ScrollBars="horizontal" CssClass="bs_pnl">
        <div class="row">
            <div class="col-md-12">
                <div>
                    
                </div>
                <div class="table-responsive">
                    <asp:GridView ID="grdsurveymark" runat="server" AutoPostBack="true"  AllowPaging="True"  PageSize="10" AutoGenerateColumns="False" Style="position: relative; top: 0px; left: 0px; width: 99%;"
                        BorderColor="#93a5b7" BorderWidth="2px"
                        CssClass="table-bordered dt-responsive dataTable no-footer"
                        EmptyDataText="No Data Found" ShowHeaderWhenEmpty="True" Font-Size="9pt" OnPageIndexChanging="grdsurveymark_PageIndexChanging">
                        <HeaderStyle Height="30px" BackColor="#212529" Font-Bold="True" Font-Size="Medium" ForeColor="White" BorderStyle="Ridge" />
                        <RowStyle Height="20px" Font-Size="9pt" BackColor="#EEEEEE" ForeColor="Black" />
                        <SelectedRowStyle BackColor="#FFFF99" Font-Bold="True" ForeColor="Black" />
                        <AlternatingRowStyle BackColor="White" />

                        <Columns>

                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="सर्व्हे निवडा">
                                
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkonerecordmark" runat="server"  onclick="CheckBox_Clicked(this)" AutoPostBack="true" OnCheckedChanged="chkonerecordmark_CheckedChanged" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpinmark" runat="server" Enabled="true" Text='<%# Eval("pin") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन1" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin1mark" runat="server" Enabled="true" Text='<%# Eval("pin1") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन2" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin2mark" runat="server" Enabled="true" Text='<%# Eval("pin2") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन3" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin3mark" runat="server" Enabled="true" Text='<%# Eval("pin3") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन4" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin4mark" runat="server" Enabled="true" Text='<%# Eval("pin4") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन5" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin5mark" runat="server" Enabled="true" Text='<%# Eval("pin5") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन6" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin6mark" runat="server" Enabled="true" Text='<%# Eval("pin6") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन7" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin7mark" runat="server" Enabled="true" Text='<%# Eval("pin7") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन8" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin8mark" runat="server" Enabled="true" Text='<%# Eval("pin8") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
        <br />
        <br />
        <div class="row">
            <div class="col-md-12">
                <div class="table-responsive">
                    <asp:GridView ID="grdform7oright" runat="server" AutoPostBack="True"  AllowPaging="True" PageSize="10" AutoGenerateColumns="False" Style="position: relative; top: 0px; left: 0px; width: 99%;"
                        BorderColor="#93a5b7" BorderWidth="2px"
                        CssClass="table-bordered dt-responsive dataTable no-footer"
                        EmptyDataText="No Data Found" ShowHeaderWhenEmpty="True" Font-Size="9pt" OnPageIndexChanging="grdform7oright_PageIndexChanging">
                        <HeaderStyle Height="30px" BackColor="#212529" Font-Bold="True" Font-Size="Medium" ForeColor="White" BorderStyle="Ridge" />
                        <RowStyle Height="20px" Font-Size="9pt" BackColor="#EEEEEE" ForeColor="Black" />
                        <SelectedRowStyle BackColor="#FFFF99" Font-Bold="True" ForeColor="Black" />
                        <AlternatingRowStyle BackColor="White" />

                        <Columns>

                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="सर्व्हे निवडा">

                                <ItemTemplate>
                                    <asp:CheckBox ID="chkonerecordfinal" runat="server" AutoPostBack="true" OnCheckedChanged="chkonerecordfinal_CheckedChanged" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpinmarknew" runat="server" Enabled="true" Text='<%# Eval("pin") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन1" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin1marknew" runat="server" Enabled="true" Text='<%# Eval("pin1") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन2" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin2marknew" runat="server" Enabled="true" Text='<%# Eval("pin2") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन3" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin3marknew" runat="server" Enabled="true" Text='<%# Eval("pin3") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन4" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin4marknew" runat="server" Enabled="true" Text='<%# Eval("pin4") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन5" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin5marknew" runat="server" Enabled="true" Text='<%# Eval("pin5") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन6" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin6marknew" runat="server" Enabled="true" Text='<%# Eval("pin6") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन7" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin7marknew" runat="server" Enabled="true" Text='<%# Eval("pin7") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन8" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin8marknew" runat="server" Enabled="true" Text='<%# Eval("pin8") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="फेरफार क्रमांक" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblmut_no" runat="server" Enabled="true" Text='<%# Eval("mut_no_orights") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin8" Visible="false" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblother_rights_code" runat="server" Enabled="true" Visible="false" Text='<%# Eval("other_rights_code") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblother_rights_name" runat="server" Enabled="true" Text='<%# Eval("other_rights_name") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="other right sub code" Visible="false" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblother_rights_sub_code" runat="server" Enabled="true" Visible="false" Text='<%# Eval("other_rights_sub_code") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार उपप्रकार" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblother_rights_sub_name" runat="server" Enabled="true" Text='<%# Eval("other_rights_sub_name") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकाराचा तपशील" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lbltenant_name" runat="server" Enabled="true" Text='<%# Eval("other_right_details") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" Visible="false" HeaderText="User No." HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblusrno" runat="server" Enabled="true" Visible="false" Text='<%# Eval("usrno") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" Visible="false" HeaderText="Old Mut No" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblold_mut_no" runat="server" Enabled="true" Visible="false" Text='<%# Eval("old_mut_no") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
        <br />
        <br />
        <div class="row">
            <div class="col-md-12">
                <div class="table-responsive">
                    <asp:GridView ID="grdmarkfinal" runat="server" AllowPaging="True" PageSize="10" AutoGenerateColumns="False" Style="position: relative; top: 0px; left: 0px; width: 99%;"
                        BorderColor="#93a5b7" BorderWidth="2px"
                        CssClass="table-bordered dt-responsive dataTable no-footer"
                        EmptyDataText="No Data Found" ShowHeaderWhenEmpty="True" Font-Size="9pt" OnPageIndexChanging="grdmarkfinal_PageIndexChanging" OnRowCommand="grdmarkfinal_RowCommand" OnRowDeleting="grdmarkfinal_RowDeleting">
                        <HeaderStyle Height="30px" BackColor="#212529" Font-Bold="True" Font-Size="Medium" ForeColor="White" BorderStyle="Ridge" />
                        <RowStyle Height="20px" Font-Size="9pt" BackColor="#EEEEEE" ForeColor="Black" />
                        <SelectedRowStyle BackColor="#FFFF99" Font-Bold="True" ForeColor="Black" />
                        <AlternatingRowStyle BackColor="White" />

                        <Columns>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpinmarkfinal" runat="server" Enabled="true" Text='<%# Eval("pin") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन1" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin1markfinal" runat="server" Enabled="true" Text='<%# Eval("pin1") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन2" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin2markfinal" runat="server" Enabled="true" Text='<%# Eval("pin2") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन3" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin3markfinal" runat="server" Enabled="true" Text='<%# Eval("pin3") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन4" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin4markfinal" runat="server" Enabled="true" Text='<%# Eval("pin4") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन5" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin5markfinal" runat="server" Enabled="true" Text='<%# Eval("pin5") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन6" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin6markfinal" runat="server" Enabled="true" Text='<%# Eval("pin6") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन7" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin7markfinal" runat="server" Enabled="true" Text='<%# Eval("pin7") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="पिन8" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin8markfinal" runat="server" Enabled="true" Text='<%# Eval("pin8") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="फेरफार क्रमांक" HeaderStyle-Width="5%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblmut_nofinal" runat="server" Enabled="true" Text='<%# Eval("mut_no_orights") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="Pin8" Visible="false" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblother_rights_codefinal" runat="server" Enabled="true" Visible="false" Text='<%# Eval("other_rights_code") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblother_rights_namefinal" runat="server" Enabled="true" Text='<%# Eval("other_rights_name") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="other right sub code" Visible="false" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblother_rights_sub_codefinal" runat="server" Enabled="true" Visible="false" Text='<%# Eval("other_rights_sub_code") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकार उपप्रकार" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblother_rights_sub_namefinal" runat="server" Enabled="true" Text='<%# Eval("other_rights_sub_name") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="इतर अधिकाराचा तपशील" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lbltenant_namefinal" runat="server" Enabled="true" Text='<%# Eval("other_right_details") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" Visible="false" HeaderText="User No." HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblusrnofinal" runat="server" Enabled="true" Visible="false" Text='<%# Eval("usrno") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" Visible="false" HeaderText="Old Mut No" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:Label ID="lblold_mut_nofinal" runat="server" Enabled="true" Visible="false" Text='<%# Eval("old_mut_no") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="नष्ट करा" HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black">
                                <ItemTemplate>
                                    <span onclick="return confirm('Are yor sure you want to delete selected Record?')">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger" CommandName="Delete" Text="नष्ट करा" CausesValidation="false">
                                                                              
                                        </asp:LinkButton>
                                    </span>
                                </ItemTemplate>
                                <HeaderStyle Width="5%" CssClass="text-center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>         
    </asp:Panel>

     <asp:Panel ID="pnlsave" runat="server" ScrollBars="horizontal" CssClass="bs_pnl">
          <br />  
           <div class="row">
             <center>
                 <div class="column_25perwomargin">
                     <asp:Button ID="btnsave" runat="server" Visible="false" Enabled="false" Text="निवडलेले सर्व सर्व्हे /गट क्रमांक पहा" OnClick="btnsave_Click" />
               
                 </div>
             </center>
               <br />
               <br />
                <div class="row">
                    <asp:Label ID="lblfinaldata" Visible="false" runat="server" Text=""></asp:Label>
                    </div>
               <div class="row">
                   <asp:CheckBox ID="chkagree" AutoPostBack="true" Visible="false" Font-Bold="true" Font-Size="Large" runat="server" Text="तपशील तयार करा" OnCheckedChanged="chkagree_CheckedChanged" />
                    </div>
               <br />
         </div> 
       
     </asp:Panel>
       
    <asp:Panel ID="pnldeal" Visible="false" runat="server" ScrollBars="horizontal" CssClass="bs_pnl">
        <div class="row">
            <%--  <div class="column_25perwomargin">--%>
            <asp:TextBox ID="txtdeal" runat="server" Height="150px" TextMode="MultiLine" Enabled="false" Width="1600px" Visible="False" Font-Names="Sakal Marathi" Font-Size="Small"></asp:TextBox><br />
            <br />
            <asp:TextBox ID="txtdealnew" runat="server" Height="200px" TextMode="MultiLine" Width="1600px" Visible="False" Font-Names="Sakal Marathi" Font-Size="Small"></asp:TextBox>
        </div>
        <%-- </div>  --%>
        <br />
        <div class="row">
            <center>
                <div class="column_25perwomargin">
                    <asp:Button ID="btnsavefinal" runat="server" Visible="false" Enabled="false" Text="साठवा" OnClick="btnsavefinal_Click" />

                </div>
            </center>
        </div>
        <br />
        <br />
    </asp:Panel>
  
</asp:Content>

