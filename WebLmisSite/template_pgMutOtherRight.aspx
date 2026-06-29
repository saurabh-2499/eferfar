<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="template_pgMutOtherRight.aspx.cs" Inherits="pgMutOtherRight" 
    MaintainScrollPositionOnPostback="true" %>



<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
                    <asp:Label ID="tblTotalNoOfSurveys" runat="server" CssClass="form_lbl" Text="Label"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblSkip" runat="server" CssClass="form_lbl" Text="सर्व्हे क्रमांक (पासून)"></asp:Label>&nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtSurvey" runat="server"  CssClass="form_txt">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:TextBox><asp:Label ID="Label10" runat="server" CssClass="form_lbl" Text="पर्यंत">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:Label>पर्यंत&nbsp;&nbsp; <asp:TextBox ID="txtTo" runat="server"  CssClass="form_txt"/>
                    &nbsp;&nbsp; <asp:Label ID="lbllimit" CssClass="form_lbl" runat="server" Text="निवडायचे एकूण सर्व्हे (Limit)"></asp:Label>&nbsp;&nbsp; <asp:TextBox ID="txtLimit" runat="server"  CssClass="form_txt"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnSelect" runat="server" Text="शोधा" CssClass="form_lbl" OnClick="btnSelect_Click"/>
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
              <asp:Button ID="btnAdd" runat="server" Text="साठवा" CssClass="form_lbl" OnClick="Button2_Click" Width="121px" Enabled="true" />
                </div>
       
        </div>
             <div align="center">
              <br />
             
       
        </div>

          <div class="row">
            <div align="center">
                    <asp:GridView ID="grdSelected" runat="server" AutoGenerateColumns="False" CellPadding="1" TabIndex="1"  BorderWidth="1px" CssClass="grid" OnRowDeleting="grdSelected_RowDeleting1" >
                   
                    <Columns>                   
                      

                        <asp:CommandField ShowDeleteButton="True" />
                      

                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="Label1" runat="server" Text='<%# Eval("pin") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle Width="60px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन१ ">
                            <ItemTemplate>
                                <asp:Label ID="Label2" runat="server" Text='<%# Eval("pin1") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन२ ">
                            <ItemTemplate>
                                <asp:Label ID="Label3" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन३ ">
                            <ItemTemplate>
                                <asp:Label ID="Label4" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन४ ">
                            <ItemTemplate>
                                <asp:Label ID="Label5" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन५ ">
                            <ItemTemplate>
                                <asp:Label ID="Label6" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन६ ">
                            <ItemTemplate>
                                <asp:Label ID="Label7" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन७ ">
                            <ItemTemplate>
                                <asp:Label ID="Label8" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन८ ">
                            <ItemTemplate>
                                <asp:Label ID="Label9" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>        

                        <asp:TemplateField HeaderText="Index" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="Index" runat="server" Text='<%# Bind("Index") %>' CssClass="form_lbl"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                   
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" VerticalAlign="Top" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
                    इतर अधिकारातील प्रकार&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlOtherRights" runat="server" AutoPostBack="True" CssClass="form_drptxt_160" OnSelectedIndexChanged="ddlOtherRights_SelectedIndexChanged" visible="false">
                    </asp:DropDownList>
                </div>

             <div align="center">
              <br />
                 इतर अधिकारातील उप-प्रकार
             <asp:DropDownList  runat="server" ID="ddlOtherRightsSub" visible="false" CssClass="form_drptxt_160"></asp:DropDownList>
                </div>
               <div align="center">
              <br />
                   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; इतर अधिकारातील नोंद :&nbsp;&nbsp;<asp:TextBox ID="txtOtherRightText" runat="server" CssClass="form_lblhead" Width="377px" TextMode="MultiLine"></asp:TextBox>
                </div>
                    <div align="center">
                        <hr />
                        <asp:Label ID="lbldealinfo" runat="server" Text="व्यवहारासंबंधी माहिती " CssClass="form_lblhead"></asp:Label>
                        <hr />
                    </div>


                    &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Label ID="lbldisp1" runat="server" Font-Size="Medium" Text="मा. तहसिलदार "></asp:Label>
                    &nbsp;<asp:Label ID="lbldisp2" runat="server" Font-Size="Medium" Text="यांचे कडील  आदेश क्र"></asp:Label>
                    &nbsp;&nbsp;<asp:TextBox ID="txtAdeshNo" runat="server" Font-Size="Medium" Width="145px"></asp:TextBox>
                    &nbsp;&nbsp;<asp:Label ID="lbldisp3" runat="server" Font-Size="Medium" Text="दिनांक"></asp:Label>
                    <cc1:CalendarExtender ID="cal_extenderdate" runat="server" TargetControlID="txtDate"
                        BehaviorID="CalendarExtendertxtDate"
                        PopupButtonID="imgbtnimgdate" Format="dd/MM/yyyy">
                    </cc1:CalendarExtender>
                    &nbsp;&nbsp;<asp:TextBox ID="txtDate" runat="server" Font-Size="Medium" Enabled="False"></asp:TextBox>
                    <img id="imgbtnimgdate" alt="" src="Image/calender.jpg" />

                    <br />
                    &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Label ID="lbldisp4" runat="server" Font-Size="Medium" Text="अन्वये खालील स.नं./ग.नं. इतर अधिकारात नोंद घेण्याचे आदेश झाले असल्याने सदर चे ७/१२ वर इतर अधिकारात नोंद घेण्यात येत आहे."></asp:Label>
                    <br />
                    <hr /> <div >

                   <asp:Button ID="btndeal" runat="server"  Text="व्यवहाराचा तपशील पहा " CssClass="form_lbl" OnClick="btndeal_Click" />
                   
                   &nbsp;&nbsp;
                   
                   <asp:TextBox ID="txtdeal" runat="server" Width="871px" Height="82px" TextMode="MultiLine"></asp:TextBox></div>

                    <br />
                    <div class="clear"></div>
             
         <div align="center">
              <br />
              <asp:Button ID="btnSave" runat="server" Text="फेरफार साठवा" CssClass="form_lbl" OnClick="Button1_Click" Width="121px" Enabled="False" />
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

