<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="utility_vanapatte_varas_nondani.aspx.cs" Inherits="utility_vapatte_varas_nondani" MaintainScrollPositionOnPostback="true" %>

 

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <%-- <meta charset="ISO-8859-1">--%>
    <meta charset="UTF-8">
   <style type="text/css">  
    .modalBackground  
    {  
        background-color: Black;  
        filter: alpha(opacity=90);  
        opacity: 0.8;  
    }  
      
    .modalPopup  
    {  
        background-color: #FFFFFF;  
        border-width: 3px;  
        border-style: solid;  
        border-color: black;  
        padding-top: 10px;  
        padding-left: 10px;  
        width: 300px;  
        height: 140px;  
    }  
       .grid {}
       .checkbox {
           margin-left: 0px;
       }
   </style>  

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


        function CheckSign() {
            try {
                var certificte = new ActiveXObject("pdfSigner.Class1");
                var c = certificte.certificate_token();
                var pk = '<%= Session["pk"].ToString() %>';
                        if (c.split('#')[0] == pk) {
                            // alert("You can continue.....");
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



                function confirm_save() {

                    if (!confirm('  काम संपल्याची घोषणा करायची आहे का ? असल्यास OK क्लिक करा. घोषणा करायची नसल्यास Cancel क्लिक करा.')) {
                        var confirm_value = document.createElement("INPUT");
                        confirm_value.type = "hidden";
                        confirm_value.name = "confirm_value";
                        confirm_value.value = "notOk";
                        document.forms[0].appendChild(confirm_value);
                        alert('...!');
                        return false;
                    }
                    else {
                        var confirm_value = document.createElement("INPUT");
                        confirm_value.type = "hidden";
                        confirm_value.name = "confirm_value";
                        confirm_value.value = "Ok";
                        document.forms[0].appendChild(confirm_value);
                    }
                    return CheckSign();
                }

                function confirm_seen() {

                    if (!confirm('..')) {
                        var confirm_value = document.createElement("INPUT");
                        confirm_value.type = "hidden";
                        confirm_value.name = "confirm_value";
                        confirm_value.value = "notOk";
                        document.forms[0].appendChild(confirm_value);
                        alert('...!');
                        return false;
                    }
                    else {
                        var confirm_value = document.createElement("INPUT");
                        confirm_value.type = "hidden";
                        confirm_value.name = "confirm_value";
                        confirm_value.value = "Ok";
                        document.forms[0].appendChild(confirm_value);
                    }
                    return CheckSign();
                }



                // -->
        //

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
<center>        <asp:Label ID="lblmsg" runat="server" CssClass="form_lbl" Font-Bold="True" Font-Size="Large" Visible="true"></asp:Label> </centre> 
        </div>
    <br />
    <div class="row">
<center>        <asp:Label ID="lblinfo" runat="server" CssClass="form_lbl" Text="फक्त इतर अधिकारातील वन पट्टे धारकांची नोंदणी करावी.  वारसांची नोंदणी याठिकाणी करू नये" ForeColor="Red" Font-Bold="True" Font-Size="Small" Visible="true"></asp:Label> </centre> 
        </div>

    <br />
  <%-- <div class="row" >        
          <div class="column_25perwomargin"  style="align-content:center">
             <asp:Button ID="btnviewapprovedapplication" runat="server"   Text="मंजूर झालेले अर्ज पहा" TabIndex="19" CssClass="form_lbl"  Visible="true" OnClick="btnviewapprovedapplication_click" />
        </div>
    </div>--%>
     <br />
    <div class="row">
        
        <div class="column_10">
            <asp:Label ID="Label5" runat="server" CssClass="form_lbl" Text="सर्व्हे क्रमांक"></asp:Label>
        </div>
        <div class="column_10">
            <%--<asp:DropDownList ID="ddlsurveyno" runat="server" CssClass="form_drp" OnSelectedIndexChanged="ddlmut_no_SelectedIndexChanged" AutoPostBack="True">
            </asp:DropDownList>--%>
            <asp:TextBox ID="txtsurvey" runat="server" TabIndex="18" CssClass="form_txt" MaxLength="20" CausesValidation="True" Width="90px"
                ToolTip="कृपया सर्व्हे क्रमांक टाका" Visible="true" OnTextChanged="txtsurvey_textChanged" AutoPostBack="true"></asp:TextBox>

        </div>
            <div class="column_10">
            <asp:Label ID="Label1" runat="server" CssClass="form_lbl" Text="सर्व्हे क्रमांक"></asp:Label>
        </div>
          <div class="column_10">
              <asp:DropDownList ID="ddlsubsurvey" runat="server" Width="90px" CssClass="form_drptxt" EnableTheming="False" OnSelectedIndexChanged="ddlsubsurvey_SelectedIndexChanged" 
                  AutoPostBack="True" Enabled="False" TabIndex="2"></asp:DropDownList>
                    </div>
          <div class="column_10">
            <asp:Label ID="Label2" runat="server" CssClass="form_lbl" Text="फेरफार क्रमांक"></asp:Label>
        </div>
          <div class="column_10">
              <asp:DropDownList ID="ddlmut_no" runat="server" Width="90px" CssClass="form_drptxt" EnableTheming="False" OnSelectedIndexChanged="ddlmut_no_selectedIndexChanged"
                  AutoPostBack="True" Enabled="False" TabIndex="2"></asp:DropDownList>
       </div>
             
      
     
    </div> <br />
    <div class="clear_br"></div>
     <div class="row"> 
            <div class="column_10" >
             <asp:LinkButton ID="btnviewapprovedapplication" runat="server"  Font-Underline="true" Text="मंजूर झालेले अर्ज पहा" TabIndex="19" CssClass="form_lbl"  Visible="true" OnClick="btnviewapprovedapplication_click" />
        </div>
       
     </div>








    <div class="row">
          
        <div class="column_10">
            <asp:Label ID="lbl_selected_survey" runat="server" CssClass="form_lbl" Text=" "></asp:Label>

        </div>
       

    </div>
    <div class="row">
        <br />

          <div class="row">
<center>          <asp:Label ID="lblmessage" runat="server" CssClass="form_lbl" Text=" " ForeColor="Red" Font-Bold="true"></asp:Label> </centre> 
        </div>


       <%-- <div class="column_s_wid10">
           &nbsp;   <asp:Label ID="lblotherrights" runat="server" CssClass="form_lbl" Text="इतर हक्क"></asp:Label>
        </div>
       <div class="column_s_wid10">
            <asp:DropDownList ID="ddlothrrights" runat="server" CssClass="form_drp" OnSelectedIndexChanged="ddlmut_no_SelectedIndexChanged" AutoPostBack="True">
            </asp:DropDownList>

        </div>--%>
    </div>
    <div class="row">

        <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
                CssClass="grid" OnSelectedIndexChanging="gdvSurveySearch_SelectedIndexChanging"  allowpaging="true" 
                BorderStyle="None" BorderWidth="1px" CellSpacing="3" OnPageIndexChanging="gdvSurveySearch_PageIndexChanging" Height="16px" OnSelectedIndexChanged="OnSelectedIndexChanged">
                <FooterStyle />
                <RowStyle />
                <PagerStyle VerticalAlign="Top" />
                <SelectedRowStyle />
                <HeaderStyle VerticalAlign="Top" />
                <Columns>

                    <asp:TemplateField HeaderText="सिलेक्ट करा" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chksurvey_no" runat="server" AutoPostBack="true" onclick="CheckOne(this)" OnCheckedChanged="chksurvey_no_CheckedChanged" />
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>  


                    <%--<asp:TemplateField HeaderText="सिलेक्ट करा">
                        <ItemTemplate>
                            <%--<asp:LinkButton ID="lnkselect" runat="server" CommandName="Select" Enabled="true"
                                CssClass="form_lbl" Text="सासिलेक्ट करा"></asp:LinkButton>
                          
                             <asp:ButtonField Text="Click" CommandName="Select" ItemStyle-Width="30" Visible="true" />
                            <asp:RadioButton ID="radio_selected_srvey" runat="server" OnCheckedChanged="on_radiochekedChange" onclick="javascript:CheckOtherIsCheckedByGVID(this);" />  
              
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderText="सर्व्हे क्रमांक"  HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                        <ItemTemplate>
                            <asp:Label ID="lblpin" runat="server" Enabled="true" Text='<%# Eval("pin") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField  HeaderText=" सब सर्व्हे १" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                        <ItemTemplate>
                            <asp:Label ID="lblpin1" runat="server" Enabled="true" Text='<%# Eval("pin1") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" सब सर्व्हे 2" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                        <ItemTemplate>
                            <asp:Label ID="lblpin2" runat="server" Enabled="true" Text='<%# Eval("pin2") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" सब सर्व्हे ३" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                        <ItemTemplate>
                            <asp:Label ID="lblpin3" runat="server" Enabled="true" Text='<%# Eval("pin3") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" सब सर्व्हे ४" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                        <ItemTemplate>
                            <asp:Label ID="lblpin4" runat="server" Enabled="true" Text='<%# Eval("pin4") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" सब सर्व्हे ५" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                        <ItemTemplate>
                            <asp:Label ID="lblpin5" runat="server" Enabled="true" Text='<%# Eval("pin5") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" सब सर्व्हे ६" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                        <ItemTemplate>
                            <asp:Label ID="lblpin6" runat="server" Enabled="true" Text='<%# Eval("pin6") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" सब सर्व्हे ७" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                        <ItemTemplate>
                            <asp:Label ID="lblpin7" runat="server" Enabled="true" Text='<%# Eval("pin7") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" सब सर्व्हे ८" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                        <ItemTemplate>
                            <asp:Label ID="lblpin8" runat="server" Enabled="true" Text='<%# Eval("pin8") %>'
                                CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                </Columns>
                <FooterStyle CssClass="gridfooter" />
                <PagerStyle CssClass="gridpager" />
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>

    </div>

     <div class="row">
        <asp:GridView ID="grid_approved" runat="server" Visible="false"  AutoGenerateColumns="False"  CssClass="grid" ShowFooter="True"  AllowPaging="True" Height="30%"
                             
               >
               
                <Columns>
                   
                      <asp:TemplateField HeaderText="गाव" Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtccode" runat="server" Text='<%# Bind("ccode") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                            
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblccode" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="lblNewccode" runat="server" Text='<%# Bind("ccode") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                      <%-- <asp:TemplateField HeaderText="निवडा" HeaderStyle-Width="2%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkappln_no" runat="server" AutoPostBack="true" onclick="CheckOne(this)" OnCheckedChanged="aaplnno_CheckedChanged" />
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>   --%>


                       <asp:TemplateField HeaderText="गाव "  HeaderStyle-Width="2%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtVillagename" runat="server" Text='<%# Bind("village_name") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                            
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblvillagename" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewvillage_name" runat="server" Text='<%# Bind("village_name") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                     <asp:TemplateField HeaderText="अर्ज  क्र." HeaderStyle-Width="5.2%">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtapplidappln" runat="server" Text='<%# Bind("application_id") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                            
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblapplidappln" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewapplidappln" runat="server" Text='<%# Bind("application_id") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>


                      <asp:TemplateField HeaderText="अर्ज दिनांक" HeaderStyle-Width="4.6%">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtapplndteappln" runat="server" Text='<%# Bind("application_date") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblapplndteappln" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                             
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="lblNewapplndteappln" runat="server" Text='<%# Bind("application_date") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>



                     <asp:TemplateField HeaderText="इतर अधिकारातील नाव" HeaderStyle-Width="6%">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtapplndteappln" runat="server" Text='<%# Bind("tenantname") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblapplndteappln" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                             
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="lblNewapplndteappln" runat="server" Text='<%# Bind("tenantname") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>





                   <%-- new added--%>

                        <asp:TemplateField HeaderText=" संबंधित अधिकारी" Visible="false" HeaderStyle-Width="6.6%">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtsevarthid" runat="server" Text='<%# Bind("sevarthid") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                           
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblsevarthid" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewsevarthid" runat="server" Text='<%# Bind("sevarthid") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>



                     <asp:TemplateField HeaderText="SDO प्रमाणीकरण" Visible="true" HeaderStyle-Width="3.6%">
                        <EditItemTemplate>
                          <%--  <asp:DropDownList ID="Edit_drp_mut_type" runat="server" CssClass="form_drp"  />--%>
                             <asp:Label ID="Edit_lblsdoflag" runat="server" Text='<%# Bind("SDO_flag") %>'></asp:Label>
                          <%--  <asp:RequiredFieldValidator ID="rfvtxtMiddleNameS" runat="server" ControlToValidate="txtMiddleNameS"
                                ErrorMessage="वडील/पतीचे नाव टाका"></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        

                            <FooterTemplate>
                             
                                <asp:DropDownList ID="Footer_drp_mut_type" runat="server" CssClass="form_drp"   AutoPostBack="true" Visible="false"/>
                           <%-- <asp:RequiredFieldValidator ID="rfvtxtNewSurNameS" runat="server" ControlToValidate="txtNewSurNameS"
                                Enabled="false" ErrorMessage="आडनाव टाका"></asp:RequiredFieldValidator>--%>
                        </FooterTemplate>
                        <ItemTemplate>
                            <%--<asp:Label ID="lblotherrights" runat="server" Text='<%# Bind("other_rights_name") %>'></asp:Label>--%>
                               <asp:Label ID="Item_lblsdoflag" runat="server" Text='<%# Bind("SDO_flag") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                    </asp:TemplateField>
                   

                  <%--  end--%>

                    
                     <asp:TemplateField HeaderText="SDO प्रमाणीकरण दिनांक." Visible="true" HeaderStyle-Width="8.6%">
                        <EditItemTemplate>
                            
                            <asp:Label ID="lblsdoflagdt" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                          
                              <asp:TextBox ID="edittxtsdoflagdt" runat="server" Text='<%# Bind("sdoflagdate") %>' CssClass="form_txt"  MaxLength="50" Visible="false"></asp:TextBox>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewsdoflagdt" runat="server" Text='<%# Bind("sdoflagdate") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                 

                     <asp:TemplateField HeaderText="SDO प्रमाणीकरण शेरा." Visible="true" HeaderStyle-Width="8.6%">
                        <EditItemTemplate>
                            
                            <asp:Label ID="lblsdoflagdt" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                          
                              <asp:TextBox ID="edittxtsdonote" runat="server" Text='<%# Bind("remark") %>' CssClass="form_txt"  MaxLength="50" Visible="false"></asp:TextBox>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewsdoflagnote" runat="server" Text='<%# Bind("remark") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>



                     <asp:TemplateField HeaderText=" प्रमाणीकरण अधिकारी" Visible="false" HeaderStyle-Width="6.6%">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtapprovedby" runat="server" Text='<%# Bind("approved_by") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                           
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblsevarthid2" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewapprovedby" runat="server" Text='<%# Bind("approved_by") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    
                     
                     
                   
                    

                   <%--  <asp:TemplateField ShowHeader="False" Visible="false">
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
                    </asp:TemplateField>--%>




                </Columns>
                               
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>
    </div>
  <br />
       <div class="row">
              &nbsp;  

           <asp:GridView ID="grvVars" runat="server"  AutoGenerateColumns="False"
                  CssClass="grid" ShowFooter="True" OnRowDataBound="grvVars_RowDataBound" AllowPaging="True" Height="30%" OnPageIndexChanging="grvVars_PageIndexChanging" OnSelectedIndexChanged="grvVars_SelectedIndexChanged">
               
                <Columns>
                   
                    <asp:TemplateField HeaderText="सिलेक्ट करा" HeaderStyle-Width="10%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkwaras_no" runat="server" AutoPostBack="true" onclick="CheckOne(this)" OnCheckedChanged="chkwaras_no_CheckedChanged" />
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>  
                    <asp:TemplateField HeaderText="फेरफार क्र.">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtmutNo" runat="server" Text='<%# Bind("mut_no") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxtNewFirstNameS" runat="server" ControlToValidate="txtmutNo"
                                ErrorMessage=".."></asp:RequiredFieldValidator>
                        </EditItemTemplate>
                        
                      
                        <ItemTemplate>
                            <asp:Label ID="lblmutNo1" runat="server" Text='<%# Bind("mut_no") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="इतर अधिकाराचा प्रकार">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtotherrights" runat="server" Text='<%# Bind("other_rights_name") %>' CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                          <%--  <asp:RequiredFieldValidator ID="rfvtxtMiddleNameS" runat="server" ControlToValidate="txtMiddleNameS"
                                ErrorMessage="वडील/पतीचे नाव टाका"></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        
                        <ItemTemplate>
                            <asp:Label ID="lblotherrights" runat="server" Text='<%# Bind("other_rights_name") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" इतर अधिकाराचा उपप्रकार " Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtotherrights_sub" runat="server" Text='<%# Bind("other_rights_sub_name") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="rfvtxtSurNameS" runat="server" ControlToValidate="txtSurNameS"
                                ErrorMessage="आडनाव टाका"></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtotherrightsh_sub_foo" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                           <%-- <asp:RequiredFieldValidator ID="rfvtxtNewSurNameS" runat="server" ControlToValidate="txtNewSurNameS"
                                Enabled="false" ErrorMessage="आडनाव टाका"></asp:RequiredFieldValidator>--%>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblotherrights_sub" runat="server" Text='<%# Bind("other_rights_sub_name") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="इतर अधिकारातील नोंदीचा तपशील ">
                        <EditItemTemplate>
                            <asp:TextBox ID="txttenant_name" runat="server" Text='<%# Bind("tenant_name") %>' CssClass="form_txt" MaxLength="75" ></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="rfvtxtAddressS" runat="server" ControlToValidate="txtAddressS"
                                ErrorMessage="टोपन नाव टाका" ></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtNewtenant_name" runat="server" Visible="false" CssClass="form_txt" MaxLength="75"></asp:TextBox>
                           <%-- <asp:RequiredFieldValidator ID="rfvtxtNewAddressS" runat="server" ControlToValidate="txtNewAddressS"
                                Enabled="false" ErrorMessage="टोपन नाव टाका" ></asp:RequiredFieldValidator>--%>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Labeltenant_name" runat="server" Text='<%# Bind("tenant_name") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                    </asp:TemplateField>
                     
                  <%--  <asp:TemplateField ShowHeader="False">
                        <EditItemTemplate>
                            <asp:LinkButton ID="LinkButton5" runat="server" CausesValidation="False" CommandName="Update"
                                Text="सुधारणा" Width="40px"></asp:LinkButton>
                            <asp:LinkButton ID="LinkButton6" runat="server" CausesValidation="False" CommandName="Cancel"
                                Text="रद्द करा"  Width="72px"></asp:LinkButton>
                        </EditItemTemplate>
                       
                 
                    </asp:TemplateField>--%>
                    
                </Columns>
                               
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>
            </div>

    <br />
    
    <div class="row">
        <center>
                <div class="column_10"> &nbsp;</div>
         <div class="column_10">
                          <%--  <asp:LinkButton ID="btnsavegroup" runat="server" Text=" वनपट्टे धारकांचा ग्रुप तयार करा " Width="400pt" Enabled="false" OnClick="btnsavegroup_click" Visible="false" />--%>
             <asp:Label ID="lblmsg1" runat="server" Text="" Width="650pt" Enabled="true" Visible="false"></asp:Label>
                            <%--<asp:CheckBox ID="CheckBox1" runat="server" Width="655pt" CssClass="checkbox" Visible="false" OnCheckedChanged="chkconfirm_checkedchanged" AutoPostBack="true" Text="सर्व वनपट्टेधारकांची किंवा वन पट्टे धारकांच्या वारसांची माहिती भरून झाल्याची घोषणा करा/खात्री करा." Font-Bold="True" />--%>
                        </div>

        </center>
    
    </div>
     
    <br />
      <div class="row">
                       <asp:GridView ID="GridWarasfinal" runat="server"  AutoGenerateColumns="False"
                OnRowCancelingEdit="grvVars_RowCancelingEdit" OnRowCommand="GridWarasfinal_RowCommand"  OnRowEditing="GridWarasfinal_RowEditing" OnRowUpdating="GridWarasfinal_RowUpdating" 
                OnRowDeleting="grvVars_RowDeleting"  CssClass="grid" ShowFooter="True"  OnRowDataBound="GridWarasfinal_RowDataBound" AllowPaging="True" Height="30%" meta:resourcekey="grdKhataResource1">
              <%-- OnRowEditing="GridWarasfinal_RowEditing" OnRowUpdating="GridWarasfinal_RowUpdating" --%>
                <Columns>
                   
                   

                     <asp:TemplateField HeaderText="सर्व्हे/गट क्र.">
                        <EditItemTemplate>
                            <asp:Label ID="txtsurveyNo" runat="server" Text='<%# Bind("Conc_survey_no") %>' CssClass="form_txt"  MaxLength="50"></asp:Label>
                            
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblsurveyNo" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewsurveyNo" runat="server" Text='<%# Bind("Conc_survey_no") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>


                      <asp:TemplateField HeaderText="फेरफार क्र.">
                        <EditItemTemplate>
                            <asp:Label ID="txtmutation_no" runat="server" Text='<%# Bind("mutation_no") %>' CssClass="form_txt"  MaxLength="50"></asp:Label>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblmutation_no" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                             
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewmutation_no" runat="server" Text='<%# Bind("mutation_no") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                   <%-- new added--%>

                     <asp:TemplateField HeaderText="इतर अधिकाराचा प्रकार" Visible="true">
                        <EditItemTemplate>
                          <%--  <asp:DropDownList ID="Edit_drp_mut_type" runat="server" CssClass="form_drp"  />--%>
                             <asp:Label ID="Edit_lbp_mut_type" runat="server" Text='<%# Bind("Mut_type_name") %>'></asp:Label>
                          <%--  <asp:RequiredFieldValidator ID="rfvtxtMiddleNameS" runat="server" ControlToValidate="txtMiddleNameS"
                                ErrorMessage="वडील/पतीचे नाव टाका"></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        

                            <FooterTemplate>
                             <asp:Label ID="footer_lbp_mut_type" runat="server" Text='<%# Bind("Mut_type_name") %>'></asp:Label>
                                <%--<asp:DropDownList ID="Footer_drp_mut_type" runat="server" CssClass="form_drp" OnSelectedIndexChanged="edit_drp_selected_index_changed" AutoPostBack="true" Visible="false"/>--%>
                           <%-- <asp:RequiredFieldValidator ID="rfvtxtNewSurNameS" runat="server" ControlToValidate="txtNewSurNameS"
                                Enabled="false" ErrorMessage="आडनाव टाका"></asp:RequiredFieldValidator>--%>
                        </FooterTemplate>
                        <ItemTemplate>
                            <%--<asp:Label ID="lblotherrights" runat="server" Text='<%# Bind("other_rights_name") %>'></asp:Label>--%>
                               <asp:Label ID="Edit_lbp_mut_type" runat="server" Text='<%# Bind("Mut_type_name") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                    </asp:TemplateField>
                   

                  <%--  end--%>


                 

                    
                     <asp:TemplateField HeaderText="जुना  फेरफार क्र." Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtoldmutation_no" runat="server" Text='<%# Bind("oldmutation_no") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lbloldmutation_no" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewoldmutation_no" runat="server" Text='<%# Bind("oldmutation_no") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                     <asp:TemplateField HeaderText="इतर खाता क्र." Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtoright_khata_no" runat="server" Text='<%# Bind("khata_no") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                           
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lbloright_khata_no" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNeworight_khata_no" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>


                    
                     <asp:TemplateField HeaderText="सर्व्हे/गट क्र." Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtNewpin" runat="server" Text='<%# Bind("pin") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblpin" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="lblpin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                        <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtpin1" runat="server" Text='<%# Bind("pin1") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                            
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblpin1" runat="server" Visible="false" CssClass="form_lbl" MaxLength="50" ></asp:Label>
                            </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                       <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtpin2" runat="server" Text='<%# Bind("pin2") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                         
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblpin2" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                           
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                    
                       <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtpin3" runat="server" Text='<%# Bind("pin3") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblpin3" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                           
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                    
                       <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="Textpin4" runat="server" Text='<%# Bind("pin4") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="Labelpin4" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                           
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="Textnewpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>


                         <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBoxpin5" runat="server" Text='<%# Bind("pin5") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="Labelpin5" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                           
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="TextBoxnewpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>


   <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBoxpin6" runat="server" Text='<%# Bind("pin6") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="Labelpin6" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                           
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="TextBoxnewpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                              
   <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBoxpin7" runat="server" Text='<%# Bind("pin7") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="Labelpin7" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                           
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="TextBoxnewpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                     <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                        <EditItemTemplate>
                            <asp:Label ID="TextBoxpin8" runat="server" Text='<%# Bind("pin8") %>' CssClass="form_txt"  MaxLength="50"></asp:Label>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="Labelpin8" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                           
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="TextBoxnewpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>




                       <asp:TemplateField HeaderText="इतर हक्कात वनपट्टे धारकाबाबत असलेली नोंद">
                        <EditItemTemplate>
                            <asp:Label ID="TextBoxtenantname" runat="server" Text='<%# Bind("tenantname") %>' CssClass="form_txt"  MaxLength="50"></asp:Label>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="Labeltenantname" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                             <asp:Label ID="TextBoxnewtenantname" runat="server" Text='<%# Bind("tenantname") %>'></asp:Label>
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="TextBoxnewtenantname" runat="server" Text='<%# Bind("tenantname") %>'></asp:Label>
                             <asp:TextBox ID="TextBoxtenantname12" runat="server" Text='<%# Bind("tenantname") %>' Visible="false" CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>

                     
                  
                    <asp:TemplateField HeaderText="पहिले नाव">
                        <EditItemTemplate>

                             
                            <asp:TextBox ID="txtfname" runat="server" Text='<%# Bind("waras_fname") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                             <%-- <asp:Label ID="lbfname" runat="server" Text='<%# Bind("waras_fname") %>' CssClass="form_txt" Visible="false" MaxLength="50"></asp:Label>--%>
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="waras_footertxtNewFirstNameS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                             <asp:Label ID="lbfname" runat="server" Text='<%# Bind("waras_fname") %>' CssClass="form_txt" Visible="false" MaxLength="50"></asp:Label>
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="lblfname" runat="server" Text='<%# Bind("waras_fname") %>'></asp:Label>
                             <asp:TextBox ID="waras_footertxtNewFirstNameS12" runat="server" Text='<%# Bind("waras_fname") %>' Visible="false" CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="मधले नाव">
                        <EditItemTemplate>
                            <%-- <asp:Label ID="lbmname" runat="server" Text='<%# Bind("waras_fname") %>' CssClass="form_txt" Visible="false"  MaxLength="50"></asp:Label>--%>
                            <asp:TextBox ID="waras_footertxtmname" runat="server" Text='<%# Bind("waras_mname") %>' CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                          
                        </EditItemTemplate>
                        <FooterTemplate>
                            
                            <asp:TextBox ID="waras_footertxtMiddleNameS" Text='<%# Bind("waras_mname") %>' runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>
                           
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblmname" runat="server" Text='<%# Bind("waras_mname") %>'></asp:Label>
                             <asp:TextBox ID="waras_footertxtMiddleNameS" Text='<%# Bind("waras_mname") %>' runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="आडनाव">
                        <EditItemTemplate>
                            <%-- <asp:Label ID="lblname" runat="server" Text='<%# Bind("waras_fname") %>' CssClass="form_txt" Visible="false" MaxLength="50"></asp:Label>--%>
                              <asp:TextBox ID="txtlnameedit" runat="server" Text='<%# Bind("waras_lname") %>'   CssClass="form_txt" MaxLength="50"></asp:TextBox>
                         
                        </EditItemTemplate>
                          <FooterTemplate>
                            
                            <asp:TextBox ID="waras_footertxtNewSurNameS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                         
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:TextBox ID="txtlname" runat="server" Text='<%# Bind("waras_lname") %>' Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>
                            <asp:Label ID="lbllastameb" runat="server" Text='<%# Bind("waras_lname") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                    </asp:TemplateField>
                    
                       <asp:TemplateField HeaderText="टोपण नाव">
                        <EditItemTemplate>
                            <%-- <asp:Label ID="lbtname" runat="server" Text='<%# Bind("waras_fname") %>' CssClass="form_txt" Visible="false" MaxLength="50"></asp:Label>--%>
                            <asp:TextBox ID="txttopnaname" runat="server" Text='<%# Bind("waras_topanname") %>' CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                         
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="waras_footertxtNewTopanname" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                           <%-- <asp:RequiredFieldValidator ID="rfvtxtNewSurNameS" runat="server" ControlToValidate="txtNewSurNameS"
                                Enabled="false" ErrorMessage="आडनाव टाका"></asp:RequiredFieldValidator>--%>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lbltopanname" runat="server" Text='<%# Bind("waras_topanname") %>'></asp:Label>
                             <asp:TextBox ID="waras_footertxtNewTopanname12" runat="server" Visible="false" Text='<%# Bind("waras_topanname") %>'  CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                    </asp:TemplateField>
 
                     
                    

                     <asp:TemplateField ShowHeader="False" >
                       
                          <%--<%-- <asp:LinkButton ID="LinkButton5" runat="server"   CommandName="Update"
                                Text="सुधारणा" Width="72px" OnClick="LinkButton5_Click"   CommandArgument="<%# Container.DataItemIndex %>"></asp:LinkButton>
                             
                            <asp:LinkButton ID="LinkButton6" runat="server"  CommandName="Cancel"
                                Text="रद्द करा"  Width="72px" CommandArgument="<%# Container.DataItemIndex %>"></asp:LinkButton>
                             --%>

                            <EditItemTemplate>
                        <asp:LinkButton ID="linkSave" runat="server" CommandName="update" meta:resourcekey="linkSaveResource1">साठवा</asp:LinkButton>
                        <asp:LinkButton ID="linkCancel" runat="server" CommandName="Cancel" meta:resourcekey="linkCancelResource1">रद्द करा</asp:LinkButton>
                    </EditItemTemplate>
                            
                      
                        <FooterTemplate>
                            <asp:LinkButton ID="LinkButton7" runat="server" CausesValidation="False" CommandName="New"
                                Text="नवीन" Width="70px"></asp:LinkButton>

                            <asp:LinkButton ID="LinkButton67" runat="server" CausesValidation="False"  meta:resourcekey="TemplateFieldResource1" CommandName="cancel"
                                Text="रद्द करा"  Width="72px" CommandArgument="<%# Container.DataItemIndex %>"></asp:LinkButton>
                             

                        </FooterTemplate>
                       
                          <ItemTemplate >
                            <asp:LinkButton ID="LinkButton8" runat="server" CommandName="Edit"  
                                Text="संपादन"   Width="70px" CommandArgument="<%# Container.DataItemIndex %>" ></asp:LinkButton>
                            <%-- --%>
                             <%--   <asp:LinkButton ID="LinkButton5" runat="server"   CommandName="Update"
                                Text="सुधारणा" OnClick="LinkButton5_Click" Width="40px" CommandArgument="<%# Container.DataItemIndex %>"></asp:LinkButton>

                            <asp:LinkButton ID="LinkButton6" runat="server"  CommandName="Cancel"
                                Text="रद्द करा"  Width="72px" CommandArgument="<%# Container.DataItemIndex %>"></asp:LinkButton>--%>
                            
                             
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:CommandField ShowSelectButton="True" Visible="False" EditText="संपादन करा" meta:resourcekey="CommandFieldResource1" />


                </Columns>
                               
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>
            </div>

     

        
  <%--  <div class="row">
        <center>
            <div class="column_adj"></div>
            <div class="column_10">
               <asp:LinkButton ID="LinkButton1" runat="server" Text=" वरील समाविष्ठ केलेल्या वनपट्टे धारकांचा ग्रुप तयार करा "    Enabled="true" OnClick="btnsavegroup_click" Visible="false" />

            </div>
        </center>

    </div>--%>
    <div class="row">
        <center>
            <div class="column_adj"></div>
            <div class="column_10">
                <asp:Label ID="lblmidmsg" runat="server" Text="" Width="650pt" Enabled="true" Visible="false"></asp:Label>
            </div>
        </center>

    </div>
      
    <div class="clear_br"></div>
 
    <div class="row">
        <center>
            <div class="column_adj"></div>
            <div class="column_10">
              <asp:Button ID="btnsavegroup" runat="server" Text=" वरील समाविष्ठ केलेल्या वनपट्टे धारकांचा ग्रुप तयार करा "   Enabled="true" OnClick="btnsavegroup_click" Visible="false" />
            </div>
        </center>

    </div>
     <div class="clear_br"></div>

    <asp:Panel ID="AreaGrid" runat="server" Visible="false">

           <asp:GridView ID="Gridsummary" runat="server"  AutoGenerateColumns="False"
                OnRowCancelingEdit="Gridsummary_RowCancelingEdit" OnRowCommand="Gridsummary_RowCommand"
             OnRowUpdating="Gridsummary_RowUpdating"   OnRowEditing="Gridsummary_RowEditing" OnRowDataBound="Gridsummary_RowDataBound" OnRowDeleting="Gridsummary_RowDeleting" CssClass="grid" ShowFooter="True"   AllowPaging="True" Height="30%">
               
                <Columns>
                   
                  

<%--                     <asp:TemplateField HeaderText="  क्र.">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtsurveyNo" runat="server" Text='<%# Bind("srno") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                            
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblsurveyNo" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewsurveyNo" runat="server" Text='<%# Bind("srno") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>--%>

                      <asp:TemplateField HeaderText="सर्व्हे/गट क्र.">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtsurveyNo" runat="server" Text='<%# Bind("Conc_survey_no") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                            
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblsurveyNo" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewsurveyNo" runat="server" Text='<%# Bind("Conc_survey_no") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                      <asp:TemplateField HeaderText="फेरफार क्र.">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtmutation_no" runat="server" Text='<%# Bind("mutation_no") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblmutation_no" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                             
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewmutation_no" runat="server" Text='<%# Bind("mutation_no") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                  

                 

                <%--    
                     <asp:TemplateField HeaderText="जुना  फेरफार क्र." Visible="true">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtoldapplication_id" runat="server" Text='<%# Bind("Application_id") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblapplication_id" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewapplication_id" runat="server" Text='<%# Bind("Application_id") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>--%>

                     <asp:TemplateField HeaderText="ग्रुप क्र." Visible="true">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtgroup_no" runat="server" Text='<%# Bind("group_no") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                           
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblgroup_no" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="txtNewgroup_no" runat="server" Text='<%# Bind("group_no") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                       <asp:TemplateField HeaderText="खाता नं." Visible="false">
                        <EditItemTemplate>
                            
                              <asp:TextBox ID="txtkhata" runat="server" Text='<%# string.Concat( "V",Eval("khata_no"))%>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                          <%--  <asp:TextBox ID="txtgroup_no" runat="server" Text='<%# Bind("khata_no") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>--%>
                           
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblkhata_no" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                            
                        </FooterTemplate>
                      
                        <ItemTemplate>
                               <asp:Label ID="txtNewkhata_no" runat="server" Text='<%# string.Concat( "V",Eval("khata_no"))%>'></asp:Label>
                         <%--   <asp:Label ID="txtNewgroup_no" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>--%>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

 

                 



                       <asp:TemplateField HeaderText="इतर हक्कात वनपट्टे धारकाबाबत असलेली नोंद">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBoxtenantname" runat="server" Text='<%# Bind("tenantname") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                          
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="Labeltenantname" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:Label>
                           
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="TextBoxnewtenantname" runat="server" Text='<%# Bind("tenantname") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>




                  
                    <asp:TemplateField HeaderText="वनपट्टेधारक">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtfname" runat="server" Text='<%# Bind("waras_fname") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                           
                        </EditItemTemplate>
                          <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="waras_footertxtNewFirstNameS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                           
                        </FooterTemplate>
                      
                        <ItemTemplate>
                            <asp:Label ID="lblfname" runat="server" Text='<%# Bind("waras_fname") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
               
                    
                   

                      <asp:TemplateField HeaderText="सामाईक क्षेत्र">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtArea" runat="server"  Visible="true"  Text='<%# Bind("orights_area") %>' CssClass="form_txt" MaxLength="50" ></asp:TextBox>&nbsp;&nbsp;
                             <asp:DropDownList ID="ddlunit" runat="server" Visible="true" CssClass="dropdown btn-primary" MaxLength="50">
                                 <asp:ListItem Value="-1" Selected="True">निवडा </asp:ListItem>
                                 <asp:ListItem Value="1">चौ.मी.</asp:ListItem>
                                 <asp:ListItem Value="2">आर चौ.मी.</asp:ListItem>
                                 <asp:ListItem Value="3">हे.आर.चौ.मी.</asp:ListItem>
                             </asp:DropDownList>
                         
                        </EditItemTemplate>
                         <%-- <FooterTemplate>
                            
                            <asp:TextBox ID="waras_footertxtArea" runat="server" Visible="true" CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                           
                        </FooterTemplate>--%>
                        <ItemTemplate>
                            <asp:Label ID="lblarea" runat="server" Text='<%# Bind("orights_area") %>'></asp:Label>
                            <asp:TextBox ID="waras_itemtxtArea" runat="server" Visible="true" CssClass="form_txt" MaxLength="50" ></asp:TextBox>
                             <asp:DropDownList ID="ddlunit1" runat="server" Visible="true" CssClass="dropdown btn-primary" MaxLength="50">
                                 <asp:ListItem Value="-1" Selected="True">निवडा </asp:ListItem>
                                 <asp:ListItem Value="1">चौ.मी.</asp:ListItem>
                                 <asp:ListItem Value="2">आर चौ.मी.</asp:ListItem>
                                       <asp:ListItem Value="3">हे.आर.चौ.मी.</asp:ListItem>
                             </asp:DropDownList>
                        </ItemTemplate>
                        <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                    </asp:TemplateField>

                
                   
                    

                     <asp:TemplateField ShowHeader="False" >
                        <EditItemTemplate>
                            <asp:LinkButton ID="LinkButton5" runat="server" CausesValidation="False" CommandName="Update"
                                Text="सुधारणा" Width="40px"></asp:LinkButton>
                            <asp:LinkButton ID="LinkButton6" runat="server" CausesValidation="False" CommandName="Cancel"
                                Text="रद्द करा"  Width="72px"></asp:LinkButton>
                        </EditItemTemplate>
                     <%--   <FooterTemplate>
                            <asp:LinkButton ID="LinkButton7" runat="server" CausesValidation="False" CommandName="New"
                                Text="साठवा" Width="70px"></asp:LinkButton>

                            <asp:LinkButton ID="LinkButton67" runat="server" CausesValidation="False" CommandName="Cancel"
                                Text="रद्द करा"  Width="72px"></asp:LinkButton>
                        </FooterTemplate>--%>
                        <ItemTemplate >
                            <asp:LinkButton ID="LinkButton8" runat="server"   CausesValidation="False" CommandName="Edit"  
                                Text="संपादन" Width="40px" ></asp:LinkButton>
                            <%--<asp:LinkButton ID="LinkButton7" runat="server" CausesValidation="False" CommandName="New"  CommandArgument='<%# Container.DataItemIndex%>'
                                Text="साठवा" Width="70px"></asp:LinkButton>--%>

                            <asp:ImageButton ID="btnReg" runat="server"  ForeColor="Blue"  AlternateText="साठवा"
                                            CommandName="New"
                                            CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" />
                            <asp:LinkButton ID="LinkButton6" runat="server" CausesValidation="False" CommandName="Cancel"
                               CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" Text="रद्द करा"  Width="72px"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>




                </Columns>
                               
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>
         
        
               

    </asp:Panel>



















     <div class="row">

                    <center>
                       
                           
                        </center>
                </div>




                <div class="row">

                    <center>

                        

                        <div class="column18_wo">
                            <%--<asp:Button ID="btn_done" runat="server" Text=" सर्व वनपट्टेधारकांची वारसांची माहिती भरून झाली" Enabled="false" OnClick="btn_done_click" Visible="false" />--%>

                            <asp:CheckBox ID="chkconfirm" runat="server" Width="655pt" CssClass="checkbox" Visible="false" OnCheckedChanged="chkconfirm_checkedchanged" AutoPostBack="true" Text="सर्व वनपट्टेधारकांची किंवा वन पट्टे धारकांच्या वारसांची माहिती भरून झाल्याची घोषणा करा/खात्री करा." Font-Bold="True" />
                        </div>

                           
                        </center>
                </div>
    <br />
     <br />
                <div class="row">
                    <center>
                    <div class="column_10">
                        </div>
                    <div class="column18_wo">
                        <asp:Label ID="lblDocuments" CssClass="form_lbl_med" Text="वनपट्टे धारकांचे वनपट्टा दस्तावेज अपलोड करा." Width="400pt" runat="server" Enabled="False" Visible="False"></asp:Label>
                    </div>
                    <div class="column18_wo">
                        <asp:FileUpload ID="fileupload" CssClass="form_lbl" runat="server" Enabled="false" Visible="false" />
                    </div>
                    <div class="column18_wo">
                        <asp:Button ID="btnupload_file" runat="server" Text="दस्तावेज अपलोड" Enabled="false" OnClick="btnupload_file_click" Visible="false" />
                    </div>

                    </center>

                </div>
     <br />  
    <br />  
    <div class="row">

        <center>
             <div class="column35">
                        <asp:Button ID="btnsave" Text="माहिती साठवा" runat="server" OnClick="btnsave_Click" ValidationGroup="Valid"
                            ToolTip="माहिती साठवा" TabIndex="19" CssClass="form_lbl" Visible="false" />
                    </div>

        </center>

    </div>





    <br />

     



    <br />
    
     <!-- ModalPopupExtender Show Document -->
                <ajaxtoolkit:modalpopupextender  ID="modal1" runat="server" PopupControlID="Panel1" TargetControlID="btnPopup" CancelControlID="btnClose" BackgroundCssClass="modalBackground" BehaviorID="_content_modal1">
               </ajaxtoolkit:modalpopupextender>
                <asp:Panel ID="Panel1" runat="server" CssClass="modalPopup" align="center" Style="display: none; width: 80%; height: 80%;">
                    <asp:Image ID="up_img" runat="server" CssClass="img-fluid" Visible="false" Height="90%" />
                    <iframe id="pdfshow" runat="server" visible="false" style="width: 100%; height: 100%;"></iframe>
                    <br />
                    <br />
                    <asp:LinkButton ID="btnClose" CssClass="btn btn-sm btn-warning fwb" runat="server" Text="<i class='fa fa-times'></i> Close" />
                </asp:Panel>
        <asp:Button ID="btnPopup" runat="server" Text="PopUp" style = "display:none" />
    <br />

    <%--<div class ="row">
        <center> <asp:Button ID="btnSave" runat="server" Text="काम संपल्याची घोषणा करणे" OnClick="btnSave_Click" OnClientClick="return confirm_save(click);" Enabled="False" />&nbsp;&nbsp;<asp:Button ID="btnCODocSeen" runat="server" Text="वारस नोंदवही संबंधी अपलोड केलेले सर्व दस्तऐवज पाहिले आहेत"  OnClientClick="return confirm_seen(click);" OnClick="btnCODocSeen_Click" Enabled="False" /> </center>
    </div>--%>
      
    
</asp:Content>