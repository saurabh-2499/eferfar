<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgform1cUpdation.aspx.cs" Inherits="pgTenureChanges" %>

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


    <script language="javascript" type="text/javascript">
        function confirm_save() {

            if (!confirm('निवडलेल्या सर्व्हे क्रमांकाची भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे केलेले वर्गीकरण आपणास कन्फर्म करायचे आहे का ? करायचे असल्यास OK क्लिक करा.करायचे नसल्यास Cancel क्लिक करा.')) {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "notOk";
                document.forms[0].appendChild(confirm_value);
                alert('कृपया, योग्य सर्व्हे क्रमांक निवडुन साठवा करा.');
                return false;
            }
            else {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "Ok";
                document.forms[0].appendChild(confirm_value);
                return true;
            }
           
        }


        function confirm_ot_save() {

            if (!confirm('निवडलेल्या सर्व्हे क्रमांकाची भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करायचे आहे का ? करायचे असल्यास OK क्लिक करा. करायचे नसल्यास Cancel क्लिक करा.')) {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "notOk";
                document.forms[0].appendChild(confirm_value);
                alert('कृपया, योग्य सर्व्हे क्रमांक निवडुन साठवा करा.');
                return false;
            }
            else {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                confirm_value.value = "Ok";
                document.forms[0].appendChild(confirm_value);
                return true;
            }

        }

    </script>
    

    <%-- <asp:Panel ID="Panel2" runat="server" Height="90%" Width="100%"  BorderColor="White"
        BorderWidth="1px">--%>
        <div >
            <br />

<%--                <asp:Label ID="Label1"  runat="server" Font-Names="Sakal Marathi" Text="टीप : खाली दर्शिविलेल्या यादी मधील, चुकीने नोंदविलेल्या भोगवटदार वर्ग-१ चा उपप्रकार निरंक करायचा आहे ते सर्व्हे क्रमांक निवडुन , 'भोगवटदार वर्ग-१ चा उपप्रकार व इतर आधिकारातील तपशील निरंक करणे' या बटणावर क्लिक करावे."  Font-Bold="True"  ForeColor="RED"></asp:Label><br />
                <asp:Label ID="Label2"  runat="server" Font-Names="Sakal Marathi" Text="खाली दर्शिविलेल्या यादी मधील, चुकीने नोंदविलेल्या फक्त इतर आधिकारातील तपशील निरंक करायचा आहे ते सर्व्हे क्रमांक निवडुन,'भोगवटदार वर्ग-१ चा उपप्रकार कायम ठेवुन फक्त इतर आधिकारातील तपशील निरंक करणे' या बटणावर क्लिक करावे." ForeColor="blue"  Visible = "True"  Font-Bold="True" ></asp:Label>--%>
        </div>
        
        <div class="container">
           
            <br />

            <asp:radiobuttonlist runat="server" ID="rdbForm1C" AutoPostBack="True" OnSelectedIndexChanged="rdbForm1C_SelectedIndexChanged">
                  <asp:ListItem>भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे केलेले वर्गीकरण कन्फर्म करणे </asp:ListItem>
                  <asp:ListItem>भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करणे </asp:ListItem>
            </asp:radiobuttonlist>

            <div class="row">

            </div>

            <div class="row">
             
                <div class="col-md-5">
                    <asp:GridView ID="gdvSurvey" runat="server" AutoGenerateColumns="False"
                         TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4"
                        AllowPaging="True" OnPageIndexChanging="gdvSurvey_PageIndexChanging" OnRowCommand="gdvSurvey_RowCommand" PageSize="20"  >
                        <PagerSettings FirstPageText="First" LastPageText="Last" />
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:CheckBox runat="server" ID="checkAll" Text="निवडा" Visible="false"  onclick="checkAll(this);"/>
                                    <asp:Label ID="Label5" runat="server" Text=" निवडा "  width="2%"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="CheckBox1" Visible="true"  />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट क्रमांक" >
                                <ItemTemplate>
                                    &nbsp;<asp:Label ID="lblSurvey_no" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="भूधारणा प्रकार ">
                                <ItemTemplate>
                                    <asp:Label ID="lblTenure" runat="server" Text='<%# Bind("tenure_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:TemplateField>
                              <asp:TemplateField HeaderText="नियंत्रित सत्ता प्रकार ">
                                <ItemTemplate>
                                   &nbsp; <asp:Label ID="lblSubTenure" runat="server" Text='<%# Bind("discription") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="७/१२ वरील इतर आधिकारामध्ये दिसणारा तपशील">
                                <ItemTemplate>
                                   &nbsp; <asp:Label ID="lblOtherRightText" runat="server" Text='<%# Bind("tenure_sub_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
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

            <div class="row">
                <center>
                <asp:Button ID="btnNiyantritSattaPrakar" runat="server" Text="नियंत्रित सत्ता प्रकार निवडणे" CssClass="form_lbl" Enabled="False" OnClick="btnNiyantritSattaPrakar_Click" Visible="False" />
                    </center>
            </div>
            <br />


            <div class="row">
              &nbsp;<asp:Label ID="lbl1ctype" runat="server" Text="नियंत्रित सत्ता प्रकार :" CssClass="form_lbl" Visible="False"></asp:Label> &nbsp;&nbsp; <asp:DropDownList ID="dd1ctype" runat="server" CssClass="form_txt_160" OnSelectedIndexChanged="dd1ctype_SelectedIndexChanged" AutoPostBack="True" AppendDataBoundItems="True" CausesValidation="True"></asp:DropDownList>
                <br/>
            </div>
            <br />


        





            <center>
                                    <asp:Button ID="btn1CSave" TabIndex="4" OnClick="btn1CSave_Click" runat="server" Text="भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१ क) साठीचे केलेले वर्गीकरण कन्फर्म करणे " CssClass="form_lbl" ToolTip="भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे केलेले वर्गीकरण कन्फर्म  करण्यासाठी येथे क्लिक करा." OnClientClick="return confirm_save(click);" Enabled="False"></asp:Button>&nbsp;&nbsp;
            &nbsp;&nbsp;
                <asp:Button ID="btn1CClassificationSave" TabIndex="4" OnClick="btn1CClassificationSave_Click" runat="server" Text="भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१ क) साठीचे वर्गीकरण करणे" CssClass="form_lbl" ToolTip="भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१ क) साठीचे वर्गीकरण करण्यासाठी येथे क्लिक करा." OnClientClick="return confirm_ot_save(click);" Enabled="False"></asp:Button>&nbsp;&nbsp;
            &nbsp;&nbsp;
                <asp:Button ID="btnCan" runat="server" Text="रद्द करा" Font-Bold="true" CssClass="form_lbl" OnClick="btnCan_Click"  Enabled="false"/>
            &nbsp;</center>
             <br />
             <div id="div_bhudharna" class="ontop"></div>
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

