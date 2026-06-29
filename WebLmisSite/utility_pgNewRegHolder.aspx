<%@ Page Title="" Language="C#" MasterPageFile="~/newmasterweblmis.master" AutoEventWireup="true" Async="true"  CodeFile="utility_pgNewRegHolder.aspx.cs" Inherits="pgNewRegHolder" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:GridView ID="grdSellerPartDef" runat="server" AutoGenerateColumns="False" CellPadding="1"
                                            CssClass="grid" BorderStyle="None" BorderWidth="1px" CellSpacing="3">
                                            <Columns>
                                                <asp:TemplateField HeaderText="नवीन ग्रुप तयार करणे">
                                                    <ItemTemplate>
                                                        <center>
                                                            <asp:RadioButton ID="rdbSellerPartDef" AutoPostBack="true"
                                                                runat="server" OnCheckedChanged="rdbSellerPartDef_CheckedChanged" />
                                                        </center>
                                                    </ItemTemplate>                                                  
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="निवडा">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSellerPartDef" AutoPostBack="true" 
                                                            runat="server" OnCheckedChanged="chkSellerPartDef_CheckedChanged" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>                                                
                                                <asp:TemplateField HeaderText="सर्वे क्रमांक" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                                                            CssClass="form_lbl"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>                                                
                                                <asp:TemplateField HeaderText="प्रथम नांव">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblfname" runat="server" Enabled="true" Text='<%# Eval("firstname") %>'
                                                            CssClass="form_lbl"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="वडील / पतीचे नांव">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblmname" runat="server" Enabled="true" Text='<%# Eval("middlename") %>'
                                                            CssClass="form_lbl"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="आडनांव">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_lname" runat="server" Enabled="true" Text='<%# Eval("surname") %>'
                                                            CssClass="form_lbl"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>    
                                                
                                                <asp:TemplateField HeaderText="ख़ाता प्रकार.">
                                                    <ItemTemplate>
                                                        <center>
                                                            <asp:Label ID="lblColumn2" runat="server" Visible="true" Enabled="true" Text='<%# Eval("buyer_khata_type") %>'></asp:Label>
                                                            <asp:DropDownList ID="grd2text2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dropselectedchange"
                                                                AppendDataBoundItems="True" Visible="true" CssClass="form_drptxt">
                                                                <asp:ListItem>---निवडा--</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </center>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField>  
                                                
                                                <asp:TemplateField HeaderText="खाता क्रमांक">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="lblkhatano" runat="server" Enabled="false" Text='<%# Eval("khata_no") %>'></asp:TextBox>

                                                        <asp:RegularExpressionValidator ID="reKhata" runat="server" ErrorMessage="कृपया, योग्य खाता क्रमांक भरा." ControlToValidate="lblkhatano" 
                                                           CssClass="form_lbl_red_s" Display="Dynamic" ValidationExpression="^[0-9]+$" ></asp:RegularExpressionValidator>
                                                    </ItemTemplate>
                                                </asp:TemplateField>  
                                                <asp:TemplateField HeaderText="देणाऱ्याचा खाता क्रमांक" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblseller_khata_no" runat="server" Enabled="true" Text='<%# Eval("seller_khata_no") %>'
                                                            CssClass="form_lbl"></asp:Label>

<%--                                                          <asp:DropDownList ID="ddl_khata_no" runat="server" AutoPostBack="true" AppendDataBoundItems="True" Visible="true" CssClass="form_drptxt">
                                                                <asp:ListItem>---निवडा--</asp:ListItem>
                                                            </asp:DropDownList>--%>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField> 
                                                <asp:TemplateField HeaderText="खाता प्रकार" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblkhata_type" runat="server" Visible="false" Enabled="true" Text='<%# Eval("khata_type_No") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField> 
                                                <asp:TemplateField HeaderText="documentnumer" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldocumentnumer" runat="server" Visible="false" Enabled="true" Text='<%# Eval("documentnumber") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="docyear" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldocyear" runat="server" Visible="false" Enabled="true" Text='<%# Eval("docyear") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField> 
                                                <asp:TemplateField HeaderText="censuscode" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblcensuscodee" runat="server" Visible="false" Enabled="true" Text='<%# Eval("censuscode") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField> 
                                                <asp:TemplateField HeaderText="mutationno" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblmutationno" runat="server" Visible="false" Enabled="true" Text='<%# Eval("mutationno") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField>  
                                                <asp:TemplateField HeaderText="partytype" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpartytype" runat="server" Visible="false" Enabled="true" Text='<%# Eval("partytype") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField> 
                                                <asp:TemplateField HeaderText="nave_area" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblnave_area" runat="server" Visible="false" Enabled="true" Text='<%# Eval("nave_area") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField>                                               
                                                <asp:TemplateField HeaderText="vikri_area" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblvikri_area" runat="server" Visible="false" Enabled="true" Text='<%# Eval("vikri_area") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="seller_fname" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblseller_fname" runat="server" Visible="false" Enabled="true" Text='<%# Eval("seller_fname") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="seller_mname" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblseller_mname" runat="server" Visible="false" Enabled="true" Text='<%# Eval("seller_mname") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="seller_lname" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblseller_lname" runat="server" Visible="false" Enabled="true" Text='<%# Eval("seller_lname") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="seller_topan_name" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblseller_topan_name" runat="server" Visible="false" Enabled="true" Text='<%# Eval("seller_topan_name") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField>      
                                                <asp:TemplateField HeaderText="nave_pot" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblnave_pot" runat="server" Visible="false" Enabled="true" Text='<%# Eval("nave_pot") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                    </asp:TemplateField>  
                                                <asp:TemplateField HeaderText="vikri_pot" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblvikri_pot" runat="server" Visible="false" Enabled="true" Text='<%# Eval("vikri_pot") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField>     
                                                <asp:TemplateField HeaderText="seller_temp_khata_no" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblseller_temp_khata_no" runat="server" Visible="false" Enabled="true" Text='<%# Eval("seller_temp_khata_no") %>'></asp:Label>                                                           
                                                    </ItemTemplate>
                                                    <ItemStyle Width="25%" />
                                                </asp:TemplateField>                                                                              
                                            </Columns>
                                            <FooterStyle CssClass="gridfooter" />
                                            <PagerStyle CssClass="gridpager" VerticalAlign="Top" />
                                            <SelectedRowStyle CssClass="gridselectdrow" />
                                            <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                                            <RowStyle CssClass="gridrow" />
                                        </asp:GridView>
    <div>

    </div>
    <div>   
        <center>
            <asp:button id="btnsave" runat="server" text="साठवा" onclick="btnsave_Click" CssClass="form_lbl" Enabled="False"/>
        </center>
    </div>
    <div>   
        <center>
            <asp:Label ID="lblmsg" runat="server" ForeColor="#FF3300" Visible="False"></asp:Label>
        </center>
    </div>

    <asp:HiddenField ID="hfSellerPartDefKno" runat="server" />
</asp:Content>

