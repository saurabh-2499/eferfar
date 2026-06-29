<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="repo_other_rights_details_new.aspx.cs" Inherits="repo_other_rights_details_new" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">   

    <style type="text/css" charset="utf-8">
         
        
  .blinking{
    animation:blinkingText 0.8s infinite;
}
@keyframes blinkingText{
    0%{     color: #000;   background-color:yellow; }
    20%{    color: transparent; }
    40%{    color: white;background-color:blue; }
    60%{    color:transparent;  }
    80%{   color: yellow;    background-color:red;}
}


.form_lbl {
    font-weight: bold;
    margin-right: 5px;
}

.form_txt {
    padding: 3px;
    text-align: center;
    width: 60px;
    margin-right: 5px;
}

.form_btn {
    padding: 3px 8px;
}


</style>

    
      <script type="text/javascript">

          function PopUpWindow() {

              var lbltext = document.getElementById("<%=Label3.ClientID%>").innerHTML;
              OpenWindow = window.open("", null, "height=650, width=1100,toolbar=no,scrollbars=yes,menubar=no");
              OpenWindow.document.write(lbltext);
              if (OpenWindow.print()) {
                  OpenWindow.close();
              }


          }





    </script>

    <asp:Panel ID="pnl2" runat="server" Height="80%" Style="z-index: 100; left: 9px; top: 43px"
        Width="100%" BorderStyle="Solid" ScrollBars="Both" Visible="False">
        <table style="z-index: 100; left: 0px; width: 100%; top: 0px; height: 49px">
            <tr>
                <td style="width: 10%; height: 83px; vertical-align: top; text-align: left;">&nbsp</td>
                <td style="width: 90%; height: 83px;">
                       <div class="column_margin5p ">
                        <asp:Label ID="Label24" runat="server" CssClass="form_lbl">गाव : </asp:Label>
                    </div><asp:DropDownList ID="ddlVillage" runat="server" Width="100px" AutoPostBack="True" OnSelectedIndexChanged="ddlVillage_SelectedIndexChanged"  >
                        </asp:DropDownList><br /><br />   <asp:RequiredFieldValidator ID="rfvddlmut" runat="server" ControlToValidate="ddlVillage" InitialValue="--निवडा--" SetFocusOnError="true"
                                                    CssClass="form_lbl" ErrorMessage="गाव निवडा...!!!" ValidationGroup="Valid" ></asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 10%; height: 83px; vertical-align: top; text-align: left;">&nbsp;</td>
                <td style="width: 90%; height: 83px;">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="width: 10%; height: 83px; vertical-align: top; text-align: left;">&nbsp;
                     <asp:Label ID="Label1" runat="server" BackColor="White" Text="गावातील सर्व सर्वेंची इतर अधिकाराची माहिती"></asp:Label>
                    <asp:Image ID="Image1" runat="server" Height="34px" ImageUrl="~/Image/print.JPG" onclick="PopUpWindow()" Visible="False" Width="46px" />
                    &nbsp;<br />
                    &nbsp;&nbsp;&nbsp;<asp:ImageButton ID="btnAllExportToExcel" runat="server" Height="52px" ImageUrl="~/Image/excel.png" OnClick="btnAllExportToExcel_Click" Width="50px" />
                </td>
                <td style="width: 90%; height: 83px;">
                    <asp:Label ID="Label2" runat="server" BackColor="White" Text="गावातील सर्व सर्वेंची इतर अधिकाराची माहिती दिसेल याची नोंद घ्यावी" ></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 10%; height: 83px; vertical-align: top; text-align: left;">&nbsp;
                     <asp:Label ID="lblPagewiseExcelDownload" runat="server" BackColor="White" Text="गावातील पेजनीहाय सर्वेंची इतर अधिकाराची माहिती"></asp:Label>
                    <asp:Image ID="btnPrint" runat="server" Height="34px" ImageUrl="~/Image/print.JPG" onclick="PopUpWindow()" Visible="False" Width="46px" />
                    &nbsp;<br /> &nbsp;&nbsp;&nbsp;<asp:ImageButton ID="btnExportToExcel" runat="server" Height="52px" ImageUrl="~/Image/excel.png" OnClick="btnExportToExcel_Click" Width="50px" />
                </td>
                <td style="width: 90%; height: 83px;">
                    <asp:Label ID="Label3" runat="server" BackColor="White" Text="Label"></asp:Label>
                </td>
            </tr>
                                <asp:Label ID="lblallsurveyBind" runat="server" BackColor="White" Text="Label" Visible="false"></asp:Label>

        </table>
        <br />
        <br />

           <div>
             <asp:Label ID="LabelPageSize" runat="server" CssClass="form_lbl">Rows per page: </asp:Label>
             <asp:TextBox ID="txtPageSize" runat="server" Width="60px" CssClass="form_txt"></asp:TextBox>
             <asp:RequiredFieldValidator ID="rfvPageSize" runat="server" ControlToValidate="txtPageSize"
            ErrorMessage="Please enter number of rows!" SetFocusOnError="true" CssClass="form_lbl"
            ValidationGroup="Valid"></asp:RequiredFieldValidator>
             <asp:Button ID="btnSetPageSize" runat="server" Text="Show Rows" CssClass="form_btn" OnClick="btnSetPageSize_Click" ValidationGroup="Valid" />
          </div>



            <div class="row">
        <asp:GridView ID="gvOtherrightsSurvey" runat="server" AutoGenerateColumns="False" TabIndex="2" CssClass="grid_dark" PageSize="500"   
            PagerSettings-Position="Top"  BackColor="#DAE5F4" AllowPaging="true" AllowCustomPaging="true" Visible="false" OnPageIndexChanging="gvOtherrightsSurvey_PageIndexChanging" >
            <PagerSettings FirstPageText="First" LastPageText="Last" />
            <Columns>

                <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                    <ItemTemplate>
                        <asp:Label ID="lblSurveyno" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="फेरफार क्रमांक">
                    <ItemTemplate>
                        <asp:Label ID="lblMutno" runat="server" Text='<%# Bind("mut_no") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="इतर अधिकार प्रकार">
                    <ItemTemplate>
                        <asp:Label ID="lblOthrrightstype" runat="server" Text='<%# Bind("other_rights_name") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="इतर अधिकार उपप्रकार">
                    <ItemTemplate>
                        <asp:Label ID="lblOthrrightssubtype" runat="server" Text='<%# Bind("other_rights_sub_name") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="तपशील">
                    <ItemTemplate>
                        <asp:Label ID="lblRemark" runat="server" Text='<%# Bind("tenant_name") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>

            </Columns>
            <FooterStyle CssClass="gridfooter" />
            <PagerStyle CssClass="gridpager" />
            <SelectedRowStyle CssClass="gridselectdrow" />
            <HeaderStyle CssClass="gridheader" />
            <RowStyle CssClass="gridrow" />
            <AlternatingRowStyle BackColor="#B8D1F3" />
        </asp:GridView>
        </div>

    </asp:Panel>

    <asp:HiddenField ID="hfKhata_no" runat="server" />

    <asp:HiddenField ID="hfFname" runat="server" />
    <asp:HiddenField ID="hfMname" runat="server" />
    <asp:HiddenField ID="hfLname" runat="server" />

    <asp:HiddenField ID="hf3" runat="server" />

</asp:Content>

