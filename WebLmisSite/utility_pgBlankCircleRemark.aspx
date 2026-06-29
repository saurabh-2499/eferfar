<%@ Page Language="C#" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"  CodeFile="utility_pgBlankCircleRemark.aspx.cs" Inherits="pgBlankCircleRemark" MasterPageFile="~/circlemaster.master"
    Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."  %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=10.2.3600.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ OutputCache Location="None" VaryByParam="None" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
        <div id="main_content">
           <marquee direction="left" scrollamount="5" loop="true" width="100%" bgcolor="#ffffff"
                        onmouseover="this.stop();" onmouseout="this.start();">
<asp:Label id="Label4" runat="server" Text="ज्या पर्यायाच्या (एक/अनेक) आधारे हा फेरफार प्रमाणित करावयाचा आहे त्या पर्यायास निवडावे.(Click करावे) जे पर्याय (एक/अनेक) फेरफार प्रमाणित करण्यासाठी उपयुक्त नाहीत असे आपणास वाटते त्यांना निवडू नये.(Click करू नये)
" ForeColor="red" Font-Bold="True" ></asp:Label></marquee>
            <center>
                <div style="text-align: left">
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp;

                    <script type="text/javascript" language="javascript">
                     function Activex() {
            try {      
                     var cnc1=document.getElementById("<%= hfconcatnatestr.ClientID %>").value;
                  var pk='<%= Session["pk"].ToString() %>';
                  // alert(sevarth);
                    var cert=new ActiveXObject("pdfSigner.Class1");
                   //alert(cert); 
                    document.getElementById("<%= hfSignDataString.ClientID %>").value = cert.SignDataString(cnc1,pk); 

                       }
            catch (e) {
             alert("An exception occurred !! Error name: " + e.name + ". Error message: " + e.message);
               
                  }
        }

                    </script>

                    <br />
                        <asp:Panel ID="Panel1" runat="server">
                    </asp:Panel>
                        <asp:GridView ID="gdvfillBlankRemark" runat="server" AutoGenerateColumns="False" CellPadding="4" BorderWidth="1px"  TabIndex="3" CssClass="grid"
                            meta:resourcekey="gdvCertifyResource1" OnRowDataBound="gdvfillBlankRemark_RowDataBound" OnSelectedIndexChanged="gdvfillBlankRemark_SelectedIndexChanged">
                            <Columns>
                                <asp:TemplateField HeaderText="निवडा">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkselect" runat="server" CommandName="select" Enabled="true"
                                                Text="निवडा"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>                             
                                
                                <asp:TemplateField HeaderText="फेरफार क्रमांक-फेरफार प्रकार" meta:resourcekey="TemplateFieldResource14">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_mut_no1" runat="server" Text='<%# Eval("mutno") %>' CssClass="form_lbl"
                                            meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>                                
                                <asp:TemplateField HeaderText="फेरफाराचा तपशील" meta:resourcekey="TemplateFieldResource17">
                                    <ItemTemplate>
                                        <asp:Label ID="lbldeal" runat="server" Text='<%# Eval("deal") %>'
                                            CssClass="form_lbl" meta:resourcekey="lblpinsResource1"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField> 
                                 <asp:TemplateField HeaderText="नोटीस बजावल्याचा दिनांक" meta:resourcekey="TemplateFieldResource17">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoticeDate" runat="server" Text='<%# Eval("notice_issue_date") %>'
                                            CssClass="form_lbl" meta:resourcekey="lblpinsResource1"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>   
                                 <asp:TemplateField HeaderText="फेरफार प्रमाणित केल्याचा  दिनांक" meta:resourcekey="TemplateFieldResource17">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCertifyDate" runat="server" Text='<%# Eval("cert_date") %>'
                                            CssClass="form_lbl" meta:resourcekey="lblpinsResource1"></asp:Label>
                                    </ItemTemplate>
                                     
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="फेरफार प्रकार" meta:resourcekey="TemplateFieldResource14"  Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_mut_name" runat="server" Text='<%# Eval("mut_name") %>' CssClass="form_lbl"
                                            meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>                                
                                 <asp:TemplateField HeaderText="फेरफार प्रकार" meta:resourcekey="TemplateFieldResource14" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_mut_type" runat="server" Text='<%# Eval("mut_type") %>' CssClass="form_lbl"
                                            meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                    </ItemTemplate>

                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="फेरफार क्रमांक" meta:resourcekey="TemplateFieldResource14" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_mut_no" runat="server" Text='<%# Eval("mut_no") %>' CssClass="form_lbl"
                                            meta:resourcekey="lblColumn0Resource1"></asp:Label>
                                    </ItemTemplate> 
                                      </asp:TemplateField>                           
                            </Columns>
                            <FooterStyle CssClass="gridfooter" />
                            <PagerStyle CssClass="gridpager" />
                            <SelectedRowStyle CssClass="gridselectdrow" BackColor="#FF80FF" BorderColor="#400000" />
                            <HeaderStyle CssClass="gridheader1" />
                            <RowStyle CssClass="gridrow" />
                        </asp:GridView>
                    <br />
                    <asp:Panel ID="pnlremark" runat="server" Visible="False">
                    <div class="row">
                        

                    <div class="partition">
                        <asp:CheckBoxList ID="CheckBoxList1" runat="server" CssClass="form_lbl" OnSelectedIndexChanged="CheckBoxList1_SelectedIndexChanged1" AutoPostBack="True">
                        </asp:CheckBoxList></div>
                        <div class="row">
                        <asp:Button ID="Button1" runat="server" Text="जमीन मालकाने" Visible="False" OnClick="Button1_Click"  Width="110"/>
                    <asp:Button ID="Button2" runat="server" Text="मुखत्यार धारकाने " Visible="False" OnClick="Button2_Click" Width="110" />
                    </div><br />
                    <div class="row">
                            <asp:Label ID="Label5" runat="server" Text="Label" Visible="False" Width="110"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" Visible="False"  CssClass="form_txt_160" AutoPostBack="True" OnTextChanged="CheckBoxList1_SelectedIndexChanged1"></asp:TextBox>
                            <asp:Label ID="Label6" runat="server" Text="Label" Visible="False" Width="110"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" Visible="False"  CssClass="form_txt_160" AutoPostBack="True" OnTextChanged="CheckBoxList1_SelectedIndexChanged1"></asp:TextBox></div><br />
                            <div class ="row">
                        <asp:Label ID="Label7" runat="server" Text="Label" Visible="False" Width="110"></asp:Label>
                        <asp:TextBox ID="TextBox3" runat="server" Visible="False" CssClass="form_txt_160" AutoPostBack="True" OnTextChanged="CheckBoxList1_SelectedIndexChanged1"></asp:TextBox>
                        <asp:Label ID="Label8" runat="server" Text="Label" Visible="False" Width="110"></asp:Label>
                        <asp:TextBox ID="TextBox4" runat="server" Visible="False" CssClass="form_txt_160" AutoPostBack="True" OnTextChanged="CheckBoxList1_SelectedIndexChanged1"></asp:TextBox>&nbsp;
                    </div><br />
                        <div class ="row">
                        <asp:Button ID="Button3" runat="server" Text="भोगवटा वर्ग १" Visible="False" OnClick="Button3_Click" Width="110"/>
                        <asp:Button ID="Button4" runat="server" Text="भोगवटा वर्ग २" Visible="False" OnClick="Button4_Click"  Width="110"/></div>
                    </div>
                    <br /><br />
                    
                   <div class="clear"></div> <br />
                   <center>
                   <div class="row">
                        <div class="column_25perwomargin">
                            <asp:Label ID="Label3" runat="server" Text="नोंद प्रमाणन आधिकरी  शेरा" CssClass="form_lbl"
                                meta:resourcekey="Label2Resource1"></asp:Label></div>
                                                        <asp:TextBox ID="txtcricleDeal" TabIndex="4" runat="server" CssClass="form_txt_query"
                            meta:resourcekey="txtDealResource1" Height="77px" TextMode="MultiLine" Width="683px" AutoPostBack="True" OnTextChanged="txtcricleDeal_TextChanged"></asp:TextBox><br />
                    </div></center><br />
<%--                    <div class="row" style="display:none">
--%>                       
<div class ="row"> <div class="column_25perwomargin">
                            </div>
                        
                        <asp:TextBox ID="txtdeal" runat="server" Height="132px" ReadOnly="True" TextMode="MultiLine"
                            Width="850px" Visible=False></asp:TextBox>
                            </div>
                   <div class="clear"></div> <br />
                   <center>
                    <asp:Label ID="lblmsg" runat="server" ForeColor="Red" Visible="False"></asp:Label><br /></center>
                    <br />
                   <center>
                       <asp:Button ID="btndeal" runat="server" OnClick="btndeal_Click" Text="व्यवहाराचा तपशील" Visible="False" />
                       <asp:Button ID="btn_save" runat="server" OnClick="btn_save_Click" Text="साठवा" CssClass="form_lbl" /></center> 
                  <div class="clear"></div>
                             </asp:Panel>  <br />
                    <asp:HiddenField ID="hfvillagecode" runat="server" />

                </div>
            </center>
            
            <asp:HiddenField ID="hfmuationnumber" runat="server" />
            
            <asp:HiddenField ID="hfmuttype" runat="server" />
            <asp:HiddenField ID="hfSignature" runat="server" />
           <asp:HiddenField ID="hfSignDataString" runat="server" />
           <asp:HiddenField ID="hfrorSignDataString" runat="server" />
           <asp:HiddenField ID="hfconcatnatestr" runat="server" />
        </div>
   </asp:Content>
