<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="repo_higherMutNo.aspx.cs" Inherits="repo_higherMutNoaspx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <div class="clear_br"></div>

    <div class="row"  >
        <asp:Label ID="lblNote" runat="server" ForeColor="Red" Text="टीप: खालील सदर यादीतील फेरफार क्रमांक दुरुस्त करायचे असल्यास 'कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती  या फेरफराचा उपयोग करावा' ." CssClass="form_lbl_B_med"></asp:Label><br/>
        <asp:Label ID="lblnote2" runat="server" ForeColor="Blue" Text="गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक जे ऑनलाईन  ई-फेरफार प्रणाली मध्ये तयार झाले नसुन,  त्यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करायचे असल्यास 'कलम १५५ च्या आदेशाने गावातील चालू फेरफार क्रमांका पेक्षा मोठ्या फेरफार क्रमांकाना कायम करणे' या फेरफराचा उपयोग करावा." CssClass="form_lbl_B_med"></asp:Label>
        <center>
        <asp:Label ID="lblreport" runat="server" Text=" " Width="94%"></asp:Label>
            </center>

    </div>
    <div class="clear_br"></div>
</asp:Content>

