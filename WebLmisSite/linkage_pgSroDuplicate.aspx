<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="linkage_pgSroDuplicate.aspx.cs" Inherits="pgSroDuplicate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function confirm_delete() {
            if (confirm("SRO यांचाकडील नोंद रद्द करावायची आहे काय ?") == true) {
                document.getElementById("<%= HiddenField1.ClientID %>").value = "true";
                return true;
            }
            else {
                document.getElementById("<%= HiddenField1.ClientID %>").value = "false";
                return false;
            }
            return false;
        }

        function confirm_delete1() {
            if (confirm("SRO यांचाकडील डुप्लिकेट नोंद रद्द करावायची आहे काय ?") == true) {
              
                document.getElementById("<%= HiddenField2.ClientID %>").value = "true";
                return true;
            }
            else {
               
                document.getElementById("<%= HiddenField2.ClientID %>").value = "false";
                return false;
            }
            return false;
        }
    </script>
    <div class="menu_center">
        <br />
        <asp:LinkButton ID="lnksro" Font-Names="Sakal Marathi" runat="server" CssClass="form_lbl" Font-Underline="true" Font-Size="Medium" OnClick="lnksro_Click">1.अनोंदणीकृत नोंदीमधून  परत घेतलेल्या  SRO दस्तांची यादी </asp:LinkButton>
        <br />
   <br />
        <asp:LinkButton ID="LinkButton1" Font-Names="Sakal Marathi" runat="server" CssClass="form_lbl" Font-Underline="true" Font-Size="Medium" OnClick="LinkButton1_Click">2.फेरफार कक्षाकडे  दुबार साठवले गेलेल्या दस्तांची यादी </asp:LinkButton><br />
    
    
    </div>
    <br />
    <asp:Panel ID="pnlInfo" runat="server" ScrollBars="Vertical" CssClass="bs_pnl"
        Width="95%" Height="100%" Visible="false">
       
             <strong>अनोंदणीकृत नोंदीमधून  परत घेतलेल्या  SRO दस्तांची यादी:</strong>
         <center>
        <asp:GridView ID="gdvSurveySearch" runat="server" AutoGenerateColumns="False" CellPadding="1"
            CssClass="grid"
            BorderStyle="solid" BorderWidth="1px" CellSpacing="3" BorderColor="Black" Width="100%" OnSelectedIndexChanged="gdvSurveySearch_SelectedIndexChanged">
            <FooterStyle />
            <RowStyle />
            <PagerStyle VerticalAlign="Top" />
            <SelectedRowStyle />
            <HeaderStyle VerticalAlign="Top" />
            <Columns>
                <asp:TemplateField HeaderText="निवडा">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkselect" runat="server" CommandName="Select" Enabled="true"
                            CssClass="form_lbl" Text="निवडा"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="दस्त क्रमांक ">
                    <ItemTemplate>
                        <asp:Label ID="lblgdvdocnumber" runat="server" Enabled="true" Text='<%# Eval("documentnumber") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="दस्त वर्ष ">
                    <ItemTemplate>
                        <asp:Label ID="lblgdvdocyear" runat="server" Enabled="true" Text='<%# Eval("docyear") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="दस्त माहिती भरलेला  दिनांक ">
                    <ItemTemplate>
                        <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("entrydate") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>


            </Columns>
            <FooterStyle CssClass="gridfooter" />
            <PagerStyle CssClass="gridpager" />
            <SelectedRowStyle CssClass="gridselectdrow" />
            <HeaderStyle CssClass="gridheader" />
            <RowStyle CssClass="gridrow" />
        </asp:GridView>
        </center>
        <div class="clear_br">
            <hr />
        </div>

        <asp:Panel ID="pnlDetail" runat="server"  CssClass="bs_pnl"
            Width="100%">
            <div class="row">
                <div class="column_10">
                    <asp:Label ID="Label24" runat="server" CssClass="form_lbl_red" Font-Size="Medium">गाव : </asp:Label>
                </div>
                <div class="column_18perwomargin">
                    <asp:Label ID="lblvillage" runat="server" CssClass="form_lbl" Font-Size="Medium"> </asp:Label>
                </div>
                <div class="column_10">
                    <asp:Label ID="lbledittype" runat="server" Text="दस्त क्रमांक:" CssClass="form_lbl_red" Font-Size="Medium"></asp:Label>
                </div>
                <div class="column_18perwomargin">
                    <asp:Label ID="lnldocumnetno" runat="server" CssClass="form_lbl" Font-Size="Medium"></asp:Label>
                </div>
                <div class="column_10">
                    <asp:Label ID="Label5" runat="server" Text="दस्त वर्ष:" CssClass="form_lbl_red" Font-Size="Medium"></asp:Label>
                </div>
                <div class="column_18perwomargin">
                    <asp:Label ID="lbldocyear" runat="server" CssClass="form_lbl" Font-Size="Medium"></asp:Label>
                </div>

            </div>
            <div class="clear_br">
                <hr />
            </div>
           
                <asp:Panel ID="Panel1" runat="server"   CssClass="bs_pnl">
                    <table style="width: 100%;  border-bottom-width: 1; border-bottom-style: solid;" border="1" cellspacing="0" cellpadding="0">
                        <tr>
                            <th colspan="2" style="height: 30px; background-color: #315375; color: white;">
                                <center>
                                    SRO कडे प्राप्त दस्ताची माहिती 
                                </center>
                            </th>
                            <th colspan="2" style="height: 30px; background-color: #315375; color: white;">
                                <center>
                                    ग्राम महसूल अधिकारी स्तरावरिल दस्ताची माहिती 
                                </center>
                            </th>
                        </tr>
                        <tr>
                            <td style="width: 15%; height: 30px;">
                                <strong>फेरफार क्रमांक :</strong></td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lblsromutno" runat="server" Text="Label"></asp:Label>
                            </td>

                            <td style="width: 15%; height: 30px;"><strong>फेरफार क्रमांक :</strong> </td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lbltalathimutno" runat="server" Text=""></asp:Label></td>
                        </tr>
                        <tr>
                            <td style="width: 15%; height: 30px;"><strong>सर्व्हे कमांक: </strong></td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lblsrosurvey" runat="server" Text=""></asp:Label></td>
                            <td style="width: 15%; height: 30px;"><strong>सर्व्हे कमांक: </strong></td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lbltalathisurvey" runat="server" Text=""></asp:Label></td>
                        </tr>
                        <tr>
                            <td style="width: 15%; height: 30px;"><strong>लिहुन देणाऱ्याची माहिती:</strong> </td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lblsroseller" runat="server" Text=""></asp:Label></td>
                            <td style="width: 15%; height: 30px;"><strong>लिहुन देणाऱ्याची माहिती:</strong> </td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lbltalathiseller" runat="server" Text=""></asp:Label></td>
                        </tr>
                        <tr>
                            <td style="width: 15%; height: 30px;"><strong>लिहुन घेणाऱ्याची माहिती:</strong> </td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lblsrobuyer" runat="server" Text=""></asp:Label></td>
                            <td style="width: 15%; height: 30px;"><strong>लिहुन घेणाऱ्याची माहिती: </strong></td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lbltalathibuyer" runat="server" Text=""></asp:Label></td>
                        </tr>
                        <tr>
                            <td style="width: 15%; height: 30px;"><strong>व्यवहाराचा तपशील:</strong></td>
                            <td style="width: 35%; height: 30px;">
                                <br />

                                <asp:Button ID="btndealsro" runat="server" Text="SRO यांचाकडील व्यवहाराचा तपशील " OnClick="btndealsro_Click" />
                                <br />
                            </td>
                            <td style="width: 15%; height: 30px;"><strong>व्यवहाराचा तपशील: </strong></td>
                            <td style="width: 35%; height: 30px;">
                                <br />
                                <asp:Button ID="btndealtalathi" runat="server" Text="ग्राम महसूल अधिकारी यांचाकडील व्यवहाराचा तपशील" OnClick="btndealtalathi_Click" />
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 15%; height: 30px;"><strong>Date of VF-6 Genereation:</strong> </td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lblsronotic6" runat="server" Text=""></asp:Label></td>
                            <td style="width: 15%; height: 30px;"><strong>Date of VF-6 Genereation:</strong></td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lbltalathinotice6" runat="server" Text=""></asp:Label></td>
                        </tr>
                        <tr>
                            <td style="width: 15%; height: 30px;"><strong>Date of Notice XI generation:</strong> </td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lblsronotice9" runat="server" Text=""></asp:Label></td>
                            <td style="width: 15%; height: 30px;"><strong>Date of Notice XI generation:</strong> </td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lbltalathinotice9" runat="server" Text=""></asp:Label></td>
                        </tr>
                        <tr>
                            <td style="width: 15%; height: 30px;"><strong>फेरफार प्रमाणित झाला आहे काय? </strong></td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lblsrocertify" runat="server" Text=""></asp:Label></td>
                            <td style="width: 15%; height: 30px;"><strong>फेरफार प्रमाणित झाला आहे काय? </strong></td>
                            <td style="width: 35%; height: 30px;">
                                <asp:Label ID="lbltalathicertify" runat="server" Text=""></asp:Label></td>
                        </tr>

                        <tr>
                            <td style="width: 15%; height: 30px;" colspan="2">
                                <center>
                                    <br />
                                    <asp:Button ID="btnsrodelete" runat="server" Text="SRO यांचाकडील नोंद रद्द करा " OnClick="btnsrodelete_Click"  OnClientClick="confirm_delete();"/>
                                    <br /><asp:HiddenField id="HiddenField1" runat="server"></asp:HiddenField> 
                                </center>
                            </td>

                            <td style="width: 15%; height: 30px;" colspan="2">
                                <center>
                                    <br />
                                    <asp:Button ID="btntalathidelete" runat="server" Text="ग्राम महसूल अधिकारी यांचाकडील नोंद रद्द करा. " OnClick="btntalathidelete_Click" Visible="false" />

                                    <br />
                                </center>

                            </td>

                        </tr>

                    </table>
                    <br />

                    <div id="divpopup_deal" class="ontop_survey"></div>


                    <asp:Panel ID="Paneldeal" runat="server" CssClass="popupPnl_bhudarnanew" BackColor="#EFEFEF" Visible="false" ScrollBars="auto">
                        <center>
                            <asp:Label ID="lbldealheading" runat="server" Text="Label" CssClass="form_lbl_med"></asp:Label>
                            <br />
                        </center>
                        <asp:Label ID="lbldealtext" runat="server" Text="" CssClass="form_lbl"></asp:Label>

                        <asp:Label ID="lbldealtextsro" runat="server" Text="" CssClass="form_lbl"></asp:Label>

                        <br />
                        <center>
                            <asp:Button ID="btnbackghe" runat="server" Text="मागे जा"
                                CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnbackghe_Click"></asp:Button>
                        </center>
                    </asp:Panel>

                </asp:Panel>

       

        </asp:Panel>
    </asp:Panel>
    <asp:Panel ID="pnlsro" runat="server" ScrollBars="Vertical" CssClass="bs_pnl"
        Width="95%" Height="150px" Visible="false">
         <strong>फेरफार कक्षाकडे  दुबार साठवले गेलेल्या दस्तांची यादी  : </strong>
        <center>
        <asp:GridView ID="Gvsroduplicate" runat="server" AutoGenerateColumns="False" CellPadding="1"
            CssClass="grid"
            BorderStyle="solid" BorderWidth="1px" CellSpacing="3" BorderColor="Black" Width="100%" OnSelectedIndexChanged="Gvsroduplicate_SelectedIndexChanged"  >
            <FooterStyle />
            <RowStyle />
            <PagerStyle VerticalAlign="Top" />
            <SelectedRowStyle />
            <HeaderStyle VerticalAlign="Top" />
            <Columns>
                <asp:TemplateField HeaderText="मिटवा ">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkselect" runat="server" CommandName="Select" Enabled="true"
                            CssClass="form_lbl" Text="मिटवा " OnClientClick="confirm_delete1();"></asp:LinkButton>
                       
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="दस्त क्रमांक ">
                    <ItemTemplate>
                        <asp:Label ID="lblgdvdocnumber" runat="server" Enabled="true" Text='<%# Eval("documentnumber") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="दस्त वर्ष ">
                    <ItemTemplate>
                        <asp:Label ID="lblgdvdocyear" runat="server" Enabled="true" Text='<%# Eval("docyear") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="दस्त माहिती भरलेला  दिनांक ">
                    <ItemTemplate>
                        <asp:Label ID="lblentrygdate" runat="server" Enabled="true" Text='<%# Eval("entrydate") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="फेरफार क्रमांक  ">
                    <ItemTemplate>
                        <asp:Label ID="lblmutno" runat="server" Enabled="true" Text='<%# Eval("mutationno") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
               
            </Columns>
            <FooterStyle CssClass="gridfooter" />
            <PagerStyle CssClass="gridpager" />
            <SelectedRowStyle CssClass="gridselectdrow" />
            <HeaderStyle CssClass="gridheader" />
            <RowStyle CssClass="gridrow" />
        </asp:GridView>
        </center>
         <asp:HiddenField id="HiddenField2" runat="server"></asp:HiddenField> 
    </asp:Panel>

</asp:Content>

