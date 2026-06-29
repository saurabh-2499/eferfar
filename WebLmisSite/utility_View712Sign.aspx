<%@ Page Language="C#" AutoEventWireup="true" Async="true" MasterPageFile="~/InnerMaster.master" MaintainScrollPositionOnPostback="true"  CodeFile="utility_View712Sign.aspx.cs" Inherits="View712Sign" Title="७/१२ पाहुन सर्व्हे/गट क्रमांक कन्फर्म किंवा एडिट साठी मार्क करणे" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
    <html xmlns="http://www.w3.org/1999/xhtml">

    <script type="text/javascript">


        function closeMe() {
            window.close();
        }

        function confirm_survey() {

            if (document.getElementById("<%= txtsurvey.ClientID %>").value == "") {
                 alert(' सर्व्हे क्रमांक भरा ');
                 return false;
             }

         }

    </script>

    <script type="text/javascript" language="javascript">


        function Activex() {
            try {

                var certificte = new ActiveXObject("pdfSigner.Class1");

                var c = certificte.certificate_token();
                var pk = '<%= Session["pk"].ToString() %>';


                if (c.split('#')[0] == pk) {

                    var flag = '<%= Session["IsSigned"].ToString() %>';

                     if (flag == 'True') {


                         var cnc = document.getElementById("<%= hfconcatnatestr.ClientID %>").value;
                            var sevarth = '<%= Session["pk"].ToString() %>';
                            var cert = new ActiveXObject("pdfSigner.Class1");

                            document.getElementById("<%= hfSignDataString.ClientID %>").value = cert.SignDataString(cnc, sevarth);
                        }

                    alert("कृपया, \"साईन करा\" या बटनावर पुन्हा क्लिक करा.");
                    }
                    else {
                        alert('तुम्ही चुकीची डिजिटल सिग्नेचर वापरात आहात..');
                    }
                }
                catch (ex) {
                    //alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);


                }
            }


    </script>

    <link href="CSS/StyleSheet.css" rel="stylesheet" type="text/css" charset="utf-8" />

    <body>

        <div>


            <div class="row">
                <asp:Button ID="btnSkip" Visible="false" runat="server" Text="Skip >>>" Height="51px" Width="98px" BackColor="#FF3300" OnClientClick="closeMe();" />
                <asp:Label ID="lblMessage" runat="server" CssClass="form_lbl" ForeColor="#CC0000"></asp:Label>
                <center>

                    <div class="column_margin5p ">
                        <asp:Label ID="Label24" runat="server" CssClass="form_lbl">गाव : </asp:Label>
                    </div>
                    <div class="column_10per_womargin">
                        <asp:Label ID="lblVillageName" runat="server" Text=""></asp:Label>
                        <asp:DropDownList ID="ddlVillage" runat="server" Width="100px" OnSelectedIndexChanged="ddlVillage_SelectedIndexChanged" AutoPostBack="True">
                        </asp:DropDownList><br />
                        <br />
                        <%--<asp:RequiredFieldValidator ID="rfvddlmut" runat="server" ControlToValidate="ddlVillage" InitialValue="--निवडा--" SetFocusOnError="true"
                                                    CssClass="form_lbl" ErrorMessage="गाव निवडा...!!!" ValidationGroup="Valid" ></asp:RequiredFieldValidator>--%>
                    </div>


                    <div class="column_10per_womargin" style="text-align: left;">
                        <asp:RadioButtonList ID="rblSearch" runat="server" Width="136px" Visible="False">
                            <asp:ListItem Value="1" Selected="True">सर्व्हे क्रमांक</asp:ListItem>
                            <asp:ListItem Value="2">खाता क्रमांक</asp:ListItem>
                            <asp:ListItem Value="3">पहिले नाव</asp:ListItem>
                            <asp:ListItem Value="4">मधील नाव</asp:ListItem>
                            <asp:ListItem Value="5">आडनाव</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <div class="column_10per_womargin">
                        <asp:TextBox ID="txtsurvey" runat="server" TabIndex="18" CssClass="form_txt" MaxLength="20" CausesValidation="True" Width="90px"
                            ToolTip="कृपया सर्व्हे क्रमांक टाका" Visible="False"></asp:TextBox>
                    </div>
                    <div class="column_adjs">
                        <asp:Button ID="btnSearchSurveyNo" Text="सर्व्हे क्रमांक शोधा" runat="server" OnClick="btnSearchSurveyNo_Click" ValidationGroup="Valid"
                            ToolTip="सर्वे क्रमांक शोधा" TabIndex="19" CssClass="form_lbl" Visible="False" />
                    </div>

                    <div class="column_adjs">
                        <asp:Button ID="Button2" runat="server" CssClass="form_lbl" OnClick="Button2_Click" OnClientClick="return confirm_survey();"
                            TabIndex="19" Text=" अक्षरी सर्व्हे क्रमांक शोधा" ToolTip=" अक्षरी सर्व्हे क्रमांक शोधा" ValidationGroup="Valid" Width="197px" Visible="False" />
                    </div>

                    <br />
                    <br />
                    <br />

                    <asp:RadioButtonList ID="RadioButtonList1" runat="server" CssClass="form_lbl" Height="1px" RepeatDirection="Horizontal" Width="500px" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged" Visible="False">
                        <asp:ListItem Value="0" Selected="True">सर्व वर्षांचा पीक पहाणीचा डाटा</asp:ListItem>
                        <asp:ListItem Value="1">फक्त शेवटच्या वर्षाचा पीक पहाणीचा डाटा</asp:ListItem>
                    </asp:RadioButtonList>

                    <asp:Button ID="Button3" Text="७/१२ पहा" runat="server" ToolTip="७/१२ साईन करा" Visible="False"
                        TabIndex="21" CssClass="form_lbl" OnClick="btnShow712New_Click" /></center>

               
            </div>
           
            <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
                CssClass="grid" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging"
                BorderStyle="None" BorderWidth="1px" CellSpacing="3">
                <FooterStyle />
                <RowStyle />
                <PagerStyle VerticalAlign="Top" />
                <SelectedRowStyle />
                <HeaderStyle VerticalAlign="Top" />
                <Columns>
                    <asp:TemplateField HeaderText="७/१२ साईन करा">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkselect" runat="server" CommandName="Select" Enabled="true"
                                CssClass="form_lbl" Text="साईन करा"></asp:LinkButton>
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
                </Columns>
                <FooterStyle CssClass="gridfooter" />
                <PagerStyle CssClass="gridpager" />
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>
            <br />

            <asp:Button ID="btnShow712" Text="७/१२ साईन करा (Old)" runat="server" OnClick="btnShow712_Click"
                ToolTip="७/१२ साईन करा" TabIndex="21" CssClass="form_lbl" Visible="False" />
            <center>
                <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="False"></asp:Label></center>


        </div>
        <asp:HiddenField ID="hfconcatnatestr" runat="server" />
        <asp:HiddenField ID="hfSignDataString" runat="server" />
    </body>
    </html>
</asp:Content>
