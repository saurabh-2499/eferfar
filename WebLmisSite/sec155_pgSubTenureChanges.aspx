<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgSubTenureChanges.aspx.cs" Inherits="pgTenureChanges" %>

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

            if (!confirm('निवडलेल्या सर्व्हे क्रमांकाची उपभूधारणा व इतर आधिकारातील सदर तपशील आपणास काढायचा आहे का ? काढायचा असल्यास OK क्लिक करा. काढायचा नसल्यास Cancel क्लिक करा.')) {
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

            if (!confirm('निवडलेल्या सर्व्हे क्रमांकाचा फक्त इतर आधिकारातील सदर तपशील आपणास काढायचा आहे का ? काढायचा असल्यास OK क्लिक करा. काढायचा नसल्यास Cancel क्लिक करा.')) {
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
        <div>
            <br />

                <asp:Label ID="Label1"  runat="server" Font-Names="Sakal Marathi" Text="टीप : खाली दर्शिविलेल्या यादी मधील, चुकीने नोंदविलेल्या भोगवटदार वर्ग-१ चा उपप्रकार निरंक करायचा आहे ते सर्व्हे क्रमांक निवडुन , 'भोगवटदार वर्ग-१ चा उपप्रकार व इतर आधिकारातील तपशील निरंक करणे' या बटणावर क्लिक करावे."  Font-Bold="True"  ForeColor="RED"></asp:Label><br />
                <asp:Label ID="Label2"  runat="server" Font-Names="Sakal Marathi" Text="खाली दर्शिविलेल्या यादी मधील, चुकीने नोंदविलेल्या फक्त इतर आधिकारातील तपशील निरंक करायचा आहे ते सर्व्हे क्रमांक निवडुन,'भोगवटदार वर्ग-१ चा उपप्रकार कायम ठेवुन फक्त इतर आधिकारातील तपशील निरंक करणे' या बटणावर क्लिक करावे." ForeColor="blue"  Visible = "True"  Font-Bold="True" ></asp:Label>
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
                             <asp:TemplateField HeaderText="भूधारणा प्रकार ">
                                <ItemTemplate>
                                    <asp:Label ID="lblTenure" runat="server" Text='<%# Bind("old_tenure_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                              <asp:TemplateField HeaderText="उपभूधारणा प्रकार ">
                                <ItemTemplate>
                                   &nbsp; <asp:Label ID="lblSubTenure" runat="server" Text='<%# Bind("old_sub_tenure_name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="इतर आधिकारातील तपशील">
                                <ItemTemplate>
                                   &nbsp; <asp:Label ID="lblOtherRightText" runat="server" Text='<%# Bind("new_sub_tenure_name") %>'></asp:Label>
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
            <center>
                                    <asp:Button ID="btnSubTenureSave" TabIndex="4" OnClick="btnTenureSave_Click" runat="server" Text="भोगवटदार वर्ग-१ चा उपप्रकार व इतर आधिकारातील तपशील निरंक करणे " CssClass="form_lbl" ToolTip="भोगवटदार वर्ग-१ चा उपप्रकार व इतर आधिकारातील तपशील निरंक करण्यासाठी येथे क्लिक करा." OnClientClick="return confirm_save(click);"></asp:Button>&nbsp;&nbsp;
            &nbsp;&nbsp;
                <asp:Button ID="btnOtherRightSave" TabIndex="4" OnClick="btnOtherRightSave_Click" runat="server" Text="भोगवटदार वर्ग-१ चा उपप्रकार कायम ठेवुन फक्त इतर आधिकारातील तपशील निरंक करणे " CssClass="form_lbl" ToolTip="फक्त इतर आधिकारातील तपशील निरंक करण्यासाठी येथे क्लिक करा." OnClientClick="return confirm_ot_save(click);"></asp:Button>&nbsp;&nbsp;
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

