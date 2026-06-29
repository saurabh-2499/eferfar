<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="template_pgAddNames.aspx.cs" Inherits="pgAddNames" Title=".::राष्ट्रीय  भूमि अभिलेख आधुनिकीकरण कार्यक्रम,महाराष्ट्र राज्य::."
     %>

<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <script type="text/javascript">
         function checkDate(sender, args) {
             if (sender._selectedDate > new Date()) {
                 alert("योग्य  दिनांक  भरा !");
                 document.getElementById("<%=txtDate.ClientID%>").value = '';
            }
         }



         function ECT() {
             var txt = "प्रतिबंधीत सर्व्हे / गट क्रमांक";
             var disp_txt;
             var disp_DBA;
             if (document.getElementById("<%=hfRptName.ClientID%>").value != '') {
                        disp_txt = txt + "\n " + document.getElementById("<%=hfRptName.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे जमाबंदी आयुक्त कार्यालय यांचे परिपत्रक क्रमांक/रा.भू.अ.आ.का.४/डे.दु.आ./प्र.क्रमांक १७/२०१४ दि. २३/०७/२०१४ अन्वये हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येनार नाही याची नोद घ्यावी !!!\n";

                    }
                    if (document.getElementById("<%=hfDBATool.ClientID%>").value != '') {
                     disp_DBA = "\n" + document.getElementById("<%=hfDBATool.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे या सर्व्हे क्रमांकवर इ-फ़ेरफ़ार घेण्याआधी योग्य ती दुरुस्ती करावी याची नोंद घ्यावी !!!\n";

                  }
                  alert(disp_txt + disp_DBA);
              }

              function ECT_Other() {
                  alert(document.getElementById("<%=hfOther.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येणार नाही याची नोंद घ्यावी !!!\n");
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
    </script>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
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
        <div class="clear_br">
           
        </div>
             <div class="row">
            <div class="column_s_wid10">
                <asp:Label ID="Label3" runat="server" Text="फेरफार क्रमांक :" CssClass="form_lbl"></asp:Label></div>
            <div class="column_18perwomargin">
                <asp:Label ID="lblMutNo" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="Red"></asp:Label>
            </div>
            <div class="column_womargin">
                <asp:Label ID="Label6" runat="server" Text="फेरफार प्रकार :" CssClass="form_lbl"></asp:Label></div>
            <div class="inner_column3">
                <asp:Label ID="lblmutype" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="Red"></asp:Label></div>
        </div>
          <div class="clear_br">
           
        </div>

             <hr />
            <div class="row">
        &nbsp;&nbsp;&nbsp;&nbsp;
    <asp:Label ID="Label7" runat="server" Text="मा.  " Font-Bold="true"></asp:Label>&nbsp;&nbsp;<asp:TextBox ID="txtTahsildar" onkeypress="IsNOTDigit(this,event)" runat="server"></asp:TextBox>&nbsp;&nbsp;<asp:Label ID="Label9" runat="server" Text="यांचेकडील आदेश क्रमांक :" Font-Bold="true"></asp:Label>
    <asp:TextBox ID="txtAdeshNo" runat="server"></asp:TextBox>&nbsp;&nbsp;<asp:Label ID="Label11" runat="server" Text=" दिनांक :" Font-Bold="true" ></asp:Label>&nbsp;&nbsp;<asp:TextBox ID="txtDate" runat="server" Font-Bold="true" AutoPostBack="true" onkeydown = "return false;" ></asp:TextBox> 
          <img id="img1" src="Image/calender.jpg" alt="Text" />&nbsp;&nbsp;&nbsp;&nbsp;
      <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDate" OnClientDateSelectionChanged="checkDate"
        PopupButtonID="img1" Format="dd/MM/yyyy" ></cc1:CalendarExtender> <asp:Label ID="Label12" runat="server" Text="अन्वये आदेशीत केल्या प्रमाणे मौजे :" Font-Bold="true"></asp:Label>&nbsp;&nbsp;<asp:Label ID="Label13" runat="server" Text="   " ForeColor="Purple" Font-Bold="true"></asp:Label>&nbsp;&nbsp;<asp:Label ID="Label14" runat="server" Text=" तालुका :" Font-Bold="True"></asp:Label>&nbsp;&nbsp;<asp:Label ID="lblTahsil" runat="server" Text="" Font-Bold="true"  ForeColor="Purple"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;
                <%--  <asp:Label ID="Label15" runat="server" Text=" येथे गट नं. / स. नं." Font-Bold="true"></asp:Label>&nbsp;&nbsp;&nbsp;<asp:Label ID="Labelgat" runat="server" Text="" Font-Bold="true"></asp:Label> <br />--%>
      &nbsp;&nbsp;&nbsp;
            </div>
            <hr />
          <div class="clear_br">
           
        </div>
    <div class="row">
            <div class="column_s_wid10">
                <asp:Label ID="Label1" runat="server" CssClass="form_lbl" Text="खाता नं ." Font-Bold="true"></asp:Label>
            </div>
            <div class="column_18perwomargin">
                <asp:TextBox ID="txtkhata_no" runat="server" Font-Names="Times New Roman"  MaxLength="8" TabIndex="8" ValidationGroup="khata" ToolTip="इंग्लिश मध्ये अंक भरा" CssClass="form_txt_160_numeric" ></asp:TextBox>&nbsp;<br />
              <%--  <asp:RequiredFieldValidator ID="reqkhata" runat="server" ControlToValidate="txtkhata_no"
                    ErrorMessage="कृपया खाता नंबर  भरा. " ValidationGroup="khata" Display="None"></asp:RequiredFieldValidator>--%>
                <asp:RegularExpressionValidator ID="rexkhata" runat="server" ControlToValidate="txtkhata_no"
                    ErrorMessage="कृपया योग्य खाता क्रमांक भरा." ValidationExpression="^([0-9]|[०-९]{0,18})*$"
                    ValidationGroup="khata" Display="None"></asp:RegularExpressionValidator>
                </div>
            
            <div class="column_womargin">
                <asp:Button ID="btnsearch" runat="server" Text="खातेदार शोधणे" OnClick="btnsearch_Click"
                    TabIndex="1" CssClass="form_lbl" ValidationGroup="khata" /></div>
        <asp:Panel ID="pnlnewadd" runat="server" Visible="false"  >
           <asp:Label ID="lblkhatatype" runat="server" Text="नविन नाव समाविष्ट केल्यानंतर बदलावयाचा खाता प्रकार : " Font-Bold="true"  ></asp:Label>
       <asp:DropDownList ID="ddlkhatatype" runat="server" CssClass="form_drptxt"  >
                            </asp:DropDownList>
                                <%-- <asp:Button ID="btnaddnew" runat="server" Text="नविन नाव समाविष्ट करणे" 
                    TabIndex="1" CssClass="form_lbl" ValidationGroup="khata" OnClick="btnaddnew_Click" />--%>
             </asp:Panel>
        </div>

		  <div class="clear_br">
            
        </div>

		  <asp:Panel ID="Panel3" runat="server" Height="80px" ScrollBars="Vertical" CssClass="bs_pnl"
            Width="100%">
            <hr />
            <asp:GridView ID="gvKhataOwners" runat="server" AutoGenerateColumns="False" TabIndex="3" CssClass="grid" ShowHeaderWhenEmpty="True" >
                <PagerSettings FirstPageText="First" LastPageText="Last"  />
                <Columns>
                   <%--<asp:CommandField ShowSelectButton="True" HeaderText="निवडा" SelectText="निवडा" ItemStyle-HorizontalAlign="Center" />--%>
                    <asp:TemplateField HeaderText="खाता क्रमांक">
                        <ItemTemplate>
                            <asp:Label ID="lblkhata_no" runat="server" Text='<%# Bind("khata_no") %>' CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="पहिले नांव">
                        <ItemTemplate>
                            <asp:Label ID="lblfname" runat="server" Text='<%# Bind("fname") %>' CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="मधले नांव">
                        <ItemTemplate>
                            <asp:Label ID="lblmname" runat="server" Text='<%# Bind("mname") %>' CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="आडनांव">
                        <ItemTemplate>
                            <asp:Label ID="lbllname" runat="server" Text='<%# Bind("lname") %>' CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="टोपण नांव ">
                        <ItemTemplate>
                            <asp:Label ID="lbltopan_name" runat="server" Text='<%# Bind("topan_name") %>' CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                      <asp:TemplateField HeaderText="खाता प्रकार ">
                        <ItemTemplate>
                            <asp:Label ID="lblkhatatype" runat="server" Text='<%# Bind("khata_description") %>' CssClass="form_lbl"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                </Columns>
                <FooterStyle CssClass="gridfooter" />
                <PagerStyle CssClass="gridpager" />
                <SelectedRowStyle CssClass="gridselectdrow" /> 
                <HeaderStyle CssClass="gridheader1" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>
        </asp:Panel>

              <asp:Panel ID="Panel2" runat="server" Height="100px" ScrollBars="Vertical" CssClass="bs_pnl" Visible="false">
                    <br />
                    <asp:GridView ID="gvpinselect" runat="server" AutoGenerateColumns="False" 
                       
                        TabIndex="11" CssClass="grid" OnRowDeleting="gvpinselect_RowDeleting" >
                        <PagerSettings FirstPageText="First" LastPageText="Last" />
                        <Columns>
                            <asp:TemplateField HeaderText="खाता नं." >
                                <ItemTemplate>
                                    <asp:Label ID="lblkhatano" runat="server" Text='<%# Bind("khata_no") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                           <asp:TemplateField HeaderText="सर्व्हे नं." Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblpins" runat="server" Text='<%# Bind("numeric_pin") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे नं.">
                                <ItemTemplate>
                                    <asp:Label ID="lblpin" runat="server" Text='<%# Bind("pin") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblpin1" runat="server" Text='<%# Bind("pin1") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblpin2" runat="server" Text='<%# Bind("pin2") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblpin3" runat="server" Text='<%# Bind("pin3") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblpin4" runat="server" Text='<%# Bind("pin4") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblpin5" runat="server" Text='<%# Bind("pin5") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblpin6" runat="server" Text='<%# Bind("pin6") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblpin7" runat="server" Text='<%# Bind("pin7") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblpin8" runat="server" Text='<%# Bind("pin8") %>' CssClass="form_lbl"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                           <%-- <asp:CommandField ShowDeleteButton="True" ShowHeader="True" DeleteText="नष्ट करा"  />--%>
                      
                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                        <PagerStyle CssClass="gridpager" />
                        <SelectedRowStyle CssClass="gridselectdrow" />
                        <HeaderStyle CssClass="gridheader1" />
                        <RowStyle CssClass="gridrow" />
                    </asp:GridView>
                </asp:Panel>

             <div class="row">
            <div class="column_s_wid40"><%--2309--%>
                <asp:Label ID="lblselected" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="Aqua" BackColor="Orange" Visible="false"></asp:Label>
            </div>
        </div>
            <asp:panel ID="pnlWarasNames" runat="server" ScrollBars="horizontal" CssClass="bs_pnl" >
            
        <asp:Label ID="Label2" runat="server" Text="नविन नाव समाविष्ट करणे" CssClass="form_b_color" Visible="false"></asp:Label>
            <asp:GridView ID="grvVars" runat="server"  AutoGenerateColumns="False"
                OnRowCancelingEdit="grvVars_RowCancelingEdit" OnRowCommand="grvVars_RowCommand"
                OnRowDeleting="grvVars_RowDeleting" OnRowEditing="grvVars_RowEditing" OnRowUpdating="grvVars_RowUpdating"  CssClass="grid" ShowFooter="True">
               
                <Columns>
                    <asp:TemplateField HeaderText="अ.क्रमांक" Visible="False">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtAno" runat="server" Text='<%# Bind("usrno") %>'></asp:TextBox>
                                
                                 </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtNewAnoS" runat="server" Visible="false" CssClass="form_txt" ></asp:TextBox>
                                
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblAnoS" runat="server" Text='<%# Bind("usrno") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                        <FooterStyle HorizontalAlign="Center" />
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
                         <FooterStyle HorizontalAlign="Center" />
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
                         <FooterStyle HorizontalAlign="Center" />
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
                         <FooterStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="टोपन नाव">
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
                         <FooterStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="FullName" Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtfullname"  Visible="false" runat="server" Text='<%# Bind("fullname") %>' CssClass="form_txt" MaxLength="75" ></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtfullname2" runat="server" Visible="false" CssClass="form_txt" MaxLength="75"></asp:TextBox>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblfullname" runat="server"  Visible="false" Text='<%# Bind("fullname") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                         <FooterStyle HorizontalAlign="Center" />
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
            </asp:GridView>     </asp:panel>

            <div class="clear_br">
            
        </div>
        
             <%--<asp:Panel ID="pnlnewadd" runat="server" Visible="false"  >
           <asp:Label ID="lblkhatatype" runat="server" Text="खाता प्रकार : " Font-Bold="true"  CssClass="form_lbl_red_ss" ></asp:Label>
       <asp:DropDownList ID="ddlkhatatype" runat="server" CssClass="form_drptxt"  >
                            </asp:DropDownList>
                                <%-- <asp:Button ID="btnaddnew" runat="server" Text="नविन नाव समाविष्ट करणे" 
                    TabIndex="1" CssClass="form_lbl" ValidationGroup="khata" OnClick="btnaddnew_Click" />
             </asp:Panel>--%>

         <div class="clear_br">
        </div>
        <asp:Panel ID="pnlShowDeal" runat="server" Visible="false">
        <div class="row">
            <div class="column_s_wid10">
                <asp:Label ID="Label4" runat="server" Text="व्यवहाराचा तपशील" CssClass="form_lbl"></asp:Label>
              <%--  <asp:Label ID="Label15" runat="server" ForeColor="red" Text="*"></asp:Label>--%></div>
            <div class="column_popup">
                 <asp:Label ID="lblDealdetails" runat="server"   ></asp:Label>
                            <br />
                <asp:TextBox ID="txtdeal" runat="server" TextMode="MultiLine" CssClass="form_txt_96" TabIndex="20" 
                    Height="140px" Width="1140px"></asp:TextBox>
                </div>
            <div class="column_womargin">
                </div>
        </div>
        <div class="clear_br">
           
        </div>
        </asp:Panel>
     
            <div class="row">
            <center>
                <asp:Label ID="lblMessage" runat="server" Font-Bold="true" Visible="false" CssClass="form_lbl_red_ss" ></asp:Label>
                <div class="clear_br"> </div>
            <asp:Button ID="btnprev" runat="server" OnClick="btnprev_Click" Text="मागे जा"
                     TabIndex="4" CssClass="form_lbl" CausesValidation="False" EnableViewState="False" />
                <asp:Button ID="btnCancel_btm" runat="server" Text="रदद करा"
                    TabIndex="22" CssClass="form_lbl" OnClick="btnCancel_Click" />&nbsp;
                <asp:Button ID="btn_show" runat="server"  OnClick="btn_show_Click" Text="व्यवहाराचा तपशील व पूर्वावलोकन " TabIndex="21"
                     ValidationGroup="Check" CssClass="form_lbl" Width="250" />&nbsp;
                 
                <asp:Button ID="btnsave_btm" runat="server" Text="माहिती साठवा " OnClick="btnsave_Click" 
                    ValidationGroup="Check" TabIndex="23" CssClass="form_lbl" Enabled="false" OnClientClick="return CheckSign();" />&nbsp;
                
                <asp:Button ID="btnReport6" runat="server" OnClick="btnreport6d_Click"   Text="फेरफार रजिस्टर उतारा"
                    TabIndex="24" CssClass="form_lbl" /></center>
        </div>

     <asp:HiddenField ID="hfVillageName" runat="server" />
        <asp:HiddenField ID="hfCcode" runat="server" />
        <asp:HiddenField ID="hfMut_No" runat="server" />
        <asp:HiddenField ID="hfOperation" runat="server" />
        <asp:HiddenField ID="hdfMutType" runat="server" />
        <br />

 <asp:HiddenField ID="hfRptName" runat="server" />
 <asp:HiddenField ID="hfOther" runat="server" />
 <asp:HiddenField ID="hfDBATool" runat="server" />

     </ContentTemplate>
    </asp:UpdatePanel>

     <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
                <ProgressTemplate>


                    <div id="blur">

                        <asp:Panel ID="PanelProgress" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
                            <br />
                            <img src="Image/process.gif"  width="200px" height="300px" />
                            <div class="clear_br">
                            </div>

                        </asp:Panel>
                    </div>



                </ProgressTemplate>
            </asp:UpdateProgress>
</asp:Content>
