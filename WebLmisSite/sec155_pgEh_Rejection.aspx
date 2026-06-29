<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgEh_Rejection.aspx.cs" Inherits="pgEh_Rejection" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />
    <div class="row">
        <asp:Label ID="Label1" runat="server" Text="फेरफार क्रमांक : "></asp:Label> &nbsp; &nbsp;<asp:DropDownList ID="drpMutNo" runat="server" ToolTip="फेरफार क्रमांक निवडण्यासाठी येथे क्लिक करा." AutoPostBack="True" OnSelectedIndexChanged="drpMutNo_SelectedIndexChanged"></asp:DropDownList>
        <br />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblSurveyNo" runat="server" Text="सर्व्हे क्रमांक : " Visible="false"></asp:Label>
    </div>
    <div class="row">
        <asp:Panel ID="pnlgdvSurveySearch" runat="server" hight ="500px" ScrollBars="Auto">
        <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
                    CssClass="grid" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging"
                    BorderStyle="None" BorderWidth="1px" CellSpacing="3">
                    <FooterStyle />
                    <RowStyle />
                    <PagerStyle VerticalAlign="Top" />
                    <SelectedRowStyle />
                    <HeaderStyle VerticalAlign="Top" />
                    <Columns>
                        <asp:TemplateField HeaderText="दुरुस्तीसाठी अयोग्य असल्याची घोषणा करणे">
                            <ItemTemplate>
                                <%--<asp:CheckBox ID="chkselect" runat="server"  AutoPostBack="True" OnCheckedChanged="chkselect_CheckedChanged"/>--%>
                                <asp:LinkButton ID="lnkselectSurvey" runat="server" CommandName="Select" Enabled="true"
                                    CssClass="form_lbl" Text="निवडा" OnClick="lnkselectSurvey_Click"  ></asp:LinkButton>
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
                        <asp:TemplateField HeaderText="उपविभाग">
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
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblSurvey" runat="server" Enabled="true" Text='<%# Eval("survey") %>'
                                    CssClass="form_lbl" Visible="false"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblTransNo" runat="server" Enabled="true" Text='<%# Eval("edit_trans_no") %>'
                                    CssClass="form_lbl" Visible="false"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblMutType" runat="server" Enabled="true" Text='<%# Eval("mut_type") %>'
                                    CssClass="form_lbl" Visible="false"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblMutName" runat="server" Enabled="true" Text='<%# Eval("mut_name") %>'
                                    CssClass="form_lbl" Visible="false"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                         <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblAttempt" runat="server" Enabled="true" Text='<%# Eval("attempt") %>'
                                    CssClass="form_lbl" Visible="false"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
            </asp:Panel>
        <br />


    </div> 

    <div class="row">
      
            &nbsp;&nbsp;
            
    </div>
    <br />
     <br />
     <br />
     <br />
     <br />
      <center>
        <div id="divpopupTalEh" class="ontop_cirlce" >
               
                    <br />
                    <br />
                    <br />
                    <br />
                    <center>
                        
                        <asp:Panel ID="pnlTalEh"   runat="server" Visible="False" BorderWidth="2px" Width="80%" BorderColor="Orange" BorderStyle="Solid">
                            <br />
                            <div class="row">

                                <center>
                                       <br />
                                       <br />
                                       <br />
                                    <h2>फेरफाराचा अंमल ७/१२ वर योग्यरीत्या न झाल्याने,फेरफाराची दुरुस्ती करण्यास फेरफार अयोग्य असल्याची स्वंय घोषणा करणे</h2>
                                </center>
                            </div>
                            <div class="clear_br">

                                <br />
                            </div>
                            <div class="row">
                                <center>
                                    फेरफाराचा अंमल ७/१२ वर योग्यरीत्या न झाल्याने , फेरफाराची दुरुस्ती करण्यास फेरफार अयोग्य असल्याची माहिती :&nbsp;&nbsp;<asp:TextBox ID="txtTalEhDec" runat="server" TextMode="MultiLine" Width="60%" Height="100px" OnTextChanged="txtTalEhDec_TextChanged"  BorderColor="OrangeRed" BorderStyle="Double" BackColor="#66FFCC"></asp:TextBox>
                                    <div class="clear_br"></div>
                                    <asp:Button ID="btnEhDecSave" runat="server" Text="साठवा" OnClick="btnEhDecSave_Click" />&nbsp;&nbsp;<asp:Button ID="btnTalEhDec" runat="server" Text="मागे जा" OnClick="btnTalEhDec_Click" />
                                    
                                </center>
                            </div>
                            <br />

                        </asp:Panel>
                    </center>
               <%-- </div>--%>
            </div>
           </center>
</asp:Content>

