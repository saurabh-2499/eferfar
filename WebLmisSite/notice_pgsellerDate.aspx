<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="notice_pgsellerDate.aspx.cs" Inherits="PgSellernameChange" Title="नोटिस बजावल्याचा तपशील"
    Culture="auto" meta:resourcekey="PageResource1" UICulture="auto" %>

<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

              <script type="text/javascript" language="javascript">
                  function CheckAllEmp(Checkbox) {
                      var GridVwHeaderChckbox = document.getElementById("<%=grdKhata.ClientID %>");


                      for (i = 1; i < GridVwHeaderChckbox.rows.length - 1; i++) {
                          try {
                              //alert(GridVwHeaderChckbox.rows[1].cells[2].innerText);
                              // if (GridVwHeaderChckbox.rows[1].cells[7].getElementsByTagName("SPAN")[0].innerHTML != '') {
                              if (Checkbox.checked) {
                                  //GridVwHeaderChckbox.rows[i].cells[2].innerText = GridVwHeaderChckbox.rows[1].cells[2].innerText;
                                  GridVwHeaderChckbox.rows[i].cells[2].getElementsByTagName("SPAN")[0].innerHTML = GridVwHeaderChckbox.rows[1].cells[2].innerText;
                                  GridVwHeaderChckbox.rows[i].cells[2].getElementsByTagName("SPAN")[0].innerText = GridVwHeaderChckbox.rows[1].cells[2].innerText;
                              }
                              else {
                                  if (i > 1) {
                                      // GridVwHeaderChckbox.rows[i].cells[2].innerText = '';
                                      GridVwHeaderChckbox.rows[i].cells[2].getElementsByTagName("SPAN")[0].innerHTML = '';
                                  }
                              }
                              // }
                          }
                          catch (Ex)
                          { }

                      }
                  }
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

                  function myconfirmbox() {
                      if (confirm("हरकती संबंधी संपूर्ण माहिती भरून झाली आहे का ? सदर माहिती साठवा केल्यानंतर कोणत्याही प्रकारची माहिती बदल किंवा नवीन भारता येणार नाही OK  या बटनावर क्लिक केल्यास माहिती साठवली जाणार  Cancel या बटनावर क्लिक केल्यास पुन्हा बदल करता येवू शकतो .")) {
                          var confirmField = document.createElement("input");
                          confirmField.type = "hidden";
                          confirmField.name = "confirm_value";
                          confirmField.value = "saveData";
                          document.forms[0].appendChild(confirmField);
                <%-- document.getElementById("<%= btnnameupdate.ClientID %>").click();--%>
                __doPostBack('<%= btnnameupdate.UniqueID %>', '');
            } else {
                alert("माहिती बदल करून साठवा करणे आवश्यक आहे.");
            }
        }
    </script>
  
            <center>
                <asp:Button ID="btnPrevious" runat="server" OnClick="btnPrevious_Click" Text="मुखपृष्ठ"
                    CssClass="form_lbl" meta:resourcekey="btnPreviousResource1" />&nbsp;
        <asp:Button ID="btnnameupdate" runat="server" OnClick="btnnameupdate_Click" Text="साठवा"
            CssClass="form_lbl" Enabled="true"  OnClientClick="myconfirmbox(); return false;" />&nbsp;<asp:Button ID="btn6A" runat="server" OnClick="btn6A_Click" Text="नमुना ६-अ पाहणे"
                    CssClass="form_lbl" Enabled="false"  />

                    <asp:Button ID="btnObjectionRemark" CssClass="form_lbl" Enabled="false" runat="server" Text="हरकतीचा शेरा भरा" OnClick="btnObjectionRemark_Click" />
            </center>
           
               <center>
                   <br />
        <asp:Label ID="lblMessage" runat="server" CssClass="form_lbl" meta:resourcekey="lblMessageResource1"
            ForeColor="Red"></asp:Label>
      
    </center>
    <asp:Label ID="lblvillagename" runat="server" CssClass="form_lbl" Visible="false"></asp:Label>
    <div class="clear">
        
    </div>
    <div class="row">
        <div class="column_s_wid10">
            <asp:Label ID="Label3" runat="server" CssClass="form_lbl" Text="फ़ेरफ़ार क्रमांक :"></asp:Label></div>
        <div class="column_18perwomargin">
            <asp:Label ID="lblMutNo" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="#0033CC"></asp:Label></div>
        <div class="column_s_wid10">
            <asp:Label ID="Label5" runat="server" CssClass="form_lbl" Text="फ़ेरफ़ार प्रकार :"></asp:Label></div>
        <div class="column_18perwomargin">
            <asp:Label ID="lblmutype" runat="server" CssClass="form_lbl" Font-Bold="True" ForeColor="#0033CC"></asp:Label></div>
    </div>
   <div class="clear">
          <marquee direction="left" scrollamount="5" loop="true" width="100%" onmouseover="this.stop();" onmouseout="this.start();" >
<asp:Label id="lblMarquee" runat="server" Text="सर्व वापरकर्त्यांना कळविण्यात येते कि नोटीस बजावल्याची दिनांक हि पाच दिवस मागील टाकता येईल, यापेक्षा मागील दिनांक भरता येणार नाही." ForeColor="Purple" Font-Bold="True" Font-Names="Sakal Marathi"></asp:Label>
</marquee>
    </div>
  
    <asp:Panel ID="Panel1" runat="server" ScrollBars="Auto" Height="300px">
        <asp:Label ID="Label1" runat="server" Text="7/12 वरील नांवे : " CssClass="form_lbl" Height="30px"
            meta:resourcekey="Label1Resource1"></asp:Label><br />
        <asp:GridView ID="grdKhata" runat="server" AutoGenerateColumns="False" ShowFooter="True"
            SelectedIndex="0" PageSize="5" OnRowEditing="grdKhata_RowEditing" OnRowUpdating="grdKhata_RowUpdating"
            OnRowCancelingEdit="grdKhata_RowCancelingEdit" TabIndex="1" CssClass="grid" meta:resourcekey="grdKhataResource1" OnRowDataBound="grdKhata_RowDataBound">
            <PagerSettings FirstPageText="First" LastPageText="Last" />
            <Columns>
                <asp:CommandField ShowSelectButton="True" Visible="False" EditText="संपादन करा" meta:resourcekey="CommandFieldResource1" />
                <asp:TemplateField HeaderText="संपादन करा"  meta:resourcekey="TemplateFieldResource1">
                    <EditItemTemplate>
                        <asp:LinkButton ID="linkSave" runat="server" CommandName="update" meta:resourcekey="linkSaveResource1">साठवा</asp:LinkButton>
                        <asp:LinkButton ID="linkCancel" runat="server" CommandName="Cancel" meta:resourcekey="linkCancelResource1">रद्द करा</asp:LinkButton>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:LinkButton ID="linkEdit" runat="server" CommandName="Edit" meta:resourcekey="linkEditResource1">संपादन करा</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="userno" Visible="False" meta:resourcekey="TemplateFieldResource2">
                    <ItemTemplate>
                        <asp:Label ID="lblusrno" runat="server" Text='<%# Bind("usrno") %>' meta:resourcekey="lblusrnoResource1"></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Label ID="lbleditusrno" runat="server" Text='<%# Bind("usrno") %>' meta:resourcekey="lbleditusrnoResource1"></asp:Label>
                    </EditItemTemplate>
                </asp:TemplateField>
                <%-- <asp:TemplateField HeaderText="खाता नंबर" meta:resourcekey="TemplateFieldResource3">
                    <ItemTemplate>
                        <asp:Label ID="lblkhatano" runat="server" Text='<%# Bind("khata_no") %>' meta:resourcekey="lblkhatanoResource1"></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Label ID="lbleditkahatno" runat="server" Text='<%# Bind("khata_no") %>' meta:resourcekey="lbleditkahatnoResource1"></asp:Label>
                    </EditItemTemplate>
                </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="पहिले नांव" Visible="False" meta:resourcekey="TemplateFieldResource4">
                    <ItemTemplate>
                        <asp:Label ID="lblFname" runat="server" Text='<%# Bind("firstname") %>' meta:resourcekey="lblFnameResource1"></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Label ID="lbleditFname" runat="server" Text='<%# Bind("firstname") %>' meta:resourcekey="lbleditFnameResource1"></asp:Label>
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="मधले नांव" Visible="False" meta:resourcekey="TemplateFieldResource5">
                    <ItemTemplate>
                        <asp:Label ID="lblMname" runat="server" Text='<%# Bind("middlename") %>' meta:resourcekey="lblMnameResource1"></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Label ID="lbleditMname" runat="server" Text='<%# Bind("middlename") %>' meta:resourcekey="lbleditMnameResource1"></asp:Label>
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="आडनांव" Visible="False" meta:resourcekey="TemplateFieldResource6">
                    <ItemTemplate>
                        <asp:Label ID="lblLname" runat="server" Text='<%# Bind("surname") %>' meta:resourcekey="lblLnameResource1"></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Label ID="lbleditLname" runat="server" Text='<%# Bind("surname") %>' meta:resourcekey="lbleditLnameResource1"></asp:Label>
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="टोपण नांव " Visible="False" meta:resourcekey="TemplateFieldResource7">
                    <ItemTemplate>
                        <asp:Label ID="lbltopan_name" runat="server" Text='<%# Bind("topan_name") %>' meta:resourcekey="lbltopan_nameResource1"></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Label ID="lbledittopname" runat="server" Text='<%# Bind("topan_name") %>' meta:resourcekey="lbledittopnameResource1"></asp:Label>
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="नांव">
                    <ItemTemplate>
                        <asp:Label ID="name" runat="server" Text='<%# Bind("name") %>' meta:resourcekey="lbltopan_nameResource1"></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Label ID="editname" runat="server" Text='<%# Bind("name") %>' meta:resourcekey="lbltopan_nameResource1"></asp:Label>
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText=" नोटिस बजावल्याची तारीख" SortExpression="PulledDate"
                    meta:resourcekey="TemplateFieldResource8">

                     <HeaderTemplate>
            <asp:CheckBox ID="chkboxheader" AutoPostBack="True" Text="नोटिस बजावल्याची तारीख" ToolTip="सर्वांना समान तारीख भरणे." runat="server" OnCheckedChanged="CheckBox1_CheckedChanged" />
            </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lbldate" runat="server" Text='<%# Bind("sellerdate") %>' meta:resourcekey="lbldateResource1"></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtdate" runat="server" onkeydown = "return false;" Text='<%# Bind("sellerdate") %>'></asp:TextBox>
                        <asp:ImageButton ID="imgdocdate" runat="server" ImageUrl="~/Image/calender.jpg"></asp:ImageButton>
                       
                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtdate"
                            PopupButtonID="imgdocdate" Format="dd/MM/yyyy" CssClass="cal"  >                           
                        </cc1:CalendarExtender>
                           
                           
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource9">
                    <ItemTemplate>
                        <asp:LinkButton ID="linkDelete" runat="server" CommandName="Delete" meta:resourcekey="linkDeleteResource1">नष्ट करा</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <FooterStyle CssClass="gridfooter" />
            <PagerStyle CssClass="gridpager" />
            <SelectedRowStyle CssClass="gridselectdrow" />
            <HeaderStyle CssClass="gridheader" />
            <RowStyle CssClass="gridrow" />
        </asp:GridView>
    </asp:Panel>
       
 <asp:Panel runat="server" ID="Panel3" Visible="true">
       <asp:Button ID="btnuploadnotice" runat="server" CssClass="form_lbl" Enabled="True" onClick="btnuploadnotice_Click" Text="नमुना ९ ची फाईल अपलोड करा" Width="212px" OnClientClick="ShowPopup(); return false;" />

     </asp:Panel>
               <asp:Panel ID="Panel2" runat="server" Visible="false" ScrollBars="Both" CssClass="popupPnl_bhudarna"    BackColor="#EFEFEF">
    
   
                <script type="text/javascript">
                    //start
                    function selectAllmember(Checkbox) {
                        debugger;

                        var GridVwHeaderChckbox = document.getElementById("<%=GridView1.ClientID %>");
                        GridVwHeaderChckbox.rows[0].cells[1].getElementsByTagName("INPUT")[0].checked = false;


                        for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                            if (Checkbox.checked) {
                                if (GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].disabled != true) {
                                    GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = true;
                                    GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].checked = false;

                                }
                            }
                            else {
                                GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;

                            }
                        }
                    }

                    //end

                </script>
    
                 <center> <br /> 
                      <div class="pnl1-child modal-content-no9"><asp:Label ID="lblareano" runat="server" Text="नमुना ९ नोटीस साठी फाईल अपलोड करा." CssClass="form_b_color"></asp:Label></div><br /></center>
                <div>
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BorderWidth="1px"
        CellPadding="0" CellSpacing="1" Font-Names="Sakal Marathi" Font-Size="Medium"
        OnPageIndexChanging="GridView1_PageIndexChanging" 
       
        
        PageSize="5" ShowFooter="True" Style="font-size: small;
        vertical-align: top; width: 100%" TabIndex="12" Width="502px" CssClass="grid_dark">
        <PagerSettings FirstPageText="First" LastPageText="Last" />
        <columns>


            <asp:TemplateField HeaderText="">
                <%--<HeaderTemplate>
                    <%--<asp:CheckBox ID="chkboxheader" onclick="CheckAllEmp(this);" runat="server" Checked="True" AutoPostBack="True" />
                </HeaderTemplate>
                <FooterTemplate>--%>
                 <HeaderTemplate>
                            <asp:CheckBox ID="cbR2" onclick="selectAllmember(this);"   Text="फाईल अपलोड करण्यासाठी नाव निवडा" runat="server" /> 
                             </HeaderTemplate>

                  <ItemTemplate>
                    <asp:CheckBox ID="CheckBox2" Visible="false"  Width="100px" runat="server" Checked="True" />
               <%-- </FooterTemplate>--%>
              
                    <asp:CheckBox ID="CheckBox1" runat="server"  Width="100px"  AutoPostBack="true" OnCheckedChanged="CheckBox1_CheckedChanged" />
                </ItemTemplate>
                 <HeaderStyle Width="5%" CssClass="text-center" />
                <ItemStyle HorizontalAlign="Center" />
            </asp:TemplateField>
 

            
            <asp:TemplateField HeaderText="प्रथम नांव">
                <EditItemTemplate>
                    <asp:TextBox ID="txtFNameR" runat="server" Text='<%# Bind("FNAME") %>' Width="100px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvFNameR" runat="server" ControlToValidate="txtFNameR"
                        ErrorMessage="Enter First Name"></asp:RequiredFieldValidator>
                </EditItemTemplate>
                
                <ItemTemplate>
                    <asp:Label ID="lblPartyFNameR" runat="server" Text='<%# Bind("FNAME") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="वडील/पतीचे नांव">
                <EditItemTemplate>
                    <asp:TextBox ID="txtMiddleNameR" runat="server" Text='<%# Bind("MNAME") %>' Width="100px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvtxtMiddleNameR" runat="server" ControlToValidate="txtMiddleNameR"
                        ErrorMessage="Enter Middle Name"></asp:RequiredFieldValidator>
                </EditItemTemplate>
               
                <ItemTemplate>
                    <asp:Label ID="lblPartyMNameR" runat="server" Text='<%# Bind("MNAME") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="आडनांव">
                <EditItemTemplate>
                    <asp:TextBox ID="txtSurNameR" runat="server" Text='<%# Bind("LNAME") %>' Width="100px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvtxtSurNameR" runat="server" ControlToValidate="txtSurNameR"
                        ErrorMessage="Enter Sur Name"></asp:RequiredFieldValidator>
                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate>
                                        <asp:TextBox ID="txtNewSurNameR" runat="server" Visible="false" onkeypress="IsAlphabet(this,event)" Width="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNewSurNameR" runat="server" 
                                            ControlToValidate="txtNewSurNameR" Enabled="false" ErrorMessage="Enter SurName"></asp:RequiredFieldValidator>
                                    </edititemtemplate>
                </FooterTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblPartyLNameR" runat="server" Text='<%# Bind("LNAME") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>
          
            

        </columns>
        <FooterStyle CssClass="gridfooter" />
        <PagerStyle CssClass="gridpager" />
        <SelectedRowStyle CssClass="gridselectdrow" />
        <HeaderStyle CssClass="gridheader" />
        <RowStyle CssClass="gridrow" />
    </asp:GridView>
                </div>

               <asp:Panel runat="server" ID="pnldocupload" Visible="true">
                    <div class="pnl1-child">
                <asp:Label ID="Label4" runat="server" Font-Bold="true" Text="दस्त अपलोड करणे" visible="true"  CssClass="form_lbl" ></asp:Label>

                <asp:FileUpload ID="fu1" CssClass="form_lbl" runat="server" Width="261px" ToolTip="जी फाइल आपणास अपलोड  करायची आहे ,  ती ब्राउज करण्यासाठी येथे क्लिक करावे."  Enabled="true"/>
                        <asp:Button ID="btnuploadDoc" runat="server" Text="Upload" CssClass="form_lbl" ToolTip="" OnClick="btnuploadDoc_Click"></asp:Button>  
                        
                         <asp:Button ID="btnbackclosemodel" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnbackclosemodel_Click"></asp:Button> 
            </div>
                   
                   </asp:Panel>
                
            
                 
    </asp:Panel>
   <asp:Panel ID="pnlObjection" runat="server">
   
    <div class="row">
       
            <%--<asp:CheckBox ID="CheckBox1" Text="हरकत प्राप्त झाली" runat="server" />--%>
            <asp:RadioButton ID="rbtnNoObjection" runat="server" GroupName="objection" Text="हरकत प्राप्त झाली नाही" AutoPostBack="true" OnCheckedChanged="rbtnNoObjection_CheckedChanged" />
            <asp:RadioButton ID="rbtnObjection" runat="server" GroupName="objection" Text="हरकत प्राप्त झाली" AutoPostBack="true" OnCheckedChanged="rbtnObjection_CheckedChanged"/> 
         <asp:RadioButton ID="rbtnObjNirgat" runat="server" GroupName="objection" Text="हरकत निर्गत झाली" AutoPostBack="true" OnCheckedChanged="rbtnObjNirgat_CheckedChanged" Visible="False" />     
        
    </div>
    <div class="clear">
       
    </div>
    <div class="row">
        <br />
         <asp:Panel ID="pnlObjectiondetails" runat="server" Visible="false">
            <asp:GridView ID="gvPartyDetails" runat="server" AutoGenerateColumns="False" BorderWidth="1px" CellPadding="0" CellSpacing="1" CssClass="grid_dark"
                 Font-Names="Sakal Marathi" Font-Size="Medium" OnRowCancelingEdit="gvPartyDetails_RowCancelingEdit" 
                OnRowCommand="gvPartyDetails_RowCommand"  OnRowDeleting="gvPartyDetails_RowDeleting" 
                OnRowEditing="gvPartyDetails_RowEditing" OnRowUpdating="gvPartyDetails_RowUpdating" PageSize="5" ShowFooter="True" Style="font-size: small;
        vertical-align: top; width: 100%" TabIndex="12" Width="502px">
                <PagerSettings FirstPageText="First" LastPageText="Last" />
                <Columns>
                   
                    <asp:TemplateField HeaderText="प्रथम नांव">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtFnameR" runat="server" Text='<%# Bind("Fname") %>' Width="100px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvFnameR" runat="server" ControlToValidate="txtFnameR" ErrorMessage="Enter First Name"></asp:RequiredFieldValidator>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate>
                                <asp:TextBox ID="txtNewFnameR" runat="server" Visible="false" Width="100px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtNewFnameR" runat="server" ControlToValidate="txtNewFnameR" Enabled="false" ErrorMessage="Enter First Name"></asp:RequiredFieldValidator>
                            </edititemtemplate>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblPartyFnameR" runat="server" Text='<%# Bind("Fname") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="वडील/पतीचे नांव">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtMiddleNameR" runat="server" Text='<%# Bind("Mname") %>' Width="100px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxtMiddleNameR" runat="server" ControlToValidate="txtMiddleNameR" ErrorMessage="Enter Middle Name"></asp:RequiredFieldValidator>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate>
                                <asp:TextBox ID="txtNewMiddleNameR" runat="server" Visible="false" Width="100px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtNewMiddleNameR" runat="server" ControlToValidate="txtNewMiddleNameR" Enabled="false" ErrorMessage="Enter Middle Name"></asp:RequiredFieldValidator>
                            </edititemtemplate>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblPartyMnameR" runat="server" Text='<%# Bind("Mname") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="आडनांव">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtSurNameR" runat="server" Text='<%# Bind("Lname") %>' Width="100px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxtSurNameR" runat="server" ControlToValidate="txtSurNameR" ErrorMessage="Enter Sur Name"></asp:RequiredFieldValidator>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate>
                                <asp:TextBox ID="txtNewSurNameR" runat="server" Visible="false" Width="100px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtNewSurNameR" runat="server" ControlToValidate="txtNewSurNameR" Enabled="false" ErrorMessage="Enter Sur Name"></asp:RequiredFieldValidator>
                            </edititemtemplate>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblPartyLnameR" runat="server" Text='<%# Bind("Lname") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                   
                    <asp:TemplateField HeaderText="दूरध्वनी क्रमांक">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtmobileNoR" runat="server" MaxLength="10" MinLength="10" Text='<%# Eval("mobileNo") %>' Width="50px"></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="rfvtxtmobileNoR" runat="server" ControlToValidate="txtmobileNoR" ErrorMessage="Enter Mobile Number "></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate>
                            </edititemtemplate>
                            <asp:TextBox ID="txtNewmobileNoR" runat="server" MaxLength="10" MinLength="10" Visible="false" Width="70px" onkeypress="IsDigit(this,event)"></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="rfvtxtNewmobileNoR" runat="server" ControlToValidate="txtNewmobileNoR" Enabled="false" ErrorMessage="Enter PIN"></asp:RequiredFieldValidator>--%>
                            <br />
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblmobileNoR" runat="server" Text='<%# Bind("MobileNo") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                   
                     <asp:TemplateField HeaderText=" हरकत आल्याची तारीख " >
                    <ItemTemplate>
                        <asp:Label ID="lbldate" runat="server" Text='<%# Bind("objectiondate") %>' meta:resourcekey="lbldateResource1"></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtObjectiondate" Width="100px" runat="server" onkeydown = "return false;" Text='<%# Bind("objectiondate") %>'></asp:TextBox>
                        <asp:ImageButton ID="imgdocdate" runat="server" ImageUrl="~/Image/calender.jpg"></asp:ImageButton>
                       
                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtObjectiondate"
                            PopupButtonID="imgdocdate" Format="dd/MM/yyyy" CssClass="cal"  >                           
                        </cc1:CalendarExtender>
                           
                           
                    </EditItemTemplate>

                          <FooterTemplate>
                            <edititemtemplate>
                            </edititemtemplate>
                             <asp:TextBox ID="txtnewObjectiondate" Width="100px" Visible="false" runat="server" onkeydown = "return false;" Text='<%# Bind("objectiondate") %>'></asp:TextBox>
                        <asp:ImageButton ID="imgdocdate" Visible="false"  runat="server" ImageUrl="~/Image/calender.jpg"></asp:ImageButton>
                       
                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtnewObjectiondate"
                            PopupButtonID="imgdocdate" Format="dd/MM/yyyy" CssClass="cal"  >                           
                        </cc1:CalendarExtender>       <br />
                        </FooterTemplate>

                </asp:TemplateField>
                    <asp:TemplateField ShowHeader="False">
                        <EditItemTemplate>
                            <asp:LinkButton ID="LinkButton8" runat="server" CausesValidation="False" CommandName="Update" Text="Update" Width="40px"></asp:LinkButton>
                            <asp:LinkButton ID="LinkButton6" runat="server" CausesValidation="False" CommandName="Cancel" Text="रद्द करा" Width="60px"></asp:LinkButton>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:LinkButton ID="LinkButton7" runat="server" CausesValidation="False" CommandName="नविन" Text="नविन" Width="70px"></asp:LinkButton>
                            <asp:LinkButton ID="cancel" runat="server" CausesValidation="False" CommandName="रद्द करा" Text="रद्द करा" Width="70px"></asp:LinkButton>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="LinkButton9" runat="server" CausesValidation="False" CommandName="Edit" Text="संपादन करा" Visible="False" Width="88px"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField CancelText="रद्द करा" DeleteText="नष्ट करा" EditText="संपादन करा" SelectText="निवडा" ShowDeleteButton="True" ShowHeader="True" UpdateText="संपादन करा" Visible="False" />
                </Columns>
                <FooterStyle CssClass="gridfooter" />
                <PagerStyle CssClass="gridpager" />
                <SelectedRowStyle CssClass="gridselectdrow" />
                <HeaderStyle CssClass="gridheader" />
                <RowStyle CssClass="gridrow" />
            </asp:GridView>
        </asp:Panel>
        <br />
    </div>
    <div class="row">
        <div class="column_s_wid10">
            <asp:Label ID="Label2" runat="server" Text="हरकत अर्जाचा संक्षिप्त तपशील" CssClass="form_lbl" meta:resourcekey="Label2Resource1" ></asp:Label>
        <asp:Label ID="Label22" runat="server" Text="*" CssClass="form_lbl" ForeColor="Red"></asp:Label></div>
        <div class="column_popup">
           
            <asp:TextBox ID="txtremark" runat="server" TextMode="MultiLine" TabIndex="3" CssClass="form_lbl"
                Height="96px" Width="956px" meta:resourcekey="txtremarkResource1"></asp:TextBox>
                   
                </div>
    </div>


      <div class="clear">
       
    </div>
        <br />

    
          <asp:Panel runat="server" ID="pnlRepo6A" Visible="false" ScrollBars="Auto" Height="300px">
                <asp:Label ID="lblRepo6A" runat="server" CssClass="form_lbl"></asp:Label>
            </asp:Panel>
    </asp:Panel>
      <div class="clear">
       
    </div>
            <asp:Panel runat="server" ID="pnlObjDoc" Visible="false">

                <div class="row">
                    <asp:Label ID="lblObjDoc" runat="server" CssClass="form_lbl" Font-Bold="True" Font-Size="Large" Text="हरकती संबदित दस्तावेज अपलोड करा "></asp:Label>
                </div>
                <br />
                <div class="row">
                    <asp:Label ID="lblmsg" runat="server" CssClass="form_lbl" Font-Bold="True" Font-Size="Large"></asp:Label>&nbsp;&nbsp;&nbsp;

              <%--  <asp:Label ID="Label6" runat="server" CssClass="form_lbl" Text="फेरफार क्रमांक "></asp:Label>&nbsp;&nbsp;&nbsp;
            <asp:DropDownList ID="ddlmut_no" runat="server" CssClass="form_lbl" OnSelectedIndexChanged="ddlmut_no_SelectedIndexChanged" AutoPostBack="True">
            </asp:DropDownList>&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%>
                    <asp:FileUpload ID="fuObjDoc" CssClass="form_lbl" runat="server" Width="236px" />&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
          <asp:Button ID="btnUploadObjDoc" runat="server" CssClass="form_lbl" Text="Upload" OnClick="btnUploadObjDoc_Click" Height="52px" />
                </div>
            </asp:Panel>
             <div class="clear">
       
    </div>
                  <br />
            <div class="row">
                <asp:GridView ID="grd1" runat="server" CssClass="grid" AutoGenerateColumns="False" OnSelectedIndexChanged="grd1_SelectedIndexChanged" DataKeyNames="file_name" OnRowDeleting="grd1_RowDeleting"><%--OnRowCommand="grd1_RowCommand" --%>
                    <Columns>
                        <asp:TemplateField HeaderText="निवडा" meta:resourcekey="TemplateFieldResource1">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkObjDoc" runat="server" AutoPostBack="True" OnCheckedChanged="chkObjDoc_CheckedChanged"
                                    onclick="CheckOne(this)" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource12">

                            <ItemTemplate>
                                <asp:Label ID="lbldistcode" runat="server" Text='<%# Eval("dist_code") %>' CssClass="form_lbl"
                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource12">
                            <ItemTemplate>
                                <asp:Label ID="lbltalukacode" runat="server" Text='<%# Eval("taluka_code") %>' CssClass="form_lbl"
                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False" meta:resourcekey="TemplateFieldResource12">
                            <ItemTemplate>
                                <asp:Label ID="lblccode" runat="server" Text='<%# Eval("ccode") %>' CssClass="form_lbl"
                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="फेरफार क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblmutno" runat="server" Text='<%# Eval("mut_no") %>' CssClass="form_lbl"
                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Document">
                            <ItemTemplate>
                                <asp:Label ID="lblfilename" runat="server" Text='<%# Eval("file_name") %>' CssClass="form_lbl"
                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="अधिकाऱ्याचे पदनाम">
                            <ItemTemplate>
                                <asp:Label ID="lbluserType" runat="server" Text='<%# Eval("user_type") %>' CssClass="form_lbl"
                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:CommandField SelectText="Remove" runat="server" ShowDeleteButton="True" />
                      
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" BackColor="#FF80FF" BorderColor="#400000" />
                    <HeaderStyle CssClass="gridheader1" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
            </div>
  <div class="row" style="display: none">
        <asp:Label ID="Labe31" runat="server" Text="बजावलेली शेवटची दिनांक :-" CssClass="form_lbl_B"
            meta:resourcekey="Labe31Resource1"></asp:Label>
        <asp:Label ID="lbllastdate" runat="server" CssClass="form_lbl_B" ForeColor="Navy"
            meta:resourcekey="lbllastdateResource1"></asp:Label>
        <br />
        <asp:TextBox ID="txtdeal" runat="server" TextMode="MultiLine" Visible="false"></asp:TextBox><br />
        <br />
    </div>
 
             <asp:HiddenField ID="hfvillagecode" runat="server" />
    
    <asp:HiddenField ID="hfvillagename" runat="server" />
    <asp:HiddenField ID="hfmuationnumber" runat="server" />
    
    <asp:HiddenField ID="hfpin" runat="server" />
    <asp:HiddenField ID="hfpin1" runat="server" />
    <asp:HiddenField ID="hfpin2" runat="server" />
    <asp:HiddenField ID="hfpin3" runat="server" />
    <asp:HiddenField ID="hfpin4" runat="server" />
    <asp:HiddenField ID="hfpin5" runat="server" />
    <asp:HiddenField ID="hfpin6" runat="server" />
    <asp:HiddenField ID="hfpin7" runat="server" />
    <asp:HiddenField ID="hfpin8" runat="server" />
    <asp:HiddenField ID="hfSignature" runat="server" />
    <asp:HiddenField ID="hfOkfinalsv" runat="server" />
    <asp:HiddenField ID="hfCancel" runat="server" />

             </ContentTemplate>
    <Triggers>
             
            <asp:PostBackTrigger ControlID="btnuploadDoc" />

          <asp:PostBackTrigger ControlID="btnUploadObjDoc" />
           
        </Triggers>
    </asp:UpdatePanel>


     <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
                    <ProgressTemplate>                                               
                   <div id="blur" >
               
                         <asp:Panel ID="PanelProgress" runat="server" CssClass="PanelPopUp" Style="left: 42%;  position: absolute; top: 35%" Width="300" Height="100">
                             <br />
                                         <img src="Image/process.gif"   width="200px" height="300px"/>
                         <br />
                         <br />
                        <br />
                        
                    </asp:Panel> 
                       </div>                          
                    </ProgressTemplate>
                </asp:UpdateProgress> 
   
</asp:Content>
