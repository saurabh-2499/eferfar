<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="utility_pg6CDupCor.aspx.cs" Inherits="utility_pg6CDupCor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    <div class="row">
       
               <div class="clear_br">            </div>
        
        &nbsp;<asp:Label  ID="lblVillageDisp" runat="server" Text="निवडलेले गाव:"></asp:Label> &nbsp;<asp:Label  ID="lblVillage" runat="server" Text="" ForeColor="#660033" Font-Bold="true"></asp:Label> &nbsp; &nbsp; &nbsp; &nbsp;
       
        &nbsp;&nbsp;&nbsp; <asp:Label  ID="lbldup6Cdisp" runat="server" Text="डुप्लिकेट वारस नोंदवही क्रमांक:"></asp:Label> &nbsp;<asp:Label  ID="lbldup6C" runat="server" Text="" ForeColor="#660033" Font-Bold="true"></asp:Label>  &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp; &nbsp;<asp:Label  ID="lbldup6cCountdisp" runat="server" Text="एकूण डुप्लिकेट वारस नोंदवही क्रमांकाची संख्या:"></asp:Label> &nbsp;<asp:Label  ID="lbldup6cCount" runat="server" Text="" ForeColor="#660033" Font-Bold="true"></asp:Label>  &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;<asp:Button ID="btn6CDupCorrection" Text="दुरुस्ती करणे" runat="server" ToolTip="डुप्लिकेट वारस नोंदवही क्रमांकाची दुरुस्ती करण्यासाठी येथे क्लिक करा."  CssClass="form_lbl" OnClick="btn6CDupCorrection_Click" Width="134px" /><br />
        <div class="clear_br">
            </div>
        &nbsp;<asp:Label  ID="lblSelectddup6Cdisp" runat="server" Text="दुरुस्ती करण्यासाठी निवडलेला डुप्लिकेट वारस नोंदवही क्रमांक:" Visible="False"></asp:Label> &nbsp;<asp:Label  ID="lblSelectddup6C" runat="server" ForeColor="#660033" Visible="False" Font-Bold="true"></asp:Label>  &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp; &nbsp;<asp:Label  ID="lblReplace6Cdisp" runat="server" Text="डुप्लिकेट वारस नोंदवही क्रमांकासाठी सुधारित वारस नोंदवही क्रमांक:" Visible="False"></asp:Label> &nbsp;<asp:Label  ID="lblReplace6C" runat="server" ForeColor="#660033" Visible="False" Font-Bold="true"></asp:Label>  &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp;&nbsp;&nbsp;<asp:Button ID="btndup6cInfo" Text="माहिती पाहणे" runat="server" ToolTip="डुप्लिकेट वारस नोंदवही क्रमांकाची माहिती पाहण्यासाठी येथे क्लिक करा."  CssClass="form_lbl" OnClick="btndup6cInfo_Click" Width="134px" Visible="false" /> &nbsp;&nbsp;<asp:Button ID="btn6CView" runat="server" Text="वारस नोंदवही पाहणे"  OnClick="btn6CView_Click" Visible="false" CssClass="form_lbl"  /> <br/>
        
         &nbsp;<asp:Label  ID="lbldeceasedDisp" runat="server" Text="मयत खातेदार:" Visible="false"></asp:Label> &nbsp;<asp:Label  ID="lbldeceased" runat="server" Text="" ForeColor="#660033" Visible="false" Font-Bold="true"></asp:Label>  <br />
         <div class="clear_br">            </div>

         &nbsp;<asp:Label  ID="lblTotalKhataNoDisp" runat="server" Text="परिणाम होणारे एकूण खाता क्रमांक:" Visible="false"></asp:Label> &nbsp;<asp:Label  ID="lblTotalKhataNo" runat="server" Text="" ForeColor="#660033" Visible="false" Font-Bold="true"></asp:Label>  <br />
         <div class="clear_br">            </div>
         &nbsp;<asp:Label  ID="lblTotalSurveyNoDisp" runat="server" Text="परिणाम होणारे एकूण गट क्रमांक/ सर्वे क्रमांक:" Visible="false"></asp:Label> &nbsp;<asp:Label  ID="lblTotalSurveyNo" runat="server" Text="" ForeColor="#660033" Visible="false" Font-Bold="true"></asp:Label>  <br />
         <div class="clear_br">            </div>
        
        &nbsp;<asp:Label  ID="lblWarasDisp" runat="server" Text="वारस खालीलप्रमाणे:" Visible="false"></asp:Label> <br />

        <div >
                            <asp:Panel ID="panelgrdWarasNames" runat="server" ScrollBars="vertical" CssClass="bhogvat_grdpnl" Visible="true"  Width="100%" >
                                <asp:GridView ID="grdWarasNames" runat="server" BorderWidth="1px" CssClass="grid"
                                    BorderStyle="None" AutoGenerateColumns="False" CellSpacing="3"                                    
                                    TabIndex="1" >
                                    <Columns>
                                        <asp:TemplateField HeaderText="नाव">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("warasdar") %>'
                                                    CssClass="form_lbl"></asp:Label>
                                               
                                            </ItemTemplate>
                                            <ItemStyle Width="12%" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="नाते">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("buyer_relation") %>'
                                                    CssClass="form_lbl"></asp:Label>
                                               
                                            </ItemTemplate>
                                            <ItemStyle Width="12%" />

                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="वय">
                                            <ItemTemplate>
                                                <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("buyer_age") %>'
                                                    CssClass="form_lbl"></asp:Label>
                                                
                                            </ItemTemplate>
                                            <ItemStyle Width="12%" />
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
                        <br/>


        <div class="clear_br">          </div>

        <center>
          <div class="clear_br">            </div>
              <asp:Button ID="btnDup6CReplaceSave" Text="डुप्लिकेट वारस नोंदवही क्रमांकासाठी सुधारित वारस नोंदवही क्रमांक साठवणे " runat="server" ToolTip="डुप्लिकेट वारस नोंदवही क्रमांकासाठी सुधारित वारस नोंदवही क्रमांक साठवण्यासाठी येथे क्लिक करा."  CssClass="form_lbl" OnClick="btnDup6CReplaceSave_Click" Width="502px"  Visible="false"/> &nbsp;&nbsp; <asp:Button ID="btn6CView1" Text="वारस नोंदवही पाहणे" runat="server" ToolTip="वारस नोंदवही पाहण्यासाठी येथे क्लिक करा."  CssClass="form_lbl"  Width="158px"  Visible="false" OnClick="btn6CView1_Click"/><br /> <br />
         </center>

                                   <asp:Button ID="btnBacktoOptions" runat="server" Text="मागे जा" Visible="true" CssClass="form_lbl" OnClick ="btnBacktoOptions_Click" ToolTip="मागील मेनुवर जाण्यासाठी येथे क्लिक करा."   />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </center>

        <br />
    </div>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server"> </asp:UpdatePanel>


</asp:Content>

