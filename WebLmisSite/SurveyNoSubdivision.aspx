<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="SurveyNoSubdivision.aspx.cs" Inherits="SurveyNoSubdivision" Title="Untitled Page" %>
 
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<script type="text/javascript">
 function ECT()
    {
       var txt="प्रतिबंधीत सर्व्हे / गट क्रमांक";
       var disp_txt;
       var disp_DBA;
       if(document.getElementById("<%=hfRptName.ClientID%>").value!='')
       {
            disp_txt=txt+"\n "+document.getElementById("<%=hfRptName.ClientID%>").value +" मध्ये त्रुटी असल्यामुळे जमाबंदी आयुक्त कार्यालय यांचे परिपत्रक क्रमांक/रा.भू.अ.आ.का.४/डे.दु.आ./प्र.क्रमांक १७/२०१४ दि. २३/०७/२०१४ अन्वये हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येनार नाही याची नोद घ्यावी !!!\n";
            
       }
       if(document.getElementById("<%=hfDBATool.ClientID%>").value!='')
       {
            disp_DBA="\n"+document.getElementById("<%=hfDBATool.ClientID%>").value +" मध्ये त्रुटी असल्यामुळे हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येणार नाही याची नोंद घ्यावी !!!\n";
            
       }
       alert(disp_txt+disp_DBA);
    }
    
    function ECT_Other()
    {
       alert(document.getElementById("<%=hfOther.ClientID%>").value +" मध्ये त्रुटी असल्यामुळे हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येणार नाही याची नोंद घ्यावी !!!\n");
    }

 </script>
    <center>
        <asp:Label ID="lblMessage" runat="server" Text="Label" CssClass="form_lbl_red_s"
            Visible="false"></asp:Label></center>
    <div class="row">
        <div class="column_10per_womargin">
            <asp:Label ID="Label5" runat="server" Text="फ़ेरफ़ार क्रमांक" CssClass="form_lbl">
            </asp:Label></div>
        <div class="column_womargin">
            <asp:Label ID="lblMutNo" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="Red"></asp:Label>
        </div>
        <div class="column">
            <asp:Label ID="Label7" runat="server" Text="फ़ेरफ़ार प्रकार" CssClass="form_lbl"></asp:Label></div>
        <div class="column_womargin">
            <asp:Label ID="lblmutype" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="Red"></asp:Label></div>
    </div>
    <div class="clear">
        <br />
    </div>
    <asp:MultiView ID="MultiView1" runat="server">
        <asp:View ID="View1" runat="server">
            <div class="row">
                <div class="column_10per_womargin">
                    <asp:Label ID="Label25" runat="server" CssClass="form_lbl">सर्व्हे क्रमांक</asp:Label>
                </div>
                <div class="column_womargin">
                    <asp:TextBox ID="txtsurvey" runat="server" TabIndex="20" CssClass="form_txt_85" CausesValidation="True"
                        ToolTip="कृपया सर्व्हे क्रमांक टाका"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvsurvey" runat="server" ErrorMessage="<br/>सर्व्हे क्रमांक भरा"
                        ControlToValidate="txtsurvey" ValidationGroup="surveyno" CssClass="form_lbl_red_s"></asp:RequiredFieldValidator>
                </div>
                <div class="column_1s">
                    <asp:Button ID="btnSearchSurveyNo" Text="सर्व्हे क्रमांक शोधा" runat="server" OnClick="btnSearchSurveyNo_Click"
                        ToolTip="सर्व्हे क्रमांक शोधा" TabIndex="21" CssClass="form_lbl" ValidationGroup="surveyno" />
                </div>
            </div>
            <div class="clear">
                <br />
            </div>
            <center>
                <asp:Label ID="lblmsg" runat="server" ForeColor="Green" Font-Bold="true"></asp:Label></center>
            <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
                CssClass="grid" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging"
                BorderStyle="None" BorderWidth="1px" CellSpacing="3">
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
                            <asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("numeric_pin") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle Width="60px" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" ">
                        <ItemTemplate>
                            <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" ">
                        <ItemTemplate>
                            <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" ">
                        <ItemTemplate>
                            <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" ">
                        <ItemTemplate>
                            <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" ">
                        <ItemTemplate>
                            <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" ">
                        <ItemTemplate>
                            <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" ">
                        <ItemTemplate>
                            <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" ">
                        <ItemTemplate>
                            <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <FooterStyle CssClass="gridfooter" />
                <PagerStyle CssClass="gridpager" VerticalAlign="Top" />
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>
            <div class="clear">
            </div>
        </asp:View>
        <asp:View ID="ViewDtls" runat="server">
            <center>
                <asp:Button ID="btnDtlsExit" runat="server" Text="मागे जा" ToolTip="मागे जा" OnClick="btnDtlsExit_Click"
                    CssClass="form_lbl" />
                <asp:Button ID="btnSave" runat="server" Text="साठवा" ToolTip="साठवा" CssClass="form_lbl"
                    OnClick="btnSave_Click" ValidationGroup="save" /></center>
            <br />
            <br />
            <div class="row">
                <div class="column_womargin">
                    <asp:Label ID="lblnivda" runat="server" Text="खाता क्रमांक" ToolTip="खाता क्रमांक"
                        CssClass="form_lbl"></asp:Label></div>
                <div class="column_womargin">
                    <asp:TextBox ID="txtkhata" runat="server" CssClass="form_txt"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvKhata" runat="server" ErrorMessage="<br/>खाता क्रमांक भरा"
                        ControlToValidate="txtkhata" ValidationGroup="khatagrp" CssClass="form_lbl_red_s"></asp:RequiredFieldValidator>
                </div>
                <div class="column_womargin">
                    <asp:Button ID="btnaddKhata" runat="server" Text="ख़ाते शोधा" OnClick="btnaddKhata_Click"
                        ValidationGroup="khatagrp" /></div>
            </div>
            <div class="clear">
            </div>
            <asp:Panel ID="Panel1" runat="server" ScrollBars="horizontal">
                <asp:GridView ID="gdvOldBhogvatdar1" runat="server" BorderWidth="1px" CssClass="grid"
                    BorderStyle="None" AutoGenerateColumns="False" CellSpacing="3" TabIndex="1" OnSelectedIndexChanging="gdvOldBhogvatdar1_SelectedIndexChanging"
                    OnRowCommand="gdvOldBhogvatdar1_RowCommand" ShowFooter="true" Width="154%" OnRowDataBound="gdvOldBhogvatdar1_RowDataBound">
                    <Columns>
                        <asp:TemplateField Visible="false">
                            <HeaderTemplate>
                                <asp:Label ID="lblnivda" runat="server" Text="निवडा" CssClass="form_lbl"></asp:Label>
                                <asp:CheckBox ID="chkeffect" runat="server" OnCheckedChanged="chkeffect_CheckedChanged"
                                    AutoPostBack="True" Checked="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkselect" runat="server" ToolTip="<%# ((GridViewRow)Container).RowIndex %>" />
                            </ItemTemplate>
                            <ItemStyle Width="3%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:Label ID="lblkans" runat="server" Text="कंस करा" CssClass="form_lbl"></asp:Label>
                                <asp:CheckBox ID="ckhbracket" runat="server" OnCheckedChanged="ckhbracket_CheckedChanged"
                                    AutoPostBack="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkbrk" runat="server" ToolTip="<%# ((GridViewRow)Container).RowIndex %>"
                                    Checked='<%# Eval("checked").ToString().Equals("YES")  %>' AutoPostBack="true" />
                            </ItemTemplate>
                            <ItemStyle Width="4%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumnpin" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                                    CssClass="form_lbl">
                                </asp:Label><div class="clear">
                                </div>
                                <asp:TextBox ID="grd2textpin" runat="server" Text='<%# Eval("pin") %>' Visible="false"
                                    CssClass="form_txt_85" Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin1" runat="server" Text='<%# Eval("pin1") %>' Visible="false"
                                    CssClass="form_txt_85" Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin2" runat="server" Text='<%# Eval("pin2") %>' Visible="false"
                                    CssClass="form_txt_85" Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin3" runat="server" Text='<%# Eval("pin3") %>' Visible="false"
                                    CssClass="form_txt_85" Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin4" runat="server" Text='<%# Eval("pin4") %>' Visible="false"
                                    CssClass="form_txt_85" Width="29px"></asp:TextBox>
                                <div class="clear">
                                </div>
                                <asp:TextBox ID="grd2textpin5" runat="server" Text='<%# Eval("pin5") %>' Visible="false"
                                    CssClass="form_txt_85" Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin6" runat="server" Text='<%# Eval("pin6") %>' Visible="false"
                                    CssClass="form_txt_85" Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin7" runat="server" Text='<%# Eval("pin7") %>' Visible="false"
                                    CssClass="form_txt_85" Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin8" runat="server" Text='<%# Eval("pin8") %>' Visible="false"
                                    CssClass="form_txt_85" Width="29px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2textpin" runat="server" ErrorMessage="<br/>सर्व्हे क्रमांक भरा"
                                    ControlToValidate="grd2textpin" Display="Dynamic" ValidationGroup="gridupdate"></asp:RequiredFieldValidator>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="grd2textpinF" runat="server" Visible="false" CssClass="form_txt_85"
                                    Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin1F" runat="server" Visible="false" CssClass="form_txt_85"
                                    Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin2F" runat="server" Visible="false" CssClass="form_txt_85"
                                    Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin3F" runat="server" Visible="false" CssClass="form_txt_85"
                                    Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin4F" runat="server" Visible="false" CssClass="form_txt_85"
                                    Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin5F" runat="server" Visible="false" CssClass="form_txt_85"
                                    Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin6F" runat="server" Visible="false" CssClass="form_txt_85"
                                    Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin7F" runat="server" Visible="false" CssClass="form_txt_85"
                                    Width="29px"></asp:TextBox>
                                <asp:TextBox ID="grd2textpin8F" runat="server" Visible="false" CssClass="form_txt_85"
                                    Width="29px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2textpinF" runat="server" ErrorMessage="<br/>सर्व्हे क्रमांक भरा"
                                    ControlToValidate="grd2textpinF" Display="Dynamic" ValidationGroup="gridsave"></asp:RequiredFieldValidator>
                            </FooterTemplate>
                            <ItemStyle Width="14%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="खाता क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn1" runat="server" Enabled="false" Text='<%# Eval("buyer_khata_no") %>'
                                    CssClass="form_lbl"></asp:Label>
                                <asp:TextBox ID="grd2text1" runat="server" Text='<%# Eval("buyer_khata_no") %>' Visible="false"
                                    CssClass="form_txt_85"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2text1" runat="server" ErrorMessage="<br/>खाता क्रमांक भरा"
                                    Display="Dynamic" ControlToValidate="grd2text1" ValidationGroup="gridupdate"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revgrd2text1" runat="server" ErrorMessage="<br/>योग्य खाता क्रमांक भरा"
                                    Display="Dynamic" ControlToValidate="grd2text1" ValidationGroup="gridupdate"
                                    ValidationExpression="^([1-9][0-9]{0,6})|0$"></asp:RegularExpressionValidator>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%--<asp:TextBox ID="grd2text1F" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox>--%>
                                <asp:Label ID="lblnewkhata" runat="server"></asp:Label>
                            </FooterTemplate>
                            <ItemStyle Width="4%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पहिले नाव">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                    CssClass="form_lbl"></asp:Label>
                                <asp:TextBox ID="grd2text2" runat="server" Text='<%# Eval("fname") %>' Visible="false"
                                    CssClass="form_txt_85">
                                </asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2text2" runat="server" ErrorMessage="<br/>पहिले नाव  भरा"
                                    ControlToValidate="grd2text2" Display="dynamic" ValidationGroup="gridupdate"></asp:RequiredFieldValidator>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="grd2text2F" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="मधले   नाव        ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                    CssClass="form_lbl"></asp:Label>
                                <asp:TextBox ID="grd2text3" runat="server" Text='<%# Eval("mname") %>' Visible="false"
                                    CssClass="form_txt_85"></asp:TextBox>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="grd2text3F" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="शेवट्चे  नाव        ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                    CssClass="form_lbl"></asp:Label>
                                <asp:TextBox ID="grd2text4" runat="server" Text='<%# Eval("lname") %>' Visible="false"
                                    CssClass="form_txt_85"></asp:TextBox>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="grd2text4F" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="टोपण नाव           ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'
                                    CssClass="form_lbl"></asp:Label>
                                <asp:TextBox ID="grd2text5" runat="server" Text='<%# Eval("topan_name") %>' Visible="false"
                                    CssClass="form_txt_85"></asp:TextBox>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="grd2text5F" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="क्षेत्र               ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("seller_area_tot") %>'
                                    CssClass="form_lbl">
                                </asp:Label>
                                <asp:TextBox ID="grd2text6" runat="server" Text='<%# Eval("seller_area_tot") %>'
                                    Visible="False" CssClass="form_txt_85" AutoPostBack="True" OnTextChanged="grd2text6_TextChanged"
                                    ToolTip="<%#((GridViewRow)Container).RowIndex %>"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2text6" runat="server" Display="Dynamic" ErrorMessage="<br/>क्षेत्र भरा"
                                    ControlToValidate="grd2text6" ValidationGroup="gridupdate"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revgrd2text6" runat="server" Display="Dynamic"
                                    ErrorMessage="<br/>योग्य क्षेत्र भरा" ControlToValidate="grd2text6" ValidationGroup="gridupdate"
                                    ValidationExpression="[\d]{1,16}([.,][\d]{1,4})?"></asp:RegularExpressionValidator>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="grd2text6F" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2text6F" runat="server" Display="Dynamic" ErrorMessage="<br/>क्षेत्र भरा"
                                    ControlToValidate="grd2text6F" ValidationGroup="gridsave"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revgrd2text6F" runat="server" Display="Dynamic"
                                    ErrorMessage="<br/>योग्य क्षेत्र भरा" ControlToValidate="grd2text6F" ValidationGroup="gridsave"
                                    ValidationExpression="[\d]{1,14}([.,][\d]{1,4})?"></asp:RegularExpressionValidator>
                            </FooterTemplate>
                            <ItemStyle Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="आकारणी">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("na_assessment") %>'
                                    CssClass="form_lbl">
                                </asp:Label>
                                <asp:TextBox ID="grd2text7" runat="server" Text='<%# Eval("na_assessment") %>' Visible="false"
                                    CssClass="form_txt_85"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2text7" runat="server" Display="Dynamic" ErrorMessage="<br/>आकारणी भरा"
                                    ControlToValidate="grd2text7" ValidationGroup="gridupdate"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revgrd2text7" runat="server" Display="Dynamic"
                                    ErrorMessage="<br/>आकारणी क्षेत्र भरा" ControlToValidate="grd2text7" ValidationGroup="gridupdate"
                                    ValidationExpression="[\d]{1,16}([.,][\d]{1,2})?"></asp:RegularExpressionValidator>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="grd2text7F" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2text7F" runat="server" Display="Dynamic" ErrorMessage="<br/>आकारणी भरा"
                                    ControlToValidate="grd2text7F" ValidationGroup="gridsave"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revgrd2text7F" runat="server" Display="Dynamic"
                                    ErrorMessage="<br/>आकारणी क्षेत्र भरा" ControlToValidate="grd2text7F" ValidationGroup="gridsave"
                                    ValidationExpression="[\d]{1,16}([.,][\d]{1,2})?"></asp:RegularExpressionValidator>
                            </FooterTemplate>
                            <ItemStyle Width="3%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="आणे              ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("anne") %>'
                                    CssClass="form_lbl">
                                </asp:Label>
                                <asp:TextBox ID="grd2text8" runat="server" Text='<%# Eval("anne") %>' Visible="false"
                                    CssClass="form_txt_85"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2text8" runat="server" Display="Dynamic" ErrorMessage="<br/>आणे  भरा"
                                    ControlToValidate="grd2text8" ValidationGroup="gridupdate"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revgrd2text8" runat="server" Display="Dynamic"
                                    ErrorMessage="<br/>योग्य आणे भरा" ControlToValidate="grd2text8" ValidationGroup="gridupdate"
                                    ValidationExpression="[\d]{1,14}([.,][\d]{1,4})?"></asp:RegularExpressionValidator>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="grd2text8F" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2text8F" runat="server" Display="Dynamic" ErrorMessage="<br/>आणे  भरा"
                                    ControlToValidate="grd2text8F" ValidationGroup="gridsave"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revgrd2text8F" runat="server" Display="Dynamic"
                                    ErrorMessage="<br/>योग्य आणे भरा" ControlToValidate="grd2text8F" ValidationGroup="gridsave"
                                    ValidationExpression="[\d]{1,14}([.,][\d]{1,4})?"></asp:RegularExpressionValidator>
                            </FooterTemplate>
                            <ItemStyle Width="3%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText=" पै                 ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn9" runat="server" Enabled="true" Text='<%# Eval("pai") %>'
                                    CssClass="form_lbl">
                                </asp:Label>
                                <asp:TextBox ID="grd2text9" runat="server" Text='<%# Eval("pai") %>' Visible="false"
                                    CssClass="form_txt_85"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2text9" runat="server" Display="Dynamic" ErrorMessage="<br/>पै  भरा"
                                    ControlToValidate="grd2text9" ValidationGroup="gridupdate"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revgrd2text9" runat="server" Display="Dynamic"
                                    ErrorMessage="<br/>योग्य पै  भरा" ControlToValidate="grd2text9" ValidationGroup="gridupdate"
                                    ValidationExpression="[\d]{1,14}([.,][\d]{1,4})?"></asp:RegularExpressionValidator>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="grd2text9F" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2text9F" runat="server" Display="Dynamic" ErrorMessage="<br/>पै  भरा"
                                    ControlToValidate="grd2text9F" ValidationGroup="gridsave"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revgrd2text9F" runat="server" Display="Dynamic"
                                    ErrorMessage="<br/>योग्य पै  भरा" ControlToValidate="grd2text9F" ValidationGroup="gridsave"
                                    ValidationExpression="[\d]{1,14}([.,][\d]{1,4})?"></asp:RegularExpressionValidator>
                            </FooterTemplate>
                            <ItemStyle Width="3%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="usrno " Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn10" runat="server" Enabled="true" Text='<%# Eval("usrno") %>'
                                    CssClass="form_lbl"></asp:Label>
                                <asp:TextBox ID="grd2text10" runat="server" Text='<%# Eval("usrno") %>' Visible="true"
                                    CssClass="form_txt_85"></asp:TextBox>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="grd2text10F" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText=" पोट. ख.                ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn11" runat="server" Enabled="true" Text='<%# Eval("potkharaba") %>'
                                    CssClass="form_lbl">
                                </asp:Label>
                                <asp:TextBox ID="grd2text11" runat="server" Text='<%# Eval("potkharaba") %>' Visible="false"
                                    CssClass="form_txt_85"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2text11" runat="server" Display="Dynamic" ErrorMessage="<br/>पोट. ख. भरा"
                                    ControlToValidate="grd2text11" ValidationGroup="gridupdate"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revgrd2text11" runat="server" Display="Dynamic"
                                    ErrorMessage="<br/>योग्य पोट. ख. भरा" ControlToValidate="grd2text11" ValidationGroup="gridupdate"
                                    ValidationExpression="[\d]{1,14}([.,][\d]{1,4})?"></asp:RegularExpressionValidator>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="grd2text11F" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvgrd2text11F" runat="server" Display="Dynamic"
                                    ErrorMessage="<br/>पोट. ख. भरा" ControlToValidate="grd2text11F" ValidationGroup="gridsave"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revgrd2text11F" runat="server" Display="Dynamic"
                                    ErrorMessage="<br/>योग्य पोट. ख. भरा" ControlToValidate="grd2text11F" ValidationGroup="gridsave"
                                    ValidationExpression="[\d]{1,14}([.,][\d]{1,4})?"></asp:RegularExpressionValidator>
                            </FooterTemplate>
                            <ItemStyle Width="4%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText=" पोट. ख.                " Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn13" runat="server" Enabled="true" Text='<%# Eval("tenure_code") %>'
                                    CssClass="form_lbl">
                                </asp:Label>
                                <asp:TextBox ID="grd2text13" runat="server" Text='<%# Eval("tenure_code") %>' Visible="false"
                                    CssClass="form_txt_85"></asp:TextBox>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="grd2text13F" runat="server" Visible="false" CssClass="form_txt_85"></asp:TextBox>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkselect" runat="server" CommandName="select" CssClass="form_lbl"
                                    Text="संपादन"></asp:LinkButton>
                                <asp:LinkButton ID="lnkupdate" runat="server" CommandName="upd" CssClass="form_lbl"
                                    Text="दुरुस्त करा" Visible="false" ValidationGroup="gridupdate"></asp:LinkButton>&nbsp;|&nbsp;
                                <asp:LinkButton ID="lnkFillKshetra" runat="server" CommandName="cmdKshetra" ToolTip="क्षेत्र">क्षेत्र</asp:LinkButton>&nbsp;|&nbsp;
                                <asp:LinkButton ID="lnkFillBhudharna" runat="server" CommandName="cmdBhudharna" ToolTip="भूधारणा">भूधारणा</asp:LinkButton>&nbsp;|&nbsp;
                                <asp:LinkButton ID="lnkFillItarAdhikar" runat="server" CommandName="cmdOtherRights"
                                    CssClass="form_lbl" Text="इतर अधिकार"></asp:LinkButton>&nbsp;|&nbsp;
                                <asp:LinkButton ID="lnkdelete" runat="server" CommandName="dlt" CssClass="form_lbl"
                                    Text="नष्ट करा"></asp:LinkButton>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:LinkButton ID="lnknew" runat="server" CommandName="New" CssClass="form_lbl"
                                    Text="नविन"></asp:LinkButton>
                                <asp:LinkButton ID="lnkSave" runat="server" CommandName="Save" CssClass="form_lbl"
                                    Visible="false" Text="साठवा" ValidationGroup="gridsave"></asp:LinkButton>&nbsp;&nbsp;
                                <asp:LinkButton ID="lnkCancel" runat="server" CommandName="cancl" CssClass="form_lbl"
                                    Visible="false" Text="रद्द करा"></asp:LinkButton>
                            </FooterTemplate>
                            <ItemStyle Width="20%" />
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
            <div class="row">
                <div class="column_womargin">
                    <asp:Label ID="lbldeal" runat="server" Text="व्यहाराचा तपशील" CssClass="form_lbl">
                    </asp:Label>
                </div>
                <div class="column_big" style="margin: 0px">
                    <asp:TextBox ID="txtdeal" runat="server" CssClass="form_txt" Width="400px" Height="100px"
                        TextMode="MultiLine"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvdeal" runat="server" ErrorMessage="व्यहाराचा तपशील भरा"
                        ControlToValidate="txtdeal" CssClass="form_lbl_red_s" ValidationGroup="save"></asp:RequiredFieldValidator>
                </div>
                <div class="column_womargin">
                    <asp:Button ID="btndealtxt" runat="server" Text="व्यहाराचा तपशील दाखवा" OnClick="btndealtxt_Click" /></div>
            </div>
            <div class="clear">
                <br />
            </div>
        </asp:View>
        <asp:View ID="ViewKshetra" runat="server">
            <asp:Panel ID="Panel41" runat="server" CssClass="all_pnl">
                <div>
                    <div class="column_s_wid8">
                        <asp:Button ID="btnKshetraExit" Text="मागे जा" OnClick="btnKshetraExit_Click" runat="server"
                            ToolTip="मागे जा" TabIndex="12" CssClass="form_lbl" />
                    </div>
                    <h3 style="margin-left: 40%">
                        <asp:Label ID="Label19" runat="server" Text="क्षेत्रातील फेरफार" Font-Names="Sakal Marathi">
                        </asp:Label>
                    </h3>
                </div>
                <div class="clear_br">
                </div>
                <div class="row">
                    <div class="column_s_wid6">
                        &nbsp;</div>
                    <!-- <script language="javascript" type="text/javascript">Blink('prem_hint');</script>-->
                    <div class="column_margin10_adj">
                        <asp:Label ID="lblmut_no2" runat="server" CssClass="form_lbl" Visible="False">फेरफार क्रमांक</asp:Label>
                    </div>
                    <div class="column_womargin">
                        <asp:TextBox ID="txtmut_no2" runat="server" Visible="False" CssClass="form_txt">
                        </asp:TextBox>
                    </div>
                </div>
                <div class="clear_br">
                </div>
                <div class="partition">
                    <div class="column_big">
                        <asp:Label ID="Label60" runat="server" CssClass="form_b_color" Text="क्षेत्रात होणारे बदल">
                        </asp:Label></div>
                    <div class="clear">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            <asp:Label ID="Label34" runat="server" CssClass="form_lbl" Text="जिरायत"></asp:Label></div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtNewArea1" runat="server" ToolTip="जिरायत क्षेत्र टाका" TabIndex="1"
                                CssClass="form_txt_xs">0.0000</asp:TextBox>
                        </div>
                        <div class="column_20per">
                            <asp:Label ID="Label43" runat="server" Text="जुडी" CssClass="form_lbl"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtNewArea10" runat="server" ToolTip="कृपया जुडी टाका" TabIndex="9"
                                CssClass="form_txt_xs">0.0000</asp:TextBox>
                        </div>
                    </div>
                    <div class="clear">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            <asp:Label ID="Label35" runat="server" CssClass="form_lbl" Text="बागायत"></asp:Label></div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtNewArea2" runat="server" ToolTip="बागायत क्षेत्र टाका" TabIndex="2"
                                CssClass="form_txt_xs">0.0000</asp:TextBox>
                        </div>
                        <div class="column_20per">
                            <asp:Label ID="Label41" runat="server" CssClass="form_lbl" Text=" पो.ख. वर्ग-१"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtNewArea8" runat="server" TabIndex="7" ToolTip="कृपया पो.ख. वर्ग-१ टाका"
                                CssClass="form_txt_xs">0.0000</asp:TextBox>
                        </div>
                    </div>
                    <div class="clear">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            <asp:Label ID="Label36" runat="server" CssClass="form_lbl" Text="तरी"></asp:Label></div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtNewArea3" runat="server" CssClass="form_txt_xs" ToolTip="तरी क्षेत्र टाका"
                                TabIndex="3">0.0000</asp:TextBox></div>
                        <div class="column_20per">
                            <asp:Label ID="Label42" runat="server" Text=" पो.ख. वर्ग-२" CssClass="form_lbl"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtNewArea9" runat="server" ToolTip="कृपया  पो.ख. वर्ग-२ टाका" TabIndex="8"
                                CssClass="form_txt_xs">0.0000</asp:TextBox>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            <asp:Label ID="Label37" runat="server" CssClass="form_lbl" Text="वरकस " ToolTip="वरकस क्षेत्र टाका">
                            </asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtNewArea4" runat="server" CssClass="form_txt_xs" ToolTip="क्षेत्र टाका"
                                TabIndex="4">0.0000</asp:TextBox></div>
                        <div class="column_20per">
                            <asp:Label ID="Label40" runat="server" Text="आकारणी" CssClass="form_lbl"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtNewArea7" runat="server" ToolTip="कृपया आकारणी टाका" TabIndex="6"
                                CssClass="form_txt_xs">0.00</asp:TextBox>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            <asp:Label ID="Label38" runat="server" CssClass="form_lbl" Text="इतर"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtNewArea5" runat="server" CssClass="form_txt_xs" ToolTip="ईतर क्षेत्र टाका"
                                TabIndex="5">0.0000</asp:TextBox>
                        </div>
                        <div class="column_20per">
                            <asp:Label ID="Label44" runat="server" CssClass="form_lbl" Text=" एन. ए .क्षेत्र"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtNewArea11" runat="server" ToolTip="कृपया  एन. ए .क्षेत्र टाका"
                                TabIndex="10" CssClass="form_txt_xs">0</asp:TextBox>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            <asp:Label ID="Label39" runat="server" CssClass="form_lbl" Text=" एकुण लागवड योग्य">
                            </asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtNewArea6" runat="server" CssClass="form_txt_xs" Enabled="False"
                                TabIndex="5">
                            </asp:TextBox>
                        </div>
                        <div class="column_20per">
                            <asp:Label ID="Label45" runat="server" CssClass="form_lbl" Text="आकारणी"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtNewArea12" runat="server" ToolTip="कृपया आकारणी टाका" TabIndex="11"
                                CssClass="form_txt_xs">0.00</asp:TextBox>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            <asp:Label ID="Label46" runat="server" CssClass="form_lbl" Text="फेरफार क्र"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtNewArea13" runat="server" Enabled="False" CssClass="form_txt_xs">
                            </asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="partition">
                    <div class="column_big">
                        <asp:Label ID="Label33" runat="server" CssClass="form_b_color" Text="मुळ ७/१२ वरिल क्षेत्र">
                        </asp:Label>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            <asp:Label ID="Label47" runat="server" CssClass="form_lbl" Text="जिरायत"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtoldArea1" runat="server" Enabled="False" CssClass="form_txt_xs">0.0000</asp:TextBox>
                        </div>
                        <div class="column_20per">
                            <asp:Label ID="Label56" runat="server" CssClass="form_lbl" Text="जुडी"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtoldArea10" runat="server" Enabled="False" CssClass="form_txt_xs">0.0000</asp:TextBox>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            <asp:Label ID="Label48" runat="server" CssClass="form_lbl" Text="बागायत"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtoldArea2" runat="server" Enabled="False" CssClass="form_txt_xs">0.0000</asp:TextBox>
                        </div>
                        <div class="column_20per">
                            <asp:Label ID="Label54" runat="server" CssClass="form_lbl" Text=" पो.ख. वर्ग-१"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtoldArea8" runat="server" Enabled="False" CssClass="form_txt_xs">0.0000</asp:TextBox>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            <asp:Label ID="Label49" runat="server" Text="तरी" CssClass="form_lbl"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtoldArea3" runat="server" Enabled="False" CssClass="form_txt_xs">0.0000</asp:TextBox>
                        </div>
                        <div class="column_20per">
                            <asp:Label ID="Label55" runat="server" CssClass="form_lbl" Text=" पो.ख. वर्ग-२"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtoldArea9" runat="server" Enabled="False" CssClass="form_txt_xs">0.0000</asp:TextBox>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            <asp:Label ID="Label50" runat="server" CssClass="form_lbl" Text="वरकस"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtoldArea4" runat="server" Enabled="False" CssClass="form_txt_xs">0.0000</asp:TextBox>
                        </div>
                        <div class="column_20per">
                            <asp:Label ID="Label53" runat="server" CssClass="form_lbl" Text="आकारणी"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtoldArea7" runat="server" Enabled="False" CssClass="form_txt_xs">0.00</asp:TextBox>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            <asp:Label ID="Label51" runat="server" CssClass="form_lbl" Text="ईतर"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtoldArea5" runat="server" Enabled="False" CssClass="form_txt_xs">0.0000</asp:TextBox>
                        </div>
                        <div class="column_20per">
                            <asp:Label ID="Label57" runat="server" CssClass="form_lbl" Text=" एन. ए .क्षेत्र"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtoldArea11" runat="server" CssClass="form_txt_xs" Enabled="False">0</asp:TextBox>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            <asp:Label ID="Label52" runat="server" CssClass="form_lbl" Text=" एकुण लागवड योग्य">
                            </asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtoldArea6" runat="server" Enabled="False" CssClass="form_txt_xs">
                            </asp:TextBox>
                        </div>
                        <div class="column_20per">
                            <asp:Label ID="Label58" runat="server" CssClass="form_lbl" Text="आकारणी"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtoldArea12" runat="server" Enabled="False" CssClass="form_txt_xs">0.00</asp:TextBox>
                        </div>
                    </div>
                    <div class="clear_br">
                    </div>
                    <div class="row">
                        <div class="inner_column2">
                            &nbsp;</div>
                        <div class="column_womargin">
                            &nbsp;</div>
                        <div class="column_20per">
                            <asp:Label ID="Label59" runat="server" CssClass="form_lbl" Text="फेरफार क्र"></asp:Label>
                        </div>
                        <div class="column_womargin">
                            <asp:TextBox ID="txtoldArea13" runat="server" Enabled="False" CssClass="form_txt_xs">
                            </asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="clear_br">
                </div>
                <div class="row">
                    <center>
                        <asp:Label ID="Label65" runat="server" CssClass="form_lbl_red_s"></asp:Label>
                        <asp:Label ID="Label66" runat="server" CssClass="form_lbl_red_s"></asp:Label>
                    </center>
                </div>
                <div class="clear_br">
                </div>
            </asp:Panel>
        </asp:View>
        <asp:View ID="ViewTenure" runat="server">
            <asp:Panel ID="Panel2" runat="server" CssClass="all_pnl">
                <div>
                    <div class="column_s_wid8">
                        <asp:Button ID="btnBhudharnaExit" Text="मागे जा" runat="server" OnClick="btnBhudharnaExit_Click"
                            ToolTip="मागे जा" TabIndex="4" CssClass="form_lbl"></asp:Button>
                    </div>
                    <h3 style="margin-left: 40%">
                        <asp:Label ID="Label20" runat="server" Text="भूधारणातील फेरफार" Font-Names="Sakal Marathi"></asp:Label></h3>
                </div>
                <div class="clear_br">
                </div>
                <div class="row">
                    <div class="column_s_wid6">
                        &nbsp;</div>
                    <!-- <script language="javascript" type="text/javascript">Blink('prem_hint');</script>-->
                    <div class="column_margin10_adj">
                        <asp:Label ID="lblmut_no1" runat="server" CssClass="form_lbl" Visible="False">फेरफार क्रमांक</asp:Label>
                    </div>
                    <div class="column_womargin">
                        <asp:TextBox ID="txtmut_no1" runat="server" Visible="False" CssClass="form_txt"></asp:TextBox>
                    </div>
                </div>
                <div class="clear_br">
                </div>
                <div class="row">
                    <div class="partition">
                        <div class="column_big">
                            <asp:Label ID="Label26" runat="server" Text="फेरफाराने होणारे बदल" CssClass="form_b_color"></asp:Label>
                        </div>
                        <div class="clear_br">
                            <br />
                        </div>
                        <div class="row">
                            <div class="column">
                                <asp:Label ID="Label28" runat="server" CssClass="form_lbl" Text="भूधारणा"></asp:Label>
                            </div>
                            <div class="column_largest">
                                <asp:DropDownList ID="ddltenure1" runat="server" AppendDataBoundItems="True" OnSelectedIndexChanged="ddltenure1_SelectedIndexChanged"
                                    AutoPostBack="True" ToolTip="कृपया भुधारणेचा प्रकार निवडा " TabIndex="1" CssClass="form_drp_97">
                                    <asp:ListItem Value="-1">---निवडा--</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="clear_br">
                            <br />
                        </div>
                        <div class="row">
                            <div class="column">
                                <asp:Label ID="Label29" runat="server" CssClass="form_lbl" Text="उप भूधारणा"></asp:Label>
                            </div>
                            <div class="column_largest">
                                <asp:DropDownList ID="ddltenure12" runat="server" AppendDataBoundItems="True" CssClass="form_drp_97"
                                    OnSelectedIndexChanged="ddltenure12_SelectedIndexChanged" AutoPostBack="True"
                                    ToolTip="कृपया उपभुधारणेचा प्रकार निवडा " TabIndex="2">
                                    <asp:ListItem Value="-1">---निवडा--</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="clear_br">
                            <br />
                        </div>
                        <div class="row">
                            <div class="column">
                                &nbsp;</div>
                            <div class="column_largest">
                                <asp:DropDownList ID="ddltenure13" runat="server" CssClass="form_drp_97" AppendDataBoundItems="True"
                                    AutoPostBack="True" TabIndex="3">
                                    <asp:ListItem Value="-1">---निवडा--</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="clear_br">
                            <br />
                        </div>
                    </div>
                    <div class="partition">
                        <div class="column_big">
                            <asp:Label ID="Label27" runat="server" CssClass="form_b_color" Text="मुळ ७/१२ वरिल भूधारणा"></asp:Label>
                        </div>
                        <div class="clear_br">
                            <br />
                        </div>
                        <div class="row">
                            <div class="column">
                                <asp:Label ID="Label30" runat="server" CssClass="form_lbl" Text="भूधारणा"></asp:Label>
                            </div>
                            <div class="column_largest">
                                <asp:DropDownList ID="ddltenure2" runat="server" CssClass="form_drp_97" Enabled="False"
                                    AutoPostBack="True">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="clear_br">
                            <br />
                        </div>
                        <div class="row">
                            <div class="column">
                                <asp:Label ID="Label31" runat="server" CssClass="form_lbl" Text="उप भूधारणा"></asp:Label>
                            </div>
                            <div class="column_largest">
                                <asp:DropDownList ID="ddltenure22" runat="server" CssClass="form_drp_97" Enabled="False"
                                    AutoPostBack="True">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="clear_br">
                            <br />
                        </div>
                        <div class="row">
                            <div class="column">
                                &nbsp;</div>
                            <div class="column_largest">
                                <asp:DropDownList ID="ddltenure23" runat="server" CssClass="form_drp_97" Enabled="False"
                                    AutoPostBack="True">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="clear_br">
                            <br />
                        </div>
                    </div>
                </div>
                <div class="clear_br">
                </div>
            </asp:Panel>
            <br />
        </asp:View>
        <asp:View ID="ViewOtherRights" runat="server">
            <asp:Panel ID="Panel4" runat="server" CssClass="all_pnl">
                <div>
                    <div class="column_s_wid8">
                        <asp:Button ID="btnEtarNewAdhikarExit" Text="मागे जा" OnClick="btnEtarNewAdhikarExit_Click"
                            runat="server" ToolTip="मागे जा" TabIndex="8" CssClass="form_lbl" /></div>
                    <h3 style="margin-left: 40%">
                        <asp:Label ID="Label91" runat="server" Font-Names="Sakal Marathi" Text="इतर अधिकारात नविन नोंद करणे"></asp:Label>
                    </h3>
                </div>
                <div class="clear_br">
                </div>
                <div class="row">
                    <div class="column">
                        <asp:Label ID="Label16" runat="server" CssClass="form_lbl" Text="इतर अधिकराचे"></asp:Label>
                    </div>
                    <div class="column">
                        <asp:DropDownList ID="ddlEtarNewAdhikar" runat="server" AppendDataBoundItems="True"
                            OnSelectedIndexChanged="ddlEtarNewAdhikar_SelectedIndexChanged" AutoPostBack="True"
                            ToolTip="कृपया ईतर अधिकाराचा प्रकार निवडा " TabIndex="2" CssClass="form_drp_wowidth">
                            <asp:ListItem>---निवडा--</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="clear">
                    <br />
                </div>
                <div class="row">
                    <div class="column">
                        <asp:Label ID="Label17" runat="server" CssClass="form_lbl" Text="प्रकार व उपप्रकार"></asp:Label>
                    </div>
                    <div class="column">
                        <asp:DropDownList ID="ddlEtarNewSubAdhikar" runat="server" Enabled="False" AppendDataBoundItems="True"
                            AutoPostBack="True" ToolTip="कृपया ईतर अधिकाराचा उपप्रकार निवडा " TabIndex="3"
                            CssClass="form_drp_wowidth">
                            <asp:ListItem>---निवडा--</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="column">
                        <asp:Button ID="btnAddEtarNewAdhikar" Text="नविन नोंद" runat="server" ToolTip="नविन नोंद"
                            TabIndex="4" CssClass="form_lbl" OnClick="btnAddEtarNewAdhikar_Click" /></div>
                </div>
                <div class="clear_br">
                    <br />
                </div>
                <asp:Panel ID="pnlgdvEtarNewAdhikar" runat="server" ScrollBars="auto" CssClass="itar_grdpnl">
                    <asp:GridView ID="gdvEtarNewAdhikar" runat="server" CssClass="grid" BorderWidth="1px"
                        BorderStyle="None" AutoGenerateColumns="False" CellSpacing="3" TabIndex="5">
                        <Columns>
                            <asp:CommandField ShowSelectButton="True" SelectText="नष्ट करा">
                                <ItemStyle Width="15%" />
                            </asp:CommandField>
                            <asp:TemplateField HeaderText=" ईतर हक्काचा  तपशील">
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn2" runat="server" Visible="false" Enabled="true" Text='<%# Eval("tenant_name") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:TextBox ID="grd2text2" runat="server" Text='<%# Eval("tenant_name") %>' CssClass="form_txt_95"
                                        Visible="true"></asp:TextBox>
                                </ItemTemplate>
                                <ItemStyle Width="60%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="drp1" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn3" runat="server" Visible="false" Enabled="true" Text='<%# Eval("other_rights_code") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:TextBox ID="grd2text3" runat="server" Text='<%# Eval("other_rights_code") %>'
                                        CssClass="form_txt" Visible="False"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="drp2" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn4" runat="server" Visible="false" Enabled="true" Text='<%# Eval("other_rights_sub_code") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:TextBox ID="grd2text4" runat="server" Text='<%# Eval("other_rights_sub_code") %>'
                                        CssClass="form_txt" Visible="False"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="drp1" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin" runat="server" Visible="false" Enabled="true" Text='<%# Eval("pin") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:Label ID="lblpin1" runat="server" Visible="false" Enabled="true" Text='<%# Eval("pin1") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:Label ID="lblpin2" runat="server" Visible="false" Enabled="true" Text='<%# Eval("pin2") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:Label ID="lblpin3" runat="server" Visible="false" Enabled="true" Text='<%# Eval("pin3") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:Label ID="lblpin4" runat="server" Visible="false" Enabled="true" Text='<%# Eval("pin4") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:Label ID="lblpin5" runat="server" Visible="false" Enabled="true" Text='<%# Eval("pin5") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:Label ID="lblpin6" runat="server" Visible="false" Enabled="true" Text='<%# Eval("pin6") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:Label ID="lblpin7" runat="server" Visible="false" Enabled="true" Text='<%# Eval("pin7") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:Label ID="lblpin8" runat="server" Visible="false" Enabled="true" Text='<%# Eval("pin8") %>'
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
                </asp:Panel>
                <div class="clear_br">
                </div>
            </asp:Panel>
            <br />
        </asp:View>
        <asp:View ID="ViewDeleteOtherRights" runat="server">
            <asp:Button ID="btnnewitaradhikar" Text="इतर अधिकारात नविन नोंद करणे" runat="server"
                ToolTip="इतर अधिकारात नविन नोंद करणे" TabIndex="8" CssClass="form_lbl" OnClick="btnnewitaradhikar_Click" />
            <asp:Button ID="btnEtarAdhikarOldExit" Text="मागे जा" runat="server" ToolTip="मागे जा"
                TabIndex="8" CssClass="form_lbl" OnClick="btnEtarAdhikarOldExit_Click" />
            <asp:Panel ID="pnldelete" runat="server" Visible="false">
                <div class="row">
                    <div class="column">
                        <asp:Label ID="Label4" runat="server" CssClass="form_lbl" Text="इतर अधिकराचे प्रकार"
                            ToolTip="इतर अधिकाराचा प्रकार"></asp:Label>
                    </div>
                    <div class="column">
                        <asp:DropDownList ID="ddlEtarHakkaType" runat="server" Enabled="False" ToolTip="कृपया ईतर अधिकाराचा प्रकार निवडा "
                            CssClass="form_drp_minwidth">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="clear_br">
                    <br />
                </div>
                <div class="row">
                    <div class="column">
                        <asp:Label ID="Label1" runat="server" CssClass="form_lbl" Text="उपप्रकार"></asp:Label>
                    </div>
                    <div class="column">
                        <asp:DropDownList ID="ddlEtarHakkaSubType" runat="server" Enabled="False" ToolTip="कृपया ईतर अधिकाराचा उपप्रकार निवडा "
                            CssClass="form_drp_minwidth">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="clear_br">
                    <br />
                </div>
                <div class="row">
                    <div class="column">
                        <asp:Label ID="Label6" runat="server" CssClass="form_lbl" Text="फेरफार क्रमांक"></asp:Label>
                    </div>
                    <div class="column">
                        <asp:TextBox ID="TextBox2" runat="server" CssClass="form_txt" Enabled="False" ToolTip="कृपया फेरफार क्रमांक टाका"></asp:TextBox>
                    </div>
                </div>
                <div class="clear_br">
                </div>
                <div class="full_column">
                    <asp:CheckBoxList ID="CheckBoxList1" runat="server" CssClass="checkbox_face" OnSelectedIndexChanged="CheckBoxList1_SelectedIndexChanged"
                        AutoPostBack="True" TabIndex="2">
                    </asp:CheckBoxList>
                </div>
                <asp:Panel ID="pnlgdvEtarHakka" runat="server" ScrollBars="vertical" CssClass="itar_grdpnl">
                    <asp:GridView ID="gdvEtarHakka" runat="server" CssClass="grid" BorderWidth="1px"
                        BorderStyle="None" AutoGenerateColumns="False" CellSpacing="3" TabIndex="3">
                        <Columns>
                            <asp:TemplateField HeaderText="कंस">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkbrk" runat="server" />
                                    <asp:Label ID="lblyes" runat="server" Enabled="true" Visible="false" Text="YES" CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="फेरफार क्रमांक">
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:TextBox ID="grd2text1" runat="server" Text='<%# Eval("mut_no") %>' Visible="false"
                                        CssClass="form_txt"></asp:TextBox>
                                </ItemTemplate>
                                <ItemStyle Width="20%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                                <ItemTemplate>
                                    <asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:TextBox ID="grdpins" runat="server" Text='<%# Eval("pins") %>' Visible="false"
                                        CssClass="form_txt"></asp:TextBox>
                                </ItemTemplate>
                                <ItemStyle Width="25%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="तपशील">
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("tenant_name") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:TextBox ID="grd2text2" runat="server" Text='<%# Eval("tenant_name") %>' CssClass="form_txt"
                                        Visible="False"></asp:TextBox>
                                </ItemTemplate>
                                <ItemStyle Width="40%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="user" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("usrno") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:TextBox ID="grd2text3" runat="server" Text='<%# Eval("usrno") %>' Visible="false"
                                        CssClass="form_txt"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="drp1" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn4" runat="server" Visible="false" Enabled="true" Text='<%# Eval("other_rights_code") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:TextBox ID="grd2text4" runat="server" Text='<%# Eval("other_rights_code") %>'
                                        CssClass="form_txt" Visible="true"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="drp2" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn5" runat="server" Visible="false" Enabled="true" Text='<%# Eval("other_rights_sub_code") %>'
                                        CssClass="form_lbl"></asp:Label>
                                    <asp:TextBox ID="grd2text5" runat="server" Text='<%# Eval("other_rights_sub_code") %>'
                                        CssClass="form_txt" Visible="true"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                        <PagerStyle CssClass="gridpager" />
                        <SelectedRowStyle CssClass="gridselectdrow" />
                        <HeaderStyle CssClass="gridheader" />
                        <RowStyle CssClass="gridrow" />
                    </asp:GridView>
                </asp:Panel>
            </asp:Panel>
        </asp:View>
    </asp:MultiView>
     <asp:HiddenField ID="hfRptName" runat="server" />
 <asp:HiddenField ID="hfOther" runat="server" />
 <asp:HiddenField ID="hfDBATool" runat="server" />
</asp:Content>
