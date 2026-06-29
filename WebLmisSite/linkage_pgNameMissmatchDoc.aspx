<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="linkage_pgNameMissmatchDoc.aspx.cs" Inherits="pgNameMissmatchDoc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">

        function DeleteConfirm() {
            var Ans = confirm("हा दस्त रद्द करावयाचा आहे का?");
            if (Ans) {
                return true;
            }
            else {
                return false;
            }
        }

        function CheckAllEmp(Checkbox) {
            var GridVwHeaderChckbox = document.getElementById("<%=gvDocument.ClientID %>");
            for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = Checkbox.checked;
            }
        }
    </script>

    <div id="Div1" class="container_upper">
        <marquee direction="left" scrollamount="5" loop="true" width="100%" onmouseover="this.stop();" onmouseout="this.start();">
<asp:Label id="lblMarquee" runat="server" Text="या दस्ताची माहिती पुढे फेरफार कक्ष यांच्याकडे फेरफार नोंद घेण्यासाठी व पुढे ग्राम महसूल अधिकारी /मंडळ अधिकारी   स्तरावर फेरफारमध्ये ७१२ वरील व सहदुय्यम निबंधक कडील नावामध्ये फरक असल्यामुळे प्रमाणित होणार नाही तथापि हा दस्त रद्द करणे उपयुक्त ठरेल." ForeColor="Green" Font-Bold="True" Font-Names="Sakal Marathi"></asp:Label></marquee>
    </div>
      <div class="row" align='center'>
    <table>
        <tr>
            <td>
                 <%--<asp:Panel ID="pnlSelectRegDoc" runat="server">--%>
                <div class="row" align='center'>
                    <asp:Label ID="lblsrodocinfo" runat="server" Text="सहदुय्यम निबंधकाकडे नोंदणी झालेले दस्तावरील देणाऱ्याची माहिती"
                        CssClass="form_lbl_color_underline"></asp:Label>
                </div>
                <div class="clear_br">
                </div>
                <%--<asp:Panel ID="pnlTransaction" runat="server" CssClass="LRpnl" Width="100%" ScrollBars="Auto"
                        Height="301px">--%>
                <asp:GridView ID="gvDocument" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    CellSpacing="1" PageSize="15" ShowFooter="True" TabIndex="2" CssClass="grid" HorizontalAlign="Center">
                    <PagerSettings LastPageText="Last" />
                    <Columns>
                        <asp:TemplateField HeaderText="निवडा">
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkboxheader" onclick="CheckAllEmp(this);" runat="server"  AutoPostBack="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkdoc" AutoPostBack="true" runat="server" OnCheckedChanged="chkdoc_CheckedChanged" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सह्दुयम्म निबंधकांचे नाव">
                            <ItemTemplate>
                                <asp:Label ID="lblvillagename" runat="server" Text='<%# Bind("sroname") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="दस्त क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lbldoc" runat="server" Text='<%# Bind("documentnumber") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="दस्त वर्ष">
                            <ItemTemplate>
                                <asp:Label ID="lbldocyrs" runat="server" Text='<%# Bind("docyear") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्वे क्रं.">
                            <ItemTemplate>
                                <asp:Label ID="lblsurveyno" runat="server" Text='<%# Bind("surveyno") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                           <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblUniqueDocNo" runat="server" Text='<%# Bind("uniquedocnumber") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                          <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblSroCode" runat="server" Text='<%# Bind("loginid") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                       
                    </Columns>
                   <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" HorizontalAlign="Center" />
                </asp:GridView>
                <%-- </asp:Panel>--%>
                <br />
                 <%--</asp:Panel>--%>
            </td>
        </tr>
        <tr>
            <td>
                <center>
                    <asp:Button runat="server" Text="माहिती साठवा" ID="btnSave" OnClick="btnSave_Click" />
                </center>
            </td>
        </tr>
        <tr>
            <td>
                <center>
                    <asp:Label ID="lblmsg" runat="server" Text="lblmsg" Visible="False" ForeColor="Red"></asp:Label>
                </center>
            </td>
        </tr>

        <asp:HiddenField ID="hfvillageccode" runat="server" />
        <asp:HiddenField ID="hfTalukaCode" runat="server" />
        <asp:HiddenField ID="hfDatabaseName" runat="server" />
        <asp:HiddenField ID="hfschemaname" runat="server" />
        <asp:HiddenField ID="hfDistrictCode" runat="server" />
    </table>
           </div>
</asp:Content>

