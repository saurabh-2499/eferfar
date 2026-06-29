<%@ Page Title="" Language="C#" MasterPageFile="~/circlemaster.master" AutoEventWireup="true"  CodeFile="utility_stay_on_objection.aspx.cs" Inherits="utility_stay_on_objection" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        function checkDate(sender, args) {
            if (sender._selectedDate > new Date()) {
                alert("योग्य  दिनांक  भरा !");
                document.getElementById("<%=txtOrderDate.ClientID%>").value = '';
            }
        }

      
              // SAVE TIME AUTHENTICATION OF DIGITAL SIGNATURE 
              function CheckSign() {
                  try {
                      var certificte = new ActiveXObject("pdfSigner.Class1");
                      var c = certificte.certificate_token();
                      var pk = '<%= Session["pk"].ToString() %>';
                      if (c.split('#')[0] == pk) {
                      }
                      else {
                          alert('तुम्ही चुकीची डिजिटल सिग्नेचर वापरात आहात..');
                          window.location = window.location.protocol + '//' + window.location.hostname + '/eferfar2beta/logout.aspx';
                          return false;
                      }
                  }
                  catch (ex) {
                      alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
                      window.location = window.location.protocol + '//' + window.location.hostname + '/eferfar2beta/logout.aspx';
                      return false;
                  }
                  return true;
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
    <table style="width: 100%">
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
            <td style="width: 53px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td colspan="2">
                <asp:Label ID="lblMutationNO" runat="server"></asp:Label>
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">
                <asp:Label ID="Label6" runat="server" CssClass="form_lbl" Text="आदेश क्रमांक"></asp:Label>
&nbsp;</td>
            <td colspan="2">
                <asp:TextBox ID="txtOrderNo" CssClass="form_lbl"  runat="server" Width="184px"></asp:TextBox>
            </td>
            <td>
                <asp:Label ID="Label7" runat="server" CssClass="form_lbl" Text="आदेशचे स्रोत :"></asp:Label>
            &nbsp;&nbsp;
                <asp:DropDownList ID="ddlOfficer" CssClass="form_lbl" runat="server">
                </asp:DropDownList>
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">
                &nbsp;</td>
            <td colspan="2">
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">
                आदेश दिनांक </td>
            <td colspan="3">
                <asp:TextBox ID="txtOrderDate" CssClass="form_lbl"  runat="server" Width="184px"></asp:TextBox>
                 <cc1:CalendarExtender ID="cal_extenderdate" runat="server" TargetControlID="txtOrderDate"
                            BehaviorID="CalendarExtendertxtentringDate"
                            PopupButtonID="imgbtnimgdate" Format="dd/MM/yyyy" OnClientDateSelectionChanged="checkDate">
                        </cc1:CalendarExtender>
            &nbsp;<asp:RequiredFieldValidator ID="reqentringDate" runat="server" ControlToValidate="txtOrderDate"
                            Display="None" ErrorMessage="कृपया दिनांक निवडा." SetFocusOnError="True" ValidationGroup="Check" onkeydown="return (event.keyCode!=13);"></asp:RequiredFieldValidator>
                    <cc1:ValidatorCalloutExtender ID="vcereqentringDate" runat="server" TargetControlID="reqentringDate">
                    </cc1:ValidatorCalloutExtender>
                        <img id="imgbtnimgdate" alt="" src="Image/calender.jpg" __designer:mapid="151" /></td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
            <td style="width: 53px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">
                <asp:Label ID="Label5" runat="server" Text="शेरा"></asp:Label>
            </td>
            <td colspan="8" rowspan="3">
                <asp:TextBox ID="txtRemark" runat="server" Height="74px" TextMode="MultiLine" Width="573px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
            <td style="width: 53px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">अपलोड फाईल </td>
            <td style="width: 53px">
                <asp:FileUpload ID="fu1" CssClass="form_lbl" runat="server" Width="236px" />
            </td>
            <td>&nbsp;</td>
            <td>
                <asp:Label ID="lblmsg" runat="server" CssClass="form_lbl" Font-Bold="True" Font-Size="Large"></asp:Label>
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
            <td style="width: 53px">&nbsp;</td>
            <td>&nbsp;</td>
            <td colspan="5">
                &nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
            <td style="width: 53px">
                <asp:Button ID="btnSave" runat="server" Height="33px" OnClick="btnSave_Click" Text="साठवा" Width="77px" />
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
            <td style="width: 53px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td colspan="4">
                <asp:GridView ID="grd1" runat="server" CssClass="grid" AutoGenerateColumns="False"> <%--OnSelectedIndexChanged="grd1_SelectedIndexChanged">--%>
                    <Columns>
                    
                        <asp:TemplateField HeaderText="निवडा" meta:resourcekey="TemplateFieldResource1">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged"/>
                                            </ItemTemplate>
                                        </asp:TemplateField>   
                     
                     
                         
                         <asp:TemplateField  HeaderText="Document">
                                            <ItemTemplate>
                                                 <asp:Label ID="lblfilename" runat="server" Text='<%# Eval("stay_file_path") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>                                             
                                            </ItemTemplate>
                                        </asp:TemplateField>                        
                       <%-- <asp:CommandField SelectText="Remove" ShowSelectButton="True" />--%>
                    </Columns>
                     <FooterStyle CssClass="gridfooter" />
                                    <PagerStyle CssClass="gridpager" />
                                    <SelectedRowStyle CssClass="gridselectdrow" BackColor="#FF80FF" BorderColor="#400000" />
                                    <HeaderStyle CssClass="gridheader1" />
                                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>

    <div id="divImage" style="display: none">
                         <div id="blur">

                <asp:Panel ID="Panel1" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
              
                        <img alt="" src="Image/process.gif"  width="200px" height="300px" />
                     <asp:Label ID="lblText" runat="server" Font-Bold="true" ForeColor="White" Font-Size="Medium" Text=""></asp:Label>
                    </asp:Panel>
            </div>
                    </div>
   
</asp:Content>

