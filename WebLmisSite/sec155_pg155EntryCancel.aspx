<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_pg155EntryCancel.aspx.cs" Inherits="pg155EntryCancel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

      <script type="text/javascript">
          function confirm_Save() {

              if (!confirm('कलम १५५ फेरफाराची माहिती रद्द करायची आहे का ? माहिती रद्द करायची असल्यास OK क्लिक करा. माहिती रद्द करायची नसल्यास Cancel क्लिक करा.')) {
                  var confirm_value = document.createElement("INPUT");
                  confirm_value.type = "hidden";
                  confirm_value.name = "confirm_value";
                  confirm_value.value = "notOk";
                  document.forms[0].appendChild(confirm_value);
                  alert('कृपया, योग्य फेरफार क्रमांक निवडा.');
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

    <div class="clear_br"></div>
    <div class="row">
       &nbsp;&nbsp; &nbsp;<asp:Label ID="lblMutType" runat="server" Text="फेरफार प्रकार : " CssClass="form_lbl"></asp:Label> &nbsp;&nbsp;<asp:DropDownList ID="drpMutType" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpMutType_SelectedIndexChanged" CssClass="form_drp"></asp:DropDownList>
        &nbsp;&nbsp; <asp:Label ID="lblselctedMutTypeDisp" runat="server" Text="निवडलेला फेरफार प्रकार : " CssClass="form_lbl" Visible="False"></asp:Label> &nbsp;&nbsp; <asp:Label ID="lblSelectedMutType" runat="server" CssClass="form_lbl" Visible="False"></asp:Label>
        <br /><br />

        &nbsp;

        &nbsp;&nbsp;<asp:Label ID="lblSurveyNo" runat="server" Text="सर्व्हे क्रमांक : " CssClass="form_lbl"></asp:Label> &nbsp;&nbsp;&nbsp;&nbsp; &nbsp;<asp:DropDownList ID="drpSurveyNo" runat="server" AutoPostBack="True" Enabled="False" OnSelectedIndexChanged="drpSurveyNo_SelectedIndexChanged" CssClass="form_drp"></asp:DropDownList>
        &nbsp;&nbsp; <asp:Label ID="lblSelectedSurveyNoDisp" runat="server" Text="निवडलेला  सर्व्हे क्रमांक : " CssClass="form_lbl" Visible="False"></asp:Label> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Label ID="lblSelectedSurveyNo" runat="server" CssClass="form_lbl" Visible="False"></asp:Label>
        <br />

        <center>
            <asp:Button ID="btnSave" runat="server" Text="साठवा" OnClick="btnSave_Click"  CssClass="form_lbl" OnClientClick="return confirm_Save();"/> &nbsp;&nbsp;<asp:Button ID="btnBack" runat="server" Text="रद्द करा" OnClick="btnBack_Click" CssClass="form_lbl"  />
        </center>
    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server"></asp:UpdatePanel>
</asp:Content>

