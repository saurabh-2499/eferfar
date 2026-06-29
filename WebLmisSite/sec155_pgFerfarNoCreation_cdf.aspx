<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_pgFerfarNoCreation_cdf.aspx.cs" Inherits="pgFerfarNoCreation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="clear_br"></div>
    <div class="row">
        
        &nbsp;&nbsp;&nbsp;<asp:Label ID="lblnote" runat="server" ForeColor="Red" Text="टीप :- १५५ च्या आदेशाने मंजुर फेरफारांची चुक दुरुस्ती फेरफाराचा फेरफार क्रमांक तयार करण्यासाठी, यापुर्वी जे परशिष्ट - क तयार केले आहे, त्यासाठी युजर क्रिएशन या अज्ञावली द्वारे तहसिलदारांची मान्यता घेणे आवश्यक आहे याची नोंद घ्यावी." Font-Bold="True" Font-Names="Sakal Marathi"></asp:Label>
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
   
    
   
        


    <div class="column_s_wid10">
        <asp:Label ID="Label1" runat="server" Text="" CssClass="form_lbl"></asp:Label></div>
         <div class="column_18perwomargin">
            <asp:Label ID="Label2" runat="server" ForeColor="Purple" CssClass="form_txt_160"></asp:Label>
            </div>
     <div class="column_s_wid10">
       <asp:Label ID="Label104" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblOrderNo" runat="server" CssClass="form_lbl" Text="आदेश क्रमांक"></asp:Label></div>
             <div class="column_18perwomargin">
             <asp:TextBox ID="txtOrderNo" runat="server" CssClass="form_txt_160" TabIndex="4" ValidationGroup="Check" MaxLength="200" OnTextChanged="txtOrderNo_TextChanged" Width="124px"></asp:TextBox><br />
                 <asp:RequiredFieldValidator ID="reqOrderNo" runat="server" ControlToValidate="txtOrderNo"
                                Display="None" ErrorMessage="कृपया आदेश क्रमांक भरा . " SetFocusOnError="True"
                                ValidationGroup="Check">*</asp:RequiredFieldValidator>
             </div>
         <div class="column_s_wid10">
         <asp:Label ID="Label105" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblDate" runat="server" CssClass="form_lbl" Text="आदेश दिनांक"></asp:Label></div>
             <div class="column_18perwomargin">
             <asp:TextBox ID="txtOrderdate" runat="server" CssClass="form_txt_160" TabIndex="5" ValidationGroup="Check" AutoPostBack="True"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="reqOrderdate" runat="server" ControlToValidate="txtOrderdate"
                                    Display="None" ErrorMessage="कृपया दिनांक निवडा. " SetFocusOnError="True" ValidationGroup="Check">*</asp:RequiredFieldValidator>
                                <img id="imgCal" src="Image/calender.jpg" />
             </div>
           






    <div class="clear_br"></div>
    <br />



     <div>
           <center>
               <asp:Button ID="btnFerfarCreation" runat="server" Text="फेरफार क्रमांक तयार करणे" OnClick="btnFerfarCreation_Click" />
               &nbsp;&nbsp;<asp:Button ID="btnFerfarVI" runat="server" Text="फेरफार रेजीस्टर" OnClick="btnFerfarVI_Click"  />
             </center>
       </div>
         <div class="clear_br">

    </div>

        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" PopupButtonID="imgCal"
                        TargetControlID="txtOrderdate">
                    </cc1:CalendarExtender>      

    
</asp:Content>


