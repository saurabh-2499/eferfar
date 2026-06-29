<%@ Page Title="नियंत्रित सत्ता प्रकाराची नोंद" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="sec155_pg1c_mutation.aspx.cs" Inherits="pg1c_mutation" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
        function ConfirmOnDelete() {
            if (confirm("Are you sure to delete?") == true)
                return true;
            else
                return false;
        }
    </script>
    <br />
    <br />
    <div class="row" align="center">
        <asp:Button ID="btneditnond" runat="server" Text="दुरुस्ती" OnClick="btneditnond_Click" Visible="False" />
        &nbsp;<asp:Button ID="btndelete" runat="server" Text="नोंद नष्ट करा." OnClick="btndelete_Click" />
    </div>
    <asp:Panel ID="pnlnew" runat="server" Visible="false">
        <div class="row">
            <div align="center">
                <asp:Label ID="lblheading" runat="server" Text="गावातील भोगवटदार वर्ग-२ चे सर्वे क्रमांक" CssClass="form_lblhead"></asp:Label>
            </div>
            <br />
            <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="170px">
                <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1" TabIndex="1"
                    OnSelectedIndexChanged="gdvSurveySearch_SelectedIndexChanged" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging" BorderWidth="1px" CssClass="grid">
                    <EmptyDataTemplate>
                    </EmptyDataTemplate>
                    <EmptyDataRowStyle HorizontalAlign="center" ForeColor="Red" />
                    <Columns>
                        <asp:TemplateField HeaderText="निवडा">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkselect" runat="server" />
                            </ItemTemplate>
                            <HeaderStyle Width="30px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn" runat="server" Text='<%# Eval("pin") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle Width="60px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग१ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn1" runat="server" Text='<%# Eval("pin1") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग२ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग३ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग४ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग५ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग६ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग७ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग८ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>

                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" VerticalAlign="Top" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
            </asp:Panel>
            <div class="clear"></div>
            <div align="center">
                <asp:Button ID="btnsavesurvey" runat="server" Text="सर्वे क्रमांक साठवा" OnClick="btnsavesurvey_Click" />
            </div>
            <hr />
            <div class="clear"></div>
            <asp:Panel ID="Panel4" Visible="false" runat="server">
            <div align="center">
                <asp:Label ID="lblsurveysearch" runat="server" Text="भोगवटदार वर्ग -१ चा सर्वे क्रमांक निवडा  " CssClass="form_lblhead"></asp:Label>
            </div>
            <div class="clear"></div>
            <div class="row">
                <asp:Label ID="Label1" runat="server" Text="सर्व्हे क्रमांक / गट क्रमांक" Font-Size="Medium" Font-Bold="True"></asp:Label>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;
                        <asp:TextBox ID="txtsurvey" runat="server" TabIndex="18" MaxLength="20" CausesValidation="True"
                            ToolTip="कृपया सर्व्हे क्रमांक टाका" Font-Size="Medium" Width="81px"></asp:TextBox>
                &nbsp; &nbsp;
            
                        <asp:Button ID="btnSearchSurveyNo" Text="सर्व्हे क्रमांक/गट क्रमांकशोधा" runat="server"
                            ToolTip="सर्वे क्रमांक शोधा" TabIndex="19" CssClass="form_lbl" OnClick="btnSearchSurveyNo_Click" />
                &nbsp; &nbsp;
                        <asp:Button ID="Button2" runat="server" CssClass="form_lbl"
                            TabIndex="19" Text=" अक्षरी ७/१२ सर्व्हे क्रमांक/ गट क्रमांक शोधा" ToolTip=" अक्षरी ७/१२ सर्व्हे क्रमांक/गट क्रमांकशोधा" OnClick="Button2_Click" />
                <div class="clear">
                    <br />
                </div>
                <div>
                    <asp:Panel ID="Panel3" runat="server" ScrollBars="Vertical" Height="170px">
                        <asp:GridView ID="gdvSurveySearch1" runat="server" AutoGenerateColumns="False" CellPadding="1"
                            CssClass="right_gridnew"
                            BorderStyle="None" BorderWidth="1px" CellSpacing="3" Width="300px" OnSelectedIndexChanged="gdvSurveySearch_SelectedIndexChanged" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging" Height="97px">
                            <EmptyDataTemplate>
                            </EmptyDataTemplate>
                            <EmptyDataRowStyle HorizontalAlign="center" ForeColor="Red" />
                            <Columns>
                                <asp:TemplateField HeaderText="निवडा">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkselect" runat="server" CommandName="Select" Enabled="true"
                                            CssClass="form_lbl" Text="निवडा"></asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle Width="30px" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                                    <ItemTemplate>
                                        <asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                                            CssClass="form_lbl"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                    <HeaderStyle Width="60px" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="उपविभाग१ ">
                                    <ItemTemplate>
                                        <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                            CssClass="form_lbl"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="उपविभाग२ ">
                                    <ItemTemplate>
                                        <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                            CssClass="form_lbl"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="उपविभाग३ ">
                                    <ItemTemplate>
                                        <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                            CssClass="form_lbl"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="उपविभाग४ ">
                                    <ItemTemplate>
                                        <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                            CssClass="form_lbl"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="उपविभाग५ ">
                                    <ItemTemplate>
                                        <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                            CssClass="form_lbl"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="उपविभाग६ ">
                                    <ItemTemplate>
                                        <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                            CssClass="form_lbl"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="उपविभाग७ ">
                                    <ItemTemplate>
                                        <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                            CssClass="form_lbl"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="उपविभाग८ ">
                                    <ItemTemplate>
                                        <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                            CssClass="form_lbl"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                            </Columns>
                            <FooterStyle CssClass="gridfooter" />
                            <PagerStyle CssClass="gridpager" VerticalAlign="Top" />
                            <SelectedRowStyle CssClass="gridselectdrow" />
                            <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                            <RowStyle CssClass="gridrow" />
                        </asp:GridView>
                    </asp:Panel>
                </div>
                <div class="clear"></div>

            </div>

            </asp:Panel>
                <asp:Panel ID="pnl1ctype" runat="server">
                    <div class="clear">
                    </div>
                    <div align="center">
                        <hr />
                        <asp:Label ID="lbl1cinfo" runat="server" Text="नियंत्रित सत्ता प्रकाराची माहिती " CssClass="form_lblhead"></asp:Label>
                        <hr />
                    </div>
                    <asp:Table runat="server" Width="403px">
                        <asp:TableRow>
                            <asp:TableCell>
                                &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Label ID="lblselectedsurveylbl" runat="server" Text="निवडलेले सर्वे क्रमांक" CssClass="form_lbl"></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell ColumnSpan="4">
                                <asp:Label ID="lblselectedsurvey" runat="server"></asp:Label>
                            </asp:TableCell>

                        </asp:TableRow>
                        <asp:TableRow>
                            <asp:TableCell>
                                &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Label ID="lbl1ctype" runat="server" Text="नियंत्रित सत्ता प्रकार" CssClass="form_lbl"></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell>
                                <asp:DropDownList ID="dd1ctype" runat="server" CssClass="form_txt_160" OnSelectedIndexChanged="dd1ctype_SelectedIndexChanged">
                                </asp:DropDownList>
                            </asp:TableCell>
                            <asp:TableCell>
                     &nbsp;&nbsp; &nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell>
                                <asp:Label ID="lbldisplaytext" runat="server" Text="७/१२ वर इतर हक्कात जर नोंदीचा तपशील दाखवायचा असल्यास येथे भरावा" Font-Bold="True" Visible="false"></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell>
                                <asp:TextBox ID="txtdisplaytext" runat="server" Height="77px" Width="500px" TextMode="MultiLine" Visible="false"></asp:TextBox>
                            </asp:TableCell>
                        </asp:TableRow>

                    </asp:Table>
                </asp:Panel>
                <asp:Panel ID="Panel2" runat="server" Visible="false">
                    <div class="clear"></div>
                    <div align="center">
                        <hr />
                        <asp:Label ID="lbldealinfo" runat="server" Text="व्यवहारासंबंधी माहिती " CssClass="form_lblhead"></asp:Label>
                        <hr />
                    </div>


                    &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Label ID="lbldisp1" runat="server" Font-Size="Medium" Text="मा."></asp:Label>
                    &nbsp;&nbsp;<asp:TextBox ID="txtAdeshName" runat="server" Font-Size="Medium" Width="359px"></asp:TextBox>

                    &nbsp;&nbsp;<asp:Label ID="lbldisp2" runat="server" Font-Size="Medium" Text="यांचे कडील  आदेश क्र"></asp:Label>
                    &nbsp;&nbsp;<asp:TextBox ID="txtAdeshNo" runat="server" Font-Size="Medium" Width="410px"></asp:TextBox>
                    &nbsp;&nbsp;<asp:Label ID="lbldisp3" runat="server" Font-Size="Medium" Text="दिनांक"></asp:Label>
                    <cc1:CalendarExtender ID="cal_extenderdate" runat="server" TargetControlID="txtDate"
                        BehaviorID="CalendarExtendertxtDate"
                        PopupButtonID="imgbtnimgdate" Format="dd/MM/yyyy">
                    </cc1:CalendarExtender>
                    &nbsp;&nbsp;<asp:TextBox ID="txtDate" runat="server" Font-Size="Medium"></asp:TextBox>
                    <img id="imgbtnimgdate" alt="" src="Image/calender.jpg" />

                    <br />
                    &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Label ID="lbldisp4" runat="server" Font-Size="Medium" Text="अन्वये खालील स.नं./ग.नं.नियंत्रित सत्ता प्रकाराची नोंद घेण्याचे आदेश झाले असल्याने सदर चे ७/१२ वर नियंत्रित सत्ता प्रकाराची नोंद घेण्यात येत आहे."></asp:Label>
                    <br />
                    <hr />

                    &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Button ID="btndeal" runat="server" OnClick="btndeal_Click" Text="व्यवहाराचा तपशील पहा " CssClass="form_lbl" Visible="False" />
                    &nbsp;&nbsp;&nbsp;
        <asp:TextBox ID="txtdeal" runat="server" Height="69px" TextMode="MultiLine" Width="785px" Visible="False"></asp:TextBox>

                    <br />
                    <div class="clear"></div>
                </asp:Panel>
                
    </asp:Panel>
    <asp:Panel ID="pnledit" runat="server" Visible="false">
        <div align="center">
            <asp:Panel ID="pnleditsurvey" runat="server" ScrollBars="Vertical" Height="170px">
                <asp:GridView ID="grdeditpins" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanging="grdeditpins_SelectedIndexChanging" OnRowDeleting="grdeditpins_RowDeleting1">
                    <Columns>
                        <asp:CommandField DeleteText="नष्ट करा. " ShowDeleteButton="True" />
                        <asp:CommandField SelectText="निवडा " ShowSelectButton="True" />
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक ">
                            <ItemTemplate>
                                <asp:Label ID="lblpin" runat="server" Text='<%# Eval("pin") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग १">
                            <ItemTemplate>
                                <asp:Label ID="lblpin1" runat="server" Text='<%# Eval("pin1") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग २">
                            <ItemTemplate>
                                <asp:Label ID="lblpin2" runat="server" Text='<%# Eval("pin2") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग ३">
                            <ItemTemplate>
                                <asp:Label ID="lblpin3" runat="server" Text='<%# Eval("pin3") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग ४">
                            <ItemTemplate>
                                <asp:Label ID="lblpin4" runat="server" Text='<%# Eval("pin4") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग ५">
                            <ItemTemplate>
                                <asp:Label ID="lblpin5" runat="server" Text='<%# Eval("pin5") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग ६">
                            <ItemTemplate>
                                <asp:Label ID="lblpin6" runat="server" Text='<%# Eval("pin6") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग ७">
                            <ItemTemplate>
                                <asp:Label ID="lblpin7" runat="server" Text='<%# Eval("pin7") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग ८">
                            <ItemTemplate>
                                <asp:Label ID="lblpin8" runat="server" Text='<%# Eval("pin8") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </asp:Panel>
    </asp:Panel>
    </div>
                <asp:Panel ID="pnleditdata" runat="server" Visible="false">
                    <div>
                        <hr />
                        <div align="center">
                            <asp:Label ID="lbleditinfo" runat="server" Text="या सर्वेसाठी भरलेली माहिती  " CssClass="form_lblhead"></asp:Label>
                        </div>
                        <hr />
                        &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Label ID="lbl1ctypeedit" Font-Size="Medium" runat="server" Text="या सर्वे साठी निवडलेला नियंत्रित सत्ता प्रकार "></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:DropDownList ID="ddl1ctypeedit" runat="server" CssClass="form_txt_160"></asp:DropDownList>
                        <br />
                        <br />
                        &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Label ID="Label2" runat="server" Font-Size="Medium" Text="मा."></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txtofficeredit" runat="server" Font-Size="Medium" Width="359px"></asp:TextBox>

                        &nbsp;&nbsp;<asp:Label ID="Label3" runat="server" Font-Size="Medium" Text="यांचे कडील  आदेश क्र"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txtorderno" runat="server" Font-Size="Medium" Width="410px"></asp:TextBox>
                        &nbsp;&nbsp;<asp:Label ID="Label4" runat="server" Font-Size="Medium" Text="दिनांक"></asp:Label>
                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtorderdateedit"
                            BehaviorID="CalendarExtendertxtDate"
                            PopupButtonID="imgbtnimgdate" Format="dd/MM/yyyy">
                        </cc1:CalendarExtender>
                        &nbsp;&nbsp;<asp:TextBox ID="txtorderdateedit" runat="server" Font-Size="Medium"></asp:TextBox>
                        <img id="imgbtnimgdate" alt="" src="Image/calender.jpg" />

                        <br />
                        &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Label ID="Label5" runat="server" Font-Size="Medium" Text="अन्वये खालील स.नं./ग.नं.नियंत्रित सत्ता प्रकाराची नोंद घेण्याचे आदेश झाले असल्याने सदर चे ७/१२ वर नियंत्रित सत्ता प्रकाराची नोंद घेण्यात येत आहे."></asp:Label>
                    </div>
                    <hr />
                    <div align="center">
                        <asp:Button ID="btnupdate" runat="server" Text="केलेली दुरुस्ती साठवा " OnClick="btnupdate_Click" />
                    </div>

                </asp:Panel>
    <div class="clear"></div>
    <br />
    <div class="row">
        <center>
            <asp:Button ID="btnSave" runat="server" Text="  माहिती साठवा" ToolTip=" माहिती साठवा" OnClick="btnSave_Click" Visible="False" CssClass="form_lbl" />
        </center>
    </div>
</asp:Content>

