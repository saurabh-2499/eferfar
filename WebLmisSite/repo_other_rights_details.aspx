<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="repo_other_rights_details.aspx.cs" Inherits="repo_other_rights_details" Title="इतर अधिकाराचा तपशील " %>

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
                    <asp:Image ID="btnPrint" runat="server" Height="34px" ImageUrl="~/Image/print.JPG" onclick="PopUpWindow()" Visible="False" Width="46px" />
                    &nbsp;<br /> &nbsp;&nbsp;&nbsp;<asp:ImageButton ID="btnExportToExcel" runat="server" Height="52px" ImageUrl="~/Image/excel.png" OnClick="btnExportToExcel_Click" Width="50px" />
                </td>
                <td style="width: 90%; height: 83px;">
                    <asp:Label ID="Label3" runat="server" BackColor="White" Text="Label"></asp:Label>
                </td>
            </tr>
        </table>

    </asp:Panel>

    <asp:HiddenField ID="hfKhata_no" runat="server" />

    <asp:HiddenField ID="hfFname" runat="server" />
    <asp:HiddenField ID="hfMname" runat="server" />
    <asp:HiddenField ID="hfLname" runat="server" />

    <asp:HiddenField ID="hf3" runat="server" />

</asp:Content>

