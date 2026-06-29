<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_PgFerfarNoCorrectionApproval.aspx.cs" Inherits="PgFerfarNoCorrectionApproval" Title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <div class="clear_br">
        <br/>
    </div>
     <br/>
     
     <%--<div class="row">
                <div class="col-md-4">
                </div>
                <div class="col-md-4">
                    <center>
                        
                            <asp:Label ID="Label1" runat="server" BackColor="#FFC0FF" CssClass="form_lbl" Font-Bold="True"
                    Font-Names="Sakal Marathi">आदेशाने फेरफार क्रमांक बदलण्याची परवानगी</asp:Label></center>
                </div>
                <div class="col-md-4">
                </div>
            </div>--%>
     
   <br />
     
    <div class="row">
<div class="col-md-4">
                </div>
        <center>
        <asp:RadioButtonList ID="rdblCIROptions" runat="server" OnSelectedIndexChanged="rdblCIROptions_SelectedIndexChanged" AutoPostBack="True" ToolTip=" १५५ च्या आदेशाच्या दुरुस्तीची माहिती भरण्याचे जे काम करावयाचे आहे तो पर्याय निवडा." >
            <asp:ListItem Value="1">आदेशाने भोगवटादाराच्या नावासमोरील फेरफार क्रमांक बदलने</asp:ListItem>
            <asp:ListItem Value="2">आदेशाने इतर अधिकारातील फेरफार क्रमांक बदलने</asp:ListItem>
            <asp:ListItem Value="3">आदेशाने इतर फेरफार क्रमांक बदलने</asp:ListItem>
            
        </asp:RadioButtonList>
            </center>
    </div>
     <br />
            <div class="row">
                <div class="col-md-4">
                </div>
                <div class="col-md-4">
                    <center>
                        
                            <asp:Button ID="btnBack" runat="server" Text="मागे जा" CssClass="form_lbl"
                            Font-Names="Sakal Marathi" Font-Bold="True" OnClick="btnBack_Click" /></center>
                </div>
                <div class="col-md-4">
                </div>
            </div>

</asp:Content>

