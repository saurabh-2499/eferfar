<%@ Page Title="" Language="C#" MasterPageFile="~/Copy of InnerMaster.master" AutoEventWireup="true" CodeFile="utility_pgPassword_activation.aspx.cs" Inherits="pgPassword_activation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table id="TABLE1"  style="width: 773px; height: 128px">
        
        <tr>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px">
               
            </td>
            <td style="width: 100px; height: 15px">
                
            </td>
            <td style="width: 100px; height: 15px">
            
            </td>
            <td align="center" style="width: 100px; height: 15px">
                &nbsp;</td>
            <td style="width: 100px; height: 15px">
                &nbsp;</td>
            <td style="width: 100px; height: 15px"></td>
        </tr>
        <tr>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px">
                <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="साठवा" />
            </td>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px"></td>
        </tr>
        <tr>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px"></td>
            <td style="width: 100px; height: 15px"></td>
        </tr>
        <tr>
            <td align="center" colspan="8" style="height: 15px">
                <asp:GridView ID="grdActivatePassword" runat="server" CssClass="grid" AutoGenerateColumns="False"  >
                    <Columns>
                     
                        <asp:TemplateField HeaderText="सेवार्थ क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblsevarth_id" runat="server" Text='<%# Bind("servarthid") %>' CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>  
                         <asp:TemplateField HeaderText="नाव">
                            <ItemTemplate>
                                <asp:Label ID="lblUserName" runat="server" Text='<%# Bind("marathiname") %>' CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>                    
                        <asp:TemplateField HeaderText="पासवर्ड ऍक्टिव्हेशन स्टेटस">
                            <ItemTemplate>
                                <asp:Label ID="lblActivationStatus" runat="server" Text='नॉट ऍक्टिव्ह' CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>  
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td colspan="8" align="center" style="height: 22px"></td>
        </tr>
        <tr>
            <td style="width: 100px; height: 16px;"></td>
            <td style="width: 100px; height: 16px;"></td>
            <td style="height: 16px;" colspan="6">&nbsp;
                                            <%--<input name="min2" id="min2" type="hidden" />--%>&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="lblinsertmsg" runat="server" ForeColor="Red" Visible="False"></asp:Label>
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>

