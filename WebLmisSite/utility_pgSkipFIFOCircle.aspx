<%@ Page Title="" Language="C#" MasterPageFile="~/circlemaster.master" AutoEventWireup="true" CodeFile="utility_pgSkipFIFOCircle.aspx.cs" Inherits="pgSkipFIFOCircle" %>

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
       <div class="row">
            <br />
       
             <div class="column_s_wid22p"><asp:Label ID="Label27" runat="server" CssClass="form_lbl">गाव : </asp:Label>
           <asp:DropDownList ID="ddlVillage" runat="server" AutoPostBack="True"  Width="100px" OnSelectedIndexChanged="ddlVillage_SelectedIndexChanged">
                     </asp:DropDownList>
                 </div>
            <div class="column_18perwomargin">
             <asp:Label ID="lblferfar" runat="server" Text="फ़ेरफ़ार क्रंमाक:" Font-Bold="true" CssClass="form_lbl"></asp:Label>
                                <asp:DropDownList ID="ddlferfar" Height="25px" runat="server" CssClass="form_lbl" >
                                </asp:DropDownList>
                </div>
           <div class="clear_br"></div>
            <div class="row">
                
                <div class="column_s_wid22p">
                    <asp:Label ID="Label3" runat="server" CssClass="form_lbl">फेरफार FIFO मधून वगळण्याचे कारण: </asp:Label>

                </div>
                 <div class="column_18perwomargin">
                 <asp:DropDownList ID="ddlFIFOSkipReason" Height="25px" runat="server" CssClass="form_lbl" AutoPostBack="true" >
                  </asp:DropDownList>

                </div>
                </div>
           <div class="clear_br"></div>

           <div class="row">
               
                <div class="column_s_wid22p">
                    <asp:Label ID="Label4" runat="server" CssClass="form_lbl">मंडळ अधिकारी शेरा: </asp:Label>

                </div>
                 <div class="column_18perwomargin">
                     <asp:TextBox ID="txtRemark" runat="server" CssClass="form_lbl" TextMode="MultiLine" Width="743px" Height="88px"></asp:TextBox>
                             

                </div>
               </div>
           <div class="clear_br"></div>
          <div class="row">
            <div class="column_s_wid10"></div>
               <div class="column_s_wid10"></div>
                  <asp:Button ID="tbnSave" runat="server" Text="साठवा" CssClass="form_lbl" OnClick="tbnSave_Click1" />

               
              </div>

           <div class="clear_br"></div>

           <div class="row">
                <asp:GridView ID="gdvCertify" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                   
                                    BorderWidth="1px" TabIndex="3" CssClass="grid"
                                    meta:resourcekey="gdvCertifyResource1" OnRowDataBound="gdvCertify_RowDataBound" >
                                    <Columns>
                                                                    
                                        <asp:TemplateField HeaderText="फेरफार क्रमांक" meta:resourcekey="TemplateFieldResource14" ItemStyle-Width="250px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn0" runat="server" Text='<%# Eval("mut_no") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>                                                                      
                                     
                                           <asp:TemplateField HeaderText="फेरफार स्किप करण्याचे कारण" ItemStyle-Width="300px">
                                           <ItemTemplate >
                                                <asp:Label ID="Label1" runat="server" Text='<%# Eval("remark") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>                               
                                     
                                          <asp:TemplateField HeaderText="मंडळ अधिकारी शेरा"  ItemStyle-Width="450px">
                                           <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%# Eval("circle_remark") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>                                                            
                                     
                                          <asp:TemplateField HeaderText="तहसीलदार / नायब तहसीलदार शेरा"  ItemStyle-Width="450px">
                                           <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%# Eval("decision") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>   
                                        
                                        <asp:TemplateField HeaderText=""  ItemStyle-Width="450px" Visible="false">
                                           <ItemTemplate>
                                                <asp:Label ID="lblDescision" runat="server" Text='<%# Eval("decision1") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                            </ItemTemplate>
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
               टीप : हिरवा रंग हा FIFO  स्किप करण्याची परवानगी मिळालेले फेरफार दर्शवतो, लाल रंग हा FIFO  स्किप करण्याची परवानगी न  मिळालेले फेरफार दर्शवतो.
           </div>
        </div>
</asp:Content>

