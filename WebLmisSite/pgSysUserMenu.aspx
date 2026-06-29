<%@ Page Title="प्रश्नावलीला उत्तर देणे" Language="C#" MasterPageFile="~/Copy of InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="pgSysUserMenu.aspx.cs" Inherits="pgSysUserMenu" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <div class="pnl" runat="server" id="pnl_Links" style="height: 25px; vertical-align: central;">
        <div class="menu_center">
            <%--       <asp:Label ID="lblq" runat="server" Text="प्रश्न पहा" Font-Bold="True" Font-Size="Medium"></asp:Label>--%>
            <center>
                <asp:Panel ID="pnlLinks" runat="server" Width="100%">
                    <asp:LinkButton ID="lnkQuestion" Font-Names="Sakal Marathi" runat="server" OnClick="lnkQuestion_Click" CssClass="form_lbl">१. प्रश्न पहा</asp:LinkButton>&nbsp;   &nbsp;  
                     <asp:LinkButton ID="lnlnotans" Font-Names="Sakal Marathi" runat="server" CssClass="form_lbl" Font-Underline="false" OnClick="lnlnotans_Click">२.अनुत्तरीत व पुढे पाठविलेले प्रश्न पहा</asp:LinkButton>&nbsp;&nbsp;
               <asp:LinkButton ID="lnkAllFAQ" Font-Names="Sakal Marathi" runat="server" OnClick="lnkAllFAQ_Click" CssClass="form_lbl">३.उत्तरीत प्रश्न पहा .</asp:LinkButton>

                </asp:Panel>
            </center>
        </div>
    </div>
    <asp:Panel ID="mainpnl" runat="server" Width="100%" Height="100%">
        <div class="menu_center" style="overflow-x: hidden; overflow-y: auto">
            <asp:Panel ID="pnlQuestionGrid" runat="server" Height="300px" Visible="false" Width="100%" ScrollBars="Auto">
                <div class="menu_center" style="background-color: #3E73AC; align-items: center;">
                    <asp:RadioButtonList ID="rbtnqgridtype" runat="server" Font-Bold="true" Font-Names="Sakal Marathi" Font-Size="Medium" ForeColor="White" RepeatDirection="Horizontal" RepeatLayout="Flow" Height="20px" AutoPostBack="true" OnSelectedIndexChanged="rbtnqgridtype_SelectedIndexChanged">
                    </asp:RadioButtonList>
                </div>
                <br />
                <asp:GridView ID="grdQuestion" CssClass="grid" BorderStyle="solid" BorderWidth="1px" CellSpacing="3" BorderColor="Black" AutoGenerateColumns="False" CellPadding="1" Width="100%" runat="server" AllowPaging="True" OnPageIndexChanging="grdQuestion_PageIndexChanging" PageSize="10" OnSelectedIndexChanging="grdQuestion_SelectedIndexChanging" EmptyDataText="No Data Found">
                    <RowStyle BorderColor="#00C0C0" BorderStyle="Solid" BorderWidth="2px" Font-Names="Sakal Marathi" />
                    <Columns>
                        <asp:CommandField HeaderText="Select" ShowSelectButton="True" ControlStyle-Width="6%" ItemStyle-HorizontalAlign="Center"></asp:CommandField>

                        <asp:TemplateField HeaderText="अ.क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblSrNo" runat="server" Text='<%# bind("SrNo") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="center" Width="4%" />
                            <HeaderStyle HorizontalAlign="center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="id" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblsr_id" runat="server" Text='<%# bind("sr_id") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="center" Width="1%" />
                            <HeaderStyle HorizontalAlign="center" />
                        </asp:TemplateField>
                        <%-- <asp:TemplateField HeaderText="जिल्हा" >
                        <ItemTemplate>
                            <asp:Label ID="lblDistrict" runat="server" Text='<%# bind("district_name") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="10%"/>
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="तालुका">
                        <ItemTemplate>
                            <asp:Label ID="lblTaluka" runat="server" Text='<%# bind("taluka_name") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center"   Width="10%"/>
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="गाव">
                            <ItemTemplate>
                                <asp:Label ID="lblvillagename" runat="server" Text='<%# bind("village_name") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="center" Width="12%" />
                            <HeaderStyle HorizontalAlign="center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="प्रश्न दिनांक">
                            <ItemTemplate>
                                <asp:Label ID="lblQuesDate" runat="server" Text='<%# bind("qdate","{0:dd-MM-yyyy}") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="10%" />
                            <HeaderStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="प्रश्न">
                            <ItemTemplate>
                                <asp:Label ID="lblQuestion" runat="server" Text='<%# bind("question") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="center" Width="68%" />
                            <ItemStyle HorizontalAlign="center" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="उत्तर देणे" Visible="false">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkAnswer" CommandName="Answer" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" runat="server">उत्तर देणे</asp:LinkButton>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="center" />
                            <ItemStyle HorizontalAlign="center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="प्रश्न पुढे पाठविणे " Visible="false">
                            <ItemTemplate>

                                <asp:ImageButton ID="lnkback" Enabled="false" CommandName="Revert" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" runat="server" Height="25px" ImageUrl="Image/collapse.png" AlternateText="Back" ToolTip="प्रश्न  मागे पाठविणे "></asp:ImageButton>
                                <asp:ImageButton ID="lnkSee" Enabled="false" CommandName="Forword" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" runat="server" Height="25px" ImageUrl="Image/expand.png" AlternateText="Forword" ToolTip="प्रश्न पुढे पाठविणे "></asp:ImageButton>

                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="center" />
                            <ItemStyle HorizontalAlign="center" />
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <%--    <SelectedRowStyle CssClass="gridselectdrow" />--%>
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
            </asp:Panel>
        </div>
        <div class="clear">
        </div>
        <asp:Panel ID="pnlModule" runat="server" Width="100%" Height="180px" Visible="False" BorderStyle="Solid" BorderWidth="1px">
            <br />
            <div class="row">
                <div class="column_10">
                    <asp:Label ID="Label2" runat="server" Text="आज्ञावलीचे नाव :" Font-Bold="True" Font-Size="Medium" CssClass="form_lbl"></asp:Label>
                </div>
                <div class="column_18perwomargin">
                    <asp:DropDownList ID="ddlappname" runat="server" CssClass="form_txt_160" AutoPostBack="true" Enabled="false"></asp:DropDownList>
                </div>
                <div class="column_10">
                    <asp:Label ID="lblmodule" runat="server" Text="पर्याय :" Font-Bold="True" Font-Size="Medium" CssClass="form_lbl"></asp:Label>
                </div>
                <div class="column_18perwomargin">
                    <asp:DropDownList ID="ddlmodule" runat="server" CssClass="form_txt_160" AutoPostBack="true" Enabled="false"></asp:DropDownList>
                </div>
                <div class="column_10">
                    <asp:Label ID="Label3" runat="server" Text="उप पर्याय:" Font-Bold="True" Font-Size="Medium" CssClass="form_lbl"></asp:Label>
                </div>
                <div class="column_18perwomargin">
                    <asp:DropDownList ID="ddlsubmodule" runat="server" CssClass="form_txt_160" AutoPostBack="true" Enabled="false"></asp:DropDownList>
                </div>
            </div>

            <div class="clear_br">
            </div>
            <div class="row">
                <div class="column_10">
                    <asp:Label ID="Label4" runat="server" Text="फेरफार प्रकार:" Font-Bold="True" Font-Size="Medium" CssClass="form_lbl"></asp:Label>
                </div>
                <div class="column_18perwomargin">
                    <asp:TextBox ID="txtmuttype" runat="server" TabIndex="18" CssClass="form_txt_160" CausesValidation="True" MaxLength="10"
                        Enabled="false"></asp:TextBox>
                </div>
                <div class="column_10">
                    <asp:Label ID="Label5" runat="server" Text="फेरफार क्रमांक:" Font-Bold="True" Font-Size="Medium" CssClass="form_lbl"></asp:Label>
                </div>
                <div class="column_18perwomargin">
                    <asp:TextBox ID="TextMutxt" runat="server" TabIndex="18" CssClass="form_txt_160"
                        Enabled="false" CausesValidation="True" MaxLength="10"></asp:TextBox>
                </div>
                <div class="column_10">
                    <asp:Label ID="Label6" runat="server" Text="सर्वे क्रमांक:" Font-Bold="True" Font-Size="Medium" CssClass="form_lbl"></asp:Label>
                </div>
                <div class="column_18perwomargin">
                    <asp:TextBox ID="txtsurvey" runat="server" TabIndex="18" CssClass="form_txt_160" CausesValidation="True" MaxLength="10"
                        Enabled="false"></asp:TextBox>
                </div>
            </div>

            <div class="clear_br">
            </div>
            <div class="row">
                <asp:Panel ID="pnl" runat="server" Visible="false">
                    <div class="column_10">
                        <asp:Label ID="Label8" runat="server" Text="प्रश्नाचा प्रकार " Font-Bold="True" Font-Size="Medium" CssClass="form_lbl"></asp:Label>
                    </div>
                    <div class="column_18perwomargin">
                        <asp:TextBox ID="txtfaqtype" runat="server" TabIndex="18" CssClass="form_txt_160"
                            Enabled="false" CausesValidation="True" MaxLength="10"></asp:TextBox>
                    </div>
                    <div class="column_10">
                        <asp:Label ID="Label7" runat="server" Text="Remark" Font-Bold="True" Font-Size="Medium" CssClass="form_lbl"></asp:Label>
                        :
                    </div>
                    <div class="column_40">
                        <asp:TextBox ID="txtgrdremark" runat="server" TabIndex="18" CssClass="form_txt_160" CausesValidation="True" MaxLength="10"
                            Enabled="false" Height="18px" TextMode="MultiLine" Width="545px"></asp:TextBox>
                    </div>

                </asp:Panel>
            </div>

            <div class="clear_br">
            </div>

            <div class="row">
                <asp:Label ID="Label1" runat="server" Font-Names="Sakal Marathi" CssClass="form_lbl" Text="प्रश्नासोबत जोडलेल्या Screenshot पाहण्यासाठी खालील लिंकवर  क्लिक करा : "></asp:Label>

            </div>

            <center>
                <div class="row">
                    <table style="width: 100%;">
                        <tr>
                            <td style="text-align: left; width: 20%;">
                                <asp:LinkButton ID="Lbtnfile1" runat="server" CssClass="bluebtn" Font-Underline="True" Enabled="False" OnClick="Lbtnfile1_Click" Visible="false"></asp:LinkButton></td>
                            <td style="text-align: left; width: 20%;">
                                <asp:LinkButton ID="Lbtnfile2" runat="server" CssClass="bluebtn" Font-Underline="True" Enabled="False" OnClick="Lbtnfile2_Click" Visible="false"></asp:LinkButton></td>
                            <td style="text-align: left; width: 20%;">
                                <asp:LinkButton ID="Lbtnfile3" runat="server" CssClass="bluebtn" Font-Underline="True" Enabled="False" OnClick="Lbtnfile3_Click" Visible="false"></asp:LinkButton></td>
                            <td style="text-align: left; width: 20%;">
                                <asp:LinkButton ID="Lbtnfile4" runat="server" CssClass="bluebtn" Font-Underline="True" Enabled="False" OnClick="Lbtnfile4_Click" Visible="false"></asp:LinkButton></td>
                            <td style="text-align: left; width: 20%;">
                                <asp:LinkButton ID="Lbtnfile5" runat="server" CssClass="bluebtn" Font-Underline="True" Enabled="False" OnClick="Lbtnfile5_Click" Visible="false"></asp:LinkButton></td>

                        </tr>
                    </table>
                </div>
            </center>

            <div class="clear">
            </div>
            <div class="row" style="height: 40px;">
                <center>
                    <asp:Button ID="btn" runat="server" Text="प्रश्नांचे वर्गीकरण करणे " OnClick="btn_Click" />
                    <asp:Button ID="btnAnswer" runat="server" Text="उत्तर देणे " OnClick="btnAnswer_Click" Enabled="false" />
                    <asp:Button ID="btnForword" runat="server" Text="प्रश्न पुढे पाठवणे" OnClick="btnForword_Click" Enabled="false" />
                    <asp:Button ID="btnRevert" runat="server" Text="प्रश्न मागे पाठवणे " OnClick="btnRevert_Click" Enabled="false" Visible="false" />
                </center>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlMiddle" runat="server" Height="200px" Visible="false" Width="100%">
            <asp:Panel runat="server" ID="PnlSelect" Visible="false" Width="100%">
                <div style="text-align: left;">
                    <asp:Label ID="lblAnswer" runat="server" Font-Names="Sakal Marathi" Text="उत्तर : " Font-Bold="true"></asp:Label><br />
                    <asp:TextBox ID="txtAnswer" runat="server" Font-Names="Sakal Marathi" TextMode="MultiLine" Height="120px" Width="100%" Font-Bold="true" MaxLength="100"></asp:TextBox>
                    <asp:RegularExpressionValidator runat="server" ID="valInput"
                        ControlToValidate="txtAnswer"
                        ValidationExpression="^[\s\S]{0,100}$"
                        ErrorMessage="Please enter a maximum of 100 characters"
                        Display="Dynamic">*</asp:RegularExpressionValidator>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlforword" runat="server" Height="150px" Visible="false" Width="100%">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 100%; text-align: left;">
                            <asp:Label ID="lbllevel" runat="server" Font-Bold="true">प्रश्न पुढे पाठवणे </asp:Label>

                            <asp:DropDownList ID="ddllist" runat="server" CssClass="form_txt_160">
                                <asp:ListItem>Select</asp:ListItem>
                                <asp:ListItem>DBA</asp:ListItem>
                                <asp:ListItem>DDE</asp:ListItem>
                                <asp:ListItem>SCO</asp:ListItem>
                                <asp:ListItem>NIC</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100%; text-align: left;" valign="top">
                            <asp:Label ID="lblremark" runat="server" Text="Remark:" Font-Bold="true"></asp:Label>
                            <br />
                            <asp:TextBox ID="Textremark" runat="server" Font-Names="Sakal Marathi" TextMode="MultiLine" Height="50px" Width="100%" MaxLength="1000"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <div class="menu_center">
                <br />
                <asp:Button ID="btnSave" runat="server" Font-Names="Sakal Marathi" Text="साठवा" Height="31px" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" Font-Names="Sakal Marathi" Text="रद्द करा" Height="31px" OnClick="btnCancel_Click1" />
            </div>
        </asp:Panel>
    </asp:Panel>

    <div class="menu_center">
        <asp:Panel ID="pnlFAQ" runat="server" Height="410px" Visible="false" Width="100%" ScrollBars="Auto">
            <div style="background-color: #315375; align-items: center; vertical-align: top;">
                <asp:RadioButtonList ID="rbtqtype" runat="server" Font-Bold="true" Font-Names="Sakal Marathi" ForeColor="White" RepeatDirection="Horizontal" Height="15px" AutoPostBack="true" OnSelectedIndexChanged="rbtqtype_SelectedIndexChanged">
                </asp:RadioButtonList>
            </div>
            <br />
            <asp:GridView ID="grdFAQ" CssClass="grid" BorderStyle="solid" BorderWidth="1px" CellSpacing="3" BorderColor="Black" AutoGenerateColumns="False" CellPadding="1" Width="100%" runat="server" AllowPaging="True" OnPageIndexChanging="grdFAQ_PageIndexChanging" OnRowCommand="grdFAQ_RowCommand">
                <RowStyle BorderColor="#00C0C0" BorderStyle="Solid" BorderWidth="2px" Font-Names="Sakal Marathi" />
                <FooterStyle Font-Names="Sakal Marathi" />
                <HeaderStyle CssClass="gridheader" />
                <Columns>
                    <asp:TemplateField HeaderText="अ.क्रमांक">
                        <ItemTemplate>
                            <asp:Label ID="lblSrNo" runat="server" Text='<%# bind("SrNo") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="2%" />
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="प्रश्न दिनांक" Visible="false">
                        <ItemTemplate>
                            <asp:Label ID="lblQuesDate" runat="server" Text='<%# bind("qdate","{0:dd-MM-yyyy}") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="5%" />
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                   
                    <%-- <asp:TemplateField HeaderText="जिल्हा">
                        <ItemTemplate>
                            <asp:Label ID="lblDistrict" runat="server" Text='<%# bind("district_name") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="तालुका">
                        <ItemTemplate>
                            <asp:Label ID="lblTaluka" runat="server" Text='<%# bind("taluka_name") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderText="गाव">
                        <ItemTemplate>
                            <asp:Label ID="lblvillagename" runat="server" Text='<%# bind("village_name") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="center" Width="8%" />
                        <HeaderStyle HorizontalAlign="center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="प्रश्नाचा  प्रकार" Visible="false">
                        <ItemTemplate>
                            <asp:Label ID="lblvillagename" runat="server" Text='<%# bind("qtype") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="center" />
                        <HeaderStyle HorizontalAlign="center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="प्रश्न">
                        <ItemTemplate>
                            <asp:Label ID="lblQues" runat="server" Text='<%# bind("qstn_txt") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="30%" />
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="उत्तर">
                        <ItemTemplate>
                            <asp:Label ID="lblAnswer" runat="server" Text='<%# bind("ans_txt") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="30%" />
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="उत्तर दिनांक" >
                        <ItemTemplate>
                            <asp:Label ID="lblAnsDate" runat="server" Text='<%# bind("adate" ,"{0:dd-MM-yyyy}") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="7%" />
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="उत्तर देणारा" >
                        <ItemTemplate>
                            <asp:Label ID="lblbyanswer" runat="server" Text='<%# bind("ansby") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="12%" />
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                </Columns>
                <FooterStyle CssClass="gridfooter" />
                <PagerStyle CssClass="gridpager" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>
            &nbsp;
        </asp:Panel>
    </div>
    <div class="menu_center">
        <asp:Panel ID="pnlNonAnswer" runat="server" Visible="false" Height="320px" Width="100%" ScrollBars="Auto">
            <asp:GridView ID="gvnonanswer" CssClass="grid" BorderStyle="solid" BorderWidth="1px" CellSpacing="3" BorderColor="Black" AutoGenerateColumns="False" CellPadding="1" runat="server" Width="100%" AllowPaging="True" OnPageIndexChanging="gvnonanswer_PageIndexChanging" OnRowCommand="gvnonanswer_RowCommand">
                <RowStyle BorderColor="#00C0C0" BorderStyle="Solid" BorderWidth="2px" Font-Names="Sakal Marathi" />
                <FooterStyle Font-Names="Sakal Marathi" />
                <HeaderStyle CssClass="gridheader" />
                <Columns>
                    <asp:TemplateField HeaderText="अ.क्रमांक">
                        <ItemTemplate>
                            <asp:Label ID="lblSrNo" runat="server" Text='<%# bind("SrNo") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="3%" />
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="गाव">
                        <ItemTemplate>
                            <asp:Label ID="lblvillagename" runat="server" Text='<%# bind("village_name") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="center" Width="10%" />
                        <HeaderStyle HorizontalAlign="center" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="प्रश्न दिनांक">
                        <ItemTemplate>
                            <asp:Label ID="lblQuesDate" runat="server" Text='<%# bind("qdate","{0:dd-MM-yyyy}") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="10%" />
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="प्रश्न पुढे पाठविलेला दिनांक" >
                        <ItemTemplate>
                            <asp:Label ID="lblforwordedDate" runat="server" Text='<%# bind("bydate","{0:dd-MM-yyyy}") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="10%" />
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="प्रश्न">
                        <ItemTemplate>
                            <asp:Label ID="lblQues" runat="server" Text='<%# bind("qstn_txt") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="45%" />
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="REMARK">
                        <ItemTemplate>
                            <asp:Label ID="lblQues" runat="server" Text='<%# bind("remark") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="20%" />
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="प्रश्न कोणाकडे आहे ?">
                        <ItemTemplate>
                            <asp:Label ID="lbluserlevel" runat="server" Text='<%# bind("user_type") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="center" Width="10%" />
                        <HeaderStyle HorizontalAlign="center" />
                    </asp:TemplateField>

                </Columns>
                <FooterStyle CssClass="gridfooter" />
                <PagerStyle CssClass="gridpager" />
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>
        </asp:Panel>
    </div>
    <asp:HiddenField ID="hfOperation" runat="server" />
    <asp:Panel ID="pnlAddEdit" runat="server" BorderStyle="Solid" BorderWidth="1px"
        Height="160px" Width="60%">
        <table cellpadding="0" cellspacing="0" class="tablepopup" style="width: 100%">
            <tr style="background-color: lightblue">
                <td colspan="2" style="height: 30px; color: black; font-weight: bold; font-size: larger"
                    align="center">
                    <div class="row">
                        <asp:Label ID="lblcat" runat="server" Text=" प्रश्नांचे वर्गीकरण करा :" CssClass="form_lbl" Font-Size="Medium"></asp:Label>
                    </div>
                </td>
            </tr>
            <tr style="background-color: white">
                <td colspan="2">
                    <center>
                        <asp:Panel ID="panel_application" runat="server">
                            <div>
                                <asp:RadioButtonList ID="rbtnquestiontype" runat="server" RepeatDirection="Horizontal" Height="26px" Width="100%" OnSelectedIndexChanged="rbtnquestiontype_SelectedIndexChanged" AutoPostBack="true">
                                </asp:RadioButtonList>
                            </div>
                        </asp:Panel>
                    </center>
                </td>
            </tr>
            <tr style="background-color: white">
                <td align="center" style="height: 100px;">
                    <div style="font-family: Arial; font-size: 12pt; text-align: center;">

                        <asp:Label ID="lblmsg" runat="server" CssClass="form_lbl" ForeColor="Red"></asp:Label>
                        <br />
                        <asp:Label ID="lblpopup" runat="server" Text="तुम्हाला या प्रश्नांचे  उत्तर देता येणे शक्य आहे काय?" Font-Names="Sakal Marathi" Font-Bold="true"></asp:Label>
                    </div>
                    <br />
                    <asp:Button ID="btnyes" runat="server" Text="होय" Width="77px" Font-Names="Sakal Marathi" OnClick="btnyes_Click" Enabled="false" />
                    &nbsp;&nbsp;&nbsp;&nbsp; 
                        <asp:Button ID="btnNo" runat="server" Text="नाही " Width="77px" Font-Names="Sakal Marathi" OnClick="btnNo_Click" Enabled="false" />
                    &nbsp;&nbsp;&nbsp;&nbsp; 
                    <asp:Button ID="btncanclepop" runat="server" Text="रद्द करा" Width="77px" Font-Names="Sakal Marathi" OnClick="btncanclepop_Click" />

                </td>
            </tr>
        </table>
        <br />
    </asp:Panel>
    <asp:LinkButton ID="lnkFake" runat="server"></asp:LinkButton>
    <cc1:ModalPopupExtender ID="Modalpopup" runat="server" PopupControlID="pnlAddEdit" TargetControlID="lnkFake"
        BackgroundCssClass="modalBackground" Y="-10">
    </cc1:ModalPopupExtender>
</asp:Content>

