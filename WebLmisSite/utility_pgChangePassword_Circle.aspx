<%@ Page Language="C#" MasterPageFile="~/circlemaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
    CodeFile="utility_pgChangePassword_Circle.aspx.cs" Inherits="pgChangePassword_Circle" Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."%>

<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">



    <script src="Javascript/md5-paj.js" type="text/javascript"></script>



    <script language="javascript" type="text/javascript"> 
 function EncryptMD5new()
     {
         try
         {
          var Pass = document.getElementById("<%=txtExistingPassword.ClientID%>").value;
          var newpass = document.getElementById("<%=txtNewPassword1.ClientID%>").value;
          var conpass = document.getElementById("<%=txtConfNewPassword.ClientID%>").value;          
          var emailPat =/((?=.*\d)(?=.*[a-zA-Z])(?=.*[@#$&]).{6,20})/;       
          
       var matchArray=newpass.match(emailPat);
       if(matchArray==null)
       {
           alert("Please enter new password in Correct Format..");  
           document.getElementById("<%=op.ClientID%>").value = '0';
           document.getElementById("<%=txtExistingPassword.ClientID%>").value = '';  
            document.getElementById("<%=txtNewPassword1.ClientID%>").value = '';  
            document.getElementById("<%=txtConfNewPassword.ClientID%>").value='';
            
           return false;                       
       }
       else if(newpass =="")
       {
        alert('नवीन पासवर्ड भरा.');
        document.getElementById("<%=txtExistingPassword.ClientID%>").value = '';  
            document.getElementById("<%=txtNewPassword1.ClientID%>").value = '';  
            document.getElementById("<%=txtConfNewPassword.ClientID%>").value='';
        
        return false;
       }       
       else if(newpass!=conpass)
       {
         alert('पुन्हा भरलेला पासवर्ड व नवीन पासवर्ड समान नाहीत.');
         document.getElementById("<%=txtExistingPassword.ClientID%>").value = '';  
            document.getElementById("<%=txtNewPassword1.ClientID%>").value = '';  
            document.getElementById("<%=txtConfNewPassword.ClientID%>").value='';
          
         return false;
       }
       
       else
       {     
       
           
            var MD5Hash2=hex_md5(Pass);      
            var MD5Hash3=hex_md5(newpass);
            var MD5Hash4=hex_md5(conpass);
            document.getElementById("<%=txtExistingPassword.ClientID%>").value = MD5Hash2;  
            document.getElementById("<%=txtNewPassword1.ClientID%>").value = MD5Hash3;  
            document.getElementById("<%=txtConfNewPassword.ClientID%>").value=MD5Hash4;
       }
         }
         catch (ex) {
             alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
         }
    }
    
    
     function EncryptMD5cancel()
     {
         try
         {
     var Pass = document.getElementById("<%=txtExistingPassword.ClientID%>").value;
          var newpass = document.getElementById("<%=txtNewPassword1.ClientID%>").value;
          var conpass = document.getElementById("<%=txtConfNewPassword.ClientID%>").value;  
          
            var MD5Hash2=hex_md5(Pass);      
            var MD5Hash3=hex_md5(newpass);
            var MD5Hash4=hex_md5(conpass);
            document.getElementById("<%=txtExistingPassword.ClientID%>").value = '';  
            document.getElementById("<%=txtNewPassword1.ClientID%>").value = '';  
            document.getElementById("<%=txtConfNewPassword.ClientID%>").value='';
         }
         catch (ex) {
             alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
         }
    }
    


 
    </script>

    <script language="javascript" type="text/javascript"> 
function disableautocompletion(id)
{ 
    var passwordControl = document.getElementById(id);
    passwordControl.setAttribute("autocomplete", "off");
}
    </script>

    &nbsp;<div id="site_main_content">
       <marquee direction="left" scrollamount="5" loop="true" width="100%" onmouseover="this.stop();" onmouseout="this.start();" >
<asp:Label id="lblMarquee" runat="server" Text="पासवर्ड पोलिसी प्रमाणे वापरकर्त्यांनी दर ६० ते ९० दिवसांमध्ये पासवर्ड बदलणे अनिवार्य आहे. तरी कृपया, आपण आपला पासवर्ड त्वरित बदलावा. पासवर्ड बदलण्यासाठी ईफेरफार आज्ञावलीमधील मेनूवरील पासवर्ड बदला पर्याय वापरा. ९० दिवसानंतर पासवर्ड बदलल्या शिवाय आपण ईफेरफार आज्ञावली वापरू शकणार नाही याची नोंद घ्यावी." ForeColor="Red" Font-Bold="True" Font-Names="Sakal Marathi"></asp:Label>
</marquee>
        <br /><br /><br />
        
        <asp:Panel ID="pnl_change_pwd" runat="server" >
        <div class="login_box">
            <div id="page_header">
                पासवर्ड बदला
            </div>
            <div class="clear">
                <br />
            </div>
            <div class="row">
                <div class="log_col_Left">
                    <asp:Label ID="Label4" runat="server" Text="सेवार्थ आय.डी." CssClass="form_lbl" Visible="False"></asp:Label></div>
                <div class="log_col">
                    <asp:TextBox ID="txtSevarthID" runat="server" MaxLength="32" AutoCompleteType="Enabled"
                        onfocus="disableautocompletion(this.id);" EnableViewState="False" CssClass="form_txt" ValidationGroup="login" Visible="False"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtSevarthID"
                        ErrorMessage="User Name Required" SetFocusOnError="True" Width="1px" Display="Dynamic"  ValidationGroup="login" Visible="False">*</asp:RequiredFieldValidator>
                    <%--<asp:RegularExpressionValidator ID="revtxtusername" runat="server" ControlToValidate="txtLoginName"
                    ErrorMessage="Special character is not allowed" SetFocusOnError="True" ValidationExpression="[\w\s]{1,10}$"
                    Display="Dynamic">*</asp:RegularExpressionValidator>--%>
                </div>
            </div>
            <div class="clear">
                <br />
            </div>
            <div class="row">
                <div class="log_col_Left">
                    <asp:Label ID="Label6" runat="server" Text="सध्याचा पासवर्ड" CssClass="form_lbl"></asp:Label></div>
                <div class="log_col">
                    <asp:TextBox ID="txtExistingPassword" runat="server" MaxLength="32" Font-Names="Arial" TextMode="Password"
                        onfocus="disableautocompletion(this.id);" AutoCompleteType="Enabled" EnableViewState="False"
                        CssClass="form_txt" ValidationGroup="login"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtExistingPassword"
                        ErrorMessage="Password Required" SetFocusOnError="True" Display="Dynamic" ValidationGroup="login">*</asp:RequiredFieldValidator><br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtExistingPassword"
                        Display="Dynamic" ErrorMessage="कृपया, सदर जागेमध्ये माहिती भरा." ValidationGroup="login"
                        Width="253px"></asp:RequiredFieldValidator></div>
            </div>
            <div class="clear">
                <br />
            </div>
            <div class="row">
                <div class="log_col_Left">
                    <asp:Label ID="Label11" runat="server" Text="नाविन पासवर्ड" CssClass="form_lbl"></asp:Label></div>
                <div class="log_col">
                    <asp:TextBox ID="txtNewPassword1" runat="server" MaxLength="32" Font-Names="Arial" TextMode="Password"
                        onfocus="disableautocompletion(this.id);" AutoCompleteType="Enabled" EnableViewState="False"
                        CssClass="form_txt" ValidationGroup="login"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtNewPassword1"
                        ErrorMessage="New Password Required" SetFocusOnError="True" Display="Dynamic" ValidationGroup="login">*</asp:RequiredFieldValidator><br />
                    <asp:RegularExpressionValidator ID="rfvPass" runat="server" ControlToValidate="txtNewPassword1"
                        CssClass="form_lbl_red_s" Display="Dynamic" ErrorMessage="पासवर्ड तपासा." Font-Bold="True"
                        SetFocusOnError="true" ValidationExpression="((?=.*\d)(?=.*[A-Z])(?=.*\W).{6,12})" Width="122px"></asp:RegularExpressionValidator><asp:RequiredFieldValidator
                            ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtNewPassword1"
                            Display="Dynamic" ErrorMessage="कृपया, सदर जागेमध्ये माहिती भरा." ValidationGroup="login"
                            Width="253px"></asp:RequiredFieldValidator><br />
                </div>
            </div>
            <div class="clear">
                <br />
            </div>
            <div class="row">
                <div class="log_col_Left">
                    <asp:Label ID="Label12" runat="server" Text="नाविन पासवर्ड पडताळणी" CssClass="form_lbl"></asp:Label></div>
                <div class="log_col">
                    <asp:TextBox ID="txtConfNewPassword" runat="server" MaxLength="32" Font-Names="Arial" TextMode="Password"
                        onfocus="disableautocompletion(this.id);" AutoCompleteType="Enabled" EnableViewState="False"
                        CssClass="form_txt" ValidationGroup="login"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtConfNewPassword"
                        ErrorMessage="Confirm New Password Required" SetFocusOnError="True" Display="Dynamic" ValidationGroup="login">*</asp:RequiredFieldValidator><br />
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtConfNewPassword"
                        CssClass="form_lbl_red_s" Display="Dynamic" ErrorMessage="पासवर्ड तपासा." Font-Bold="True"
                        SetFocusOnError="true" ValidationExpression="((?=.*\d)(?=.*[A-Z])(?=.*\W).{6,12})" Width="122px"></asp:RegularExpressionValidator><asp:RequiredFieldValidator
                            ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtConfNewPassword"
                            Display="Dynamic" ErrorMessage="कृपया, सदर जागेमध्ये माहिती भरा." ValidationGroup="login"
                            Width="253px"></asp:RequiredFieldValidator><br />
                </div>
            </div>
            <div class="clear">
                <br />
            </div>

             <div class="log_col_Left">
                    <asp:Label ID="Label1" runat="server" Text="सिक्युरिटी पासवर्ड" CssClass="form_lbl"></asp:Label></div>
              <div class="log_col">
                    <asp:TextBox ID="txtSecurityPass" runat="server" MaxLength="50" Font-Names="Arial" TextMode="Password"
                        onfocus="disableautocompletion(this.id);" AutoCompleteType="Disabled" EnableViewState="False"
                        CssClass="form_txt" ValidationGroup="login"></asp:TextBox>

                  <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtSecurityPass"
                        ErrorMessage="Security Password is Required" SetFocusOnError="True" Display="Dynamic" ValidationGroup="login">*</asp:RequiredFieldValidator><br />
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtSecurityPass"
                        CssClass="form_lbl_red_s" Display="Dynamic" ErrorMessage="सिक्युरिटी पासवर्ड तपासा." Font-Bold="True"
                        SetFocusOnError="true" ValidationExpression="((?=.*\d)(?=.*[A-Z])(?=.*\W).{6,50})" Width="502px"></asp:RegularExpressionValidator><br />

              </div>
              <div class="clear">
                <br />
            </div>
            
            <div class="clear">
                <br />
            </div>
            <center>
                <asp:Button ID="Button3" runat="server" OnClick="btnsave_Click" OnClientClick="EncryptMD5new()"
                    Text="साठवा" CssClass="form_lbl" Width="141px" ValidationGroup="login" />
                <asp:Button ID="btnCancel" runat="server" OnClick="btnCancel_Click" OnClientClick="EncryptMD5cancel()"
                    Text="रद्द करा." CssClass="form_lbl" Width="64px" /></center>
            <center>
                <br />
                <asp:Label ID="lbl_msg" runat="server" ForeColor="Red" CssClass="form_lbl"></asp:Label>&nbsp;
                <asp:Label ID="Label9" runat="server" CssClass="form_lbl_red_s" ForeColor="Red"></asp:Label>&nbsp;
                <asp:Label ID="Label10" runat="server" CssClass="form_lbl_red_s"></asp:Label>
            </center>
            <center>
                &nbsp;</center>
          
        </div>
        
        </asp:Panel>
    </div>
    
    
    <asp:HiddenField ID="op" runat="server" />
    
</asp:Content>
