<%@ Page Title="" Language="C#" MasterPageFile="~/circlemaster.master" AutoEventWireup="true" CodeFile="arealessthan10gunthe_unblock.aspx.cs" Inherits="arealessthan10gunthe_unblock" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <script>
      
         function CheckAllEmp2(Checkbox) {
             debugger;
             var grid = document.getElementById("<%=gvarealessthan10guntheunblock.ClientID %>");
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


    <div>
     <asp:Panel ID="pnlMsg" runat="server" Visible="false" BackColor="#ffeeee" BorderColor="Red" BorderWidth="1">
    <asp:Label ID="lblMsgPanel" runat="server"></asp:Label>
</asp:Panel>

        <asp:GridView ID="gvarealessthan10guntheunblock" runat="server" AutoGenerateColumns="False" TabIndex="2" CssClass="grid_dark" PageSize="50" BackColor="#DAE5F4" AllowPaging="true" OnPageIndexChanging="gvarealessthan10guntheunblock_PageIndexChanging" DataKeyNames="pins">
            <PagerSettings FirstPageText="First" LastPageText="Last" />
            <Columns>
                <asp:TemplateField HeaderText="" ControlStyle-Font-Size="Small">
                    <HeaderTemplate>
                        <asp:CheckBox ID="chkAllarealessthan10guntheunblock" onclick="CheckAllEmp2(this);" Text="कमी क्षेत्राची जमीन ज्या मध्ये शेती नाही किंवा होण्याची शक्यता नाही असे सर्व्हे/खाता क्रमांकाना खुले करणे " runat="server" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="chkarealessthan10guntheunblock" runat="server" Width="100px" AutoPostBack="true"  />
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
                <asp:TemplateField HeaderText="वर्ष" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblyrCulti" runat="server" Text='<%# Bind("year_culti") %>'></asp:Label>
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
        <asp:Button ID="btnSave" runat="server" Text="कमी क्षेत्राची जमीन ज्या मध्ये शेती नाही किंवा होण्याची शक्यता नाही असे पुन्हा खुले केलेले सर्व्हे/खाता क्रमांक साठवा करणे "  Visible="false" OnClick="btnSave_Click"/>
    </div>

    <div>
        <div>
            <br /><center>
            <asp:Label ID="Label1" runat="server" Text="खुले केलेले सर्व्हे/खाता क्रमांक" Visible="false" Font-Bold="true"></asp:Label>
             <asp:Button ID="btnSaveRecordsExportinexcel" runat="server" Text="खुले केलेले सर्व्हे/खाता क्रमांक Export in Excel Format"  Visible="false"  OnClick="btnSaveRecordsExportinexcel_Click"/>
                </center>
        </div>
         <br />
        <div>
            <asp:GridView ID="grdViewMoveunblock10guntherecords" runat="server" AutoGenerateColumns="False" TabIndex="2" CssClass="grid_dark" PageSize="50" BackColor="#DAE5F4" AllowPaging="true"  Visible="false" OnPageIndexChanging="grdViewMoveunblock10guntherecords_PageIndexChanging" >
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
                    <asp:TemplateField HeaderText="वर्ष">
                        <ItemTemplate>
                            <asp:Label ID="lblyrCulti" runat="server" Text='<%# Bind("year_culti") %>'></asp:Label>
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
</asp:Content>

