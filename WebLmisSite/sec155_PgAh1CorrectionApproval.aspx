<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_PgAh1CorrectionApproval.aspx.cs" Inherits="PgAh1CorrectionApproval" Title="Untitled Page" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    

<div class="clear_br"></div> 

   
            <br />

     <div class="row">
                <div class="col-md-4">
                </div>
       <div class="clear_br"></div>
    <div style="background-color:aqua";  >

  <h3 >टीप : सदर  फेरफाराचा  फेरफार रजिस्टर  पाहण्यासाठी , सामान्य फेरफारातील "अपूर्ण फेरफाराची माहिती भरा" या पर्यायातून फेरफार क्रमांक निवडून "फेरफाराचा संपूर्ण तपशील पहा" या बटणावर क्लिक करावे . फेरफाराची माहिती तपासून बघावी . फेरफरची अतिरिक्त माहिती भरायची असल्यास ती भरून माहिती साठवा करावे . "फेरफार रजिस्टर" या बटणावर क्लिक करून फेरफार रजिस्टर पहावे . </h3>
 
</div>
            
            </div>
            <br />
    <div class="clear_br"></div> 

    <div class="row">
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lblMutno" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="Label2" runat="server" CssClass="form_lbl" Text="फेरफार  क्रमांक"></asp:Label> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                       
                            <asp:Label ID="lblMutNoDisp" runat="server" Text=""></asp:Label>
                            <br />
                            
                        </div>
    <div class="column" align="left">
                            <asp:Label ID="Label104" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblOrderNo" runat="server" CssClass="form_lbl" Text="आदेश क्रमांक"></asp:Label>
                        </div>
                        <div class="inner_column1">
                            <asp:TextBox ID="txtOrderNo" runat="server" CssClass="form_txt_160" TabIndex="4" ValidationGroup="Check" MaxLength="200" OnTextChanged="txtOrderNo_TextChanged"></asp:TextBox>
                            <br />
                            <asp:RequiredFieldValidator ID="reqOrderNo" runat="server" ControlToValidate="txtOrderNo"
                                Display="None" ErrorMessage="कृपया आदेश क्रमांक भरा . " SetFocusOnError="True"
                                ValidationGroup="Check">*</asp:RequiredFieldValidator>
                        </div>


    <div class="row">
                            <div class="column" align="left">
                                <asp:Label ID="Label105" runat="server" CssClass="form_lbl_red_s" Text="*"></asp:Label><asp:Label ID="lblDate" runat="server" CssClass="form_lbl" Text="आदेश दिनांक"></asp:Label>
                            </div>
                            <div class="inner_column1">
                                <asp:TextBox ID="txtOrderdate" runat="server" CssClass="form_txt_160" TabIndex="5" ValidationGroup="Check" AutoPostBack="True"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="reqOrderdate" runat="server" ControlToValidate="txtOrderdate"
                                    Display="None" ErrorMessage="कृपया दिनांक निवडा. " SetFocusOnError="True" ValidationGroup="Check">*</asp:RequiredFieldValidator>
                                <img id="imgCal" src="Image/calender.jpg" />
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtOrderNo"
                                Display="None" ErrorMessage="कृपया आदेश क्रमांक भरा . " SetFocusOnError="True"
                                ValidationGroup="Check">*</asp:RequiredFieldValidator>
                        </div>
     <br />
<div class="row">
<div class="col-md-4">
                </div>
   <div class="col-md-1" style="left: 0px; top: 0px">
   <asp:Label ID="lblDisp" runat="server" Font-Names="Sakal Marathi" Text="सर्व्हे/गट क्रमांक :"
                        Width="117px" Font-Bold="True" Visible="False" ></asp:Label> &nbsp;&nbsp; </div>
                        <div class="col-md-3">
    <asp:DropDownList ID="drpSurveyNo" runat="server" OnSelectedIndexChanged="drpSurveyNo_SelectedIndexChanged" AutoPostBack="True" Font-Names="Sakal Marathi"
                        Style="background-color: transparent; color: Black;" CssClass="dropdown" Visible="False">
    </asp:DropDownList></div>
    <div class="col-md-4">
                    <asp:Label ID="lblSurvey" runat="server" Font-Names="Sakal Marathi" Width="117px"
                        Font-Bold="True" BackColor="Transparent" ForeColor="Indigo" Visible="False"></asp:Label></div>
</div>

<br/>


                      
                      
          
                      <div class="col-md-5">
                          &nbsp;<asp:Label ID="lblF7kArea" runat="server" Text="भोगवटदारांच्या  क्षेत्रांची  जुनी  नविन माहिती :" Visible="False"></asp:Label>
                     </div>
                     <div >
                    <asp:GridView id="gdvForm7Khata" tabIndex="2" runat="server"  BackColor="#DAE5F4" AllowPaging="True" AutoGenerateColumns="False" OnPageIndexChanging="gdvForm7Khata_PageIndexChanging" >
                        <PagerSettings FirstPageText="First" LastPageText="Last"  />
                        <Columns>
                              <asp:TemplateField HeaderText="निवडा" >
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="chkSelect" Visible="true" OnCheckedChanged="chkSelect_CheckedChanged" AutoPostBack="True"  />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट.क्र.">
                                <ItemTemplate>
                                    <asp:Label ID="lblKhataNo" runat="server" Text='<%# Bind("survey") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="७ वरील माहिती">
                                <ItemTemplate>
                                    <asp:Label ID="lblFname" runat="server" Text='<%# Bind("f7a") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                              <asp:TemplateField HeaderText="भोगवटदारांची माहिती">
                                <ItemTemplate>
                                    <asp:Label ID="lblMname" runat="server" Text='<%# Bind("f7k") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट." Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट 1." Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट.2" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट.3" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट.4" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट.5" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट.6" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट.7" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट.8" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"  />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    </div>
                      <br />  
                      
                      
                      
                       <div class="row">
                <div class="col-md-4">
                </div>
                <div class="col-md-4">
                    <center>
                        <asp:Button ID="btnSave" runat="server" Text="माहिती साठवा" CssClass="form_lbl"
                            Font-Names="Sakal Marathi"  Enabled="false" Font-Bold="True" OnClick="btnSave_Click" /> &nbsp;&nbsp;
                            <asp:Button ID="btnBack" runat="server" Text="मागे जा" CssClass="form_lbl"
                            Font-Names="Sakal Marathi" Font-Bold="True" OnClick="btnBack_Click" /></center>
                </div>
                <div class="col-md-4">
                </div>
            </div>
                      
                     
        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy" PopupButtonID="imgCal"
                        TargetControlID="txtOrderdate">
                    </cc1:CalendarExtender>              

</asp:Content>

