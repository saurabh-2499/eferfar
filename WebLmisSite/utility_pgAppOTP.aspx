<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" CodeFile="utility_pgAppOTP.aspx.cs" Inherits="pgAppOTP" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table style="width: 100%">
        <tr>
            <td style="width: 77px">&nbsp;</td>
            <td colspan="4">
                <asp:Label ID="Label5" CssClass="form_lbl" runat="server" Text="DDM आज्ञावली वापरण्यासाठी सांकेतांक (password) तयार केल्यानंतर तो १० मिनिटांच्या आत वापरावा. १० मिनिटानंतर नवीन सांकेतांक पुन्हा तयार करावा."></asp:Label>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 77px">&nbsp;</td>
            <td style="width: 87px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 77px">&nbsp;</td>
            <td style="width: 87px">
                <asp:Button  CssClass="form_lbl" ID="btnOTP" runat="server" Text="सांकेतांक (password) तयार करा" OnClick="btnOTP_Click" />
            </td>
            <td>
                 <asp:Label ID="lblmsg" ForeColor="Blue" runat="server"  CssClass="form_lbl" Font-Size="Large"></asp:Label>
                 <asp:Label ID="lblOTP" ForeColor="Red" runat="server"  Font-Bold="True" Font-Size="X-Large" Font-Underline="True"></asp:Label>
               
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 77px">&nbsp;</td>
            <td style="width: 87px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 77px">&nbsp;</td>
            <td style="width: 87px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>

