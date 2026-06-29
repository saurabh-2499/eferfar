<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgAreaUnitCorrections.aspx.cs" Inherits="pgAreaUnitCorrections" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
     <script type="text/javascript" >
    function confirm_Save()
        {

        if (!confirm('७/१२ वरील दुरुस्ती केलेले क्षेत्राचे एकक योग्य आहे का ? असल्यास OK क्लिक करा.  योग्य  नसल्यास Cancel क्लिक  करा.'))
            {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "notOk";
                 document.forms[0].appendChild(confirm_value);
                 alert('कृपया, क्षेत्राचे एकक योग्य असल्यास साठवा करा..!');
                 return false;
             }
             else {
                 var confirm_value = document.createElement("INPUT");
                 confirm_value.type = "hidden";
                 confirm_value.name = "confirm_value";
                 confirm_value.value = "Ok";
                 document.forms[0].appendChild(confirm_value);
                 
             }
            
         }
         

     
        </script>
      <div class="clear_br"> 

        </div>

    <div class="row">
         &nbsp;&nbsp;<asp:label runat="server" text="सर्व्हे क्रमांक :"  CssClass="form_lbl"></asp:label> &nbsp;&nbsp;
         
                        <asp:TextBox ID="txtsurvey" runat="server" TabIndex="18" CssClass="form_txt" MaxLength="20" CausesValidation="True" Width="90px"
                            ToolTip="कृपया सर्व्हे क्रमांक टाका"></asp:TextBox>&nbsp;&nbsp;
                        <asp:Button ID="btnSearchSurveyNo" Text="सर्व्हे क्रमांक शोधा" runat="server" OnClick="btnSearchSurveyNo_Click" OnClientClick="return confirm_survey();" ValidationGroup="Valid"
                            ToolTip="सर्वे क्रमांक शोधा" TabIndex="19" CssClass="form_lbl" /> &nbsp;&nbsp;<asp:Label ID="lblSurvey" runat="server" Text=" निवडलेला सर्व्हे क्रमांक :" Visible="false"  CssClass="form_lbl"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblSurveyDisp" runat="server" Text=" " Visible="false" CssClass="form_lbl"></asp:Label>
        <br />
                <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
                    CssClass="grid" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging"
                    BorderStyle="None" BorderWidth="1px" CellSpacing="3">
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
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
                <br />


        <div class="clear_br"> 

        </div>

                             &nbsp;&nbsp;<asp:Label ID="lblArea" runat="server" CssClass="form_lbl" Text="सध्याचे एकूण क्षेत्र :" Visible="false"></asp:Label>&nbsp;&nbsp;&nbsp;
                             <asp:Label ID="lblAreaDisp" runat="server" CssClass="form_lbl" Text="" Visible="false" ></asp:Label>
                             


        <div class="clear_br"> 

        </div>

                             &nbsp;&nbsp;<asp:Label ID="lblUnitold" runat="server" CssClass="form_lbl" Text="सध्या क्षेत्राचे एकक :" Visible="false"></asp:Label>&nbsp;&nbsp;&nbsp;
                             <asp:Label ID="lblUnitoldDisp" runat="server" CssClass="form_lbl" Text="" Visible="false" ></asp:Label>
                             <div class="clear_br">

                             </div>

                             &nbsp;&nbsp;<asp:Label ID="lblUnit" runat="server" CssClass="form_lbl" Text="क्षेत्राचे एकक दुरुस्ती :" Visible="false"></asp:Label>&nbsp;&nbsp;&nbsp;
                             <%--<asp:Label ID="lblUnitDisp" runat="server" CssClass="form_lbl" Text="" Visible="false"></asp:Label>--%>
                             <asp:DropDownList ID="drpAreaUnit" runat="server" Visible="False" Enabled="False" AutoPostBack="True" OnSelectedIndexChanged="drpAreaUnit_SelectedIndexChanged" >
                                                            <asp:ListItem Value="0">--निवडा--</asp:ListItem>
                                                            <asp:ListItem Value="1">हे.आर.चौ.मी</asp:ListItem>
                                                            <asp:ListItem Value="2">आर.चौ.मी</asp:ListItem>
                                                        </asp:DropDownList>
                             <div class="clear_br">

                             </div>
    </div>
    
         <div class="row">
        <center>
        <asp:Button ID="btnMainSave" runat="server" Text="साठवा" CssClass="form_lbl" ToolTip="माहिती साठवण्यासाठी येथे क्लिक करा." OnClick="btnMainSave_Click" Enabled="False" Visible="False" OnClientClick="return confirm_Save();" />&nbsp;&nbsp;<asp:Button ID="btnCan" runat="server" Text="रद्द करा" CssClass="form_lbl" ToolTip=" रद्द करण्यासाठी येथे क्लिक करा." OnClick="btnCan_Click"    />
           </center>
    </div>

    <asp:updatepanel id="UpdatePanel1" runat="server">
         <ContentTemplate>
        <asp:Button ID="btnNotUse" runat="server" Text="Button" Style="display: none" />
       <cc1:modalpopupextender ID="mpe" runat="server" PopupControlID="pnlPopup" TargetControlID="btnNotUse"
                    OkControlID="btnYes" BackgroundCssClass="modalBackground" BehaviorID="ModalPopBehave" />

                <asp:Panel ID="pnlPopup" Visible="false" runat="server" Style="visibility: hidden; background-color: #FFFFFF; width: 40%; height: 20%; border: 3px solid #0DA9D0; border-radius: 12px; padding: 0;">
                    <div style="background-color: #2FBDF1; height: 30px; color: White; line-height: 30px; text-align: center; font-weight: bold; border-top-left-radius: 6px; border-top-right-radius: 6px;">
                        Confirmation
                    </div>
                    <div style="font-family: Arial; font-size: 14pt;">
                        <asp:Label ID="lblpopup" runat="server" Text="Label"></asp:Label>
                    </div>
                    <div style="padding: 6px;" align="right">
                        <asp:Button ID="btnYes" runat="server" Text="OK" Style="background-color: #2FBDF1; border: 1px solid #0DA9D0;" />
                    </div>
                </asp:Panel>
        </ContentTemplate>
    </asp:updatepanel>
    <asp:HiddenField ID="hfRptName" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hfOther" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hfDBATool" runat="server"></asp:HiddenField>
</asp:Content>

