<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="template_pgDataDurustiFerfarOptions.aspx.cs" Inherits="pgCIR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="clear_br">
        <br/>
    </div>
     <br/>
    <div class="column45_wo"></div>
    <div class="column45_wo"></div>
    <div class="column45_wo">

       
         <asp:RadioButtonList ID="rdblCIROptions" runat="server" OnSelectedIndexChanged="rdblCIROptions_SelectedIndexChanged" AutoPostBack="True" ToolTip="डाटा दुरुस्तीचा फेरफारचे जे काम करावयाचे आहे तो पर्याय निवडा."  Font-Names="Sakal Marathi" Font-Size="Medium" RepeatDirection="Vertical" RepeatLayout="Flow">
            <asp:ListItem Value="1">सर्व्हे क्रमांक डुप्लिकेट दुरुस्ती करणे</asp:ListItem>
            <asp:ListItem Value="2">सर्व्हे क्रमांक डुप्लिकेट ७/१२ वरील क्षेत्राची दुरुस्ती करणे</asp:ListItem>
            <%--<asp:ListItem Value="4">कलम १५५ च्या आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलणे</asp:ListItem>
            <asp:ListItem Value="7">कलम १५५ च्या आदेशाने फेरफार रजिस्टर दुरुस्त करणे</asp:ListItem>
            <asp:ListItem Value="6">कलम १५५ च्या आदेशाने अहवाल १ ची दुरुस्ती करणे</asp:ListItem>
            <asp:ListItem Value="8">कलम १५५ च्या आदेशाने ७/१२ वरील क्षेत्राची दुरुस्ती करणे</asp:ListItem>
            <asp:ListItem Value="9">कलम १५५ च्या आदेशाने ७/१२ वरील क्षेत्राचे एकक दुरुस्ती करणे</asp:ListItem>
            <asp:ListItem Value="5">कलम १५५ च्या आदेशाने भूधारणा प्रकार बदलणे</asp:ListItem>
            <asp:ListItem Value="14">चुकीने नोंदविलेल्या भोगवटदार वर्ग-१ चा उपप्रकार अथवा इतर आधिकारातील तपशील निरंक करणे</asp:ListItem>
            <asp:ListItem Value="15">भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करणे</asp:ListItem>
            <asp:ListItem Value="17">आदेशाने सरकार भूधारणा असलेल्या परंतु निरंक उपभूधारणा असलेल्या सर्व्हे क्रमांकांची दुरुस्ती</asp:ListItem>
             <asp:ListItem Value="18">आदेशाने भूधारणा / उपभूधारणा बदलणे</asp:ListItem>--%>
            <%-- <asp:ListItem Value="16">गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करणे</asp:ListItem>--%>
            
             
        </asp:RadioButtonList>
           
        
    </div>
</asp:Content>

