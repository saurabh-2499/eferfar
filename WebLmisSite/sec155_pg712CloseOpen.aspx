<%@ Page Title="बंद ७/१२ आदेशाने सुरु करणे" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="sec155_pg712CloseOpen.aspx.cs" Inherits="pg712CloseOpen" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />
        <br />
        <div class="row">
           <asp:Label ID="lblDisp" runat="server" Text="फेरफार क्रमांक : "></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblFerfar" runat="server" Text="" Font-Size="Medium" ForeColor="Purple"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="preMutNO" runat="server" Text="पुर्वीचा फेरफार क्रमांक वापरणे" OnClick="preMutNO_Click" ToolTip=" बंद ७/१२ आदेशाने सुरु करण्यासाठी पुर्वीचा फेरफार क्रमांक वापरावयाचा असल्यास येथे क्लिक करा." TabIndex="10" />&nbsp;&nbsp;<asp:DropDownList ID="drpmutNo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpmutNo_SelectedIndexChanged" Visible="false" TabIndex="11"></asp:DropDownList><br/><br/>
        <div class="clear"></div>

       &nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lbldisp1" runat="server" Text="माननीय. :" Font-Size="Medium"></asp:Label> &nbsp;&nbsp;<asp:TextBox ID="txtAdeshName" runat="server" Font-Size="Medium" TextMode="MultiLine" Width="370px" ToolTip="आदेश देणाऱ्यांचे नाव टाका." TabIndex="1"></asp:TextBox>&nbsp;&nbsp;<asp:Label ID="lbldisp2" runat="server" Text="यांचे कडील  आदेश क्रमांक : " Font-Size="Medium"></asp:Label>&nbsp;&nbsp;<asp:TextBox ID="txtAdeshNo" runat="server" Font-Size="Medium" TextMode="MultiLine" Width="233px" ToolTip="आदेश क्रमांक टाका." TabIndex="2"></asp:TextBox>&nbsp;&nbsp;<asp:Label ID="lbldisp3" runat="server" Text="दिनांक : " Font-Size="Medium"></asp:Label>&nbsp;&nbsp;<asp:TextBox ID="txtDate" runat="server" Font-Size="Medium" ToolTip="आदेश दिनांक टाका." TabIndex="3"></asp:TextBox>  <img id="img1" src="Image/calender.jpg" alt="Text" />
        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDate" PopupButtonID="img1" Format="dd/MM/yyyy"></cc1:CalendarExtender>
        <br />
       &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Label ID="lbldisp4" runat="server"  Font-Size="Medium" Text="अन्वये खालील सर्व्हे क्रमांक / गट क्रमांक चे उतारे यापूर्वी बंद केलेले ७/१२ पुन्हा चालू करण्याचे  आदेश झाले असल्याने सदर चे ७/१२ पुन्हा चालू करण्यात येत आहेत."></asp:Label><br/>
    </div>
    <div class="clear"></div>
         <div class="row">
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="Label1" runat="server" Text="सर्व्हे क्रमांक / गट क्रमांक :"  Font-Size="Medium"></asp:Label> &nbsp; &nbsp;
                        <asp:TextBox ID="txtsurvey" runat="server" TabIndex="4"  MaxLength="20" CausesValidation="True"
        ToolTip="कृपया सर्व्हे क्रमांक टाका" Font-Size="Medium"></asp:TextBox> &nbsp; &nbsp;&nbsp; &nbsp;
            
    <asp:Button ID="btnSearchSurveyNo" Text="सर्व्हे क्रमांक / गट क्रमांक शोधा" runat="server" 
        ToolTip="सर्वे क्रमांक शोधा" TabIndex="5" CssClass="form_lbl" OnClick="btnSearchSurveyNo_Click" /> &nbsp; &nbsp;&nbsp; &nbsp;
        <asp:Button ID="Button2" runat="server" CssClass="form_lbl"
        TabIndex="6" Text=" अक्षरी ७/१२ सर्व्हे क्रमांक/ गट क्रमांक शोधा" ToolTip=" अक्षरी ७/१२ सर्व्हे क्रमांक/ गट क्रमांक शोधा" OnClick="Button2_Click" />&nbsp; &nbsp;&nbsp; &nbsp;
             <asp:Button ID="btn712" runat="server" Text="७/१२ पहा"  ToolTip=" ७/१२ पहाण्यासाठी येथे क्लिक करा." Enabled="False" OnClick="btn712_Click"/>

</div>
<br/>

<asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
        CssClass="right_gridnew" 
        BorderStyle="None" BorderWidth="1px" CellSpacing="3" Width="300px"  OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging"   >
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


&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;<asp:Label ID="lblsurveydisp" runat="server" Text="निवडलेले सर्व्हे क्रमांक / गट क्रमांक : " Font-Size="Medium" Visible="False"></asp:Label><asp:Label ID="lblsurvey" runat="server" Text="" ForeColor="Purple" Font-Size="Medium"></asp:Label><br/>
                   
    &nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;<asp:Label ID="Label2" runat="server" Text=" टिप : ज्या नावांना कंस ठेवायाचा आहे त्या नावांसमोरील टिक (चेक) काढा. ज्या नावांसमोर टिक (चेक) आहे, त्या नावांचा कंस काढला जाईल." Font-Size="Medium"  ForeColor="Red"></asp:Label>

      <DIV class="right_gridnew"><asp:Panel id="pnlBhogvatdar1" runat="server" CssClass="bhogvat_grdpnl" Height="350px" ScrollBars="Auto"><%--seema11--%>
                                <asp:GridView ID="gdvBhogvatdar" runat="server" AutoGenerateColumns="False" BorderStyle="None" BorderWidth="1px" CellSpacing="3" CssClass="grid" TabIndex="1">
              <Columns>
                  <asp:TemplateField>
                      <HeaderTemplate>
                          <asp:Label ID="lblkans" runat="server" CssClass="form_lbl" Text="कंस काढा"></asp:Label>
                          <asp:CheckBox ID="ckhbracket" runat="server" AutoPostBack="True" Checked="True" OnCheckedChanged="ckhbracket_CheckedChanged" ToolTip="" />
                      </HeaderTemplate>
                      <ItemTemplate>
                          <asp:CheckBox ID="chkbrk" runat="server" AutoPostBack="True" Checked="True" OnCheckedChanged="chkbrk_CheckedChanged" ToolTip="<%# ((GridViewRow)Container).RowIndex %>" />
                      </ItemTemplate>
                      <ItemStyle Width="4%" />
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="खाता. क्र">
                      <ItemTemplate>
                          <asp:Label ID="lblColumn1" runat="server" CssClass="form_lbl" Enabled="false" Text='<%# Eval("khata_no") %>'></asp:Label>
                          <asp:TextBox ID="grd2text1" runat="server" CssClass="form_txt_85" Enabled="false" Text='<%# Eval("khata_no") %>' Visible="false"></asp:TextBox>
                      </ItemTemplate>
                      <ItemStyle Width="7%" />
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="पहिले नाव">
                      <ItemTemplate>
                          <script type="text/javascript">
//<!--
                                                    var devExists = false; var devEditExists = false; var doctype = true; var formName = ""; var textAreaName = ""; var inputModeRadioName = ""; var textFieldArr = new Array(); var comments = new Array(); var commentDivs = new Array(); var rteArr = new Array(); var divRelativePos = false; var acEnabled = false; var dx = false;
                          //--></script>
                          <div id="rtDiv1">
                          </div>
                          <asp:Label ID="lblColumn2" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("fname") %>'></asp:Label>
                          <asp:TextBox ID="grd2text2" runat="server" CssClass="form_txt_85" Text='<%# Eval("fname") %>' Visible="false">
                                                </asp:TextBox>
                          <script type="text/javascript">
//<!--
                                                    textFieldArr[textFieldArr.length] = "grd2text2"; devExists = true;
                                                    //--></script>
                          <%--<%-- <<%--script src="Scripts/Photo.jpg" type="text/javascript"></script>

                                                                <script src="Scripts/Back.jpg" type="text/javascript"></script>--%>
                          <script type="text/javascript">
//<!--
                                                    rtDiv = document.getElementById('rtDiv1');
                                                    //--></script>
                      </ItemTemplate>
                      <ItemStyle HorizontalAlign="Center" Width="12%" />
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="मधले   नाव        ">
                      <ItemTemplate>
                          <asp:Label ID="lblColumn3" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("mname") %>'></asp:Label>
                          <asp:TextBox ID="grd2text3" runat="server" CssClass="form_txt_85" Text='<%# Eval("mname") %>' Visible="false"></asp:TextBox>
                      </ItemTemplate>
                      <ItemStyle HorizontalAlign="Center" Width="12%" />
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="शेवट्चे  नाव        ">
                      <ItemTemplate>
                          <asp:Label ID="lblColumn4" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("lname") %>'></asp:Label>
                          <asp:TextBox ID="grd2text4" runat="server" CssClass="form_txt_85" Text='<%# Eval("lname") %>' Visible="false"></asp:TextBox>
                      </ItemTemplate>
                      <ItemStyle HorizontalAlign="Center" Width="12%" />
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="टोपण नाव           ">
                      <ItemTemplate>
                          <asp:Label ID="lblColumn5" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("topan_name") %>'></asp:Label>
                          <asp:TextBox ID="grd2text5" runat="server" CssClass="form_txt_85" Text='<%# Eval("topan_name") %>' Visible="false"></asp:TextBox>
                      </ItemTemplate>
                      <ItemStyle HorizontalAlign="Center" Width="12%" />
                  </asp:TemplateField>
              </Columns>
              <FooterStyle CssClass="gridfooter" />
              <PagerStyle CssClass="gridpager" />
              <SelectedRowStyle CssClass="gridselectdrow" />
              <HeaderStyle CssClass="gridheader" />
              <RowStyle CssClass="gridrow" />
          </asp:GridView>
                            </asp:Panel> </DIV>
    <br />

    <div class="row" >
        <center>
            <asp:Button ID="btn_prev" runat="server" OnClick="btn_prev_Click" Text="पुर्वावलोन"  ToolTip="पुर्वावलोन पहाण्यासाठी येथे क्लिक करा." Visible="False" TabIndex="7" />&nbsp;&nbsp;&nbsp; &nbsp;
            <asp:Button ID="btnSave" runat="server" Text="माहिती साठवा" ToolTip="माहिती साठवण्यासाठी येथे क्लिक करा." OnClick="btnSave_Click" Visible="False" OnClientClick="confirm_preview(click);" TabIndex="8" />&nbsp;&nbsp;&nbsp; &nbsp;
            <asp:Button ID="btnBack" runat="server" Text="मागे जा" ToolTip="मागे जाण्यासाठी येथे क्लिक करा." OnClick="btnBack_Click" TabIndex="9" />
            </center>
    </div>
 
</asp:Content>

