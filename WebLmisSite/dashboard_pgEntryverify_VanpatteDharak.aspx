<%@ Page   Language="C#" MasterPageFile="~/SDOMaster.master" AutoEventWireup="true" CodeFile="dashboard_pgEntryverify_VanpatteDharak.aspx.cs" Inherits="dashboard_pgEntryverify_VanpatteDharak"
    
    MaintainScrollPositionOnPostback="true" Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."    Culture="auto" meta:resourcekey="PageResource1" UICulture="auto" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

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

    </script>


    <div class="row">
        <div class="col-md-12">
            <center>
                <asp:Label ID="Label1" Style="padding-bottom: 5px;" runat="server" CssClass="lbl1" Font-Bold="True" Font-Size="Large" Visible="False" ForeColor="Yellow"></asp:Label>
            </centre> 
        </div>
    </div>
   <br />

    <div class="row">
        <div class="col-md-12">
            <center>
                <asp:Label ID="lblmsg" runat="server" CssClass="lbl1 alert-info" Font-Bold="True" Font-Size="Large" Visible="False"></asp:Label>
            </centre> 
        </div>
    </div>
      <br />

    <div class="row">

        <div class="col-md-2">
            <asp:Label ID="lblVillage" runat="server" Text="गाव निवडा :" Font-Bold="true" CssClass="lbl1 primary alert" ></asp:Label>

        </div>


        <div class="col-md-2">
            <asp:DropDownList ID="ddlVillage" Height="25px" runat="server" OnSelectedIndexChanged="ddltaluka_SelectedIndexChanged" CssClass="dropdown btn-primary" AutoPostBack="true"></asp:DropDownList>
        </div>
        <div class="col-2">
            <div> &nbsp;</div>

        </div>
         <div class="col-md-2"> 
             <asp:RadioButton ID="radio_approved" runat="server" Text="मंजूर अर्ज" CssClass="custom-radio"  Visible="true" GroupName="Artj" OnCheckedChanged="radio_arj_checkchanged" AutoPostBack="true" />
        </div>
 
        <div class="col-md-2">
           
             <asp:RadioButton ID="radio_rejected" runat="server" Text="प्रलंबित अर्ज" CssClass="custom-radio"  Visible="true" GroupName="Artj" OnCheckedChanged="radio_arj_checkchanged" AutoPostBack="true"/>
        </div>
        
        <div class="col-md-2">
            <asp:RadioButton ID="rad_rejected" runat="server" Enabled="true" CssClass="custom-radio" Text="ना मंजूर अर्ज" Visible="true" GroupName="Artj" OnCheckedChanged="radio_arj_checkchanged" AutoPostBack="true" />
        </div>
       

     <%--   <div class="column_10">
             <asp:Button ID="Button1" runat="server" Text="अर्ज पहा" Visible="true" OnClick="btnpending_appln_click" />
        </div>--%>
    </div>
    <br /> 
    <div class="clear_br"><br /></div>
     <div class="row">
         <center>
             <div class="col-md-12">

                 <asp:Label ID="lblmessage" runat="server" CssClass="lbl1 alert-info" Font-Bold="True" Font-Size="Large" Visible="False"></asp:Label>
             </div>

     
            
        </center>
         </div>
    
   
     
    <div class="row">
        <div class="col-md-12">
            <asp:GridView ID="vanpatte_applications" runat="server" AutoGenerateColumns="False" CssClass="grid grdtbl" ShowFooter="True" AllowPaging="True" Height="30%" CellPadding="4"
               BorderWidth="1px"  OnSelectedIndexChanging="vanpatte_applications_SelectedIndexChanging" OnPageIndexChanging="vanpatte_applications_PageIndexChanging"
                meta:resourcekey="vanpatte_applicationsResource1">

                <Columns>

                    <asp:TemplateField HeaderText="गाव" Visible="false" meta:resourcekey="TemplateFieldResource3">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtccode" runat="server" Text='<%# Bind("ccode") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblccode" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                        </FooterTemplate>

                        <ItemTemplate>
                            <asp:Label ID="lblNewccode" runat="server" Text='<%# Bind("ccode") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="निवडा" HeaderStyle-Width="2%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle" meta:resourcekey="TemplateFieldResource4">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkappln_no" runat="server" AutoPostBack="true" onclick="CheckOne(this)" OnCheckedChanged="aaplnno_CheckedChanged" />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>


                    <asp:TemplateField HeaderText="गाव " HeaderStyle-Width="2%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle" meta:resourcekey="TemplateFieldResource5">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtVillagename" runat="server" Text='<%# Bind("village_name") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblvillagename" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                        </FooterTemplate>

                        <ItemTemplate>
                            <asp:Label ID="txtNewvillage_name" runat="server" Text='<%# Bind("village_name") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="अर्ज  क्र." HeaderStyle-Width="5.2%" meta:resourcekey="TemplateFieldResource6">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtapplidappln" runat="server" Text='<%# Bind("application_id") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblapplidappln" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                        </FooterTemplate>

                        <ItemTemplate>
                            <asp:Label ID="txtNewapplidappln" runat="server" Text='<%# Bind("application_id") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>


                    <asp:TemplateField HeaderText="अर्ज दिनांक" HeaderStyle-Width="4.6%" meta:resourcekey="TemplateFieldResource7">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtapplndteappln" runat="server" Text='<%# Bind("application_date") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblapplndteappln" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                        </FooterTemplate>

                        <ItemTemplate>
                            <asp:Label ID="lblNewapplndteappln" runat="server" Text='<%# Bind("application_date") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                    <%-- new added--%>

                    <asp:TemplateField HeaderText="SDO प्रमाणीकरण" Visible="true" HeaderStyle-Width="3.6%" meta:resourcekey="TemplateFieldResource8">
                        <EditItemTemplate>
                            <%--  <asp:DropDownList ID="Edit_drp_mut_type" runat="server" CssClass="form_drp"  />--%>
                            <asp:Label ID="Edit_lblsdoflag" runat="server" Text='<%# Bind("SDO_flag") %>'></asp:Label>
                            <%--  <asp:RequiredFieldValidator ID="rfvtxtMiddleNameS" runat="server" ControlToValidate="txtMiddleNameS"
                                ErrorMessage="वडील/पतीचे नाव टाका"></asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>


                        <FooterTemplate>

                            <asp:DropDownList ID="Footer_drp_mut_type" runat="server" CssClass="form_drp" AutoPostBack="true" Visible="false" />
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


                    <asp:TemplateField HeaderText="SDO प्रमाणीकरण दिनांक." Visible="true" HeaderStyle-Width="8.6%" meta:resourcekey="TemplateFieldResource9">
                        <EditItemTemplate>

                            <asp:Label ID="lblsdoflagdt" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>

                            <asp:TextBox ID="edittxtsdoflagdt" runat="server" Text='<%# Bind("sdoflagdate") %>' CssClass="form_txt" MaxLength="50" Visible="false"></asp:TextBox>

                        </FooterTemplate>

                        <ItemTemplate>
                            <asp:Label ID="txtNewsdoflagdt" runat="server" Text='<%# Bind("sdoflagdate") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText=" संबंधित अधिकारी" Visible="true" HeaderStyle-Width="6.6%" meta:resourcekey="TemplateFieldResource10">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtsevarthid" runat="server" Text='<%# Bind("sevarthid") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblsevarthid" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                        </FooterTemplate>

                        <ItemTemplate>
                            <asp:Label ID="txtNewsevarthid" runat="server" Text='<%# Bind("sevarthid") %>'></asp:Label>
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
    </div>


    
    <div class="row">
        <div class="col-md-12">

            <asp:GridView ID="grid_approved" runat="server" Visible="false" AutoGenerateColumns="False" CssClass="grid grdtbls" ShowFooter="True" AllowPaging="True" Height="30%"
                OnSelectedIndexChanging="vanpatte_applications_SelectedIndexChanging" CellPadding="4">

                <Columns>

                    <asp:TemplateField HeaderText="गाव" Visible="false">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtccode" runat="server" Text='<%# Bind("ccode") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblccode" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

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


                    <asp:TemplateField HeaderText="गाव " HeaderStyle-Width="2%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtVillagename" runat="server" Text='<%# Bind("village_name") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblvillagename" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                        </FooterTemplate>

                        <ItemTemplate>
                            <asp:Label ID="txtNewvillage_name" runat="server" Text='<%# Bind("village_name") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="अर्ज  क्र." HeaderStyle-Width="5.2%">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtapplidappln" runat="server" Text='<%# Bind("application_id") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblapplidappln" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                        </FooterTemplate>

                        <ItemTemplate>
                            <asp:Label ID="txtNewapplidappln" runat="server" Text='<%# Bind("application_id") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>


                    <asp:TemplateField HeaderText="अर्ज दिनांक" HeaderStyle-Width="4.6%">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtapplndteappln" runat="server" Text='<%# Bind("application_date") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblapplndteappln" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                        </FooterTemplate>

                        <ItemTemplate>
                            <asp:Label ID="lblNewapplndteappln" runat="server" Text='<%# Bind("application_date") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                    <%-- new added--%>

                    <asp:TemplateField HeaderText=" संबंधित अधिकारी" Visible="true" HeaderStyle-Width="6.6%">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtsevarthid" runat="server" Text='<%# Bind("sevarthid") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblsevarthid" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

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

                            <asp:DropDownList ID="Footer_drp_mut_type" runat="server" CssClass="form_drp" AutoPostBack="true" Visible="false" />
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

                            <asp:Label ID="lblsdoflagdt" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>

                            <asp:TextBox ID="edittxtsdoflagdt" runat="server" Text='<%# Bind("sdoflagdate") %>' CssClass="form_txt" MaxLength="50" Visible="false"></asp:TextBox>

                        </FooterTemplate>

                        <ItemTemplate>
                            <asp:Label ID="txtNewsdoflagdt" runat="server" Text='<%# Bind("sdoflagdate") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="SDO प्रमाणीकरण दिनांक." Visible="true" HeaderStyle-Width="8.6%">
                        <EditItemTemplate>

                            <asp:Label ID="lblsdoflagdt" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>

                            <asp:TextBox ID="edittxtsdoflagdt" runat="server" Text='<%# Bind("sdoflagdate") %>' CssClass="form_txt" MaxLength="50" Visible="false"></asp:TextBox>

                        </FooterTemplate>

                        <ItemTemplate>
                            <asp:Label ID="txtNewsdoflagdt" runat="server" Text='<%# Bind("sdoflagdate") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText=" प्रमाणीकरण अधिकारी" Visible="true" HeaderStyle-Width="6.6%">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtapprovedby" runat="server" Text='<%# Bind("approved_by") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                        </EditItemTemplate>
                        <FooterTemplate>
                            <edititemtemplate></edititemtemplate>
                            <asp:Label ID="lblsevarthid2" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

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
    </div>
    <br />
     
       <div class="row">
              &nbsp;  
           <div class="col-md-12">
               <asp:GridView ID="grdVanpattedhark_nond" runat="server" AutoGenerateColumns="False" CssClass="grid grdtbl" ShowFooter="True" AllowPaging="True" Height="30%"
                   OnSelectedIndexChanging="grdVanpattedhark_nond_SelectedIndexChanging" OnPageIndexChanging="grdVanpattedhark_nond_PageIndexChanging" CellPadding="4">

                   <Columns>

                       <asp:TemplateField HeaderText="गाव" Visible="false">
                           <EditItemTemplate>
                               <asp:TextBox ID="txtccode" runat="server" Text='<%# Bind("ccode") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="lblccode" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="lblNewccode" runat="server" Text='<%# Bind("ccode") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>
                       <asp:TemplateField HeaderText="निवडा" HeaderStyle-Width="2%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                           <ItemTemplate>
                               <asp:CheckBox ID="chksurvey_no" runat="server" AutoPostBack="true" onclick="CheckOne(this)" OnCheckedChanged="chksurvey_no_CheckedChanged" />
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>


                       <asp:TemplateField HeaderText="गाव " HeaderStyle-Width="9%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                           <EditItemTemplate>
                               <asp:TextBox ID="txtVillagename" runat="server" Text='<%# Bind("village_name") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="lblvillagename" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="txtNewvillage_name" runat="server" Text='<%# Bind("village_name") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>

                       <asp:TemplateField HeaderText="सर्व्हे/गट क्र." HeaderStyle-Width="5.2%">
                           <EditItemTemplate>
                               <asp:TextBox ID="txtsurveyNo" runat="server" Text='<%# Bind("Conc_survey_no") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="lblsurveyNo" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="txtNewsurveyNo" runat="server" Text='<%# Bind("Conc_survey_no") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>


                       <asp:TemplateField HeaderText="फेरफार क्र." HeaderStyle-Width="4.6%">
                           <EditItemTemplate>
                               <asp:TextBox ID="txtmutation_no" runat="server" Text='<%# Bind("mutation_no") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="lblmutation_no" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="lblNewmutation_no" runat="server" Text='<%# Bind("mutation_no") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>

                       <%-- new added--%>

                       <asp:TemplateField HeaderText="इतर अधिकाराचा प्रकार" Visible="false">
                           <EditItemTemplate>
                               <%--  <asp:DropDownList ID="Edit_drp_mut_type" runat="server" CssClass="form_drp"  />--%>
                               <asp:Label ID="Edit_lbp_mut_type" runat="server" Text='<%# Bind("Mut_type_name") %>'></asp:Label>
                               <%--  <asp:RequiredFieldValidator ID="rfvtxtMiddleNameS" runat="server" ControlToValidate="txtMiddleNameS"
                                ErrorMessage="वडील/पतीचे नाव टाका"></asp:RequiredFieldValidator>--%>
                           </EditItemTemplate>


                           <FooterTemplate>

                               <asp:DropDownList ID="Footer_drp_mut_type" runat="server" CssClass="form_drp" AutoPostBack="true" Visible="false" />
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
                               <asp:TextBox ID="txtoldmutation_no" runat="server" Text='<%# Bind("oldmutation_no") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="lbloldmutation_no" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="txtNewoldmutation_no" runat="server" Text='<%# Bind("oldmutation_no") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>

                       <asp:TemplateField HeaderText="इतर खाता क्र." Visible="false">
                           <EditItemTemplate>
                               <asp:TextBox ID="txtoright_khata_no" runat="server" Text='<%# Bind("khata_no") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="lbloright_khata_no" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="txtNeworight_khata_no" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>



                       <asp:TemplateField HeaderText="सर्व्हे/गट क्र." Visible="false">
                           <EditItemTemplate>
                               <asp:TextBox ID="txtNewpin" runat="server" Text='<%# Bind("pin") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="lblpin" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="lblpin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>

                       <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                           <%--  <EditItemTemplate>
                            <asp:TextBox ID="txtpin1" runat="server" Text='<%# Bind("pin1") %>' CssClass="form_txt"  MaxLength="50"></asp:TextBox>
                            
                        </EditItemTemplate>--%>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="lblpin1" runat="server" Visible="false" CssClass="form_lbl" MaxLength="50"></asp:Label>
                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="lblNewpin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>

                       <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                           <EditItemTemplate>
                               <asp:TextBox ID="txtpin2" runat="server" Text='<%# Bind("pin2") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="lblpin2" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="lblNewpin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>


                       <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                           <EditItemTemplate>
                               <asp:TextBox ID="txtpin3" runat="server" Text='<%# Bind("pin3") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="lblpin3" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="lblNewpin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>


                       <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                           <EditItemTemplate>
                               <asp:TextBox ID="Textpin4" runat="server" Text='<%# Bind("pin4") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="Labelpin4" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="lblnewpin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>


                       <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                           <EditItemTemplate>
                               <asp:TextBox ID="TextBoxpin5" runat="server" Text='<%# Bind("pin5") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="Labelpin5" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="lblnewpin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>


                       <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                           <EditItemTemplate>
                               <asp:TextBox ID="TextBoxpin6" runat="server" Text='<%# Bind("pin6") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="Labelpin6" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="lblnewpin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>


                       <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                           <EditItemTemplate>
                               <asp:TextBox ID="TextBoxpin7" runat="server" Text='<%# Bind("pin7") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="Labelpin7" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="lblnewpin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>

                       <asp:TemplateField HeaderText="सब सर्व्हे/गट क्र." Visible="false">
                           <EditItemTemplate>
                               <asp:Label ID="TextBoxpin8" runat="server" Text='<%# Bind("pin8") %>' CssClass="form_txt" MaxLength="50"></asp:Label>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="Labelpin8" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="lblnewpin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>




                       <asp:TemplateField HeaderText="इतर हक्कात वनपट्टे धारकाबाबाद असलेली नोंद" HeaderStyle-Width="12%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                           <EditItemTemplate>
                               <asp:TextBox ID="TextBoxtenantname" runat="server" Text='<%# Bind("tenantname") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="Labeltenantname" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="TextBoxnewtenantname" runat="server" Text='<%# Bind("tenantname") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>


                       <asp:TemplateField HeaderText="तलाठ्याकडून प्राप्त वनपट्टेधारक वारस नोंदीसाठी मूळ वनपट्टे धारकाचे नाव " HeaderStyle-Width="12%" HeaderStyle-Height="30%" HeaderStyle-VerticalAlign="Middle">
                           <EditItemTemplate>
                               <asp:TextBox ID="edtTextBoxtenantname" runat="server" Text='<%# Bind("waras_fname")+" "+ Bind("waras_mname") +" "+  Bind("waras_lname") %> ' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:Label ID="Labeltenantname" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:Label>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="ftrTextBoxnewtenantname" runat="server" Text='<%# Bind("fullname")%> '></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>


                       <%--   <asp:TemplateField HeaderText=" " HeaderStyle-Width="3.5%">
                        
                          
                      
                        <ItemTemplate>

                            <asp:LinkButton id="lnk_view712" runat="server" Enabled="false" Visible="true" Text="७/१२ पहा" OnClick="btn_view712_click"></asp:LinkButton>

                        </ItemTemplate>
                         <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>--%>

                       <asp:TemplateField HeaderText="७/१२ पाहणे." HeaderStyle-Width="4.8%">
                           <ItemTemplate>
                               <asp:LinkButton ID="lnkselect" runat="server" CommandName="Select" Enabled="false"
                                   CssClass="form_lbl" Text="७/१२ पहा."></asp:LinkButton>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>

                       <asp:TemplateField HeaderText="पहिले नाव" Visible="false">
                           <EditItemTemplate>
                               <asp:TextBox ID="txtfname" runat="server" Text='<%# Bind("waras_fname") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:TextBox ID="waras_footertxtNewFirstNameS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>

                           </FooterTemplate>

                           <ItemTemplate>
                               <asp:Label ID="lblfname" runat="server" Text='<%# Bind("waras_fname") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle HorizontalAlign="Center" />
                       </asp:TemplateField>
                       <asp:TemplateField HeaderText="मधले नाव" Visible="false">
                           <EditItemTemplate>
                               <asp:TextBox ID="waras_footertxtmname" runat="server" Text='<%# Bind("waras_mname") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>
                               <%--  <asp:RequiredFieldValidator ID="rfvtxtMiddleNameS" runat="server" ControlToValidate="txtMiddleNameS"
                                ErrorMessage="वडील/पतीचे नाव टाका"></asp:RequiredFieldValidator>--%>
                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:TextBox ID="waras_footertxtMiddleNameS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="rfvtxtNewMiddleNameS" runat="server" ControlToValidate="txtNewMiddleNameS"
                                Enabled="false" ErrorMessage="वडील/पतीचे नाव टाका"></asp:RequiredFieldValidator>--%>
                           </FooterTemplate>
                           <ItemTemplate>
                               <asp:Label ID="lblmname" runat="server" Text='<%# Bind("waras_mname") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                       </asp:TemplateField>
                       <asp:TemplateField HeaderText="आडनाव" Visible="false">
                           <EditItemTemplate>
                               <asp:TextBox ID="txtlname" runat="server" Text='<%# Bind("waras_lname") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>
                               <%--<asp:RequiredFieldValidator ID="rfvtxtSurNameS" runat="server" ControlToValidate="txtSurNameS"
                                ErrorMessage="आडनाव टाका"></asp:RequiredFieldValidator>--%>
                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:TextBox ID="waras_footertxtNewSurNameS" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="rfvtxtNewSurNameS" runat="server" ControlToValidate="txtNewSurNameS"
                                Enabled="false" ErrorMessage="आडनाव टाका"></asp:RequiredFieldValidator>--%>
                           </FooterTemplate>
                           <ItemTemplate>
                               <asp:Label ID="lbllastameb" runat="server" Text='<%# Bind("waras_lname") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                       </asp:TemplateField>

                       <asp:TemplateField HeaderText="टोपण नाव" Visible="false">
                           <EditItemTemplate>
                               <asp:TextBox ID="txttopnaname" runat="server" Text='<%# Bind("waras_topanname") %>' CssClass="form_txt" MaxLength="50"></asp:TextBox>
                               <%--  <asp:RequiredFieldValidator ID="rfvtxtMiddleNameS" runat="server" ControlToValidate="txtMiddleNameS"
                                ErrorMessage="वडील/पतीचे नाव टाका"></asp:RequiredFieldValidator>--%>
                           </EditItemTemplate>
                           <FooterTemplate>
                               <edititemtemplate></edititemtemplate>
                               <asp:TextBox ID="waras_footertxtNewTopanname" runat="server" Visible="false" CssClass="form_txt" MaxLength="50"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="rfvtxtNewSurNameS" runat="server" ControlToValidate="txtNewSurNameS"
                                Enabled="false" ErrorMessage="आडनाव टाका"></asp:RequiredFieldValidator>--%>
                           </FooterTemplate>
                           <ItemTemplate>
                               <asp:Label ID="lbltopanname" runat="server" Text='<%# Bind("waras_topanname") %>'></asp:Label>
                           </ItemTemplate>
                           <ItemStyle Font-Names="Sakal Marathi" HorizontalAlign="Center" />
                       </asp:TemplateField>



                       <asp:TemplateField ShowHeader="False" Visible="false">
                           <EditItemTemplate>
                               <asp:LinkButton ID="LinkButton5" runat="server" CausesValidation="False" CommandName="Update"
                                   Text="सुधारणा" Width="40px"></asp:LinkButton>
                               <asp:LinkButton ID="LinkButton6" runat="server" CausesValidation="False" CommandName="Cancel"
                                   Text="रद्द करा" Width="72px"></asp:LinkButton>
                           </EditItemTemplate>
                           <FooterTemplate>
                               <asp:LinkButton ID="LinkButton7" runat="server" CausesValidation="False" CommandName="New"
                                   Text="नवीन" Width="70px"></asp:LinkButton>
                           </FooterTemplate>
                           <ItemTemplate>
                               <asp:LinkButton ID="LinkButton8" runat="server" CausesValidation="False" CommandName="Edit"
                                   Text="संपादन" Width="40px"></asp:LinkButton>
                           </ItemTemplate>
                       </asp:TemplateField>




                   </Columns>

                   <SelectedRowStyle CssClass="gridselectdrow" />
                   <HeaderStyle CssClass="gridheader" />
                   <RowStyle CssClass="gridrow" />
               </asp:GridView>
           </div> </div>

    <br />
     
    <div class="row">

        <div class="col-md-2">
            <asp:button id="btnviewdoc" runat="server" text="अपलोड केलेले दस्तावेज पहा" enabled="false" onclick="itembtnviewdoc_click" visible="false" />
        </div>

    
       
          
            <div class="col-md-5 text-lg-right" >
                <asp:Label ID="lblDocuments" CssClass="form_lbl_med" Text="वनपट्टे धारकांचे मूळ वनपट्टा प्रमाणपत्र दस्तावेज अपलोड करा." Width="400pt" runat="server" Enabled="False" Visible="False"></asp:Label>
            </div>
          
      
            <div class="col-md-2">
                <asp:FileUpload ID="fileupload" CssClass="form_lbl" runat="server" Enabled="false" Visible="false" />
            </div>
            <div class="col-md-2">
                <asp:Button ID="btnupload_file" runat="server" Text="दस्तावेज अपलोड करा" Enabled="false" OnClick="btnupload_file_Click" Visible="false" />
            </div>
            
   
    </div>
     
      <br />
    <div class="row">

        <div class="col-12">

            <asp:CheckBox ID="chkdocview" runat="server" CssClass="text-primary font-weight-bold form-check" Visible="false" OnCheckedChanged="chkdocview_checkedchanged" AutoPostBack="true" Text=" मूळ वनपट्टेधारक प्रमाणपत्र व अर्जासोबत जोडलेले वनपट्टेधारक प्रमाणपत्र याबाबत पडताळणी केली ." />
        </div>


    </div> 
    <div class="row"><div class="col-md-10"></div></div>
    <div class="row">

        <div class="col-md-8"></div>
         <div class="col-md-2">
                <asp:Button ID="btnsanctionapplication" runat="server" Text="मंजूर करा " Enabled="true" OnClick="itembtnsanctionapplicationclick" Visible="false" />
        </div>

        
        <div class="col-md-2">
                <asp:Button ID="btnrejectapplication" runat="server"   BackColor="Gray" BorderColor="Black" ForeColor="Black" Text="नामंजूर करा " Enabled="true" OnClick="btnsavereject_click" Visible="false" />
        </div>
    </div>
    <br />
   <%-- <div class="row">
        <div class="column_10">
            <asp:Label ID="lblrejectappln" Text="अर्ज नामंजूर करण्यासाठी नोट नोंदवा " runat="server" Visible="false"></asp:Label>
        </div>
         <div class="column_10">
               <asp:TextBox ID="txtrejectnote" Text="  " runat="server"  Visible="false"></asp:TextBox>
        </div>
        
        <div class="column_10">
                <asp:Button ID="btnsavereject" runat="server" ToolTip="नामंजूर अर्ज नोंद साठवा" Text="" Enabled="true" OnClick="btnsavereject_click" Visible="false" />
        </div>

    </div>
        --%>
</asp:Content>


