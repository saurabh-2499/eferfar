<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_pgClose712New712DecRevert.aspx.cs" Inherits="pgClose712New712DecRevert" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <script language="javascript" type="text/javascript">

         function confirm_close() {

             if (!confirm('आदेशातील सर्व सर्व्हे क्रमांक बंद करण्यासाठी साठविल्याची घोषणा रद्द करायची आहे का ? घोषणा रद्द करायची असल्यास OK क्लिक करा. घोषणा रद्द करायची नसल्यास Cancel क्लिक करा.')) {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "notOk";
                 document.forms[0].appendChild(confirm_value);
                 alert('कृपया, आदेशातील सर्व सर्व्हे क्रमांक बंद करण्यासाठी साठविल्याची घोषणा रद्द करायची असल्यास येथे क्लिक करा.');
                 return false;
             }
             else {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "Ok";
                 document.forms[0].appendChild(confirm_value);
             }
             return true;
         }

        

         function confirm_new712decl() {

             if (!confirm('आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी साठविल्याची घोषणा रद्द करायची आहे का ? घोषणा रद्द करायची असल्यास OK क्लिक करा. घोषणा रद्द करायची नसल्यास Cancel क्लिक करा.')) {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "notOk";
                 document.forms[0].appendChild(confirm_value);
                 alert('कृपया, आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी साठविल्याची घोषणा रद्द करायची असल्यास येथे क्लिक करा.');
                 return false;
             }
             else {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "Ok";
                 document.forms[0].appendChild(confirm_value);
             }
             return true;
         }


          </script>
    <div class="clear_br">

    </div>
    <div class="row">
        <center>
        &nbsp;&nbsp;<asp:Label ID="lblParshistNoDisplay" runat="server" Text="परिशिष्ट क्रमांक :" CssClass="form_lbl" Font-Names="Sakal Marathi"></asp:Label> &nbsp;&nbsp;<asp:DropDownList ID="drpParshishtNo" runat="server" CssClass="form_drp" AutoPostBack="True" Font-Names="Sakal Marathi" OnSelectedIndexChanged="drpParshishtNo_SelectedIndexChanged"></asp:DropDownList><br /><br />
        &nbsp;&nbsp;<asp:Button ID="btnDeclSave" runat="server" CssClass="form_lbl" OnClick="btnDeclSave_Click" OnClientClick="return confirm_close(click);" Text="आदेशातील सर्व सर्व्हे क्रमांक बंद करण्यासाठी साठविल्याची घोषणा रद्द करणे" ToolTip="आदेशातील सर्व सर्व्हे क्रमांक बंद करण्यासाठी साठविल्याची घोषणा रद्द करण्यासाठी येथे क्लिक करा." Width="553px" />
        &nbsp; &nbsp;<asp:Button ID="btnDeclOpen" runat="server" CssClass="form_lbl"  OnClientClick="return confirm_new712decl(click);" Text="आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी साठविल्याची घोषणा रद्द करणे" ToolTip="आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी साठविल्याची घोषणा रद्द करण्यासाठी येथे क्लिक करा." Width="553px" OnClick="btnDeclOpen_Click" /><br />
        </center>
    </div>
</asp:Content>

