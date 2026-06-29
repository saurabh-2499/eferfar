<%@ Page Language="C#" AutoEventWireup="true"  CodeFile="sec155_pgOtherRightsCodeChangeConfirm.aspx.cs" Inherits="pgOtherRightsCodeChangeConfirm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
    <script type="text/javascript">
        function AreYouSure() {
            var confirm_value = document.createElement("INPUT");
            confirm_value.type = "hidden";
            confirm_value.name = "confirm_value";             
            if (confirm("निवडलेल्या सर्व सर्व्हे क्रमांकांसाठी काम संपल्याची घोषणा करावयाची आहे असल्यास OK बटन क्लिक करा अन्यथा Cancel बटन क्लिक करा")) {
                confirm_value.value = "Y";
            } else {
                confirm_value.value = "N";
            }
            document.forms[0].appendChild(confirm_value);
        }
        </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
           <center>
        <asp:Label ID="lblHeader" runat="server" CssClass="form_lbl" BackColor="#CCCCFF" Font-Bold="True" Font-Names="Sakal Marathi" Font-Size="Large"></asp:Label>
               <br />
        <br />
     
    <asp:GridView ID="gdv_orcodeConfirm" runat="server" AutoGenerateColumns="False" CellPadding="1"           
            BorderStyle="Solid" BorderWidth="1px" CellSpacing="3" OnRowDataBound ="RowDataBound" >
            <FooterStyle />
            <RowStyle />
            <PagerStyle VerticalAlign="Top" />
            <SelectedRowStyle />
            <HeaderStyle VerticalAlign="Top" />
            <Columns>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left">
                            <HeaderTemplate>
                               निवडा <asp:CheckBox ID="checkAll" runat="server" onclick="checkAll(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="CheckBox1" runat="server" onclick="Check_Click(this)" />
                            </ItemTemplate>
                        </asp:TemplateField>
                <asp:TemplateField HeaderText="फेरफार क्रमांक" HeaderStyle-Font-Names="Sakal Marathi">
                    <ItemTemplate>
                        <asp:Label ID="lblMutNo" runat="server" Enabled="true" Text='<%# Eval("mut_no") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>  
                <asp:TemplateField HeaderText="सर्व्हे क्रमांक" HeaderStyle-Font-Names="Sakal Marathi">
                    <ItemTemplate>
                        <asp:Label ID="lblpins" runat="server" Enabled="true" Text='<%# Eval("pins") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>              
                <asp:TemplateField  HeaderText="इतर अधिकाराचा प्रकार" HeaderStyle-Font-Names="Sakal Marathi">
                    <ItemTemplate>
                        <asp:Label ID="lblold_orname" runat="server" Enabled="true" Text='<%# Eval("old_orname") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="इतर अधिकाराचा उपप्रकार" HeaderStyle-Font-Names="Sakal Marathi">
                    <ItemTemplate>
                        <asp:Label ID="lblold_orsubname" runat="server" Enabled="true" Text='<%# Eval("old_orsubname") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField  HeaderText="इतर अधिकाराचा प्रकार (नवीन)" HeaderStyle-Font-Names="Sakal Marathi">
                    <ItemTemplate>
                        <asp:Label ID="lblnew_orname" runat="server" Enabled="true" Text='<%# Eval("new_orname") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="इतर अधिकाराचा उपप्रकार (नवीन)" HeaderStyle-Font-Names="Sakal Marathi">
                    <ItemTemplate>
                        <asp:Label ID="lblnew_orsubname" runat="server" Enabled="true" Text='<%# Eval("new_orsubname") %>'
                            CssClass="form_lbl"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>
            </Columns> 
               
        </asp:GridView>
         <asp:Repeater ID="rptPager" runat="server">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkPage" runat="server" CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' Font-Size="Large" OnClick="Page_Changed" Text='<%#Eval("Text") %>'></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:Repeater> 
               <br />
               <br />
               <asp:Button  ID="btnsave" runat ="server" Text="साठवा" Font-Names="Sakal Marathi" OnClick="btnsave_Click" OnClientClick="AreYouSure();"/>
           </center>
    </div>
    </form>
</body>
</html>
