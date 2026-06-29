<%@ Page Title="" Language="C#" MasterPageFile="~/Copy of InnerMaster.master" AutoEventWireup="true" CodeFile="utility_pgSkipFIFO.aspx.cs" Inherits="pgSkipFIFO" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <script type="text/javascript">
          function CheckOne(obj) {

              try {
                  var grid = obj.parentNode.parentNode.parentNode;
                  var inputs = grid.getElementsByTagName("input");
                  for (var i = 0; i < inputs.length; i++) {
                      if (inputs[i].type == "checkbox") {
                          if (obj.checked && inputs[i] != obj && inputs[i].checked) {
                              inputs[i].checked = false;
                          }
                      }
                  }

              }
              catch (e) {
                  newwin.close();
                  alert("An exception occurred !! Error name: " + e.name + ". Error message: " + e.message);

              }
          }
           </script>
    <div class="clear_br"></div>
    <div class="clear_br"></div>
       <div class="row">
            
         <div class="column_s_wid22p"><asp:Label ID="Label27" runat="server" CssClass="form_lbl">गाव : </asp:Label>
                
                 </div>
            <div class="column_18perwomargin">
          <asp:DropDownList ID="ddlVillage" runat="server" AutoPostBack="True"  Width="250px" OnSelectedIndexChanged="ddlVillage_SelectedIndexChanged">
                     </asp:DropDownList>
         </div>
           </div>
    
    <div class="clear_br"></div>
            <div class="row">
                <asp:GridView ID="gdvCertify" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                   
                                    BorderWidth="1px" TabIndex="3" CssClass="grid"
                                    meta:resourcekey="gdvCertifyResource1" >
                                    <Columns>
                                        <asp:TemplateField HeaderText="निवडा" meta:resourcekey="TemplateFieldResource1">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="True"  onclick="CheckOne(this)" OnCheckedChanged="CheckBox1_CheckedChanged" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="फेरफार रजिस्टर" meta:resourcekey="TemplateFieldResource1">
                                            <ItemTemplate>
                                                <asp:Button ID="btnMutationRegister" Enabled="false" Text="फेरफार रजिस्टर " runat="server" OnClick="btnMutationRegister_Click"  />
                                            </ItemTemplate>
                                        </asp:TemplateField>                                
                                        <asp:TemplateField HeaderText="फेरफार क्रमांक" meta:resourcekey="TemplateFieldResource14">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn0" runat="server" Text='<%# Eval("mut_no") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField HeaderText="फेरफाराचा प्रकार" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblmut_name" runat="server" Text='<%# Eval("mut_name") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblmut_nameResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>                                       
                                       <asp:TemplateField HeaderText="नोटीस तयार केल्याची दिनांक" ItemStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNoticeIntiDate" runat="server" Text='<%# Eval("notice_inti_date") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                            </ItemTemplate>

<ItemStyle Width="200px"></ItemStyle>
                                        </asp:TemplateField>                                     
                                        <asp:TemplateField HeaderText="नोटीस बजावल्याची दिनांक" ItemStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNoticeIssueDate" runat="server" Text='<%# Eval("notice_issue_date") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                            </ItemTemplate>

<ItemStyle Width="200px"></ItemStyle>
                                        </asp:TemplateField> 
                                        
                                         <asp:TemplateField HeaderText="फेरफार स्किप करण्याचे कारण" ItemStyle-Width="250px">
                                           <ItemTemplate >
                                                <asp:Label ID="lblRemark" runat="server" Text='<%# Eval("remark") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                            </ItemTemplate>

<ItemStyle Width="250px"></ItemStyle>
                                        </asp:TemplateField>                               
                                     
                                          <asp:TemplateField HeaderText="फेरफार स्किप करण्याचा निर्णय"  ItemStyle-Width="300px">
                                           <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%# Eval("circle_remark") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                            </ItemTemplate>

<ItemStyle Width="300px"></ItemStyle>
                                        </asp:TemplateField>                          
                                    </Columns>
                                    <FooterStyle CssClass="gridfooter" />
                                    <PagerStyle CssClass="gridpager" />
                                    <SelectedRowStyle CssClass="gridselectdrow" BackColor="#FF80FF" BorderColor="#400000" />
                                    <HeaderStyle CssClass="gridheader1" />
                                    <RowStyle CssClass="gridrow" />
                                </asp:GridView>
           </div>
                    <div class="clear_br"></div>
                     <div class="row">
               
                <div class="column_s_wid22p">
                    <asp:Label ID="Label4" runat="server" CssClass="form_lbl">शेरा: </asp:Label>

                </div>
                 <div class="column_18perwomargin">
                     <asp:TextBox ID="txtRemark" runat="server" CssClass="form_lbl" TextMode="MultiLine" Width="512px"></asp:TextBox>
                             

                </div>
               </div>
           <div class="clear_br"></div>
          <div class="row">
            <div class="column_s_wid10"></div>
               <div class="column_s_wid10">
                  <asp:Button ID="btnOK" runat="server" Text="मान्य करणे" CssClass="form_lbl" OnClick="btnOK_Click" /></div>
               <div class="column_s_wid10">
                  <asp:Button ID="btnCancel" runat="server" Text="अमान्य करणे" CssClass="form_lbl" OnClick="btnCancel_Click" /></div>

               
              </div>
        
</asp:Content>

