<%@ Page Title="ई फेरफार प्रश्नमंच" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="pgMenu.aspx.cs" Inherits="pgMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        function confirm_delete() {
            if (confirm("निवडलेला सर्वे क्रमांक काढून टाकायचा काय ? ") == true)
            {
                document.getElementById("<%= HiddenField1.ClientID %>").value = "true";
                return true;
            }
            else {
                document.getElementById("<%= HiddenField1.ClientID %>").value = "false";
                return false;
            }
            return false;
        }
    </script>
    <br />
     <div class="pnl" runat="server" id="div_links" style="height: 25px; vertical-align: central;">
            <div class="menu_center">
                <asp:Panel ID="pnlLinks" runat="server" Visible="true" >
                    <asp:LinkButton ID="lnkQuestion" Font-Names="Sakal Marathi" runat="server" OnClick="lnkQuestion_Click" CssClass="form_lbl" Font-Underline="false" Font-Size="Medium">१. प्रश्न विचारा</asp:LinkButton>&nbsp;&nbsp;&nbsp;
                    <asp:LinkButton ID="lnkFindAnswer" Font-Names="Sakal Marathi" runat="server" OnClick="lnkFindAnswer_Click" CssClass="form_lbl" Font-Underline="false" Font-Size="Medium">२. उत्तर पहा</asp:LinkButton>&nbsp;&nbsp;&nbsp;
                    <asp:LinkButton ID="lnkAllFAQ" Font-Names="Sakal Marathi" runat="server" OnClick="lnkAllFAQ_Click" CssClass="form_lbl" Visible="false" Font-Underline="false" Font-Size="Medium">३. FAQ पहा</asp:LinkButton>
                     <asp:LinkButton ID="lnlnotans" Font-Names="Sakal Marathi" runat="server"  CssClass="form_lbl" OnClick="lnlnotans_Click"  Font-Underline="false" Font-Size="Medium" >३. अनुत्तरीत प्रश्न पहा</asp:LinkButton>&nbsp;&nbsp;&nbsp;
                </asp:Panel>
            </div>
        </div>
     <div class="clear_br">
        </div>
     <asp:Panel ID="mainpnl" runat="server" Width="100%" Height="100%">
         <asp:Panel ID="pnlModule" runat="server" Width="100%" Height="40px" >               
                        <div class="column_10">
                            <asp:Label ID="Label2" runat="server" Text="आज्ञावलीचे नाव :" Font-Bold="True" Font-Size="Medium" CssClass="form_lbl"></asp:Label>
                        </div>
                        <div class="column_18perwomargin">
                            <asp:DropDownList ID="ddlappname" runat="server" Width="160px" CssClass="form_txt_160" OnSelectedIndexChanged="ddlappname_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </div>
                        <div class="column_10">
                            <asp:Label ID="lblcategory" runat="server" Text="पर्याय :" Font-Bold="True" Font-Size="Medium" CssClass="form_lbl"></asp:Label>
                        </div>
                        <div class="column_18perwomargin">
                            <asp:DropDownList ID="ddlmodule" runat="server"  Width="160px" CssClass="form_txt_160" OnSelectedIndexChanged="ddlmodule_SelectedIndexChanged" AutoPostBack="true" Enabled="false"></asp:DropDownList>
                        </div>
                        <div class="column_10">
                            <asp:Label ID="Label3" runat="server" Text="उप पर्याय:" Font-Bold="True" Font-Size="Medium" CssClass="form_lbl"></asp:Label>
                        </div>
                        <div class="column_18perwomargin">
                            <asp:DropDownList ID="ddlsubmodule" runat="server" Width="160px" CssClass="form_txt_160" AutoPostBack="true" OnSelectedIndexChanged="ddlsubmodule_SelectedIndexChanged" Enabled="false"></asp:DropDownList>
                        </div>               
         
             </asp:Panel>
         <div class="clear_br">
        </div>
               <div class="pnl_new" runat="server" id="div_ques" visible="false">               
                <div>
                    <div class="clear_br">
                    </div>
                    <div class="column_10">
                        <asp:Label ID="Label24" runat="server" CssClass="form_lbl">गाव : </asp:Label>
                    </div>
                    <div class="column_18perwomargin">
                        <asp:DropDownList ID="ddlVillage" runat="server" AutoPostBack="true" CssClass="form_txt_160"
                            OnSelectedIndexChanged="ddlVillage_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                    <div class="column_10">
                        <asp:Label ID="lbledittype" runat="server" Text="फेरफार प्रकार:" CssClass="form_lbl"></asp:Label>
                    </div>
                    <div class="column_18perwomargin">
                        <asp:DropDownList ID="dlledittype" runat="server" TabIndex="4" CssClass="form_txt_160" OnSelectedIndexChanged="dlledittype_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                    <div class="column_10">
                        <asp:Label ID="Label5" runat="server" Text="फेरफार क्रमांक:" CssClass="form_lbl"></asp:Label>
                    </div>
                    <div class="column_18perwomargin">
                        <asp:TextBox ID="TextMutxt" runat="server" TabIndex="18" CssClass="form_txt_160"
                            CausesValidation="True" MaxLength="10" ToolTip="कृपया फेरफार क्रमांक टाका"></asp:TextBox>
                    </div>
                </div>
                <div class="clear_br">
                </div>
                <div class="pnl_row">
                    <div class="column_10">
                        <asp:Label ID="Label25" runat="server" CssClass="form_lbl">सर्वे क्रमांक:</asp:Label>
                    </div>
                    <div class="column_18perwomargin">
                        <asp:TextBox ID="txtsurvey" runat="server" TabIndex="18" CssClass="form_txt_160" CausesValidation="True" MaxLength="10"
                            ToolTip="कृपया सर्वे क्रमांक टाका"></asp:TextBox>
                    </div>
                    <div>
                        <asp:Button ID="btnSearchSurveyNo" Text="सर्वे क्रमांक शोधा" runat="server" OnClick="btnSearchSurveyNo_Click"
                            ToolTip="सर्वे क्रमांक शोधा" TabIndex="19" CssClass="form_lbl" />
                        <asp:Button ID="Button2" runat="server" CssClass="form_lbl" OnClick="Button2_Click"
                            Text=" अक्षरी ७/१२ सर्वे क्रमांक शोधा" ToolTip=" अक्षरी ७/१२ सर्वे क्रमांक शोधा" Visible="false" />
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtsurvey"
                            ErrorMessage="enter number only" ValidationExpression="[0-9]|[1-9][0-9]|1[0-9][0-9]|2[0-4][0-9]|25[0-5]"
                            ValidationGroup="a" Visible="False" CssClass="form_lbl"></asp:RegularExpressionValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtmutno"
                            ErrorMessage="enter number only" ValidationExpression="[0-9]|[1-9][0-9]|1[0-9][0-9]|2[0-4][0-9]|25[0-5]"
                            CssClass="form_lbl" ValidationGroup="a" Visible="False"></asp:RegularExpressionValidator>

                        <asp:Label ID="Lblmsg2" runat="server" CssClass="form_lbl_red" ForeColor="Red" Visible="False"></asp:Label>
                        <asp:Label ID="Label11" runat="server" Text="सर्व्हे क्रमांक :" CssClass="form_lbl"
                            Visible="false"></asp:Label>
                        <asp:Label ID="Labelsurvy" runat="server" CssClass="form_lbl" Visible="false"></asp:Label>


                    </div>
                </div>
                <div class="pnl_row">
                    <asp:TextBox ID="txtpin1" runat="server" Visible="false" Enabled="False"></asp:TextBox>
                    <asp:TextBox ID="txtpin2" runat="server" Width="30px" Visible="false" Enabled="False"></asp:TextBox>
                    <asp:TextBox ID="txtpin3" runat="server" Width="30px" Visible="false" Enabled="False"></asp:TextBox>
                    <asp:TextBox ID="txtpin4" runat="server" Width="30px" Visible="false" Enabled="False"></asp:TextBox>
                    <asp:TextBox ID="txtpin5" runat="server" Width="30px" Visible="false" Enabled="False"></asp:TextBox>
                    <asp:TextBox ID="txtpin6" runat="server" Width="30px" Visible="false" Enabled="False"></asp:TextBox>
                    <asp:TextBox ID="txtpin7" runat="server" Width="30px" Visible="false" Enabled="False"></asp:TextBox>
                    <asp:TextBox ID="txtpin8" runat="server" Width="30px" Visible="false" Enabled="False"></asp:TextBox>
                </div>
                <div class="clear_br">
                </div>
                <asp:Panel ID="pnlInfo" runat="server" Height="100px" ScrollBars="Auto" CssClass="bs_pnl"
                    Width="100%" Visible="false">
                    <div style="float:left;width:80%;">
                    <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
                        CssClass="grid" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging"
                        BorderStyle="solid" BorderWidth="1px" CellSpacing="3" BorderColor="Black" Width="100%" style="margin-bottom: 0px">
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
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्वे क्रमांक">
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                                        CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                        CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                        CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                        CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                        CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                        CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                        CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                        CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                        CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                        <PagerStyle CssClass="gridpager" />
                        <SelectedRowStyle CssClass="gridselectdrow" />
                        <HeaderStyle CssClass="gridheader" />
                        <RowStyle CssClass="gridrow" />
                    </asp:GridView>
                        </div>
                    <div style="float:right;width:20%;">
                        <center>
                           <span><strong>निवडलेले सर्वे क्रमांक </strong> </span><br />
                             <asp:ListBox ID="lstboxsurvey" runat="server" Width="100px" Height="100px"  OnSelectedIndexChanged="lstboxsurvey_SelectedIndexChanged" Font-Names="Sakal Marathi" AutoPostBack="true"></asp:ListBox>
                            </center>
                    </div>
                </asp:Panel>
              
                <div class="clear_br">
                    <hr />
                </div>
                <div class="pnl_row">
                    <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" CssClass="bs_pnl"
                        Width="100%">
                    
                            <asp:Label ID="Label4" runat="server" Text="कृपया .jpg/.jpeg/.png/.pdf  या प्रकाराची फाईल/screenshot अपलोड  करा ." Font-Bold="true"></asp:Label>
                         <asp:Label ID="Label6" runat="server" Text="प्रत्येक फाईल maximum 2MB पर्यंत अपलोड करू शकता " Font-Bold="true"  ></asp:Label>
                      
                        <table width="100%">
                            <tr>
                                <td style="height: 30px; width: 10%;">
                                    <asp:CheckBox ID="CheckBox1" runat="server" Text="फाईल  1." CssClass="form_lbl" OnCheckedChanged="CheckBox1_CheckedChanged" AutoPostBack="True" />
                                </td>
                                <td width="90%">
                                    <asp:FileUpload ID="FileUpload1" runat="server" Width="35%" Enabled="False" />
                                    <asp:Button runat="server" ID="UploadButton" Text="अपलोड करा" CssClass="form_lbl"
                                        OnClick="UploadButton_Click" Width="120px" Enabled="False" />
                                    <asp:Label runat="server" ID="StatusLabel" Text="Upload status: " CssClass="form_lbl" ForeColor="#00C000" />
                                </td>
                            </tr>
                            <tr>
                                <td style="height: 30px; width: 12%;">
                                    <asp:CheckBox ID="CheckBox2" runat="server" Text="फाईल  2." CssClass="form_lbl" OnCheckedChanged="CheckBox2_CheckedChanged" AutoPostBack="True" />
                                </td>
                                <td width="70%">
                                    <asp:FileUpload ID="FileUpload2" runat="server" Width="35%" Enabled="False" />
                                    <asp:Button runat="server" ID="UploadButton2" Text="अपलोड करा" CssClass="form_lbl"
                                        Width="120px" Enabled="False" OnClick="UploadButton2_Click" />
                                    <asp:Label runat="server" ID="StatusLabel2" Text="Upload status: " CssClass="form_lbl" ForeColor="#00C000" />

                                </td>

                            </tr>
                            <tr style="height: 30px;">
                                <td style="width: 12%">
                                    <asp:CheckBox ID="CheckBox3" runat="server" Text="फाईल  3." CssClass="form_lbl" OnCheckedChanged="CheckBox3_CheckedChanged" AutoPostBack="True" />
                                </td>
                                <td>
                                    <asp:FileUpload ID="FileUpload3" runat="server" Width="35%" Enabled="False" />
                                    <asp:Button runat="server" ID="UploadButton3" Text="अपलोड करा" CssClass="form_lbl"
                                        Width="120px" Enabled="False" OnClick="UploadButton3_Click" />
                                    <asp:Label runat="server" ID="StatusLabel3" Text="Upload status: " CssClass="form_lbl" ForeColor="#00C000" />

                                </td>

                            </tr>
                            <tr style="height: 30px;">
                                <td style="width: 12%">
                                    <asp:CheckBox ID="CheckBox4" runat="server" Text="फाईल  4." CssClass="form_lbl" OnCheckedChanged="CheckBox4_CheckedChanged" AutoPostBack="True" />
                                </td>
                                <td width="70%">

                                    <asp:FileUpload ID="FileUpload4" runat="server" Width="35%" Enabled="False" />
                                    <asp:Button runat="server" ID="UploadButton4" Text="अपलोड करा" CssClass="form_lbl"
                                        Width="120px" Enabled="False" OnClick="UploadButton4_Click" />
                                    <asp:Label runat="server" ID="StatusLabel4" Text="Upload status: " CssClass="form_lbl" ForeColor="#00C000" />

                                </td>

                            </tr>
                            <tr style="height: 20px;">
                                <td style="height: 20px; width: 12%;">
                                    <asp:CheckBox ID="CheckBox5" runat="server" Text="फाईल 5." CssClass="form_lbl" OnCheckedChanged="CheckBox5_CheckedChanged" AutoPostBack="True" />
                                </td>
                                <td width="70%">

                                    <asp:FileUpload ID="FileUpload5" runat="server" Width="35%" Enabled="False" />

                                    <asp:Button runat="server" ID="UploadButton5" Text="अपलोड करा" CssClass="form_lbl"
                                        Width="120px" Enabled="False" OnClick="UploadButton5_Click" />
                                    <asp:Label runat="server" ID="StatusLabel5" Text="Upload status: " CssClass="form_lbl" ForeColor="#00C000" />


                                </td>

                            </tr>


                        </table>
                    </asp:Panel>
                </div>
                <div class="clear_br">
                </div>
                <div class="pnl_row">
                    <div class="row">
                        <asp:Label ID="Label1" runat="server" Font-Names="Sakal Marathi" Text="प्रश्न : " CssClass="form_lbl"></asp:Label>
                          <asp:Label ID="Label8" runat="server" ForeColor="red" Text="*"></asp:Label>
             
                        <asp:RequiredFieldValidator ID="rfvtxtquestion" runat="server" ErrorMessage="कृपया प्रश्न भरा" ControlToValidate="txtQuestion" ValidationGroup="save">

                        </asp:RequiredFieldValidator>
                    </div>
                    <div class="row">
                        <asp:TextBox ID="txtQuestion" runat="server" Font-Names="Sakal Marathi" TextMode="MultiLine" MaxLength="2000"
                            Height="159px" Width="98%" BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" Font-Bold="true" ValidationGroup="save"></asp:TextBox><br />
                        
                    </div>
                </div>
                <div class="clear_br">
                </div>
                <div class="pnl_row">
                    <div class="menu_center">
                        <center>
                            <asp:Label ID="lblMsg" runat="server" CssClass="form_lbl_red" ForeColor="Red" Visible="False"></asp:Label>
                            <br />
                            <asp:Button ID="btnSave" runat="server" Font-Names="Sakal Marathi" Text="साठवा" Height="31px"
                                OnClick="btnSave_Click" ValidationGroup="save" />
                            <asp:Button ID="btnCancel" runat="server" Font-Names="Sakal Marathi" Text="रद्द करा"
                                Height="31px" OnClick="btnCancel_Click" />
                        </center>
                    </div>
                </div>
            </div>
          <div class="menu_center">
                <asp:Panel ID="pnlAnswerGrid" runat="server" Height="400px" Visible="false" Width="100%" ScrollBars="Auto">
                     <asp:GridView ID="grdQuestion" CssClass="grid" BorderStyle="solid" BorderWidth="1px" CellSpacing="3" BorderColor="Black" AutoGenerateColumns="False" CellPadding="1" Width="100%"
                        runat="server" OnRowCommand="grdQuestion_RowCommand" AllowPaging="True" OnPageIndexChanging="grdQuestion_PageIndexChanging" OnSelectedIndexChanged="grdQuestion_SelectedIndexChanged">
                        <RowStyle BorderColor="#00C0C0" BorderStyle="Solid" BorderWidth="2px" Font-Names="Sakal Marathi" />
                        <Columns>
                            <asp:TemplateField HeaderText="अ.क्रमांक">
                                <ItemTemplate>
                                    <asp:Label ID="lblSrNo" runat="server" Text='<%# bind("SrNo") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="center"  Width="3%" />
                                <HeaderStyle HorizontalAlign="center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="id" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblsr_id" runat="server" Text='<%# bind("sr_id") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="गाव">
                                <ItemTemplate>
                                    <asp:Label ID="lblvillagename" runat="server" Text='<%# bind("village_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="center" Width="10%" />
                                <HeaderStyle HorizontalAlign="center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="प्रश्न">
                                <ItemTemplate>
                                    <asp:Label ID="lblQuestion" runat="server" Text='<%# bind("question") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="center" />
                                <ItemStyle HorizontalAlign="center"  Width="70%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="उत्तर पहा">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkAnswer" CommandName="Answer" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"
                                        runat="server">उत्तर पहा</asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="center" />
                                <ItemStyle HorizontalAlign="center"  Width="15%"/>
                            </asp:TemplateField>
                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                        <PagerStyle CssClass="gridpager" />

                        <HeaderStyle CssClass="gridheader" />
                        <RowStyle CssClass="gridrow" />
                    </asp:GridView>
                </asp:Panel>
            </div>
            <div class="clear_br">
            </div>
            <div  runat="server" id="div_Answer" visible="false" style="height: 200px">

                <div class="row">
                    <asp:Label ID="lblAnswer" runat="server" Font-Names="Sakal Marathi" Font-Bold="true" Text="उत्तर : "></asp:Label>
                </div>
                <div class="row">
                    <asp:TextBox ID="txtAnswer" runat="server" Font-Names="Sakal Marathi" TextMode="MultiLine" Font-Bold="true"
                        Width="100%" Height="146px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" Enabled="false"></asp:TextBox>
                </div>

            </div>
            <div class="menu_row">
                <div class="menu_center">
                    <asp:Panel ID="pnlFAQ" runat="server" Visible="false" Height="600px" Width="100%" ScrollBars="Auto">
                        <asp:GridView ID="grdFAQ" CssClass="grid" BorderStyle="solid" BorderWidth="1px" CellSpacing="3" BorderColor="Black" AutoGenerateColumns="False" CellPadding="1" runat="server" Width="100%" AllowPaging="True" OnPageIndexChanging="grdFAQ_PageIndexChanging" OnRowCommand="grdFAQ_RowCommand">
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
                                <asp:TemplateField HeaderText="प्रश्न दिनांक" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblQuesDate" runat="server" Text='<%# bind("qdate","{0:dd-MM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center"  Width="10%" />
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="उत्तर दिनांक" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAnsDate" runat="server" Text='<%# bind("adate" ,"{0:dd-MM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="जिल्हा">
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
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="गाव">
                                    <ItemTemplate>
                                        <asp:Label ID="lblvillagename" runat="server" Text='<%# bind("village_name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="center" Width="100px" />
                                    <HeaderStyle HorizontalAlign="center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="प्रश्न">
                                    <ItemTemplate>
                                        <asp:Label ID="lblQues" runat="server" Text='<%# bind("qstn_txt") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="उत्तर">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAnswer" runat="server" Text='<%# bind("ans_txt") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                                    <HeaderStyle HorizontalAlign="Center" />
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
                <div class="menu_center">
                    <asp:Panel ID="pnlNonAnswer" runat="server" Visible="false" Height="400px" Width="100%" ScrollBars="Auto">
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
                                    <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="center"  Width="10%" />
                                    <HeaderStyle HorizontalAlign="center" />
                                </asp:TemplateField>                        
                               
                                 <asp:TemplateField HeaderText="प्रश्न दिनांक">
                                    <ItemTemplate>
                                        <asp:Label ID="lblQuesDate" runat="server" Text='<%# bind("qdate","{0:dd-MM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center"  Width="10%"/>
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
                                    <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="65%"  />
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText=" REMARK ">
                                    <ItemTemplate>
                                        <asp:Label ID="lblQues" runat="server" Text='<%# bind("remark") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" Width="65%"  />
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="प्रश्न कोणाकडे आहे ?">
                                    <ItemTemplate>
                                        <asp:Label ID="lbluserlevel" runat="server" Text='<%# bind("user_type") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="center"  Width="10%" />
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
            </div>
  </asp:Panel>
        <asp:HiddenField ID="hfoperation" runat="server" />
            <asp:HiddenField ID="HiddenField1" runat="server" />
</asp:Content>

