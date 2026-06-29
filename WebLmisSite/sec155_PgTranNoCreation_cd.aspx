<%@ Page Title="तहसिलदारांचा दुरुस्त्या मान्येतेचा आदेश व परिशिष्ट क तयार करणे" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_PgTranNoCreation_cd.aspx.cs" Inherits="PgTranNoCreation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <div class="clear_br"></div>
    <div class="all_pnl" style="height:180px">

    <div class="row">
        <br />

        <div class="column_s_wid10">
        <asp:Label ID="lblVillage" runat="server" Text="गाव :-" CssClass="form_lbl"></asp:Label></div>
         <div class="column_18perwomargin">
            <asp:Label ID="lblVillageDisp" runat="server" ForeColor="Purple" CssClass="form_txt_160"></asp:Label>
            </div>
         <div class="column_18perwomargin">
        <asp:Label ID="lblCurrentFerfarNo" runat="server" Text=" परिशिष्ट क क्रमांक:-" CssClass="form_lbl"></asp:Label></div>
             <div class="column_s_wid10">
             <asp:Label ID="lblCurrentTransNoDisp" runat="server" ForeColor="Purple" CssClass="form_lbl"></asp:Label><br />
             </div>       
           

       
         </div>    
        <br />
    <div class="row">
     &nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblTalRemark" runat="server" Text="  ग्राम महसूल अधिकारी शेरा :-" CssClass="form_lbl"></asp:Label> &nbsp;&nbsp;<asp:TextBox ID="txtTalRemark" runat="server" TextMode="MultiLine" Width="683px" Height="69px"></asp:TextBox>
    </div>

     </div>
    <div class="clear_br"></div>
        
   

     <div>       
           <center>
        <asp:Button ID="btnTransNoCreation" runat="server" Text="परिशिष्ट क तयार करणे" OnClick="btnTransNoCreation_Click"  />  
             </center>
       </div>

    <div class="clear_br">

    </div>
    <div class="row">
        
        &nbsp;&nbsp;&nbsp;<asp:Label ID="lblnote" runat="server" ForeColor="Red" Font-Bold="True" Text="टीप :- परिशिष्ट क तयार केल्यानंतर, त्या परिशिष्ट क साठी युजर क्रिएशन या अज्ञावली द्वारे तहसिलदारांची मान्यता घेणे आवश्यक आहे याची नोंद घ्यावी." Font-Names="Sakal Marathi"></asp:Label>
    </div>
    <div class="clear_br">

    </div>
</asp:Content>

