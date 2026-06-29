<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="template_change_deal.aspx.cs" Inherits="template_change_deal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="clear_br">

        </div>
    <div class="clear_br">

        </div>
     <div class="row">
            <div class="column_25perwomargin">फेरफार क्रमांक : <asp:DropDownList ID="ddlMut" CssClass="form_lbl" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlMut_SelectedIndexChanged"></asp:DropDownList>
                </div>
         <div class="column_womargin" style="width: 25%">
             <asp:TextBox ID="txtDeal" CssClass="form_lbl" runat="server" Height="85px" TextMode="MultiLine" Width="792px"></asp:TextBox>
             </div>
         </div>
     <div class="clear_br">

        </div>
      <div class="row">
            <div class="column_25perwomargin">
                </div>
         <div class="column_womargin" style="width: 15%">
             <asp:Button ID="btnSave" runat="server" CssClass="form_lbl" Text="साठवा" OnClick="btnSave_Click" Enabled="False" />
             </div>
         </div>
</asp:Content>

