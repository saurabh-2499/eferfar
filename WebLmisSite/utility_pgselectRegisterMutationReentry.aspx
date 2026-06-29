<%@ Page Language="C#" MasterPageFile="~/circlemaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="utility_pgselectRegisterMutationReentry.aspx.cs" Inherits="pgselectRegisterMutation" Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."  %>

<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<script language="javascript" type="text/javascript">
// <!CDATA[

function DIV1_onclick() {

}

// ]]>
</script>
        <script type="text/javascript" src="stylescript/InputCheck.js"> </script>  
    <div class="printdiv">
       <%-- <img src="Image/print.JPG" class="printbtn" alt="Print" onclick="Print('printPanel')" /> CssClass="printbtn" />--%>
    </div>
    <a id="MainContent" name="MainContent"></a>
    <center>
        <asp:Button ID="btnadd"  Text="फेरफार दुरुस्ती" runat="server" OnClick="btnadd_Click" TabIndex="1"
            CssClass="form_lbl" />
        <asp:Button ID="btnmodify" runat="server" Text="फेरफार निवडा" OnClick="btnmodify_Click"
            TabIndex="2" CssClass="form_lbl" Visible="False" />
        <asp:Button ID="btndelete" runat="server" Text="मिटवा"             TabIndex="8" CssClass="form_lbl" Visible="False" />
        <asp:Button ID="btn_Save" runat="server"  Text="???" Visible="False"
            TabIndex="9" CssClass="form_lbl" />
        <asp:Button ID="btncancle" runat="server" Text="रद्द करा" OnClick="btncancle_Click"
            TabIndex="10" CssClass="form_lbl"></asp:Button>
        <asp:Button ID="btn_notice9" runat="server" Text="???-9 ???" OnClick="btn_notice9_Click"
            CssClass="form_lbl" Visible="False" />
        <asp:Button ID="btn_frw" runat="server" OnClick="btn_frw_Click" Text="??? ?? ???"
            Visible="false" TabIndex="11" CssClass="form_lbl" /></center>
 
   <div class="row" visible="false" style="display:none">
        <div class="column">
            <asp:Label ID="lbldistrict" runat="server" Text="जिल्हा :" CssClass="form_lbl"></asp:Label>
            <asp:Label ID="lbldistrictname" runat="server" CssClass="form_lbl"></asp:Label></div>
        <div class="column">
            <asp:Label ID="lbltaluka" runat="server" Text="तालुका :" CssClass="form_lbl"></asp:Label>
            <asp:Label ID="lbltalukaname" runat="server" CssClass="form_lbl"></asp:Label></div>
        <div class="column">
            <asp:Label ID="lblvillage" runat="server" Text="गाव :" CssClass="form_lbl"></asp:Label>
            <asp:Label ID="lblvillagename" runat="server" CssClass="form_lbl"></asp:Label></div>
        <div class="column">
            <asp:Label ID="lbltalathi" runat="server" Text="ग्राम महसूल अधिकारी :" CssClass="form_lbl"></asp:Label>
            <asp:Label ID="lbltalathiname1" runat="server" CssClass="form_lbl"></asp:Label></div>
    </div>
   
    <div class="row">
        <div class="column">
            <asp:RadioButton ID="rdbtnTalathi" runat="server" GroupName="Mutation" OnCheckedChanged="rdbtnTalathi_CheckedChanged"
                Text="???" AutoPostBack="True" Checked="True" Visible="False" CssClass="form_lbl" />
        </div>
        <div class="column">
            <asp:RadioButton ID="rdbtnSro" runat="server" AutoPostBack="True" GroupName="Mutation"
                OnCheckedChanged="rdbtnSro_CheckedChanged" Text="?.?. ?" Visible="False" CssClass="form_lbl" Width="81px" /></div>
    </div>
    
    <div class="row" id="DIV1" onclick="return DIV1_onclick()">
    <div class="column">
        
        </div>
         <div class="column" style="width: 26%">
             &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
             &nbsp; &nbsp;&nbsp;&nbsp; &nbsp;<asp:Button ID="btn_go" runat="server" OnClick="btn_go_Click"
            Text="?? ?" CssClass="form_lbl" Visible="False" />
            </div>
        &nbsp;
    </div>
       
    <br />
    <div class="med_bd">
        <div class="row row_med_bd">
<div class="row">  
        <div class="column">
            <asp:Label ID="lbleditno" runat="server" Text="फेरफार क्रमांक" CssClass="form_lbl"></asp:Label>
        </div>
        <div class="column_25perwomargin">
            <asp:DropDownList ID="dlleditno" runat="server" Enabled="False" AutoPostBack="True" Visible="false"
                OnSelectedIndexChanged="dlleditno_SelectedIndexChanged" TabIndex="3" CssClass="form_drptxt">
            </asp:DropDownList>
            <asp:DropDownList ID="ddleditnonew" runat="server" Enabled="False" Visible="false" AutoPostBack="True"
              TabIndex="3" CssClass="form_drptxt" OnSelectedIndexChanged="ddleditnonew_SelectedIndexChanged">
            </asp:DropDownList>
            <asp:TextBox ID="txtMutNo" runat="server" Visible="False" TabIndex="3" CssClass="form_txt"></asp:TextBox>
            <br />
            <br />
    <asp:Button ID="Button1" runat="server" Text="? ??? ?? ?????? ?? ??? ????" Width="284px" OnClick="Button1_Click1" Visible="False"/>
            <asp:RequiredFieldValidator ID="reqMutNo" runat="server" ControlToValidate="txtMutNo"
                Display="None" ErrorMessage="RequiredFieldValidator" SetFocusOnError="True" ValidationGroup="check"></asp:RequiredFieldValidator>
        </div>
        <div class="column">
            <asp:Label ID="lbledittype" runat="server" Text="फेरफार प्रकार" CssClass="form_lbl"></asp:Label></div>
        <div class="column_25perwomargin">
            <asp:DropDownList ID="dlledittype" runat="server" Enabled="False" TabIndex="4" CssClass="form_drptxt">
            </asp:DropDownList>
            <asp:TextBox ID="txtmuttype" runat="server" ReadOnly="True" Visible="False" TabIndex="4"
                CssClass="form_txt"></asp:TextBox>
            <asp:RequiredFieldValidator ID="reqmuttype" runat="server" ControlToValidate="txtmuttype"
                Display="None" ErrorMessage="??? ??? ??. " SetFocusOnError="True" ValidationGroup="check"></asp:RequiredFieldValidator>
        </div>
        <div class="column">
            <asp:Label ID="lbltalathiname" runat="server" CssClass="form_lbl"></asp:Label>
        </div>
        <div class="column">
            <asp:Button ID="btn_date" runat="server" OnClick="btn_date_Click" Text="???? ???"
                Visible="False" CssClass="form_lbl" /></div>
   </div>
    <div class="clear_br">
        <br />
    </div>
    <div class="row">
        <div class="column">
            <asp:Label ID="lblgetdate" runat="server" Text="फेरफार माहिती मिळाल्याचा दिनांक"
                CssClass="form_lbl"></asp:Label></div>
        <div class="column_25perwomargin"> 
            <asp:TextBox ID="txtgetdate" runat="server" TabIndex="5" CssClass="form_txt" onkeydown="return false;"></asp:TextBox>
            <asp:RequiredFieldValidator ID="reqgetdate" runat="server" ControlToValidate="txtgetdate"
                Display="None" ErrorMessage="कृपया दिनांक भरा." SetFocusOnError="True" ValidationGroup="check"></asp:RequiredFieldValidator>
            <img id="img1" src="Image/calender.jpg" alt="Text" />
        </div>
        <div class="column">
            <asp:Label ID="lbldate" runat="server" Text="फेरफार दिनांक" CssClass="form_lbl"></asp:Label></div>
        <div class="column_25perwomargin">
            <asp:TextBox ID="txtMutDate" runat="server" Enabled="False" TabIndex="6" CssClass="form_txt" AutoPostBack="True" OnTextChanged="txtMutDate_TextChanged"></asp:TextBox>
            <%--<asp:RequiredFieldValidator ID="reqMutDate" runat="server" ControlToValidate="txtMutDate"
                Display="None" ErrorMessage="??? ??? ??. " SetFocusOnError="True" ValidationGroup="check"></asp:RequiredFieldValidator>
            <img id="img2" src="Image/calender.jpg" alt="Text" />--%></div>
        <div class="column">
            <asp:Button ID="btnNotice" runat="server" Text="???" Enabled="False" Visible="False"
                CssClass="form_lbl" /></div>
        &nbsp;
    </div>
  
    <center>  <asp:Label ID="lblerrormsg" runat="server" CssClass="form_lbl_red_s"></asp:Label><br />
        <asp:Button ID="btnDetail" runat="server" Text="तपशिल" OnClick="btnDetail_Click"
            ValidationGroup="check" Enabled="False" TabIndex="7" CssClass="form_lbl" />
        <asp:Button ID="btnSellerNoticeDat" runat="server" OnClick="btnSellerNoticeDat_Click"
            Text="नोटिस बजावल्याची तारीख" CssClass="form_lbl" Visible="False" />
        <br />
         <br />

      
        <br />
        <div style="width:70%">
            <asp:Panel ID="pnlGrid" Visible="false" runat="server">
              <asp:Label ID="Label1" runat="server"  CssClass="form_lbl" Text=" दुय्यम निबंधक यांचेकडून प्राप्त दस्ताची माहितीच्या आधारे फेरफार होऊ न शकलेल्या फेरफार क्रमांकाची यादी. (सदर यादीतील  फेरफार क्रमांकांची नोंद 'नोंदणीकृत फेरफार री-एन्ट्री' या पर्यायाचा वापर करून करावी)"></asp:Label>
     
        <asp:GridView ID="grdDocInfo" runat="server"  CssClass="grid"  AutoGenerateColumns="False" CellPadding="0" CellSpacing="1">
            <Columns>
                 <asp:TemplateField HeaderText="फेरफार तयार झाल्याचा दिनांक">
                            <ItemTemplate>
                                <asp:Label ID="lblmut_no_date" runat="server" Text='<%# Bind("timestatus") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                 <asp:TemplateField HeaderText="फेरफार क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblmut_no" runat="server" Text='<%# Bind("mut_no") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="दस्त क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lbldocnoyear" runat="server" Text='<%# Bind("documentnumber") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="दस्त वर्ष">
                            <ItemTemplate>
                                <asp:Label ID="lblsurveyno" runat="server" Text='<%# Bind("docyear") %>'></asp:Label>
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
            </div>
            </center>            
        </div>
        </div>
    <div class="row">
             <center>
                 <asp:RadioButtonList ID="rdbViewType" Visible="false" AutoPostBack="true" RepeatDirection="Horizontal" runat="server" OnSelectedIndexChanged="rdbViewType_SelectedIndexChanged">
                 <asp:ListItem>Panel View</asp:ListItem>
                 <asp:ListItem>Multiview</asp:ListItem>
                 </asp:RadioButtonList>
                 </center>
                 
                 
                 
             </div>
    <asp:RequiredFieldValidator ID="rfvdlleditno" runat="server" ControlToValidate="dlleditno"
        ErrorMessage="Please Select Mutation Number" InitialValue="--???--" ValidationGroup="check">*</asp:RequiredFieldValidator>
    <asp:RequiredFieldValidator ID="rfvdlledittype" runat="server" ControlToValidate="dlledittype"
        ErrorMessage="Please Select Mutastion Type" InitialValue="--???--" ValidationGroup="check">*</asp:RequiredFieldValidator>
    <asp:RequiredFieldValidator ID="rfvtxtgetdate" runat="server" ControlToValidate="txtgetdate"
        ErrorMessage="Please Enter Valid Date" ValidationGroup="check">*</asp:RequiredFieldValidator>
    <asp:RequiredFieldValidator ID="rfvtxtMutDate" runat="server" ControlToValidate="txtMutDate"
        ErrorMessage="Please Enter Valid Date" ValidationGroup="check">*</asp:RequiredFieldValidator>
    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtgetdate"
        PopupButtonID="img1" Format="dd/MM/yyyy">
    </cc1:CalendarExtender>
    <cc1:CalendarExtender ID="CalendarExtender2" runat="server" PopupButtonID="img2"
        TargetControlID="txtMutDate" Format="dd/MM/yyyy">
    </cc1:CalendarExtender>
    <cc1:ValidatorCalloutExtender ID="vcedlleditno" runat="server" TargetControlID="rfvdlleditno">
    </cc1:ValidatorCalloutExtender>
    <cc1:ValidatorCalloutExtender ID="vcedlledittype" runat="server" TargetControlID="rfvdlledittype">
    </cc1:ValidatorCalloutExtender>
    <cc1:ValidatorCalloutExtender ID="vcetxtgetdate" runat="server" TargetControlID="rfvtxtgetdate">
    </cc1:ValidatorCalloutExtender>
    <cc1:ValidatorCalloutExtender ID="vcetxtMutDate" runat="server" TargetControlID="rfvtxtMutDate">
    </cc1:ValidatorCalloutExtender>
  
    <cc1:ValidatorCalloutExtender ID="vceMutNo" runat="server" TargetControlID="reqMutNo">
    </cc1:ValidatorCalloutExtender>
    <cc1:ValidatorCalloutExtender ID="vcemuttype" runat="server" TargetControlID="reqmuttype">
    </cc1:ValidatorCalloutExtender>
    <cc1:ValidatorCalloutExtender ID="vcegetdate" runat="server" TargetControlID="reqgetdate">
    </cc1:ValidatorCalloutExtender>
 <%--   <cc1:ValidatorCalloutExtender ID="vceMutDate" runat="server" TargetControlID="reqMutDate">
    </cc1:ValidatorCalloutExtender>--%>
   
    
    
    <asp:HiddenField ID="hfVillageName" runat="server" />
    <asp:HiddenField ID="hfCcode" runat="server" />
    <asp:HiddenField ID="hdfOprationType" runat="server" />
    <asp:HiddenField ID="hdfMutationSroTh" runat="server" />
    <asp:HiddenField ID="hdfDiscticCode" runat="server" />
    <asp:HiddenField ID="hdfTalukacode" runat="server" />
    
    <asp:HiddenField ID="hdfMuttype" runat="server" />
</asp:Content>
