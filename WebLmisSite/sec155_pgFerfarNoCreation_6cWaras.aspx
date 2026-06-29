<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_pgFerfarNoCreation_6cWaras.aspx.cs" Inherits="sec155_pgFerfarNoCreation_6cWaras" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    <div class="clear_br"></div>
    <div class="row">
        
        &nbsp;&nbsp;&nbsp;<asp:Label ID="lblnote" runat="server" ForeColor="Red" Text="टीप :- प्रमाणित गाव नमुना ६ क - वारस नोंदवहीसाठी फेरफार क्रमांक तयार करण्यासाठी, यापुर्वी जे गाव नमुना ६ क - वारस  नोंदवही तयार केले आहे, त्यासाठी ई - फेरफार  या अज्ञावली द्वारे मंडळ अधिकारी यांची मान्यता घेणे आवश्यक आहे याची नोंद घ्यावी." Font-Bold="True" Font-Names="Sakal Marathi"></asp:Label>
    </div>
    <div class="clear_br">

    </div>

    
    <div class="all_pnl">
    <div class="row">
        <br />

        

        <div class="column_s_wid10">
        <asp:Label ID="lblVillage" runat="server" Text="गाव :-" CssClass="form_lbl"></asp:Label></div>
         <div class="column_18perwomargin">
            <asp:Label ID="lblVillageDisp" runat="server" ForeColor="Purple" CssClass="form_txt_160"></asp:Label>
            </div>
         <div class="column_s_wid10">
        <asp:Label ID="lblCurrentFerfarNo" runat="server" Text="चालु फेरफार क्रमांक :-" CssClass="form_lbl"></asp:Label></div>
             <div class="column_18perwomargin">
             <asp:Label ID="lblCurrentFerfarNoDisp" runat="server" ForeColor="Purple" CssClass="form_txt_160"></asp:Label><br />
             </div>
         <div class="column_s_wid10">
        <asp:Label ID="lblNextFerfarNo" runat="server" Text="नविन फेरफार क्रमांक :-" CssClass="form_lbl"></asp:Label></div>
             <div class="column_18perwomargin">
             <asp:Label ID="lblNextFerfarNoDisp" runat="server" ForeColor="Purple" CssClass="form_txt_160"></asp:Label><br />
             </div>
            </div>
          <div class="clear_br"></div>
   
    
   
        


    
     <div>
           <center>
               <asp:Button ID="btnFerfarCreation" runat="server" Text="फेरफार क्रमांक तयार करणे" OnClick="btnFerfarCreation_Click" />
               &nbsp;&nbsp;<asp:Button ID="btnFerfarVI" runat="server" Text="फेरफार रेजीस्टर" OnClick="btnFerfarVI_Click"  Enabled="false" />
             </center>
       </div>
         <div class="clear_br">

    </div>

        <asp:UpdatePanel ID="UpdatePanel1" runat="server"></asp:UpdatePanel>
              

</asp:Content>

