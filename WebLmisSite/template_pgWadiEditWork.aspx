<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="template_pgWadiEditWork.aspx.cs" Inherits="pgWadiEditWork" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

       <asp:Panel ID="pnlmut" runat="server" >
        <div class="clear_br"></div>
           <center> <asp:Label ID="Label1" runat="server" Text="वाडी विभाजनाने तयार झालेल्या नवीन गावाचे एडिटचे काम घोषित करणे " Font-Bold="true" Font-Size="Large" ForeColor="Brown"></asp:Label></center>
            <div class="clear_br"> <br /></div> 
       
            


    </asp:Panel>

     <asp:Panel ID="pnlchngpin" runat="server" BorderWidth="1">
            <div class="clear_br"></div>
        
           <div align="left">
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblmutno" runat="server" Text="फेरफार क्रमांक :" Visible="false"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:TextBox ID="txtmutno" runat="server" OnTextChanged="txtmutno_TextChanged" AutoPostBack="true" Visible="false" ></asp:TextBox>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

             &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
          <%--  <asp:Label ID="Label1" runat="server" Text="जुने गाव  :"></asp:Label>--%>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
             <%-- <asp:Label ID="lbloldvil" runat="server" Font-Bold="true" ForeColor="Red" ></asp:Label> --%>
             <asp:Label ID="lblVillageold" runat="server" Text="जुने गाव निवडा :" Font-Bold="true" CssClass="form_lbl" Visible="false"></asp:Label> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:DropDownList ID="ddlVillageold" runat="server" CssClass="form_lbl" AutoPostBack="true" OnSelectedIndexChanged="ddlVillageold_SelectedIndexChanged" Visible="false">
                                </asp:DropDownList>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;


             &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

             <asp:Label ID="lblVillagenew" runat="server" Text="नवीन गाव निवडा :" Font-Bold="true" CssClass="form_lbl"></asp:Label> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:DropDownList ID="ddlVillagenew" runat="server" CssClass="form_lbl" AutoPostBack="true" OnSelectedIndexChanged="ddlVillagenew_SelectedIndexChanged">
                                </asp:DropDownList>
           <%-- <asp:Label ID="Label2" runat="server" Text="नवीन गाव  :"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   <asp:Label ID="lblnewvil" runat="server" Font-Bold="true" ForeColor="Red" ></asp:Label> 
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%>


           <%-- <asp:Label ID="lblwadimut" runat="server" Text="जतन केलेले फेरफार क्रमांक" Visible="False"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;
                <asp:DropDownList ID="ddlolmutno" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlolmutno_SelectedIndexChanged" >
                </asp:DropDownList>--%>
            
        </div>
           <div class="clear_br"><br /></div>
        <%--  <asp:Label ID="lblold" runat="server" Text="सर्व्हे क्रमांक : "></asp:Label>
          <asp:TextBox ID="txtfirstsurvey" runat="server" MaxLength="5"></asp:TextBox>--%>
          
         <%-- <asp:Label ID="lblnew" runat="server" Text="New सर्व्हे क्रमांक : "></asp:Label>
          <asp:TextBox ID="TextBox1" runat="server" MaxLength="5"></asp:TextBox>--%>
       
         <center>
          <asp:Button ID="btnchange" runat="server" Text="साठवा" OnClick="btnchange_Click"  Enabled="false"  />
           &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
           <asp:Button ID="btnchangenew" runat="server" Text="खाता नं. क्रमवारी" OnClick="btnchangenew_Click"  Enabled="false"  Visible="false"    /></center>
        
       
           <%-- <asp:Button ID="btnverify" runat="server" Text="Verify" Height="25px" OnClick="btnverify_Click" />--%>
        <div class="clear_br"><br /></div>
        <center>
                <asp:Label ID="lblmessage" runat="server" Font-Bold="true" ForeColor="Red" ></asp:Label> </center>
         
         </asp:Panel>

</asp:Content>

