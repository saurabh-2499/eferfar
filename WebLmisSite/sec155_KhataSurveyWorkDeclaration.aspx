<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_KhataSurveyWorkDeclaration.aspx.cs" Inherits="KhataSurveyWorkDeclaration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="clear_br">
            
          </div>
    <div class="row">
        <asp:Label ID="lblMessage" runat="server" Visible="false"   Text="खाता दुरुस्तीचे काम संपल्याची घोषणा करण्यासाठी, खाली दाखविलेल्या खाता क्रमांकावर असलेले सर्व्हे क्रमांक खाता दुरुस्तीसाठी निवडुन त्यावर संबंधित सर्व्हे क्रमांकावरील योग्य त्या दुरुस्त्या करुन, केलेले काम साठवणे आवश्यक आहे याची नोंद घ्यावी." ForeColor="Red" Font-Bold="true" Font-Underline="true"></asp:Label>
    </div>

          <asp:Panel ID="pnlgdvKhataSurvey" runat="server" height="145px" ScrollBars="Vertical" CssClass="bs_pnl"  Width="100%">
            <br style="margin-top: 0px" />
            <asp:GridView ID="gdvKhataSurvey" runat="server" AutoGenerateColumns="False" TabIndex="3" CssClass="grid" ShowHeaderWhenEmpty="True" >
                <PagerSettings FirstPageText="First" LastPageText="Last"  />
                <Columns>
                    <asp:TemplateField HeaderText="खाता क्रमांक">
                        <ItemTemplate>
                            <asp:Label ID="lblkhata_no" runat="server" Text='<%# Bind("khata_no") %>' CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" सर्व्हे क्रमांक">
                        <ItemTemplate>
                            <asp:Label ID="lblfname" runat="server" Text='<%# Bind("pins") %>' CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="center" />
                    </asp:TemplateField>
                </Columns>
                <FooterStyle CssClass="gridfooter" />
                <PagerStyle CssClass="gridpager" />
                <SelectedRowStyle CssClass="gridselectdrow" /> 
                <HeaderStyle CssClass="gridheader1" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>



        </asp:Panel>

</asp:Content>

