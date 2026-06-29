<%@ Page Title="" Language="C#" MasterPageFile="~/circlemaster.master" AutoEventWireup="true" CodeFile="repo_waras_corrections.aspx.cs" Inherits="repo_waras_corrections" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    <script type="text/javascript">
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

            if (!confirm('गाव नमुना ६ क - वारस नोंदवहीतील वारसदारांची दुरुस्त केलेली माहिती साठवा करायची आहे का? साठवा करायची असल्यास OK क्लिक करा. साठवा करायची नसल्यास Cancel क्लिक करा.')) {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "notOk";
                document.forms[0].appendChild(confirm_value);
                alert('कृपया, गाव नमुना ६ क - वारस नोंदवहीतील वारसदारांची माहिती दुरुस्त करुन साठवा करा.');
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

        </script>
     <br />
        <div class="row">
              &nbsp;  <asp:Label ID="Label5" runat="server" CssClass="form_lbl" Text="वारस नोंदवही क्रमांक "></asp:Label>
           
                <asp:DropDownList ID="ddlmut_no" runat="server"  CssClass="form_lbl" OnSelectedIndexChanged="ddlmut_no_SelectedIndexChanged" AutoPostBack="True">
                </asp:DropDownList>
            </div>

    <br />

     
         <div style="text-align:left; float:left; width:100%;">
         
          <asp:Panel ID="pnlWarasNames" runat="server" ScrollBars="horizontal" visible="false" CssClass="bs_pnl" >
            
        <asp:Label ID="Label2" runat="server" Text="वारसांची नावे खालील प्रमाणे" CssClass="form_b_color"></asp:Label>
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
                            <asp:RequiredFieldValidator ID="rfvtxtPinCodeS" runat="server" ControlToValidate="txtPinCodeS"
                                ErrorMessage="वय टाका" ></asp:RequiredFieldValidator>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtNewPinCodeS" runat="server" Visible="false" CssClass="form_txt" MaxLength="2"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxtNewPinCodeS" runat="server" ControlToValidate="txtNewPinCodeS"
                                Enabled="false" ErrorMessage="वय टाका" ></asp:RequiredFieldValidator>
                            
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label19" runat="server" Text='<%# Bind("buyer_age") %>'></asp:Label>
                        </ItemTemplate>
                         <ItemStyle  HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="नाते">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtAreaS" runat="server" Text='<%# Eval("buyer_relation") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxtAreaS" runat="server" ControlToValidate="txtAreaS"
                                ErrorMessage="नाते टाका" ></asp:RequiredFieldValidator>                                
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtNewAreaS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxtNewAreaS" runat="server" ControlToValidate="txtNewAreaS"
                                ErrorMessage="नाते टाका" ></asp:RequiredFieldValidator>
                                <%-- <asp:RangeValidator ID="rextxtAreaS" runat="server" MaximumValue="4" MinimumValue="1" ControlToValidate="txtAreaS"
                                 ErrorMessage="योग्य नाते भरा"></asp:RangeValidator>--%>
                           
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label16" runat="server" Text='<%# Bind("buyer_relation") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle  HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="अ.पा.क्र">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtPresentS" runat="server" Text='<%# Eval("buyer_apk") %>' MaxLength="10" CssClass="form_txt" ></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="rfvtxtPresentS" runat="server" ControlToValidate="txtPresentS"
                                ErrorMessage="अ.पा.क्रमांक टाका" ></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:TextBox ID="txtNewPresentS" runat="server" MaxLength="10" Text='<%# Eval("buyer_apk") %>' CssClass="form_txt" 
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


     <div class="row">    
          <center>
             <asp:Label ID="lblMessagehow" runat="server" CssClass="form_lbl_red_s" Font-Bold="True"></asp:Label>
                   </center>   
             </center>
                 </div>

    <br />

    <div class="row">
        <center>
        <asp:Button id="btnsave" tabIndex="23" onclick="btnSave_Click" runat="server" Text="माहिती साठवा" OnClientClick="return confirm_save(click);" CssClass="form_lbl" Enabled="false" ValidationGroup="check"></asp:Button>
            </center>
    </div>

     <asp:HiddenField ID="hdfMutType" runat="server" />
        <asp:HiddenField ID="hdfMutName" runat="server" />
</asp:Content>

