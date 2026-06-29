<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_PgMutNoChangeAvaibleForCertification.aspx.cs" Inherits="PgMutNoChangeAvaibleForCertification" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <script type="text/javascript">
         function confirm_Save() {

             if (!confirm('कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती फेरफार प्रमाणित करण्यासाठी उपलब्ध करायचा आहे का ? करायचा असल्यास OK क्लिक करा.  करायचा नसल्यास Cancel क्लिक करा.')) {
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

   <br />

    <div class="row">
    <asp:Label ID="Label1" runat="server" Text="टिप : कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती फेरफार प्रमाणित करण्यासाठी उपलब्ध करण्यासाठी  साठवा या बटणावर क्लिक करा." ForeColor="Red"></asp:Label><br />
    </div>
    <br />

    <div class="row">
                   
                    <div class="column_10per_womargin" style="text-align:left;">
                        <asp:Label ID="Label3" runat="server" CssClass="form_lbl" Text="फेरफार क्रमांक :"></asp:Label>
                    </div>
                    <div class="column_10per_womargin">
                        <asp:DropDownList ID="drpMutNo" runat="server" OnSelectedIndexChanged="drpMutNo_SelectedIndexChanged" AutoPostBack="True" Font-Names="Sakal Marathi"></asp:DropDownList>
                        <%--<asp:TextBox ID="txtMutNo" runat="server" TabIndex="18" CssClass="form_txt" MaxLength="20" CausesValidation="True" Width="90px"
                            ToolTip="कृपया फेरफार क्रमांक टाका" OnTextChanged="txtMutNo_TextChanged"></asp:TextBox>--%>
                    </div>
                    <%--<div class="column_adjs">
                        <asp:Button ID="btnSearchSurveyNo" Text="फेरफार क्रमांक शोधा" runat="server"  ValidationGroup="Valid"
                            ToolTip="फेरफार क्रमांक शोधा" TabIndex="19" CssClass="form_lbl" OnClick="btnSearchSurveyNo_Click" /></div>--%>
         </div>

                  <div class="column_adjs" style="text-align:left;">
                        <asp:Label ID="lblSelctedMutNoDisp" runat="server" CssClass="form_lbl" Text="निवडलेला फेरफार क्रमांक :"></asp:Label> &nbsp; &nbsp; <asp:Label ID="lblSelctedMutNo" runat="server" CssClass="form_lbl" Text=""></asp:Label> 
                    </div>
   
         <br/>
    <br />

    <div class="row">
        
         <center>  <asp:Button ID="btnSave" Text="साठवा" runat="server" ToolTip="साठवा"  CssClass="form_lbl"  Visible="True" OnClick="btnSave_Click" OnClientClick="return confirm_Save();" /></center> 
       
    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server"></asp:UpdatePanel>

</asp:Content>

