  <%@ Page Language="C#" AutoEventWireup="true" Async="true" MasterPageFile="~/InnerMaster.master" MaintainScrollPositionOnPostback="true"  CodeFile="repo_rpthectorarea.aspx.cs" Inherits="rpthectorarea" Title="क्षेत्र निहाय सर्व्हे क्रमांकाची यादी" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server" >

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">

     <script type="text/javascript">
        
         function functionx(evt) {
             if (evt.charCode == 46 || (evt.charCode > 47 && evt.charCode < 58)) {
             }
             else {
                 alert("Only Numbers Allowed.");
                 return false;
             }
         }
         </script>

    <link href="CSS/StyleSheet.css" rel="stylesheet" type="text/css" charset="utf-8" />

<body>
   
        <div>
            <br />
            <asp:Panel ID="Panel8" runat="server" CssClass="all_pnl95">
           
                     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     <br />
                     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="Label27" runat="server" CssClass="form_lbl">गाव : </asp:Label>
                     &nbsp;<asp:DropDownList ID="ddlVillage" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlVillage_SelectedIndexChanged" Width="100px">
                     </asp:DropDownList>
                     &nbsp;&nbsp;&nbsp;
                     <asp:Label ID="Label26" runat="server" Text="क्षेत्र पासून ." Visible="False"></asp:Label>
                     <asp:TextBox ID="txttotal_area_h_from" runat="server" Visible="False" Width="38px" onkeypress="return functionx(event)"></asp:TextBox>
                     &nbsp;<asp:Label ID="Label28" runat="server" Text="हे.आर.चौ.मी. ते  " Visible="False"></asp:Label>
                     &nbsp;<asp:Label ID="Label29" runat="server" Text="क्षेत्र पर्यंत ." Visible="False"></asp:Label>
                     <asp:TextBox ID="txttotal_area_h_to" runat="server" Visible="False" Width="38px" onkeypress="return functionx(event)"></asp:TextBox>
&nbsp;<asp:Label ID="Label30" runat="server" Text="हे.आर.चौ.मी. " Visible="False"></asp:Label>
                     <br />
                     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     <asp:RequiredFieldValidator ID="rfvddlmut0" runat="server" ControlToValidate="ddlVillage" CssClass="form_lbl" ErrorMessage="गाव निवडा...!!!" InitialValue="--निवडा--" SetFocusOnError="true" ValidationGroup="Valid"></asp:RequiredFieldValidator>
                     <br />
                     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     <asp:Button ID="Button3" runat="server" OnClick="btnshowreport_Click" Text="अहवाल पहा" ValidationGroup="Valid" />
                     <br />
                     <br />
                     <asp:Label ID="Label25" runat="server" Text="Label" Visible="False"></asp:Label>
                <br />
                    
            </asp:Panel>
        </div>
    
</body>
</html></asp:Content>
