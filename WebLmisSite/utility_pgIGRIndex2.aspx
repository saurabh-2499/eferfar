<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="utility_pgIGRIndex2.aspx.cs" Inherits="pgIGRIndex2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
      <script language="javascript"  type="text/javascript">
          function validatenumerics(key) {
              //getting key code of pressed key
              var keycode = (key.which) ? key.which : key.keyCode;
              //comparing pressed keycodes

              if (keycode > 31 && (keycode < 48 || keycode > 57)) {
                  alert(" माहिती अंकात भरा...!!!! ");
                  return false;
              }
              else return true;
          }

</script>
    <center>
        <asp:Panel ID="pnl1" runat="server" Width="50%" BorderWidth ="1" >
             <div class="clear_br"></div>
            <div>
                <center>
                    <asp:Label ID="lblSroName" runat="server" Text="सह दु.नि.का. निवडा" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:DropDownList ID="ddlsroname" runat="server" Font-Names="Sakal Marathi" OnSelectedIndexChanged="ddlsroname_SelectedIndexChanged" AutoPostBack="true" Width ="200px"></asp:DropDownList></center>
            </div>
            <div class="clear_br"></div>
            <div>
                <center>
                    <asp:Label ID="lblDocNo" runat="server" Text="दस्त क्रमांक" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="txtDocNo" runat="server" MaxLength="8" Font-Names="Sakal Marathi" Width ="200px" onkeypress="return validatenumerics(event)"></asp:TextBox></center>
            </div>
            <div class="clear_br"></div>
            <div>
                <center>
                    <asp:Label ID="lblDocYear" runat="server" Text=" दस्त वर्ष " Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="txtDocYear" runat="server" MaxLength="4" Font-Names="Sakal Marathi" Width ="200px" onkeypress="return validatenumerics(event)"></asp:TextBox></center>
            </div>
            <div class="clear_br"></div>
            <div>
                <center>
                    <asp:Button ID="btnShowIndex2" runat="server" Text="Index-II पहा" OnClick="btnShowIndex2_Click" Font-Names="Sakal Marathi" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" runat="server" Text="रद्द  करा" OnClick="btnClear_Click" Font-Names="Sakal Marathi" Width ="200px" /></center>
            </div>
             <div class="clear_br"></div>
        </asp:Panel>
        </center>
</asp:Content>

