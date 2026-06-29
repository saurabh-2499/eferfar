<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="utility_ULPINSearch.aspx.cs" Inherits="utility_ULPINSearch" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="clear_br">

    </div>

    <div class="row">

        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblMutNoDisp" runat="server" Text="फेरफार क्रमांक : " CssClass="form_lbl"></asp:Label> <asp:TextBox ID="txtMutNo" runat="server" CssClass="form_txt" Enabled="False" AutoPostBack="True" OnTextChanged="txtMutNo_TextChanged"></asp:TextBox> &nbsp;&nbsp;<asp:Label ID="lblOrDisp" runat="server" Text="किंवा " CssClass="form_lbl"></asp:Label>&nbsp;&nbsp; <asp:Label ID="lblULPIN" runat="server" Text="ULPIN : " CssClass="form_lbl"></asp:Label> <asp:TextBox ID="txtULPIN" runat="server" CssClass="form_txt" Enabled="False" AutoPostBack="True" OnTextChanged="txtULPIN_TextChanged"></asp:TextBox> <asp:Button ID="btnMutNoSearch" runat="server" Text="शोधा" OnClick="btnMutNoSearch_Click" CssClass="form_lbl" />
        <br />

        <asp:Label ID="lblreport" runat="server" Text=""></asp:Label>

    </div>
</asp:Content>

