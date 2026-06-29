<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="repo_CertifiedMutationList.aspx.cs" Inherits="pgOrisa"  Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."  %>

<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server" onload="setSession();">   
    
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
 
      
    <script type="text/javascript">
        function checkDate(sender, args) {
            if (sender._selectedDate > new Date()) {
                alert("योग्य  दिनांक  भरा !");
                document.getElementById("<%=txtgetdate.ClientID%>").value = '';
            }

        }
    </script>
    <script type="text/javascript">
                 function checkDate(sender, args) {
                     if (sender._selectedDate > new Date()) {
                         alert("योग्य  दिनांक  भरा !");
                         document.getElementById("<%=txttodate.ClientID%>").value = '';
            }

        }
    </script>

    <a id="MainContent" name="MainContent"></a>


    <div class="loading" align="center">
        <h1>कृपया प्रतीक्षा करा.....</h1>
        <br />
  
        <img alt="" src="Image/process.gif" style="width: 212px; height: 220px" />
    </div>

            <asp:Panel ID="Panel1" runat="server">
                <asp:Panel ID="printPanel" runat="server">
                    <div class="bs_pnl_s">
                        <center>
                            <br />
                            <asp:Label ID="lblmutinfo" runat="server" Font-Size="X-Large" Font-Bold="true" Text="प्रमाणित झालेल्या फेरफारांची यादी "></asp:Label>
                            </center>
                    </div>
                       </asp:Panel>

                <asp:Panel ID="Panel3" runat="server">
                    
             <div class="clear_br">
               <br />
                <div>
                    <div class="bs_pnl_s">
                        <center>
                        <table>
                            <caption>
                                 
                                <tr>
                                    <td>
                                        <asp:Label ID="lblfromdate" runat="server" CssClass="form_lbl" Font-Names="Sakal Marathi" Font-Size="Medium" Text="दिनांक पासून"  Width="160px"></asp:Label>
                                    </td>
                                    <td><%--<asp:DropDownList ID="ddlfromdate"  runat="server" CssClass="DropDownFont" BackColor="White" Font-Bold="True" Font-Names="Sakal Marathi" Font-Size="Medium" RepeatDirection="Horizontal" AutoPostBack="true" RepeatLayout="Flow" Height="40px" Width="180px"></asp:DropDownList>--%>
                                        <asp:TextBox ID="txtgetdate" runat="server" CssClass="form_txt" onkeydown="return false;" ValidationGroup="check"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="reqgetdate" runat="server" ControlToValidate="txtgetdate" Display="None" ErrorMessage="कृपया दिनांक भरा. " SetFocusOnError="True" ValidationGroup="check"></asp:RequiredFieldValidator>
                                        <asp:ImageButton ID="img1" runat="server" ImageUrl="~/Image/calender.jpg" TabIndex="1" />
                                    </td>
                                <%--</tr>--%>
                           
                                <td>
                                    <asp:Label ID="lbltodate" runat="server" CssClass="form_lbl" Font-Names="Sakal Marathi" Font-Size="Medium" Text="दिनांक पर्यंत" Width="160px"></asp:Label>
                                </td>
                                <td><%--<asp:DropDownList ID="ddltodate" runat="server" AutoPostBack="true" BackColor="White" CssClass="DropDownFont" Font-Bold="True" Font-Names="Sakal Marathi" Font-Size="Medium" Height="40px" OnSelectedIndexChanged="ddltodate_SelectedIndexChanged" RepeatDirection="Horizontal" RepeatLayout="Flow" Width="180px">
                                            </asp:DropDownList>--%>
                                    <asp:TextBox ID="txttodate" runat="server" CssClass="form_txt" OnTextChanged="txttodate_TextChanged" AutoPostBack="true" onkeydown="return false;" ValidationGroup="check"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="reqtodate" runat="server" ControlToValidate="txttodate" Display="None" ErrorMessage="कृपया दिनांक भरा. " SetFocusOnError="True" ValidationGroup="check"></asp:RequiredFieldValidator>
                                    <asp:ImageButton ID="img2" runat="server" ImageUrl="~/Image/calender.jpg" TabIndex="1"  />
                                </td>
                                    <br />
                                    <%--<td>
                                            <asp:Button ID="btnViewReport" runat="server" Font-Bold="True" Font-Names="Sakal Marathi" Font-Size="Medium" OnClick="btnViewReport_Click" Text="माहिती पहा" Width="150px" />
                                        </td>--%>
                                </tr>
                                <%--<caption>
                                    <br />
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnViewReport" runat="server" Font-Bold="True" Font-Names="Sakal Marathi" Font-Size="Medium" OnClick="btnViewReport_Click" Text="माहिती पहा" Width="150px" />
                                        </td>
                                    </tr>
                                </caption>--%>
                                </tr>
                            </caption>
                        </table>
                        </center>
                    </div>
                      <asp:RequiredFieldValidator ID="rfvtxtgetdate" runat="server" ControlToValidate="txtgetdate" SetFocusOnError="True" Display="None"
                ErrorMessage="Please Enter Valid Date" ValidationGroup="check">*</asp:RequiredFieldValidator>
                      <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtgetdate"
                PopupButtonID="img1" Format="dd/MM/yyyy" BehaviorID="CalendarExtender1" OnClientDateSelectionChanged="checkDate">
            </cc1:CalendarExtender>
                      <asp:RequiredFieldValidator ID="rfvtxttodate" runat="server" ControlToValidate="txttodate" SetFocusOnError="True" Display="None"
                ErrorMessage="Please Enter Valid Date" ValidationGroup="check">*</asp:RequiredFieldValidator>
                      <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txttodate"
                PopupButtonID="img2" Format="dd/MM/yyyy" BehaviorID="CalendarExtender2" OnClientDateSelectionChanged="checkDate">
            </cc1:CalendarExtender>
                   
                       </asp:Panel>
                 <div class="clear_br">
                        <br />
                    </div>
          
                  <div><center>
                
                    <asp:RadioButtonList ID="RadioButtonList1" runat="server" CssClass="form_lbl" Height="1px" AutoPostBack="true" RepeatDirection="Horizontal" Width="1000px" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged">
                        <asp:ListItem Value="1"  Selected="True"> फेरफार समरी </asp:ListItem>
                        <asp:ListItem Value="2"> प्रमाणित झालेले फेरफार </asp:ListItem>
                        <asp:ListItem Value="3"> नामंजूर झालेले फेरफार</asp:ListItem>
                        <asp:ListItem Value="4"> प्रमाणित करण्यासाठी उपलब्ध फेरफार</asp:ListItem>
                    </asp:RadioButtonList>
                    </center>
            </div>
                   
             <div class="clear_br">
               <br />
                <div>
                     <center>
                     <asp:GridView ID="gvMutSummary" runat="server"  AutoGenerateColumns="False" 
                            TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4" Width="100%" >
                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                            <Columns>
                                  <asp:TemplateField HeaderText="एकूण घेतलेले फेरफार" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutno" runat="server" Text='<%# Eval("Total_Mutation_Entered") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="एकूण प्रमाणित केलेले फेरफार" ItemStyle-Width="20%">
                                  
                                    <ItemTemplate>
                                       <asp:Label ID="lblmutno" runat="server" Text='<%# Eval("Total_Mutation_Certified") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                               
                                 <asp:TemplateField HeaderText="एकूण नामंजूर केलेले फेरफार " ItemStyle-Width="30%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("Total_Mutation_Rejected") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>

                                  <asp:TemplateField HeaderText="एकूण प्रमाणित करण्यासाठी उपलब्ध असलेले फेरफार" ItemStyle-Width="40%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("Total_Mutation_Pending") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" />
                                </asp:TemplateField>
                               
                            </Columns>
                            <FooterStyle CssClass="gridfooter" />
                            <PagerStyle CssClass="gridpager" />
                            <SelectedRowStyle CssClass="gridselectdrow" />
                            <HeaderStyle CssClass="gridheader" />
                            <RowStyle CssClass="gridrow" />
                            <AlternatingRowStyle BackColor="#B8D1F3" />
                        </asp:GridView>
                         </center>
                 </div>
                 <div>
                     <asp:GridView ID="gvmutcer" runat="server"  AutoGenerateColumns="False" 
                            TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4" Width="100%" >
                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                            <Columns>
                                  <asp:TemplateField HeaderText="फेरफार क्रमांक" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutno" runat="server" Text='<%# Eval("mut_no") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="फेरफार प्रमाणित केल्याची दिनांक" ItemStyle-Width="20%">
                                  
                                    <ItemTemplate>
                                        
                                       <%-- <asp:Label ID="lblmutdate" runat="server"  Text='<%# Bind("mut_date") %>' />--%>
                                        <asp:Label ID="lblmutdate" runat="server"  Text='<%# Bind("timestatus") %>' />
                                       
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                               
                                 <asp:TemplateField HeaderText="फेरफाराचा प्रकार" ItemStyle-Width="30%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("mut_name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>

                                  <asp:TemplateField HeaderText="सर्व्हे क्रमांक" ItemStyle-Width="40%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("survey") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" />
                                </asp:TemplateField>
                               
                            </Columns>
                            <FooterStyle CssClass="gridfooter" />
                            <PagerStyle CssClass="gridpager" />
                            <SelectedRowStyle CssClass="gridselectdrow" />
                            <HeaderStyle CssClass="gridheader" />
                            <RowStyle CssClass="gridrow" />
                            <AlternatingRowStyle BackColor="#B8D1F3" />
                        </asp:GridView>
                 </div>
                 <div>
                     <asp:GridView ID="gvRejectedMutationList" runat="server"  AutoGenerateColumns="False" 
                            TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4" Width="100%" >
                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                            <Columns>
                                  <asp:TemplateField HeaderText="फेरफार क्रमांक" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutno" runat="server" Text='<%# Eval("mut_no") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                               <%--   <asp:BoundField DataField="notice_inti_date" NullDisplayText="नोटीस काढलेली नाही" HeaderText="नोटीस काढल्याचा दिनांक" ControlStyle-CssClass="form_lbl" />
                                   --%>     
                                <asp:TemplateField HeaderText="फेरफार नामंजूर केल्याची दिनांक" ItemStyle-Width="20%">
                                  
                                    <ItemTemplate>
                                         <%--<asp:Label ID="lblmutdate" runat="server"   Text='<%# Bind("mut_date") %>'></asp:Label>--%>
                                        <%--<asp:Label ID="lblmutdate" runat="server"  Text='<%# Bind("mut_date") %>' />--%>
                                        <asp:Label ID="lblmutdate" runat="server"  Text='<%# Bind("timestatus") %>' />


                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                               
                                 <asp:TemplateField HeaderText="फेरफाराचा प्रकार" ItemStyle-Width="30%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("mut_name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>

                                  <asp:TemplateField HeaderText="सर्व्हे क्रमांक" ItemStyle-Width="40%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("survey") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" />
                                </asp:TemplateField>
                               
                            </Columns>
                            <FooterStyle CssClass="gridfooter" />
                            <PagerStyle CssClass="gridpager" />
                            <SelectedRowStyle CssClass="gridselectdrow" />
                            <HeaderStyle CssClass="gridheader" />
                            <RowStyle CssClass="gridrow" />
                            <AlternatingRowStyle BackColor="#B8D1F3" />
                        </asp:GridView>
                 </div>
                 <div>
                     <asp:GridView ID="gvpendingforcert" runat="server"  AutoGenerateColumns="False" 
                            TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4" Width="100%" >
                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                            <Columns>
                                  <asp:TemplateField HeaderText="फेरफार क्रमांक" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutno" runat="server" Text='<%# Eval("mut_no") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                       
                                <asp:TemplateField HeaderText="फेरफार घेतल्याची केल्याची दिनांक" ItemStyle-Width="20%">
                                  
                                    <ItemTemplate>
                                         <%--<asp:Label ID="lblmutdate" runat="server"   Text='<%# Bind("mut_date") %>'></asp:Label>--%>
                                        <asp:Label ID="lblmutdate" runat="server"  Text='<%# Bind("mut_date") %>' />
                                        <%--<asp:Label ID="lblmutdate" runat="server" DataField="mut_date"   DataFormatString="{0:c}"></asp:Label>--%>


                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                               
                                 <asp:TemplateField HeaderText="फेरफाराचा प्रकार" ItemStyle-Width="30%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("mut_name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>

                                  <asp:TemplateField HeaderText="सर्व्हे क्रमांक" ItemStyle-Width="40%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("survey") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" />
                                </asp:TemplateField>
                               
                            </Columns>
                            <FooterStyle CssClass="gridfooter" />
                            <PagerStyle CssClass="gridpager" />
                            <SelectedRowStyle CssClass="gridselectdrow" />
                            <HeaderStyle CssClass="gridheader" />
                            <RowStyle CssClass="gridrow" />
                            <AlternatingRowStyle BackColor="#B8D1F3" />
                        </asp:GridView>
                 </div>
                  </asp:Panel>

            <asp:Panel ID="Panel2" runat="server" Width="98%">
                <div class="bs_pnl_s">
                    <br />
                    <asp:GridView ID="dgmutdetails" runat="server" AutoGenerateColumns="False"
                        TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4" Width="100%">
                        <PagerSettings FirstPageText="First" LastPageText="Last" />
                        <Columns>
                            <asp:TemplateField HeaderText="फेरफार क्रमांक" ItemStyle-Width="10%">
                                <ItemTemplate>
                                    <asp:Label ID="lblmutno" runat="server" Text='<%# Eval("mut_no") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="फेरफार प्रमाणित केल्याची दिनांक" ItemStyle-Width="20%">

                                <ItemTemplate>
                                    <%--<asp:Label ID="lblmutdate" runat="server"   Text='<%# Bind("mut_date") %>'></asp:Label>--%>
                                    <asp:Label ID="lblmutdate" runat="server" Text='<%# Bind("mut_date") %>' />
                                    <%--<asp:Label ID="lblmutdate" runat="server" DataField="mut_date"   DataFormatString="{0:c}"></asp:Label>--%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="फेरफाराचा प्रकार" ItemStyle-Width="30%">
                                <ItemTemplate>
                                    <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("mut_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="सर्व्हे क्रमांक" ItemStyle-Width="40%">
                                <ItemTemplate>
                                    <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("survey") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Middle" />
                            </asp:TemplateField>

                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                        <PagerStyle CssClass="gridpager" />
                        <SelectedRowStyle CssClass="gridselectdrow" />
                        <HeaderStyle CssClass="gridheader" />
                        <RowStyle CssClass="gridrow" />
                        <AlternatingRowStyle BackColor="#B8D1F3" />
                    </asp:GridView>
                </div>

            </asp:Panel>

                   
             <div class="clear_br">
                        <br />
                    </div>
                    <div class="clear_br">

                        <asp:HyperLink ID="HyperLink1" runat="server" Font-Bold="True" Font-Size="Medium" NavigateUrl="~/Downloads/Standard Operations Procedure.docx" Visible="False">फेरफार माहिती भरणे व प्रमाणित करणे यांचे SOP</asp:HyperLink>

                    </div>

         
            <br />
            
        </ContentTemplate>
    </asp:UpdatePanel>

  


    <asp:Image ID="Image1" runat="server" ImageUrl="~/Image/process.gif" Style="visibility: hidden" />


</asp:Content>
