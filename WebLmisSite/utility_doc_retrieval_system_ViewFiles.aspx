<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  MaintainScrollPositionOnPostback="true" CodeFile="utility_doc_retrieval_system_ViewFiles.aspx.cs" Inherits="utility_doc_retrieval_system" %>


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
    
    <br />
    <asp:Panel ID="pnlselection" runat="server" Visible="true">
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


    <asp:Panel ID="pnlNoticeUploadedDetails" runat="server" Style="width: 100%" Width="100%">
                    <asp:GridView ID="grdsifiles" runat="server" AllowPaging="True" AutoGenerateColumns="False" CellPadding="0" CellSpacing="1" PageSize="5" ShowFooter="True"  TabIndex="9" CssClass="grid" >
                      <PagerSettings FirstPageText="First" LastPageText="Last" />
                        <Columns>                                                
                            <asp:TemplateField HeaderText="Check" Visible="False">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkCheck" runat="server" Enabled="false" Text="Check" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="फेरफार क्र">
                                <ItemTemplate>
                                    <asp:Label ID="lblfnm" runat="server" Text='<%# Bind("mut_no") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="फाईल">
                                <ItemTemplate>
                                    <asp:Label ID="lblmnm" runat="server" Text='<%# Bind("file_name") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                          
                            <asp:TemplateField HeaderText=" SI फाईल पहाणे">
                                <ItemTemplate>
<%--                                   <asp:LinkButton ID="lnkOpen" runat="server" Text="Open File"  CommandArgument='<%# Eval("file_path") %>' OnClientClick="openFile(this); return false;"></asp:LinkButton>--%>
     <%--                              <asp:HyperLink ID="lnkView" runat="server" NavigateUrl='<%# Eval("file_path") %>' Target="_blank"   Text="View" />--%>
                                   <asp:LinkButton ID="LinkButton1" runat="server" Text="View"  CommandName="DownloadFile" CommandArgument='<%# Eval("docpath") %>' OnCommand="LinkButton1_Command" /> &nbsp;&nbsp;&nbsp;&nbsp;
                                   <asp:LinkButton ID="lnkDownload" runat="server" Text="Download"  CommandName="DownloadFile" CommandArgument='<%# Eval("docpath") %>' OnCommand="DownloadFile_Command" />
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
    <br />
    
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

