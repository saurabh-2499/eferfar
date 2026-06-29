<%@ Page Title="" Language="C#" MasterPageFile="~/circlemaster.master" AutoEventWireup="true" CodeFile="govlandsurveykhata_CircleCretifyReject.aspx.cs" Inherits="govlandsurveykhata_CircleCretifyReject" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <script>
         function CheckAllEmp2(Checkbox) {
             debugger;
             var grid = document.getElementById("<%=gvgovlandsrveykhatacertifyreject.ClientID %>");
          if (!grid) {
              //  alert("Grid not found");
              return;
          }

          var headerCheckbox = grid.rows[0].cells[1].getElementsByTagName("INPUT")[0];
          if (headerCheckbox) {
              headerCheckbox.checked = false;  // uncheck header checkbox in cell 1
          } else {
              //  alert("Header checkbox not found in cell 1");
          }

          for (var i = 1; i < grid.rows.length; i++) {
              var row = grid.rows[i];

              var cell0Checkbox = row.cells[0].getElementsByTagName("INPUT")[0];
              var cell1Checkbox = row.cells[1].getElementsByTagName("INPUT")[0];

              if (Checkbox.checked) {
                  //  alert("Checkbox checked");
                  if (cell0Checkbox && !cell0Checkbox.disabled) {
                      cell0Checkbox.checked = true;
                  }
                  if (cell1Checkbox) {
                      cell1Checkbox.checked = false;
                  }
              } else {
                  if (cell0Checkbox) {
                      cell0Checkbox.checked = false;
                  }
              }
          }
      }

    </script>
<%--    <script type="text/javascript">
        function Confirm() {
            if (confirm("घोषणा करायची आहे का ?")) {
                $(".confirm_check").val("Yes");
                var buttons = document.querySelectorAll("input[type='submit']");
                for (i = 0; i < buttons.length; i++) {
                    buttons[i].style.pointerEvents = "none";
                    buttons[i].style.opacity = "0.5";
                }
            } else {
                $(".confirm_check").val("No");
            }
        }
        function myconfirmbox() {
            if (confirm("सदर गावातील सरकार भूधारणा असणारे गट ई-पीक पाहणी साठी कायमस्वरूपी बंद करणे यासाठी घोषणा करायची असल्यास  OK  या बटनावर क्लिक करा परंतु एकदा घोषणा केल्यावर पुन्हा ज्या गावासाठी घोषणा केली आहे ते गाव माहिती साठवण्यासाठी उपलब्ध होणार नाही .... Cancel या बटनावर क्लिक केल्यास पुन्हा  सर्व्हे/खाता क्रमांक साठवा करू शकता .")) {
                var confirmField = document.createElement("input");
                confirmField.type = "hidden";
                confirmField.name = "confirm_value";
                confirmField.value = "saveData";
                document.forms[0].appendChild(confirmField);
                <%-- document.getElementById("<%= btnnameupdate.ClientID %>").click();
                __doPostBack('<%= btnDeclaration.UniqueID %>', '');
            } else {
                alert("सरकार भूधारणा असणारे गट ई-पीक पाहणी साठी कायमस्वरूपी बंद करणे असे सर्व्हे/खाता क्रमांक निवडून साठवा करू शकता.");
            }
        }
            </script>--%>


    <div>
        <asp:Panel ID="pnlMsg" runat="server" Visible="false" BackColor="#ffeeee" BorderColor="Red" BorderWidth="1">
    <asp:Label ID="lblMsgPanel" runat="server"></asp:Label>
</asp:Panel>

        <asp:GridView ID="gvgovlandsrveykhatacertifyreject" runat="server" AutoGenerateColumns="False" TabIndex="2" CssClass="grid_dark" PageSize="50" BackColor="#DAE5F4" AllowPaging="true"  DataKeyNames="pins">
            <PagerSettings FirstPageText="First" LastPageText="Last" />
            <Columns>
                <asp:TemplateField HeaderText="" ControlStyle-Font-Size="Small">
                    <HeaderTemplate>
                        <asp:CheckBox ID="chkAllgovlandsrveykhatacertifyreject" onclick="CheckAllEmp2(this);" Text="सरकार भूधारणा असणारे गट/खाता क्रमांक ई-पीक पाहणी साठी कायमस्वरूपी बंद केलेले पुन्हा खुले करण्यासाठी मंडळ अधिकारी यांनी मंजूर नामंजूर करण्यासाठी सर्व्हे/खाता क्रमांक निवडा" runat="server" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="chkgovlandsrveykhatacertifyreject" runat="server" Width="100px" AutoPostBack="true"  />
                    </ItemTemplate>
                    <HeaderStyle Width="5%" CssClass="text-center" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="गावाचे नाव" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblVlgnm" runat="server" Text='<%# Bind("village_name") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                    <ItemTemplate>
                        <asp:Label ID="lblSurveyno" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="खाता क्रमांक">
                    <ItemTemplate>
                        <asp:Label ID="lblKno" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="क्षेत्र">
                    <ItemTemplate>
                        <asp:Label ID="lblArea" runat="server" Text='<%# Bind("area") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="district_code" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblDistrict_code" runat="server" Text='<%# Bind("district_code") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="taluka_code" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblTaluka_code" runat="server" Text='<%# Bind("taluka_code") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ccode" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblCcode" runat="server" Text='<%# Bind("ccode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="pin" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblPin" runat="server" Text='<%# Bind("pin") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="pin1" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblPin1" runat="server" Text='<%# Bind("pin1") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="pin2" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblPin2" runat="server" Text='<%# Bind("pin2") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="pin3" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblPin3" runat="server" Text='<%# Bind("pin3") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="pin4" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblPin4" runat="server" Text='<%# Bind("pin4") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="pin5" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblPin5" runat="server" Text='<%# Bind("pin5") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="pin6" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblPin6" runat="server" Text='<%# Bind("pin6") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="pin7" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblPin7" runat="server" Text='<%# Bind("pin7") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="pin8" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblPin8" runat="server" Text='<%# Bind("pin8") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="marked" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblMarked" runat="server" Text='<%# Bind("marked") %>'></asp:Label>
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
    <div>
        <asp:Button ID="btnCerify" runat="server" Text="मंजूर करणे" OnClick="btnCerify_Click" Visible="false" />
        <asp:Button ID="btnReject" runat="server" Text="नामंजूर करणे" OnClick="btnReject_Click" Visible="false" />
    </div>
    <br />
    <div>
        <div class="row">
            <div class="col-sm-6">
             <asp:Label ID="Label1" runat="server" Text="मंजूर केलेले सर्व्हे क्रमांक" Visible="false" Font-Bold="true"></asp:Label>
             <asp:Button ID="btnSaveCertifyRecordsExportinexcel" runat="server" Text="मंजूर केलेले सर्व्हे/खाता क्रमांक Export in Excel Format" OnClick="btnSaveCertifyRecordsExportinexcel_Click" Visible="false" />
                <br />
                <asp:GridView ID="grdViewsavegovlandsrveykhatacertify" runat="server" AutoGenerateColumns="False" TabIndex="2" CssClass="grid_dark" PageSize="50" BackColor="#DAE5F4" AllowPaging="true" Visible="false" DataKeyNames="pins">
                    <PagerSettings FirstPageText="First" LastPageText="Last" />
                    <Columns>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblSurveyno" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="खाता क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblKno" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblArea" runat="server" Text='<%# Bind("area") %>'></asp:Label>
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
            <br />
            <div class="col-sm-6">
             <asp:Label ID="Label2" runat="server" Text="नामंजूर केलेले सर्व्हे क्रमांक" Visible="false" Font-Bold="true"></asp:Label>
             <asp:Button ID="btnSaveRejectRecordsExportinexcel" runat="server" Text="नामंजूर केलेले सर्व्हे/खाता क्रमांक Export in Excel Format" OnClick="btnSaveRejectRecordsExportinexcel_Click" Visible="false" />
<br />
                <asp:GridView ID="grdViewsavegovlandsrveykhatareject" runat="server" AutoGenerateColumns="False" TabIndex="2" CssClass="grid_dark" PageSize="50" BackColor="#DAE5F4" AllowPaging="true" Visible="false" DataKeyNames="pins">
                    <PagerSettings FirstPageText="First" LastPageText="Last" />
                    <Columns>
                        <asp:TemplateField HeaderText="सर्व्हे क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblSurveyno" runat="server" Text='<%# Bind("pins") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="खाता क्रमांक">
                            <ItemTemplate>
                                <asp:Label ID="lblKno" runat="server" Text='<%# Bind("khata_no") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="क्षेत्र">
                            <ItemTemplate>
                                <asp:Label ID="lblArea" runat="server" Text='<%# Bind("area") %>'></asp:Label>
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
    </div>
</asp:Content>

