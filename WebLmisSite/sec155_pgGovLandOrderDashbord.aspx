<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="sec155_pgGovLandOrderDashbord.aspx.cs" Inherits="pgGovLandOrderDashbord" %>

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

    <br />

    <div class="row">
        <center>
            आदेश क्रमांक : &nbsp;<asp:DropDownList ID="ddlOrderNo" runat="server" CssClass="form_drp" AutoPostBack="True" OnSelectedIndexChanged="ddlOrderNo_SelectedIndexChanged"></asp:DropDownList>
        </center>
    </div>
    <br />

    <div class="row">

                    <center>
                   
     
            
                <asp:GridView ID="gdvGovLandOrder" runat="server" CssClass="grid" BackColor="#DAE5F4" AutoGenerateColumns="False" Font-Names="Sakal Marathi" OnSelectedIndexChanged="gdvGovLandOrder_SelectedIndexChanged">
                    <Columns>
                    
                        <asp:TemplateField HeaderText="निवडा" meta:resourcekey="TemplateFieldResource1">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged" Text="बघणे"
                                                    onclick="CheckOne(this)" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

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
                        <asp:TemplateField  HeaderText="आदेश क्रमांक">
                                            <ItemTemplate>
                                                <asp:Label ID="lblorderno" runat="server" Text='<%# Eval("order_no") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                          
                         <asp:TemplateField HeaderText="आदेश दस्तऐवज">
                                            <ItemTemplate>
                                                 <asp:Label ID="lblfilename" runat="server" Text='<%# Eval("file_name") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>                                             
                                            </ItemTemplate>
                                        </asp:TemplateField>
                         <asp:TemplateField  HeaderText="सर्व्हे क्रमांक">
                                            <ItemTemplate>
                                                <asp:Label ID="lblsurveyno" runat="server" Text='<%# Eval("survey_no") %>' CssClass="form_lbl"
                                                    meta:resourcekey="lblccodeResource1"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                      <%--  <asp:CommandField SelectText="काढणे" ShowSelectButton="True" />--%>
                    </Columns>
                     <FooterStyle CssClass="gridfooter" />
                                    <PagerStyle CssClass="gridpager" />
                                    <SelectedRowStyle CssClass="gridselectdrow" BackColor="#FF80FF" BorderColor="#400000" />
                                    <HeaderStyle CssClass="gridheader1" />
                                    <RowStyle CssClass="gridrow" />
                </asp:GridView>
                        </center>
                         

    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server"></asp:UpdatePanel>
</asp:Content>

