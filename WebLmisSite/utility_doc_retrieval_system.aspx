<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  MaintainScrollPositionOnPostback="true" CodeFile="utility_doc_retrieval_system.aspx.cs" Inherits="utility_doc_retrieval_system" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <link href="https://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/4.0.0/css/bootstrap.min.css.map" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/tab.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/jquery-1.12.0.min.js"></script>
    <script type="text/javascript" src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.6/js/bootstrap.min.js"></script>
    <script type="text/javascript" src="https://kit.fontawesome.com/47a94d57cd.js"></script>
    
    <style type="text/css">
        #tabs li {
            min-width: 150px;
            margin-bottom: 10px;
        }

        .para {
            color: black;
        }

        .tabs ul li {
            display: inline-block !important;
            margin-right: 10px;
            align-content: center;
            align-items: center;
        }

        #tabs li .nav-link.active {
            background: #c1d29f;
            font-size: 14px;
            font-weight: 500;
            color: #000;
            border: 2px solid #092140;
            border-bottom-right-radius: 20px;
            border-top-left-radius: 20px;
        }

        #tabs li .nav-link, .tabs li .nav-link:hover {
            background-color: transparent;
            border: 1px solid #000;
            font-size: 14px;
        }

        .mt-4 {
            margin-top: 100px;
        }
    </style>
    <style type="text/css">

        .pnl-1 {
            display: flex;
            gap: 10px;  /* Optional: adds space between each child */
        }

        /* Child div styling */
        .pnl1-child {
            padding: 10px;
            text-align: center;
            border: 1px solid #ddd;
        }

        /* Label and Dropdown Group inside a flex container */
        .pnl1-child div {
            display: flex;
            align-items: center;  /* Vertically aligns the label and dropdown */
            gap: 10px;  /* Adds space between label and dropdown */
        }

    </style>
    <script type="text/javascript">
        function checkDate(sender, args) {
            if (sender._selectedDate > new Date()) {
                alert("योग्य  दिनांक  भरा !");
                document.getElementById("<%=txtmut_date.ClientID%>").value = '';

                    }

                }


            </script>
    <script type="text/javascript" language="javascript">

        function Activex() {
            try {
                debugger;

                var certificte = new ActiveXObject("pdfSigner.Class1");
                var c = certificte.certificate_token();
                var pk = '<%= Session["pk"].ToString() %>';
                if (c.split('#')[0] == pk) {

                    var flag = '<%= Session["IsSigned"].ToString() %>';
                        if (flag == 'True') {
                            alert("कृपया अपने कार्ड का चयन करें।");
                            var certificte = new ActiveXObject("pdfSigner.Class1");
                            var cert = certificte.sel_certificate().split("#");
                            var valDate = cert[0];
                            var cardcaname = cert[1].split(",");
                            var serialno = cert[2];
                            var cardusername = cert[3].split(",");
                            var crdnm = cert[1];
                            // Notafter  validupto    Issuername.name   Authorise issue  serialnumber serialno  subjectname  name 
                            // card.NotAfter + "#" + card.IssuerName.Name + "#" + card.SerialNumber.ToString() + "#" + card.SubjectName.Name;
                            document.getElementById("<%=hf_serail_key.ClientID %>").value = serialno;
                            document.getElementById("<%=hfname.ClientID %>").value = cardusername;
                            document.getElementById("<%=hfcrdnm.ClientID %>").value = crdnm;
                            var a = document.getElementById("<%=hf.ClientID %>").value;
                            var path = document.getElementById("<%=hfyd.ClientID %>").value;
                            var serialkey = document.getElementById("<%=hf_serail_key.ClientID %>").value;
                            var date = document.getElementById("<%=hfdate.ClientID %>").value;
                            var array = path.split(',');
                            var c = certificte.PDFSigner(a, path, serialkey, date);
                            document.getElementById("<%=txt.ClientID %>").value = c;
               }
               else {
                   alert("तुम्ही पी. डी.एफ. साइन करू शकत नाही.");
               }

           }
           else {
               alert('तुम्ही चुकीची डिजिटल सिग्नेचर वापरात आहात..');
           }
       }
       catch (ex) {
           alert("An exception occurred !! Error name: " + ex.name + ". Error message: " + ex.message);
       }
   }
   // use for card related information
    </script>
    <center>
        </br>
     <asp:Label runat="server" Text="Document Retrieval System" CssClass="form_lblhead" ForeColor="Red"  Visible="true"></asp:Label>
        </center>
    <asp:Panel ID="pnloption" Visible="false"  runat="server" ScrollBars="horizontal" CssClass="bs_pnl">
        <div class="tabs">
            <center>
                
               
                <ul id="tabs" class="nav nav-tabs">

                    <li class="nav-item">
                        <asp:Button ID="btnonlinewithmetaandfile" Visible="false" CssClass="nav-link active" ForeColor="Black" runat="server" Text="Online Documents (All System Generated and Uploaded files are available)" OnClick="btnonlinewithmetaandfile_Click"></asp:Button>
                    </li>
                   <%-- <li class="nav-item">
                        <asp:Button ID="btnonlinewithmetaonly" CssClass="nav-link" ForeColor="Black" runat="server" Text="Online Mutation with Metadata and no files uploaded" OnClick="btnonlinewithmetaonly_Click"></asp:Button>
                    </li>--%>
                    <li class="nav-item">
                        <asp:Button ID="btnofflinemutatio" CssClass="nav-link" Visible="false" ForeColor="Black" runat="server" Text="Offline Documents (All System Generated files are available but No  Uploaded files)" OnClick="btnofflinemutatio_Click"></asp:Button>
                    </li>
                </ul>
            </center>
        </div>
    </asp:Panel>
    <br />
    <asp:Panel ID="pnlselection" runat="server" Visible="false">
        <div class="pnl-1">
            <div class="pnl1-child">
                <asp:Label ID="lblvillage" runat="server" CssClass="form_lbl" Text="गाव निवडा: "></asp:Label>
                <asp:DropDownList ID="ddlvillage" runat="server" AutoPostBack="true" CssClass="form_drptxt" OnSelectedIndexChanged="ddlvillage_SelectedIndexChanged" TabIndex="4" Width="161px">
                </asp:DropDownList>
            </div>
            <div class="pnl1-child">
                <asp:Label ID="lblmutno" runat="server" Text="फेरफार क्रमांक निवडा: " Visible="false" CssClass="form_lbl"></asp:Label>
                <asp:DropDownList ID="ddlmutno" runat="server" TabIndex="4" Visible="false" CssClass="form_drptxt" AutoPostBack="true" OnSelectedIndexChanged="ddlmutno_SelectedIndexChanged" Width="161px">
                </asp:DropDownList>
            </div>
        </div>      
    </asp:Panel>
    <br />
    <asp:Panel runat="server" ID="pnlmetadata"  Visible="false">
        <div class="pnl-1">
            <div class="pnl1-child">
                <asp:Label runat="server" ID="lblmutdate" Visible="false" Text ="फेरफार दिनांक : " CssClass="form_lbl">
                    </asp:Label>
            </div>
            <div class="pnl1-child">
                 <asp:Label runat="server" ID="lblmutdatedisplay" Text ="">
                    </asp:Label>
            </div>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
             <div class="pnl1-child">
                 <asp:Label runat="server"  Visible="false" ID="lblmuttype" Text ="फेरफार प्रकार : " CssClass="form_lbl"></asp:Label>
            </div>
            <div class="pnl1-child">
                 <asp:Label runat="server" ID="lblmuttypedisplay" Text ="">
                    </asp:Label>
            </div>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
             <div class="pnl1-child">
                 <asp:Label runat="server"  Visible="false" ID="lblmustatus" Text ="फेरफार स्थिती : " CssClass="form_lbl"></asp:Label>
            </div>
            <div class="pnl1-child">
                <asp:Label runat="server" ID="lblmustatusdisplay" Text ="">
                    </asp:Label>
            </div>
        </div>


        
    </asp:Panel>
    <br />
    <asp:Panel runat="server" ID="pnlUploadDoc"  Visible="false">

        <div class="pnl-1">
            <div class="pnl1-child">
                <asp:Label ID="lblvillageofffline" runat="server" CssClass="form_lbl" Text="गाव निवडा: "></asp:Label>

                <asp:DropDownList ID="ddlvillageoffline"  runat="server" AutoPostBack="true" CssClass="form_drptxt" OnSelectedIndexChanged="ddlvillageoffline_SelectedIndexChanged" TabIndex="4" Width="161px">
                </asp:DropDownList>
            </div>
             <div class="pnl1-child">
                 <asp:Label ID="lblmutnooffline" runat="server" Text="फेरफार क्रमांक टाका: " CssClass="form_lbl"></asp:Label>

                  <asp:TextBox ID="txtmut_no" runat="server" AutoPostBack="true" OnTextChanged="txtmut_no_TextChanged"></asp:TextBox>
            </div>
        </div>


        <div class="pnl-1">
            <div class="pnl1-child">
                 <asp:Label runat="server" ID="Label1" Text ="फेरफाराचा दिनांक: " CssClass="form_lbl"></asp:Label>

                <asp:TextBox ID="txtmut_date" runat="server" Text=""></asp:TextBox>
                    <asp:RequiredFieldValidator ID="reqgetdate" runat="server" ControlToValidate="txtmut_date"
                            Display="None" ErrorMessage="कृपया दिनांक भरा. " SetFocusOnError="True" ValidationGroup="check"></asp:RequiredFieldValidator>
                        <img id="img1" src="Image/calender.jpg" alt="Text"/>
                    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtmut_date"
                PopupButtonID="img1" Format="dd/MM/yyyy" OnClientDateSelectionChanged="checkDate">
            </cc1:CalendarExtender>
            </div>
            <div class="pnl1-child">
                <asp:Label runat="server" ID="Label3" Text ="फेरफाराचा प्रकार : " CssClass="form_lbl"></asp:Label>

                <asp:DropDownList ID="ddlmut_type" runat="server"></asp:DropDownList>
            </div>
            <div class="pnl1-child">
                <asp:Label runat="server" ID="Label5" Text ="फेरफाराची स्तिथी : " CssClass="form_lbl"></asp:Label>

                <asp:DropDownList ID="ddlstatus" runat="server" OnSelectedIndexChanged="ddlstatus_SelectedIndexChanged" AutoPostBack="true">
                            <asp:ListItem Value="3">--फेरफार स्तिथी निवडा--</asp:ListItem>
                            <asp:ListItem Value="0">निर्गत</asp:ListItem>
                            <asp:ListItem Value="1">प्रलंबित</asp:ListItem>
                        </asp:DropDownList>
            </div>
        </div>

        
    </asp:Panel>
    <br />
    <asp:Panel runat="server" ID="pnldocupload" Visible="false">

        <div class="pnl-1">
             <div class="pnl1-child">
               <asp:Button ID="btnnewdoc" runat="server" Text="नवीन दस्त"  CssClass="form_lbl" ForeColor="White" BackColor="Green" OnClick="btnnewdoc_Click" />
            </div>
            <div class="pnl1-child">
                <asp:Label ID="lblfile" runat="server" Font-Bold="true" Text="दस्त अपलोड करणे" visible="true"  CssClass="form_lbl" ></asp:Label>

                <asp:FileUpload ID="fu1" CssClass="form_lbl" runat="server" Width="261px" ToolTip="जी फाइल आपणास अपलोड  करायची आहे ,  ती ब्राउज करण्यासाठी येथे क्लिक करावे."  Enabled="false"/>
            </div>
            <div class="pnl1-child">
                <asp:Label ID="lbltypename" runat="server" Text="दस्त प्रकार निवडा" Font-Bold="true" visible="true"  CssClass="form_lbl" Enabled="false"></asp:Label>

                <asp:DropDownList ID="ddldoctype" runat="server" CssClass="form_lbl"></asp:DropDownList>
            </div>
            <div class="pnl1-child">
                <asp:Button ID="btndocupload" runat="server" Text="अपलोड करा"  CssClass="form_lbl" ForeColor="White" BackColor="Green" OnClick="btndocupload_Click"  Enabled="false"/>
            </div>
        </div>

        
    </asp:Panel>
    <br />
      <asp:Panel runat="server" ID="pnlgrid">
        <div class="row">
            <center>
         <table style="width:100%;">
             
                <tr>
                    <td align="left">
                        <asp:GridView ID="grdfiles" runat="server" AllowPaging="True" PageSize="10" AutoGenerateColumns="False" Style="position: relative; top: 0px; left: 0px; width: 100%;"
                         BorderColor="#93a5b7" BorderWidth="2px"
                         CssClass="table-bordered dt-responsive dataTable no-footer"
                         EmptyDataText="No Data Found" ShowHeaderWhenEmpty="True" Font-Size="9pt" OnSelectedIndexChanging="grdfiles_SelectedIndexChanging" OnRowCommand="grdfiles_RowCommand" OnRowDataBound="grdfiles_RowDataBound" OnPageIndexChanging="grdfiles_PageIndexChanging">
                         <HeaderStyle Height="30px" BackColor="#212529" Font-Bold="True" Font-Size="Medium" ForeColor="White" BorderStyle="Ridge" />
                         <RowStyle Height="20px" Font-Size="9pt" BackColor="#EEEEEE" ForeColor="Black" />
                         <SelectedRowStyle BackColor="#FFFF99" Font-Bold="True" ForeColor="Black" />
                         <AlternatingRowStyle BackColor="White" />                       
                         <Columns>
                           
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="File Type" HeaderStyle-Width="30%" HeaderStyle-Height="99%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                      <asp:DropDownList ID="DropDownList1" runat="server" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" AutoPostBack="true" CssClass="form_lbl">                                         
                                      </asp:DropDownList>  
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="File Name" HeaderStyle-Width="30%" HeaderStyle-Height="99%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblfile_name" runat="server" Enabled="true" Text='<%# Eval("file_name") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>

                             <asp:TemplateField HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderText="File Type" HeaderStyle-Width="30%" HeaderStyle-Height="99%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lblfile_type" runat="server"   Enabled="true" Text='<%# Eval("file_type") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>

                              <asp:TemplateField HeaderStyle-BackColor="#c1d29f" Visible="false" HeaderStyle-ForeColor="Black" HeaderText="Document type" HeaderStyle-Width="30%" HeaderStyle-Height="99%" HeaderStyle-VerticalAlign="Middle">
                                 <ItemTemplate>
                                     <asp:Label ID="lbldoc_type" runat="server" Visible="false" Enabled="true" Text='<%# Eval("doc_type") %>' CssClass="form_lbl"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderText="View Document" HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderStyle-Width="20%" HeaderStyle-Height="99%">
                                 <ItemTemplate>
                                     <asp:LinkButton ID="btnview" runat="server" CssClass="btn btn-success" CommandName="View Document" Text="View" CausesValidation="false">                                                                              
                                     </asp:LinkButton>
                                 </ItemTemplate>
                                 <HeaderStyle Width="5%" CssClass="text-center" />
                                 <ItemStyle HorizontalAlign="Center" />
                             </asp:TemplateField>         
                             <asp:TemplateField HeaderText="Delete Document" HeaderStyle-BackColor="#c1d29f" HeaderStyle-ForeColor="Black" HeaderStyle-Width="20%" HeaderStyle-Height="99%">
                                 <ItemTemplate>
                                     <asp:LinkButton ID="btndelete" runat="server" CssClass="btn btn-success" CommandName="Delete Document" Text="Delete" CausesValidation="false">                                                                              
                                     </asp:LinkButton>
                                 </ItemTemplate>
                                 <HeaderStyle Width="5%" CssClass="text-center" />
                                 <ItemStyle HorizontalAlign="Center" />
                             </asp:TemplateField>    
                         </Columns>                         
                     </asp:GridView>
                    </td>
                     
                </tr>
              </table>
                 </center>
           </div>
          
          </asp:Panel>
    <br />
      <asp:Panel runat="server" ID="pnlsave" Visible="false">
        <div class="row">
            <center>
                <asp:Button ID="btnsave" runat="server" Text="साठवा"  CssClass="form_lbl" ForeColor="White" Enabled="false" BackColor="Green" OnClick="btnsave_Click" />
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btngeneratesifile" runat="server" Text="Generate Document"  CssClass="form_lbl" ForeColor="White" Enabled="false" BackColor="Green" OnClick="btngeneratesifile_Click" />
                 &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 <asp:Button ID="btnviewsiile" runat="server" Text="View Document"  CssClass="form_lbl" ForeColor="White" Enabled="false" BackColor="Green" OnClick="btnviewsiile_Click" />
                  &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                  <asp:Button ID="btnsign" runat="server" OnClientClick="Activex();" Text="साइन PDF"   CssClass="form_lbl" ForeColor="White" BackColor="Green" Visible="false" OnClick="btnsign_Click" />
            </center>
           </div>
        
          </asp:Panel>
        <asp:HiddenField ID="hf_serail_key" runat="server" />
        <asp:HiddenField ID="hf" runat="server" />
        <asp:HiddenField ID="hfyd" runat="server" />
        <asp:HiddenField ID="hfdate" runat="server" />
        <asp:HiddenField ID="hf_file" runat="server" />
         <asp:HiddenField ID="hfname" runat="server" />
         <asp:HiddenField ID="hfcrdnm" runat="server" /> 
        <br />
        <asp:TextBox  ID="txt" runat="server" Text="" BorderColor="White" BorderStyle="None" Width="1px" Height="1px"></asp:TextBox>&nbsp;
</asp:Content>

