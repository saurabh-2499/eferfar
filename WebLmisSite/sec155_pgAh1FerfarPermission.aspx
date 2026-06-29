<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="sec155_pgAh1FerfarPermission.aspx.cs" Inherits="pgAreaUnitCorrectSurvey" %>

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


    <div class="clear_br">

    </div>

    

    <div class="row">
        &nbsp;<asp:Label ID="Label2" runat="server" Text="टीप. १) सदर गावातील, कृषिक ७/१२ चे क्षेत्र २० हेक्टर पेक्षा जास्त अथवा अकृषिक ७/१२ चे क्षेत्र ९९ आर पेक्षा जास्त असलेले सर्व सर्व्हे क्रमांक खालील यादीत दिसतील." Font-Bold="False" ForeColor="#6600CC" Font-Names="Sakal Marathi"></asp:Label><br />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;<asp:Label ID="Label1" runat="server" Text="२) निवडलेला सर्व्हे क्रमांक अहवाल १ मध्ये असल्यास, खातेदारांची क्षेत्र हे गाव नमुना ७ वरील क्षेत्रापेक्षा पटीने जास्त नसेल तरच तो सर्व्हे क्रमांक साठवता येतील. क्षेत्राचा फरक पटीने जास्त असल्यास ते सर्व्हे/गट क्रमांक साठवता येणार नाहीत." Font-Bold="False" ForeColor="Red" Font-Names="Sakal Marathi"></asp:Label><br />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;<asp:Label ID="Label3" runat="server" Text="३) निवडलेल्या सर्व्हे क्रमांकावर क्षेत्र व एकक यांची तफावत असल्यास सदर सर्व्हे/गट क्रमांक साठवता येणार नाहीत." ForeColor="Red" Font-Names="Sakal Marathi"></asp:Label><br />    
                                                  
    </div>
    <br />
    <div class="row">
        &nbsp;&nbsp;<asp:Label ID="lblSurveyNoDisp" runat="server" Text="सर्व्हे क्रमांक : " CssClass="form_lbl" Font-Names="Sakal Marathi"></asp:Label>&nbsp;&nbsp;<asp:DropDownList ID="drpSurveyNo" runat="server" CssClass="form_drp" Font-Names="Sakal Marathi" AutoPostBack="True" OnSelectedIndexChanged="drpSurveyNo_SelectedIndexChanged">
        </asp:DropDownList>&nbsp;&nbsp;<asp:Label ID="lblSurveySelectedDisp" runat="server" Text="निवडलेला सर्व्हे क्रमांक :" CssClass="form_lbl" Font-Names="Sakal Marathi" Visible="false"></asp:Label> &nbsp;&nbsp;<asp:Label ID="lblSurveySelcted" runat="server" Text=""  CssClass="form_lbl" Font-Names="Sakal Marathi" Visible="false"></asp:Label>
        &nbsp;&nbsp;<asp:Button ID="btnSearch" runat="server" Text=" पुढे  जा"  CssClass="form_lbl" Font-Names="Sakal Marathi" OnClick="btnSearch_Click"/>
    </div>
    <br />

 
         <div class="row">
             
                <div class="col-md-5">
                    <asp:GridView ID="gdvSurvey" runat="server" AutoGenerateColumns="False"
                         TabIndex="2" CssClass="grid_dark" BackColor="#DAE5F4"
                        AllowPaging="True" OnPageIndexChanging="gdvSurvey_PageIndexChanging" OnRowCommand="gdvSurvey_RowCommand" PageSize="15" OnSelectedIndexChanged="gdvSurvey_SelectedIndexChanged"  >
                        <PagerSettings FirstPageText="First" LastPageText="Last" />
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:CheckBox runat="server" ID="checkAll" Visible="false" Text=" निवडा "   onclick="checkAll(this);" />
                                    <asp:Label ID="Label5" runat="server" Text=" निवडा " Visible="True"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="CheckBox1" Visible="true"   />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="सर्व्हे/गट क्रमांक">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_no" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="प्रकार">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_type" runat="server" Text='<%# Bind("type") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="७ वरील क्षेत्र">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_area" runat="server" Text='<%# Bind("area") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="भोगवटदारांच्या नावासमोरील क्षेत्र">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_area7k" runat="server" Text='<%# Bind("area7k") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="एकक">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurvey_unit" runat="server" Text='<%# Bind("unit") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="ग्राम महसूल अधिकारी शेरा">
                                <ItemTemplate>
                                   <asp:CheckBox runat="server" ID="CheckBox_talathi_remark" Visible="true" onclick="Check_Click(this)"  />
                                    <asp:Label ID="lblSurvey_talathi_remark" runat="server" Text='<%# Bind("talathi_remark") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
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
    <divlass="clear_br">
                                <center>
                                    <asp:Button ID="btnAreaUnitCorrectSave" TabIndex="4" OnClick="btnAreaUnitCorrectSave_Click" runat="server" Text="माहिती साठवा" CssClass="form_lbl" ToolTip="माहिती साठवा" Width="189px" Enabled="false"></asp:Button>&nbsp;
                        <asp:Button ID="btnCancel"  runat="server" Visible="false" Text="रद्द करा" CssClass="form_lbl" ToolTip="रद्द करा" OnClick="btnCancel_Click"></asp:Button>
                                    <asp:Button ID="btnback" OnClick="btnback_Click" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा"></asp:Button>
                                </center>
                            </div> 
       
</asp:Content>

