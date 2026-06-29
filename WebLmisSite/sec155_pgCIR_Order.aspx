<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_pgCIR_Order.aspx.cs" Inherits="pgCIR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="clear_br">
        <br/>
    </div>
     <br/>
    <div class="column45_wo"></div>
    <div class="column45_wo"></div>
    <div class="column45_wo">

       
         <asp:RadioButtonList ID="rdblCIROptions" runat="server" OnSelectedIndexChanged="rdblCIROptions_SelectedIndexChanged" AutoPostBack="True" ToolTip=" १५५ च्या आदेशाच्या दुरुस्तीची माहिती भरण्याचे जे काम करावयाचे आहे तो पर्याय निवडा."  Font-Names="Sakal Marathi" Font-Size="Medium" RepeatDirection="Vertical" RepeatLayout="Flow">
             
             <asp:ListItem Value="3">आदेशाने हस्तलिखीत नविन ७/१२ तयार करणे</asp:ListItem>
            <asp:ListItem Value="1">आदेशाने नविन ७/१२ तयार करणे</asp:ListItem>
            <asp:ListItem Value="12">बिनशेती आदेश रद्द</asp:ListItem>
        </asp:RadioButtonList>
           
        
    </div>
</asp:Content>

