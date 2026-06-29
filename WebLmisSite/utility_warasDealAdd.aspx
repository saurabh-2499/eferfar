<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="utility_warasDealAdd.aspx.cs" Inherits="utility_warasDealAdd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <script type="text/javascript">
         function confirm_save() {

             if (!confirm('वारस फेरफारांच्या व्यवहाराची अतिरीक्त माहिती साठवा करायची आहे का? साठवा करायची असल्यास OK क्लिक करा. साठवा करायची नसल्यास Cancel क्लिक करा.')) {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "notOk";
                 document.forms[0].appendChild(confirm_value);
                 alert('कृपया, वारस फेरफारांच्या व्यवहाराची अतिरीक्त माहिती साठवा करा.');
                 return false;
             }
             else {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "Ok";
                 document.forms[0].appendChild(confirm_value);
             }
             return CheckSign();
         }

        </script>
    <div class="clear_br">

    </div>

    <div class="row">
        <asp:Label ID="lblMutNoDisp" runat="server" Text="फेरफार क्रमांक :" CssClass="form_lbl"></asp:Label> &nbsp;&nbsp; <asp:DropDownList ID="ddlMutNo" runat="server" CssClass="form_drp" OnSelectedIndexChanged="ddlMutNo_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList> <br />
        <asp:Label ID="lblDealDisp" runat="server" Text="फेरफार व्यवहाराचा तपशील :" CssClass="form_lbl" Visible="false"></asp:Label>&nbsp&nbsp; <asp:Label ID="lblDeal" runat="server" Text=""  CssClass="form_lbl" Visible="false"></asp:Label> <br />
        <asp:Label ID="lblAddDealDisp" runat="server" Text="फेरफार व्यवहाराचा अतिरीक्त तपशील :" CssClass="form_lbl" Visible="false"></asp:Label>&nbsp;&nbsp; <asp:TextBox ID="txtAddDeal" runat="server" TextMode="MultiLine" CssClass="form_txt" Height="89px" Width="1064px" Visible="false" AutoPostBack="True"></asp:TextBox> <br />
        
       <%-- <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage=" फेरफार व्यवहाराचा अतिरीक्त तपशील योग्य भरा.फक्त अक्षर व अंक भरा . सांकेतिक चिन्हे भरू नका. " Display="Dynamic" ControlToValidate="txtAddDeal" ValidationExpression="([A-Za-z])+( [A-Za-z]+)" ForeColor="Red" ></asp:RegularExpressionValidator>--%>
        
    </div>
    <br />
    <div class="row">
        <center>
             <asp:Button ID="btnSave" runat="server" Text="साठवा" Enabled="false" OnClick="btnSave_Click" OnClientClick="return confirm_save(click);"></asp:Button>
        </center>
        <br />
    </div>

</asp:Content>

