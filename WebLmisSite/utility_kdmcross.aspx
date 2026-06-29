<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="utility_kdmcross.aspx.cs" Inherits="utility_kdmcross" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <script language="javascript" type="text/javascript">
         function confirm_cancel() {

             if (!confirm('माहिती साठवयाची आहे का ? असल्यास OK क्लिक करा. रद्द करावयाची नसल्यास Cancel क्लिक करा.')) {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "notOk";
                 document.forms[0].appendChild(confirm_value);
                 alert('कृपया, फेरफार क्रमांक निवडा.');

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
                         &nbsp;<asp:Label  ID="lblSurveyDisp" runat="server" Text="फेरफार क्रमांक:"></asp:Label> &nbsp; <asp:TextBox ID="txtMutNo1" runat="server" TabIndex="18" CssClass="form_txt1" MaxLength="20" CausesValidation="True" Width="90px"
                            ToolTip="कृपया फेरफार क्रमांक टाका."   ></asp:TextBox> &nbsp;<asp:Button ID="btnSearchMutNo" Text="शोधा" runat="server" 
                            ToolTip="फेरफार क्रमांक शोधण्यासाठी येथे क्लिक करा."  CssClass="form_lbl1" OnClick="btnSearchMutNo_kdmcross_Click" Width="42px" /> 
                         
              <br/>

            <div class="clear_br">

            </div>
            <br/>
                         &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Label  ID="lblSelectedSnDisp" runat="server" Text="निवडलेला फेरफार क्रमांक :" CssClass="form_lbl" Visible="false"></asp:Label> &nbsp; <asp:Label  ID="lblSelectedSn" runat="server" Text="" Visible="false" CssClass="form_lbl" ForeColor="#CC0099"></asp:Label>

             <div class="clear_br">

            </div>

             <br />
                                <center><asp:Button ID="btnSavekdm" runat="server" Text="साठवा" CssClass="form_lbl2"  Enabled="true" OnClick="btnSave_kdmcross_Click" Visible="False" OnClientClick="return confirm_cancel(click);" ToolTip="साठवा करणे" />&nbsp;&nbsp;&nbsp;<asp:Button ID="btnBacktoOptions1" runat="server" Text="मागे जा" Visible="true" CssClass="form_lbl3" OnClick="btnBacktoOptions_Click" ToolTip="मागील मेनुवर जाण्यासाठी येथे क्लिक करा."   />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </center>
                                <br />
</asp:Content>

