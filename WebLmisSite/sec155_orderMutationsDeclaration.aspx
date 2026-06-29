<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_orderMutationsDeclaration.aspx.cs" Inherits="sec155_orderMutationsDeclaration" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        function confirm_Save() {

            if (!confirm('सदर फेरफारातील सर्व सर्व्हे क्रमांक साठवल्याची घोषणा करायची आहे का ? असल्यास OK क्लिक करा. नसल्यास Cancel क्लिक  करा.')) {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "notOk";
                document.forms[0].appendChild(confirm_value);
                alert('कृपया, सदर फेरफारातील सर्व सर्व्हे क्रमांक साठवा करुन घोषणा करा.');
                return false;
            }
            else {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "Ok";
                document.forms[0].appendChild(confirm_value);

            }

        }
</script>
    <div class="clear_br"> </div>

    <div class="row">
<asp:Label runat="server" Text="टीप.: सदर फेरफारातील सर्व सर्व्हे क्रमांक साठवल्याची खात्री करुनच घोषणा करावी . घोषणा केल्यानंतर फेरफारत नविन सर्व्हे क्रमांक समावेश करता येणार नाही याची नोंद घ्यावी. फेरफारातील सर्व सर्व्हे क्रमांक साठवल्याची घोषणा करण्यासापुर्वी सदर फेरफार क्रमांकासाठी फेरफारा संबंधी दस्तऐवज अपलोड करणे आवश्यक आहे याची नोंद घ्यावी. त्यासाठी आपाण नोटीस, हरकत व संवाद या मेनू पर्यायातील फेरफारा संबंधी दस्तऐवज अपलोड करणे या पर्यायाचा उपयोग करावा. " ForeColor="Blue" CssClass="form_lbl_B_med"></asp:Label>
    </div>
    <div class="clear_br"></div>
    <div class="row">
        <asp:Panel runat="server">
        <asp:RadioButtonList ID="rdlOptions" runat="server" OnSelectedIndexChanged="rdlOptions_SelectedIndexChanged" AutoPostBack="True" ToolTip="फेरफार प्रकार निवडण्यासाठी येथे क्लिक करा.">
            <asp:ListItem Value="1">७/१२ बंद करणे</asp:ListItem>
            <asp:ListItem Value="2">सर्व्हे क्र बदलणे</asp:ListItem>
            <asp:ListItem Value="3">भुधारणा प्रकारात बदल</asp:ListItem>
            <asp:ListItem Value="4">बिनशेती आदेश</asp:ListItem>
            <asp:ListItem Value="5">बंद ७/१२ आदेशाने सुरु करणे</asp:ListItem>
            <asp:ListItem Value="6">आदेशाने भूधारणा बदलणे, अनुषंगिक भोगवटा आणि इतर अधिकारात दुरुस्ती करणे</asp:ListItem>
        </asp:RadioButtonList>
            </asp:Panel>

    </div>
    <div class="clear_br">

        </div>
    <div class="row">
        <asp:Label ID="lblMutNoDisp" runat="server" Text="फेरफार क्रमांक : " CssClass="form_lbl"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;<asp:DropDownList ID="ddlMutNo" runat="server" CssClass="form_drp" AutoPostBack="True"  Enabled="false" OnSelectedIndexChanged="ddlMutNo_SelectedIndexChanged" ToolTip="फेरफार क्रमांक निवडण्यासाठी येथे क्लिक करा." TabIndex="1" ></asp:DropDownList> <br />

        <asp:Label ID="lblSurveyNoDisp" runat="server" Text="सर्व्हे क्रमांक :" CssClass="form_lbl" ></asp:Label> &nbsp;&nbsp;<asp:Label ID="lblSurveyNo" runat="server" Text="" CssClass="form_lbl"></asp:Label>
      <center> <asp:Button ID="btnSave" runat="server" Text="फेरफारातील सर्व सर्व्हे क्रमांक साठवल्याची घोषणा करणे" OnClick="btnSave_Click" CssClass="form_lbl" ToolTip="फेरफारातील सर्व सर्व्हे क्रमांक साठवल्याची घोषणा करण्यासाठी येथे क्लिक करा." TabIndex="2" enabled="false" OnClientClick="return confirm_Save();"/> &nbsp;&nbsp;<asp:Button ID="btnBack" runat="server" Text="मागे" OnClick="btnBack_Click" CssClass="form_lbl"  ToolTip="मागे जाण्यासाठी येथे क्लिक करा." TabIndex="3"/></center> 

    </div>
     <asp:UpdatePanel ID="UpdatePanel1" runat="server"></asp:UpdatePanel>
</asp:Content>

