<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="utility_pg6cDeclCanacel.aspx.cs" Inherits="utility_pg6cDeclCanacel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    
    <script language="javascript" type="text/javascript">
        function confirm_declCancel() {

            if (!confirm('सदर वारस नोंदवही क्रमांक काम संपल्याची घोषणा रद्द करण्यासाठी उपलब्ध करावयाचा आहे का ? असल्यास OK क्लिक करा. उपलब्ध करावयाचा नसल्यास Cancel क्लिक करा.')) {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "notOk";
                document.forms[0].appendChild(confirm_value);
                alert('कृपया, काम संपल्याची घोषणा रद्द करण्यासाठी वारस नोंदवही क्रमांक निवडुन साठवा करा.');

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



    <div class="row">

        <asp:Label ID="lblDispWarasVFVINO" runat="server" Text="वारस नोंदवही क्रमांक :"></asp:Label> &nbsp;&nbsp;
        <asp:DropDownList ID="ddlWarasVFVINO" runat="server" CssClass="form_drp" OnSelectedIndexChanged="ddlWarasVFVINO_SelectedIndexChanged" AutoPostBack="True" ></asp:DropDownList>
    </div>

    <div class="clear_br">
        <br />
    </div>


    <div class="row">

        <center>       <asp:Button ID="btnCancel" runat="server" Text="रद्द करणे"  OnClick="btnCancel_Click"/>&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="btnSave" runat="server" Text="वारस नोंदवही काम संपल्याची घोषणा  रद्द करणे" OnClick="btnSave_Click" Enabled="False" OnClientClick="return confirm_declCancel(click);" /></center>
 
        <asp:Button ID="btnBacktoOptions" runat="server" Text="मागे जा" Visible="true" CssClass="form_lbl" OnClick ="btnBacktoOptions_Click" ToolTip="मागील मेनुवर जाण्यासाठी येथे क्लिक करा."   />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </center>

    </div>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server"></asp:UpdatePanel>
</asp:Content>

