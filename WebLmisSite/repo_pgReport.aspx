<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="repo_pgReport.aspx.cs" Inherits="pgReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <center>
        <div class="row">
            <br />
            <asp:RadioButtonList ID="rbtnlist" runat="server" CssClass="form_lbl" Font-Size="Medium" RepeatDirection="Horizontal" OnSelectedIndexChanged="rbtnlist_SelectedIndexChanged" AutoPostBack="true" Visible="False" >
                <asp:ListItem Value="1">फेरफार क्रमांकानुसार </asp:ListItem>
                <asp:ListItem Value="2">परिशिष्ट क्रमांकानुसार </asp:ListItem>

            </asp:RadioButtonList>
        </div>

        <div style="background-color:aqua";  >

  <h3 >टीप : सदर  फेरफाराचा परिशिष्ट क पाहण्यापुर्वी&nbsp;  फेरफार रजिस्टर&nbsp; तयार करणे आवश्यक आहे .  फेरफार रजिस्टर  तयार करण्यासाठी , सामान्य फेरफारातील "अपूर्ण फेरफाराची माहिती भरा" या पर्यायातून फेरफार क्रमांक निवडून "फेरफाराचा संपूर्ण तपशील पहा" या बटणावर क्लिक करावे . फेरफाराची माहिती तपासून बघावी . फेरफरची अतिरिक्त माहिती भरायची असल्यास ती भरून माहिती साठवा करावे . "फेरफार रजिस्टर" या बटणावर क्लिक करून फेरफार रजिस्टर पहावे . तद नंतर सदर फेरफाराचा परिशिष्ट - क पहावे.</h3>
 
</div>
            <br />
             <asp:Panel ID="pnltransno" runat="server"    Height="50px" Visible="false">
                 <center>
                     <asp:Label ID="Label1" runat="server" Text="परिशिष्ट क्रमांक:  " CssClass="form_lbl"></asp:Label>

                 <asp:DropDownList ID="ddltransno" runat="server" CssClass="form_drp_60" Height="25px" Width="150px" AutoPostBack="true" OnSelectedIndexChanged="ddltransno_SelectedIndexChanged"></asp:DropDownList>
                     </center>
                 </asp:Panel>
     <asp:Panel ID="pnlmutno" runat="server"  ScrollBars="Auto"  Width="70%" Height="300px" Visible="false">

                <asp:GridView ID="grd_mutation" runat="server" CssClass="grid"  Width="100%" OnSelectedIndexChanged="grd_mutation_SelectedIndexChanged" >
        <Columns>
            <asp:CommandField SelectText="निवडा" ShowSelectButton="True" />
        </Columns>
    <FooterStyle CssClass="gridfooter" />
                <PagerStyle CssClass="gridpager" />
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
    </asp:GridView>
          </asp:Panel>
        </center>
</asp:Content>

