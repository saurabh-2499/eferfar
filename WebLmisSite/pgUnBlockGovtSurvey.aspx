<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="pgUnBlockGovtSurvey.aspx.cs" Inherits="pgUnBlockGovtSurvey" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <center>
                <br />
        <div class="clear_br"></div>

    <div class="row">
                <div class="col-md-4">
                </div>
                <div class="col-md-1" style="left: 0px; top: 0px">
                    <asp:Label ID="Label1" runat="server" Font-Names="Sakal Marathi" Text="गाव निवडा :"
                        Width="117px" Font-Bold="True"></asp:Label></div>
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlvillage" runat="server" AutoPostBack="True" Font-Names="Sakal Marathi"
                        Style="background-color: transparent; color: Black;"  OnSelectedIndexChanged="ddlvillage_SelectedIndexChanged"
                        CssClass="dropdown">
                    </asp:DropDownList></div>
                <div class="col-md-4">
                    <asp:Label ID="lblVilage_name" runat="server" Font-Names="Sakal Marathi" Width="117px"
                        Font-Bold="True" BackColor="Transparent" ForeColor="Indigo"></asp:Label></div>
            </div>
            <br />
    <asp:Panel ID="pnlgovtsurvey" Visible="false" runat="server">
           <div class="row">

          <div class="col-md-12">
                    <center>
                    <asp:GridView id="dgvBlockGovtSurvey" tabIndex="2" runat="server" CssClass="grid_dark" BackColor="#DAE5F4" OnRowCommand="dgvBlockGovtSurvey_RowCommand" OnPageIndexChanging="dgvBlockGovtSurvey_PageIndexChanging" AllowPaging="True"  AutoGenerateColumns="False">
                        <PagerSettings FirstPageText="First" LastPageText="Last"  />
                        <Columns>
                            <asp:TemplateField HeaderText="निवडा" >
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="chkSelect" Visible="true" OnCheckedChanged="chkSelect_CheckedChanged" AutoPostBack="True"  />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्वे क्रमांक ">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_no" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="खाता क्रमांक">
                                <ItemTemplate>
                                    <asp:Label ID="lblkhata_no" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                                                       
                             <asp:TemplateField HeaderText="खातेदाराचे नाव">
                                <ItemTemplate>
                                    <asp:Label ID="lblkhatedar_name" runat="server" Text='<%# Bind("khatedar_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="खातेदाराचे नाव1" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblkhatedar_name1" Visible="false" runat="server" Text='<%# Bind("khatedar_name1") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                             
                            <asp:TemplateField HeaderText="pin" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin" runat="server" Visible="false" Text='<%# Bind("pin") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>   
                            

                            <asp:TemplateField HeaderText="pin1" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin1" runat="server" Visible="false" Text='<%# Bind("pin1") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin2" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin2" runat="server" Visible="false" Text='<%# Bind("pin2") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                                  
                            <asp:TemplateField HeaderText="pin3" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin3" runat="server" Visible="false" Text='<%# Bind("pin3") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin4" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin4" runat="server" Visible="false" Text='<%# Bind("pin4") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin5" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin5" runat="server" Visible="false" Text='<%# Bind("pin5") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin6" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin6" runat="server" Visible="false" Text='<%# Bind("pin6") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin7" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin7" runat="server" Visible="false" Text='<%# Bind("pin7") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="pin8" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin8" runat="server" Visible="false" Text='<%# Bind("pin8") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                                        
                        </Columns>
                        <FooterStyle CssClass="gridfooter"  />
                        <PagerStyle CssClass="gridpager"  />
                        <SelectedRowStyle CssClass="gridselectdrow"  />
                        <HeaderStyle CssClass="gridheader"  />
                        <RowStyle CssClass="gridrow"  />
                        <AlternatingRowStyle BackColor="#B8D1F3"  />
                    </asp:GridView>
                    </center>
                    </div>
                      <br /></div>

                <br />
        <div class="clear_br"></div>
        <div class="row">

             <div class="col-md-2">
                 </div>
            <div class="col-md-10">
                
             &nbsp;<asp:Label ID="lbl" runat="server" CssClass="form_lbl_red_s" Text="*" visible="true"></asp:Label>&nbsp;अर्ज/आदेश अपलोड करणे &nbsp;&nbsp;&nbsp;
                  <asp:FileUpload ID="fu1" CssClass="form_lbl" runat="server" Width="261px" Enabled="False" ToolTip="जी फाइल आपणास अपलोड  करायची आहे ,  ती ब्राउज करण्यासाठी येथे क्लिक करावे." /> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
             
                   
                
            </div>
           
        </div>
          <div class="clear_br"></div>
        <div class="row">
            <div class="col-md-2">
                 </div>
            <div class="col-md-10">                
             &nbsp;<asp:Label ID="Label2" runat="server" CssClass="form_lbl_red_s" Text="*" visible="true"></asp:Label>शेरा     
           
                        
                  <asp:TextBox ID="txtremark"  TextMode="MultiLine" Height="100"   width="450" runat="server"></asp:TextBox>   
                <asp:RegularExpressionValidator Display = "Dynamic" ControlToValidate = "txtremark" ID="RegularExpressionValidator2" ValidationExpression = "^[\s\S]{20,}$" runat="server" ErrorMessage="Minimum 20 characters required."></asp:RegularExpressionValidator>          
                  </div>
           
        </div>
         <div class="clear_br"></div>
        <div class="row">
            <div class="col-md-12">
                <center>
                    <asp:Button ID="btnsave" runat="server" Text="साठवा" OnClick="btnsave_Click" />
                </center>
            </div>
        </div>
            </asp:Panel>
        </center>
</asp:Content>

