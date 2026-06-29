<%@ Page Title="" Language="C#" MasterPageFile="~/Copy of InnerMaster.master" AutoEventWireup="true"  CodeFile="repo_pgShowPreview.aspx.cs" Inherits="repo_pgShowPreview" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <br />
            <div style="text-align: center;">
                <center>
                   <%-- <asp:Panel ID="PanelDocEntry" runat="server" Width="85%" >
                    <div>
                        <asp:Label ID="lblsroname" runat="server" Text="दु.निबंधक निवडा" Font-Names="Sakal marathi" Font-Bold="true" BackColor="#cc99ff" Visible="false"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:DropDownList ID="ddlsrolist" runat="server" AutoPostBack="true" Visible="false" Font-Names="Sakal marathi" OnSelectedIndexChanged="ddlsrolist_SelectedIndexChanged"></asp:DropDownList>
                       
                         <asp:Label ID="lbldocyear" runat="server" Text="दस्ताचे वर्ष" Font-Names="Sakal marathi" Font-Bold="true" BackColor="#cc99ff" Visible="false" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:TextBox ID="txtdocyear" runat="server" Font-Names="Sakal marathi" Visible="false" ></asp:TextBox>
                         
                         <asp:Label ID="lbldocno" runat="server" Text="दस्ताचा क्रमांक" Font-Names="Sakal marathi" Font-Bold="true" BackColor="#cc99ff" Visible="false"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:TextBox ID="txtdocno" runat="server" Font-Names="Sakal marathi" Visible="false" ></asp:TextBox>
                        </div>
                          <br /> <br /> <br />
                         <div>
                             <asp:Button ID="btnIndex2" runat="server" Text="पूर्वावलोकन पहा" OnClick="btnIndex2_Click" />
                            
                         </div>
                        </asp:Panel>--%>
                  
                <asp:Panel ID="PanelviewDoc" runat="server" Width="85%" >
                    <div>
                        <asp:Label ID="lblVillageName" runat="server" Text="गावं निवडा" Font-Names="Sakal marathi" Font-Bold="true" BackColor="#cc99ff" Visible="false"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:DropDownList ID="ddlvillage" runat="server" AutoPostBack="true" Visible="false" Font-Names="Sakal marathi" OnSelectedIndexChanged="ddlvillage_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <br /> <br /> <br />
                     <div>
                    <asp:GridView ID="grdviewDoc" runat="server" AutoGenerateColumns="False"  CssClass="grid" PageSize="10"  OnRowCommand="grdviewDoc_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="फेरफार क्रमांक">                               
                                <ItemTemplate><asp:Label ID ="lblmut_no" runat="server" Text='<%#Eval("mut_no") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="फेरफार प्रकार">                               
                                <ItemTemplate><asp:Label ID ="lblmut_name" runat="server" Text='<%#Eval("mut_name") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="पिन">                               
                                <ItemTemplate><asp:Label ID ="lblpin" runat="server" Text='<%#Eval("pin") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="पिन १">                               
                                <ItemTemplate><asp:Label ID ="lblpin1" runat="server" Text='<%#Eval("pin1") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="पिन २">                               
                                <ItemTemplate><asp:Label ID ="lblpin2" runat="server" Text='<%#Eval("pin2") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="पिन ३">                               
                                <ItemTemplate><asp:Label ID ="lblpin3" runat="server" Text='<%#Eval("pin3") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="पिन ४">                               
                                <ItemTemplate><asp:Label ID ="lblpin4" runat="server" Text='<%#Eval("pin4") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="पिन ५">                               
                                <ItemTemplate><asp:Label ID ="lblpin5" runat="server" Text='<%#Eval("pin5") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="पिन ६">                               
                                <ItemTemplate><asp:Label ID ="lblpin6" runat="server" Text='<%#Eval("pin6") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="पिन ७">                               
                                <ItemTemplate><asp:Label ID ="lblpin7" runat="server" Text='<%#Eval("pin7") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="पिन ८">                               
                                <ItemTemplate><asp:Label ID ="lblpin8" runat="server" Text='<%#Eval("pin8") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                              <asp:TemplateField HeaderText="फेरफाराचा तपशील पहा">                               
                                <ItemTemplate> <asp:Button runat="server" ID="btn6" Text="फेरफाराचा तपशील पहा" CommandName="6" CommandArgument="<%#((GridViewRow) Container ).RowIndex %>"></asp:Button> </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="पूर्वावलोकन पहा">                               
                                <ItemTemplate> <asp:Button runat="server" ID="btnI2" Text="पूर्वावलोकन पहा" CommandName="Preview" CommandArgument="<%#((GridViewRow) Container ).RowIndex %>"></asp:Button> </ItemTemplate>
                            </asp:TemplateField>
                          
                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                                    <PagerStyle CssClass="gridpager" />
                                    <SelectedRowStyle CssClass="gridselectdrow" BackColor="#FF80FF" BorderColor="#400000" />
                                    <HeaderStyle CssClass="gridheader1" />
                                    <RowStyle CssClass="gridrow" />
                    </asp:GridView>
                          </div>                   
                     <br />
                                   <asp:Repeater ID="rptPager" runat="server">
                                <ItemTemplate>
                                    <asp:LinkButton Font-Size="Large" ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' OnClick="Page_Changed"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:Repeater>
                    <div> <asp:Label ID="lblmsg" runat="server" Text="" Font-Names="Sakal marathi" Font-Bold="true" BackColor="#ffffcc" ForeColor="Red" Visible="false"></asp:Label></div>
                </asp:Panel>
                    </center>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>


    <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
        <ProgressTemplate>
            <div id="blur">

                <asp:Panel ID="PanelProgress" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
                    <br />
                    <img src="Image/process.gif" alt="" width="200px" height="300px" />
                    <br />
                    <br />
                    <br />

                </asp:Panel>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
</asp:Content>

