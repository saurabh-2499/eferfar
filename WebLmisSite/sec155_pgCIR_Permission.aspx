<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_pgCIR_Permission.aspx.cs" Inherits="pgCIR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="clear_br">
        <br/>
    </div>
     <br/>
   <center> <div class="column50_wo" > <asp:Label ID="lbl" runat="server" Text="कृषिक ७/१२ चे क्षेत्र 20 हेक्टर पेक्षा जास्त अथवा अकृषिक ७/१२ चे क्षेत्र 99 आर पेक्षा जास्त असल्याने - " CssClass="form_lbl_B_med"></asp:Label><br /></div></center>

    <div class="column45_wo"></div>
    
    <div class="column45_wo">

       
         <asp:RadioButtonList ID="rdblCIROptions" runat="server" OnSelectedIndexChanged="rdblCIROptions_SelectedIndexChanged" AutoPostBack="True" ToolTip=" १५५ च्या आदेशाच्या दुरुस्तीची माहिती भरण्याचे जे काम करावयाचे आहे तो पर्याय निवडा."  Font-Names="Sakal Marathi" Font-Size="Medium" RepeatDirection="Vertical" RepeatLayout="Flow">
              <asp:ListItem Value="2">सर्व्हे क्रमांक निवडुन क्षेत्र व एकक बरोबर असल्याचे खात्री करुन तहसीलदार यांची मान्यता घेणे </asp:ListItem>
             <asp:ListItem Value="1">गावातील पात्र सर्व्हे क्रमांकाची यादी बघुन क्षेत्र व एकक बरोबर असल्याचे खात्री करुन तहसीलदार यांची मान्यता घेणे</asp:ListItem>  
             <asp:ListItem Value="3">सर्व्हे क्रमांक अहवाल - १ मध्ये असल्याने फेरफार घेण्यासाठी तहसीलदार यांची मान्यता घेणे</asp:ListItem> 
            <%--  This is commented on 01-06-2019--%>
            <%-- <asp:ListItem Value="2">अहवाल -१ मध्ये असलेल्या  सर्व्हे क्रमांकांना फेरफार घेण्यासाठी परवानगी घेणे </asp:ListItem>--%>
          <%--<asp:ListItem Value="10">कृषिक ७/१२ चे क्षेत्र 20 हेक्टर पेक्षा जास्त,अकृषिक ७/१२ चे क्षेत्र 99 आर पेक्षा जास्त असुन सदर क्षेत्र व एकक बरोबर असल्याचे खात्री करणे + AH1 </asp:ListItem>--%>
             
        </asp:RadioButtonList>
           
        
    </div>
</asp:Content>

