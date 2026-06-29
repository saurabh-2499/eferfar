<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgFerfarNoChange.aspx.cs" Inherits="pgFerfarNoChange" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
    <div class="clear_br">
    </div>
    
       
                    <div class="row">
                        <asp:Panel ID="pnlSurveySelection" runat="server">
                        सर्व्हे क्रमांक: &nbsp; <asp:TextBox ID="txtsurvey" runat="server" TabIndex="18" CssClass="form_txt" MaxLength="20" CausesValidation="True" Width="90px"
                            ToolTip="कृपया सर्व्हे क्रमांक टाका" ></asp:TextBox>  &nbsp; &nbsp;  <asp:Button ID="btnSearchSurveyNo" Text="सर्व्हे क्रमांक शोधा" runat="server" 
                            ToolTip="सर्वे क्रमांक शोधा"  CssClass="form_lbl" OnClick="btnSearchSurveyNo_Click" /> &nbsp; &nbsp;  <asp:Button ID="BtnCharSurveyNoSearch" runat="server" CssClass="form_lbl" 
                            Text=" अक्षरी ७/१२ सर्व्हे क्रमांक शोधा" ToolTip=" अक्षरी ७/१२ सर्व्हे क्रमांक शोधा" OnClick="BtnCharSurveyNoSearch_Click"  />&nbsp;&nbsp;<asp:Label ID="lblSurveyDisp" runat="server" Text="निवडलेला सर्व्हे क्रमांक :" Visible="false"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblSurvey" runat="server" Text=""></asp:Label> &nbsp;&nbsp;<asp:Button ID="btnCancel" Text="रद्द करा" runat="server" 
                            ToolTip="रद्द करण्यासाठी येथे क्लिक करा."  CssClass="form_lbl" OnClick="btnCancel_Click" />
                            </asp:Panel>
                    </div>
        <br />
                    
    

    <asp:Panel ID="pnlSurveySearch" runat="server" Height="150px" ScrollBars="Auto">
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
           <center>
               <asp:Panel ID="pnlOptions" runat="server">
<asp:Button ID="btnOwnerMutNoCorrection" runat="server" Text="भोगवटादाराचे नावासमोरील फेरफार क्रमांक बदलणे" CssClass="form_lbl" OnClick="btnOwnerMutNoCorrection_Click" Enabled="False" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="btnOtherRightsMutNoCorrection" runat="server" Text="इतर अधिकारातील फेरफार क्रमांक बदलणे" CssClass="form_lbl" OnClick="btnOtherRightsMutNoCorrection_Click" Enabled="False" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="btnHistoryMutNoCorrection" runat="server" Text="इतर फेरफार क्रमांक बदलणे" CssClass="form_lbl" OnClick="btnHistoryMutNoCorrection_Click" Enabled="False" />
                   </asp:Panel>
               </center>
       </div>


     
           <div id="divpopup_chklOwnerMutNo" class="ontop" ></div>
          
         <asp:Panel ID="pnlchklOwnerMutNo" runat="server"  Visible="False" CssClass="popupPnl_bhudarna_survey"  >
             <br />
                <center>  <asp:Label ID="Label1" runat="server" Text="भोगवटादाराचे नावासमोरील फेरफार क्र बदलणे" CssClass="form_lblhead" ></asp:Label></center>
          <div class="row">   भोगवटादाराचे नावासमोरील फेरफार क्र: &nbsp;
                                        <asp:CheckBoxList ID="chklOwnerMutNo" runat="server" CssClass="checkbox_face" 
                                            RepeatDirection="Horizontal" 
                                            AutoPostBack="True" OnSelectedIndexChanged="chklOwnerMutNo_SelectedIndexChanged" Font-Names="sakal marathi ">
                                        </asp:CheckBoxList> 
              </div>
              <div>
                    <asp:Panel id="pnlOwner" runat="server" CssClass="bhogvat_grdpnl" Height="150px"  ScrollBars="Auto">
                                <asp:GridView ID="gdvOwner" runat="server" AutoGenerateColumns="False" BorderStyle="None" BorderWidth="1px" CellSpacing="3" CssClass="grid"    TabIndex="1" OnRowDeleting="gdvOwner_RowDeleting">
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:Label ID="lblnivda" runat="server" CssClass="form_lbl" Text="निवडा"></asp:Label>
                                    &nbsp;<asp:CheckBox ID="chkeffect" runat="server" AutoPostBack="True" OnCheckedChanged="chkeffect_CheckedChanged" ToolTip="नावासमोरील फेरफार क्रमांक  बदलण्यासाठी सहभाग  घेणारे सर्व खातेदार निवडण्यासाठी  येथे निवडा करा." />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <center>
                                        <asp:CheckBox ID="chkselect" runat="server" AutoPostBack="True" OnCheckedChanged="chkselect_CheckedChanged" ToolTip="<%# ((GridViewRow)Container).RowIndex %>" />
                                    </center>
                                </ItemTemplate>
                                <ItemStyle Width="6%" />
                            </asp:TemplateField>
                            
                            
                            
                            <asp:TemplateField HeaderText="खाता क्रमांक">
                                <ItemTemplate>
                                    <asp:Label ID="lblkhataNo" runat="server" CssClass="form_lbl" Enabled="false" Text='<%# Eval("khata_no") %>'></asp:Label>
                                    <asp:TextBox ID="grd2khataNo" runat="server" CssClass="form_txt_85" Enabled="false" Text='<%# Eval("khata_no") %>' Visible="false"></asp:TextBox>
                                </ItemTemplate>
                                <ItemStyle Width="20%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="नाव" >
                                <ItemTemplate>
                                    
                                    <asp:Label ID="lblName" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("fullname") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" Width="30%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="पहिले नाव" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblFname" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("fname") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="मधले   नाव        " Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblMname" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("mname") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="शेवटचे    नाव        " Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblLname" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("lname") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="टोपण नाव           " Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblTopanName" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("topan_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                          
                            <asp:TemplateField HeaderText=" फेरफार क्रमांक               ">
                                <ItemTemplate>
                                    <asp:Label ID="lblMutNo" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("mut_no") %>'> </asp:Label>
                                    
                           
                        
                                </ItemTemplate>
                                <ItemStyle Width="10%" />
                            </asp:TemplateField>

                            <asp:CommandField ShowDeleteButton="True" Visible="true" ShowHeader="True" HeaderText="मिटवा"
                                        DeleteText="नष्ट करा" ></asp:CommandField>

                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                        <PagerStyle CssClass="gridpager" />
                        <SelectedRowStyle CssClass="gridselectdrow" />
                        <HeaderStyle CssClass="gridheader" />
                        <RowStyle CssClass="gridrow" />
                    </asp:GridView>
                            </asp:Panel>
                 <br />
                 <center>
                 <asp:Button ID="btnAdd" runat="server" Text="समावेश करणे"   ToolTip="समावेश करण्यासाठी येथे क्लिक करा."  CssClass="form_lbl" OnClick="btnAdd_Click" Enabled="False"/>
                  </center>
                 <br />
                  <asp:Panel id="pnlOwnerChange" runat="server" CssClass="bhogvat_grdpnl" Height="150px" ScrollBars="Auto">
                                <asp:GridView ID="gdvOwnerChange" runat="server" AutoGenerateColumns="False" BorderStyle="None" BorderWidth="1px" CellSpacing="3" CssClass="grid"    TabIndex="1" >
                        <Columns>
                            <asp:TemplateField HeaderText="खाता क्रमांक">
                                <ItemTemplate>
                                    <asp:Label ID="lblkhataNoNew" runat="server" CssClass="form_lbl" Enabled="false" Text='<%# Eval("khata_no") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="20%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="नाव" >
                                <ItemTemplate>
                                    <asp:Label ID="lblNameNew" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("fullname") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" Width="30%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="पहिले नाव" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn2New" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("fname") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="मधले   नाव        " Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn3New" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("mname") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="शेवटचे    नाव        " Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn4New" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("lname") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="टोपण नाव           " Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblColumn5New" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("topan_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                          
                            <asp:TemplateField HeaderText="जुना फेरफार क्रमांक               ">
                                <ItemTemplate>
                                    <asp:Label ID="lblmutnoOLd" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("mut_no") %>'> </asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="10%" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="नविन फेरफार क्रमांक               ">
                                <ItemTemplate>
                                    <asp:TextBox ID="grd2textMutNoNew" runat="server" CssClass="form_txt_85" Text='<%# Eval("mut_no") %>' Visible="true"></asp:TextBox>
                                     <asp:RegularExpressionValidator ID="regev" runat="server" CssClass="form_lbl" Visible="true" ControlToValidate="grd2textMutNoNew" ErrorMessage="योग्य फेरफार क्रमांक टाका." ValidationExpression="^[0-9]*$" ValidationGroup="a"></asp:RegularExpressionValidator>
                                </ItemTemplate>
                                <ItemStyle Width="10%" />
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

             <center>
                   <asp:Button ID="btnSave" runat="server" Text="साठवा"
                                CssClass="form_lbl" ToolTip="साठवा करण्यासाठी येथे क्लिक करा." Enabled="False" OnClick="btnSave_Click"  ></asp:Button> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
             <asp:Button ID="btnbackOwnerMutNo" runat="server" Text="मागे जा"
                                CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnbackOwnerMutNo_Click" ></asp:Button>
                 </center>
             <br />
             </asp:Panel>

    <br />


    <div id="divpopup_chklOtherRightsMutNo" class="ontop" ></div>
          
         <asp:Panel ID="pnlchklOtherRightsMutNo" runat="server"  Visible="False" CssClass="popupPnl_bhudarna_survey"  >
             <br />
                <center>  <asp:Label ID="Label2" runat="server" Text="इतर अधिकारातील तपशिलासमोरील फेरफार क्रमांक बदलने" CssClass="form_lblhead" ></asp:Label></center>
          <div class="row">इतर अधिकारातील तपशिलासमोरील फेरफार क्रमांक: &nbsp;
                                        <asp:CheckBoxList ID="chklOtherRightsMutNo" runat="server" CssClass="checkbox_face" 
                                            RepeatDirection="Horizontal" 
                                            AutoPostBack="True"  Font-Names="sakal marathi " OnSelectedIndexChanged="chklOtherRightsMutNo_SelectedIndexChanged">
                                        </asp:CheckBoxList> 
              </div>
              <div>
                    <asp:Panel id="pnlgdvOtherRights" runat="server" CssClass="bhogvat_grdpnl" Height="150px"  ScrollBars="Auto">
                                <asp:GridView ID="gdvOtherRights" runat="server" AutoGenerateColumns="False" BorderStyle="None" BorderWidth="1px" CellSpacing="3" CssClass="grid"    TabIndex="1" OnRowDeleting="gdvOtherRights_RowDeleting">
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:Label ID="lblnivdaotherrights" runat="server" CssClass="form_lbl" Text="निवडा"></asp:Label>
                                    &nbsp;<asp:CheckBox ID="chkeffectotherrights" runat="server" AutoPostBack="True"  ToolTip="इतर अधिकारातील तपशिलासमोरील फेरफार क्रमांक बदलण्यासाठी सहभाग घेणारे सर्व खातेदार निवडण्यासाठी येथे निवडा करा." OnCheckedChanged="chkeffectotherrights_CheckedChanged" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <center>
                                        <asp:CheckBox ID="chkselectotherrights" runat="server" AutoPostBack="True"  ToolTip="<%# ((GridViewRow)Container).RowIndex %>" OnCheckedChanged="chkselectotherrights_CheckedChanged" />
                                    </center>
                                </ItemTemplate>
                                <ItemStyle Width="6%" />
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="इतर अधिकारातील तपशील" >
                                <ItemTemplate>
                                    
                                    <asp:Label ID="lblTapshil" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("tenant_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" Width="30%" />
                            </asp:TemplateField>
                           
                          
                            <asp:TemplateField HeaderText=" फेरफार क्रमांक               ">
                                <ItemTemplate>
                                    <asp:Label ID="lblMutNoOtherRights" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("mut_no") %>'> </asp:Label>
                                   
                                </ItemTemplate>
                                <ItemStyle Width="10%" />
                            </asp:TemplateField>

                            <asp:CommandField ShowDeleteButton="True" Visible="true" ShowHeader="True" HeaderText="मिटवा"
                                        DeleteText="नष्ट करा" ></asp:CommandField>

                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                        <PagerStyle CssClass="gridpager" />
                        <SelectedRowStyle CssClass="gridselectdrow" />
                        <HeaderStyle CssClass="gridheader" />
                        <RowStyle CssClass="gridrow" />
                    </asp:GridView>
                            </asp:Panel>
                 <br />
                 <center>
                 <asp:Button ID="btnAddOtherRights" runat="server" Text="समावेश करणे"   ToolTip="समावेश करण्यासाठी येथे क्लिक करा."  CssClass="form_lbl"  Enabled="False" OnClick="btnAddOtherRights_Click"/>
                  </center>
                 <br />
                  <asp:Panel id="pnlgdvOtherRightsChanges" runat="server" CssClass="bhogvat_grdpnl" Height="150px" ScrollBars="Auto">
                                <asp:GridView ID="gdvOtherRightsChanges" runat="server" AutoGenerateColumns="False" BorderStyle="None" BorderWidth="1px" CellSpacing="3" CssClass="grid"    TabIndex="1" >
                        <Columns>
                            <asp:TemplateField HeaderText="इतर अधिकारातील तपशील" >
                                <ItemTemplate>
                                    <asp:Label ID="lblTapshilChnges" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("tenant_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" Width="30%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="जुना फेरफार क्रमांक               ">
                                <ItemTemplate>
                                    <asp:Label ID="lblMutNoOtherRightsOld" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("mut_no") %>'> </asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="10%" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="नविन फेरफार क्रमांक               ">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtMutNoOtherRightsNew" runat="server" CssClass="form_txt_85" Text='<%# Eval("mut_no") %>' Visible="true"></asp:TextBox>
                                      <asp:RegularExpressionValidator ID="regevOtherRights" runat="server" CssClass="form_lbl" Visible="true" ControlToValidate="txtMutNoOtherRightsNew" ErrorMessage="योग्य फेरफार क्रमांक टाका." ValidationExpression="^[0-9]*$" ValidationGroup="a"></asp:RegularExpressionValidator>
                                </ItemTemplate>
                                <ItemStyle Width="10%" />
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

             <center>
                   <asp:Button ID="btnSaveOtherRights" runat="server" Text="साठवा"
                                CssClass="form_lbl" ToolTip="साठवा करण्यासाठी येथे क्लिक करा." Enabled="False" OnClick="btnSaveOtherRights_Click"   ></asp:Button> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
             <asp:Button ID="btnbackOtherRights" runat="server" Text="मागे जा"
                                CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnbackOtherRights_Click"  ></asp:Button>
                 </center>
             <br />
             </asp:Panel>


    <br />
                    
    
    
    <div id="divpopup_chklHistoryMutNo" class="ontop" ></div>
          
         <asp:Panel ID="pnlchklHistoryMutNo" runat="server"  Visible="False" CssClass="popupPnl_bhudarna_survey" >
             <br />
                <center>  <asp:Label ID="Label3" runat="server" Text="इतर फेरफार क्रमांकातील फेरफार क्रमांक कमी करणे किंवा नविन फेरफार क्रमांक समावेश करणे" CssClass="form_lblhead" ></asp:Label></center>
                         
             <br />

          <div class="partition">
              इतर फेरफार क्रमांकातील फेरफार क्रमांक कमी करणे 
              <br />
              इतर फेरफार क्रमांक:
               <br />
             <asp:Panel ID="pnlchklHistoryMutNoScroll" runat="server" Height="151px" Width="251px" ScrollBars="Auto">
                                        <asp:CheckBoxList ID="chklHistoryMutNo" runat="server" CssClass="checkbox_face" 
                                            RepeatDirection="Vertical" 
                                            AutoPostBack="True"  Font-Names="sakal marathi " OnSelectedIndexChanged="chklHistoryMutNo_SelectedIndexChanged">
                                        </asp:CheckBoxList> 
                 </asp:Panel> 

              <center>
                 <asp:Button ID="btnSaveDelete" runat="server" Text="कमी करणे"   ToolTip="फेरफार क्रमांक कमी करण्यासाठी येथे क्लिक करा."  CssClass="form_lbl"  Enabled="False" OnClick="btnSaveDelete_Click" />
                  </center>
             </div>  
             
              
              <div class="partition">
              इतर फेरफार क्रमांकात नविन फेरफार क्रमांक समावेश करणे

                  <br />
                  फेरफार क्रमांक:<asp:TextBox ID="txtHistoryMutNoNew" runat="server" OnTextChanged="txtHistoryMutNoNew_TextChanged" AutoPostBack="True"></asp:TextBox>&nbsp;&nbsp;&nbsp;
                        <asp:RegularExpressionValidator ID="regevHistory" runat="server" CssClass="form_lbl" Visible="true" ControlToValidate="txtHistoryMutNoNew" ErrorMessage="योग्य फेरफार क्रमांक टाका." ValidationExpression="^[0-9]*$" ValidationGroup="a"></asp:RegularExpressionValidator>
                                 <asp:Button ID="btnAddHistroy" runat="server" Text="समावेश करणे" OnClick="btnAddHistroy_Click" />
                    <asp:Panel id="pnlgdvHistory" runat="server" CssClass="bhogvat_grdpnl" Height="150px" width="250px" ScrollBars="Auto">
                                <asp:GridView ID="gdvHistory" runat="server" AutoGenerateColumns="False" BorderStyle="None" BorderWidth="1px" CellSpacing="3" CssClass="grid"    TabIndex="1" OnRowDeleting="gdvHistory_RowDeleting" >
                        <Columns>
                            <asp:TemplateField HeaderText=" फेरफार क्रमांक               ">
                                <ItemTemplate>
                                   <asp:Label ID="lblMutNoHistory" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("mut_no_new") %>'> </asp:Label>
                                  
                                </ItemTemplate>
                                <ItemStyle Width="10%" />
                            </asp:TemplateField>
                            <asp:CommandField ShowDeleteButton="True" Visible="true" ShowHeader="True" HeaderText="मिटवा"
                                        DeleteText="नष्ट करा" ></asp:CommandField>
                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                        <PagerStyle CssClass="gridpager" />
                        <SelectedRowStyle CssClass="gridselectdrow" />
                        <HeaderStyle CssClass="gridheader" />
                        <RowStyle CssClass="gridrow" />
                    </asp:GridView>
                            </asp:Panel>
              <center>
                 <asp:Button ID="btnSaveAdd" runat="server" Text="साठवा"   ToolTip="फेरफार क्रमांक समावेश करण्यासाठी येथे क्लिक करा."  CssClass="form_lbl"  Enabled="False" OnClick="btnSaveAdd_Click" />
                  </center>
                 
                </div>

             <div class="row">
             <center>
                   
             <asp:Button ID="btnbackHistory" runat="server" Text="मागे जा"
                                CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnbackHistory_Click"></asp:Button>
                 </center>
                 <br />
                 </div>
             </asp:Panel>
             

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

