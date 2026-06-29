<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_pgCIR_kdf.aspx.cs" Inherits="pgCIR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="clear_br">
        <br/>
    </div>
     <br/>
    <div class="column45_wo"></div>
    <div class="column45_wo"></div>
    <div class="column45_wo">

       
         <asp:RadioButtonList ID="rdblCIROptions" runat="server" OnSelectedIndexChanged="rdblCIROptions_SelectedIndexChanged" AutoPostBack="True" ToolTip=" १५५ च्या आदेशाच्या दुरुस्तीची माहिती भरण्याचे जे काम करावयाचे आहे तो पर्याय निवडा."  Font-Names="Sakal Marathi" Font-Size="Medium" RepeatDirection="Vertical" RepeatLayout="Flow">
            <asp:ListItem Value="1" Enabled="true">आदेशाने खात्यात दुरुस्ती  </asp:ListItem>
          <%--  <asp:ListItem Value="2">आदेशाने फेरफार क्रमांक बदलणे</asp:ListItem>
            <asp:ListItem Value="3">आदेशाने नविन ७/१२ तयार करणे</asp:ListItem>
            <asp:ListItem Value="4">आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलणे</asp:ListItem>
            <asp:ListItem Value="5">आदेशाने भूधारणा प्रकार बदलणे</asp:ListItem>
              <asp:ListItem Value="7">आदेशाने फेरफार रजिस्टर दुरुस्त करणे</asp:ListItem>
              <asp:ListItem Value="6">आदेशाने अहवाल १ ची दुरुस्ती करणे</asp:ListItem>
             <asp:ListItem Value="8">आदेशाने ७/१२ वरील क्षेत्राची दुरुस्ती करणे</asp:ListItem>
             <asp:ListItem Value="9">आदेशाने ७/१२ वरील क्षेत्राचे एकक दुरुस्ती करणे</asp:ListItem>
             <asp:ListItem Value="10">कृषिक ७/१२ चे क्षेत्र 20 हेक्टर पेक्षा जास्त,अकृषिक ७/१२ चे क्षेत्र 99 आर पेक्षा जास्त असुन सदर क्षेत्र व एकक बरोबर असल्याचे खात्री करणे</asp:ListItem>--%>
          <%--<asp:ListItem Value="11">आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे</asp:ListItem>
             <asp:ListItem Value="12">बिनशेती आदेश रद्द</asp:ListItem>--%>
             
        </asp:RadioButtonList>
           
        
    </div>
</asp:Content>

