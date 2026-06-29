<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="utility_pgUploadObjectionDocuments.aspx.cs" Inherits="utility_pgUploadObjectionDocuments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript">
        function CheckOne(obj) {

            try {
                var grid = obj.parentNode.parentNode.parentNode;
                var inputs = grid.getElementsByTagName("input");
                for (var i = 0; i < inputs.length; i++) {
                    if (inputs[i].type == "checkbox") {
                        if (obj.checked && inputs[i] != obj && inputs[i].checked) {
                            inputs[i].checked = false;
                        }
                    }
                }

            }
            catch (e) {
                newwin.close();
                alert("An exception occurred !! Error name: " + e.name + ". Error message: " + e.message);

            }
        }      


                function CheckSign() {
                    try {
                        var certificte = new ActiveXObject("pdfSigner.Class1");
                        var c = certificte.certificate_token();
                        var pk = '<%= Session["pk"].ToString() %>';
                        if (c.split('#')[0] == pk) {
                            // alert("You can continue.....");
                        }
                        else {
                            alert('तुम्ही चुकीची डिजिटल सिग्नेचर वापरात आहात..');
                            window.location = window.location.protocol + '//' + window.location.hostname + '/eferfar2beta/logout.aspx';
                            return false;
                        }
                    }
                    catch (ex) {
                        alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
                        window.location = window.location.protocol + '//' + window.location.hostname + '/eferfar2beta/logout.aspx';
                        return false;
                    }
                    return true;
                }



                // -->
                //

            </script>
    <table align="center" style="width: 100%; float: right">
        <tr>
           
            <td style="width: 252px" align="right"><asp:Label ID="lblVillage" Visible="false" Text="गावं निवडा" runat="server" CssClass="form_lbl" ></asp:Label></td>
            <td style="width: 252px"><asp:DropDownList ID="ddlvillage" runat="server" AutoPostBack="true" Visible="false" Font-Names="Sakal marathi" OnSelectedIndexChanged="ddlvillage_SelectedIndexChanged"></asp:DropDownList>
                   </td>
            <td colspan="2">
                <asp:Label ID="lblmsg" runat="server" CssClass="form_lbl" Font-Bold="True" Font-Size="Large"></asp:Label>
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 252px">&nbsp;</td>
            <td style="width: 252px">&nbsp;</td>
            <td style="width: 263px">
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 252px" align="right">
                <asp:Label ID="Label5" runat="server" CssClass="form_lbl" Text="फेरफार क्रमांक "></asp:Label>
            </td>
            <td style="width: 252px">
                <asp:DropDownList ID="ddlmut_no" runat="server"  CssClass="form_lbl" OnSelectedIndexChanged="ddlmut_no_SelectedIndexChanged" AutoPostBack="True">
                </asp:DropDownList>
            </td>
            <td style="width: 263px">
                <asp:FileUpload ID="fu1" CssClass="form_lbl" runat="server" Width="236px" />
            </td>
            <td>
                <asp:Button ID="btnUpload" runat="server" CssClass="form_lbl" Text="Upload" OnClick="btnUpload_Click" Height="52px" />
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 252px">&nbsp;</td>
            <td style="width: 252px">&nbsp;</td>
            <td style="width: 263px">&nbsp;</td>
            <td>
                &nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 252px">&nbsp;</td>
            <td style="width: 252px" colspan="2">&nbsp;
                <asp:GridView ID="grd1" runat="server" CssClass="grid" AutoGenerateColumns="False" OnSelectedIndexChanged="grd1_SelectedIndexChanged">
                    <Columns>
                    
                        <asp:TemplateField HeaderText="निवडा" meta:resourcekey="TemplateFieldResource1">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged"
                                                    onclick="CheckOne(this)" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                     <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource12">

                                            <ItemTemplate>
                                                <asp:Label ID="lbldistcode" runat="server" Text='<%# Eval("dist_code") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                         <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource12">
                                            <ItemTemplate>
                                                <asp:Label ID="lbltalukacode" runat="server" Text='<%# Eval("taluka_code") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource12">
                                            <ItemTemplate>
                                                <asp:Label ID="lblccode" runat="server" Text='<%# Eval("ccode") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                           <asp:TemplateField  HeaderText="फेरफार क्रमांक">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmutno" runat="server" Text='<%# Eval("mut_no") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                         <asp:TemplateField  HeaderText="Document">
                                            <ItemTemplate>
                                                 <asp:Label ID="lblfilename" runat="server" Text='<%# Eval("file_name") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>                                             
                                            </ItemTemplate>
                                        </asp:TemplateField>
                          <asp:TemplateField  HeaderText="अधिकाऱ्याचे पदनाम">
                                            <ItemTemplate>
                                                 <asp:Label ID="lbluserType" runat="server" Text='<%# Eval("usertype") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>                                             
                                            </ItemTemplate>
                                        </asp:TemplateField>
                        <asp:CommandField SelectText="Remove" ShowSelectButton="True" />
                    </Columns>
                     <FooterStyle CssClass="gridfooter" />
                                    <PagerStyle CssClass="gridpager" />
                                    <SelectedRowStyle CssClass="gridselectdrow" BackColor="#FF80FF" BorderColor="#400000" />
                                    <HeaderStyle CssClass="gridheader1" />
                                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td align="center" colspan="7">
                &nbsp;</td>
        </tr>
        </table>
</asp:Content>

