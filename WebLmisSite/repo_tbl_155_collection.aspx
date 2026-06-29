<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="repo_tbl_155_collection.aspx.cs" Inherits="repo_tbl_155_collection" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <script type="text/javascript"  src="stylescript/InputCheck.js" language="javascript">


         document.onreadystatechange = function () {
             if (document.readyState == "interactive") {
                 document.getElementById('myHiddenDiv').style.display = "none";;
             }
         }
         function showDiv() {
             //document.getElementById('myHiddenDiv').style.display =""; 
             // document.images["myAnimatedImage"].src="Image/Processing1.gif"
             try {
                 var certificte = new ActiveXObject("pdfSigner.Class1");

                 var c = certificte.CheckInstallation();

                 document.getElementById("<%=Version.ClientID %>").value = c;
            }
            catch (ex) {

            }
        }

      <%--  function MultipleUserLogin()
        {
            if (confirm('जर तुम्ही दुसऱ्या मशीनवरून काम करत असाल तर आपल्या या लॉगिन ने पूर्वीचे लॉगिन हे लॉग आउट होईल अन्यथा आपणास पुढे काम करता येणार नाही.\n आपणास तरीही लॉगिन करावयाचे आहे का?'))
            {
                document.getElementById("<%=hfMultipleUsers.ClientID %>").value = "true"; 
            }
            else
            {
                window.location = window.location.protocol + '//' + window.location.hostname + '/eferfar2beta/logout.aspx';
            }
        }--%>
         //  window.onload = function () { alert("It's loaded!") }

         document.onreadystatechange = function () {
             if (document.readyState == "interactive") {
                 document.getElementById('myHiddenDiv').style.display = "none";;
             }
         }



         function RORWEb() {
             try {

                 document.getElementById('myHiddenDiv').style.display = "";
                 document.images["myAnimatedImage"].src = "Image/process.gif";
                 var certificte = new ActiveXObject("pdfSigner.Class1");
                 var c = certificte.certificate_token();
                 var pk = '<%= Session["pk"].ToString() %>';
                if (c.split('#')[0] == pk) {
                    if (confirm("सूचना : या प्रोसेसला वेळ लागू शकतो.")) {
                        //var flag = '<%= Session["IsSigned"].ToString() %>';
                        if (flag == 'True') {
                            var newwin = window.open('process.aspx', '_blank', 'height=350,width=234,top=200,left=630,status=yes,toolbar=no,menubar=no,location=no,scrollbars=no,resizable=no,titlebar=no');

                            var villagecode = document.getElementById("<%=hf_villagecode.ClientID %>").value;
                             var sevarth = document.getElementById("<%=hf_sevarth.ClientID %>").value;
                             var dbnm = document.getElementById("<%=hfDb.ClientID %>").value;
                             var schema = '<%= Session["SchemaName"].ToString() %>';
                             var certificte = new ActiveXObject("pdfSigner.Class1");
                             var count = certificte.BulkDataSign89(villagecode, sevarth, pk, dbnm, schema, 'T');
                             document.getElementById("<%=hfDb.ClientID %>").value = '';
                                 newwin.close();
                                 alert(" सदर गावाचे तलाठ्यांमार्फत होणाऱ्या सर्व्हेचे डेटा सैनिंग पूर्ण झालेले आहे.");
                             }

                         }
                     }
                     else {
                         alert('सदर डीजीटल सिग्नेचरची नोंदणी झालेली नाही.');
                     }
                     document.getElementById('myHiddenDiv').style.display = "none";
                 }
                 catch (ex) {

                     var exmsg = ex.message;

                     if (exmsg == 'Cannot find table 0.') {
                         alert(" सदर गावाचे सैनिंग पूर्ण झालेले आहे.");
                         document.getElementById('myHiddenDiv').style.display = "none";
                         newwin.close();
                     }
                     else {
                         document.getElementById('myHiddenDiv').style.display = "none";
                         alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
                         newwin.close();
                     }


                 }

             }
    </script>
    <asp:HiddenField ID="Version" runat="server" />
    <asp:HiddenField ID="hfMultipleUsers" runat="server" />
    <div class="printdiv">

    </div>
     <a id="MainContent" name="MainContent"></a>
    <div class="loading" align="center">
        <h1>कृपया प्रतीक्षा करा.....</h1>
        <br />
  
        <img alt="" src="Image/process.gif" style="width: 212px; height: 220px" />
    </div>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel ID="Panel1" runat="server">
                <asp:Panel ID="printPanel" runat="server">
                    <div class="bs_pnl_s">
                        <center>
                        <%--<asp:LinkButton ID="lbkbtnwhatsnew" runat="server"  OnClick="lbkbtnwhatsnew_Click" Font-Size="Larger" Font-Bold="true">नवीन काय ? (What's New)</asp:LinkButton>--%>
                            <asp:Label ID="lblwhatsnew" runat="server" Font-Size="X-Large" Font-Bold="true" Text="खाता दुरुस्ती दरम्यान प्रमाणित केलेल्या इतर फेरफारांची दुरुस्ती "></asp:Label>
                            </center>
                    </div>
                       </asp:Panel>

                  </asp:Panel>
                     <asp:Panel ID="Panel2" runat="server" Width="98%">
                    <div class="bs_pnl_s">  
                          <br />
                        <asp:GridView ID="dgtbl_155_collection" runat="server"  AutoGenerateColumns="False" 
                            TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4" Width="100%" OnRowCommand="dgtbl_155_collection_RowCommand" >
                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                            <Columns>
                                <asp:TemplateField HeaderText="७/१२ योग्य आहे" ItemStyle-Width="10%"  HeaderStyle-HorizontalAlign="Center">
                                    <EditItemTemplate>
                                        <asp:CheckBox ID="chkyogya" runat="server" />
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkyogya" runat="server" OnCheckedChanged="chkyogya_CheckedChanged"  AutoPostBack="true"  />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>  
                                <asp:TemplateField HeaderText="७/१२ योग्य नाही" ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" >
                                    <EditItemTemplate>
                                        <asp:CheckBox ID="chkayogya" runat="server" />
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkayogya" runat="server" OnCheckedChanged="chkayogya_CheckedChanged" AutoPostBack="true" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField> 
                                
                                <asp:TemplateField HeaderText="७/१२ पहा" ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" >                                    
                                    <ItemTemplate>
                                        <asp:Button ID="btn7" Text="७/१२ पहा" runat="server" AutoPostBack="true" CommandName="7" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"/>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                
                                <asp:TemplateField HeaderText="गाव नमुना ६" ItemStyle-Width="15%" HeaderStyle-HorizontalAlign="Center" >                                    
                                    <ItemTemplate>
                                        <asp:Button ID="btn6" Text="गाव नमुना ६" runat="server" AutoPostBack="true"  CommandName="6" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"/>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField> 
                              
                                <asp:TemplateField HeaderText="सर्व्हे क्रमांक" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                 <asp:TemplateField ItemStyle-Width="5%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                 <asp:TemplateField  ItemStyle-Width="5%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                <asp:TemplateField  ItemStyle-Width="5%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                 <asp:TemplateField ItemStyle-Width="5%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                 <asp:TemplateField ItemStyle-Width="5%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                  <asp:TemplateField ItemStyle-Width="5%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                  <asp:TemplateField  ItemStyle-Width="5%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                  <asp:TemplateField  ItemStyle-Width="5%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                  <asp:TemplateField HeaderText="फेरफार क्रमांक" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutno" runat="server" Text='<%# Bind("mut_no") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                  <asp:TemplateField HeaderText="फेरफाराचे नाव" ItemStyle-Width="25%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("mut_name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:TemplateField>
                            </Columns>

                            

                            <FooterStyle CssClass="gridfooter" />
                            <PagerStyle CssClass="gridpager" />
                            <SelectedRowStyle CssClass="gridselectdrow" />
                            <HeaderStyle CssClass="gridheader" />
                            <RowStyle CssClass="gridrow" />
                            <AlternatingRowStyle BackColor="#B8D1F3" />
                        </asp:GridView>
                    </div>

</asp:Panel>
            <br />
            <br />
             <asp:Panel ID="Panel3" runat="server" Width="98%" Visible="false">
                 <center>
                 <div>
                     <table>
                         <tr>
                             <td>
                                   <asp:Label ID="lblremark" runat="server" Font-Size="Medium" Font-Bold="true" Text="Remark"></asp:Label>
                             </td><br />
                             <td>
                                   <asp:TextBox ID="txtremark" runat="server" TextMode="MultiLine" CssClass="form_txt_96" TabIndex="20" onkeydown = "return (event.keyCode!=13);"
                    Height="100px" Width="899px"></asp:TextBox>
                          
                             </td>
                         </tr>
                         <tr>
                             <td align="center">

                                 <asp:RegularExpressionValidator ID="RegularExpressionValidatorOrderNo" runat="server" ControlToValidate="txtremark" ForeColor="Red" dispaly="None" ValidationExpression="[^'^<~!?\\\@#$&>*;%/+]*$" ErrorMessage="*कृपया फक्त  अंक, अक्षरे, . पुर्णविराम - डॅश  _ अन्डरस्कोर भरा." Visible="True" />
                                 <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server" TargetControlID="RegularExpressionValidatorOrderNo"></cc1:ValidatorCalloutExtender>

                             </td>
                         </tr>
                     </table>
                    
                 
                 </div>
                     </center>
                 </asp:Panel>

             <br />
            <br />
             <asp:Panel ID="Panel4" runat="server" Width="98%" Visible="false">
                 <center>
                 <div>
                     <%--<asp:Button id="btnsave_btm" tabIndex="23" OnClick="btnsave_btm_Click" runat="server" Text="माहिती साठवा" OnClientClick="return CheckSign();" CssClass="form_lbl" ValidationGroup="check"></asp:Button>--%>
                       <asp:Button id="btnsave_btm" tabIndex="23" OnClick="btnsave_btm_Click" runat="server" Text="माहिती साठवा" OnClientClick="return CheckSign();" CssClass="form_lbl" ValidationGroup="check"></asp:Button>
                     <%--OnClientClick="return CheckSign();--%>

                 </div>
                     </center>
                 </asp:Panel>


                    <div class="clear_br">
                        <br />
                        <center>
                          <asp:Label ID="lblMessage" runat="server" Font-Bold="true" Visible="false" ></asp:Label>
                            </center>
                    </div>
                    <div class="clear_br">

                        <asp:HyperLink ID="HyperLink1" runat="server" Font-Bold="True" Font-Size="Medium" NavigateUrl="~/Downloads/Standard Operations Procedure.docx" Visible="False">फेरफार माहिती भरणे व प्रमाणित करणे यांचे SOP</asp:HyperLink>

                    </div>



              
         
            <br />
            <asp:Panel ID="pnl2" runat="server" Visible="False" Width="100%">
        
                <asp:HiddenField ID="hftype" runat="server" />
                <asp:HiddenField ID="hfBulkVCode" runat="server" />
                <asp:HiddenField ID="hfSevarth" runat="server" />
                <asp:HiddenField ID="hf_hash" runat="server" />
                <asp:HiddenField ID="hf_hashSign" runat="server" />
                <asp:HiddenField ID="hfKey" runat="server" />
                <asp:HiddenField ID="hf_villagecode" runat="server" />
                <asp:HiddenField ID="hf_sevarth" runat="server" />
                 <asp:HiddenField ID="hfDb" runat="server" />


                <asp:HiddenField ID="hf_host" runat="server" />
                <asp:HiddenField ID="hf_port" runat="server" />
                <asp:HiddenField ID="hfFlag" runat="server" />

                
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
        <ProgressTemplate>

            <div id="blur">

                <asp:Panel ID="PanelProgress" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
                    <br />
                    <img src="Image/process.gif"  width="200px" height="300px" />
                    <br />
                    <br />
                    <br />

                </asp:Panel>
            </div>


        </ProgressTemplate>
    </asp:UpdateProgress>





    <span id="myHiddenDiv" style="display: none">

        <div id="blur">
            &nbsp;
        </div>
        <div id="progress1">
            <img id="myAnimatedImage" alt="" src="" />

        </div>
    </span>


    <span id="Span1" style="display: none">
        <div id="Div1">&nbsp;</div>
        <div id="Div2">
            <img id="Img1" alt="" src="" />
            <font color="white">Please wait............</font>
        </div>
    </span>
    


    <asp:Image ID="Image1" runat="server" ImageUrl="~/Image/process.gif" Style="visibility: hidden" />

</asp:Content>

