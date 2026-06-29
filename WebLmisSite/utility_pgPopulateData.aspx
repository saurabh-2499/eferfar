<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="utility_pgPopulateData.aspx.cs" Inherits="pgPopulateData" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <script type="text/javascript">     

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
              <div align="center">
              <br />
              <asp:Button ID="btnPopulateData" runat="server" Text="माहिती अद्यावत करा" CssClass="form_lbl"  Width="307px"  Enabled="True" OnClick="btnPopulateData_Click"  />
                  </div>
            <div class="row">
                <div align="center">
                   </div>
            </div>
            <br />
    <div class="row">
                <div align="center">
                   </div>
            </div>
            <br />
    <div class="row" align="center">
            <div align="center" style="width:50%;text-align:center;">
                    <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1" TabIndex="1"  BorderWidth="1px" CssClass="grid">
                    <EmptyDataTemplate>
                    </EmptyDataTemplate>
                    <EmptyDataRowStyle HorizontalAlign="center" ForeColor="Red" />
                    <Columns>                                        
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn" runat="server" Text='<%# Eval("pincase") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle Width="60px" />
                        </asp:TemplateField>                 
                         <asp:TemplateField HeaderText=" ">
                            <ItemTemplate>
                                <asp:Label ID="lblAhwal" runat="server" Enabled="true" Text='<%# Eval("ahwal") %>'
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

