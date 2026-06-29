<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="template_pgWarasrVFVIRegistration.aspx.cs" Inherits="pgVarsregistration1" Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."
     %>

<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

      
    <script type="text/javascript">
        function checkDate(sender, args) {
            if (sender._selectedDate > new Date()) {
                alert("योग्य  दिनांक  भरा !");
                document.getElementById("<%=txtdate.ClientID%>").value = '';
            }

        }
    </script>


           
              <script type="text/javascript">
                  function checkDeathDate(sender, args) {
                      if (sender._selectedDate > new Date()) {
                          alert("योग्य  दिनांक  भरा !");
                          
                          document.getElementById("<%=txtdate.ClientID%>").value = '';
            }

        }
    </script>

          

    <script type="text/javascript">
function showsearchbox()
{
document.getElementById('searchbox').style.display = "block";
document.getElementById('fncalllbl').style.display = "none";
}

function ECT()
    {
       var txt="प्रतिबंधीत सर्व्हे / गट क्रमांक";
       var disp_txt;
       var disp_DBA;
       if(document.getElementById("<%=hfRptName.ClientID%>").value!='')
       {
            disp_txt=txt+"\n "+document.getElementById("<%=hfRptName.ClientID%>").value +" मध्ये त्रुटी असल्यामुळे जमाबंदी आयुक्त कार्यालय यांचे परिपत्रक क्रमांक/रा.भू.अ.आ.का.४/डे.दु.आ./प्र.क्रमांक १७/२०१४ दि. २३/०७/२०१४ अन्वये हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येनार नाही याची नोद घ्यावी !!!\n";
       }
       if(document.getElementById("<%=hfDBATool.ClientID%>").value!='')
       {
            disp_DBA="\n"+document.getElementById("<%=hfDBATool.ClientID%>").value +" मध्ये त्रुटी असल्यामुळे हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येणार नाही याची नोंद घ्यावी !!!\n";
       }
       alert(disp_txt+disp_DBA);
    }
    
    function ECT_Other()
    {
       alert(document.getElementById("<%=hfOther.ClientID%>").value +" मध्ये त्रुटी असल्यामुळे हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येणार नाही याची नोंद घ्यावी !!!\n");
    }
    
     function confirm_Search_khataname()
     {
          
      if ( document.getElementById("<%= txtNameCriteria.ClientID %>").value=="")
         {
            alert('खातेदार शोधण्यासाठी नाव भरा');
            return true;
         }
     }

        function CheckSign() {
            try {
                var certificte = new ActiveXObject("pdfSigner.Class1");
                var c = certificte.certificate_token();
                var pk = '<%= Session["pk"].ToString() %>';
           if (c.split('#')[0] == pk) {
               // alert("You can continue.....");
           }
           else {
               alert('तुम्ही चुकीची डिजिटल सिग्नेचर वापरात आहात.......');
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

       // Disable button that caused a postback
       //$get(args._postBackElement.id).disabled = true;
   }

   // Called when async postback ends
   function prm_EndRequest(sender, args) {
       // get the divImage and hide it again
       var panelProg = $get('divImage');
       panelProg.style.display = 'none';

       // Enable button that caused a postback
      // $get(sender._postBackSettings.sourceElement.id).disabled = false;
   }
    </script>

    <script type="text/javascript">
   function Print(elementId)
 
{
 
var printContent = document.getElementById(elementId);
 
var windowUrl = 'about:blank';
 
var uniqueName = new Date();
 
var windowName = 'Print' + uniqueName.getTime();
 
var printWindow = window.open(windowUrl, windowName, 'left=20,top=20,width=1000,height=1000,toolbar=1,resizable=0');
 
printWindow.document.write(
    '<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01//EN" "http://www.w3.org/TR/html4/strict.dtd">'+
    '<html><head>'+
    '  <link rel="stylesheet" type="text/css" charset="utf-8" href="CSS/StyleSheet.css" />'+
    '</head><body>'+printContent.innerHTML+
    '</body></html>'
);

 
//printWindow.document.write(printContent.innerHTML);
 
printWindow.document.close();
 
printWindow.focus();
 
printWindow.print();
 
printWindow.close();
 
}
    </script>

    <a id="MainContent" name="MainContent"></a>
 
    <div class="printdiv">
        <%-- <img src="Image/print.JPG" class="printbtn" alt="Print" onclick="Print('printPanel')" />--%>
    </div>
    
    <script type="text/javascript" src="stylescript/InputCheck.js"> </script>    
 
    
    <div id="printPanel">
        <div class="row" style="display: none">
            <div class="column_s_wid10">
                <asp:Label ID="lblvillage" runat="server" Text="गाव :" CssClass="form_lbl"></asp:Label>
            </div>
            <div class="column_18perwomargin">
                <asp:Label ID="lblvillagename" runat="server" CssClass="form_lbl_B"></asp:Label>
            </div>
            <div class="column_womargin">
                <asp:Label ID="lbltaluka" runat="server" CssClass="form_lbl" Text="तालुका :"></asp:Label>
            </div>
            <div class="column_womargin">
                <asp:Label ID="lbltalukaname" runat="server" CssClass="form_lbl_B"></asp:Label>
            </div>
            <div class="column">
                <asp:Label ID="lbldistrict" runat="server" CssClass="form_lbl" Text="जिल्हा :"></asp:Label>
            </div>
            <div class="column_womargin">
                <asp:Label ID="lbldistrictname" runat="server" CssClass="form_lbl_B"></asp:Label>
            </div>
        </div>
        
        <center>
            <asp:Button ID="btnBack" runat="server" Text="मागे जा" OnClick="btnBack_Click"
                CssClass="form_lbl" Visible="False" />
            <asp:Button ID="btnCancel" runat="server" Text="रदद करा" OnClick="btnCancel_Click"
                CssClass="form_lbl"  Visible="false"/>
                 <asp:Button ID="btnContinue" runat="server" TabIndex="5" Text="जतन केलेली माहिती" ToolTip="जतन केलेली माहिती" 
                        CssClass="form_lbl" OnClick="btnContinue_Click" Visible="False" />
            <asp:Button ID="btnSave" runat="server" Enabled="False" Text="माहिती साठवा" ValidationGroup="check"
                OnClick="btnSave_Click" CssClass="form_lbl" OnClientClick="return CheckSign();" Visible="false"/>
            <asp:Button ID="btnReport6D" runat="server" OnClick="btnReport6D_Click" Text="फ़ेरफ़ार रजिस्टर उतारा"
                CssClass="form_lbl" Enabled="False"   Visible="false" /></center>
                 <br />
                 <center>
                         <asp:Label ID="lblTransId" runat="server" Text="जतन क्रमांक : " Font-Bold="True"  CssClass="form_lbl_red_s" ToolTip="जतन क्रमांक : " Visible="false"></asp:Label>
                    <asp:Label ID="lblTransactionId" runat="server" CssClass="form_lbl_red_s" Font-Bold="true"  Visible="false"></asp:Label></center>
      
        <asp:Panel ID="pnltrans" runat="server" Visible="false"  >
         <center>
           
            <asp:Label ID="lbltrans" runat="server" Text="जतन क्रमांक :" Visible="False" Font-Names="Sakal Marathi" Font-Bold="True"></asp:Label><br />
                <asp:DropDownList ID="drpTransactionID" runat="server" CssClass="form_drptxt_160" Visible="false" AutoPostBack="True" OnSelectedIndexChanged="drpTransactionID_SelectedIndexChanged">
                </asp:DropDownList>
             </center></asp:Panel>
             
           <br />
        <br />
             
        <div class="row">
            <div class="column_10per_womargin">
                <asp:Label ID="lblWarasVFVINoDisp" runat="server" Text="वारस नोंदवही नोंद क्रमांक : " CssClass="form_lbl"></asp:Label></div>
            <div class="column_womargin">
                <asp:Label ID="lblWarasVFVINo" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="#cc0099"></asp:Label>
            </div>
            <div class="column_womargin">
                <asp:Label ID="Label7" runat="server" Text="फेरफार प्रकार :" CssClass="form_lbl"></asp:Label></div>
            <div class="column_womargin">
                <asp:Label ID="lblmutype" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="#cc0099"></asp:Label></div>
            

            <div class="column_10per_womargin">

        <asp:Label ID="lbldate1" runat="server" Text="वारस नोंद वही दिनांक : " CssClass="form_lbl"></asp:Label>
                <asp:Label ID="Label11" runat="server" ForeColor="red" Text="*"></asp:Label></div>
            <div class="column_womargin">
                <asp:Label ID="lblvarasdate" runat="server" Text="" CssClass="form_lbl" ForeColor="#cc0099"></asp:Label>
              <%--  <asp:TextBox ID="txtvarsdate" runat="server" Enabled="False" TabIndex="6" onkeydown = "return false;" CssClass="form_txt" ValidationGroup="check"></asp:TextBox>
                <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/Image/calender.jpg"
                    TabIndex="5" />
                <asp:RequiredFieldValidator ID="reqvarsdate" runat="server" ControlToValidate="txtvarsdate"
                    Display="None" ErrorMessage="कृपया दिनांक निवडा." ValidationGroup="check" SetFocusOnError="True"></asp:RequiredFieldValidator>--%>
                    <asp:TextBox ID="txtVarsRegistername" runat="server" TabIndex="2" CssClass="form_txt" Visible="false"></asp:TextBox>
</div>
        <div class="clear_br">
            <br />
        </div>
             </div>
        <div class="row">
            <div class="column_10per_womargin">
                <asp:Label ID="lbldate" runat="server" Text="मृत्यू दिनांक :" CssClass="form_lbl"></asp:Label>
                <asp:Label ID="Label8" runat="server" ForeColor="red" Text="*"></asp:Label></div>
            <div class="column_womargin">
                <asp:TextBox ID="txtdate" runat="server" Enabled="False" CssClass="form_txt" onkeydown = "return false;"  ValidationGroup="check"></asp:TextBox>
                 <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="txtdate" 
            ErrorMessage="मृत्यू दिनांक भरा " ValidationGroup="check"  Display="None" SetFocusOnError="True"></asp:RequiredFieldValidator>
            
             
                      
                <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Image/calender.jpg"
                    TabIndex="1" /></div>
            <div class="column_womargin">
                <asp:Label ID="Label3" runat="server" CssClass="form_lbl" Text="आडनाव/पहिले नाव/खाता क्रमांक :"></asp:Label></div>
            <div class="column_womargin" >
                <asp:TextBox ID="txtNameCriteria" runat="server" CssClass="form_txt" MaxLength="20" onkeydown = "return (event.keyCode!=13);" ></asp:TextBox>

                <asp:RequiredFieldValidator ID="rfvNameCriteria" runat="server" ControlToValidate="txtNameCriteria"
                    ErrorMessage="कृपया खातेदार शोधण्यासाठी नाव भरा ." ValidationGroup="khata" Display="None" SetFocusOnError="True"></asp:RequiredFieldValidator>
                &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                </div>
            <div class="column_womargin">
                <asp:Button ID="btnsearch" runat="server" CssClass="form_lbl" OnClick="btnsearch_Click" OnClientClick="return confirm_Search_khataname()" 
                    TabIndex="1" Text="खातेदार शोधणे" ValidationGroup="khata" Width="140px" /></div>
            <asp:Panel ID="pnlHolder" runat="server" Visible="false">
            <div class="column_10per_womargin" style="width: 8%">           
                <asp:Label ID="lblregisername" runat="server" Text="खातेदार : " CssClass="form_lbl"></asp:Label>
                <asp:Label ID="Label6" runat="server" ForeColor="red" Text="*"></asp:Label></div><div class="column_10per_womargin">
                <asp:DropDownList ID="ddlregistername" runat="server" CssClass="form_txt_160"  EnableTheming="False" OnSelectedIndexChanged="ddlregistername_SelectedIndexChanged"
                    AutoPostBack="True" Enabled="False" TabIndex="2">
                </asp:DropDownList></div></asp:Panel>
            &nbsp; &nbsp;
        </div>
        <div class="clear_br">
        </div>
        
        
         <div class="row">
            <div class="column_10per_womargin">
                <asp:Label ID="Label1" runat="server" Text="अर्जदाराचे नाव : " CssClass="form_lbl"></asp:Label>
                <asp:Label ID="Label9" runat="server" ForeColor="red" Text="*"></asp:Label></div>
            
             <div class="column_womargin" style="width: 15%">
                 <asp:TextBox ID="txtArjadar" runat="server" CssClass="form_txt" ValidationGroup="check" onkeydown = "return (event.keyCode!=13);"  MaxLength="100"></asp:TextBox>
                  <asp:RequiredFieldValidator ID="reqArjadar" runat="server" ControlToValidate="txtArjadar"
                      ErrorMessage="कृपया अर्जदाराचे नाव भरा ." ValidationGroup="check" Display="None" SetFocusOnError="True"></asp:RequiredFieldValidator><br />
             </div>
           
            <div class="column_10per_womargin">
                 <%--<asp:TextBox ID="txtvarsregiserno" runat="server" Enabled="False" onkeydown = "return (event.keyCode!=13);" ValidationGroup="check"
                    TabIndex="4" CssClass="form_txt" MaxLength="10"></asp:TextBox>--%>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                  <%--  --%>
                 <asp:Button ID="btneffect" runat="server" CssClass="form_lbl" OnClick="btneffect_Click"
                     Text="परिणाम होणारे खाता क्रमांक" Width="211px" Visible="false" />
                 <%-- <asp:RegularExpressionValidator ID="rexvarsregiserno" runat="server" ErrorMessage="कृपया अंक  भरा. "
                    ValidationExpression="^([0-9]{0,18})(\.[0-9]{0,4})?$" ValidationGroup="check" ControlToValidate="txtvarsregiserno" Display="None" SetFocusOnError="True"></asp:RegularExpressionValidator>--%>&nbsp;<br />
                 &nbsp;
             </div>
           
             
        </div><div class="clear_br">
        </div>
        

                      <div class="clear_br">
        </div>
       
        <asp:Panel ID="pnlRajptra" Visible="false" runat="server">
             <div class="clear_br">

        </div>
               <div class="row">
            <div class="column_10per_womargin">
                <asp:Label ID="lblno" runat="server" Text="राजपत्र नोंदणी क्र." CssClass="form_lbl"></asp:Label>
                <asp:Label ID="Label13" runat="server" ForeColor="red" Text="*"></asp:Label></div>
            
             <div class="column_womargin" style="width: 15%">
                 <asp:TextBox ID="txtregno" runat="server" CssClass="form_txt" ValidationGroup="check" onkeydown = "return (event.keyCode!=13);"  MaxLength="100"></asp:TextBox>
                  </div>
            <div class="column_womargin">
               
            <div class="inner_column2">
                       </div>
            <div class="column_10per_womargin" style="width: 8%">
                </div>

        </asp:Panel>

         <div class="clear_br">

        </div>
          <hr />
        <div>
         <div style="text-align:left; float:left; width:100%;">
         
          <asp:Panel ID="pnlWarasNames" runat="server" ScrollBars="horizontal" visible="false" CssClass="bs_pnl" >
            
        <asp:Label ID="Label2" runat="server" Text="वारसांची नावे खालील प्रमाणे" CssClass="form_b_color"></asp:Label>
   <div class="row">
            <div class="column_10per_womargin">
                </div>
            
            <div class="column_womargin">
                <asp:Label ID="Label14" runat="server" CssClass="form_lbl" Text="आडनाव/पहिले नाव/खाता क्रमांक :"></asp:Label></div>
            <div class="column_womargin" >
                <asp:TextBox ID="txtwarasdar" runat="server" CssClass="form_txt" MaxLength="20" onkeydown = "return (event.keyCode!=13);" ></asp:TextBox>
                </div>
                <div class="column_womargin" >  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtNameCriteria"
                    ErrorMessage="कृपया वारसदार   शोधण्यासाठी नाव भरा ." ValidationGroup="khata" Display="None" SetFocusOnError="True"></asp:RequiredFieldValidator>
                &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                </div>
            <div class="column_womargin">
                <asp:Button ID="btnwarasdar_search" runat="server" CssClass="form_lbl" OnClick="btnwarasdar_search_Click" OnClientClick="return confirm_Search_khataname()" 
                    TabIndex="1" Text="वारसदार  शोधणे" ValidationGroup="khata" Width="140px" /></div>
          
            <div class="column_womargin" style="width: 8%">           
                <asp:Label ID="lblwarasdar" runat="server" Text="वारसदार  : " CssClass="form_lbl"></asp:Label>
                <asp:Label ID="Label17" runat="server" ForeColor="red" Text="*"></asp:Label></div>
       <div class="column_womargin">
                <asp:DropDownList ID="ddlwarasname" runat="server" CssClass="form_txt_160"  EnableTheming="False"  
                    AutoPostBack="True" Enabled="False" TabIndex="2" OnSelectedIndexChanged="ddlwarasname_SelectedIndexChanged" Visible="false">
                </asp:DropDownList></div>
             
               
        </div>
               <div class="clear_br">

        </div>
          <hr />
            <asp:GridView ID="grvVars" runat="server"  AutoGenerateColumns="False"
                OnRowCancelingEdit="grvVars_RowCancelingEdit" OnRowCommand="grvVars_RowCommand"
                OnRowDeleting="grvVars_RowDeleting" OnRowEditing="grvVars_RowEditing" OnRowUpdating="grvVars_RowUpdating"  CssClass="grid" ShowFooter="True" OnRowDataBound="grvVars_RowDataBound">
               
                <Columns>
                    <asp:TemplateField HeaderText="अ.क्रमांक" Visible="False">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtAno" runat="server" Text='<%# Bind("usrno") %>'></asp:TextBox>
                            <%--asp:RequiredFieldValidator ID="rfvtxtFirstNameS" runat="server" ControlToValidate="txtAno"
                                ErrorMessage="अ.क्रमांक टाका"></asp:RequiredFieldValidator>--%>
                                
                                 </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtNewAnoS" runat="server" Visible="false" CssClass="form_txt" ></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="rfvtxtNewFirstNameS2" runat="server" ControlToValidate="txtNewAnoS"
                                Enabled="false" ErrorMessage="अ.क्रमांक टाका"></asp:RequiredFieldValidator>--%>
                                
                               <%--  <asp:RegularExpressionValidator ID="revtxtNewAnoS" runat="server" ErrorMessage="<br/>योग्य अ.क्रमांक टाका"
                                    Display="Dynamic" ControlToValidate="txtNewAnoS" ValidationExpression="^[0-9]{1,2}$"></asp:RegularExpressionValidator>
                                  --%>
                      
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblAnoS" runat="server" Text='<%# Bind("usrno") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="प्रथम नांव">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtFirstNameS" runat="server" Text='<%# Bind("fname") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxtNewFirstNameS" runat="server" ControlToValidate="txtFirstNameS"
                                ErrorMessage="प्रथम नाव टाका"></asp:RequiredFieldValidator>
                        </EditItemTemplate>
                        
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtNewFirstNameS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxtNewFirstNameS" runat="server" ControlToValidate="txtNewFirstNameS"
                                Enabled="false" ErrorMessage="प्रथम नाव टाका"></asp:RequiredFieldValidator>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblPartyFNameS" runat="server" Text='<%# Bind("fname") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="वडील/पतीचे नांव">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtMiddleNameS" runat="server" Text='<%# Bind("mname") %>' CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                          <%--  <asp:RequiredFieldValidator ID="rfvtxtMiddleNameS" runat="server" ControlToValidate="txtMiddleNameS"
                                ErrorMessage="वडील/पतीचे नाव टाका"></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtNewMiddleNameS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>
                           <%-- <asp:RequiredFieldValidator ID="rfvtxtNewMiddleNameS" runat="server" ControlToValidate="txtNewMiddleNameS"
                                Enabled="false" ErrorMessage="वडील/पतीचे नाव टाका"></asp:RequiredFieldValidator>--%>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblPartyMNameS" runat="server" Text='<%# Bind("mname") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="आडनांव">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtSurNameS" runat="server" Text='<%# Bind("lname") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="rfvtxtSurNameS" runat="server" ControlToValidate="txtSurNameS"
                                ErrorMessage="आडनाव टाका"></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtNewSurNameS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                           <%-- <asp:RequiredFieldValidator ID="rfvtxtNewSurNameS" runat="server" ControlToValidate="txtNewSurNameS"
                                Enabled="false" ErrorMessage="आडनाव टाका"></asp:RequiredFieldValidator>--%>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblPartyLNameS" runat="server" Text='<%# Bind("lname") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="टोपन/  अ.पा.क. नाव">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtAddressS" runat="server" Text='<%# Bind("topan_name") %>' CssClass="form_txt" MaxLength="75" ></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="rfvtxtAddressS" runat="server" ControlToValidate="txtAddressS"
                                ErrorMessage="टोपन नाव टाका" ></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtNewAddressS" runat="server" Visible="false" CssClass="form_txt" MaxLength="75"></asp:TextBox>
                           <%-- <asp:RequiredFieldValidator ID="rfvtxtNewAddressS" runat="server" ControlToValidate="txtNewAddressS"
                                Enabled="false" ErrorMessage="टोपन नाव टाका" ></asp:RequiredFieldValidator>--%>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label18" runat="server" Text='<%# Bind("topan_name") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="वय">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtPinCodeS" runat="server" Text='<%# Eval("buyer_age") %>' CssClass="form_txt" MaxLength="2" ></asp:TextBox>
                          <%--  <asp:RequiredFieldValidator ID="rfvtxtPinCodeS" runat="server" ControlToValidate="txtPinCodeS"
                                ErrorMessage="वय टाका" ></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtNewPinCodeS" runat="server" Visible="false" CssClass="form_txt" MaxLength="2"></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="rfvtxtNewPinCodeS" runat="server" ControlToValidate="txtNewPinCodeS"
                                Enabled="false" ErrorMessage="वय टाका" ></asp:RequiredFieldValidator>--%>
                            
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label19" runat="server" Text='<%# Bind("buyer_age") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle  HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="नाते वर्ग,  नाते,  वारसदाराची स्थिती व   मृत्यु दिनांक" HeaderStyle-HorizontalAlign ="Left">
                        <EditItemTemplate>
                           <%-- <asp:DropDownList ID="ddlRelationClass" runat="server" CssClass="form_drp" AutoPostBack="true"></asp:DropDownList>
                            <asp:DropDownList ID="ddlRelation" runat="server" CssClass="form_drp" AutoPostBack="true"></asp:DropDownList>--%>
                            <asp:TextBox ID="txtAreaS" runat="server" Text='<%# Eval("buyer_relation") %>' CssClass="form_txt"  MaxLength="50" Visible="false"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxtAreaS" runat="server" ControlToValidate="txtAreaS"
                                ErrorMessage="नाते टाका" ></asp:RequiredFieldValidator>                                
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:DropDownList ID="ddlRelationClass" runat="server" CssClass="form_drp" AutoPostBack="true" Visible="false" OnSelectedIndexChanged="ddlRelationClass_SelectedIndexChanged"></asp:DropDownList>
                            <asp:DropDownList ID="ddlRelation" runat="server" CssClass="form_drp" AutoPostBack="true" Visible="false"></asp:DropDownList>
                          
                             <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form_drp" Visible="false" >
                                <asp:ListItem Value="0">---निवडा---</asp:ListItem>
                                <asp:ListItem Value="1">हयात</asp:ListItem>
                                <asp:ListItem Value="2">मयत</asp:ListItem>
                            </asp:DropDownList>
                           







                            <asp:TextBox ID="txtdeathdate" runat="server" Enabled="False" CssClass="form_txt" onkeydown="return false;" ValidationGroup="check" Visible="false"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidatordeathdate" runat="server" ControlToValidate="txtdeathdate" ErrorMessage="मृत्यू दिनांक भरा " ValidationGroup="check" Display="None" SetFocusOnError="True"></asp:RequiredFieldValidator>
                            <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/Image/calender.jpg" Visible="false" TabIndex="1" />
                            <cc1:CalendarExtender ID="CalendarExtendertxtdeathDate" runat="server" Format="dd/MM/yyyy" PopupButtonID="ImageButton2" TargetControlID="txtdeathdate" BehaviorID="CalendarExtendertxtdeathDate" OnClientDateSelectionChanged="checkDate"></cc1:CalendarExtender>
                            <asp:TextBox ID="txtNewAreaS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxtNewAreaS" runat="server" ControlToValidate="txtNewAreaS" ErrorMessage="नाते टाका"></asp:RequiredFieldValidator>


                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblRelationClass" runat="server" Text='<%# Bind("buyer_relation_class") %>'> </asp:Label> &nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lblRelation" runat="server" Text='<%# Bind("buyer_relation") %>'></asp:Label> &nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lblRelationStatus" runat="server" Text='<%# Bind("buyer_relation_status") %>'></asp:Label> &nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lbldeathdate" runat="server" Text='<%# Bind("buyer_relation_death_date") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle  HorizontalAlign="Left" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="अ.पा.क्र">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtPresentS" runat="server" Text='<%# Eval("buyer_apk") %>' MaxLength="1" CssClass="form_txt" ></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="rfvtxtPresentS" runat="server" ControlToValidate="txtPresentS"
                                ErrorMessage="अ.पा.क्रमांक टाका" ></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtNewPresentS" runat="server" MaxLength="1" Text='<%# Eval("buyer_apk") %>' CssClass="form_txt" 
                                Visible="False" Width="50px" ></asp:TextBox>
                           <%-- <asp:RequiredFieldValidator ID="rfvtxtNewPresentS" runat="server" ControlToValidate="txtNewPresentS"
                                Enabled="false" ErrorMessage="अ.पा.क्रमांक टाका" Visible="False"></asp:RequiredFieldValidator>--%>
                                
                                 <asp:RegularExpressionValidator ID="revtxtNewPresentS" runat="server" ErrorMessage="योग्य अ.पा.क्रमांक टाका"
                                    Display="Dynamic" ControlToValidate="txtNewPresentS"
                                    ValidationExpression="^([1-9])|0$"></asp:RegularExpressionValidator>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label20" runat="server" Text='<%# Bind("buyer_apk") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle  HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField ShowHeader="False">
                        <EditItemTemplate>
                            <asp:LinkButton ID="LinkButton5" runat="server" CausesValidation="False" CommandName="Update"
                                Text="सुधारणा" Width="40px"></asp:LinkButton>
                            <asp:LinkButton ID="LinkButton6" runat="server" CausesValidation="False" CommandName="Cancel"
                                Text="रद्द करा"  Width="72px"></asp:LinkButton>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:LinkButton ID="LinkButton7" runat="server" CausesValidation="False" CommandName="New"
                                Text="नवीन" Width="70px"></asp:LinkButton>
                        </FooterTemplate>
                        <ItemTemplate >
                            <asp:LinkButton ID="LinkButton8" runat="server" CausesValidation="False" CommandName="Edit"
                                Text="संपादन" Width="40px" ></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField ShowDeleteButton="True" ShowHeader="True" DeleteText="नष्ट करा"
                        EditText="संपादन" />
                </Columns>
                <FooterStyle CssClass="gridfooter" />                
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>             
        </asp:Panel>
           <center> <asp:Label ID="lblMessage" runat="server" CssClass="form_lbl_red_s" Visible="false"></asp:Label></center>
         </div>
        
        <%--<div style="text-align:left; float:right; width:20%;">--%>
        
          
           <%--</div>--%>
        </div>
        <center>
            <br />
            &nbsp;</center>
            
             <div id="div_bhudharna" class="ontop"></div>
             <CENTER> <asp:Panel ID="pnlSurvey" runat="server" visible="false" Height="350px" ScrollBars="Auto" CssClass="popupPnl_bhudarna"  BackColor="#EFEFEF" >
            <br />
             <asp:Label ID="lblareano" runat="server" Text="खातेदाराचे एकूण खाते"  CssClass="form_b_color"></asp:Label><br />
                <asp:GridView ID="dgvAllkhatano" runat="server" AutoGenerateColumns="False"
                   
                    CssClass="grid" Width="95%">
                    <PagerSettings FirstPageText="First" LastPageText="Last" />
                    <Columns>
                        <asp:TemplateField HeaderText="निवडा">
                            <ItemTemplate>
                                <asp:CheckBox ID="cbcheck" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="खाता क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblkhata_no" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                       <%-- <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
                 <br />
                 <asp:Button ID="btnAdd" runat="server" Text="समावेश करा"  CssClass="form_lbl" OnClick="btnAdd_Click" Width="111px" />
                 <br />
                 <br />
                 <asp:Label ID="lblareano0" runat="server" CssClass="form_b_color" Text="परिणाम होणारे खाते"></asp:Label>
                 <br />
                   <asp:GridView ID="dgvEffectKhataNo" runat="server" AutoGenerateColumns="False"
                    OnSelectedIndexChanging="dgvEffectareano_SelectedIndexChanging" 
                    CssClass="grid" Width="95%">
                    <PagerSettings FirstPageText="First" LastPageText="Last" />
                    <Columns>
                      
                        <asp:TemplateField HeaderText="खाता क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblkhata_no" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                       <%-- <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                         <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblname" runat="server" Text='<%# Bind("name") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
           <asp:Button id="btnbackvaras" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnbackvaras_Click"></asp:Button>
            </asp:Panel></CENTER>
            
        <div class="clear_br">
        </div>
        <asp:Panel ID="pnlShowDeal" runat="server" Visible="false">
         <div class="row">
            <div class="column_s_wid10">
                <asp:Label ID="Label4" runat="server" Text="व्यवहाराचा तपशील" CssClass="form_lbl"></asp:Label>
                <asp:Label ID="Label15" runat="server" ForeColor="red" Text="*"></asp:Label></div>
            <div class="column_popup">
                  <asp:Label ID="lblDealdetails" runat="server"  CssClass="form_lbl" Font-Names="Sakal Marathi"  ></asp:Label>
                            <br />
                <asp:TextBox ID="txtdeal" runat="server" TextMode="MultiLine" CssClass="form_lbl" TabIndex="20" onkeydown = "return (event.keyCode!=13);"
                    Height="140px" Width="899px"></asp:TextBox>
                <br />
                <br />
                 <asp:TextBox ID="txtadddeal" runat="server" TextMode="MultiLine" CssClass="form_txt_96" TabIndex="20" onkeydown = "return (event.keyCode!=13);"
                    Height="80px" Width="896px" Visible="False"></asp:TextBox>

                </div>
            <div class="column_womargin">
                </div>
        </div>
         <div class="clear_br">
        </div>
        </asp:Panel>
        
        <div class="row">    
          <center>
             <asp:Label ID="lblMessagehow" runat="server" CssClass="form_lbl_red_s" Font-Bold="True"></asp:Label>
                   </center>   
             <center>
           <asp:Button id="btnCancel_btm" tabIndex="22" onclick="btnCancel_Click" runat="server" Text="रदद करा" CssClass="form_lbl"></asp:Button>
                <asp:Button ID="btn_show" runat="server" OnClick="btn_show_Click" Text="व्यवहाराचा तपशील "
                    TabIndex="7" ValidationGroup="check" CssClass="form_lbl" Width="250px" />
            <asp:Button ID="btnSaveDocInfo" runat="server" CssClass="form_lbl" Text="माहिती जतन करा" OnClick="btnSaveDocInfo_Click" BackColor="Orange" Visible="False" />
                     <asp:Button id="btnsave_btm" tabIndex="23" onclick="btnSave_Click" runat="server" Text="माहिती साठवा" OnClientClick="return CheckSign();" CssClass="form_lbl" Enabled="false" ValidationGroup="check"></asp:Button>
            <asp:Button id="btnReport6D_btm" tabIndex="24" onclick="btnReport6D_Click" Enabled="false" runat="server" Text="गाव नमुना ६ क - वारस नोंदवही" CssClass="form_lbl"></asp:Button>
            </center>
            </div>
       
        <asp:RequiredFieldValidator ID="rfvdate1" runat="server" ControlToValidate="txtdate"
            ErrorMessage="मृत्यू दिनांक भरा " ValidationGroup="check">*</asp:RequiredFieldValidator>
       <%-- <asp:RequiredFieldValidator ID="rvfdate2" runat="server" ControlToValidate="txtvarsdate"
            ErrorMessage="वारस नोंद दिनांक भरा " ValidationGroup="check" >*</asp:RequiredFieldValidator>--%>
        <%--<asp:RequiredFieldValidator ID="rfvno" runat="server" ControlToValidate="txtvarsregiserno"
            ErrorMessage="वारस नोंदवही नोंद क्र भरा " ValidationGroup="check">*</asp:RequiredFieldValidator>--%>
        <cc1:CalendarExtender ID="CalendarExtendertxtDate" runat="server" Format="dd/MM/yyyy"
            PopupButtonID="ImageButton1" TargetControlID="txtdate" BehaviorID="CalendarExtendertxtDate" OnClientDateSelectionChanged="checkDate">
        </cc1:CalendarExtender>
        <%--<cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" PopupButtonID="ImageButton2"
            TargetControlID="txtvarsdate" BehaviorID="CalendarExtender1" OnClientDateSelectionChanged="checkDate" >
        </cc1:CalendarExtender>--%>
        <asp:HiddenField ID="hdfforname" runat="server" />
        <asp:HiddenField ID="hdfMutno" runat="server" />    
       <%-- &nbsp;<cc1:ValidatorCalloutExtender ID="vcevarsdate" runat="server" TargetControlID="reqvarsdate">
        </cc1:ValidatorCalloutExtender>--%>  
        <cc1:ValidatorCalloutExtender ID="vceArjadar1" runat="server" TargetControlID="reqArjadar">
        </cc1:ValidatorCalloutExtender>
        <cc1:ValidatorCalloutExtender ID="vcekhatedar" runat="server" TargetControlID="rfvNameCriteria">
        </cc1:ValidatorCalloutExtender>
        
      <%--  <cc1:ValidatorCalloutExtender ID="vcevarsregiserno" runat="server" TargetControlID="rexvarsregiserno">
        </cc1:ValidatorCalloutExtender>    --%>  
        <cc1:ValidatorCalloutExtender ID="vcedate1" runat="server" TargetControlID="rfvdate1">
        </cc1:ValidatorCalloutExtender>     
       <%-- <cc1:ValidatorCalloutExtender ID="vcalldate2" runat="server" TargetControlID="rvfdate2">
        </cc1:ValidatorCalloutExtender>   --%>
       <%-- <cc1:ValidatorCalloutExtender ID="vacallno" runat="server" TargetControlID="rfvno">
        </cc1:ValidatorCalloutExtender>
        --%>
        
        <asp:HiddenField ID="hdfccode" runat="server" />
        <asp:HiddenField ID="hdfMutType" runat="server" />
        <asp:HiddenField ID="hdfMutName" runat="server" />
        <asp:HiddenField ID="hdfOprType" runat="server" />
        <asp:HiddenField ID="hdfSroThtype" runat="server" />
        <asp:HiddenField ID="hdfuserid" runat="server" />
         <asp:HiddenField ID="hfRptName" runat="server" />
 <asp:HiddenField ID="hfOther" runat="server" />
 <asp:HiddenField ID="hfDBATool" runat="server" />
    </div>

    <asp:Button ID="btnNotUse" runat="server" Text="Button" style="display:none"/>
    <cc1:ModalPopupExtender ID="mpe" runat="server" PopupControlID="pnlPopup" TargetControlID="btnNotUse"
        OkControlID="btnYes" BackgroundCssClass="modalBackground"/>
    
        <asp:Panel ID="pnlPopup" runat="server" Style="background-color: #FFFFFF;width: 40%;height:20%;border : 3px solid #0DA9D0; border-radius: 12px;padding: 0;">
        <div Style="background-color: #2FBDF1;height: 30px; color: White;line-height: 30px;text-align: center;font-weight: bold;border-top-left-radius: 6px;border-top-right-radius: 6px;">
            Confirmation
        </div>
        <div Style="font-family: Arial;font-size: 14pt;">
         <asp:Label ID="lblpopup" runat="server" Text="Label"></asp:Label>
        </div>
        <div Style="padding: 6px; text-align:right">
            <asp:Button ID="btnYes" runat="server" Text="OK" Style="background-color: #2FBDF1; border: 1px solid #0DA9D0;" />            
        </div>
    </asp:Panel>

             <div id="divImage" style="display: none">
                         <div id="blur">

                <asp:Panel ID="Panel1" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
              
                        <img alt="" src="Image/process.gif"  width="200px" height="300px" />
                     <asp:Label ID="lblText" runat="server" Font-Bold="true" ForeColor="White" Font-Size="Medium" Text=""></asp:Label>
                    </asp:Panel>
            </div>
                    </div>      
              </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="ddlregistername" />
        </Triggers>
    </asp:UpdatePanel>

    
</asp:Content>
