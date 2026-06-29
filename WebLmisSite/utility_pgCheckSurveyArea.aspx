<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="utility_pgCheckSurveyArea.aspx.cs" Inherits="pgCheckSurveyArea" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <style type="text/css" charset="utf-8">
         
          tr:hover { 
   background-color: #fff333;
}
</style>
    <script type="text/javascript">
        function CheckOne(Checkbox) {
           
                var GridVwHeaderChckbox = document.getElementById("<%=gdvSurveySearch.ClientID %>");
            for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                if (Checkbox == GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0]) {
                    if (Checkbox.checked) {
                        GridVwHeaderChckbox.rows[i].style.backgroundColor = '#33ff77';
                    }
                    else {
                        GridVwHeaderChckbox.rows[i].style.backgroundColor = '';

                    }
                }
            }
        }

        // Get the instance of PageRequestManager.
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        // Add initializeRequest and endRequest
        prm.add_initializeRequest(prm_InitializeRequest);
        prm.add_endRequest(prm_EndRequest);

        // Called when async postback begins
        function prm_InitializeRequest(sender, args) {
            // get the divImage and set it to visible
            var panelProg = $get('divImage');
            panelProg.style.display = '';
            // reset label text
            var lbl = $get('<%= this.lblText.ClientID %>');
             lbl.innerHTML = 'Loading......';
         }

         // Called when async postback ends
         function prm_EndRequest(sender, args) {
             // get the divImage and hide it again
             var panelProg = $get('divImage');
             panelProg.style.display = 'none';
         }
        </script>
      <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="row">
                <div align="center">
                    <asp:Label ID="tblTotalNoOfSurveys" runat="server" CssClass="form_lbl" Text="Label"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblSkip" runat="server" CssClass="form_lbl" Text="सर्व्हे क्रमांक"></asp:Label>&nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtSurvey" runat="server"  CssClass="form_txt"></asp:TextBox>
                    &nbsp;&nbsp; <asp:Label ID="lbllimit" CssClass="form_lbl" runat="server" Text="निवडायचे एकूण सर्व्हे"></asp:Label>&nbsp;&nbsp; <asp:TextBox ID="txtLimit" runat="server"  CssClass="form_txt"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnSelect" runat="server" Text="निवडा" CssClass="form_lbl" OnClick="btnSelect_Click"/>
                    <br />
                    <asp:Label ID="Label5" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="#FF0066" Text="* अक्षरी ७/१२ शोधण्यासाठी ० सर्वे क्रमांक वापरावा. "></asp:Label>
                    </div>
            </div>
            <br />
    <div class="row">
            <div align="center">
                    <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1" TabIndex="1"  BorderWidth="1px" CssClass="grid">
                    <EmptyDataTemplate>
                    </EmptyDataTemplate>
                    <EmptyDataRowStyle HorizontalAlign="center" ForeColor="Red" />
                    <Columns>
                        <asp:TemplateField HeaderText="ज्या ७/१२ चे क्षेत्र किंवा एकक हस्तहलिखित ७/१२ प्रमाणे नाही असे ७/१२ निवडा">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkselect"  onclick="CheckOne(this);" runat="server" />
                            </ItemTemplate>
                            <HeaderStyle Width="200px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn" runat="server" Text='<%# Eval("pin") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle Width="60px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन१ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn1" runat="server" Text='<%# Eval("pin1") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन२ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन३ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन४ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन५ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन६ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन७ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन८ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="सध्य स्थितीतील क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblTotalAreaH" runat="server" Enabled="true" Text='<%# Eval("area") %>'
                                    CssClass="form_lbl"></asp:Label>                              
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField> 
                         <asp:TemplateField HeaderText="सध्य स्थितीतील पोटखराब क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblPotkharaba" runat="server" Enabled="true" Text='<%# Eval("potkharaba") %>'
                                    CssClass="form_lbl"></asp:Label>                              
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField> 
                         <asp:TemplateField HeaderText="सध्य स्थितीतील क्षेत्राचे एकक">
                            <ItemTemplate>
                                <asp:Label ID="lblUnit" runat="server" Enabled="true" Text='<%# Eval("unit") %>'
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
                </div>

         <div align="center">
              <br />
              <asp:Button ID="Button1" runat="server" Text="साठवा" CssClass="form_lbl" OnClick="Button1_Click" Width="121px" Enabled="False" />
                </div>
       
        </div>

              <div id="divImage" style="display: none">
                         <div id="blur">

                <asp:Panel ID="Panel3" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
              
                        <img alt="" src="Image/process.gif"  width="200px" height="300px" />
                     <asp:Label ID="lblText" runat="server" Font-Bold="true" ForeColor="White" Font-Size="Medium" Text=""></asp:Label>
                    </asp:Panel>
            </div>
                    </div>  
            </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

