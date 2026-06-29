<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="template_WadiDurustiForm7.aspx.cs" Inherits="WadiDurustiForm7" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

       <asp:Panel ID="pnlmut" runat="server">
        <div class="clear_br"></div>
        <div align="left">
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblmutno" runat="server" Text="फेरफार क्रमांक :"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:TextBox ID="txtmutno" runat="server" ></asp:TextBox>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
           <%-- <asp:Label ID="lblwadimut" runat="server" Text="जतन केलेले फेरफार क्रमांक" Visible="False"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;
                <asp:DropDownList ID="ddlolmutno" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlolmutno_SelectedIndexChanged" >
                </asp:DropDownList>--%>
              <div class="clear_br"></div>
        </div>
            


    </asp:Panel>

     <asp:Panel ID="pnlchngpin" runat="server" BorderWidth="1">
            <div class="clear_br"></div>
        
          
          <div class="clear_br"></div>
        <%--  <asp:Label ID="lblold" runat="server" Text="सर्व्हे क्रमांक : "></asp:Label>
          <asp:TextBox ID="txtfirstsurvey" runat="server" MaxLength="5"></asp:TextBox>--%>
          
         <%-- <asp:Label ID="lblnew" runat="server" Text="New सर्व्हे क्रमांक : "></asp:Label>
          <asp:TextBox ID="TextBox1" runat="server" MaxLength="5"></asp:TextBox>--%>
          <div class="clear_br"></div>
         <center>
          <asp:Button ID="btnchange" runat="server" Text="जुन्या गावातील Existing सर्व्हे क्रमांक " OnClick="btnchange_Click"   />
           &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
           <asp:Button ID="btnchangenew" runat="server" Text="नवीन गावातील Duplicate सर्व्हे क्रमांक " OnClick="btnchangenew_Click"  Visible="false"   />
          <div class="clear_br"></div></center>

          <asp:GridView ID="grdnewpin" runat="server" AutoGenerateColumns="False">
                    <Columns>

                       

                        <asp:TemplateField HeaderText="Pin">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin1">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin2">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin3">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin4">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin5">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin6">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin7">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pin8">
                            <ItemTemplate>
                                <asp:Label ID="nvoldpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin" runat="server" Text='<%# Bind("newpin") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin1">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin1" runat="server" Text='<%# Bind("newpin1") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin2">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin2" runat="server" Text='<%# Bind("newpin2") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin3">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin3" runat="server" Text='<%# Bind("newpin3") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin4">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin4" runat="server" Text='<%# Bind("newpin4") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin5">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin5" runat="server" Text='<%# Bind("newpin5") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin6">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin6" runat="server" Text='<%# Bind("newpin6") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin7">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin7" runat="server" Text='<%# Bind("newpin7") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Pin8">
                            <ItemTemplate>
                                <asp:TextBox ID="nvnewpin8" runat="server" Text='<%# Bind("newpin8") %>' Width="50px" MaxLength="20"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                     <HeaderStyle CssClass="gridheader1" />
                </asp:GridView>

         <div class="clear_br"></div>
                 <%-- <asp:Button ID="btnverify" runat="server" Text="Verify" Height="25px" OnClick="btnverify_Click" />--%>
         <center>
                <asp:Button ID="btnnvsave" runat="server" Text="बदललेले सर्व्हे क्रमांक साठवा " OnClick="btnnvsave_Click" Enabled="false" Height="25px" /></center>
         </asp:Panel>

</asp:Content>

