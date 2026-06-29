<%@ Page Title="" Language="C#" MasterPageFile="~/Copy of InnerMaster.master" AutoEventWireup="true"  CodeFile="repo_pgViewRegDocuments.aspx.cs" Inherits="pgViewRegDocuments" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <br />
            <div style="text-align: center;">
                <center>
                    <asp:Panel ID="PanelDocEntry" runat="server" Width="85%" >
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
                             <asp:Button ID="btnIndex2" runat="server" Text="सूची क्र.2 पहा" OnClick="btnIndex2_Click" />
                             <asp:Button ID="btnscandoc" runat="server" Text="दस्ताची प्रत पहा" OnClick="btnscandoc_Click" />
                         </div>
                        </asp:Panel>
                  
                <asp:Panel ID="PanelviewDoc" runat="server" Width="85%" >
                    <div>
                        <asp:Label ID="lblVillageName" runat="server" Text="गावं निवडा" Font-Names="Sakal marathi" Font-Bold="true" BackColor="#cc99ff" Visible="false"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:DropDownList ID="ddlvillage" runat="server" AutoPostBack="true" Visible="false" Font-Names="Sakal marathi" OnSelectedIndexChanged="ddlvillage_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <br /> <br /> <br />
                     <div>
                    <asp:GridView ID="grdviewDoc" runat="server" AutoGenerateColumns="False"  CssClass="grid" AllowPaging="true" PageSize="10" OnPageIndexChanging="grdviewDoc_PageIndexChanging" OnRowCommand="grdviewDoc_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="सह.दु.नि. कार्यालय">                               
                                <ItemTemplate><asp:Label ID ="lblsroname" runat="server" Text='<%#Eval("SroName") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="दस्त क्रमांक">                               
                                <ItemTemplate><asp:Label ID ="lbldocno" runat="server" Text='<%#Eval("documentnumber") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="दस्त वर्ष">                               
                                <ItemTemplate><asp:Label ID ="lbldocyear" runat="server" Text='<%#Eval("docyear") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="दस्त दिनांक">                               
                                <ItemTemplate><asp:Label ID ="lblenrtyDate" runat="server" Text='<%#Eval("docentrydate") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="फेरफार प्रकार">                               
                                <ItemTemplate><asp:Label ID ="lblmutname" runat="server" Text='<%#Eval("mut_name") %>' ></asp:Label> </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सूची क्र.2 ( Index-II )">                               
                                <ItemTemplate> <asp:Button runat="server" ID="btnI2" Text="सूची क्र.2 पहा" CommandName="Index2" CommandArgument="<%#((GridViewRow) Container ).RowIndex %>"></asp:Button> </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="दस्ताची प्रत ( Scan Document )">                               
                                <ItemTemplate> <asp:Button runat="server" ID="btnScanDco" Text="दस्ताची प्रत  पहा" CommandName="ScanDocument" CommandArgument="<%#((GridViewRow) Container ).RowIndex %>"></asp:Button> </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="srocode" Visible="false">                               
                                <ItemTemplate><asp:Label ID ="lblsrocode" runat="server" Text='<%#Eval("srocode") %>' ></asp:Label> </ItemTemplate>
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

