<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="linkage_pgSROFailedMutEdit.aspx.cs" Inherits="pgSROFailedMutEdit" Title="Untitled Page" MaintainScrollPositionOnPostback="true"%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="row">
 <asp:Panel ID="Panel3" runat="server" Height="115px" ScrollBars="Both" CssClass="bs_pnl"    Width="100%">
     <center>
            <asp:GridView ID="gvsroFailedMutation" runat="server" AutoGenerateColumns="False" 
                ShowFooter="True" TabIndex="3" CssClass="grid" OnSelectedIndexChanging="gvsroFailedMutation_SelectedIndexChanging" OnRowCommand="gvsroFailedMutation_RowCommand">
                <PagerSettings FirstPageText="First" LastPageText="Last" />
                <Columns>
                    <asp:CommandField ShowSelectButton="True" HeaderText="निवडा" SelectText="निवडा" />
                    
                    <asp:TemplateField HeaderText="फेरफार क्रमांक.">
                        <ItemTemplate>
                            <asp:Label ID="lblmut_no" runat="server" Text='<%# Bind("mut_no") %>' CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="फेरफार प्रकार">
                        <ItemTemplate>
                            <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("mut_name") %>' CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField> 
                    <asp:TemplateField HeaderText="फेरफार उतारा">
                        <ItemTemplate>
                            <asp:Button ID="btnReport6" runat="server" Text="फेरफार रजिस्टर  उतारा बघा" CommandName="chkreport6" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"  />
                        </ItemTemplate>
                    </asp:TemplateField>
                   <%-- <asp:TemplateField HeaderText="Index-२">
                        <ItemTemplate>
                            <asp:Button ID="btnindex2" runat="server" Text="Index-२ बघा" CommandName="chkindex2" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"  />
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                   <%-- <asp:TemplateField HeaderText="नमुना ९">
                        <ItemTemplate>
                            <asp:Button ID="btnNotice9" runat="server" Text="नमुना ९ ची नोटीस बघा" CommandName="chkreport9" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"  />
                        </ItemTemplate>
                    </asp:TemplateField>   --%>                
                </Columns>
                <FooterStyle CssClass="gridfooter" />
                <PagerStyle CssClass="gridpager" />
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView></center>

 </asp:Panel>
        </div>
        <div class="row">
        <asp:Panel ID="Panel2" runat="server" Height="115px" ScrollBars="Both" CssClass="bs_pnl"
            Width="100%" Visible="false"><center>
            <center> &nbsp;<asp:Label ID="lblSellerInfo" runat="server" CssClass="form_lbl_color" Text="लिहुन देणाऱ्याची माहिती"></asp:Label></center>
         <asp:GridView ID="grdSurveySellerKhataNameWise" runat="server" AutoGenerateColumns="False" CellPadding="1"
                    CssClass="grid" 
                    BorderStyle="None" BorderWidth="1px" CellSpacing="3" AllowPaging="True" OnRowCommand="grdSurveySellerKhataNameWise_RowCommand" >
                    <Columns>
                    
                   <asp:TemplateField HeaderText="७/१२ पहा">
                        <ItemTemplate>
                            <asp:Button ID="btnReport6" ForeColor="blue" runat="server" Text="७/१२" CommandName="7/12" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"  />
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                        <asp:TemplateField HeaderText="खाता क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblkhata_no" runat="server" Enabled="true" Text='<%# Eval("khata_no") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="temp खाता क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lbltempkhata_no" runat="server" Enabled="true" Text='<%# Eval("temp_khata_no") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                         <asp:TemplateField HeaderText="सर्वे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblpin" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblpin1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblpin2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblpin3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblpin4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblpin5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblpin6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblpin7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblpin8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                         <asp:TemplateField HeaderText="प्रथम नांव">
                            <ItemTemplate>
                                <asp:Label ID="lblfname" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="वडील / पतीचे नांव">
                            <ItemTemplate>
                                <asp:Label ID="lblmname" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="आडनांव">
                            <ItemTemplate>
                                <asp:Label ID="lbllname" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>                        
                        <asp:TemplateField HeaderText="टोपण नांव">
                            <ItemTemplate>
                                <asp:Label ID="lbltopan_name" runat="server" Enabled="true" Text='<%# Eval("topan_name") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>                        
                        <asp:TemplateField  HeaderText="नावे क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblnave_area" runat="server" Enabled="true" Text='<%# Eval("nave_area") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <%--<asp:TemplateField  HeaderText="नावे आणे">
                            <ItemTemplate>
                                <asp:Label ID="lblnave_anne" runat="server" Enabled="true" Text='<%# Eval("nave_anne") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField  HeaderText="नावे पै">
                            <ItemTemplate>
                                <asp:Label ID="lblnave_pai" runat="server" Enabled="true" Text='<%# Eval("nave_pai") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="नावे आकारणी">
                            <ItemTemplate>
                                <asp:Label ID="lblakarni" runat="server" Enabled="true" Text='<%# Eval("nave_assessment") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            </asp:TemplateField>                        
                        <%-- <asp:TemplateField HeaderText="नावे पोटखराब">
                            <ItemTemplate>
                                <asp:Label ID="lblpotkharaba" runat="server" Enabled="true" Text='<%# Eval("nave_potkharaba") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" Font-Names="Sakal Marathi" VerticalAlign="Top" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
                                                                               </center></asp:Panel>
        </div>
      <div class="row">
  <asp:Panel ID="Panel1" runat="server" Height="100px" ScrollBars="Both" CssClass="bs_pnl"
            Width="100%" Visible="false"><center>
            <asp:Label id="Label1" runat="server" Text="लिहुन घेणाऱ्याची माहिती" CssClass="form_lbl_color"></asp:Label>
     <asp:GridView ID="grdBuyerKhataNameWise" runat="server" AllowPaging="True" AutoGenerateColumns="False"
         BorderStyle="None" BorderWidth="1px" CellPadding="1" CellSpacing="3" CssClass="grid">
         <Columns>
             <%--<asp:TemplateField>
                 <ItemTemplate>
                     <asp:LinkButton ID="LinkButton12" runat="server" CausesValidation="False" CommandName="Delete"
                         Text="मिटवा" ToolTip="मिटवा"></asp:LinkButton>
                 </ItemTemplate>
                 <ItemStyle Width="10%" />
             </asp:TemplateField>--%>
             <%--<asp:TemplateField HeaderText="नवीन असल्यास ">
                 <ItemTemplate>
                     <asp:Label ID="lblTempKhata" runat="server" Text='<%# bind("TKN") %>'></asp:Label>
                 </ItemTemplate>
             </asp:TemplateField>--%>
             <asp:TemplateField HeaderText="खाता क्रमांक">
                 <ItemTemplate>
                     <asp:Label ID="lblkhata_no" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("khata_no") %>'></asp:Label>
                 </ItemTemplate>
             </asp:TemplateField>
             <asp:TemplateField HeaderText="प्रथम नांव">
                 <ItemTemplate>
                     <asp:Label ID="lblfname" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("fname") %>'></asp:Label>
                 </ItemTemplate>
             </asp:TemplateField>
             <asp:TemplateField HeaderText="वडील / पतीचे नांव">
                 <ItemTemplate>
                     <asp:Label ID="lblmname" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("mname") %>'></asp:Label>
                 </ItemTemplate>
             </asp:TemplateField>
             <asp:TemplateField HeaderText="आडनांव">
                 <ItemTemplate>
                     <asp:Label ID="lbl_lname" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("lname") %>'></asp:Label>
                 </ItemTemplate>
             </asp:TemplateField>
             <asp:TemplateField HeaderText="टोपण नांव">
                 <ItemTemplate>
                     <asp:Label ID="lbltopan_name" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("topan_name") %>'></asp:Label>
                 </ItemTemplate>
             </asp:TemplateField>
         </Columns>
         <FooterStyle CssClass="gridfooter" />
         <PagerStyle CssClass="gridpager" Font-Names="Sakal Marathi" VerticalAlign="Top" />
         <SelectedRowStyle CssClass="gridselectdrow" />
         <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
         <RowStyle CssClass="gridrow" />
     </asp:GridView></center></asp:Panel>
       <%--   <asp:HyperLink ID="HyperLink1" runat="server" BackColor="#FF8000" BorderColor="Blue"
              NavigateUrl="~/Downloads/LR-SRO.doc" Height="27px" Width="173px">माहिती भरावयाचा सूचना</asp:HyperLink>--%></div>
        <div class="row" style="text-align: center">
  <asp:Panel ID="Panel4" runat="server" Height="300px" ScrollBars="Both" CssClass="bs_pnl"
            Width="100%" Visible="false"><center>
            <asp:Label id="lblSellerBuyerKhata" runat="server" Text="सर्व्हे क्रमांक-लिहुन देणार खाती - लिहुन घेणार खाती यांची माहिती भरणे" CssClass="form_lbl_color" Visible="true"></asp:Label>
       </center>
      <center>
          <asp:GridView ID="grdSellerBuyerKhataNameWise" runat="server" 
              AutoGenerateColumns="False" CellPadding="1" Font-Names="Sakal Marathi" OnPageIndexChanging="grdSellerBuyerKhataNameWise_PageIndexChanging"
              OnRowCancelingEdit="grdSellerBuyerKhataNameWise_RowCancelingEdit" OnRowDeleting="grdSellerBuyerKhataNameWise_RowDeleting"
              OnRowEditing="grdSellerBuyerKhataNameWise_RowEditing" OnRowUpdating="grdSellerBuyerKhataNameWise_RowUpdating"
               ShowFooter="True" AutoGenerateDeleteButton="True" >
              <Columns>
                 
                  <asp:TemplateField>
                      <EditItemTemplate>
                          <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="true" CommandName="Update"
                              Text="सुधारीत" ToolTip="सुधारीत"></asp:LinkButton>|
                          <asp:LinkButton ID="LinkButton2" runat="server" CausesValidation="False" CommandName="Cancel"
                              Text="रद्द" ToolTip="रद्द"></asp:LinkButton>
                      </EditItemTemplate>
                      <ItemTemplate>
                          <asp:LinkButton ID="LinkButton4" runat="server" CausesValidation="False" CommandName="Edit"
                              Text="दुरूस्ती" ToolTip="दुरूस्ती"></asp:LinkButton>
                          <%--<asp:LinkButton ID="LinkButton12" runat="server" CausesValidation="False" CommandName="Delete"
                              Text="मिटवा" ToolTip="मिटवा"></asp:LinkButton>--%>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="सर्वे क्रमांक">
                      <ItemTemplate>
                          <asp:Label ID="lblPins" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                      </ItemTemplate>
                      <FooterTemplate>
                          <asp:TextBox ID="txtNewpins" runat="server" CssClass="form_txt_85" Visible="false"></asp:TextBox>
                          <asp:RequiredFieldValidator ID="rfvtxtNewpins" runat="server" ControlToValidate="txtNewpins"
                              CssClass="form_lbl_red_s" Display="Dynamic" Enabled="false" ErrorMessage="सर्वे क्रमांक भरा"></asp:RequiredFieldValidator>
                      </FooterTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="देणाऱ्याचा खा.क्रमांक">
                      <FooterTemplate>
                          <asp:TextBox ID="txtNewKhataNo" runat="server" CssClass="form_txt_85" Visible="false"></asp:TextBox>
                          <asp:RequiredFieldValidator ID="rfvtxtNewKhataNo" runat="server" ControlToValidate="txtNewKhataNo"
                              CssClass="form_lbl_red_s" Display="Dynamic" Enabled="false" ErrorMessage="खा.क्रमांक भरा"></asp:RequiredFieldValidator>
                      </FooterTemplate>
                      <ItemTemplate>
                          <asp:Label ID="lblSellerKhataNo" runat="server" Text='<%# Bind("seller_khata_no") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="देणाऱ्याचा temp खा.क्रमांक असल्यास">
                  
                  <EditItemTemplate>
                          <asp:TextBox ID="txt_seller_temp_khata_no" runat="server" CssClass="form_txt_85"  
                              Text='<%# Eval("seller_temp_khata_no") %>' Font-Names="Arial"></asp:TextBox><br />                          
                      </EditItemTemplate>
                      <FooterTemplate>
                          <asp:TextBox ID="txt_seller_temp_khata_no" Text='<%# Eval("seller_temp_khata_no") %>' runat="server" CssClass="form_txt_85" Visible="false"></asp:TextBox>
                         
                      </FooterTemplate>
                      <ItemTemplate>
                          <asp:Label ID="lblSellerTempKhataNo" runat="server" Text='<%# Bind("seller_temp_khata_no") %>' Font-Names="Arial"></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="देणाऱ्याचं नाव">
                      <FooterTemplate>
                          <asp:TextBox ID="txtNewSellerName" runat="server" CssClass="form_txt_85" Visible="false"></asp:TextBox>
                          <asp:RequiredFieldValidator ID="rfvtxtNewSellerName" runat="server" ControlToValidate="txtNewSellerName"
                              CssClass="form_lbl_red_s" Display="Dynamic" Enabled="false" ErrorMessage="नाव भरा"></asp:RequiredFieldValidator>
                      </FooterTemplate>
                      <ItemTemplate>
                          <asp:Label ID="lblSellerName" runat="server" Text='<%# Bind("seller_fullname") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="नावे क्षेत्र">
                      <ItemTemplate>
                          <asp:Label ID="lbl_Nave_totalArea" runat="server" Text='<%# Bind("nave_totalArea") %>'></asp:Label>
                      </ItemTemplate>
                      <FooterTemplate>
                          <asp:TextBox ID="txtNewNave_totalArea" runat="server" CssClass="form_txt_85" Visible="false"></asp:TextBox>
                          <%--<asp:RequiredFieldValidator ID="rfvtxtNewNave_totalArea" runat="server" ControlToValidate="txtNewNave_area"
                                            Enabled="false" ErrorMessage="नावे क्षेत्र भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator>
                                --%>
                      </FooterTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="नावे लागवडी योग्य क्षेत्र">
                      <ItemTemplate>
                          <asp:Label ID="lbl_Nave_area" runat="server" Text='<%# Bind("nave_area") %>'></asp:Label>
                      </ItemTemplate>
                      <%-- <FooterTemplate>
                                        <asp:TextBox ID="txtNewNave_area" runat="server"  Visible="false"  CssClass="form_txt_85"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNewNave_area" runat="server" ControlToValidate="txtNewNave_area"
                                            Enabled="false" ErrorMessage="नावे क्षेत्र भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </FooterTemplate>--%>
                      <EditItemTemplate >
                          <asp:TextBox ID="txt_Nave_area" Enabled="false" runat="server" CssClass="form_txt_85" Text='<%# Eval("nave_area") %>'></asp:TextBox><br />
                          <asp:RequiredFieldValidator ID="rfvtxt_Nave_area" runat="server" ControlToValidate="txt_Nave_area"
                              CssClass="form_lbl_red_s" Display="Dynamic" ErrorMessage="क्षेत्र भरा"></asp:RequiredFieldValidator>
                      </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="नावे पोटखराब">
                      <ItemTemplate>
                          <asp:Label ID="lbl_nave_potkharaba" runat="server" Text='<%# Bind("nave_potkharaba") %>'></asp:Label>
                      </ItemTemplate>
                      <EditItemTemplate>
                          <asp:TextBox ID="txt_Nave_potkharaba" Enabled="false" runat="server" CssClass="form_txt_85" Text='<%# Eval("nave_potkharaba") %>'></asp:TextBox><br />
                          <asp:RequiredFieldValidator ID="rfvtxt_Nave_potkharaba" runat="server" ControlToValidate="txt_Nave_potkharaba"
                              CssClass="form_lbl_red_s" Display="Dynamic" ErrorMessage="पोटखराब क्षेत्र भरा"></asp:RequiredFieldValidator>
                      </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="नावे आणे" Visible="false">
                      <ItemTemplate>
                          <asp:Label ID="lbl_Nave_anne" runat="server" Text='<%# Bind("nave_anne") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="नावे पै" Visible="false">
                      <ItemTemplate>
                          <asp:Label ID="lbl_Nave_pai" runat="server" Text='<%# Bind("nave_pai") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="नावे आकारणी" Visible="false">
                      <ItemTemplate>
                          <asp:Label ID="lbl_nave_assessment" runat="server" Text='<%# Bind("nave_assessment") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="विक्री लागवडी योग्य क्षेत्र" Visible="false">
                      <EditItemTemplate>
                          <asp:TextBox ID="txt_vikri_area" runat="server" Enabled="false" CssClass="form_txt_85" Text='<%# Eval("vikri_area") %>'></asp:TextBox><br />
                          <asp:RequiredFieldValidator ID="rfvtxt_vikri_area" runat="server" ControlToValidate="txt_vikri_area"
                              CssClass="form_lbl_red_s" Display="Dynamic" ErrorMessage="क्षेत्र भरा"></asp:RequiredFieldValidator>
                      </EditItemTemplate>
                      <FooterTemplate>
                          <asp:TextBox ID="txtNew_vikri_area" runat="server" CssClass="form_txt_85" Visible="false"></asp:TextBox>
                          <asp:RequiredFieldValidator ID="rfvtxtNew_vikri_area" runat="server" ControlToValidate="txtNew_vikri_area"
                              CssClass="form_lbl_red_s" Display="Dynamic" Enabled="false" ErrorMessage="विक्री क्षेत्र भरा"></asp:RequiredFieldValidator>
                      </FooterTemplate>
                      <ItemTemplate>
                          <asp:Label ID="lbl_Vikri_area" runat="server" Text='<%# Bind("vikri_area") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="विक्री पोटखराब क्षेत्र"  Visible="false">
                      <EditItemTemplate>
                          <asp:TextBox ID="txt_vikri_potkharaba" runat="server" Enabled="false" CssClass="form_txt_85" Text='<%# Eval("vikri_potkharaba") %>'></asp:TextBox><br />
                          <%--<asp:RequiredFieldValidator ID="rfvtxt_vikri_area" runat="server" ControlToValidate="txt_vikri_p"
                                            ErrorMessage="क्षेत्र भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                      </EditItemTemplate>
                      <FooterTemplate>
                          <asp:TextBox ID="txtNew_potkharaba_area" runat="server" CssClass="form_txt_85" Visible="false"></asp:TextBox>
                          <%--<asp:RequiredFieldValidator ID="rfvtxtNew_vikri_area" runat="server" ControlToValidate="txtNew_vikri_area"
                                            Enabled="false" ErrorMessage="विक्री क्षेत्र भरा" CssClass="form_lbl_red_s" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                      </FooterTemplate>
                      <ItemTemplate>
                          <asp:Label ID="lbl_Vikri_potkharaba" runat="server" Text='<%# Bind("vikri_potkharaba") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="घेणाऱ्याचा खा.क्रमांक नवीन असल्यास ">
                  <EditItemTemplate>
                          <asp:TextBox ID="txt_buyer_khata_notemp" runat="server" CssClass="form_txt_85" 
                              Text='<%# Eval("TKN") %>'></asp:TextBox><br />
                          <%--<asp:RequiredFieldValidator ID="rfvtxt_buyer_khata_notemp" runat="server" ControlToValidate="txt_buyer_khata_notemp"
                              CssClass="form_lbl_red_s" Display="Dynamic" ErrorMessage="घेणाऱ्याचा खा.क्र भरा"></asp:RequiredFieldValidator>--%>
                      </EditItemTemplate>
                      <FooterTemplate>
                          <asp:TextBox ID="txt_buyer_khata_notemp" runat="server" CssClass="form_txt_85" Visible="false"></asp:TextBox>
                          <%--<asp:RequiredFieldValidator ID="rfvtxt_buyer_khata_notemp" runat="server" ControlToValidate="txtNew_purchase_area"
                              CssClass="form_lbl_red_s" Display="Dynamic" Enabled="false" ErrorMessage="घेणाऱ्याचा खा.क्रमांकभरा"></asp:RequiredFieldValidator>--%>
                      </FooterTemplate>
                  
                      <ItemTemplate>
                          <asp:Label ID="lblbuyer_khata_notemp" runat="server" Text='<%# Bind("TKN") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="घेणाऱ्याचा खा.क्रमांक">
                   <EditItemTemplate>
                          <asp:TextBox ID="txt_buyer_khata_no" runat="server" CssClass="form_txt_85" 
                              Text='<%# Eval("buyer_khata_no") %>'></asp:TextBox><br />
                          <%--<asp:RequiredFieldValidator ID="rfvtxt_buyer_khata_notemp" runat="server" ControlToValidate="txt_buyer_khata_notemp"
                              CssClass="form_lbl_red_s" Display="Dynamic" ErrorMessage="घेणाऱ्याचा खा.क्र भरा"></asp:RequiredFieldValidator>--%>
                      </EditItemTemplate>
                      <FooterTemplate>
                          <%--<asp:RequiredFieldValidator ID="rfvtxt_buyer_khata_notemp" runat="server" ControlToValidate="txtNew_purchase_area"
                              CssClass="form_lbl_red_s" Display="Dynamic" Enabled="false" ErrorMessage="घेणाऱ्याचा खा.क्रमांकभरा"></asp:RequiredFieldValidator>--%>
                          <asp:TextBox ID="txt_buyer_khata_no" runat="server" CssClass="form_txt_85" Visible="false"></asp:TextBox>
                          <asp:RequiredFieldValidator ID="rfvtxtNew_buyer_khata_no" runat="server" ControlToValidate="txtNew_buyer_khata_no" CssClass="form_lbl_red_s" Display="Dynamic" Enabled="false" ErrorMessage="खा.क्रमांक भरा"></asp:RequiredFieldValidator>
                      </FooterTemplate>
                      <ItemTemplate>
                          <asp:Label ID="lblbuyer_khata_no" runat="server" Text='<%# Bind("buyer_khata_no") %>'></asp:Label>
                      </ItemTemplate>
                      <FooterTemplate>
                          <asp:TextBox ID="txtNew_buyer_khata_no" runat="server" CssClass="form_txt_85" Enabled="false"
                              Text="0" Visible="false"></asp:TextBox>
                          <asp:RequiredFieldValidator ID="rfvtxtNew_buyer_khata_no" runat="server" ControlToValidate="txtNew_buyer_khata_no"
                              CssClass="form_lbl_red_s" Display="Dynamic" Enabled="false" ErrorMessage="खा.क्रमांक भरा"></asp:RequiredFieldValidator>
                      </FooterTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="घेणाऱ्या खातेदाराचे नाव">
                      <FooterTemplate>
                          <asp:TextBox ID="txtNewBuyerName" runat="server" CssClass="form_txt_85" Visible="false"></asp:TextBox>
                          <asp:RequiredFieldValidator ID="rfvtxtNewBuyerName" runat="server" ControlToValidate="txtNewBuyerName"
                              CssClass="form_lbl_red_s" Display="Dynamic" Enabled="false" ErrorMessage="नाव भरा"></asp:RequiredFieldValidator>
                      </FooterTemplate>
                      <ItemTemplate>
                          <asp:Label ID="lblBuyerName" runat="server" Text='<%# Bind("buyer_fullname") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="घेणाऱ्या खातेदाराचे हिस्सा लागवडी योग्य क्षेत्र">
                      <EditItemTemplate>
                          <asp:TextBox ID="txt_purchase_area" runat="server" Enabled="false" CssClass="form_txt_85" 
                              Text='<%# Eval("purchase_area") %>'></asp:TextBox><br />
                          <asp:RequiredFieldValidator ID="rfvtxt_purchase_area" runat="server" ControlToValidate="txt_purchase_area"
                              CssClass="form_lbl_red_s" Display="Dynamic" ErrorMessage="क्षेत्र भरा"></asp:RequiredFieldValidator>
                      </EditItemTemplate>
                      <FooterTemplate>
                          <asp:TextBox ID="txtNew_purchase_area" runat="server" CssClass="form_txt_85" Visible="false"></asp:TextBox>
                          <asp:RequiredFieldValidator ID="rfvtxtNew_purchase_area" runat="server" ControlToValidate="txtNew_purchase_area"
                              CssClass="form_lbl_red_s" Display="Dynamic" Enabled="false" ErrorMessage="Purchase area भरा"></asp:RequiredFieldValidator>
                      </FooterTemplate>
                      <ItemTemplate>
                          <asp:Label ID="lbl_purchase_area" runat="server" Text='<%# Bind("purchase_area") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="घेणाऱ्या खातेदाराचे हिस्सा पोटखराब क्षेत्र">
                      <EditItemTemplate>
                          <asp:TextBox ID="txt_buyer_potkharaba" runat="server" Enabled="false" CssClass="form_txt_85" Text='<%# Eval("buyer_potkharaba") %>'></asp:TextBox><br />
                      </EditItemTemplate>
                      <FooterTemplate>
                          <asp:TextBox ID="txtNew_nave_potkharaba" runat="server" CssClass="form_txt_85" Visible="false"></asp:TextBox>
                      </FooterTemplate>
                      <ItemTemplate>
                          <asp:Label ID="lbl_purchase_potkharaba" runat="server" Text='<%# Bind("buyer_potkharaba") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="आकारणी" Visible="false">
                      <EditItemTemplate>
                          <asp:TextBox ID="txt_akarni" runat="server" CssClass="form_txt_85" Enabled="false"
                              Text='<%# Bind("buyer_assessment") %>'></asp:TextBox><br />
                      </EditItemTemplate>
                      <ItemTemplate>
                          <asp:Label ID="lbl_akarni" runat="server" Text='<%# Bind("buyer_assessment") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="नवीन फ़ेरफ़ार क्रमांक" Visible="false">
                      <ItemTemplate>
                          <asp:Label ID="lbl_mut_no" runat="server" Text='<%# Bind("mut_no") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
              </Columns>
              <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
          </asp:GridView>
          &nbsp;</center>
  </asp:Panel>
            &nbsp;
            <asp:Button ID="Button2" runat="server" Text="पूर्वावलोकन" OnClick="Button2_Click" CssClass="form_lbl" />&nbsp;
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="साठवा" Width="62px" CssClass="form_lbl"/></div>
        


 <asp:HiddenField ID="hfVillageName" runat="server"></asp:HiddenField>
 <asp:HiddenField ID="hfCcode" runat="server" ></asp:HiddenField>
 
 
</asp:Content>