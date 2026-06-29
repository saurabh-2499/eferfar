<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_pgEh_cdf.aspx.cs" Inherits="pgEh" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />
    <div class="row">
        <asp:Label ID="Label1" runat="server" Text="फेरफार क्रमांक : " Font-Names="Sakal Marathi"></asp:Label> &nbsp; &nbsp;<asp:DropDownList ID="drpMutNo" runat="server" ToolTip="फेरफार क्रमांक निवडण्यासाठी येथे क्लिक करा." AutoPostBack="True" OnSelectedIndexChanged="drpMutNo_SelectedIndexChanged" Font-Names="Sakal Marathi"></asp:DropDownList> &nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblmuttype" runat="server" Text="फेरफार प्रकार :-" Visible="False" Font-Names="Sakal Marathi"></asp:Label><asp:Label ID="lblmuttypeDisp" runat="server" Visible="False" Font-Names="Sakal Marathi"></asp:Label>
        <br />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblSurveyNo" runat="server" Text="सर्व्हे क्रमांक : " Visible="False" Font-Names="Sakal Marathi"></asp:Label>
    </div>
    <div class="row">
        <asp:Panel ID="Panel1" runat="server" hight ="500px" ScrollBars="Auto">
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
                                
                                <asp:LinkButton ID="lnkselectSurvey" runat="server" CommandName="Select" Enabled="true"
                                    CssClass="form_lbl" Text="निवडा" OnClick="lnkselectSurvey_Click"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="७/१२ पाहणे" Visible="false">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkselect" runat="server" CommandName="Select" Enabled="true"
                                    CssClass="form_lbl" Text="७/१२ पहा" OnClick="lnkselect_Click"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="फेरफार रेजीस्ट पाहणे" Visible="false">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkselectVI" runat="server" CommandName="Select" Enabled="true"
                                    CssClass="form_lbl" Text="फेरफार रेजीस्ट पहा" OnClick="lnkselectVI_Click" ></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("survey") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblColumnpin" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="उपविभाग" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate >
                                <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblSurvey" runat="server" Enabled="true" Text='<%# Eval("survey") %>'
                                    CssClass="form_lbl" Visible="false"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="फेरफार क्रमांक" >
                            <ItemTemplate>
                                <asp:Label ID="lblMutno" runat="server" Enabled="true" Text='<%# Eval("mut_no_old") %>'
                                    CssClass="form_lbl" ></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                       
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblMutType" runat="server" Enabled="true" Text='<%# Eval("mut_type_old") %>'
                                    CssClass="form_lbl" ></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फेरफार प्रकार">
                            <ItemTemplate>
                                <asp:Label ID="lblMutName" runat="server" Enabled="true" Text='<%# Eval("mut_name_old") %>'
                                    CssClass="form_lbl" ></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="फेरफाराचा अंमल ७/१२ वर योग्यरीत्या न झाल्याचा मंडळ आधिकारी यांचा शेरा">
                            <ItemTemplate>
                                <asp:Label ID="lblcorrection_deal_co" runat="server" Enabled="true" Text='<%# Eval("correction_deal_co") %>'
                                    CssClass="form_lbl" Visible="true"></asp:Label>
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
    </div> 

    <br />
    <asp:Panel ID="pnlLocalNameAdd" runat="server" CssClass="popupPnl_holderhakkden" Visible="false" BackColor="#EFEFEF" > 
              <div class="clear_br">

                        </div>

           <center>
                        <asp:Label id="Label14" runat="server" Text="फेरफाराची दुरुस्ती करणे"  Font-Bold="True" CssClass="form_lblhead"></asp:Label></center>
                         <div class="clear_br">
                        </div>

           <div class="row">
                <strong style="text-decoration: double  "  > &nbsp;टीप. : फेरफार योग्यरीत्या प्रामाणित न झालेल्या फेरफारांच्या दुरुस्ती मध्ये होऊ शकणाऱ्या दुरुस्त्या खालील प्रमाणे आहेत. </strong> 
           </div>
            <div class="clear_br">
                        </div>
        <div class="row">
            &nbsp; १. देणार यांचे नाव फेरफारामध्ये कंस केले असल्यास,&nbsp; देणार यांचे नावाला कंस करणे.<br/> &nbsp; २. घेणार यांचे नाव फेरफारामध्ये घेतले असल्यास व प्रमाणित ७/१२ वर दिसत नसल्यास घेण्यासाठी उपलब्ध होईल..<br/>
            &nbsp; ३. घेणार यांचे क्षेत्रासंबधी दुरुस्ती तेव्हाच करता येईल जेव्हा घेणार यांचे क्षेत्र शून्य असेल.&nbsp; दुरुस्त क्षेत्र फेरफार व्यवहाराला अनुसरून असावे अन्यथा फेरफार तपशील व नोंद माहिती यामध्ये तफावत होऊ शकते.<br/>
            &nbsp; ४. इतर फेरफार क्रमांक या मध्ये नविन फेरफार क्रमांक टाकणे किंवा उपलब्ध फेरफार क्रमांक कमी करण्यास उपलब्ध आहे.<br/>

        </div>

                         
                             
                              <div class="clear_br">
                             </div>

        <div class="row">
                <strong style="text-decoration: underline">&nbsp;टीप. : अन्य,&nbsp; कोणत्याही प्रकारच्या दुरुस्त्या या योग्यरीत्या प्रामाणित न झालेल्या फेरफारांच्या दुरुस्ती मध्ये होऊ शकणार नाहीत. </strong> 
        </div>
         <div class="clear_br">
                             &nbsp; उदा.</div>
        <div class="row">
            &nbsp; १. सर्वे क्रमांक बदलणे <br/>
            &nbsp; २. भूधारण बदलणे.<br/>
            &nbsp; ३. क्षेत्र दुरुस्ती : ७ वरील क्षेत्र दुरुस्ती.<br/>
            &nbsp; ४. ७ वरील क्षेत्राचे एकक बदलणे.<br/>
            &nbsp; ५. देणार यांचे क्षेत्र कमी किंवा जास्त करणे.<br/>
            &nbsp; ६. नावासमोरील फेरफार क्रमांक बदलता येणार नाही.(आज्ञावली द्वारे चालू फेरफार हा उपलब्ध नसल्यास उपलब्ध होईल.) , इत्यादि .
            <br />
            <br/>

        </div>
        <div class="clear_br">

        </div>

                             <div class="row">
                             
                            


                              <center>
                                  <asp:Button ID="btnAgriLocalNameSave" runat="server" Text="फेरफाराची दुरुस्ती करणे" CssClass="form_lbl"  ToolTip="फेरफाराची दुरुस्ती करण्यासाठी येथे क्लिक करा." Font-Names="Sakal Marathi" OnClick="btnAgriLocalNameSave_Click"/>&nbsp;
                                  <asp:Button ID="Button6" runat="server"  Text="फेरफाराची दुरुस्ती करण्यास फेरफार अयोग्य असल्याची स्वंय घोषणा करणे"  CssClass="form_lbl" ToolTip="फेरफाराची दुरुस्ती करण्यास फेरफार अयोग्य असल्याची स्वंय घोषणा करण्यासाठी येथे क्लिक करा." CausesValidation="False" EnableViewState="False"  Font-Names="Sakal Marathi" OnClick="Button1_Click1"   />
                              </center>
                              <div class="clear_br">
                                  <asp:HiddenField ID="hf_concated_mut_data" runat="server" />
                                  <asp:HiddenField ID="hfSignDataString" runat="server" />
                                  <asp:HiddenField ID="HiddenField6" runat="server" />
                             </div>
                         </div>
             
                        


       </asp:Panel>


</asp:Content>

