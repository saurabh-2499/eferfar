<%@ Page Language="C#" MasterPageFile="InnerMaster.master" AutoEventWireup="true" Async="true" MaintainScrollPositionOnPostback="true"
     CodeFile="notice_pgLrMutationEntry.aspx.cs" Inherits="pgLrMutationEntry" Title=".::डिजिटल इंडिया भूमी अभिलेख आधुनिकीकरण कार्यक्रम (DILRMP),महाराष्ट्र राज्य::."
    %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ OutputCache Location="None" VaryByParam="None" %>
<%--<%@ Register Assembly="CrystalDecisions.Web, Version=10.2.3600.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
    
    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
        <%-- /////09-12-2025 start--%>
        <div>
            <rsweb:ReportViewer ID="rptNotice9" runat="server" Width="1200px" Height="800px" Font-Names="Verdana" Font-Size="8pt" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Visible="False"  FontStyle="Italic">
            </rsweb:ReportViewer>
        </div>
  <%--  ////end--%>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

         <style type="text/css">
    .modalBackground {
        position: fixed;
        top: 0;
        left: 0;
        background-color: rgba(0,0,0,0.5);
        width: 100%;
        height: 100%;
        z-index: 1000;
    }

    .popupPnl_notice9 {
        position: fixed;
        top: 50%;
        left: 50%;
        transform: translate(-50%, -50%);
        background-color: #EFEFEF;
        border: 1px solid #888;
        z-index: 1001;
        padding: 20px;
        display: none;
        box-shadow: 0 0 15px rgba(0,0,0,0.5);
    }

     </*%-- /////09-12-2025 start--%>*/
       .btn-disabled {
    pointer-events: none !important;
    color: gray !important;
    cursor: not-allowed !important;
    text-decoration: none !important;
}
     /*///end*/

</style>
   <style>
     .overlay {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background-color: rgba(0,0,0,0.5);
    z-index: 999;
}

.popup {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    background: white;
    padding: 20px;
    width: 800px;
    z-index: 1000;
    border-radius: 5px;
}
.close-btn {
    float: right;
}

    </style>         
             <script type="text/javascript" language="javascript">
                 function showPopup() {
                     //alert("openpopup");
                     document.getElementById('<%= pnlNtcPanel.ClientID %>').style.display = 'block';
            document.getElementById('<%= pnlOverlay.ClientID %>').style.display = 'block';
        }

        function closePopup() {
            document.getElementById('<%= pnlNtcPanel.ClientID %>').style.display = 'none';
                    document.getElementById('<%= pnlOverlay.ClientID %>').style.display = 'none';
                }
            </script>
    <a id="MainContent" name="MainContent"></a>
    <div id="page_header">
        </div>
    <asp:Panel ID="pnlTransaction" runat="server" ScrollBars="Both" CssClass="bs_pnl">
        <asp:GridView ID="gvTransaction" runat="server" AutoGenerateColumns="False" PageSize="15"
            ShowFooter="True" OnSelectedIndexChanging="gvTransaction_SelectedIndexChanging"
            CssClass="grid_dark" OnRowEditing="gvTransaction_RowEditing" OnRowDeleting="gvTransaction_RowDeleting">
            <PagerSettings LastPageText="Last" />
            <Columns>
                <asp:CommandField ShowSelectButton="True" SelectText="निवडा " />
                <asp:TemplateField HeaderText="censuscode" Visible="False">
                    <ItemTemplate>
                        <asp:Label ID="lblvillagecode" runat="server" Text='<%# Bind("censuscode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="गावांचे नांव" Visible="False">
                    <ItemTemplate>
                        <asp:Label ID="lblvillagename" runat="server" Text='<%# Bind("village_name") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="फेरफार क्रं. - दिनांक">
                    <ItemTemplate>
                        <asp:Label ID="lbldocnoyear" runat="server" Text='<%# Bind("docnoyear") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="फ़ेरफ़ाराचे नाव">
                    <ItemTemplate>
                        <asp:Label ID="lblmutname" runat="server" Text='<%# Bind("mut_name") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lbltype" runat="server" Text='<%# Bind("mut_type") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:CommandField ShowDeleteButton="True" Visible="False" DeleteText="डाउनलोड" HeaderText="डाउनलोड">
                    <HeaderStyle Font-Size="Small" HorizontalAlign="Center" />
                    <ItemStyle Font-Size="Small" HorizontalAlign="Center" />
                </asp:CommandField>
                <asp:CommandField EditText="अपलोड" HeaderText="अपलोड" Visible="False" ShowEditButton="True">
                    <HeaderStyle Font-Size="Small" HorizontalAlign="Center" />
                    <ItemStyle Font-Size="Small" HorizontalAlign="Center" />
                </asp:CommandField>
            </Columns>
            <FooterStyle CssClass="gridfooter" />
            <PagerStyle CssClass="gridpager" />
            <SelectedRowStyle CssClass="gridselectdrow" />
            <HeaderStyle CssClass="gridheader" />
            <RowStyle CssClass="gridrow" />
        </asp:GridView>
    </asp:Panel>
    <br />
    <asp:Label ID="lblSeller" runat="server" CssClass="form_lbl_color_underline" Text="फ़ेरफ़ार नोंदणीकामी हितसबंधित व्यक्तींची नावे"></asp:Label><br />    
    <asp:Panel ID="Panel1" runat="server" ScrollBars="Both" CssClass="bs_pnl">
    
        <script type="text/javascript" language="javascript">
            function CheckAllEmp(Checkbox) {
                var GridVwHeaderChckbox = document.getElementById("<%=gvPartyDetails.ClientID %>");
            for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                try {
                    if (GridVwHeaderChckbox.rows[i].cells[2].getElementsByTagName("SPAN")[0].innerHTML != 'चावडीवर नोटीस प्रदर्शित केल्याची तारीख') {
                        GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = Checkbox.checked;
                    }
                }
                catch (Ex)
                { }

            }
        }
        </script>
<%--        <script type="text/javascript">
            function SelectOnlyOne() {
                alert("grid enter");

                var grid = document.getElementById('<%= gvPartyDetails.ClientID %>');
                var inputs = grid.getElementsByTagName("input");

                for (var i = 0; i < inputs.length; i++) {
                    if (inputs[i].type == "CheckBox1" && inputs[i] != checkbox) {
                        alert("checkbox1" + inputs[i].checked);
                        inputs[i].checked = false;
                    }
                }

<%--            var grid = document.getElementById('<%= gvPartyDetails.ClientID %>');
            if (!grid) {
                //   alert("Grid element not found");
                return;
            }
            var rows = grid.getElementsByTagName("tr");
            for (var i = 1; i < rows.length; i++) {
                var row = rows[i];
                var rowCheckbox = row.querySelector("input[type='checkbox'][id*='CheckBox1']");
                if (rowCheckbox) {
                    alert("checked status " + rowCheckbox);
                    rowCheckbox.checked = isChecked;
                }
                else
                {

                }
            }
            }
        </script>--%>
    <script>
        //start
      

        function CheckAllEmp2(headerCheckbox) {

            var grid = document.getElementById("<%= gvPartyDetails.ClientID %>");
           var headerCell = headerCheckbox.parentNode;

           // Get column index
           var columnIndex = headerCell.cellIndex;

           // Loop through rows (skip header = index 0)
           for (var i = 1; i < grid.rows.length; i++) {

               var cell = grid.rows[i].cells[columnIndex];

               if (cell) {
                   var inputs = cell.getElementsByTagName("input");

                   for (var j = 0; j < inputs.length; j++) {
                       if (inputs[j].type === "checkbox" && !inputs[j].disabled) {
                           inputs[j].checked = headerCheckbox.checked;
                       }
                   }
               }
           }
       }

          function CheckAllEmp4(Checkbox) {
              debugger;
              var GridVwHeaderChckbox = document.getElementById("<%=gvPartyDetails.ClientID %>");
             GridVwHeaderChckbox.rows[0].cells[0].getElementsByTagName("INPUT")[0].checked = false;


             for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                 if (Checkbox.checked) {
                     if (GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].disabled != true) {
                         GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].checked = true;
                         //GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = myNamespace.round((Number(GridVwHeaderChckbox.rows[i].cells[12].getElementsByTagName("SPAN")[0].innerHTML) / 10000), 4) + ' ' + GridVwHeaderChckbox.rows[i].cells[11].getElementsByTagName("SPAN")[0].innerHTML;
                         //GridVwHeaderChckbox.rows[i].style.backgroundColor = '#6BA225';
                         GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;
                         //GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = true;
                     }
                 }
                 else {
                     GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].checked = false;
                     //GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = '';
                     //GridVwHeaderChckbox.rows[i].style.backgroundColor = '';
                     //GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;
                 }
             }
         }


        function CheckOneSQM10000(Checkbox) {
            var GridVwHeaderChckbox = document.getElementById("<%=gvPartyDetails.ClientID %>");

             GridVwHeaderChckbox.rows[0].cells[0].getElementsByTagName("INPUT")[0].checked = false;




             for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {

                 if (Checkbox == GridVwHeaderChckbox.rows[i].cells[14].getElementsByTagName("INPUT")[0]) {
                     if (Checkbox.checked) {
                       //  GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = true;
                         GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;
                         GridVwHeaderChckbox.rows[i].style.backgroundColor = '#6BA225';
                       //  GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = myNamespace.round((Number(GridVwHeaderChckbox.rows[i].cells[12].getElementsByTagName("SPAN")[0].innerHTML) / 10000), 4) + ' ' + GridVwHeaderChckbox.rows[i].cells[11].getElementsByTagName("SPAN")[0].innerHTML;
                     }
                     else {
                         //GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = '';
                         //GridVwHeaderChckbox.rows[i].style.backgroundColor = '';
                         //GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;
                     }
                 }
             }
         }


         function CheckOne(Checkbox) {
             var GridVwHeaderChckbox = document.getElementById("<%=gvPartyDetails.ClientID %>");

             for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {

                 if (Checkbox == GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0]) {
                     if (Checkbox.checked) {
                         GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;
                     }
                     else {
                         //GridVwHeaderChckbox.rows[i].cells[15].getElementsByTagName("SPAN")[0].innerHTML = '';
                         //GridVwHeaderChckbox.rows[i].style.backgroundColor = '';
                         //GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;
                         GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;
                         GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].checked = false;

                     }
                 }
             }
         }


        //end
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

        /////09-12-2025 start
        function myconfirmbox() {
            var form = document.forms[0];
            var confirmField = form.querySelector("input[name='confirm_value']");

            // If hidden input doesn't exist, create it
            if (!confirmField) {
                confirmField = document.createElement("input");
                confirmField.type = "hidden";
                confirmField.name = "confirm_value";
                form.appendChild(confirmField);
            }

            if (confirm("नोटीस तयार झाल्यावर माहिती बदल करू शकत नाही OK बटन क्लिक केल्यास नोटीस तयार होईल Cancel बटन क्लिक केल्यास माहिती मध्ये पुम्हा बदल करू शकता .")) {
                confirmField.value = "genNotice";

                var grid = document.getElementById('<%= gvPartyDetails.ClientID %>');
                if (!grid) {
                    return;
                }
                var rows = grid.getElementsByTagName("tr");
                for (var i = 1; i < rows.length; i++) {
                    var row = rows[i];
                    var btnGenNtc = row.querySelector("input[id*='btnGenNtc'], button[id*='btnGenNtc']");
                    if (btnGenNtc) {
                        __doPostBack(btnGenNtc.name, '');
                    }
                }

            } else {
                // Clear the confirm_value on cancel
                confirmField.value = "";
                //   alert("माहिती बदल करून नोटीस तयार  करणे आवश्यक आहे.");
            }
        }
        //function myconfirmbox(btn) {

        //    // Get clicked row
        //    var row = btn.closest("tr");
        //    if (!row) return false;

        //    var fname = row.getAttribute("data-fname");
        //    alert(fname);
        //    if (fname) fname = fname.trim();

        //    // Skip confirm only for this exact FNAME
        //    var skipConfirm = fname === "चावडीवर नोटीस प्रदर्शित केल्याची तारीख";

        //    var confirmField = document.getElementById("hdnConfirmValue");

        //    if (!skipConfirm) {
        //        var result = confirm("नोटीस तयार झाल्यावर माहिती बदल करू शकत नाही OK बटन क्लिक केल्यास नोटीस तयार होईल Cancel बटन क्लिक केल्यास माहिती मध्ये पुम्हा बदल करू शकता .");
        //        if (!result) return false; // User clicked Cancel
        //    }

        //    // Set hidden field before postback
        //    if (confirmField) confirmField.value = "genNotice";

        //    // Postback only for this row's button
        //    __doPostBack(btn.name, '');

        //    return false; // Prevent default
        //}

        //// Modified generateNotice to handle only the clicked row
        //function generateNotice(row) {

        //    var form = document.forms[0];
        //    var confirmField = form.querySelector("input[name='confirm_value']");

        //    if (!confirmField) {
        //        confirmField = document.createElement("input");
        //        confirmField.type = "hidden";
        //        confirmField.name = "confirm_value";
        //        form.appendChild(confirmField);
        //    }

        //    confirmField.value = "genNotice";

        //    // Find the button in this specific row
        //    var btnGenNtc = row.querySelector("input[id*='btnGenNtc'], button[id*='btnGenNtc']");
        //    if (btnGenNtc) {
        //        __doPostBack(btnGenNtc.name, '');
        //    }
        //}
        function ToggleAllWithCheck(spanElementOrCheckbox) {
            // alert("ToggleAllWithCheck called");

            var isHeaderCheckbox = spanElementOrCheckbox.tagName === "INPUT";
            var isChecked = isHeaderCheckbox ? spanElementOrCheckbox.checked : spanElementOrCheckbox.querySelector("input[type='checkbox']").checked;

            var allowedKeys = document.getElementById('<%= hfAllowedKeys.ClientID %>').value.split(',').map(function (k) { return k.trim(); });
               //  alert(allowedKeys);


            var hfVlgntcgenval = document.getElementById('<%= hfVlgntcgen.ClientID %>');
            if (!hfVlgntcgenval) {
                // alert("hfVlgntcgenval element not found");
                return;
            }

            var allowButtons = hfVlgntcgenval.value === "272500050307610000" || hfVlgntcgenval.value === "272500050307800000";

           var grid = document.getElementById('<%= gvPartyDetails.ClientID %>');
          if (!grid) {
              //   alert("Grid element not found");
              return;
          }

          var alertNames = [];
          var rows = grid.getElementsByTagName("tr");

            // Get header checkbox once
          var headerRow = grid.rows[0];
          if (!headerRow) {
              //   alert("Header row not found");
              return;
          }

          var headerCheckboxes = headerRow.querySelectorAll('input[type="checkbox"]');
          if (headerCheckboxes.length === 0) {
              //   alert("No header checkbox found");
              return;
          }

          var headerCheckbox = headerCheckboxes[0];
            //  alert("Header checkbox checked:", headerCheckbox.checked);

          for (var i = 1; i < rows.length; i++) {

              var row = rows[i];

              var name = row.dataset.name;
              var city = row.querySelector("span[id*='lblPartyCity']");
              var hfInsrtedRecordval = row.querySelector("input[type='hidden'][id*='hfInsrtedRecord']");
              var valueinserted = hfInsrtedRecordval ? hfInsrtedRecordval.value : "";
            //  alert(valueinserted);

              //  alert("Row", i, "dataset.name:", name, "city:", city ? city.innerText : "NO CITY");

              if (headerCheckbox.checked) {
                  var chk = row.cells[0].getElementsByTagName("input")[0];
                  if (chk) chk.checked = true;

                  var col2Checkbox = row.cells[1].querySelector("input[type='checkbox']");
                  if (col2Checkbox) col2Checkbox.checked = false;

                  var rowIndex = row.rowIndex - 1;
                  var hfRwIndxJsbind = row.querySelector("input[type='hidden'][id*='hfRwIndxJsbind']");
                  if (hfRwIndxJsbind) hfRwIndxJsbind.value = rowIndex;

                  if (!name) continue;

                  var key = name.trim();
                //  alert(key);

                  var rowCheckbox = row.querySelector("input[type='checkbox'][id*='CheckBox1']");
                  if (rowCheckbox) {
                      rowCheckbox.checked = isChecked;
                  }

                  var btnEdit = row.querySelector("input[id*='btnEdit'], button[id*='btnEdit']");
                  if (allowButtons) {

                      var button = row.querySelector("input[id*='btnGenNtc'], button[id*='btnGenNtc']");
                  }
                  var hfUpdatedRecordval = row.querySelector("input[type='hidden'][id*='hfUpdatedRecord']");
                  var value = hfUpdatedRecordval ? hfUpdatedRecordval.value : "";
                  if (allowButtons) {
                      if (!rowCheckbox || !button) continue;
                  }
                  else {
                      if (!rowCheckbox) continue;
                  }
                  var matchFound = allowedKeys.some(function (allowed) {
                    //  alert("allowed" + allowed);
                      return allowed === key;
                  });

                  if (matchFound) {
                    //  alert("hi"+name);
                      if (allowButtons) {
                        //  alert(valueinserted);

                          //if (value === "Yes")
                          //{
                          //    alert("yes");
                          //    button.disabled = true;
                          //}
                          if (city && (city.innerText === "" || city.innerText === "--")) {
                              if (btnEdit) btnEdit.disabled = false;
                          } else {
                              if (btnEdit) btnEdit.disabled = true;
                              alertNames.push(name);
                              //  alert("Added alert name:", name);
                          }
                      } else {
                          if (city && (city.innerText === "" || city.innerText === "--")) {
                              if (btnEdit) btnEdit.disabled = false;
                          } else {
                              if (btnEdit) btnEdit.disabled = true;
                              alertNames.push(name);
                              //  alert("Added alert name:", name);
                          }
                      }
                  } else {
                      if (allowButtons) {
                         // alert(valueinserted);
                          //if (value === "Yes") {
                          //    button.disabled = false;
                          //}
                          if (city && (city.innerText === "" || city.innerText === "--")) {
                              if (btnEdit) btnEdit.disabled = false;
                          } else {
                              if (btnEdit) btnEdit.disabled = true;
                              alertNames.push(name);
                              //  alert("Added alert name:", name);
                          }
                      } else {
                          if (city && (city.innerText === "" || city.innerText === "--")) {
                              if (btnEdit) btnEdit.disabled = false;
                          } else {
                              if (btnEdit) btnEdit.disabled = true;
                              // alertNames.push(name);
                              // alert("Added alert name:", name);
                          }
                      }
                  }

                  if (name === "चावडीवर नोटीस प्रदर्शित केल्याची तारीख") {
                      if (allowButtons) {
                          if (button) button.disabled = true;
                          if (btnEdit) btnEdit.disabled = true;
                      }
                  }

              } else {
                  var rowCheckbox = row.querySelector("input[type='checkbox'][id*='CheckBox1']");
                  if (rowCheckbox) rowCheckbox.checked = false;
                  if (allowButtons) {
                      var button = row.querySelector("input[id*='btnGenNtc'], button[id*='btnGenNtc']");
                      if (button) button.disabled = true;
                  }
                  var btnEdit = row.querySelector("input[id*='btnEdit'], button[id*='btnEdit']");
                  if (btnEdit) btnEdit.disabled = true;
              }
          }

            //  alert("Alert names collected:", alertNames);

          if (alertNames.length > 0) {
              alert("सदर नावांवर (" + alertNames.join(", ") + ") नोटीस काढलेली असल्यामुळे माहिती बदल किंवा नष्ट करता येणार नाही ");
          }

            // Temp alert to verify function completes
            // alert("Function execution completed");
      }


    </script>
        <br />
        <br />
        <asp:Label ID="Label2" runat="server" Text="पोस्ट ऑफिस मार्फत नोटिस आपण भरलेल्या पत्यावर येणार असल्या कारणाने योग्य पत्ता पिनकोड आणि मोबाइल नंबर भरून घेणे आवश्यक आहे." Visible="false" ForeColor="Red"  Font-Bold="true"></asp:Label>
        <br />
           <asp:HiddenField ID="hfAllowedKeys" runat="server" />
    <asp:GridView ID="gvPartyDetails" runat="server" AutoGenerateColumns="False" BorderWidth="1px"
        CellPadding="0" CellSpacing="1" Font-Names="Sakal Marathi" Font-Size="Medium"
        OnPageIndexChanging="gvPartyDetails_PageIndexChanging" OnRowCancelingEdit="gvPartyDetails_RowCancelingEdit"
        OnRowCommand="gvPartyDetails_RowCommand" OnRowDataBound="gvPartyDetails_RowDataBound"
        OnRowDeleting="gvPartyDetails_RowDeleting" OnRowEditing="gvPartyDetails_RowEditing"  OnSelectedIndexChanged="gvPartyDetails_SelectedIndexChanged"
        OnRowUpdating="gvPartyDetails_RowUpdating" PageSize="5" ShowFooter="True" Style="font-size: small;
        vertical-align: top; width: 100%" TabIndex="12" Width="502px" CssClass="grid_dark" DataKeyNames="FNAME">
        <PagerSettings FirstPageText="First" LastPageText="Last" />
        <Columns>

            
            <asp:TemplateField HeaderText="">
                 <%--<HeaderTemplate>
                    <%--<asp:CheckBox ID="chkboxheader" onclick="CheckAllEmp(this);" runat="server" Checked="True" AutoPostBack="True" />
                </HeaderTemplate>
                <FooterTemplate>--%>
                 <HeaderTemplate>
                            <asp:CheckBox ID="cbH2" onclick="CheckAllEmp2(this);" Text="नोटीस तयार करण्यासाठी नाव निवडा" runat="server" Visible="false" /> 
                                         <asp:Label ID="lblHeaderTextntcgen" runat="server"  Text="नोटीस तयार करण्यासाठी नाव निवडा"  Visible="false"> </asp:Label>

                             </HeaderTemplate>

                  <ItemTemplate>
                    <asp:CheckBox ID="CheckBox2" Visible="false"  Width="100px" runat="server" Checked="True" />
               <%-- </FooterTemplate>--%>
              
                    <asp:CheckBox ID="CheckBox1" runat="server"  Width="100px"  AutoPostBack="true" OnCheckedChanged="CheckBox1_CheckedChanged" />
                          <asp:HiddenField ID="hfInsrtedRecord" runat="server" Value='<%# Eval("insertedPartyDetailsvalue") %>' />
                       <asp:HiddenField ID="hfRowKey" runat="server" Value='<%# Eval("receiver_name_marathi_eferfar") %>' />
                    <asp:HiddenField ID="hfRwIndxJsbind" runat="server" Value='<%# Eval("partyrowIndex") %>'/>
                     <asp:HiddenField ID="hdnID" runat="server" Value='<%# Eval("FNAME") %>'/>
                     <asp:HiddenField ID="HiddenField1" runat="server" Value='<%# Eval("insertedPartyDetailsvalue") %>' />
                </ItemTemplate>
                 <HeaderStyle Width="5%" CssClass="text-center" />
                <ItemStyle HorizontalAlign="Center" />
            </asp:TemplateField>

       <%--     <asp:TemplateField HeaderText="">
          
                 <HeaderTemplate>
                            <asp:CheckBox ID="cbH2" onclick="CheckAllEmp2(this);" Text="नोटीस तयार करण्यासाठी नाव निवडा" runat="server" /> 
                             </HeaderTemplate>

                  <ItemTemplate>
                    <asp:CheckBox ID="CheckBox2" Visible="false"  Width="100px" runat="server" Checked="True"  onclick="SelectOnlyOne(this);"/>
               </FooterTemplate>
              
                        <asp:CheckBox ID="CheckBox1" runat="server"  Width="100px"  AutoPostBack="true" OnCheckedChanged="CheckBox1_CheckedChanged" CommandArgument='<%# Container.DataItemIndex %>'  />
                    <asp:HiddenField ID="hfRowKey" runat="server" Value='<%# Eval("receiver_name_marathi_eferfar") %>' />
                    <asp:HiddenField ID="hfRwIndxJsbind" runat="server" Value='<%# Eval("partyrowIndex") %>'/>
                     <asp:HiddenField ID="hdnID" runat="server" Value='<%# Eval("FNAME") %>'/>
                     <asp:HiddenField ID="hfInsrtedRecord" runat="server" Value='<%# Eval("insertedPartyDetailsvalue") %>' />

                </ItemTemplate>
                 <HeaderStyle Width="5%" CssClass="text-center" />
                <ItemStyle HorizontalAlign="Center" />
            </asp:TemplateField>--%>

            <asp:TemplateField HeaderText="">
              <%--  <HeaderTemplate>
                 <asp:CheckBox ID="cbH4" onclick="CheckAllEmp4(this);" Text="फेरफाराची माहिती देण्यासाठी नाव निवडा" runat="server" Enabled="false"  Visible="false"/> 
                </HeaderTemplate>--%>
                     <HeaderTemplate>
                      <asp:CheckBox ID="cbH4" onclick="CheckAllEmp2(this);" Text="फेरफाराची माहिती देण्यासाठी नाव निवडा" runat="server"   Visible="false"/> 
                    <asp:Label ID="lblHeaderTextmutinfo" runat="server"  Text="फेरफाराची माहिती देण्यासाठी नाव निवडा" Visible="false"> </asp:Label>
              </HeaderTemplate>
                <ItemTemplate>
                    <asp:CheckBox ID="chkrecord" runat="server" Width="120px" AutoPostBack="true"  OnCheckedChanged="chkrecord_CheckedChanged" />
                </ItemTemplate>
                <HeaderStyle Width="5%" CssClass="text-center" />
                <ItemStyle HorizontalAlign="Center" />
            </asp:TemplateField>

            <asp:TemplateField HeaderText="खाता क्रमांक">
                <EditItemTemplate>
                    <asp:TextBox ID="txtkhatano" runat="server" Text='<%# Bind("khata_no") %>' Width="100px"></asp:TextBox>
                    <%--<asp:RequiredFieldValidator ID="rfvFNameR" runat="server" ControlToValidate="txtFNameR"
                        ErrorMessage="Enter First Name"></asp:RequiredFieldValidator>--%>
                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate></edititemtemplate>
                    <asp:TextBox ID="txtnewkhatano" runat="server" Enabled="false" Visible="false" Width="100px"></asp:TextBox>
                    <%--<asp:RequiredFieldValidator ID="rfvtxtNewFNameR" runat="server" 
                                            ControlToValidate="txtNewFNameR" Enabled="false" 
                                            ErrorMessage="Enter First Name"></asp:RequiredFieldValidator>--%>
                </FooterTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblkhatano" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="प्रथम नांव">
                <EditItemTemplate>
                    <asp:TextBox ID="txtFNameR" runat="server" Text='<%# Bind("FNAME") %>' Width="100px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvFNameR" runat="server" ControlToValidate="txtFNameR"
                        ErrorMessage="Enter First Name"></asp:RequiredFieldValidator>
                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate>
                                        <asp:TextBox ID="txtNewFNameR" runat="server" onkeypress="IsAlphabet(this,event)" Visible="false" Width="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNewFNameR" runat="server" 
                                            ControlToValidate="txtNewFNameR" Enabled="false" 
                                            ErrorMessage="Enter First Name"></asp:RequiredFieldValidator>
                                    </edititemtemplate>
                </FooterTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblPartyFNameR" runat="server" Text='<%# Bind("FNAME") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="वडील/पतीचे नांव">
                <EditItemTemplate>
                    <asp:TextBox ID="txtMiddleNameR" runat="server" Text='<%# Bind("MNAME") %>' Width="100px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvtxtMiddleNameR" runat="server" ControlToValidate="txtMiddleNameR"
                        ErrorMessage="Enter Middle Name"></asp:RequiredFieldValidator>
                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate>
                                        <asp:TextBox ID="txtNewMiddleNameR" runat="server" Visible="false" onkeypress="IsAlphabet(this,event)"
                                            Width="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNewMiddleNameR" runat="server" 
                                            ControlToValidate="txtNewMiddleNameR" Enabled="false" 
                                            ErrorMessage="Enter Middle Name"></asp:RequiredFieldValidator>
                                    </edititemtemplate>
                </FooterTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblPartyMNameR" runat="server" Text='<%# Bind("MNAME") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="आडनांव">
                <EditItemTemplate>
                    <asp:TextBox ID="txtSurNameR" runat="server" Text='<%# Bind("LNAME") %>' Width="100px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvtxtSurNameR" runat="server" ControlToValidate="txtSurNameR"
                        ErrorMessage="Enter Sur Name"></asp:RequiredFieldValidator>
                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate>
                                        <asp:TextBox ID="txtNewSurNameR" runat="server" Visible="false" onkeypress="IsAlphabet(this,event)" Width="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNewSurNameR" runat="server" 
                                            ControlToValidate="txtNewSurNameR" Enabled="false" ErrorMessage="Enter SurName"></asp:RequiredFieldValidator>
                                    </edititemtemplate>
                </FooterTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblPartyLNameR" runat="server" Text='<%# Bind("LNAME") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>
                 <asp:TemplateField HeaderText="शहर">
                <EditItemTemplate>
                    <asp:TextBox ID="txtCitynm" runat="server" Text='<%# Bind("city") %>' Width="100px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvtxtCity" runat="server" ControlToValidate="txtCitynm"
                        ErrorMessage="Enter City Name"></asp:RequiredFieldValidator>
                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate>
                                        <asp:TextBox ID="txtNewCity" runat="server" Visible="false" onkeypress="IsAlphabet(this,event)" Width="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNewCity" runat="server" 
                                            ControlToValidate="txtNewCity" Enabled="false" ErrorMessage="Enter City"></asp:RequiredFieldValidator>
                                    </edititemtemplate>
                </FooterTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblPartyCity" runat="server" Text='<%# Bind("city") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>
           <asp:TemplateField HeaderText="पत्ता ओळ १">
                <EditItemTemplate>
                    <asp:TextBox ID="txtAddressR" runat="server" Text='<%# Bind("Address") %>' Width="500px" TextMode="MultiLine"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvtxtAddressR" runat="server" ControlToValidate="txtAddressR"
                        ErrorMessage="Enter Address  "></asp:RequiredFieldValidator>
                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate>
                                        <asp:TextBox ID="txtNewAddressR" runat="server" Visible="false" onkeypress="IsAlphabet(this,event)" Width="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNewAddressR" runat="server" 
                                            ControlToValidate="txtNewAddressR" Enabled="false" ErrorMessage="Enter Address"></asp:RequiredFieldValidator>
                                    </edititemtemplate>
                </FooterTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblAddressR" runat="server" Text='<%# Bind("Address") %>'></asp:Label>
<%--                    <asp:Label ID="lblAsteriskAddressR" runat="server"  Text="*" ForeColor="Red" Visible="false"> </asp:Label>           --%>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="पत्ता ओळ २">
                <EditItemTemplate>
                    <asp:TextBox ID="txtAddress2R" runat="server" Text='<%# Bind("Address2") %>' Width="500px" TextMode="MultiLine"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvtxtAddress2R" runat="server" ControlToValidate="txtAddress2R"
                        ErrorMessage="Enter Address  "></asp:RequiredFieldValidator>
                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate>
                                        <asp:TextBox ID="txtNewAddress2R" runat="server" Visible="false" onkeypress="IsAlphabet(this,event)" Width="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNewAddress2R" runat="server" 
                                            ControlToValidate="txtNewAddress2R" Enabled="false" ErrorMessage="Enter Address"></asp:RequiredFieldValidator>
                                    </edititemtemplate>
                </FooterTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblAddress2R" runat="server" Text='<%# Bind("Address2") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>

            <asp:TemplateField HeaderText="पिनकोड">
                <EditItemTemplate>
                    <asp:TextBox ID="txtPinCodeR" runat="server" MaxLength="6" Text='<%# Eval("PinCode") %>'
                        Width="50px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvtxtPinCodeR" runat="server" ControlToValidate="txtPinCodeR"
                        ErrorMessage="Enter PIN "></asp:RequiredFieldValidator>
                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate></edititemtemplate>
                    <asp:TextBox ID="txtNewPinCodeR" runat="server" onkeypress="IsDigit(this,event)" MaxLength="6" Visible="false" Width="70px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvtxtNewPinCodeR" runat="server" ControlToValidate="txtNewPinCodeR"
                        Enabled="false" ErrorMessage="Enter PIN"></asp:RequiredFieldValidator>
                    <br />
                </FooterTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblPinCodeR" runat="server" Text='<%# Bind("PinCode") %>'></asp:Label>
                   <%-- <asp:Label ID="lblAsteriskPinCodeR" runat="server"  Text="*" ForeColor="Red" Visible="false"> </asp:Label> --%>               </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>

            <asp:TemplateField HeaderText="ई-मेल">
                <EditItemTemplate>
                    <asp:TextBox ID="txtemailR" runat="server" MaxLength="100" Text='<%# Eval("email") %>'
                        Width="50px"></asp:TextBox>

                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate></edititemtemplate>
                    <asp:TextBox ID="txtNewemailR" runat="server" MaxLength="100" Visible="false" Width="70px"></asp:TextBox>

                    <br />
                </FooterTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblemailR" runat="server" Text='<%# Bind("email") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>

            <asp:TemplateField HeaderText="मोबाईल क्र.">
                <EditItemTemplate>
                    <asp:TextBox ID="txtmobileNoR" runat="server" MaxLength="10" Text='<%# Eval("mobileNo") %>'
                        Width="50px"></asp:TextBox>

                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate></edititemtemplate>
                    <asp:TextBox ID="txtNewmobileNoR" runat="server" MaxLength="10" Visible="false" Width="70px"></asp:TextBox>

                    <br />
                </FooterTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblmobileNoR" runat="server" Text='<%# Bind("mobileNo") %>'></asp:Label>
<%--                    <asp:Label ID="lblAsteriskmobileNoR" runat="server"  Text="*" ForeColor="Red" Visible="false"> </asp:Label>               --%>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>


            <asp:TemplateField HeaderText="उपस्थीत" Visible="False">
                <EditItemTemplate>
                    <asp:CheckBox ID="chkPresentR" runat="server" Text='<%# Bind("IsPresent") %>' Width="30px" />
                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate></edititemtemplate>
                    <asp:CheckBox ID="chkNewPresentR" runat="server" Visible="false" Width="50px" />
                </FooterTemplate>
            </asp:TemplateField>

            <asp:TemplateField ShowHeader="False">
                <EditItemTemplate>
                    <asp:LinkButton ID="LinkButton8" runat="server" CausesValidation="False" CommandName="Update"
                        Text="Update" Width="40px" Visible="false"></asp:LinkButton>
                    <asp:LinkButton ID="LinkButton6" runat="server" CausesValidation="False" CommandName="Cancel"
                        Text="रद्द करा" Width="60px" Visible="false"></asp:LinkButton>
                </EditItemTemplate>
                  <FooterTemplate>
                    <asp:LinkButton ID="LinkButton7" runat="server" CausesValidation="False" CommandName="नविन" CommandArgument='<%# Container.DataItemIndex %>' Text="नविन" Width="70px"></asp:LinkButton>
                    <asp:LinkButton ID="cancel" runat="server" CausesValidation="False" CommandName="रद्द करा"
                        Text="रद्द करा" Width="70px"></asp:LinkButton>
                </FooterTemplate>
                <ItemTemplate>
                    <asp:LinkButton ID="LinkButton8" runat="server" CausesValidation="False" CommandName="Edit"
                        Text="संपादन करा" Width="88px" Visible="False"></asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:CommandField CancelText="रद्द करा" DeleteText="नष्ट करा" EditText="संपादन करा"
                SelectText="निवडा" ShowDeleteButton="True" ShowHeader="True" UpdateText="संपादन करा"
                Visible="False" />
               <asp:TemplateField HeaderText="बदल करा">
                <ItemTemplate>
                 <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-danger" CommandName="Edit" Text="Edit" CausesValidation="false" CommandArgument='<%# Container.DataItemIndex %>'   Foreground="Blue" Background="Transparent" BorderBrush="Transparent"> </asp:Button>
                 <asp:HiddenField ID="hfUpdatedRecord" runat="server" Value='<%# Eval("updatedPartyDetailsvalue") %>' />
                </ItemTemplate>
                <EditItemTemplate>
                <asp:Button ID="btnSaveEdit" runat="server" CssClass="btn btn-danger" CommandName="Update" Text="SaveRecord" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" Visible="false" > </asp:Button>                                                                         
                <asp:Button ID="btnEditCancel" runat="server" CssClass="btn btn-danger" CommandName="EditCancel" Text="CancelEdit" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" Visible="false" > </asp:Button>                                                                         
                </EditItemTemplate>
                <HeaderStyle Width="5%" CssClass="text-center" />
                <ItemStyle HorizontalAlign="Center" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="नोटिस तयार करा">
                <ItemTemplate>
                    <asp:Button ID="btnGenNtc" runat="server" CssClass="form_lbl" CommandName="Generate" CommandArgument='<%# Container.DataItemIndex %>' Text="Generate Notice" CausesValidation="false" Enabled="false" OnClientClick="myconfirmbox(this);" />
                </ItemTemplate>
                <HeaderStyle Width="5%" CssClass="text-center" />
                <ItemStyle HorizontalAlign="Center" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="नोटिस पहाणे">
                <ItemTemplate>
                    <asp:Button ID="btnNtcView" runat="server" Text="View" CssClass="form_lbl"   CommandArgument='<%# Container.DataItemIndex %>' OnCommand="btnNtcView_Command" Enabled="false" />
<%--                   <asp:Button ID="btnNtcDownload" runat="server" Text="Download" CommandArgument='<%# Container.DataItemIndex %>' OnCommand="btnNtcDownload_Command" Visible="false" />--%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="नष्ट करा">
                <ItemTemplate>
                    <span onclick="return confirm('Are yor sure you want to delete selected Record?')">
                                                        <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-danger" CommandName="Delete"  Text="Delete" CausesValidation="false">
                                                                              
                                                        </asp:Button>
                                                    </span>
                </ItemTemplate>
                <HeaderStyle Width="5%" CssClass="text-center" />
                <ItemStyle HorizontalAlign="Center" />
            </asp:TemplateField>
              <asp:TemplateField HeaderText="तयार केलेल्या नोटिस ची स्थिती पहा">
                <ItemTemplate>
                    <asp:Button ID="btnNtcStatus" runat="server" CssClass="form_lbl" CommandName="NoticeStatus" CommandArgument='<%# Container.DataItemIndex %>' Text="Notice Status" CausesValidation="false" Enabled="true" />
                </ItemTemplate>
                <HeaderStyle Width="5%" CssClass="text-center" />
                <ItemStyle HorizontalAlign="Center" />
            </asp:TemplateField>
                   <asp:TemplateField HeaderText="fullname" Visible="False">
                <EditItemTemplate>
                    <asp:TextBox ID="txtFullnmR" runat="server" Text='<%# Bind("receiver_name_marathi_eferfar") %>' Width="100px"></asp:TextBox>
                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate>
                                        <asp:TextBox ID="txtNewFullnmR" runat="server" onkeypress="IsAlphabet(this,event)" Visible="false" Width="100px"></asp:TextBox>
                                    </edititemtemplate>
                </FooterTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblPartyFullnmR" runat="server" Text='<%# Bind("receiver_name_marathi_eferfar") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>
        </Columns>
        <FooterStyle CssClass="gridfooter" />
        <PagerStyle CssClass="gridpager" />
        <SelectedRowStyle CssClass="gridselectdrow" />
        <HeaderStyle CssClass="gridheader" />
        <RowStyle CssClass="gridrow" />
    </asp:GridView>
    </asp:Panel>
    <br/> 
            <asp:Panel ID="pnlPopup" runat="server"
                CssClass="popup"
                Style="display: none;">
                <button type="button" class="close-btn" onclick="closePopup()">X</button>
                <asp:Panel ID="pnlOverlay" runat="server" CssClass="overlay" Style="display: none;" onclick="closePopup()"></asp:Panel>
            </asp:Panel>

           <asp:Panel ID="pnlNtcPanel" runat="server" CssClass="popup" Style="display: none;">
                <asp:Button ID="btnClosePopup" runat="server" Text="X" CssClass="close-btn" OnClientClick="closePopup(); return false;" />
                <h3></h3>
                <asp:GridView ID="grdNtcStatus" runat="server" CssClass="grid" AutoGenerateColumns="False">
                    <Columns>
                        <asp:BoundField DataField="notice_name_eferfar" HeaderText="Notice Name" />
                        <asp:BoundField DataField="notice_generated_on_date_time_eferfar" HeaderText="Notice Generated On" />
                        <asp:BoundField DataField="notice_pushed_to_post_sftp_date_time_eferfar" HeaderText="Notice Pushed At Post Office" />
                        <asp:BoundField DataField="notice_booked_on_eferfar" HeaderText="Notice Booked on" />
                         <asp:BoundField DataField="notice_booked_at_eferfar" HeaderText="Notice Booked at" />
                        <asp:BoundField DataField="notice_delivery_status_eferfar" HeaderText="Notice Delivary Status" />
                        <asp:BoundField DataField="notice_delivery_status_date_time_eferfar" HeaderText="Notice Delivary Date" />
                    </Columns>
                </asp:GridView>
                <p></p>
            </asp:Panel>

<asp:Panel ID="Panel4" runat="server" CssClass="overlay" Style="display:none;" onclick="closePopup()"></asp:Panel>

     
            <asp:Panel ID="Panel2" runat="server" Visible="false" ScrollBars="Both" CssClass="popupPnl_bhudarna"    BackColor="#EFEFEF">
    
   
                <script type="text/javascript">
                    //start
                    function selectAllmember(Checkbox) {
                        debugger;

                        var GridVwHeaderChckbox = document.getElementById("<%=GridView1.ClientID %>");
            GridVwHeaderChckbox.rows[0].cells[1].getElementsByTagName("INPUT")[0].checked = false;


            for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                if (Checkbox.checked) {
                    if (GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].disabled != true) {
                        GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = true;
                        GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].checked = false;

                    }
                }
                else {
                    GridVwHeaderChckbox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = false;

                }
            }
        }

        //end

                </script>
    
                 <center> <br /> 
                      <div class="pnl1-child modal-content-no9"><asp:Label ID="lblareano" runat="server" Text="नमुना ९ नोटीस साठी फाईल अपलोड करा." CssClass="form_b_color"></asp:Label></div><br /></center>
                <div>
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BorderWidth="1px"
        CellPadding="0" CellSpacing="1" Font-Names="Sakal Marathi" Font-Size="Medium"
        OnPageIndexChanging="GridView1_PageIndexChanging" OnRowCancelingEdit="GridView1_RowCancelingEdit"
       
        
        PageSize="5" ShowFooter="True" Style="font-size: small;
        vertical-align: top; width: 100%" TabIndex="12" Width="502px" CssClass="grid_dark">
        <PagerSettings FirstPageText="First" LastPageText="Last" />
        <columns>


            <asp:TemplateField HeaderText="">
                <%--<HeaderTemplate>
                    <%--<asp:CheckBox ID="chkboxheader" onclick="CheckAllEmp(this);" runat="server" Checked="True" AutoPostBack="True" />
                </HeaderTemplate>
                <FooterTemplate>--%>
                 <HeaderTemplate>
                            <asp:CheckBox ID="cbR2" onclick="selectAllmember(this);"   Text="फाईल अपलोड करण्यासाठी नाव निवडा" runat="server" /> 
                             </HeaderTemplate>

                  <ItemTemplate>
                    <asp:CheckBox ID="CheckBox2" Visible="false"  Width="100px" runat="server" Checked="True" />
               <%-- </FooterTemplate>--%>
              
                    <asp:CheckBox ID="CheckBox1" runat="server"  Width="100px"  AutoPostBack="true" OnCheckedChanged="CheckBox1_CheckedChanged" />
                </ItemTemplate>
                 <HeaderStyle Width="5%" CssClass="text-center" />
                <ItemStyle HorizontalAlign="Center" />
            </asp:TemplateField>
 

            
            <asp:TemplateField HeaderText="प्रथम नांव">
                <EditItemTemplate>
                    <asp:TextBox ID="txtFNameR" runat="server" Text='<%# Bind("FNAME") %>' Width="100px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvFNameR" runat="server" ControlToValidate="txtFNameR"
                        ErrorMessage="Enter First Name"></asp:RequiredFieldValidator>
                </EditItemTemplate>
                
                <ItemTemplate>
                    <asp:Label ID="lblPartyFNameR" runat="server" Text='<%# Bind("FNAME") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="वडील/पतीचे नांव">
                <EditItemTemplate>
                    <asp:TextBox ID="txtMiddleNameR" runat="server" Text='<%# Bind("MNAME") %>' Width="100px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvtxtMiddleNameR" runat="server" ControlToValidate="txtMiddleNameR"
                        ErrorMessage="Enter Middle Name"></asp:RequiredFieldValidator>
                </EditItemTemplate>
               
                <ItemTemplate>
                    <asp:Label ID="lblPartyMNameR" runat="server" Text='<%# Bind("MNAME") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="आडनांव">
                <EditItemTemplate>
                    <asp:TextBox ID="txtSurNameR" runat="server" Text='<%# Bind("LNAME") %>' Width="100px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvtxtSurNameR" runat="server" ControlToValidate="txtSurNameR"
                        ErrorMessage="Enter Sur Name"></asp:RequiredFieldValidator>
                </EditItemTemplate>
                <FooterTemplate>
                    <edititemtemplate>
                                        <asp:TextBox ID="txtNewSurNameR" runat="server" Visible="false" onkeypress="IsAlphabet(this,event)" Width="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNewSurNameR" runat="server" 
                                            ControlToValidate="txtNewSurNameR" Enabled="false" ErrorMessage="Enter SurName"></asp:RequiredFieldValidator>
                                    </edititemtemplate>
                </FooterTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblPartyLNameR" runat="server" Text='<%# Bind("LNAME") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>
          
            

        </columns>
        <FooterStyle CssClass="gridfooter" />
        <PagerStyle CssClass="gridpager" />
        <SelectedRowStyle CssClass="gridselectdrow" />
        <HeaderStyle CssClass="gridheader" />
        <RowStyle CssClass="gridrow" />
    </asp:GridView>
                </div>

               <asp:Panel runat="server" ID="pnldocupload" Visible="true">
                    <div class="pnl1-child">
                <asp:Label ID="Label1" runat="server" Font-Bold="true" Text="दस्त अपलोड करणे" visible="true"  CssClass="form_lbl" ></asp:Label>

                <asp:FileUpload ID="fu1" CssClass="form_lbl" runat="server" Width="261px" ToolTip="जी फाइल आपणास अपलोड  करायची आहे ,  ती ब्राउज करण्यासाठी येथे क्लिक करावे."  Enabled="true"/>
                        <asp:Button ID="btnuploadDoc" runat="server" Text="Upload" CssClass="form_lbl" ToolTip="" OnClick="btnuploadDoc_Click"></asp:Button>  
                        
                         <asp:Button ID="btnbackclosemodel" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnbackclosemodel_Click"></asp:Button> 
            </div>
                   
                   </asp:Panel>
                
            
                 
    </asp:Panel>

             

            <%--upload notice ends here --%>

           <asp:Panel runat="server" ID="Panel3" Visible="true">
    <center>
        <asp:Button ID="btngetdata" runat="server" OnClick="btngetdata_Click" Visible="true"  Enabled="false" Text="नोटीस काढण्यासाठी निवडलेली अतिरिक्त नावे" Width="350px" CssClass="form_lbl" BackColor="#ff9900" ForeColor="Black" />
        <asp:Button ID="btnsave" runat="server" OnClick="btnsave_Click" Text="साठवा" Width="129px" CssClass="form_lbl" Enabled="true" />
        <asp:Button ID="btnrpt" runat="server" Text="Regenerate Notice 9" Width="150px" OnClick="btnrpt_Click"
            Visible="False" CssClass="form_lbl" Enabled="False" />&nbsp;
        <asp:Button ID="btnshow" runat="server" Text="नमुना ९ ची नोटीस दाखवा" OnClick="btnshow_Click" Enabled="False" CssClass="form_lbl" Width="212px" />&nbsp;
               <asp:Button ID="btnuploadnotice" runat="server" CssClass="form_lbl" Visible="False" onClick="btnuploadnotice_Click" Text="नमुना ९ ची फाईल अपलोड करा" Width="212px" OnClientClick="ShowPopup(); return false;" />

        <asp:Button ID="btnSign" runat="server" OnClick="btnSign_Click" Text="नमुना ९ ची pdf तयार करा" Enabled="False" Width="232px" CssClass="form_lbl" Visible="False"  />
      <%--  <asp:Button
            ID="mc_notice" runat="server" OnClick="mc_notice_Click" Text="नमुना ९ (फेरफार कक्ष)"  Width="193px" CssClass="form_lbl" Enabled="False"  />--%>
             <asp:Button id="btnMainCancel" runat="server" Text="मागे जा" CssClass="form_lbl" ToolTip="मागे जा" OnClick="btnMainCancel_Click"></asp:Button> <br />
        <asp:Label ID="lblPurchaserMsg" runat="server" CssClass="form_lbl_red_s"></asp:Label>
    <%--    <CR:CrystalReportSource ID="CrystalReportSource1" runat="server">
            <Report FileName="Notice9_s.rpt">
            </Report>
        </CR:CrystalReportSource>--%>
        <asp:TextBox ID="txtdeal" runat="server" Visible="False" CssClass="form_txt"></asp:TextBox>
       <%--<CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true"
            BackColor="white" HasCrystalLogo="False" ReportSourceID="CrystalReportSource1"
            EnableDatabaseLogonPrompt="False" Height="50px" Width="350px" DisplayGroupTree="False"
            OnNavigate="CrystalReportViewer1_Navigate" OnUnload="CrystalReportViewer1_Unload" />--%>
    </center> 
    </asp:Panel>
    
    <%--<CR:CrystalReportViewer ID="ReportViewer1" runat="server" class="crystalreport" DisplayGroupTree="False"
        EnableDatabaseLogonPrompt="False" HasCrystalLogo="False" HasDrillUpButton="False"
        HasToggleGroupTreeButton="False" HasViewList="False" ReportSourceID="CrystalReportSource1"
        OnNavigate="ReportViewer1_Navigate" />--%>
    <asp:HiddenField ID="hfVillageName" runat="server" />
    <asp:HiddenField ID="hfCcode" runat="server" />
    <asp:HiddenField ID="hdfDiscticCode" runat="server" />
    <asp:HiddenField ID="hdfTalukacode" runat="server" />
    <asp:HiddenField ID="hdfMuttype" runat="server" />
    <asp:HiddenField ID="hfmutno" runat="server" />
    <center>
        <asp:Label ID="lblnotices" runat="server" CssClass="form_lbl_red_s"></asp:Label><br />
        <asp:Button ID="btnNoticeGenrate" runat="server" OnClick="btnNoticeGenrate_Click"
            Text="नोटीस तयार करा" Visible="False" CssClass="form_lbl" />
        <br />
        <rsweb:ReportViewer ID="ReportViewer2" runat="server" Width="0px" Height="0px" ShowPageNavigationControls="false"  ShowExportControls="false" ShowDocumentMapButton="false" ShowPrintButton="false" ShowToolBar="false" ShowRefreshButton="false">
        </rsweb:ReportViewer>
        <br />
    </center>

             <asp:HiddenField ID="hf" runat="server" />
            <asp:HiddenField ID="hfyd" runat="server" />
            <asp:HiddenField ID="hfdate" runat="server" />
            <asp:HiddenField ID="hf_file" runat="server" />
            <asp:HiddenField ID="hfname" runat="server" />
            <asp:HiddenField ID="hfcrdnm" runat="server" />
               <asp:HiddenField ID="hfVlgntcgen" runat="server" />
            </ContentTemplate>

        <Triggers>
            <asp:PostBackTrigger ControlID="btnshow" />
            <asp:PostBackTrigger ControlID="btnSign" />
            <asp:PostBackTrigger ControlID="btnuploadDoc" />
           
        </Triggers>

    </asp:UpdatePanel>

     <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
                    <ProgressTemplate>                                               
                   <div id="blur" >
               
                         <asp:Panel ID="PanelProgress" runat="server" CssClass="PanelPopUp" Style="left: 42%;  position: absolute; top: 35%" Width="300" Height="100">
                             <br />
                                         <img src="Image/process.gif"   width="200px" height="300px"/>
                         <br />
                         <br />
                        <br />
                        
                    </asp:Panel> 
                       </div>                          
                    </ProgressTemplate>
                </asp:UpdateProgress> 
</asp:Content>
