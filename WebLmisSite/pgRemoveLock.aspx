<%@ Page Title="" Language="C#" MasterPageFile="~/Copy of InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="pgRemoveLock.aspx.cs" Inherits="pgRemoveLock" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div style="text-align: center;">

        <asp:GridView ID="grdVillageList" runat="server" AutoGenerateColumns="false" CssClass="grid">
            <Columns>
                <asp:TemplateField HeaderText="निवडा" meta:resourcekey="TemplateFieldResource1">
                    <ItemTemplate>
                        <asp:CheckBox ID="CheckBox1" runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="गाव" meta:resourcekey="TemplateFieldResource13">
                    <ItemTemplate>
                        <asp:Label ID="lblvillage" runat="server" Text='<%# Eval("village_name") %>' CssClass="form_lbl"
                            meta:resourcekey="lblvillageResource1"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField Visible="false" meta:resourcekey="TemplateFieldResource13">
                    <ItemTemplate>
                        <asp:Label ID="lblccode" runat="server" Text='<%# Eval("ccode") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <br />
        <asp:Button ID="btnRemove" runat="server" Text="Remove Lock" OnClick="btnRemove_Click" />
    </div>
</asp:Content>
