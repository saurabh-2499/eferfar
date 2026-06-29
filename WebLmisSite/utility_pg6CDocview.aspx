<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="utility_pg6CDocview.aspx.cs" Inherits="pgUpload" %>

 
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

   <%-- <meta charset="ISO-8859-1">--%>
    <meta charset="UTF-8">
   <style type="text/css">  
    .modalBackground  
    {  
        background-color: Black;  
        filter: alpha(opacity=90);  
        opacity: 0.8;  
    }  
      
    .modalPopup  
    {  
        background-color: #FFFFFF;  
        border-width: 3px;  
        border-style: solid;  
        border-color: black;  
        padding-top: 10px;  
        padding-left: 10px;  
        width: 300px;  
        height: 140px;  
    }  
</style>  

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

            if (!confirm('गाव नमुना ६ क - वारस नोंदवही संबंधी दस्तऐवज अपलोड करुन काम संपल्याची घोषणा करायची आहे का ? असल्यास OK क्लिक करा. घोषणा करायची नसल्यास Cancel क्लिक करा.')) {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "notOk";
                document.forms[0].appendChild(confirm_value);
                alert('कृपया, गाव नमुना ६ क - वारस नोंदवही संबंधी दस्तऐवज अपलोड करुन काम संपल्याची घोषणा करा..!');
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

        function confirm_seen() {

            if (!confirm('गाव नमुना ६ क - वारस नोंदवही संबंधी अपलोड केलेले सर्व दस्तऐवज पाहिले आहेत का ? असल्यास OK क्लिक करा. पाहिले नसल्यास Cancel क्लिक करा.')) {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "notOk";
                document.forms[0].appendChild(confirm_value);
                alert('कृपया, गाव नमुना ६ क - वारस नोंदवही संबंधी अपलोड केलेले सर्व दस्तऐवज  पाहुन  साठवा करा..!');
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



                // -->
                //

            </script>
    


        <div class="row">
<center>        <asp:Label ID="lblmsg" runat="server" CssClass="form_lbl" Font-Bold="True" Font-Size="Large" Visible="False"></asp:Label> </centre> 
        </div>

    <br />
    <div class="row">
        &nbsp; 
        <div class="column_s_wid10">
            <asp:Label ID="Label5" runat="server" CssClass="form_lbl" Text="वारस नोंदवही क्रमांक "></asp:Label>
        </div>
        <div class="column_s_wid10">
            <asp:DropDownList ID="ddlmut_no" runat="server" CssClass="form_lbl" OnSelectedIndexChanged="ddlmut_no_SelectedIndexChanged" AutoPostBack="True">
            </asp:DropDownList>

        </div>
    </div> <br />
    <div class="row">

        <div class="column_s_wid10">
           &nbsp;   <asp:Label ID="lblmutnm" runat="server" CssClass="form_lbl" Text="वारस फेरफार क्रमांक  :" Visible="false"></asp:Label>
        </div>
       <div class="column_s_wid10">
            <asp:Label ID="lblmutcnt" runat="server" CssClass="form_lbl" Text="" Visible="false"></asp:Label>
        </div>
    </div>
    <br />
       <div class="row">
              &nbsp;  <asp:GridView ID="grd1" runat="server" CssClass="grid" AutoGenerateColumns="False" OnSelectedIndexChanged="grd1_SelectedIndexChanged"  >
                    <Columns>
                    
                      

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
                           <asp:TemplateField  HeaderText="वारस नोंदवही क्रमांक">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmutno" runat="server" Text='<%# Eval("waras_vfvi_no") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                         <asp:TemplateField  HeaderText="फाइल चे नाव">
                                            <ItemTemplate>
                                                 <asp:Label ID="lblfilename" runat="server" Text='<%# Eval("file_name") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>                                             
                                            </ItemTemplate>
                                        </asp:TemplateField>
                          <asp:TemplateField  HeaderText="वेळ व दिनांक">
                                            <ItemTemplate>
                                                 <asp:Label ID="lblfiletime" runat="server" Text='<%# Eval("file_time") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>                                             
                                            </ItemTemplate>
                                        
                                         </asp:TemplateField>
                          <asp:TemplateField  HeaderText="लॉगीन आयडी ">
                                            <ItemTemplate>
                                                 <asp:Label ID="lbltalsevaid" runat="server" Text='<%# Eval("talathi_sevarthid") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>                                             
                                            </ItemTemplate>
                                        </asp:TemplateField>


                        <asp:CommandField SelectText="View" ShowSelectButton="True" />
                        
                  

                    </Columns>
                     <FooterStyle CssClass="gridfooter" />
                                    <PagerStyle CssClass="gridpager" />
                                    <SelectedRowStyle CssClass="gridselectdrow" BackColor="#FF80FF" BorderColor="#400000" />
                                    <HeaderStyle CssClass="gridheader1" />
                                    <RowStyle CssClass="gridrow" />

                 
                </asp:GridView>
            </div>

    <br />
    
     <!-- ModalPopupExtender Show Document -->
                <ajaxtoolkit:modalpopupextender  ID="modal1" runat="server" PopupControlID="Panel1" TargetControlID="btnPopup" CancelControlID="btnClose" BackgroundCssClass="modalBackground" BehaviorID="_content_modal1">
               </ajaxtoolkit:modalpopupextender>
                <asp:Panel ID="Panel1" runat="server" CssClass="modalPopup" align="center" Style="display: none; width: 80%; height: 80%;">
                    <asp:Image ID="up_img" runat="server" CssClass="img-fluid" Visible="false" Height="90%" />
                    <iframe id="pdfshow" runat="server" visible="false" style="width: 100%; height: 100%;"></iframe>
                    <br />
                    <br />
                    <asp:LinkButton ID="btnClose" CssClass="btn btn-sm btn-warning fwb" runat="server" Text="<i class='fa fa-times'></i> Close" />
                </asp:Panel>
        <asp:Button ID="btnPopup" runat="server" Text="PopUp" style = "display:none" />
    <br />

    <%--<div class ="row">
        <center> <asp:Button ID="btnSave" runat="server" Text="काम संपल्याची घोषणा करणे" OnClick="btnSave_Click" OnClientClick="return confirm_save(click);" Enabled="False" />&nbsp;&nbsp;<asp:Button ID="btnCODocSeen" runat="server" Text="वारस नोंदवही संबंधी अपलोड केलेले सर्व दस्तऐवज पाहिले आहेत"  OnClientClick="return confirm_seen(click);" OnClick="btnCODocSeen_Click" Enabled="False" /> </center>
    </div>--%>
      
    
</asp:Content>

                                                                                            