<%@ Page Title="" Language="C#" MasterPageFile="~/circlemaster.master" AutoEventWireup="true" Async="true"  CodeFile="pgform1c_certification.aspx.cs" Inherits="pgform1c_certification" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="pnlsurveyno" runat="server" ScrollBars="Vertical" Height="300px">

        <asp:GridView ID="grddcu1c" runat="server" AutoGenerateColumns="False" CellPadding="4" BorderWidth="1px" TabIndex="3" CssClass="grid" >
            <HeaderStyle BackColor="#315375" />
            <Columns>
                 <asp:TemplateField HeaderText="निवडा">
                     <HeaderStyle Width="50" />
                     <ItemStyle Width="50" />
                     <ItemTemplate>
                         <asp:CheckBox ID="chkselect" runat="server" />
                     </ItemTemplate>

                 </asp:TemplateField>
                 <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                    <ItemTemplate>
                        <asp:Label ID="lblsurvey" runat="server" Text='<%# Eval("survey") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                    <HeaderStyle Width="60px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="pin" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn" runat="server" Text='<%# Eval("pin") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                    <HeaderStyle Width="60px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="उपविभाग१ " Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn1" runat="server" Text='<%# Eval("pin1") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="उपविभाग२ " Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="उपविभाग३ " Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="उपविभाग४ " Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="उपविभाग५ " Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="उपविभाग६ " Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="उपविभाग७ " Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="उपविभाग८ " Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="नियंत्रित सत्ता प्रकार ">
                    <ItemTemplate>
                       <%-- <asp:Label ID="lbl1ctype" runat="server" Text='<%# Eval("discription") %>'
                            CssClass="form_lbl"></asp:Label>--%>
                         <asp:TextBox ID="txt1ctype" runat="server" Text='<%# Eval("discription") %>' TextMode="MultiLine"  Width="400px" Height="30" Enabled="false"></asp:TextBox>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                    <HeaderStyle Width="60px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="हरकतीचा तपशील">
                    <ItemTemplate>
                      <%--  <asp:Label ID="lbldeal" runat="server" Text='<%# Eval("deal") %>'
                            CssClass="form_lbl"></asp:Label>--%>
                        <asp:TextBox ID="txtdeal" runat="server" Text='<%# Eval("deal") %>' TextMode="MultiLine"  Width="400px" Height="30" Enabled="false"></asp:TextBox>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                    <HeaderStyle Width="60px" />
                </asp:TemplateField>

            </Columns>
        </asp:GridView>
        <div class="clear"></div>

    </asp:Panel>
    <div align="center">
        <asp:Button ID="btnsave" runat="server" Text="मान्यता देणे" OnClick="btnsave_Click" />
    </div>
</asp:Content>

