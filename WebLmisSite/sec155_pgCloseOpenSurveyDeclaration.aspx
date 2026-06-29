<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_pgCloseOpenSurveyDeclaration.aspx.cs" Inherits="pgCloseOpenSurveyDeclaration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="clear_br"></div>
    <div class="row">
        &nbsp;&nbsp;<asp:Label ID="lblParshishtDrpDisp" runat="server" CssClass="form_lbl" Text="परिशिष्ट क्रमांक :" Visible="true" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:DropDownList ID="drpParshishtNo" runat="server" AutoPostBack="True" Font-Names="Sakal Marathi" OnSelectedIndexChanged="drpParshishtNo_SelectedIndexChanged"></asp:DropDownList>&nbsp;&nbsp;<asp:Label ID="lblParshistSelectedDisp" runat="server" CssClass="form_lbl" Text="निवडलेला परिशिष्ट क्रमांक :" Visible="false" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblParshistSelected" runat="server" CssClass="form_lbl" Visible="False" Font-Names="Sakal Marathi"  ForeColor="#CC0099"></asp:Label>  <br />

    </div>

    <div class="clear_br"></div>
    <div class="row">
        <center>
        <asp:Button ID="btnDeclOpen" runat="server" CssClass="form_lbl"  OnClientClick="return confirm_new712decl(click);" Text="आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी फेरफार साठविल्याची घोषणा  करणे" ToolTip="आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी फेरफार  साठविल्याची घोषणा करण्यासाठी येथे क्लिक करा." Width="613px" OnClick="btnDeclOpen_Click" Enabled="False" />
            </center>
    </div>

                
</asp:Content>

