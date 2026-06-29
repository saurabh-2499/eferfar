<%@ Page Title="" Language="C#" MasterPageFile="~/circlemaster.master" AutoEventWireup="true"  CodeFile="utility_judjment_details.aspx.cs" Inherits="judjment_details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
   
    <table style="width: 100%">
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
            <td style="width: 53px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td colspan="2">
                <asp:Label ID="lblMutationNO" runat="server"></asp:Label>
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">
                <asp:Label ID="Label6" runat="server" CssClass="form_lbl" Text="आदेश क्रमांक"></asp:Label>
&nbsp;</td>
            <td colspan="2">
                <asp:TextBox ID="txtOrderNo" CssClass="form_lbl"  runat="server" Width="184px"></asp:TextBox>
            </td>
            <td>
                <asp:Label ID="Label7" runat="server" CssClass="form_lbl" Text="आदेशचे स्रोत :"></asp:Label>
            &nbsp;&nbsp;
                <asp:DropDownList ID="ddlOfficer" CssClass="form_lbl" runat="server">
                </asp:DropDownList>
            </td>
            <td>
                &nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td colspan="2">
                <asp:CheckBox ID="chkCertified"  runat="server" Text="फेरफार प्रमाणित" AutoPostBack="True" OnCheckedChanged="chkCertified_CheckedChanged" />
            </td>
             <td colspan="2"><asp:CheckBox ID="chkRejected" runat="server" Text="फेरफार नामंजूर" AutoPostBack="True" OnCheckedChanged="chkRejected_CheckedChanged" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:CheckBox ID="chkPartialCertified" runat="server" Text="अंशतः प्रमाणित/नामंजूर" AutoPostBack="True" OnCheckedChanged="chkPartialCertified_CheckedChanged" /></td>
           
             <td colspan="2">&nbsp;</td>
           
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
           
           
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
            <td style="width: 53px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">
                <asp:Label ID="Label5" runat="server" Text="हरकत निर्गतीचा तपशील"></asp:Label>
            </td>
            <td colspan="8" rowspan="3">
                <asp:TextBox ID="txtRemark" runat="server" Height="74px" TextMode="MultiLine" Width="573px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
            <td style="width: 53px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
            <td style="width: 53px">
                <asp:Button ID="btnSave" runat="server" Height="33px" OnClick="btnSave_Click" Text="साठवा" Width="77px" />
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
            <td style="width: 53px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 165px">&nbsp;</td>
            <td style="width: 204px">&nbsp;</td>
            <td style="width: 53px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>
   
</asp:Content>

