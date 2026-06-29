<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="PDE_frm_khatedar_profile.aspx.cs" Inherits="PDE_frm_khatedar_profile" %>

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
          </script>
     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>          
            *सदर माहिती खातेदारांनी भरली असून तलाठ्यांनी खातेदाराची पडताळणी करणे आवश्यक आहे.
         <asp:GridView ID="gdvPDEKhatedarInfo" runat="server" OnRowCommand="gdvCertify_RowCommand" AutoGenerateColumns="False"
              CellPadding="4" BorderWidth="1px" TabIndex="3" CssClass="grid">
                                    <Columns>
                                       <%-- <asp:TemplateField HeaderText="निवडा" meta:resourcekey="TemplateFieldResource1">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged"
                                                    onclick="CheckOne(this)" />
                                            </ItemTemplate>
                                        </asp:TemplateField>    --%>                                  

                                        <asp:TemplateField  Visible="false">
                                            <ItemTemplate >
                                                <asp:Label ID="lblid" runat="server" Text='<%# Eval("khatedar_id") %>' CssClass="form_lbl"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>                     
                                       
                                       <asp:TemplateField HeaderText="खातेदाराचे नाव " meta:resourcekey="TemplateFieldResource13">
                                            <ItemTemplate>
                                                <asp:Label ID="lblname" runat="server" Text='<%# Eval("khatedar_fullname") %>' CssClass="form_lbl"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                         <asp:TemplateField HeaderText="खाता क्र." >
                                            <ItemTemplate>
                                                <asp:Label ID="lblkhata_no" runat="server" Text='<%# Eval("khata_no") %>' CssClass="form_lbl"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="पत्ता" meta:resourcekey="TemplateFieldResource14">
                                            <ItemTemplate>
                                                <asp:Label ID="lbladdress" runat="server" Text='<%# Eval("address") %>' CssClass="form_lbl"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ई-मेल" meta:resourcekey="TemplateFieldResource15">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmut_mail" runat="server" Text='<%# Eval("khatedar_email") %>' CssClass="form_lbl"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="मोबाईल क्र." meta:resourcekey="TemplateFieldResource15">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmut_mo" runat="server" Text='<%# Eval("khatedar_mob") %>' CssClass="form_lbl"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField HeaderText="दस्तऐवज पहा" meta:resourcekey="TemplateFieldResource51">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnDocuments" runat="server" Text="दस्तऐवज पहा" Enabled="false" ForeColor="Blue" CommandName="ViewAttachments"
                                                    CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"  />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <%-- <asp:TemplateField HeaderText="साठवा" meta:resourcekey="TemplateFieldResource51">
                                            <ItemTemplate>
                                                <asp:Button ID="btnSave" runat="server" Text="साठवा" Enabled="false" CommandName="Save"
                                                    CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"  />
                                            </ItemTemplate>
                                        </asp:TemplateField>    --%>                                   
                                    </Columns>
                                    <FooterStyle CssClass="gridfooter" />
                                    <PagerStyle CssClass="gridpager" />
                                    <SelectedRowStyle CssClass="gridselectdrow" BackColor="#FF80FF" BorderColor="#400000" />
                                    <HeaderStyle CssClass="gridheader1" />
                                    <RowStyle CssClass="gridrow" />
                                </asp:GridView>
               </ContentTemplate>
              </asp:UpdatePanel>
</asp:Content>

