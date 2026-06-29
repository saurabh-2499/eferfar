<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgOtherRightsChanges.aspx.cs" Inherits="pgOtherRightsChanges" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="clear_br">
    </div>

    <div class="row">
        <asp:Panel ID="pnlFerfarNoSelection" runat="server">
            <div style="text-align: center; font-family: 'Sakal Marathi'; font-weight: bold;">
                <span style="font-size: large">फेरफार क्रमांक:</span>&nbsp;&nbsp;
                <asp:TextBox ID="txtFerfarNo" runat="server" CausesValidation="True" CssClass="form_txt" MaxLength="20" TabIndex="18" ToolTip="कृपया फेरफार क्रमांक टाका" Width="90px"></asp:TextBox>
                &nbsp; &nbsp;
                <asp:Button ID="btnSearchFerfarNo" runat="server" CssClass="form_lbl" OnClick="btnSearchFerfarNo_Click" Text="फेरफार क्रमांक शोधा" ToolTip="फेरफार क्रमांक शोधा" />
                &nbsp; &nbsp;
                <asp:Label ID="lblFerfarNoDisp" runat="server" Text="निवडलेला फेरफार क्रमांक :" Visible="false"></asp:Label>
                &nbsp;&nbsp;<asp:Label ID="lblFerfarNo" runat="server" Text=""></asp:Label>
                &nbsp;&nbsp;<asp:Button ID="btnCancel" runat="server" CssClass="form_lbl" OnClick="btnCancel_Click" Text="रद्द करा" ToolTip="रद्द करण्यासाठी येथे क्लिक करा." />
                &nbsp;&nbsp;
                <asp:Button ID="btnConfirm" runat="server" CssClass="form_lbl" Enabled="False" OnClick="btnConfirm_Click" Text="काम संपल्याची घोषणा करणे" ToolTip="काम संपल्याची घोषणा करणे करण्यासाठी येथे क्लिक करा." />
            </div>
        </asp:Panel>
    </div>
    <br />


    <asp:Panel ID="pnlFerfarNoSearch" runat="server" Height="150px" ScrollBars="Auto">
        <asp:GridView ID="gdvFerfarNoSearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
            CssClass="grid"
            BorderStyle="None" BorderWidth="1px" CellSpacing="3" OnSelectedIndexChanged="gdvFerfarNoSearch_SelectedIndexChanged">
            <FooterStyle />
            <RowStyle />
            <PagerStyle VerticalAlign="Top" />
            <SelectedRowStyle />
            <HeaderStyle VerticalAlign="Top" />
            <Columns>
                <asp:TemplateField>
                    <HeaderTemplate>
                        <asp:Label ID="lblnivda" runat="server" CssClass="form_lbl" Text="निवडा"></asp:Label>
                        &nbsp;<asp:CheckBox ID="chkeffect" runat="server" AutoPostBack="True" OnCheckedChanged="chkeffect_CheckedChanged" ToolTip="फेरफार क्रमांक समोरील  सहभाग  घेणारे सर्व सर्वे क्रमांक निवडण्यासाठी  येथे निवडा करा." />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <center>
                            <asp:CheckBox ID="chkselect" runat="server" AutoPostBack="True" OnCheckedChanged="chkselect_CheckedChanged" ToolTip="<%# ((GridViewRow)Container).RowIndex %>" />
                        </center>
                    </ItemTemplate>
                    <ItemStyle Width="6%" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="फेरफार क्रमांक">
                    <ItemTemplate>
                        <asp:Label ID="lblMutNo" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblOtherRightsCode" runat="server" Enabled="true" Text='<%# Eval("other_rights_code") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblOtherRightsSubCode" runat="server" Enabled="true" Text='<%# Eval("other_rights_sub_code") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField  HeaderText="इतर अधिकाराचा प्रकार">
                    <ItemTemplate>
                        <asp:Label ID="lblOtherRightsName" runat="server" Enabled="true" Text='<%# Eval("other_rights_name") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="इतर अधिकाराचा उपप्रकार">
                    <ItemTemplate>
                        <asp:Label ID="lblOtherRightsSubName" runat="server" Enabled="true" Text='<%# Eval("other_rights_sub_name") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>

            </Columns>
            <FooterStyle CssClass="gridfooter" />
            <PagerStyle CssClass="gridpager" />
            <SelectedRowStyle CssClass="gridselectdrow" />
            <HeaderStyle CssClass="gridheader" />
            <RowStyle CssClass="gridrow" />
        </asp:GridView>
    </asp:Panel>
    <br />
    <center>
        <asp:Button ID="btnAdd" runat="server" Text="" CssClass="form_lbl" OnClick="btnAdd_Click" Enabled="False"  Visible="false"/>
    </center>
    <br />
    <asp:Panel ID="pnlgdvOtherRightsNew" runat="server" Height="150px" ScrollBars="Auto">
        <asp:GridView ID="gdvOtherRightsNew" runat="server" AutoGenerateColumns="False" CellPadding="1"
            CssClass="grid"
            BorderStyle="None" BorderWidth="1px" CellSpacing="3">
            <FooterStyle />
            <RowStyle />
            <PagerStyle VerticalAlign="Top" />
            <SelectedRowStyle />
            <HeaderStyle VerticalAlign="Top" />
            <Columns>
                <asp:TemplateField>
                    <HeaderTemplate>
                        <asp:Label ID="lblnivdanew" runat="server" CssClass="form_lbl" Text="निवडा"></asp:Label>
                        &nbsp;<asp:CheckBox ID="chkeffectnew" runat="server" AutoPostBack="True" OnCheckedChanged="chkeffectnew_CheckedChanged" ToolTip="फेरफार क्रमांक समोरील  सहभाग  घेणारे सर्व सर्वे क्रमांक निवडण्यासाठी  येथे निवडा करा." />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <center>
                            <asp:CheckBox ID="chkselectnew" runat="server" AutoPostBack="True" OnCheckedChanged="chkselectnew_CheckedChanged" ToolTip="<%# ((GridViewRow)Container).RowIndex %>" />
                        </center>
                    </ItemTemplate>
                    <ItemStyle Width="6%" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="फेरफार क्रमांक">
                    <ItemTemplate>
                        <asp:Label ID="lblMutNoNew" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblOtherRightsCodeNew" runat="server" Enabled="true" Text='<%# Eval("other_rights_code") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblOtherRightsSubCodeNew" runat="server" Enabled="true" Text='<%# Eval("other_rights_sub_code") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="इतर अधिकाराचा प्रकार">
                    <ItemTemplate>
                        <asp:Label ID="lblOtherRightsNameNew" runat="server" Enabled="true" Text='<%# Eval("other_rights_name") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="इतर अधिकाराचा उपप्रकार">
                    <ItemTemplate>
                        <asp:Label ID="lblOtherRightsSubNameNEw" runat="server" Enabled="true" Text='<%# Eval("other_rights_sub_name") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblpin" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblpin1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblpin2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblpin3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblpin4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblpin5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblpin6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblpin7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblpin8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                    <ItemTemplate>
                        <asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText=" तपशील">
                    <ItemTemplate>
                        <asp:Label ID="lbltenantNameNew" runat="server" Enabled="true" Text='<%# Eval("tenant_name") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>
            </Columns>
            <FooterStyle CssClass="gridfooter" />
            <PagerStyle CssClass="gridpager" />
            <SelectedRowStyle CssClass="gridselectdrow" />
            <HeaderStyle CssClass="gridheader" />
            <RowStyle CssClass="gridrow" />
        </asp:GridView>
    </asp:Panel>
    <br />
    <div>
    <center>
         <asp:Label ID="lblnewor" runat="server" Enabled="true" CssClass="form_lbl" Text="इतर अधिकाराचा प्रकार (नवीन )" font-family= "Sakal Marathi" Font-Size="Medium" Visible="false"></asp:Label>
         &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:DropDownList ID="ddlnew_orcode" runat="server" font-family= "Sakal Marathi" Font-Size="Medium" AutoPostBack="true" Enabled="False" OnSelectedIndexChanged="ddlnew_orcode_SelectedIndexChanged" Visible="false"></asp:DropDownList>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="lblneworsub" runat="server" Enabled="true" CssClass="form_lbl" Text="इतर अधिकाराचा उपप्रकार (नवीन )" font-family= "Sakal Marathi" Font-Size="Medium" Visible="false"></asp:Label>
         &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:DropDownList ID="ddlnew_orsubcode" runat="server" font-family= "Sakal Marathi" Font-Size="Medium"  AutoPostBack="true" Enabled="False" Visible="false"></asp:DropDownList>
    </center>
        </div>
    <br /><br />
    <div>
                <center>
                    <asp:Label ID="lblChangeReason" runat="server" Text="इतर अधिकाराचा प्रकार बदलण्याचे कारण. " Font-Names="Sakal Marathi" Font-Size="Medium" BackColor="#CC66FF" Visible="False"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtReason" runat="server" Height="50px" TextMode="MultiLine" Width="992px" Enabled="False" Visible="False" Font-Names="Sakal Marathi" Font-Size="Medium"></asp:TextBox></center>
            </div>
    <br />
    <center>
        <asp:Button ID="btnSave" runat="server" Text="साठवा"
            CssClass="form_lbl" ToolTip="साठवा करण्यासाठी येथे क्लिक करा." Enabled="False" OnClick="btnSave_Click" Visible="false"></asp:Button>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    </center>
    <br />
</asp:Content>

