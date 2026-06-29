<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="utility_pgLastWarasNondNoUpdate.aspx.cs" Inherits="pgLastMutUpdate" Title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" language="javascript">
       
       function isNumberKey(evt)
       {
       var charCode = (evt.which) ? evt.which : event.keyCode
          if (charCode != 46 && charCode > 31 
            && (charCode < 48 || charCode > 57))
             alert(" माहिती अंकात भरा...!!!! ");
             return false;
 
          return true;
        }
        function validatenumerics(key)
 {
           //getting key code of pressed key
           var keycode = (key.which) ? key.which : key.keyCode;
           //comparing pressed keycodes

           if (keycode > 31 && (keycode < 48 || keycode > 57)) {
               alert(" माहिती अंकात भरा...!!!! ");
               return false;
           }
           else return true;
 }
        
       </script>
       
       
       <script type="text/javascript">
            function showmessage()
            {
                var r = confirm("शेवटचा हस्तलिखित वारस नोंदवही क्रमांक एकदाच अद्यावत करता येईल. कृपया, याची नोंद घ्यावी. शेवटचा हस्तलिखित वारस नोंदवही क्रमांक अद्यावत करावयाचा आहे का?");
                 if (r == true)
                  {
                     document.getElementById("<%=flag.ClientID%>").value = "1";
                  }
                 else
                  {
                    document.getElementById("<%=flag.ClientID%>").value = "0";
                  }
            }
    </script>

    <asp:HiddenField ID="flag" runat="server" />
    <asp:Panel ID="Panel1" runat="server" Height="100%" Width="100%"><center>
        &nbsp;</center>
        <center>
            &nbsp;</center>
        <center>
            <asp:Panel ID="pnl_mutUpdate" runat="server" BorderColor="Black" BorderStyle="Solid" BorderWidth="2"
                Height="320px" Width="80%">
                <table width="100%">
                    <tr>
                        <td style="width: 100px">
                        </td>
                        <td style="width: 37px">
                        </td>
                        <td style="width: 100px">
                        </td>
                        <td style="width: 100px">
                        </td>
                        <td style="width: 138px">
                        </td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px; height: 21px">
                        </td>
                        <td style="width: 37px; height: 21px">
                        </td>
                        <td style="width: 100px; height: 21px; text-align: left">
                            <br />
                            <asp:Label ID="lbl_villName" runat="server" Font-Bold="True" Font-Size="Medium" Height="46px"
                                Text="गावाचे नाव" Width="220px"></asp:Label><br />
                        </td>
                        <td style="width: 100px; height: 21px">
                            <asp:Label ID="lb_dispVillName" runat="server"></asp:Label></td>
                        <td style="width: 138px; height: 21px">
                        </td>
                        <td style="width: 100px; height: 21px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px; height: 21px">
                        </td>
                        <td style="width: 37px; height: 21px">
                        </td>
                        <td style="width: 100px; height: 21px; text-align: left">
                            <br />
                            <asp:Label ID="lbl_ccode" runat="server" Font-Bold="True" Font-Size="Medium" Height="44px"
                                Text="सेन्सस  कोड " Width="131px"></asp:Label><br />
                        </td>
                        <td style="width: 100px; height: 21px; text-align: left">
                            <asp:Label ID="vill_ccode" runat="server"></asp:Label></td>
                        <td style="width: 138px; height: 21px">
                        </td>
                        <td style="width: 100px; height: 21px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px; height: 21px">
                        </td>
                        <td style="width: 37px; height: 21px">
                        </td>
                        <td style="width: 100px; height: 21px; text-align: left">
                            <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Size="Medium" Height="41px"
                                Text="हस्तलिखित नोंदवहीतील वापरातला शेवटचा वारस नोंदवही क्रमांक भरा" Width="476px"></asp:Label></td>
                        <td style="width: 100px; height: 21px; text-align: left">
                            <asp:TextBox ID="txtMut_no1" runat="server" Font-Bold="True" Font-Size="Medium" onkeypress="return validatenumerics(event); "
                                Width="128px"></asp:TextBox></td>
                        <td style="width: 138px; height: 21px">
                        </td>
                        <td style="width: 100px; height: 21px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px">
                        </td>
                        <td style="width: 37px">
                        </td>
                        <td style="width: 100px; text-align: left">
                            <br />
                            <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="Medium" Height="41px"
                                Text="हस्तलिखित नोंदवहीतील वापरातला शेवटचा वारस नोंदवही क्रमांक भरा / खात्री करा" Width="554px"></asp:Label><br />
                        </td>
                        <td style="width: 100px; text-align: left;">
                            <asp:TextBox ID="txt_mutno" runat="server" onkeypress="return validatenumerics(event); " Font-Bold="True" Font-Size="Medium" Width="130px"></asp:TextBox></td>
                        <td style="width: 138px; text-align: left">
                            <asp:Button ID="btn_EditUpdate" runat="server" OnClick="btn_EditUpdate_Click" Text="संपादन करा"
                                Width="58px" /><asp:Button ID="btn_save" runat="server" OnClick="btn_save_Click" OnClientClick="showmessage()"
                                    Text="साठवा" Visible="False" Width="52px" /></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px; height: 23px;">
                        </td>
                        <td colspan="4" style="height: 23px">
                            <asp:Label ID="lbl_message" runat="server"></asp:Label></td>
                        <td style="width: 100px; height: 23px;">
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            &nbsp;</center>
        <center>
            <asp:Button ID="btnsave" runat="server" Text="साठवा " OnClick="btnsave_Click" Visible="False" />
        <asp:GridView ID="datagirdvillage" runat="server" AutoGenerateColumns="False" 
            CssClass="grid" OnRowCancelingEdit="datagirdvillage_RowCancelingEdit"
            OnRowDeleting="datagirdvillage_RowDeleting" OnRowEditing="datagirdvillage_RowEditing"
            OnRowUpdating="datagirdvillage_RowUpdating" Visible="False">
            <Columns>
               <asp:TemplateField HeaderText="संपादन करा" meta:resourcekey="TemplateFieldResource1">
                    <EditItemTemplate>
                        <asp:LinkButton ID="linkSave" runat="server" CommandName="update" meta:resourcekey="linkSaveResource1">साठवा</asp:LinkButton>
                        <asp:LinkButton ID="linkCancel" runat="server" CommandName="Cancel" meta:resourcekey="linkCancelResource1">रद्द करा</asp:LinkButton>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:LinkButton ID="linkEdit" runat="server" CommandName="Edit" meta:resourcekey="linkEditResource1">संपादन करा</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="गावाचा कोड">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("ccode") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="गावाचे नाव">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("village_name") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="वारस नोंदवही क्रमांक">
                    <EditItemTemplate>
                        <asp:TextBox ID="txtmut" runat="server" Text='<%# Bind("waras_mut_no") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <edititemtemplate>
                                        <asp:TextBox ID="txtnewmut" runat="server" Text='<%# Bind("waras_mut_no") %>'></asp:TextBox>
                                    </edititemtemplate>
                    </FooterTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblColumn2" runat="server" Text='<%# Bind("waras_mut_no") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
               <%-- <asp:TemplateField HeaderText="गटवारी">
                    <ItemTemplate>
                        <asp:Label ID="lblgatwari" runat="server" Text='<%# Bind("gutwari") %>'></asp:Label>
                         <asp:CheckBox ID="chkgatwari" runat="server" Enabled="true" Visible="true"  />
                                                    <asp:Label ID="Label39" runat="server" Text="गटवारी आहे का?"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="जि.प.दर">
                    <ItemTemplate>
                        <asp:Label ID="lbzp" runat="server" Text='<%# Bind("zp_rate") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ग्रा.पं.दर">
                    <ItemTemplate>
                        <asp:Label ID="lbvp" runat="server" Text='<%# Bind("vp_rate") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                <asp:BoundField DataField="flag" HeaderText="Flag" Visible="False" />
                <asp:CommandField ButtonType="Button" DeleteText="गाव प्रोसेसिंग" HeaderText="गाव प्रोसेसिंग"
                    ShowDeleteButton="True" Visible="False" />
            </Columns>
            <FooterStyle CssClass="gridfooter" />
            <PagerStyle CssClass="gridpager" />
            <SelectedRowStyle CssClass="gridselectdrow" />
            <HeaderStyle CssClass="gridheader" HorizontalAlign="Center" />
            <RowStyle CssClass="gridrow" />
        </asp:GridView>
            </center>
        <center>
            &nbsp;</center>
        <center>
            <asp:GridView ID="grd_mutnoupdate" runat="server" AutoGenerateColumns="False" OnRowEditing="grd_mutnoupdate_edit" OnRowUpdating="grd_mutnoupdate_update" OnRowCancelingEdit="grd_mutnoupdate_RowCancelingEdit" OnRowDeleting="grd_mutnoupdate_RowDeleting" Visible="False">
            <Columns>
               <asp:TemplateField HeaderText="संपादन करा" meta:resourcekey="TemplateFieldResource1">
                    <EditItemTemplate>
                        <asp:LinkButton ID="linkSave" runat="server" CommandName="update" meta:resourcekey="linkSaveResource1">साठवा</asp:LinkButton>
                        <asp:LinkButton ID="linkCancel" runat="server" CommandName="Cancel" meta:resourcekey="linkCancelResource1">रद्द करा</asp:LinkButton>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:LinkButton ID="linkEdit" runat="server" CommandName="Edit" meta:resourcekey="linkEditResource1">संपादन करा</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="गावाचा कोड">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("ccode") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="गावाचे नाव">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("village_name") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="वारस नोंदवही क्रमांक">
                    <EditItemTemplate>
                        <asp:TextBox ID="txtmut" runat="server" Text='<%# Bind("waras_mut_no") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <edititemtemplate>
                                        <asp:TextBox ID="txtnewmut" runat="server" Text='<%# Bind("waras_mut_no") %>'></asp:TextBox>
                                    </edititemtemplate>
                    </FooterTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblColumn2" runat="server" Text='<%# Bind("waras_mut_no") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%--<asp:TemplateField HeaderText="गटवारी">
                    <ItemTemplate>
                        <asp:Label ID="lblgatwari" runat="server" Text='<%# Bind("gutwari") %>'></asp:Label>
                        <asp:CheckBox ID="chkgatwari" runat="server" Enabled="true" Visible="true"  />
                                                    <asp:Label ID="Label39" runat="server" Text="गटवारी आहे का?"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="जि.प.दर">
                    <ItemTemplate>
                        <asp:Label ID="lbzp" runat="server" Text='<%# Bind("zp_rate") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ग्रा.पं.दर">
                    <ItemTemplate>
                        <asp:Label ID="lbvp" runat="server" Text='<%# Bind("vp_rate") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                <asp:BoundField DataField="flag" HeaderText="Flag" Visible="False" />
                <asp:CommandField ButtonType="Button" DeleteText="गाव प्रोसेसिंग" HeaderText="गाव प्रोसेसिंग"
                    ShowDeleteButton="True" Visible="False" />
            </Columns>
            </asp:GridView>
            &nbsp;&nbsp;&nbsp;</center>
        <center>
            &nbsp;</center>
        <center>
            &nbsp;</center>
        <center>
            &nbsp;</center>
    </asp:Panel>
</asp:Content>

