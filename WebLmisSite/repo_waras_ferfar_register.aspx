<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="repo_waras_ferfar_register.aspx.cs" Inherits="repo_waras_ferfar_register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
   
    <script type="text/javascript">
      
         </script>
        <%--    <asp:Panel ID="Panel1" runat="server">
                
                    <div class="bs_pnl_s">
                        <center>
                            <br />
                            <asp:Label ID="lblmutinfo" runat="server" Font-Size="X-Large" Font-Bold="true" Text="वारस फेरफार रजिस्टर"></asp:Label>
                            </center>
                    </div>
                      <div class="clear_br">
                        <br />
                    </div>
                       
                </asp:Panel>--%>

            <asp:Panel ID="Panel2" runat="server" Width="98%">
                 <div class="clear_br">
                        <br />
                    </div>
                <div>
                    <center>
                        <asp:Label ID="Label1" runat="server" Text="गाव नमुना ६ क - वारस नोंदवही पाहणे" Font-Bold="True" ForeColor="Black"  CssClass="form_lblhead"></asp:Label>
                    </center>
                </div>
                
                 <div class="clear_br">
                        <br />
                    </div>
              
                    <div class="bs_pnl_s">  
                          <br />
                       
                    <asp:GridView ID="dgmutdetails" runat="server" AutoGenerateColumns="False"
                        TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4" Width="100%" OnSelectedIndexChanging="dgmutdetails_SelectedIndexChanging">
                        <PagerSettings FirstPageText="First" LastPageText="Last" />
                        <Columns>
                            <asp:TemplateField HeaderText="गाव नमुना ६ क - वारस नोंदवही" ItemStyle-Width="50%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkselect" runat="server" CommandName="Select" Enabled="true"
                                        CssClass="form_lbl" Text="पाहणे"></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="वारस नोंदवही क्रमांक" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:Label ID="lblwaras_vfvi_no" runat="server" Text='<%# Bind("waras_vfvi_no") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="फेरफाराचे नाव" ItemStyle-Width="30%">
                                <ItemTemplate>
                                    <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("mut_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                        <PagerStyle CssClass="gridpager" />
                        <SelectedRowStyle CssClass="gridselectdrow" />
                        <HeaderStyle CssClass="gridheader" />
                        <RowStyle CssClass="gridrow" />
                        <AlternatingRowStyle BackColor="#B8D1F3" />
                    </asp:GridView>
                </div>

</asp:Panel>
            
</asp:Content>

