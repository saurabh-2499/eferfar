<%@ Page Title="" Language="C#" MasterPageFile="~/newmasterweblmis.master" AutoEventWireup="true" CodeFile="utility_PgOtp.aspx.cs" Inherits="PgOtp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
   <br />
    <br />
    <center>
       <label style="font-family:'Sakal Marathi'; font-size: 22px; font-weight: bold;"> संकेतांक पडताळणी</label>
      <div class="row" style="text-align:center; width:70%; border:thin solid; border-color:black">
           <br /> <br />
        <asp:Label ID="Label5"  style="font-family:'Sakal Marathi'; font-size: 20px;" runat="server" Text=""></asp:Label>
&nbsp;<br />
           <asp:TextBox ID="txtotp" runat="server" MaxLength="4" Height="26px"></asp:TextBox>
        &nbsp;&nbsp;&nbsp;
        <asp:Button ID="btnverify_otp" runat="server"  Font-Names="Sakal Marathi" OnClick="btnverify_otp_Click" Text="संकेतांक पडताळा" />
        <br />
        <asp:LinkButton ID="lnkResendOtp" runat="server" Font-Names="Sakal Marathi" OnClick="lnkResendOtp_Click">संकेतांक संदेश पुन्हा प्राप्त करणे</asp:LinkButton>
           <br /> <br />
    </div></center>
</asp:Content>

