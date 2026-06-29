<%@ Page Language="C#" AutoEventWireup="true"  MasterPageFile="~/InnerMaster.master"  CodeFile="pde_frm_PdeEntries.aspx.cs" Inherits="frm_PdeEntries" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head >

   
        <script type="text/javascript">  
        function showsearchbox() {
            document.getElementById('searchbox').style.display = "block";
            document.getElementById('fncalllbl').style.display = "none";
        }

        function ECT() {
            var txt = "प्रतिबंधीत सर्व्हे / गट क्रमांक";
            var disp_txt;
            var disp_DBA;
            if (document.getElementById("<%=hfRptName.ClientID%>").value != '') {
           disp_txt = txt + "\n " + document.getElementById("<%=hfRptName.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे जमाबंदी आयुक्त कार्यालय यांचे परिपत्रक क्रमांक/रा.भू.अ.आ.का.४/डे.दु.आ./प्र.क्रमांक १७/२०१४ दि. २३/०७/२०१४ अन्वये हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येनार नाही याची नोद घ्यावी !!!\n";
       }
       if (document.getElementById("<%=hfDBATool.ClientID%>").value != '') {
        disp_DBA = "\n" + document.getElementById("<%=hfDBATool.ClientID%>").value + " मध्ये त्रुटी असल्यामुळे हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येणार नाही याची नोंद घ्यावी !!!\n";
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

     
</head>

<body>
   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
<%--               <header style="background-color: #337ab7">
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <strong>Email: </strong>info@yourdomain.com
                    &nbsp;&nbsp;
                    <strong>Support: </strong>+90-897-678-44
                    </div>
                    
                <div class="col-lg-12">
                    
               
            </div>

                </div>
            </div>
        </header>

        <div class="container-fluid" id="Header" style="height: 120px;">
            <div class="container" id="log">
                <div class="pull-left digi-mah">
                    <div class="hidden-xs">
                        <img src="http://mumbaicity.nic.in/images/mh-logo-2.png" class="img-thumbnail1" alt="Cinque Terre" width="80" height="80" />
                    </div>
                </div>
                <div class="pull-left digi-mah" style="margin-top: 15px; margin-left: 30px;">
                    <h1 style="color: white;"><b>Public Data Entry</b></h1>
                </div>

                <div class="pull-right digi-mah">
                    <div class="hidden-xs">
                        <img src="http://www.gvishamt.org/images/satyamev%20jayte.gif" class="img-thumbnail1" alt="Cinque Terre" width="80" height="80" />
                    </div>
                </div>
            </div>
        </div>

        <div id="mySidenav" class="sidenav">
             <a href="javascript:void(0)" class="closebtn" onclick="closeNav()">&times;</a>
            <a href="#">Home</a>
            <a href="pde_frm_PdeEntries.aspx">डॅशबोर्ड पहा</a>
            <a href="#">लॉग आऊट</a>
            

        </div>

        <nav class="navbar navbar-default" data-spy="affix" data-offset-top="197">
            <div class="container-fluid">
                <div class="navbar-header">
                </div>

                <div class="container">
                    <ul class="nav navbar-nav navbar-left">
                        <li><a href="pde_frm_PdeEntries.aspx">डॅशबोर्ड पहा </a></li>
                    </ul>

                    <ul class="nav navbar-nav navbar-right">
                        <span style="font-size: 30px; cursor: pointer; bac" onclick="openNav()">&#9776; </span>
                    </ul>

                </div>
            </div>
        </nav>--%>

    <div class="content-wrapper">
        <div class="container">
            <div class="row">
                <center>
                     <div class="page-head-line" >
                       
                         <asp:Label ID="Label1" runat="server" Text="पी.डी.ई. डॅशबोर्ड" CssClass="form_lbl_B_med"></asp:Label>
                    </div> 
                   </center>
            </div>
            <%-- <div class="page-head-line" >
                        <h3> गाव निवडा </h3>
                    </div> --%>
            <div class="row">
                <div class="col-md-12">
                    <!--   Kitchen Sink -->
                    <div class="panel panel-primary">                        
                        <div class="panel-body">
                            <div class="col-md-12">
                                <asp:Button ID="btnImport" runat="server" Text="PDE डॅशबोर्ड अद्यावत करा" CssClass="btn btn-primary" OnClick="btnImport_Click" />
                            </div>

                            <div class="col-md-12" >
                                <asp:ListView ID="lstViewApplns" GroupPlaceholderID="groupPlaceHolder1" ItemPlaceholderID="itemPlaceHolder1"  runat="server"    OnSelectedIndexChanged="lstViewApplns_SelectedIndexChanged"
                                     DataKeyNames="application_id" OnSelectedIndexChanging="lstViewApplns_SelectedIndexChanging" OnItemCommand="lstViewApplns_ItemCommand" OnItemDataBound="lstViewApplns_ItemDataBound" OnLayoutCreated="lstViewApplns_LayoutCreated" OnSorted="lstViewApplns_Sorted" OnSorting="lstViewApplns_Sorting" >
                                        
                                    <LayoutTemplate >
                                            <table style="border: solid 2px #336699;"  width="100%" >
                                                <tr style="background-color: #404040; color: White;" >
                                                    
                                                    <th>अर्ज क्र.
                                                    </th>
                                                    <th>अर्जदाराचे नाव
                                                    </th>
                                                    <th>मोबाईल नंबर
                                                    </th>
                                                    <th>ई-मेल
                                                    </th>
                                                    <th>अर्जाचा दि.
                                                    </th>
                                                    
                                                    <th>फेरफार प्रकार
                                                    </th>
                                                    <th>स्थिती
                                                    </th>
                                                    <th>अर्ज पहा 
                                                    </th>
                                                    <th>कागदपत्रे पहा
                                                    </th>
                                                    <th>अर्ज एन्ट्री साठवा
                                                    </th>
                                                     <th>त्रुटी पूर्ततेसाठी परत
                                                    </th>
                                                      <th>फेरफार साठवा
                                                    </th>
                                                   
                                                </tr>
                                                <asp:PlaceHolder runat="server" ID="groupPlaceHolder1"></asp:PlaceHolder>
                                               <%-- <tr >
                                                    <td colspan="8" width="150px" style="border: solid 2px #336699;">
                                                        <asp:DataPager ID="DataPager1" runat="server" PagedControlID="lstViewApplns" PageSize="10">
                                                            <Fields>
                                                                <asp:NextPreviousPagerField ButtonType="Link" ShowFirstPageButton="false" ShowPreviousPageButton="true"
                                                                    ShowNextPageButton="false" />
                                                                <asp:NumericPagerField ButtonType="Link" />
                                                                <asp:NextPreviousPagerField ButtonType="Link" ShowNextPageButton="true" ShowLastPageButton="false" ShowPreviousPageButton="false" />
                                                            </Fields>
                                                        </asp:DataPager>
                                                    </td>
                                                </tr>--%>
                                            </table>
                                        </LayoutTemplate>
                                        <GroupTemplate>
                                            <tr >
                                                <asp:PlaceHolder runat="server" ID="itemPlaceHolder1"></asp:PlaceHolder>
                                            </tr>
                                        </GroupTemplate>
                                  
                                        <ItemTemplate>
                                            <tr runat="server" id="area" >
                                            <td style="border: solid 2px #336699;" >
                                                <%# Eval("application_id") %>
                                            </td>
                                            <%--<td style="border: solid 2px #336699;">
                                                <%# Eval("applicant_name") %>
                                            </td>--%>
                                            <td style="border: solid 2px #336699;">
                                                <asp:Label ID="lbl_applicantname" runat="server"
                                                    Text='<%# Eval("applicant_fullname") %>'>
                                                </asp:Label>    
                                            </td>

                                                 <td style="border: solid 2px #336699;">
                                                <asp:Label ID="lbl_mobileno" runat="server"
                                                    Text='<%# Eval("applicant_mob") %>'>
                                                </asp:Label>    
                                            </td>

                                                 <td style="border: solid 2px #336699;">
                                                <asp:Label ID="lbl_email" runat="server"
                                                    Text='<%# Eval("applicant_email") %>'>
                                                </asp:Label>    
                                            </td>
                                            <td style="border: solid 2px #336699;">

                                                <asp:Label ID="lbl_applicationdate" runat="server"
                                                    Text='<%# Eval("appln_date") %>'>
                                                </asp:Label>  
                                            </td>
                                            
                                            <td style="border: solid 2px #336699;">
                                                <asp:Label ID="lbl_mutname" runat="server"
                                                    Text='<%# Eval("mut_name") %>'>
                                                </asp:Label> 
                                            </td>
                                            <td style="border: solid 2px #336699;">
                                                <asp:Label ID="lbl_statusmsg" runat="server"
                                                    Text='<%# Eval("status_msg") %>'>
                                                </asp:Label> 
                                            </td>
                                            <td style="border: solid 2px #336699;">
                                                <%--<asp:LinkButton ID="lnkViewApplication" runat="server" onclick ="lnkViewApplication_Click" >View application</asp:LinkButton>--%>
                                                 <asp:LinkButton ID="lnkViewApplication" runat="server" CommandName="ViewApplication" CssClass="btn btn-primary" CommandArgument="<%# ((ListViewItem) Container).DataItemIndex %>" >View Application</asp:LinkButton>
                       
                                            </td>
                                            
                                            <td style="border: solid 2px #336699;">
                                                <asp:LinkButton ID="lnkViewAttachments" runat="server"  CommandName="ViewAttachments" CssClass="btn btn-primary"  CommandArgument="<%# ((ListViewItem) Container).DataItemIndex %>">View attachments</asp:LinkButton>
                                               
                                            </td>
                                             <td style="border: solid 2px #336699;">
                                              <asp:Button ID="btnPushEntry" runat="server" Text="अर्ज साठवा" CssClass="btn btn-primary" CommandName="InsertEntry" Enabled="false" CommandArgument="<%# ((ListViewItem) Container).DataItemIndex %>" /><br />   
                                               
                                            </td>

                                             <td style="border: solid 2px #336699;">
                                              <asp:Button ID="btnRejectEntry" runat="server" Text="त्रुटी पूर्ततेसाठी परत" CssClass="btn btn-primary" CommandName="RejectEntry" CommandArgument="<%# ((ListViewItem) Container).DataItemIndex %>" /><br />   
                                               
                                            </td>
                                               <td style="border: solid 2px #336699;">
                                              <asp:Button ID="btnSaveMUtation" runat="server" Text="फेरफार साठवा"  CssClass="btn btn-primary" CommandName="SaveMutationEntry" Enabled="false" CommandArgument="<%# ((ListViewItem) Container).DataItemIndex %>" /><br />   
                                               
                                            </td>
                                                </tr>
                                        </ItemTemplate>
                                    </asp:ListView>
                            </div>

                           

                               

                        </div>

                        
                        <!-- End  Kitchen Sink -->
                    </div>
                    <div class="col-md-12">
                        <!--   Basic Table  -->

                        <!-- End  Basic Table  -->
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <!--    Striped Rows Table  -->

                        <!--  End  Striped Rows Table  -->
                    </div>
                    <div class="col-md-12">
                        <!--    Bordered Table  -->

                        <!--  End  Bordered Table  -->
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <!--    Hover Rows  -->

                        <!-- End  Hover Rows  -->
                    </div>
                    <div class="col-md-12">
                        <!--    Context Classes  -->

                        <!--  end  Context Classes  -->
                    </div>
                </div>

            </div>
        </div>
              <div id="divpopup" class="ontop_cirlce">
                <div style="background-color: beige; position: fixed; left: 15%; top: 30%; min-height: 10%; min-width: 30%; border: 2px solid orange;">
                    <center>
                        <table>
                             <tr>
                                <td style="width: 30px"></td>                               
                                 <td style="width: 800px; color: red;">त्रुटी : 
                                     <asp:DropDownList ID="ddl0" runat="server" CssClass="form_lbl">
                                     </asp:DropDownList>
                                 </td>
                                <td style="width: 250px">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td style="width: 30px"></td>
                                <td style="width: 800px"></td>
                                <td style="width: 250px"></td>
                            </tr>
                

                            <tr>
                                <td style="width: 30px"></td>
                                <td style="width: 800px; color: red;">त्रुटी पूर्ततेबाबतचा शेरा : </td>
                                <td style="width: 250px"></td>
                            </tr>

                            <tr>
                                <td style="color: black;">
                                    <%-- <asp:Label ID="lblremarkco" runat="server" Text="शेरा"  CssClass="form_lbl_med" ></asp:Label>--%></td>
                                <td>
                                    <asp:TextBox ID="txtremark" runat="server" CssClass="form_txt_query" TextMode="MultiLine" BorderColor="Blue" BorderWidth="1" Width="788px" Height="100px"></asp:TextBox>

                                </td>
                                <td>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="btnsaveremark" runat="server" Text="साठवा" 
                                        CssClass="form_lbl" OnClick="btnsaveremark_Click" />  &nbsp;&nbsp;&nbsp;  <asp:Button ID="txtcancel_reject" runat="server" Text="रद्द करा"  CssClass="form_lbl" OnClick="txtcancel_reject_Click"  />   
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;   
                                </td>
                            </tr>
                        </table>
                    </center>
                </div>
            </div>

           <div id="divpopup2" class="ontop_cirlce">
                <div style="background-color: beige; position: relative; top: 30%; min-height: 10%; min-width: 30%; border: 2px solid orange;">
                    <center>
                        <table>                         

                            <tr>
                                <td style="width: 30px"></td>
                                <td style="width: 800px; color: red;">
                                    <asp:Label ID="lblDeal" runat="server" Text="फेरफाराचा तपशील :" CssClass="form_lbl"></asp:Label> </td>
                                <td style="width: 250px"></td>
                            </tr>

                            <tr>
                                <td style="color: black;">
                                    <%-- <asp:Label ID="lblremarkco" runat="server" Text="शेरा"  CssClass="form_lbl_med" ></asp:Label>--%></td>
                                <td>
                                    <asp:TextBox ID="txtDeal" runat="server" CssClass="form_txt_query" TextMode="MultiLine" BorderColor="Blue" BorderWidth="1" Width="788px" Height="300px" Font-Bold="True" Font-Size="Medium"></asp:TextBox>
                                </td>
                                <td>
                                    &nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="btnSave" runat="server" Text="साठवा"  CssClass="form_lbl" OnClick="btnSave_Click"  /> &nbsp;&nbsp;&nbsp; <asp:Button ID="btnCancel" runat="server" Text="रद्द करा"  CssClass="form_lbl" OnClick="btnCancel_Click"  />   
                                    &nbsp;&nbsp;&nbsp;   
                                </td>
                            </tr>
                        </table>
                    </center>
                </div>
            </div>

          <div id="divpopup3" class="ontop_cirlce">
                <div style="background-color: beige; position: fixed; left: 15%; top: 30%; min-height: 10%; min-width: 30%; border: 2px solid orange;">
                    <center>
                        <table>
                            <%-- <tr>
                                <td style="width: 30px"></td>                               
                                 <td style="width: 800px; color: red;">नोंद नामंजुरीबाबतचे कारण : 
                                     <asp:DropDownList ID="ddlRemark" runat="server" CssClass="form_lbl">
                                     </asp:DropDownList>
                                 </td>
                                <td style="width: 250px">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td style="width: 30px"></td>
                                <td style="width: 800px"></td>
                                <td style="width: 250px"></td>
                            </tr>--%>
                

                            <tr>
                                <td style="width: 30px"></td>
                                <td style="width: 800px; color: red;">नोंदी बाबतचा शेरा : </td>
                                <td style="width: 250px"></td>
                            </tr>

                            <tr>
                                <td style="color: black;">
                                    <%-- <asp:Label ID="lblremarkco" runat="server" Text="शेरा"  CssClass="form_lbl_med" ></asp:Label>--%></td>
                                <td>
                                    <asp:TextBox ID="txtRemark_Initial" runat="server" CssClass="form_txt_query" TextMode="MultiLine" BorderColor="Blue" BorderWidth="1" Width="788px" Height="100px"></asp:TextBox>

                                </td>
                                <td>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="btnSaveRemark_Initial" runat="server" Text="साठवा" 
                                        CssClass="form_lbl" OnClick="btnSaveRemark_Initial_Click"  />  &nbsp;&nbsp;&nbsp;  <asp:Button ID="btnCancel_initial" runat="server" Text="रद्द करा"  CssClass="form_lbl" OnClick="btnCancel_initial_Click"   />   
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;   
                                </td>
                            </tr>
                        </table>
                    </center>
                </div>
            </div>
    <!-- CONTENT-WRAPPER SECTION END-->
      <div class="footer navbar-fixed-bottom" id="footer">
                    <div class="container">
                        <div class="row">
                            &copy; 2017 NIC | By : <a href="http://www.nic.in/state/others/Software%20Development%20Unit,%20Pune/5494" target="_blank" style="color:Black;">NIC PUNE</a>


                        </div>
                    </div>
                </div>
    <!-- FOOTER SECTION END-->
  <script>
      function openNav() {
          document.getElementById("mySidenav").style.width = "250px";
      }

      function closeNav() { 
          document.getElementById("mySidenav").style.width = "0px";
      }
</script>
         <asp:HiddenField ID="hdfccode" runat="server" />
        <asp:HiddenField ID="hdfMutType" runat="server" />
        <asp:HiddenField ID="hdfMutName" runat="server" />
        <asp:HiddenField ID="hdfOprType" runat="server" />
        <asp:HiddenField ID="hdfSroThtype" runat="server" />
        <asp:HiddenField ID="hdfuserid" runat="server" />
         <asp:HiddenField ID="hfRptName" runat="server" />
 <asp:HiddenField ID="hfOther" runat="server" />
 <asp:HiddenField ID="hfDBATool" runat="server" />
         <div id="divImage" style="display: none">
                         <div id="blur">

                <asp:Panel ID="Panel1" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
              
                        <img alt="" src="Image/process.gif"  width="200px" height="300px" />
                     <asp:Label ID="lblText" runat="server" Font-Bold="true" ForeColor="White" Font-Size="Medium" Text=""></asp:Label>
                    </asp:Panel>
            </div>
                    </div> 
        </ContentTemplate>
   
    </asp:UpdatePanel>
</body>
</html>
    </asp:Content>