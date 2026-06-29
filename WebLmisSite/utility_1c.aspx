<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="utility_1c.aspx.cs" Inherits="utility_pgRORClose" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language="javascript" type="text/javascript">
        function confirm_savesurvey() {

            if (!confirm('सदर सर्व्हे क्रमांकाची माहिती साठवायची आहे का ? असल्यास OK क्लिक करा. माहिती साठवायची नसल्यास Cancel क्लिक करा.')) {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "notOk";
                document.forms[0].appendChild(confirm_value);
                alert('कृपया, सर्व्हे क्रमांक निवडुन साठवा करा.');

            }
            else {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "Ok";
                document.forms[0].appendChild(confirm_value);
            }
            return true;
        }
        </script>

    
        <div class="row">
                         &nbsp;<asp:Label  ID="lblSurveyDisp" runat="server" Text="सर्व्हे क्रमांक:"></asp:Label> &nbsp; <asp:TextBox ID="txtsurvey" runat="server" TabIndex="18" CssClass="form_txt" MaxLength="20" CausesValidation="True" Width="90px"
                            ToolTip="कृपया सर्व्हे क्रमांक टाका."   ></asp:TextBox> &nbsp;<asp:Button ID="btnSearchSurveyNo" Text="शोधा" runat="server" 
                            ToolTip="सर्वे क्रमांक शोधण्यासाठी येथे क्लिक करा."  CssClass="form_lbl" OnClick="btnSearchSurveyNo_Click" Width="42px" /> 
                         
              <br/>

            <div class="clear_br">

            </div>
            <br/>
                         &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Label  ID="lblSelectedSnDisp" runat="server" Text="निवडलेला सर्व्हे क्रमांक :" CssClass="form_lbl" Visible="false"></asp:Label> &nbsp; <asp:Label  ID="lblSelectedSn" runat="server" Text="" Visible="false" CssClass="form_lbl" ForeColor="#CC0099"></asp:Label>

             <div class="clear_br">

            </div>

             <br />
                                <center><asp:Button ID="btnSave" runat="server" Text=" साठवा" CssClass="form_lbl"  Enabled="true" OnClick="btnSave_Click" Visible="False" OnClientClick="return confirm_savesurvey(click);" ToolTip="साठवा करण्यासाठी येथे क्लिक करा." />&nbsp;&nbsp;&nbsp;<asp:Button ID="btnBacktoOptions" runat="server" Text="मागे जा" Visible="true" CssClass="form_lbl" OnClick="btnBacktoOptions_Click" ToolTip="मागील मेनुवर जाण्यासाठी येथे क्लिक करा."   />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </center>
                                <br />


                   </div>  
    <div> 
    <asp:Panel ID="pnlSurveySelection" runat="server"  Visible="false">
                            <center>
                                <br />

  
            <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
                    CssClass="grid" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging"
                    BorderStyle="None" BorderWidth="1px" CellSpacing="3" >
                    <FooterStyle />
                    <RowStyle />
                    <PagerStyle VerticalAlign="Top" />
                    <SelectedRowStyle />
                    <HeaderStyle VerticalAlign="Top" />
                    <Columns>
                        <asp:TemplateField HeaderText="निवडा">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkselect" runat="server" CommandName="Select" Enabled="true"
                                    CssClass="form_lbl" Text="निवडा"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>


                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lbltenure" runat="server" Enabled="true" Text='<%# Eval("tenure_code") %>'
                                    CssClass="form_lbl" Visible="false"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>

                        <asp:TemplateField  Visible="false" >
                            <ItemTemplate>
                                <asp:Label ID="lbltenure_sub" runat="server" Enabled="true" Text='<%# Eval("tenure_sub_code") %>'
                                    CssClass="form_lbl" Visible="false"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>

                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lbltenure_sub1" runat="server" Enabled="true" Text='<%# Eval("tenure_sub_code1") %>'
                                    CssClass="form_lbl" Visible="false"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>

                       <%-- <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn9" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>

                         <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn10" runat="server" Enabled="true" Text='<%# Eval("talathi_sevarthid") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>--%>
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>

                            <br />
       

                      
                                </center>
                             </asp:Panel>
         </div>
</asp:Content>

