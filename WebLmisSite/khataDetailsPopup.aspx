<%@ Page Language="C#" AutoEventWireup="true"  CodeFile="khataDetailsPopup.aspx.cs"
    Inherits="khataDetailsPopup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>खात्यावरील माहिती</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanging="GridView1_SelectedIndexChanging">
                <Columns>
                    <asp:CommandField AccessibleHeaderText="७/१२ पहा" HeaderText="७/१२ पहा" ShowSelectButton="True" />
                    <asp:TemplateField>
                        <HeaderTemplate>
                            सर्व्हे क्रमांक
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblSurvey" runat="server" text='<%# Eval("survey_number") %>' ></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            </div>
    </form>
</body>
</html>
