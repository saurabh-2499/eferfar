<%@ Page Title="नियंत्रित सत्ता प्रकाराची नोंद" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true" CodeFile="template_pgAreaChangeAhwal1NTimes.aspx.cs" Inherits="pgAreaChangeAhwal1NTimes" %>
<%@ OutputCache Location="None" VaryByParam ="None" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    
    <style type="text/css" charset="utf-8">
         td:hover { 
   background-color: #ccc;
}
          tr:hover { 
   background-color: #FF5733;
}
</style>
     <script type="text/javascript" language="javascript">

         var myNamespace = {};

         myNamespace.round = function (number, precision) {
             var factor = Math.pow(10, precision);
             var tempNumber = number * factor;
             var roundedTempNumber = Math.round(tempNumber);
             return roundedTempNumber / factor;
         };


         

         function CheckAllEmp2(Checkbox) {
            
             var GridVwHeaderChckbox = document.getElementById("<%=gdvSurveySearch.ClientID %>");
             GridVwHeaderChckbox.rows[0].cells[14].getElementsByTagName("INPUT")[0].checked = false;
            
             
              for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                  if (Checkbox.checked) {
                      if (GridVwHeaderChckbox.rows[i].cells[13].getElementsByTagName("INPUT")[0].disabled != true) {
                          GridVwHeaderChckbox.rows[i].cells[13].getElementsByTagName("INPUT")[0].checked = true;
                          GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = myNamespace.round((Number(GridVwHeaderChckbox.rows[i].cells[12].getElementsByTagName("SPAN")[0].innerHTML) / 100), 4) + ' ' + GridVwHeaderChckbox.rows[i].cells[11].getElementsByTagName("SPAN")[0].innerHTML;
                          GridVwHeaderChckbox.rows[i].style.backgroundColor = '#6BA225';
                          GridVwHeaderChckbox.rows[i].cells[14].getElementsByTagName("INPUT")[0].checked = false;
                          GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = true;
                      }
                  }
                  else {
                      GridVwHeaderChckbox.rows[i].cells[13].getElementsByTagName("INPUT")[0].checked = false;
                      GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = '';
                      GridVwHeaderChckbox.rows[i].style.backgroundColor = '';
                      GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;
                  }
              }
         }

        

         function CheckAllEmp4(Checkbox) {

             var GridVwHeaderChckbox = document.getElementById("<%=gdvSurveySearch.ClientID %>");
              GridVwHeaderChckbox.rows[0].cells[13].getElementsByTagName("INPUT")[0].checked = false;
            
             
              for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                  if (Checkbox.checked) {
                      if (GridVwHeaderChckbox.rows[i].cells[14].getElementsByTagName("INPUT")[0].disabled != true) {
                          GridVwHeaderChckbox.rows[i].cells[14].getElementsByTagName("INPUT")[0].checked = true;
                          GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = myNamespace.round((Number(GridVwHeaderChckbox.rows[i].cells[12].getElementsByTagName("SPAN")[0].innerHTML) / 10000), 4) + ' ' + GridVwHeaderChckbox.rows[i].cells[11].getElementsByTagName("SPAN")[0].innerHTML;
                          GridVwHeaderChckbox.rows[i].style.backgroundColor = '#6BA225';
                          GridVwHeaderChckbox.rows[i].cells[13].getElementsByTagName("INPUT")[0].checked = false;
                          GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = true;
                      }
                  }
                  else {
                      GridVwHeaderChckbox.rows[i].cells[14].getElementsByTagName("INPUT")[0].checked = false;
                      GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = '';
                      GridVwHeaderChckbox.rows[i].style.backgroundColor = '';
                      GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;
                  }
              }
          }  
        


      

         function CheckOneSQM(Checkbox) {
             var GridVwHeaderChckbox = document.getElementById("<%=gdvSurveySearch.ClientID %>");

           
             GridVwHeaderChckbox.rows[0].cells[14].getElementsByTagName("INPUT")[0].checked = false;
            
             

             for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {

                 if (Checkbox == GridVwHeaderChckbox.rows[i].cells[13].getElementsByTagName("INPUT")[0]) {
                     if (Checkbox.checked) {
                         GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = true;
                         GridVwHeaderChckbox.rows[i].cells[14].getElementsByTagName("INPUT")[0].checked = false;                       
                         GridVwHeaderChckbox.rows[i].style.backgroundColor = '#6BA225';
                         GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = myNamespace.round((Number(GridVwHeaderChckbox.rows[i].cells[12].getElementsByTagName("SPAN")[0].innerHTML) / 100), 4) + ' ' + GridVwHeaderChckbox.rows[i].cells[11].getElementsByTagName("SPAN")[0].innerHTML;
                     }
                     else {
                         GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = '';
                         GridVwHeaderChckbox.rows[i].style.backgroundColor = '';
                         GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;
                     }
                 }
             }
         }

         function CheckOneSQM10000(Checkbox) {
             var GridVwHeaderChckbox = document.getElementById("<%=gdvSurveySearch.ClientID %>");

             GridVwHeaderChckbox.rows[0].cells[13].getElementsByTagName("INPUT")[0].checked = false;
            
            
             

               for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {

                   if (Checkbox == GridVwHeaderChckbox.rows[i].cells[14].getElementsByTagName("INPUT")[0]) {
                       if (Checkbox.checked) {
                           GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = true;
                           GridVwHeaderChckbox.rows[i].cells[13].getElementsByTagName("INPUT")[0].checked = false;                         
                           GridVwHeaderChckbox.rows[i].style.backgroundColor = '#6BA225';
                           GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = myNamespace.round((Number(GridVwHeaderChckbox.rows[i].cells[12].getElementsByTagName("SPAN")[0].innerHTML) / 10000), 4) + ' ' + GridVwHeaderChckbox.rows[i].cells[11].getElementsByTagName("SPAN")[0].innerHTML;
                       }
                       else {
                           GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = '';
                           GridVwHeaderChckbox.rows[i].style.backgroundColor = '';
                           GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;
                       }
                   }
               }
           }


         function CheckOne(Checkbox) {
             var GridVwHeaderChckbox = document.getElementById("<%=gdvSurveySearch.ClientID %>");          

              for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {

                  if (Checkbox == GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0]) {
                      if (Checkbox.checked) {
                          GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;
                             }
                      else {
                          GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = '';
                          GridVwHeaderChckbox.rows[i].style.backgroundColor = '';
                          GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;
                          GridVwHeaderChckbox.rows[i].cells[13].getElementsByTagName("INPUT")[0].checked = false;
                          GridVwHeaderChckbox.rows[i].cells[14].getElementsByTagName("INPUT")[0].checked = false;
                          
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
        <br />      
    
     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
    <asp:Panel ID="pnlnew" runat="server" Visible="false">
        <div class="row">
            <div align="center">
                <asp:Label ID="lblGridTitle" runat="server" CssClass="form_lblhead"></asp:Label>
            </div>
            <br />
            <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="350px" Width="100%">
                <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1" TabIndex="1"  BorderWidth="1px" CssClass="grid">
                    <EmptyDataTemplate>
                    </EmptyDataTemplate>
                    <EmptyDataRowStyle HorizontalAlign="center" ForeColor="Red" />
                    <Columns>
                        <asp:TemplateField HeaderText="निवडा">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkselect"  onclick="CheckOne(this);" runat="server" />
                            </ItemTemplate>
                            <HeaderStyle Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn" runat="server" Text='<%# Eval("pin") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle Width="6%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन१ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn1" runat="server" Text='<%# Eval("pin1") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle Width="6%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन२ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle Width="6%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन३ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle Width="6%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन४ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                    CssClass="form_lbl"></asp:Label>

                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन५ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन६ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन७ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="पिन८ ">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle Width="5%" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="७/१२ चे सध्य स्थितीतील एकूण क्षेत्र ">
                            <ItemTemplate>
                                <asp:Label ID="lblAreaH" runat="server" Enabled="true" Text='<%# Eval("area") %>'
                                    CssClass="form_lbl_area"></asp:Label>
                               
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                             <HeaderStyle Width="7%" />
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="७/१२ चे एकक ">
                            <ItemTemplate>
                                <asp:Label ID="lblunit" runat="server" Enabled="true" Text='<%# Eval("unit") %>'
                                    CssClass="form_lbl_unit"></asp:Label>
                                
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                              <HeaderStyle Width="7%" />
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="खातेदाराचे सध्य स्थितीतील एकूण क्षेत्र ">
                            <ItemTemplate>
                                <asp:Label ID="lblTotalAreaH" runat="server" Enabled="true" Text='<%# Eval("total_area_h") %>'
                                    CssClass="form_lbl"></asp:Label>                                
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                              <HeaderStyle Width="7%" />
                        </asp:TemplateField>

                       <%--  <asp:TemplateField HeaderText=""  InsertVisible="False">
                             <HeaderTemplate>
                                 <asp:CheckBox ID="cbH1"  onclick="CheckAllEmp1(this);" Text="मूळ हस्थलिखित ७/१२ क्षेत्र  आर.चौ.मी आहे ( *१०० )" runat="server" />
                             </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="cb1" Text="" onclick="CheckOneH(this);" runat="server" />                               
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>--%>

                        <asp:TemplateField HeaderText="" >
                             <HeaderTemplate>
                                 <asp:CheckBox ID="cbH2"  onclick="CheckAllEmp2(this);" Text="खातेदारांचे क्षेत्र हे १०० पटीने वाढले आहे ( /१०० )" runat="server" />
                             </HeaderTemplate>
                            <ItemTemplate> 
                                <asp:CheckBox ID="cb2" Text="" onclick="CheckOneSQM(this);"  Enabled='<%# Eval("chk1") %>' runat="server" />
                                 
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                             <HeaderStyle Width="7%" />
                        </asp:TemplateField>

                       <%--  <asp:TemplateField HeaderText="" InsertVisible="False" >
                             <HeaderTemplate>
                                 <asp:CheckBox ID="cbH3"  onclick="CheckAllEmp3(this);" Text="मूळ हस्थलिखित ७/१२ क्षेत्र हे.आर.चौ.मी आहे( *१०००० )" runat="server" />
                             </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="cb3" Text="" onclick="CheckOneH10000(this);" runat="server" />                               
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>--%>

                        <asp:TemplateField HeaderText="">
                             <HeaderTemplate>
                                 <asp:CheckBox ID="cbH4"  onclick="CheckAllEmp4(this);" Text="खातेदारांचे क्षेत्र हे १०००० पटीने वाढले आहे ( /१०००० )" runat="server" />
                             </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="cb4" Text="" onclick="CheckOneSQM10000(this);"  Enabled='<%# Eval("chk2") %>' runat="server" />
                                 
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                             <HeaderStyle Width="7%" />
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="दुरुस्ती नंतरचे खातेदारांचे एकूण क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblnewTotalAreaH" runat="server" Enabled="true" CssClass="form_lbl"></asp:Label>                                 
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                              <HeaderStyle Width="11%" />
                        </asp:TemplateField>

                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" VerticalAlign="Top" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" VerticalAlign="Top" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
            </asp:Panel>           
           
            <div class="clear"></div>
            <div align="center">
            </div>

            
                 </asp:Panel>
                
                <asp:Panel ID="Panel2" runat="server" >
                    <div align="center">
                        <hr />
                        <asp:Label ID="lbldealinfo" runat="server" Text="व्यवहारासंबंधी माहिती " CssClass="form_lblhead"></asp:Label>
                        <hr />
                    </div>


                    &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Label ID="lbldisp1" runat="server" Font-Size="Medium" Text="मा."></asp:Label>
                    &nbsp;&nbsp;<asp:TextBox ID="txtAdeshName" runat="server" Font-Size="Medium" Width="359px"></asp:TextBox>

                    &nbsp;&nbsp;<asp:Label ID="lbldisp2" runat="server" Font-Size="Medium" Text="यांचे कडील  आदेश क्र"></asp:Label>
                    &nbsp;&nbsp;<asp:TextBox ID="txtAdeshNo" runat="server" Font-Size="Medium" Width="410px"></asp:TextBox>
                    &nbsp;&nbsp;<asp:Label ID="lbldisp3" runat="server" Font-Size="Medium" Text="दिनांक"></asp:Label>
                    <cc1:CalendarExtender ID="cal_extenderdate" runat="server" TargetControlID="txtDate"
                        BehaviorID="CalendarExtendertxtDate"
                        PopupButtonID="imgbtnimgdate" Format="dd/MM/yyyy">
                    </cc1:CalendarExtender>
                    &nbsp;&nbsp;<asp:TextBox ID="txtDate" runat="server" Font-Size="Medium" Enabled="False"></asp:TextBox>
                    <img id="imgbtnimgdate" alt="" src="Image/calender.jpg" />

                    <br />
                    &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Label ID="lbldisp4" runat="server" Font-Size="Medium" Text="अन्वये खालील स.नं./ग.नं. क्षेत्र दुरुस्तीची नोंद घेण्याचे आदेश झाले असल्याने सदर चे ७/१२ वर क्षेत्र दुरुस्तीची नोंद घेण्यात येत आहे."></asp:Label>
                    <br />
                    <hr />

                    &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:Button ID="btndeal" runat="server"  Text="व्यवहाराचा तपशील पहा " CssClass="form_lbl" OnClick="btndeal_Click" />
                    &nbsp;&nbsp;&nbsp;
                   <div style="float:right;margin-right:300px;color: black;border:1px solid black"> <asp:Label ID="txtdeal" runat="server"></asp:Label></div>

                    <br />
                    <div class="clear"></div>
                </asp:Panel>
    
  
    <br />
    <div class="row">
        <center>
            <asp:Button ID="btnSave" runat="server" Text="  माहिती साठवा" ToolTip=" माहिती साठवा" OnClick="btnSave_Click" Enabled="False" CssClass="form_lbl" />
        </center>
    </div>
            <div id="divImage" style="display: none">
                         <div id="blur">

                <asp:Panel ID="Panel3" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
              
                        <img alt="" src="Image/process.gif"  width="200px" height="300px" />
                     <asp:Label ID="lblText" runat="server" Font-Bold="true" ForeColor="White" Font-Size="Medium" Text=""></asp:Label>
                    </asp:Panel>
            </div>
                    </div>    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

