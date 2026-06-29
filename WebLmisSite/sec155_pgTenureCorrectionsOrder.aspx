<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgTenureCorrectionsOrder.aspx.cs" Inherits="pgTenureChanges" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <script type="text/javascript">
         function checkAll(objRef) {
             var GridView = objRef.parentNode.parentNode.parentNode;
             var inputList = GridView.getElementsByTagName("input");
             for (var i = 0; i < inputList.length; i++) {
                 //Get the Cell To find out ColumnIndex
                 var row = inputList[i].parentNode.parentNode;
                 if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                     if (objRef.checked) {
                         //If the header checkbox is checked
                         //check all checkboxes
                         //and highlight all rows
                         row.style.backgroundColor = "aqua";
                         inputList[i].checked = true;
                     }
                     else {
                         //If the header checkbox is checked
                         //uncheck all checkboxes
                         //and change rowcolor back to original
                         if (row.rowIndex % 2 == 0) {
                             //Alternating Row Color
                             row.style.backgroundColor = "#C2D69B";
                         }
                         else {
                             row.style.backgroundColor = "white";
                         }
                         inputList[i].checked = false;
                     }
                 }
             }
         }
    </script>
    <script type="text/javascript">
        function Check_Click(objRef) {
            //Get the Row based on checkbox
            var row = objRef.parentNode.parentNode;
            if (objRef.checked) {
                //If checked change color to Aqua
                row.style.backgroundColor = "aqua";
            }
            else {
                //If not checked change back to original color
                if (row.rowIndex % 2 == 0) {
                    //Alternating Row Color
                    row.style.backgroundColor = "#C2D69B";
                }
                else {
                    row.style.backgroundColor = "white";
                }
            }

            //Get the reference of GridView
            var GridView = row.parentNode;

            //Get all input elements in Gridview
            var inputList = GridView.getElementsByTagName("input");

            for (var i = 0; i < inputList.length; i++) {
                //The First element is the Header Checkbox
                var headerCheckBox = inputList[0];

                //Based on all or none checkboxes
                //are checked check/uncheck Header Checkbox
                var checked = true;
                if (inputList[i].type == "checkbox" && inputList[i] != headerCheckBox) {
                    if (!inputList[i].checked) {
                        checked = false;
                        break;
                    }
                }
            }
            headerCheckBox.checked = checked;

        }
    </script>
    <script type="text/javascript">
        function MouseEvents(objRef, evt) {
            var checkbox = objRef.getElementsByTagName("input")[0];
            if (evt.type == "mouseover") {
                objRef.style.backgroundColor = "orange";
            }
            else {
                if (checkbox.checked) {
                    objRef.style.backgroundColor = "aqua";
                }
                else if (evt.type == "mouseout") {
                    if (objRef.rowIndex % 2 == 0) {
                        //Alternating Row Color
                        objRef.style.backgroundColor = "#C2D69B";
                    }
                    else {
                        objRef.style.backgroundColor = "white";
                    }
                }
            }
        }
    </script>

    <div class ="row">
        <centre>

        
         सध्याचा भूधारणा प्रकार : <asp:DropDownList ID="drpOldTenure" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpOldTenure_SelectedIndexChanged"></asp:DropDownList>
            &nbsp;</centre></div>

    <%-- <asp:Panel ID="Panel2" runat="server" Height="90%" Width="100%"  BorderColor="White"
        BorderWidth="1px">--%>
        <div>
            <br />

                <asp:Label ID="Label1"  runat="server" Font-Names="Sakal Marathi" Text="टीप : खालील दर्शिविलेल्या यादी मधील असे सर्व सर्व्हे क्रमांक निवडावे जे आपणास एका प्रकारच्या उपभूधारणेसाठी वर्ग करावायाचे आहेत.  "  Font-Bold="True"  ForeColor="RED"></asp:Label><br />
                <asp:Label ID="Label2"  runat="server" Font-Names="Sakal Marathi" Text="उदा. भूधारणा वर्ग - १ साठीचे सर्व सर्व्हे क्रमांक निवडून, त्यांचा नवीन उपभूधारणा प्रकार निवडून साठवा करावे. तदनंतर भूधारणा सरकार साठी चे सर्व सर्व्हे क्रमांक निवडावे, त्यांचा नवीन उपभूधारणा प्रकार निवडून साठवा करावे. इत्यादी." ForeColor="blue"  Font-Bold="True" ></asp:Label>
        </div>
        
        <div class="container">
           
            <br />
            <div class="row">
             
                <div class="col-md-5">
                    <asp:GridView ID="gdvSurvey" runat="server" AutoGenerateColumns="False"
                         TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4"
                        AllowPaging="True" OnPageIndexChanging="gdvSurvey_PageIndexChanging" OnRowCommand="gdvSurvey_RowCommand" PageSize="15"  >
                        <PagerSettings FirstPageText="First" LastPageText="Last" />
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:CheckBox runat="server" ID="checkAll" Visible="true" Text=" निवडा "   onclick="checkAll(this);"/>
                                    <asp:Label ID="Label5" runat="server" Text=" निवडा " Visible="false"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="CheckBox1" Visible="true" onclick="Check_Click(this)"  />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट क्रमांक">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_no" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="भूधारणा">
                                <ItemTemplate>
                                    <asp:Label ID="lblTenure" runat="server" Text='<%# Bind("tenure_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="उपभूधारणा">
                                <ItemTemplate>
                                    <asp:Label ID="lblSubTenure" runat="server" Text='<%# Bind("tenure_sub_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="उप-उपभूधारणा">
                                <ItemTemplate>
                                    <asp:Label ID="lblSubsubTenure" runat="server" Text='<%# Bind("tenure_sub_name1") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                           
                        </Columns>
                        <FooterStyle CssClass="gridfooter" />
                        <PagerStyle CssClass="gridpager" />
                        <SelectedRowStyle CssClass="gridselectdrow" />
                        <HeaderStyle CssClass="gridheader" />
                        <RowStyle CssClass="gridrow" />
                        <AlternatingRowStyle BackColor="#B8D1F3" />
                    </asp:GridView>
                </div>
              
            </div>
            <br />
            <center>
            <asp:Button ID="btnNewTenure" runat="server" Text="योग्य उपभूधारणा निवडणे" Font-Bold="true" CssClass="form_lbl" OnClick="btnNewTenure_Click"  Enabled="false"/>&nbsp;&nbsp;
                <asp:Button ID="btnCan" runat="server" Text="रद्द करा" Font-Bold="true" CssClass="form_lbl" OnClick="btnCan_Click"  Enabled="false"/>
            &nbsp;</center>
             <br />
             <div id="div_bhudharna" class="ontop"></div>
                        <asp:Panel ID="Panel2" runat="server" CssClass="popupPnl_bhudarnanew" Visible="false" BackColor="#EFEFEF">
                            <%--<DIV class="btn_close"><asp:LinkButton id="close_bh" runat="server" Text="Close" CssClass="form_lbl" Enabled="true" CommandName="Select"></asp:LinkButton> </DIV>--%><br />
                            <center>
                                
                               <asp:Label ID="Label20" runat="server" Text="योग्य उपभूधारणा निवडणे" Font-Bold="true" CssClass="form_lblhead"></asp:Label></center>
                            <hr />
                            <div class="row">
                                <div class="column_s_wid6"></div>
                                <!-- <script language="javascript" type="text/javascript">Blink('prem_hint');</script>-->
                                <%--<div class="column_margin10_adj">
                                    <asp:Label ID="lblmut_no1" runat="server" CssClass="form_lbl" Visible="False">फेरफार क्रमांक</asp:Label>
                                </div>
                                <div class="column_womargin">
                                    <asp:TextBox ID="txtmut_no1" runat="server" CssClass="form_txt" Visible="False"></asp:TextBox>
                                </div>--%>
                            </div>
                            <div class="row">
                                <%--<div class="partition">
                                    <center>
                                        <asp:Label ID="Label27" runat="server" Text="<u> मुळ माहिती </u>" CssClass="form_b_color"></asp:Label>
                                    </center>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="column35_wo">
                                            <asp:Label ID="Label30" runat="server" Text="भूधारणा" CssClass="form_lbl"></asp:Label>
                                        </div>
                                        <div class="column35_wo">
                                            <asp:DropDownList ID="ddltenure2" runat="server" CssClass="form_drp_97" Enabled="False" AutoPostBack="True">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="column35_wo">
                                            <asp:Label ID="Label31" runat="server" Text="उप भूधारणा" CssClass="form_lbl"></asp:Label>
                                        </div>
                                        <div class="column35_wo">
                                            <asp:DropDownList ID="ddltenure22" runat="server" CssClass="form_drp_97" Enabled="False" AutoPostBack="True">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="column35_wo">
                                            <asp:Label ID="Label94" runat="server" Text="उप-उपभूधारणा" CssClass="form_lbl"></asp:Label>
                                        </div>
                                        <div class="column35_wo">
                                            <asp:DropDownList ID="ddltenure23" runat="server" CssClass="form_drp_97" Enabled="False" AutoPostBack="True">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                </div>--%>
                               <%-- <div class="columnnew">
                                    <asp:Label ID="Label26" runat="server" Text="<u> नविन भूधारणा </u>" CssClass="form_b_color"></asp:Label>
                                </div>--%>
                                <div class="partition">
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="column35_wo">
                                            <asp:Label ID="Label28" runat="server" Text="भूधारणा" CssClass="form_lbl" Visible="false"></asp:Label>
                                        </div>
                                        <div class="column35_wo">
                                            <asp:DropDownList ID="ddltenure1" TabIndex="1" runat="server" CssClass="form_drp_97" ToolTip="कृपया भुधारणेचा प्रकार निवडा " AppendDataBoundItems="True" OnSelectedIndexChanged="ddltenure1_SelectedIndexChanged" AutoPostBack="True">
                                                <asp:ListItem Value="-1">---निवडा--</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="column35_wo">
                                            <asp:Label ID="Label29" runat="server" Text="उप भूधारणा" CssClass="form_lbl" Visible="false"></asp:Label>
                                        </div>
                                        <div class="column35_wo">
                                            <asp:DropDownList ID="ddltenure12" TabIndex="2" runat="server" CssClass="form_drp_97" ToolTip="कृपया उपभुधारणेचा प्रकार निवडा " AppendDataBoundItems="True" OnSelectedIndexChanged="ddltenure12_SelectedIndexChanged" AutoPostBack="True" Enabled="False">
                                                <asp:ListItem Value="-1">---निवडा--</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="clear_br">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="column35_wo">
                                            <asp:Label ID="Label93" runat="server" Text="उप-उपभूधारणा" CssClass="form_lbl" Visible="false"></asp:Label>
                                        </div>
                                        <div class="column35_wo">
                                            <asp:DropDownList ID="ddltenure13" TabIndex="3" runat="server" CssClass="form_drp_97" AppendDataBoundItems="True" OnSelectedIndexChanged="ddltenure13_SelectedIndexChanged" AutoPostBack="True" Enabled="False">
                                                <asp:ListItem Value="-1">---निवडा--</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                             <div class="clear_br">
                                <center>
                                    <asp:Button ID="btnTenureSave" TabIndex="4" OnClick="btnTenureSave_Click" runat="server" Text="माहिती साठवा" CssClass="form_lbl" ToolTip="माहिती साठवा"></asp:Button>&nbsp;
                        <asp:Button ID="btnCancel"  runat="server" Visible="false" Text="रद्द करा" CssClass="form_lbl" ToolTip="रद्द करा"></asp:Button>
                                    <asp:Button ID="btnback" OnClick="btnback_Click" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा"></asp:Button>
                                </center>
                            </div>
                        </asp:Panel>
                        <br />


            
            <br />
           <%-- <div class="row">
                <div class="col-md-4">
                </div>
                <div class="col-md-4">
                    <center>
                        <asp:Button ID="btnSave" runat="server" Text="माहिती साठवा." CssClass="form_lbl"
                            Font-Names="Sakal Marathi"  Enabled="false" Font-Bold="True" /></center>
                </div>
                <div class="col-md-4">
                </div>
            </div>--%>
        </div>
   <%-- </asp:Panel>--%>
</asp:Content>

